namespace MastermindMinecraft.Tests;

internal static class LevelDbLog
{
    private static uint Castagnoli(byte[] data)
    {
        var crc = uint.MaxValue;

        foreach (var value in data)
        {
            crc ^= value;

            for (var bit = 0; bit < 8; bit++)
            {
                crc = (crc >> 1) ^ (0x82F63B78u & (uint)-(int)(crc & 1));
            }
        }

        return ~crc;
    }

    internal static List<byte[]> ReadRecords(byte[] file)
    {
        var records = new List<byte[]>();
        var pending = new List<byte>();
        var position = 0;

        while (position < file.Length)
        {
            var space = 32768 - position % 32768;

            if (space < 7)
            {
                position += space;
                continue;
            }

            var stored = BitConverter.ToUInt32(file, position);
            var length = BitConverter.ToUInt16(file, position + 4);
            var type = file[position + 6];
            var payload = file[(position + 7)..(position + 7 + length)];

            var crc = Castagnoli([type, .. payload]);
            var unmasked = stored - 0xa282ead8u;
            unmasked = (unmasked >> 17) | (unmasked << 15);
            Assert.AreEqual(crc, unmasked);

            pending.AddRange(payload);

            if (type is 1 or 4)
            {
                records.Add([.. pending]);
                pending.Clear();
            }

            position += 7 + length;
        }

        return records;
    }

    internal static List<(byte[] Key, byte[] Value)> ReadBatch(byte[] record)
    {
        using var reader = new BinaryReader(new MemoryStream(record));
        reader.ReadInt64();
        var count = reader.ReadInt32();
        var puts = new List<(byte[], byte[])>();

        for (var i = 0; i < count; i++)
        {
            Assert.AreEqual(1, reader.ReadByte());
            var key = reader.ReadBytes(reader.Read7BitEncodedInt());
            var value = reader.ReadBytes(reader.Read7BitEncodedInt());
            puts.Add((key, value));
        }

        Assert.AreEqual(record.Length, reader.BaseStream.Position);
        return puts;
    }
}
