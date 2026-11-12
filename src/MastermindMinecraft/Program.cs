var world = Path.Combine("output", "Mastermind");
Directory.CreateDirectory(world);

var level = new NbtCompound("")
{
    new NbtInt("StorageVersion", 10),
    new NbtInt("NetworkVersion", 800),
    new NbtString("LevelName", "Mastermind"),
    new NbtInt("Generator", 2)
};

using var nbt = new MemoryStream();
new NbtFile(level, NbtFlavor.Bedrock).SaveToStream(nbt, NbtCompression.None);

using (var file = File.Create(Path.Combine(world, "level.dat")))
using (var writer = new BinaryWriter(file))
{
    writer.Write(10);
    writer.Write((int)nbt.Length);
    writer.Write(nbt.ToArray());
}

File.Delete(world + ".mcworld");
ZipFile.CreateFromDirectory(world, world + ".mcworld");
Console.WriteLine(Path.GetFullPath(world + ".mcworld"));
