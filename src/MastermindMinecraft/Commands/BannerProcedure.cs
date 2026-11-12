namespace MastermindMinecraft.Commands;

internal static class BannerProcedure
{
    internal static readonly IReadOnlyList<string> Win = ["you", "win"];
    internal static readonly IReadOnlyList<string> Lose = ["you", "lose"];

    private static readonly IReadOnlyList<IReadOnlyList<string>> Messages = [Win, Lose];

    internal static CommandSequence Build(GameRules rules, IReadOnlyList<string> lines)
    {
        var scale = BoardLayout.BannerScale;
        var commands = new CommandSequence();
        var letterIndex = 0;

        for (var line = 0; line < lines.Count; line++)
        {
            var bottom = BoardLayout.BannerBottomY + (lines.Count - 1 - line) * (PixelFont.Height + 1) * scale;
            var left = BoardLayout.BannerCentreX - PixelFont.Measure(lines[line]) * scale / 2;

            foreach (var letter in lines[line])
            {
                if (letter == ' ')
                {
                    left += (PixelFont.SpaceWidth + PixelFont.Spacing) * scale;
                    continue;
                }

                var block = $"{rules.Colours[letterIndex % rules.Colours.Count].Name}_concrete";
                var glyph = PixelFont.Glyph(letter);

                for (var row = 0; row < PixelFont.Height; row++)
                {
                    var y = bottom + (PixelFont.Height - 1 - row) * scale;

                    foreach (var (start, end) in Runs(glyph[row]))
                    {
                        commands.Describe($"Paint part of letter '{letter}'").Add($"fill {left + start * scale} {y} {BoardLayout.BannerZ} {left + (end + 1) * scale - 1} {y + scale - 1} {BoardLayout.BannerZ} {block}");
                    }
                }

                left += (PixelFont.GlyphWidth(letter) + PixelFont.Spacing) * scale;
                letterIndex++;
            }
        }

        return commands;
    }

    internal static CommandSequence Clear()
    {
        var width = Messages.Max(lines => lines.Max(PixelFont.Measure)) * BoardLayout.BannerScale;
        var height = (Messages.Max(lines => lines.Count) * (PixelFont.Height + 1) - 1) * BoardLayout.BannerScale;
        var minX = BoardLayout.BannerCentreX - width / 2;
        var commands = new CommandSequence();

        commands.Describe("Erase the far-wall text").Add($"fill {minX} {BoardLayout.BannerBottomY} {BoardLayout.BannerZ} {minX + width - 1} {BoardLayout.BannerBottomY + height - 1} {BoardLayout.BannerZ} air");
        return commands;
    }

    private static IEnumerable<(int Start, int End)> Runs(string pixels)
    {
        var start = -1;

        for (var i = 0; i <= pixels.Length; i++)
        {
            var filled = i < pixels.Length && pixels[i] == 'X';

            if (filled && start < 0)
            {
                start = i;
            }
            else if (!filled && start >= 0)
            {
                yield return (start, i - 1);
                start = -1;
            }
        }
    }
}
