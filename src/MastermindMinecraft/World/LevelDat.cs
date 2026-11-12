namespace MastermindMinecraft.World;

internal static class LevelDat
{
    private const int StorageVersion = 10;
    private const int NetworkVersion = 800;

    private static readonly int[] ClientVersion = [1, 21, 80, 0, 0];

    private static readonly (string Name, bool Value)[] GameRules =
    [
        ("commandblocksenabled", true),
        ("commandblockoutput", false),
        ("sendcommandfeedback", false),
        ("dodaylightcycle", false),
        ("doweathercycle", false),
        ("domobspawning", false),
        ("dotiledrops", false),
        ("falldamage", false)
    ];

    internal static byte[] Build(string levelName, Position spawn)
    {
        var root = new NbtCompound("")
        {
            new NbtInt("StorageVersion", StorageVersion),
            new NbtInt("NetworkVersion", NetworkVersion),
            new NbtList("lastOpenedWithVersion", ClientVersion.Select(version => new NbtInt(version)), NbtTagType.Int),
            new NbtList("MinimumCompatibleClientVersion", ClientVersion.Select(version => new NbtInt(version)), NbtTagType.Int),
            new NbtString("baseGameVersion", "*"),
            new NbtInt("Generator", 2),
            new NbtString("FlatWorldLayers", """{"biome_id":1,"block_layers":[{"block_name":"minecraft:bedrock","count":1}],"encoding_version":6,"structure_options":null,"world_version":"version.post_1_18"}"""),
            new NbtLong("RandomSeed", 0),
            new NbtInt("SpawnX", spawn.X),
            new NbtInt("SpawnY", spawn.Y),
            new NbtInt("SpawnZ", spawn.Z),
            new NbtString("LevelName", levelName),
            new NbtInt("GameType", 2),
            new NbtInt("Difficulty", 0),
            new NbtLong("LastPlayed", DateTimeOffset.UtcNow.ToUnixTimeSeconds()),
            new NbtLong("Time", 6000),
            new NbtByte("commandsEnabled", 1),
            new NbtInt("maxcommandchainlength", 65535),
            new NbtInt("Platform", 2)
        };

        foreach (var (name, value) in GameRules)
        {
            root.Add(new NbtByte(name, (byte)(value ? 1 : 0)));
        }

        using var payload = new MemoryStream();
        new NbtFile(root, NbtFlavor.Bedrock).SaveToStream(payload, NbtCompression.None);

        using var file = new MemoryStream();
        using var writer = new BinaryWriter(file);
        writer.Write(StorageVersion);
        writer.Write((int)payload.Length);
        payload.WriteTo(file);
        writer.Flush();
        return file.ToArray();
    }
}
