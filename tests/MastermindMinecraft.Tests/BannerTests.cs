namespace MastermindMinecraft.Tests;

public partial class BannerTests
{
    private static readonly MastermindWorldBuilder Builder = new(GameRules.Standard);

    [GeneratedRegex(@"^execute if score m mm matches (\d) run fill (-?\d+) (-?\d+) (-?\d+) (-?\d+) (-?\d+) (-?\d+) (\w+)$")]
    private static partial Regex GatedFill();

    [GeneratedRegex(@"-?\d+")]
    private static partial Regex Numbers();

    private static CommandSequence Procedure(Control control) => Builder.Procedures().Single(p => p.Control == control).Commands;

    private static List<(int MinX, int MinY, int MaxX, int MaxY, int Z, string Block)> Fills(int outcome) =>
        [.. Procedure(Control.Submit)
            .Select(command => GatedFill().Match(command))
            .Where(match => match.Success && match.Groups[1].Value == outcome.ToString() && match.Groups[4].Value == BoardLayout.BannerZ.ToString())
            .Select(match => (
                int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value),
                int.Parse(match.Groups[5].Value), int.Parse(match.Groups[6].Value),
                int.Parse(match.Groups[4].Value), match.Groups[8].Value))];

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void Outcome_banner_is_generated_and_gated(int outcome)
    {
        var fills = Fills(outcome);

        Assert.NotEmpty(fills);
        Assert.All(fills, fill => Assert.EndsWith("_concrete", fill.Block));
        Assert.True(fills.Select(fill => fill.Block).Distinct().Count() >= 4);
        Assert.NotEqual(Fills(1).ToHashSet(), [.. Fills(2)]);
    }

    [Fact]
    public void Banner_reads_left_to_right_and_stays_in_ticking_area()
    {
        var scale = BoardLayout.BannerScale;
        var filled = Fills(1).SelectMany(fill =>
            from x in Enumerable.Range(fill.MinX, fill.MaxX - fill.MinX + 1)
            from y in Enumerable.Range(fill.MinY, fill.MaxY - fill.MinY + 1)
            select (x, y)).ToHashSet();

        var left = BoardLayout.BannerCentreX - PixelFont.Measure("you") * scale / 2;
        var bottom = BoardLayout.BannerBottomY + (PixelFont.Height + 1) * scale;
        var glyph = PixelFont.Glyph('y');

        for (var row = 0; row < PixelFont.Height; row++)
        {
            for (var column = 0; column < glyph[row].Length; column++)
            {
                var expected = glyph[row][column] == 'X';
                var actual = filled.Contains((left + column * scale, bottom + (PixelFont.Height - 1 - row) * scale));
                Assert.Equal(expected, actual);
            }
        }

        Assert.All(filled, block =>
        {
            Assert.InRange(block.x, BoardLayout.TickMinX, BoardLayout.TickMaxX);
            Assert.True(block.y >= BoardLayout.BannerBottomY);
        });
        Assert.InRange(BoardLayout.BannerZ, BoardLayout.TickMinZ, BoardLayout.TickMaxZ);
    }

    [Fact]
    public void New_game_clears_the_banner_area()
    {
        var clear = Procedure(Control.NewGame).Single(command => command.StartsWith($"fill ") && command.EndsWith($" {BoardLayout.BannerZ} air"));
        var numbers = Numbers().Matches(clear).Select(match => int.Parse(match.Value)).ToArray();
        var allFills = Fills(1).Concat(Fills(2)).ToList();

        Assert.True(numbers[0] <= allFills.Min(fill => fill.MinX));
        Assert.True(numbers[3] >= allFills.Max(fill => fill.MaxX));
        Assert.True(numbers[1] <= allFills.Min(fill => fill.MinY));
        Assert.True(numbers[4] >= allFills.Max(fill => fill.MaxY));
        Assert.Contains(Procedure(Control.NewGame), command => command.StartsWith("tickingarea add -16 "));
    }
}
