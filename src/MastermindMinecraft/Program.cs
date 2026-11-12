var builder = new MastermindWorldBuilder(GameRules.Standard);
var world = builder.Build();
var outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "output");

Directory.CreateDirectory(outputDirectory);

foreach (var (control, commands) in builder.Procedures())
{
    Console.WriteLine($"{control}: {commands.Count} commands");
}

Console.WriteLine(McWorldWriter.Write(outputDirectory, "Mastermind", world, builder.Layout.Spawn));
