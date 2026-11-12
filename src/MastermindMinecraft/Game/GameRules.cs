namespace MastermindMinecraft.Game;

internal sealed record Colour(string Name)
{
    internal string Wool => $"{Name}_wool";
}

internal sealed record GameRules(int CodeLength, IReadOnlyList<Colour> Colours, int Guesses, string BlackPeg, string WhitePeg)
{
    internal static GameRules Standard { get; } = new(
        4,
        [new("red"), new("orange"), new("yellow"), new("lime"), new("blue"), new("purple")],
        10,
        "black_concrete",
        "white_concrete");
}
