namespace MastermindMinecraft.World;

internal static class ChunkEncoder
{
    private const int BedrockY = -64;

    private const byte VersionTag = 0x2C;
    private const byte FinalisedStateTag = 0x36;
    internal const byte Data3DTag = 0x2B;
    internal const byte SubChunkTag = 0x2F;
    internal const byte BlockEntityTag = 0x31;

    private static readonly int[] BitWidths = [1, 2, 3, 4, 5, 6, 8, 16];

    internal static List<(byte[] Key, byte[] Value)> Encode(WorldBlocks world)
    {
        var puts = new List<(byte[] Key, byte[] Value)>();
        var chunks = world.Placed.GroupBy(block => (X: block.Key.X >> 4, Z: block.Key.Z >> 4));

        foreach (var chunk in chunks)
        {
            var (chunkX, chunkZ) = chunk.Key;

            puts.Add((ChunkKey(chunkX, chunkZ, VersionTag), [42]));
            puts.Add((ChunkKey(chunkX, chunkZ, FinalisedStateTag), BitConverter.GetBytes(2)));
            puts.Add((ChunkKey(chunkX, chunkZ, Data3DTag), Data3D()));

            var local = chunk.ToDictionary(block => (block.Key.X & 15, block.Key.Y, block.Key.Z & 15), block => block.Value);

            for (var x = 0; x < 16; x++)
            {
                for (var z = 0; z < 16; z++)
                {
                    local.TryAdd((x, BedrockY, z), Blocks.Simple("bedrock"));
                }
            }

            foreach (var subChunk in local.GroupBy(block => (sbyte)(block.Key.Y >> 4)))
            {
                puts.Add((ChunkKey(chunkX, chunkZ, SubChunkTag, subChunk.Key), SubChunk(subChunk.Key, subChunk.ToDictionary())));
            }

            var entities = world.CommandBlocks.Values.Select(entity => (entity.Position, Tag: entity.ToNbt()))
                .Concat(world.Signs.Values.Select(entity => (entity.Position, Tag: entity.ToNbt())))
                .Where(entity => entity.Position.X >> 4 == chunkX && entity.Position.Z >> 4 == chunkZ)
                .OrderBy(entity => entity.Position.X)
                .ThenBy(entity => entity.Position.Y)
                .ThenBy(entity => entity.Position.Z)
                .Select(entity => entity.Tag)
                .ToList();

            if (entities.Count > 0)
            {
                puts.Add((ChunkKey(chunkX, chunkZ, BlockEntityTag), BlockEntities(entities)));
            }
        }

        return puts;
    }

    internal static byte[] ChunkKey(int x, int z, byte tag, sbyte? subChunk = null)
    {
        byte[] key = [.. BitConverter.GetBytes(x), .. BitConverter.GetBytes(z), tag];
        return subChunk is { } index ? [.. key, (byte)index] : key;
    }

    private static byte[] Data3D()
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        for (var i = 0; i < 256; i++)
        {
            writer.Write((short)0);
        }

        for (var i = 0; i < 24; i++)
        {
            writer.Write((byte)1);
            writer.Write(1);
        }

        writer.Flush();
        return stream.ToArray();
    }

    private static byte[] BlockEntities(IEnumerable<NbtCompound> entities)
    {
        using var stream = new MemoryStream();

        foreach (var entity in entities)
        {
            new NbtFile(entity, NbtFlavor.Bedrock).SaveToStream(stream, NbtCompression.None);
        }

        return stream.ToArray();
    }

    private static byte[] SubChunk(sbyte index, Dictionary<(int X, int Y, int Z), Block> blocks)
    {
        var palette = new List<Block> { Blocks.Air };
        palette.AddRange(blocks.Values.Where(block => !block.Equals(Blocks.Air)).Distinct().OrderBy(block => block.Identity, StringComparer.Ordinal));
        var indices = palette.Select((block, i) => (block, i)).ToDictionary(entry => entry.block, entry => entry.i);

        var bits = BitWidths.First(size => 1 << size >= palette.Count);
        var perWord = 32 / bits;
        var words = new uint[(4096 + perWord - 1) / perWord];

        foreach (var ((x, y, z), block) in blocks)
        {
            var position = (x << 8) | (z << 4) | (y & 15);
            words[position / perWord] |= (uint)indices[block] << (position % perWord * bits);
        }

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write((byte)9);
        writer.Write((byte)1);
        writer.Write(index);
        writer.Write((byte)(bits << 1));

        foreach (var word in words)
        {
            writer.Write(word);
        }

        writer.Write(palette.Count);
        writer.Flush();

        foreach (var block in palette)
        {
            new NbtFile(block.ToNbt(), NbtFlavor.Bedrock).SaveToStream(stream, NbtCompression.None);
        }

        return stream.ToArray();
    }
}
