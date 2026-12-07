namespace MastermindMinecraft.Tests;

[TestClass]
public sealed class EnclosureTests
{
    private static readonly MastermindWorldBuilder Builder = new(GameRules.Standard);
    private static readonly WorldBlocks World = Builder.Build();
    private static readonly BoardLayout Layout = Builder.Layout;

    private static bool IsBarrier(int x, int y, int z) =>
        World.Placed.TryGetValue(new Position(x, y, z), out var block) && block.Name == "minecraft:barrier";

    [TestMethod]
    public void Ring_is_closed_at_every_height_and_rises_above_the_ladder()
    {
        var ladderTop = BoardLayout.RowY(GameRules.Standard.Guesses - 1);

        Assert.IsTrue(Layout.EnclosureTopY >= ladderTop + 2);
        Assert.IsTrue(Layout.EnclosureTopY >= Layout.TopY + 2);

        for (var y = BoardLayout.BottomY; y <= Layout.EnclosureTopY; y++)
        {
            for (var x = BoardLayout.EnclosureMinX; x <= BoardLayout.EnclosureMaxX; x++)
            {
                Assert.IsTrue(IsBarrier(x, y, BoardLayout.EnclosureMinZ));
                Assert.IsTrue(IsBarrier(x, y, BoardLayout.EnclosureMaxZ));
            }

            for (var z = BoardLayout.EnclosureMinZ; z <= BoardLayout.EnclosureMaxZ; z++)
            {
                Assert.IsTrue(IsBarrier(BoardLayout.EnclosureMinX, y, z));
                Assert.IsTrue(IsBarrier(BoardLayout.EnclosureMaxX, y, z));
            }
        }

        Assert.IsFalse(IsBarrier(BoardLayout.EnclosureMinX, Layout.EnclosureTopY + 1, 0));
    }

    [TestMethod]
    public void Barriers_stay_clear_of_the_play_area()
    {
        var inside = World.Placed.Where(entry => entry.Value.Name == "minecraft:barrier")
            .Select(entry => entry.Key)
            .Where(p => p.X > BoardLayout.EnclosureMinX && p.X < BoardLayout.EnclosureMaxX && p.Z > BoardLayout.EnclosureMinZ && p.Z < BoardLayout.EnclosureMaxZ);

        Assert.IsEmpty(inside);

        var spawn = Layout.Spawn;
        Assert.IsInRange(BoardLayout.EnclosureMinX + 1, BoardLayout.EnclosureMaxX - 1, spawn.X);
        Assert.IsInRange(BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1, spawn.Z);

        foreach (var control in Enum.GetValues<Control>())
        {
            Assert.IsInRange(BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1, BoardLayout.Button(control).Z);
        }

        foreach (var (x, _, z) in World.CommandBlocks.Keys)
        {
            Assert.IsInRange(BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1, z);
            Assert.IsInRange(BoardLayout.EnclosureMinX + 1, BoardLayout.EnclosureMaxX - 1, x);
        }
    }

    [TestMethod]
    public void Floor_covers_platform_and_ring_and_board_has_room()
    {
        for (var x = BoardLayout.EnclosureMinX; x <= BoardLayout.EnclosureMaxX; x++)
        {
            for (var z = BoardLayout.EnclosureMinZ; z <= BoardLayout.EnclosureMaxZ; z++)
            {
                Assert.AreEqual("minecraft:polished_andesite", World.Placed[new Position(x, BoardLayout.FloorY, z)].Name);
            }
        }

        var spawn = Layout.Spawn;
        Assert.IsTrue(spawn.Z - BoardLayout.EnclosureMinZ >= 20);
        Assert.IsGreaterThanOrEqualTo(8, BoardLayout.MinX - BoardLayout.EnclosureMinX);
        Assert.IsTrue(BoardLayout.EnclosureMaxX - Layout.MaxX >= 8);
        Assert.IsLessThan(BoardLayout.EnclosureMinZ, BoardLayout.BannerZ);
        Assert.IsTrue(spawn.Z < BoardLayout.WallZ);
    }

    [TestMethod]
    public void Floor_exists_only_inside_the_ring_footprint()
    {
        var floor = World.Placed.Where(entry => entry.Key.Y == BoardLayout.FloorY).ToList();

        foreach (var (position, block) in floor)
        {
            Assert.AreEqual("minecraft:polished_andesite", block.Name);
            Assert.IsInRange(BoardLayout.EnclosureMinX, BoardLayout.EnclosureMaxX, position.X);
            Assert.IsInRange(BoardLayout.EnclosureMinZ, BoardLayout.EnclosureMaxZ, position.Z);
        }

        Assert.AreEqual((BoardLayout.EnclosureMaxX - BoardLayout.EnclosureMinX + 1) * (BoardLayout.EnclosureMaxZ - BoardLayout.EnclosureMinZ + 1), floor.Count);
        Assert.DoesNotContain(block => block.Name == "minecraft:bedrock", World.Placed.Values);
    }
}
