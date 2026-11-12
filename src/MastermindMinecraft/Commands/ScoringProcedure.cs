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

        commands.Begin("Copy guess g and code s to h and t");

        for (var k = 0; k < length; k++)
        {
            commands.Describe($"h{k} = g{k}").Add(Operation(Hint(k), "=", Guess(k)));
            commands.Describe($"t{k} = s{k}").Add(Operation(Temp(k), "=", Secret(k)));
        }

        commands.Describe("black = 0").Add(Set(Black, 0));
        commands.Describe("white = 0").Add(Set(White, 0));

        commands.Begin("Black: right colour and place; mark both used");

        for (var k = 0; k < length; k++)
        {
            commands.Describe($"black += 1 when h{k} = t{k}").Add(Add(Black, 1), AreEqual(Hint(k), Temp(k)));
            commands.Describe($"h{k} = -2 (used) when h{k} = t{k}").Add(Set(Hint(k), GuessConsumed), AreEqual(Hint(k), Temp(k)));
            commands.Describe($"t{k} = -1 (used) when h{k} was used").Add(Set(Temp(k), SecretConsumed), Matches(Hint(k), GuessConsumed.ToString()));
        }

        commands.Begin("White: right colour, wrong place; mark used");

        for (var i = 0; i < length; i++)
        {
            commands.Describe($"m = 0: h{i} not matched yet").Add(Set(Match, 0));

            for (var j = 0; j < length; j++)
            {
                var open = Matches(Match, "0");
                var same = AreEqual(Hint(i), Temp(j));
                var matched = Matches(Temp(j), SecretJustMatched.ToString());

                commands.Describe($"white += 1 if h{i} = t{j} and m = 0").Add(Add(White, 1), open, same);
                commands.Describe($"Tag t{j} (-3) if h{i} = t{j} and m = 0").Add(Set(Temp(j), SecretJustMatched), open, same);
                commands.Describe($"m = 1 if t{j} was just tagged").Add(Set(Match, 1), matched);
                commands.Describe($"t{j} = -1 (used) after the tag").Add(Set(Temp(j), SecretConsumed), matched);
            }
        }

        commands.Begin("bw = black + white");
        commands.Describe("bw = black").Add(Operation(BlackWhite, "=", Black));
        commands.Describe("bw += white").Add(Operation(BlackWhite, "+=", White));
        return commands;
    }
}
