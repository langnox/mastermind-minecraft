namespace MastermindMinecraft.Tests;

[TestClass]
public sealed class WorldRoundTripTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly MastermindWorldBuilder builder = new(GameRules.Standard);
    private readonly WorldBlocks world;
    private readonly string archive;

    public WorldRoundTripTests()
    {
        world = builder.Build();
        archive = McWorldWriter.Write(directory, "Mastermind", world, builder.Layout.Spawn);
    }

    public void Dispose() => Directory.Delete(directory, recursive: true);

    [TestMethod]
    public void Zip_contains_expected_entries()
    {
        using var zip = ZipFile.OpenRead(archive);

        string[] expected = ["db/000003.log", "db/CURRENT", "db/MANIFEST-000001", "level.dat", "levelname.txt"];

        CollectionAssert.AreEqual(expected, zip.Entries.Select(entry => entry.FullName).Order().ToArray());
    }

    [TestMethod]
    public void Level_dat_header_and_settings_are_valid()
    {
        var bytes = File.ReadAllBytes(Path.Combine(directory, "Mastermind", "level.dat"));

        Assert.AreEqual(10, BitConverter.ToInt32(bytes, 0));
        Assert.AreEqual(bytes.Length - 8, BitConverter.ToInt32(bytes, 4));

        var file = new NbtFile(NbtFlavor.Bedrock);
        file.LoadFromBuffer(bytes, 8, bytes.Length - 8, NbtCompression.None);
        var root = file.RootTag!;

        Assert.AreEqual(2, root["GameType"].IntValue);
        Assert.AreEqual(1, root["commandsEnabled"].ByteValue);
        Assert.AreEqual(1, root["commandblocksenabled"].ByteValue);
        Assert.AreEqual(0, root["commandblockoutput"].ByteValue);
        Assert.AreEqual(6000, root["Time"].LongValue);
        Assert.AreEqual(builder.Layout.Spawn.X, root["SpawnX"].IntValue);
    }

    [TestMethod]
    public void Log_records_have_valid_checksums_and_contain_chunk_keys()
    {
        var puts = ReadPuts();
        var chunkKey = ChunkEncoder.ChunkKey(0, 0, ChunkEncoder.Data3DTag);

        Assert.Contains(put => put.Key.SequenceEqual(chunkKey), puts);

        foreach (var (key, _) in puts)
        {
            Assert.IsInRange(-1, 1, BitConverter.ToInt32(key, 0));
            Assert.IsInRange(-2, 1, BitConverter.ToInt32(key, 4));
        }

        var manifest = LevelDbLog.ReadRecords(File.ReadAllBytes(Path.Combine(directory, "Mastermind", "db", "MANIFEST-000001")));
        Assert.ContainsSingle(manifest);
    }

    [TestMethod]
    public void Sub_chunk_decodes_to_placed_blocks()
    {
        var layout = builder.Layout;
        var submit = BoardLayout.ControlBlock(Control.Submit);
        var button = BoardLayout.Button(Control.Submit);
        var puts = ReadPuts();
        var key = ChunkEncoder.ChunkKey(0, 0, ChunkEncoder.SubChunkTag, (sbyte)(submit.Y >> 4));
        var decoded = DecodeSubChunk(puts.Single(put => put.Key.SequenceEqual(key)).Value);

        var (commandBlockName, commandBlockStates) = decoded[(submit.X, submit.Y & 15, submit.Z)];
        Assert.AreEqual("minecraft:command_block", commandBlockName);
        Assert.AreEqual(3, commandBlockStates["facing_direction"].IntValue);
        Assert.AreEqual(0, commandBlockStates["conditional_bit"].ByteValue);

        var (stoneButtonName, stoneButtonStates) = decoded[(button.X, button.Y & 15, button.Z)];
        Assert.AreEqual("minecraft:stone_button", stoneButtonName);
        Assert.AreEqual(2, stoneButtonStates["facing_direction"].IntValue);

        var signPosition = BoardLayout.Sign(Control.Submit);
        var (signName, signStates) = decoded[(signPosition.X, signPosition.Y & 15, signPosition.Z)];
        Assert.AreEqual("minecraft:wall_sign", signName);
        Assert.AreEqual(2, signStates["facing_direction"].IntValue);

        Assert.AreEqual("minecraft:polished_andesite", decoded[(0, 0, 0)].Name);
        Assert.AreEqual("minecraft:air", decoded[(15, 15, 15)].Name);
    }

    [TestMethod]
    public void Block_entities_hold_every_command_block()
    {
        var puts = ReadPuts();
        var value = puts.Single(put => put.Key.SequenceEqual(ChunkEncoder.ChunkKey(0, 0, ChunkEncoder.BlockEntityTag))).Value;
        using var stream = new MemoryStream(value);
        var entities = new List<NbtCompound>();

        while (stream.Position < stream.Length)
        {
            var file = new NbtFile(NbtFlavor.Bedrock);
            file.LoadFromStream(stream, NbtCompression.None);
            entities.Add(file.RootTag!);
        }

        Assert.AreEqual(world.CommandBlocks.Count + world.Signs.Count, entities.Count);

        var signs = entities.Where(entity => entity["id"].StringValue == "Sign").ToList();
        entities = [.. entities.Where(entity => entity["id"].StringValue == "CommandBlock")];

        Assert.AreEqual(world.CommandBlocks.Count, entities.Count);
        Assert.AreEqual(3, entities.Count(entity => entity["LPCommandMode"].IntValue == 0));
        foreach (var entity in entities)
        {
            Assert.AreEqual(entity["LPCommandMode"].IntValue == 1 ? 1 : 0, entity["auto"].ByteValue);
        }

        Assert.AreEqual(world.Signs.Count, signs.Count);

        foreach (var control in Enum.GetValues<Control>())
        {
            var position = BoardLayout.Sign(control);
            var sign = signs.Single(entity => entity["x"].IntValue == position.X && entity["y"].IntValue == position.Y && entity["z"].IntValue == position.Z);
            var front = (NbtCompound)sign["FrontText"];

            Assert.AreEqual(BoardLayout.Label(control), front["Text"].StringValue);
            Assert.AreEqual(-16777216, front["SignTextColor"].IntValue);
            Assert.AreEqual("", ((NbtCompound)sign["BackText"])["Text"].StringValue);
            Assert.AreEqual(1, sign["IsWaxed"].ByteValue);
            Assert.AreEqual(BoardLayout.Button(control).Offset(y: 1), position);
        }

        var submit = BoardLayout.ControlBlock(Control.Submit);
        var first = entities.Single(entity => entity["x"].IntValue == submit.X && entity["y"].IntValue == submit.Y && entity["z"].IntValue == submit.Z);
        Assert.AreEqual(builder.Procedures().Single(p => p.Control == Control.Submit).Commands[0], first["Command"].StringValue);
    }

    [TestMethod]
    public void Chains_follow_facing_directions()
    {
        foreach (var (control, commands) in builder.Procedures())
        {
            var position = BoardLayout.ControlBlock(control);

            for (var i = 0; i < commands.Count; i++)
            {
                var entity = world.CommandBlocks[position];
                Assert.AreEqual(commands[i], entity.Command);
                Assert.AreEqual(i == 0 ? CommandMode.Impulse : CommandMode.Chain, entity.Mode);

                var facing = world.Placed[position].Identity.Split("facing_direction=")[1][0] - '0';
                position = position.Step((Direction)facing);
            }
        }
    }

    [TestMethod]
    public void Nothing_is_written_outside_the_ring_and_no_bedrock_exists()
    {
        var puts = ReadPuts();
        var (minX, maxX, minZ, maxZ) = (BoardLayout.EnclosureMinX, BoardLayout.EnclosureMaxX, BoardLayout.EnclosureMinZ, BoardLayout.EnclosureMaxZ);

        foreach (var (key, value) in puts.Where(put => put.Key.Length == 10 && put.Key[8] == ChunkEncoder.SubChunkTag))
        {
            var chunkX = BitConverter.ToInt32(key, 0);
            var chunkZ = BitConverter.ToInt32(key, 4);

            foreach (var (cell, block) in DecodeSubChunk(value))
            {
                Assert.AreNotEqual("minecraft:bedrock", block.Name);

                if (block.Name == "minecraft:air")
                {
                    continue;
                }

                var x = chunkX * 16 + cell.X;
                var z = chunkZ * 16 + cell.Z;

                Assert.IsInRange(minX, maxX, x);
                Assert.IsInRange(minZ, maxZ, z);
            }
        }

        var corner = DecodeSubChunk(puts.Single(put => put.Key.SequenceEqual(ChunkEncoder.ChunkKey(minX >> 4, minZ >> 4, ChunkEncoder.SubChunkTag, -4))).Value);
        var (localX, localZ) = (minX & 15, minZ & 15);

        Assert.AreEqual("minecraft:polished_andesite", corner[(localX, 0, localZ)].Name);
        Assert.AreEqual("minecraft:air", corner[(localX - 1, 0, localZ)].Name);
        Assert.AreEqual("minecraft:air", corner[(localX, 0, localZ - 1)].Name);
    }

    private List<(byte[] Key, byte[] Value)> ReadPuts()
    {
        var records = LevelDbLog.ReadRecords(File.ReadAllBytes(Path.Combine(directory, "Mastermind", "db", "000003.log")));
        return LevelDbLog.ReadBatch(Assert.ContainsSingle(records));
    }

    private static Dictionary<(int X, int Y, int Z), (string Name, NbtCompound States)> DecodeSubChunk(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);

        Assert.AreEqual(9, reader.ReadByte());
        Assert.AreEqual(1, reader.ReadByte());
        reader.ReadSByte();
        var bits = reader.ReadByte() >> 1;
        var perWord = 32 / bits;
        var words = Enumerable.Range(0, (4096 + perWord - 1) / perWord).Select(_ => reader.ReadUInt32()).ToArray();
        var paletteCount = reader.ReadInt32();
        var palette = new List<(string Name, NbtCompound States)>();

        for (var i = 0; i < paletteCount; i++)
        {
            var file = new NbtFile(NbtFlavor.Bedrock);
            file.LoadFromStream(stream, NbtCompression.None);
            Assert.AreEqual(18168865, file.RootTag!["version"].IntValue);
            palette.Add((file.RootTag!["name"].StringValue, (NbtCompound)file.RootTag!["states"]));
        }

        Assert.AreEqual(data.Length, stream.Position);

        var result = new Dictionary<(int, int, int), (string, NbtCompound)>();
        var mask = (1u << bits) - 1;

        for (var x = 0; x < 16; x++)
        {
            for (var z = 0; z < 16; z++)
            {
                for (var y = 0; y < 16; y++)
                {
                    var position = (x << 8) | (z << 4) | y;
                    var index = (int)((words[position / perWord] >> (position % perWord * bits)) & mask);
                    result[(x, y, z)] = palette[index];
                }
            }
        }

        return result;
    }
}
