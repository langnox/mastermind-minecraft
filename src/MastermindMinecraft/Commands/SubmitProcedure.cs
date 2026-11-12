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
        var commands = new CommandSequence
        {
            Tell("Checking guess..."),
            Set(Filled, 0),
            Set(Match, 0),
            ReadRow(rules)
        };

        var complete = Matches(Filled, length.ToString());
        var playing = Matches(State, Playing.ToString());

        commands.Add(Tell("Press New game first."), $"unless score {State} {Objective} matches {Playing}");
        commands.Add(Tell($"Fill all {NumberWord(length)} slots."), playing, $"unless score {Filled} {Objective} matches {length}");

        commands.Add(ScoringProcedure.Build(rules), complete);
        commands.Add(Operation(Shown, "=", Row), complete);
        commands.Add(Add(Shown, 1), complete);
        commands.Add(Tell("Row ", Value(Shown), ": ", Value(Black), " black, ", Value(White), " white"), complete);
        commands.Add(ShowFeedback(rules, layout), complete);

        commands.Add(Set(Match, Advance), complete);
        commands.Add(Set(Match, Lose), complete, Matches(Row, lastRow.ToString()));
        commands.Add(Set(Match, Win), complete, Matches(Black, length.ToString()));

        var won = Matches(Match, Win.ToString());
        var lost = Matches(Match, Lose.ToString());
        var advance = Matches(Match, Advance.ToString());

        commands.Add(Set(State, Scoreboard.Won), won);
        commands.Add(Tell("You won in ", Value(Shown), " guesses!"), won);
        commands.Add(BannerProcedure.Build(rules, BannerProcedure.Win), won);
        commands.Add(Set(State, Scoreboard.Lost), lost);
        commands.Add(BannerProcedure.Build(rules, BannerProcedure.Lose), lost);
        commands.Add(Tell("Out of guesses. The code is revealed above."), lost);
        commands.Add(RevealSecret(rules, layout), Matches(Match, $"{Win}..{Lose}"));

        for (var row = 0; row < lastRow; row++)
        {
            commands.Add(SwapBases(rules, row), advance, Matches(Row, row.ToString()));
        }

        commands.Add(Add(Row, 1), advance);
        commands.Add(Operation(Shown, "=", Row), advance);
        commands.Add(Add(Shown, 1), advance);
        commands.Add(Tell("Row ", Value(Shown), " is active."), advance);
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

        for (var k = 0; k < rules.CodeLength; k++)
        {
            commands.Add(Set(Guess(k), NoColour));
        }

        for (var row = 0; row < rules.Guesses; row++)
        {
            for (var k = 0; k < rules.CodeLength; k++)
            {
                for (var colour = 0; colour < rules.Colours.Count; colour++)
                {
                    commands.Add(Set(Guess(k), colour), Matches(Row, row.ToString()), $"if block {BoardLayout.Slot(row, k)} {rules.Colours[colour].Wool}");
                }
            }
        }

        for (var k = 0; k < rules.CodeLength; k++)
        {
            commands.Add(Add(Filled, 1), Matches(State, Playing.ToString()), Matches(Guess(k), "0.."));
        }

        return commands;
    }

    private static CommandSequence ShowFeedback(GameRules rules, BoardLayout layout)
    {
        var commands = new CommandSequence();

        for (var row = 0; row < rules.Guesses; row++)
        {
            for (var cell = 0; cell < rules.CodeLength; cell++)
            {
                var position = layout.Feedback(row, cell);
                var onRow = Matches(Row, row.ToString());

                commands.Add($"setblock {position} {rules.BlackPeg}", onRow, Matches(Black, $"{cell + 1}.."));
                commands.Add($"setblock {position} {rules.WhitePeg}", onRow, Matches(Black, $"..{cell}"), Matches(BlackWhite, $"{cell + 1}.."));
            }
        }

        return commands;
    }

    private static CommandSequence RevealSecret(GameRules rules, BoardLayout layout)
    {
        var commands = new CommandSequence();

        for (var k = 0; k < rules.CodeLength; k++)
        {
            for (var colour = 0; colour < rules.Colours.Count; colour++)
            {
                commands.Add($"setblock {layout.Reveal(k)} {rules.Colours[colour].Wool}", Matches(Secret(k), colour.ToString()));
            }
        }

        return commands;
    }

    private static CommandSequence SwapBases(GameRules rules, int row)
    {
        var commands = new CommandSequence();

        for (var k = 0; k < rules.CodeLength; k++)
        {
            commands.Add($"setblock {BoardLayout.Base(row, k)} {NewGameProcedure.InactiveBase}");
        }

        for (var k = 0; k < rules.CodeLength; k++)
        {
            commands.Add($"setblock {BoardLayout.Base(row + 1, k)} {NewGameProcedure.ActiveBase}");
        }

        return commands;
    }
}
