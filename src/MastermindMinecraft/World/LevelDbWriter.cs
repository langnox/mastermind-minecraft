namespace MastermindMinecraft.World;

internal static class LevelDbWriter
{
    internal static void Write(string path, IReadOnlyList<(byte[] Key, byte[] Value)> puts)
    {
        File.WriteAllText(Path.Combine(path, "CURRENT"), "MANIFEST-000001\n");
        File.WriteAllBytes(Path.Combine(path, "MANIFEST-000001"), LogWriter.Record(Manifest(puts.Count)));
        File.WriteAllBytes(Path.Combine(path, "000003.log"), LogWriter.Record(Batch(puts)));
    }

    private static byte[] Batch(IReadOnlyList<(byte[] Key, byte[] Value)> puts)
    {
        using var stream = new MemoryStream();

        using (var writer = new BinaryWriter(stream))
        {
            writer.Write(1L);
            writer.Write(puts.Count);

            foreach (var (key, value) in puts)
            {
                writer.Write((byte)1);
                writer.Write7BitEncodedInt(key.Length);
                writer.Write(key);
                writer.Write7BitEncodedInt(value.Length);
                writer.Write(value);
            }
        }

        return stream.ToArray();
    }

    private static byte[] Manifest(int sequence)
    {
        using var stream = new MemoryStream();

        using (var writer = new BinaryWriter(stream))
        {
            writer.Write7BitEncodedInt(1);
            writer.Write("leveldb.BytewiseComparator");
            writer.Write7BitEncodedInt(2);
            writer.Write7BitEncodedInt64(3);
            writer.Write7BitEncodedInt(3);
            writer.Write7BitEncodedInt64(4);
            writer.Write7BitEncodedInt(4);
            writer.Write7BitEncodedInt64(sequence);
        }

        return stream.ToArray();
    }
}
