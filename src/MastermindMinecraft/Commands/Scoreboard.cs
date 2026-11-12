namespace MastermindMinecraft.Commands;

internal static class Scoreboard
{
    internal const string Objective = "mm";

    internal const string Row = "row";
    internal const string State = "state";
    internal const string Black = "black";
    internal const string White = "white";
    internal const string BlackWhite = "bw";
    internal const string Match = "m";
    internal const string Filled = "filled";
    internal const string Shown = "shown";

    internal const int Idle = 0;
    internal const int Playing = 1;
    internal const int Won = 2;
    internal const int Lost = 3;

    internal static string Secret(int index) => $"s{index}";

    internal static string Guess(int index) => $"g{index}";

    internal static string Hint(int index) => $"h{index}";

    internal static string Temp(int index) => $"t{index}";

    internal static string Set(string player, int value) => $"scoreboard players set {player} {Objective} {value}";

    internal static string Add(string player, int value) => $"scoreboard players add {player} {Objective} {value}";

    internal static string Operation(string target, string operation, string source) =>
        $"scoreboard players operation {target} {Objective} {operation} {source} {Objective}";

    internal static string Matches(string player, string range) => $"if score {player} {Objective} matches {range}";

    internal static string AreEqual(string left, string right) => $"if score {left} {Objective} = {right} {Objective}";

    internal static string Tell(params object[] parts) =>
        $$"""tellraw @a {"rawtext":[{{string.Join(',', parts.Select(Part))}}]}""";

    internal static ScoreText Value(string player) => new(player);

    private static string Part(object part) => part switch
    {
        ScoreText score => $$$"""{"score":{"name":"{{{score.Player}}}","objective":"{{{Objective}}}"}}""",
        string text => $$$"""{"text":"{{{text}}}"}""",
        _ => throw new ArgumentException("Unsupported message part.", nameof(part))
    };
}

internal readonly record struct ScoreText(string Player);
