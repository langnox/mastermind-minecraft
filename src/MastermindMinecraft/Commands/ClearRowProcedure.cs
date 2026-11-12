namespace MastermindMinecraft.Commands;

internal static class ClearRowProcedure
{
    internal static CommandSequence Build(GameRules rules)
    {
        var commands = new CommandSequence();

        for (var row = 0; row < rules.Guesses; row++)
        {
            commands.Add(ClearSlots(rules, row), Matches(State, Playing.ToString()), Matches(Row, row.ToString()));
        }

        commands.Add(Tell("Row cleared."), Matches(State, Playing.ToString()));
        return commands;
    }

    internal static CommandSequence ClearSlots(GameRules rules, int row)
    {
        var half = rules.CodeLength / 2;
        var commands = new CommandSequence
        {
            $"fill {BoardLayout.Slot(row, 0)} {BoardLayout.Slot(row, half - 1)} air",
            $"fill {BoardLayout.Slot(row, half)} {BoardLayout.Slot(row, rules.CodeLength - 1)} air"
        };
        return commands;
    }
}
