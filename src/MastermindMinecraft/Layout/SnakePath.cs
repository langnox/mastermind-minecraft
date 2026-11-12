namespace MastermindMinecraft.Layout;

internal static class SnakePath
{
    internal static IReadOnlyList<(Position Position, Direction Facing)> Lay(Position start, int count, int minZ, int maxZ)
    {
        var positions = Positions(start, minZ, maxZ).Take(count).ToList();
        var result = new List<(Position, Direction)>(count);
        var previous = Direction.South;

        for (var i = 0; i < positions.Count; i++)
        {
            var facing = i + 1 < positions.Count ? DirectionBetween(positions[i], positions[i + 1]) : previous;
            result.Add((positions[i], facing));
            previous = facing;
        }

        return result;
    }

    private static IEnumerable<Position> Positions(Position start, int minZ, int maxZ)
    {
        for (var z = start.Z; z <= maxZ; z++)
        {
            yield return start with { Z = z };
        }

        for (var layer = 1; ; layer++)
        {
            var y = start.Y + layer;

            if (layer % 2 == 1)
            {
                for (var z = maxZ; z >= minZ; z--)
                {
                    yield return start with { Y = y, Z = z };
                }
            }
            else
            {
                for (var z = minZ; z <= maxZ; z++)
                {
                    yield return start with { Y = y, Z = z };
                }
            }
        }
    }

    private static Direction DirectionBetween(Position from, Position to) => (to.X - from.X, to.Y - from.Y, to.Z - from.Z) switch
    {
        (0, -1, 0) => Direction.Down,
        (0, 1, 0) => Direction.Up,
        (0, 0, -1) => Direction.North,
        (0, 0, 1) => Direction.South,
        (-1, 0, 0) => Direction.West,
        (1, 0, 0) => Direction.East,
        _ => throw new InvalidOperationException("Positions are not adjacent.")
    };
}
