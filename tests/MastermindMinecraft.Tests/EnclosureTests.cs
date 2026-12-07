namespace MastermindMinecraft.Tests;

public class EnclosureTests
{
    private static readonly MastermindWorldBuilder Builder = new(GameRules.Standard);
    private static readonly WorldBlocks World = Builder.Build();
    private static readonly BoardLayout Layout = Builder.Layout;

    private static bool IsBarrier(int x, int y, int z) =>
        World.Placed.TryGetValue(new Position(x, y, z), out var block) && block.Name == "minecraft:barrier";

    [Fact]
    public void Ring_is_closed_at_every_height_and_rises_above_the_ladder()
    {
        var ladderTop = BoardLayout.RowY(GameRules.Standard.Guesses - 1);

        Assert.True(Layout.EnclosureTopY >= ladderTop + 2);
        Assert.True(Layout.EnclosureTopY >= Layout.TopY + 2);

        for (var y = BoardLayout.BottomY; y <= Layout.EnclosureTopY; y++)
        {
            for (var x = BoardLayout.EnclosureMinX; x <= BoardLayout.EnclosureMaxX; x++)
            {
                Assert.True(IsBarrier(x, y, BoardLayout.EnclosureMinZ));
                Assert.True(IsBarrier(x, y, BoardLayout.EnclosureMaxZ));
            }

            for (var z = BoardLayout.EnclosureMinZ; z <= BoardLayout.EnclosureMaxZ; z++)
            {
                Assert.True(IsBarrier(BoardLayout.EnclosureMinX, y, z));
                Assert.True(IsBarrier(BoardLayout.EnclosureMaxX, y, z));
            }
        }

        Assert.False(IsBarrier(BoardLayout.EnclosureMinX, Layout.EnclosureTopY + 1, 0));
    }

    [Fact]
    public void Barriers_stay_clear_of_the_play_area()
    {
        var inside = World.Placed.Where(entry => entry.Value.Name == "minecraft:barrier")
            .Select(entry => entry.Key)
            .Where(p => p.X > BoardLayout.EnclosureMinX && p.X < BoardLayout.EnclosureMaxX && p.Z > BoardLayout.EnclosureMinZ && p.Z < BoardLayout.EnclosureMaxZ);

        Assert.Empty(inside);

        var spawn = Layout.Spawn;
        Assert.InRange(spawn.X, BoardLayout.EnclosureMinX + 1, BoardLayout.EnclosureMaxX - 1);
        Assert.InRange(spawn.Z, BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1);

        foreach (var control in Enum.GetValues<Control>())
        {
            Assert.InRange(BoardLayout.Button(control).Z, BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1);
        }

        Assert.All(World.CommandBlocks.Keys, p => Assert.InRange(p.Z, BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1));
        Assert.All(World.CommandBlocks.Keys, p => Assert.InRange(p.X, BoardLayout.EnclosureMinX + 1, BoardLayout.EnclosureMaxX - 1));
    }

    [Fact]
    public void Floor_covers_platform_and_ring_and_board_has_room()
    {
        for (var x = BoardLayout.EnclosureMinX; x <= BoardLayout.EnclosureMaxX; x++)
        {
            for (var z = BoardLayout.EnclosureMinZ; z <= BoardLayout.EnclosureMaxZ; z++)
            {
                Assert.Equal("minecraft:polished_andesite", World.Placed[new Position(x, BoardLayout.FloorY, z)].Name);
            }
        }

        var spawn = Layout.Spawn;
        Assert.True(spawn.Z - BoardLayout.EnclosureMinZ >= 20);
        Assert.True(BoardLayout.MinX - BoardLayout.EnclosureMinX >= 8);
        Assert.True(BoardLayout.EnclosureMaxX - Layout.MaxX >= 8);
        Assert.True(BoardLayout.BannerZ < BoardLayout.EnclosureMinZ);
        Assert.True(spawn.Z < BoardLayout.WallZ);
    }

    [Fact]
    public void Floor_exists_only_inside_the_ring_footprint()
    {
        var floor = World.Placed.Where(entry => entry.Key.Y == BoardLayout.FloorY).ToList();

        Assert.All(floor, entry =>
        {
            Assert.Equal("minecraft:polished_andesite", entry.Value.Name);
            Assert.InRange(entry.Key.X, BoardLayout.EnclosureMinX, BoardLayout.EnclosureMaxX);
            Assert.InRange(entry.Key.Z, BoardLayout.EnclosureMinZ, BoardLayout.EnclosureMaxZ);
        });
        Assert.Equal((BoardLayout.EnclosureMaxX - BoardLayout.EnclosureMinX + 1) * (BoardLayout.EnclosureMaxZ - BoardLayout.EnclosureMinZ + 1), floor.Count);
        Assert.DoesNotContain(World.Placed.Values, block => block.Name == "minecraft:bedrock");
    }
}
