namespace MastermindMinecraft.Commands;

internal static class ScoringProcedure
{
    private const int GuessConsumed = -2;
    private const int SecretConsumed = -1;
    private const int SecretJustMatched = -3;

    internal static CommandSequence Build(GameRules rules)
    {
        var length = rules.CodeLength;
        var commands = new CommandSequence();

        for (var k = 0; k < length; k++)
        {
            commands.Add(Operation(Hint(k), "=", Guess(k)));
            commands.Add(Operation(Temp(k), "=", Secret(k)));
        }

        commands.Add(Set(Black, 0));
        commands.Add(Set(White, 0));

        for (var k = 0; k < length; k++)
        {
            commands.Add(Add(Black, 1), AreEqual(Hint(k), Temp(k)));
            commands.Add(Set(Hint(k), GuessConsumed), AreEqual(Hint(k), Temp(k)));
            commands.Add(Set(Temp(k), SecretConsumed), Matches(Hint(k), GuessConsumed.ToString()));
        }

        for (var i = 0; i < length; i++)
        {
            commands.Add(Set(Match, 0));

            for (var j = 0; j < length; j++)
            {
                var open = Matches(Match, "0");
                var same = AreEqual(Hint(i), Temp(j));
                var matched = Matches(Temp(j), SecretJustMatched.ToString());

                commands.Add(Add(White, 1), open, same);
                commands.Add(Set(Temp(j), SecretJustMatched), open, same);
                commands.Add(Set(Match, 1), matched);
                commands.Add(Set(Temp(j), SecretConsumed), matched);
            }
        }

        commands.Add(Operation(BlackWhite, "=", Black));
        commands.Add(Operation(BlackWhite, "+=", White));
        return commands;
    }
}
