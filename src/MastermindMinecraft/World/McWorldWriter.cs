namespace MastermindMinecraft.World;

internal static class McWorldWriter
{
    internal static string Write(string outputDirectory, string levelName, WorldBlocks world, Position spawn)
    {
        var folder = Path.Combine(outputDirectory, levelName);
        var archive = folder + ".mcworld";

        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }

        var database = Path.Combine(folder, "db");
        Directory.CreateDirectory(database);

        File.WriteAllBytes(Path.Combine(folder, "level.dat"), LevelDat.Build(levelName, spawn));
        File.WriteAllText(Path.Combine(folder, "levelname.txt"), levelName);
        LevelDbWriter.Write(database, ChunkEncoder.Encode(world));

        if (File.Exists(archive))
        {
            File.Delete(archive);
        }

        ZipFile.CreateFromDirectory(folder, archive);
        return archive;
    }
}
