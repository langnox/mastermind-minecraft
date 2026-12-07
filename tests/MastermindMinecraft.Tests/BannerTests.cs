namespace MastermindMinecraft.Tests;

[TestClass]
public sealed partial class BannerTests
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

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public void Outcome_banner_is_generated_and_gated(int outcome)
    {
        var fills = Fills(outcome);

        Assert.IsNotEmpty(fills);
        foreach (var fill in fills)
        {
            Assert.EndsWith("_concrete", fill.Block);
        }
        Assert.IsTrue(fills.Select(fill => fill.Block).Distinct().Count() >= 4);
        Assert.IsFalse(Fills(1).ToHashSet().SetEquals(Fills(2)));
    }

    [TestMethod]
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
                Assert.AreEqual(expected, actual);
            }
        }

        foreach (var (x, y) in filled)
        {
            Assert.IsInRange(BoardLayout.TickMinX, BoardLayout.TickMaxX, x);
            Assert.IsGreaterThanOrEqualTo(BoardLayout.BannerBottomY, y);
        }
        Assert.IsInRange(BoardLayout.TickMinZ, BoardLayout.TickMaxZ, BoardLayout.BannerZ);
    }

    [TestMethod]
    public void New_game_clears_the_banner_area()
    {
        var clear = Procedure(Control.NewGame).Single(command => command.StartsWith($"fill ") && command.EndsWith($" {BoardLayout.BannerZ} air"));
        var numbers = Numbers().Matches(clear).Select(match => int.Parse(match.Value)).ToArray();
        var allFills = Fills(1).Concat(Fills(2)).ToList();

        Assert.IsTrue(numbers[0] <= allFills.Min(fill => fill.MinX));
        Assert.IsTrue(numbers[3] >= allFills.Max(fill => fill.MaxX));
        Assert.IsTrue(numbers[1] <= allFills.Min(fill => fill.MinY));
        Assert.IsTrue(numbers[4] >= allFills.Max(fill => fill.MaxY));
        Assert.Contains(command => command.StartsWith("tickingarea add -16 "), Procedure(Control.NewGame));
    }
}
