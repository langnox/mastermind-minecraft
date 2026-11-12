namespace MastermindMinecraft.Commands;

internal static class ClearRowProcedure
{
    internal static CommandSequence Build(GameRules rules)
    {
        var commands = new CommandSequence();

        for (var row = 0; row < rules.Guesses; row++)
        {
            commands.Begin($"If row {row + 1} is active, empty its slots");
            commands.Add(ClearSlots(rules, row), Matches(State, Playing.ToString()), Matches(Row, row.ToString()));
        }

        commands.Begin("Tell the player row was cleared");
        commands.Describe("Chat: row cleared").Add(Tell("Row cleared."), Matches(State, Playing.ToString()));
        return commands;
    }

    internal static CommandSequence ClearSlots(GameRules rules, int row)
    {
        var half = rules.CodeLength / 2;
        var commands = new CommandSequence();

        commands.Describe($"Empty slots 1-{half} of row {row + 1}").Add($"fill {BoardLayout.Slot(row, 0)} {BoardLayout.Slot(row, half - 1)} air");
        commands.Describe($"Empty slots {half + 1}-{rules.CodeLength} of row {row + 1}").Add($"fill {BoardLayout.Slot(row, half)} {BoardLayout.Slot(row, rules.CodeLength - 1)} air");
        return commands;
    }
}
