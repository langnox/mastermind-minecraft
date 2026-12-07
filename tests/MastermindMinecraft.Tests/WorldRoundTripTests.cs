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

        zip.Entries.Select(entry => entry.FullName).Should().BeEquivalentTo(
            ["db/000003.log", "db/CURRENT", "db/MANIFEST-000001", "level.dat", "levelname.txt"]);
    }

    [TestMethod]
    public void Level_dat_header_and_settings_are_valid()
    {
        var bytes = File.ReadAllBytes(Path.Combine(directory, "Mastermind", "level.dat"));

        BitConverter.ToInt32(bytes, 0).Should().Be(10);
        BitConverter.ToInt32(bytes, 4).Should().Be(bytes.Length - 8);

        var file = new NbtFile(NbtFlavor.Bedrock);
        file.LoadFromBuffer(bytes, 8, bytes.Length - 8, NbtCompression.None);
        var root = file.RootTag!;

        root["GameType"].IntValue.Should().Be(2);
        root["commandsEnabled"].ByteValue.Should().Be(1);
        root["commandblocksenabled"].ByteValue.Should().Be(1);
        root["commandblockoutput"].ByteValue.Should().Be(0);
        root["Time"].LongValue.Should().Be(6000);
        root["SpawnX"].IntValue.Should().Be(builder.Layout.Spawn.X);
    }

    [TestMethod]
    public void Log_records_have_valid_checksums_and_contain_chunk_keys()
    {
        var puts = ReadPuts();
        var chunkKey = ChunkEncoder.ChunkKey(0, 0, ChunkEncoder.Data3DTag);

        puts.Should().Contain(put => put.Key.SequenceEqual(chunkKey));

        puts.Should().AllSatisfy(put =>
        {
            BitConverter.ToInt32(put.Key, 0).Should().BeInRange(-1, 1);
            BitConverter.ToInt32(put.Key, 4).Should().BeInRange(-2, 1);
        });

        var manifest = LevelDbLog.ReadRecords(File.ReadAllBytes(Path.Combine(directory, "Mastermind", "db", "MANIFEST-000001")));
        manifest.Should().ContainSingle();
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
        commandBlockName.Should().Be("minecraft:command_block");
        commandBlockStates["facing_direction"].IntValue.Should().Be(3);
        commandBlockStates["conditional_bit"].ByteValue.Should().Be(0);

        var (stoneButtonName, stoneButtonStates) = decoded[(button.X, button.Y & 15, button.Z)];
        stoneButtonName.Should().Be("minecraft:stone_button");
        stoneButtonStates["facing_direction"].IntValue.Should().Be(2);

        var signPosition = BoardLayout.Sign(Control.Submit);
        var (signName, signStates) = decoded[(signPosition.X, signPosition.Y & 15, signPosition.Z)];
        signName.Should().Be("minecraft:wall_sign");
        signStates["facing_direction"].IntValue.Should().Be(2);

        decoded[(0, 0, 0)].Name.Should().Be("minecraft:polished_andesite");
        decoded[(15, 15, 15)].Name.Should().Be("minecraft:air");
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

        entities.Should().HaveCount(world.CommandBlocks.Count + world.Signs.Count);

        var signs = entities.Where(entity => entity["id"].StringValue == "Sign").ToList();
        entities = [.. entities.Where(entity => entity["id"].StringValue == "CommandBlock")];

        entities.Should().HaveCount(world.CommandBlocks.Count);
        entities.Where(entity => entity["LPCommandMode"].IntValue == 0).Should().HaveCount(3);
        entities.Should().AllSatisfy(entity => entity["auto"].ByteValue.Should().Be((byte)(entity["LPCommandMode"].IntValue == 1 ? 1 : 0)));

        signs.Should().HaveCount(world.Signs.Count);

        foreach (var control in Enum.GetValues<Control>())
        {
            var position = BoardLayout.Sign(control);
            var sign = signs.Single(entity => entity["x"].IntValue == position.X && entity["y"].IntValue == position.Y && entity["z"].IntValue == position.Z);
            var front = (NbtCompound)sign["FrontText"];

            front["Text"].StringValue.Should().Be(BoardLayout.Label(control));
            front["SignTextColor"].IntValue.Should().Be(-16777216);
            ((NbtCompound)sign["BackText"])["Text"].StringValue.Should().Be("");
            sign["IsWaxed"].ByteValue.Should().Be(1);
            position.Should().Be(BoardLayout.Button(control).Offset(y: 1));
        }

        var submit = BoardLayout.ControlBlock(Control.Submit);
        var first = entities.Single(entity => entity["x"].IntValue == submit.X && entity["y"].IntValue == submit.Y && entity["z"].IntValue == submit.Z);
        first["Command"].StringValue.Should().Be(builder.Procedures().Single(p => p.Control == Control.Submit).Commands[0]);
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
                entity.Command.Should().Be(commands[i]);
                entity.Mode.Should().Be(i == 0 ? CommandMode.Impulse : CommandMode.Chain);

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
                block.Name.Should().NotBe("minecraft:bedrock");

                if (block.Name == "minecraft:air")
                {
                    continue;
                }

                var x = chunkX * 16 + cell.X;
                var z = chunkZ * 16 + cell.Z;

                x.Should().BeInRange(minX, maxX);
                z.Should().BeInRange(minZ, maxZ);
            }
        }

        var corner = DecodeSubChunk(puts.Single(put => put.Key.SequenceEqual(ChunkEncoder.ChunkKey(minX >> 4, minZ >> 4, ChunkEncoder.SubChunkTag, -4))).Value);
        var (localX, localZ) = (minX & 15, minZ & 15);

        corner[(localX, 0, localZ)].Name.Should().Be("minecraft:polished_andesite");
        corner[(localX - 1, 0, localZ)].Name.Should().Be("minecraft:air");
        corner[(localX, 0, localZ - 1)].Name.Should().Be("minecraft:air");
    }

    private List<(byte[] Key, byte[] Value)> ReadPuts()
    {
        var records = LevelDbLog.ReadRecords(File.ReadAllBytes(Path.Combine(directory, "Mastermind", "db", "000003.log")));
        return LevelDbLog.ReadBatch(records.Should().ContainSingle().Subject);
    }

    private static Dictionary<(int X, int Y, int Z), (string Name, NbtCompound States)> DecodeSubChunk(byte[] data)
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);

        reader.ReadByte().Should().Be(9);
        reader.ReadByte().Should().Be(1);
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
            file.RootTag!["version"].IntValue.Should().Be(18168865);
            palette.Add((file.RootTag!["name"].StringValue, (NbtCompound)file.RootTag!["states"]));
        }

        stream.Position.Should().Be(data.Length);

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
