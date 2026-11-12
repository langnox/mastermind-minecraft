namespace MastermindMinecraft.Game;

internal readonly record struct Score(int Black, int White);

internal static class ScoreCalculator
{
    internal static Score Calculate(IReadOnlyList<int> secret, IReadOnlyList<int> guess)
    {
        var black = 0;
        var remainingSecret = new Dictionary<int, int>();
        var remainingGuess = new List<int>();

        for (var i = 0; i < secret.Count; i++)
        {
            if (secret[i] == guess[i])
            {
                black++;
                continue;
            }

            remainingSecret[secret[i]] = remainingSecret.GetValueOrDefault(secret[i]) + 1;
            remainingGuess.Add(guess[i]);
        }

        var white = 0;

        foreach (var colour in remainingGuess)
        {
            if (remainingSecret.GetValueOrDefault(colour) > 0)
            {
                white++;
                remainingSecret[colour]--;
            }
        }

        return new Score(black, white);
    }
}
