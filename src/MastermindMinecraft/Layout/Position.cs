namespace MastermindMinecraft.Layout;

internal readonly record struct Position(int X, int Y, int Z)
{
    internal Position Offset(int x = 0, int y = 0, int z = 0) => new(X + x, Y + y, Z + z);

    internal Position Step(Direction direction) => direction switch
    {
        Direction.Down => Offset(y: -1),
        Direction.Up => Offset(y: 1),
        Direction.North => Offset(z: -1),
        Direction.South => Offset(z: 1),
        Direction.West => Offset(x: -1),
        Direction.East => Offset(x: 1),
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public override string ToString() => $"{X} {Y} {Z}";
}
