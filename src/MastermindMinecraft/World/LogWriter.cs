namespace MastermindMinecraft.World;

internal static class LogWriter
{
    private const int BlockSize = 32768;

    private const int HeaderSize = 7;

    internal static byte[] Record(byte[] data)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        var offset = 0;

        do
        {
            var space = BlockSize - (int)stream.Length % BlockSize;

            if (space < HeaderSize)
            {
                writer.Write(new byte[space]);
                space = BlockSize;
            }

            var length = Math.Min(space - HeaderSize, data.Length - offset);
            var first = offset == 0;
            var last = offset + length == data.Length;
            var type = (byte)(first ? last ? 1 : 2 : last ? 4 : 3);
            var crc = Crc32C.Compute(new[] { type }.Concat(data.Skip(offset).Take(length)));

            writer.Write(Crc32C.Mask(crc));
            writer.Write((ushort)length);
            writer.Write(type);
            writer.Write(data, offset, length);
            offset += length;
        }
        while (offset < data.Length);

        writer.Flush();
        return stream.ToArray();
    }
}
