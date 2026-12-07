namespace MastermindMinecraft.Commands;

internal static class SubmitProcedure
{
    private const int NoColour = -1;
    private const int Win = 1;
    private const int Lose = 2;
    private const int Advance = 3;

    internal static CommandSequence Build(GameRules rules, BoardLayout layout)
    {
        var length = rules.CodeLength;
        var lastRow = rules.Guesses - 1;
        var commands = new CommandSequence();

        commands.Begin("Announce; clear flags filled and m");
        commands.Describe("Chat: checking guess").Add(Tell("Checking guess..."));
        commands.Describe("filled = 0").Add(Set(Filled, 0));
        commands.Describe("m = 0").Add(Set(Match, 0));
        commands.Add(ReadRow(rules));

        var complete = Matches(Filled, length.ToString());
        var playing = Matches(State, Playing.ToString());

        commands.Begin("Warn if idle or row not full");
        commands.Describe("Chat: game not started").Add(Tell("Press New game first."), $"unless score {State} {Objective} matches {Playing}");
        commands.Describe("Chat: row not full").Add(Tell($"Fill all {NumberWord(length)} slots."), playing, $"unless score {Filled} {Objective} matches {length}");

        commands.Add(ScoringProcedure.Build(rules), complete);
        commands.Begin("Print the row score in chat");
        commands.Describe("shown = row (for display)").Add(Operation(Shown, "=", Row), complete);
        commands.Describe("shown += 1 (rows count from 1)").Add(Add(Shown, 1), complete);
        commands.Describe("Chat: black and white counts").Add(Tell("Row ", Value(Shown), ": ", Value(Black), " black, ", Value(White), " white"), complete);
        commands.Add(ShowFeedback(rules, layout), complete);

        commands.Begin("m: 1 win, 2 lose, 3 next row");
        commands.Describe("m = 3: go to the next row").Add(Set(Match, Advance), complete);
        commands.Describe("m = 2 when this was the last row").Add(Set(Match, Lose), complete, Matches(Row, lastRow.ToString()));
        commands.Describe($"m = 1 when black = {length}").Add(Set(Match, Win), complete, Matches(Black, length.ToString()));

        var won = Matches(Match, Win.ToString());
        var lost = Matches(Match, Lose.ToString());
        var advance = Matches(Match, Advance.ToString());

        commands.Begin("Lock scored row: wool becomes concrete");
        var half = length / 2;
        for (var row = 0; row <= lastRow; row++)
        {
            foreach (var colour in rules.Colours)
            {
                var concrete = $"{colour.Name}_concrete";
                var rowCondition = Matches(Row, row.ToString());
                commands.Describe($"Row {row + 1} slots 1-{half}: {colour.Name} wool to concrete").Add($"fill {BoardLayout.Slot(row, 0)} {BoardLayout.Slot(row, half - 1)} {concrete} replace {colour.Wool}", complete, rowCondition);
                commands.Describe($"Row {row + 1} slots {half + 1}-{length}: {colour.Name} wool to concrete").Add($"fill {BoardLayout.Slot(row, half)} {BoardLayout.Slot(row, length - 1)} {concrete} replace {colour.Wool}", complete, rowCondition);
            }
        }

        commands.Begin("Win: state = won, say so");
        commands.Describe("state = won").Add(Set(State, Scoreboard.Won), won);
        commands.Describe("Chat: won in shown guesses").Add(Tell("You won in ", Value(Shown), " guesses!"), won);
        commands.Begin("Draw 'you win' on the far wall");
        commands.Add(BannerProcedure.Build(rules, BannerProcedure.Win), won);
        commands.Begin("Lose: state = lost, say so");
        commands.Describe("state = lost").Add(Set(State, Scoreboard.Lost), lost);
        commands.Describe("Chat: out of guesses").Add(Tell("Out of guesses. The code is revealed above."), lost);
        commands.Begin("Draw 'you lose' on the far wall");
        commands.Add(BannerProcedure.Build(rules, BannerProcedure.Lose), lost);
        commands.Add(RevealSecret(rules, layout), Matches(Match, $"{Win}..{Lose}"));

        for (var row = 0; row < lastRow; row++)
        {
            commands.Begin($"Row {row + 1} done: gold base moves to row {row + 2}");
            commands.Add(SwapBases(rules, row), advance, Matches(Row, row.ToString()));
        }

        commands.Begin("Add 1 to row and announce it");
        commands.Describe("row += 1").Add(Add(Row, 1), advance);
        commands.Describe("shown = row").Add(Operation(Shown, "=", Row), advance);
        commands.Describe("shown += 1").Add(Add(Shown, 1), advance);
        commands.Describe("Chat: next row is active").Add(Tell("Row ", Value(Shown), " is active."), advance);
        return commands;
    }

    private static string NumberWord(int number) => number switch
    {
        3 => "three",
        4 => "four",
        5 => "five",
        _ => number.ToString()
    };

    private static CommandSequence ReadRow(GameRules rules)
    {
        var commands = new CommandSequence();

        commands.Begin("Mark g0..g3 empty (-1)");

        for (var k = 0; k < rules.CodeLength; k++)
        {
            commands.Describe($"g{k} = -1 (slot empty)").Add(Set(Guess(k), NoColour));
        }

        for (var row = 0; row < rules.Guesses; row++)
        {
            commands.Begin($"Read row {row + 1} wool into g0..g3");

            for (var k = 0; k < rules.CodeLength; k++)
            {
                for (var colour = 0; colour < rules.Colours.Count; colour++)
                {
                    commands.Describe($"If slot {k + 1} is {rules.Colours[colour].Name} wool, g{k} = {colour}").Add(Set(Guess(k), colour), Matches(Row, row.ToString()), $"if block {BoardLayout.Slot(row, k)} {rules.Colours[colour].Wool}");
                }
            }
        }

        commands.Begin("Count slots holding wool in filled");

        for (var k = 0; k < rules.CodeLength; k++)
        {
            commands.Describe($"filled += 1 if g{k} holds wool").Add(Add(Filled, 1), Matches(State, Playing.ToString()), Matches(Guess(k), "0.."));
        }

        return commands;
    }

    private static CommandSequence ShowFeedback(GameRules rules, BoardLayout layout)
    {
        var commands = new CommandSequence();

        for (var row = 0; row < rules.Guesses; row++)
        {
            commands.Begin($"Show row {row + 1} pegs on the wall");

            for (var cell = 0; cell < rules.CodeLength; cell++)
            {
                var position = layout.Feedback(row, cell);
                var onRow = Matches(Row, row.ToString());

                commands.Describe($"Cell {cell + 1}: black peg if black >= {cell + 1}").Add($"setblock {position} {rules.BlackPeg}", onRow, Matches(Black, $"{cell + 1}.."));
                commands.Describe($"Cell {cell + 1}: white peg if no black here").Add($"setblock {position} {rules.WhitePeg}", onRow, Matches(Black, $"..{cell}"), Matches(BlackWhite, $"{cell + 1}.."));
            }
        }

        return commands;
    }

    private static CommandSequence RevealSecret(GameRules rules, BoardLayout layout)
    {
        var commands = new CommandSequence();

        commands.Begin("Reveal secret s0..s3 above board");
        for (var k = 0; k < rules.CodeLength; k++)
        {
            for (var colour = 0; colour < rules.Colours.Count; colour++)
            {
                commands.Describe($"If s{k} = {colour}, reveal {rules.Colours[colour].Name} wool").Add($"setblock {layout.Reveal(k)} {rules.Colours[colour].Wool}", Matches(Secret(k), colour.ToString()));
            }
        }

        return commands;
    }

    private static CommandSequence SwapBases(GameRules rules, int row)
    {
        var commands = new CommandSequence();

        for (var k = 0; k < rules.CodeLength; k++)
        {
            commands.Describe($"Slot {k + 1} base of row {row + 1}: gray").Add($"setblock {BoardLayout.Base(row, k)} {NewGameProcedure.InactiveBase}");
        }

        for (var k = 0; k < rules.CodeLength; k++)
        {
            commands.Describe($"Slot {k + 1} base of row {row + 2}: gold").Add($"setblock {BoardLayout.Base(row + 1, k)} {NewGameProcedure.ActiveBase}");
        }

        return commands;
    }
}
