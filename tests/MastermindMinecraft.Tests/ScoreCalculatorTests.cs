namespace MastermindMinecraft.Tests;

public class ScoreCalculatorTests
{
    private const int R = 0;
    private const int B = 1;
    private const int Y = 2;

    public static TheoryData<int[], int[], int, int> Cases => new()
    {
        { [R, R, B, B], [R, B, B, R], 2, 2 },
        { [R, R, B, B], [R, R, B, B], 4, 0 },
        { [R, R, B, B], [B, B, R, R], 0, 4 },
        { [R, R, R, R], [R, R, R, R], 4, 0 },
        { [R, R, R, R], [B, B, B, B], 0, 0 },
        { [R, R, R, B], [B, R, R, R], 2, 2 },
        { [R, B, Y, Y], [Y, Y, Y, R], 1, 2 },
        { [R, R, B, B], [R, R, R, R], 2, 0 },
        { [R, B, B, B], [B, R, R, R], 0, 2 },
        { [R, B, Y, R], [R, R, R, R], 2, 0 }
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Calculates_black_and_white(int[] secret, int[] guess, int black, int white)
    {
        Assert.Equal(new Score(black, white), ScoreCalculator.Calculate(secret, guess));
    }
}
