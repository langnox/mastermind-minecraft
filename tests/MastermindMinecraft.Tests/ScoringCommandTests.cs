namespace MastermindMinecraft.Tests;

[TestClass]
public sealed class ScoringCommandTests
{
    private static readonly GameRules Rules = GameRules.Standard;

    [TestMethod]
    public void Scoring_commands_match_calculator_for_every_secret_and_guess()
    {
        var simulator = new ScoreboardSimulator(ScoringProcedure.Build(Rules));
        var secretIndices = Enumerable.Range(0, Rules.CodeLength).Select(k => simulator.Index(Scoreboard.Secret(k))).ToArray();
        var guessIndices = Enumerable.Range(0, Rules.CodeLength).Select(k => simulator.Index(Scoreboard.Guess(k))).ToArray();
        var black = simulator.Index(Scoreboard.Black);
        var white = simulator.Index(Scoreboard.White);
        var blackWhite = simulator.Index(Scoreboard.BlackWhite);
        var scores = simulator.NewState();
        var count = (int)Math.Pow(Rules.Colours.Count, Rules.CodeLength);
        var secret = new int[Rules.CodeLength];
        var guess = new int[Rules.CodeLength];

        for (var s = 0; s < count; s++)
        {
            Decode(s, secret);

            for (var g = 0; g < count; g++)
            {
                Decode(g, guess);

                for (var k = 0; k < Rules.CodeLength; k++)
                {
                    scores[secretIndices[k]] = secret[k];
                    scores[guessIndices[k]] = guess[k];
                }

                simulator.Run(scores);

                var expected = ScoreCalculator.Calculate(secret, guess);

                (scores[black], scores[white], scores[blackWhite]).Should().Be(
                    (expected.Black, expected.White, expected.Black + expected.White),
                    "secret {0} guess {1}",
                    secret,
                    guess);
            }
        }
    }

    [TestMethod]
    public void Gated_scoring_commands_behave_the_same()
    {
        var gated = ScoringProcedure.Build(Rules).When(Scoreboard.Matches(Scoreboard.Filled, "4"));
        var simulator = new ScoreboardSimulator(gated);
        var filled = simulator.Index(Scoreboard.Filled);
        var black = simulator.Index(Scoreboard.Black);
        var white = simulator.Index(Scoreboard.White);
        var scores = simulator.NewState();
        int[] secret = [0, 0, 1, 1];
        int[] guess = [0, 1, 1, 0];

        for (var k = 0; k < 4; k++)
        {
            scores[simulator.Index(Scoreboard.Secret(k))] = secret[k];
            scores[simulator.Index(Scoreboard.Guess(k))] = guess[k];
        }

        scores[filled] = 4;
        simulator.Run(scores);

        (scores[black], scores[white]).Should().Be((2, 2));
    }

    private static void Decode(int value, int[] code)
    {
        for (var k = 0; k < code.Length; k++)
        {
            code[k] = value % Rules.Colours.Count;
            value /= Rules.Colours.Count;
        }
    }
}
