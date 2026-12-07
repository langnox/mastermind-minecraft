namespace MastermindMinecraft.Tests;

[TestClass]
public sealed class ScoreCalculatorTests
{
    private const int R = 0;
    private const int B = 1;
    private const int Y = 2;

    public static IEnumerable<(int[] Secret, int[] Guess, int Black, int White)> Cases =>
    [
        ([R, R, B, B], [R, B, B, R], 2, 2),
        ([R, R, B, B], [R, R, B, B], 4, 0),
        ([R, R, B, B], [B, B, R, R], 0, 4),
        ([R, R, R, R], [R, R, R, R], 4, 0),
        ([R, R, R, R], [B, B, B, B], 0, 0),
        ([R, R, R, B], [B, R, R, R], 2, 2),
        ([R, B, Y, Y], [Y, Y, Y, R], 1, 2),
        ([R, R, B, B], [R, R, R, R], 2, 0),
        ([R, B, B, B], [B, R, R, R], 0, 2),
        ([R, B, Y, R], [R, R, R, R], 2, 0)
    ];

    [TestMethod]
    [DynamicData(nameof(Cases))]
    public void Calculates_black_and_white(int[] secret, int[] guess, int black, int white)
    {
        Assert.AreEqual(new Score(black, white), ScoreCalculator.Calculate(secret, guess));
    }
}
