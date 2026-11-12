namespace MastermindMinecraft.Commands;

internal static class PixelFont
{
    internal const int Height = 8;
    internal const int Spacing = 1;
    internal const int SpaceWidth = 3;

    private static readonly Dictionary<char, string[]> Glyphs = new()
    {
        ['y'] = [
            ".....",
            ".....",
            "X...X",
            "X...X",
            "X...X",
            ".XXXX",
            "....X",
            "XXXX."],
        ['o'] = [
            "....",
            "....",
            ".XX.",
            "X..X",
            "X..X",
            "X..X",
            ".XX.",
            "...."],
        ['u'] = [
            "....",
            "....",
            "X..X",
            "X..X",
            "X..X",
            "X..X",
            ".XXX",
            "...."],
        ['w'] = [
            ".....",
            ".....",
            "X...X",
            "X...X",
            "X.X.X",
            "X.X.X",
            ".X.X.",
            "....."],
        ['i'] = [
            ".",
            "X",
            ".",
            "X",
            "X",
            "X",
            "X",
            "."],
        ['n'] = [
            "....",
            "....",
            "XXX.",
            "X..X",
            "X..X",
            "X..X",
            "X..X",
            "...."],
        ['l'] = [
            "X.",
            "X.",
            "X.",
            "X.",
            "X.",
            "X.",
            "XX",
            ".."],
        ['s'] = [
            "....",
            "....",
            ".XXX",
            "X...",
            ".XX.",
            "...X",
            "XXX.",
            "...."],
        ['e'] = [
            "....",
            "....",
            ".XX.",
            "X..X",
            "XXXX",
            "X...",
            ".XXX",
            "...."]
    };

    internal static IReadOnlyList<string> Glyph(char letter) => Glyphs[letter];

    internal static int GlyphWidth(char letter) => letter == ' ' ? SpaceWidth : Glyphs[letter][0].Length;

    internal static int Measure(string text) => text.Sum(GlyphWidth) + (text.Length - 1) * Spacing;
}
