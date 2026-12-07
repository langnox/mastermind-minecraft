namespace MastermindMinecraft.Tests;

public class ConcreteLockTests
{
    private static readonly GameRules Rules = GameRules.Standard;
    private static readonly List<string> Submit = [.. new MastermindWorldBuilder(Rules).Procedures().Single(p => p.Control == Control.Submit).Commands];

    [Fact]
    public void Every_colour_in_every_row_is_converted_in_both_halves_when_scored()
    {
        var half = Rules.CodeLength / 2;

        for (var row = 0; row < Rules.Guesses; row++)
        {
            foreach (var colour in Rules.Colours)
            {
                var gate = $"execute if score filled mm matches {Rules.CodeLength} if score row mm matches {row} run fill";
                var left = $"{gate} {BoardLayout.Slot(row, 0)} {BoardLayout.Slot(row, half - 1)} {colour.Name}_concrete replace {colour.Wool}";
                var right = $"{gate} {BoardLayout.Slot(row, half)} {BoardLayout.Slot(row, Rules.CodeLength - 1)} {colour.Name}_concrete replace {colour.Wool}";

                Assert.Single(Submit, left);
                Assert.Single(Submit, right);
            }
        }
    }

    [Fact]
    public void Lock_runs_before_the_row_advances_and_never_touches_peg_concrete()
    {
        var advance = Submit.FindIndex(command => command.StartsWith("execute if score m mm matches 3 run scoreboard players add row mm 1"));
        var locks = Submit.Select((command, index) => (command, index)).Where(x => x.command.Contains("_concrete replace ")).ToList();

        Assert.Equal(Rules.Guesses * Rules.Colours.Count * 2, locks.Count);
        Assert.All(locks, x => Assert.True(x.index < advance));
        Assert.All(locks, x => Assert.DoesNotContain("black", x.command));
        Assert.All(locks, x => Assert.DoesNotContain("white", x.command));
    }
}
