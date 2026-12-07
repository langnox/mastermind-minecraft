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

        Layout.EnclosureTopY.Should().BeGreaterThanOrEqualTo(ladderTop + 2);
        Layout.EnclosureTopY.Should().BeGreaterThanOrEqualTo(Layout.TopY + 2);

        for (var y = BoardLayout.BottomY; y <= Layout.EnclosureTopY; y++)
        {
            for (var x = BoardLayout.EnclosureMinX; x <= BoardLayout.EnclosureMaxX; x++)
            {
                IsBarrier(x, y, BoardLayout.EnclosureMinZ).Should().BeTrue();
                IsBarrier(x, y, BoardLayout.EnclosureMaxZ).Should().BeTrue();
            }

            for (var z = BoardLayout.EnclosureMinZ; z <= BoardLayout.EnclosureMaxZ; z++)
            {
                IsBarrier(BoardLayout.EnclosureMinX, y, z).Should().BeTrue();
                IsBarrier(BoardLayout.EnclosureMaxX, y, z).Should().BeTrue();
            }
        }

        IsBarrier(BoardLayout.EnclosureMinX, Layout.EnclosureTopY + 1, 0).Should().BeFalse();
    }

    [TestMethod]
    public void Barriers_stay_clear_of_the_play_area()
    {
        var inside = World.Placed.Where(entry => entry.Value.Name == "minecraft:barrier")
            .Select(entry => entry.Key)
            .Where(p => p.X > BoardLayout.EnclosureMinX && p.X < BoardLayout.EnclosureMaxX && p.Z > BoardLayout.EnclosureMinZ && p.Z < BoardLayout.EnclosureMaxZ);

        inside.Should().BeEmpty();

        var spawn = Layout.Spawn;
        spawn.X.Should().BeInRange(BoardLayout.EnclosureMinX + 1, BoardLayout.EnclosureMaxX - 1);
        spawn.Z.Should().BeInRange(BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1);

        Enum.GetValues<Control>().Should().AllSatisfy(control =>
            BoardLayout.Button(control).Z.Should().BeInRange(BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1));

        World.CommandBlocks.Keys.Should().AllSatisfy(position =>
        {
            position.Z.Should().BeInRange(BoardLayout.EnclosureMinZ + 1, BoardLayout.EnclosureMaxZ - 1);
            position.X.Should().BeInRange(BoardLayout.EnclosureMinX + 1, BoardLayout.EnclosureMaxX - 1);
        });
    }

    [TestMethod]
    public void Floor_covers_platform_and_ring_and_board_has_room()
    {
        for (var x = BoardLayout.EnclosureMinX; x <= BoardLayout.EnclosureMaxX; x++)
        {
            for (var z = BoardLayout.EnclosureMinZ; z <= BoardLayout.EnclosureMaxZ; z++)
            {
                World.Placed[new Position(x, BoardLayout.FloorY, z)].Name.Should().Be("minecraft:polished_andesite");
            }
        }

        var spawn = Layout.Spawn;
        (spawn.Z - BoardLayout.EnclosureMinZ).Should().BeGreaterThanOrEqualTo(20);
        (BoardLayout.MinX - BoardLayout.EnclosureMinX).Should().BeGreaterThanOrEqualTo(8);
        (BoardLayout.EnclosureMaxX - Layout.MaxX).Should().BeGreaterThanOrEqualTo(8);
        BoardLayout.BannerZ.Should().BeLessThan(BoardLayout.EnclosureMinZ);
        spawn.Z.Should().BeLessThan(BoardLayout.WallZ);
    }

    [TestMethod]
    public void Floor_exists_only_inside_the_ring_footprint()
    {
        var floor = World.Placed.Where(entry => entry.Key.Y == BoardLayout.FloorY).ToList();

        floor.Should().AllSatisfy(entry =>
        {
            entry.Value.Name.Should().Be("minecraft:polished_andesite");
            entry.Key.X.Should().BeInRange(BoardLayout.EnclosureMinX, BoardLayout.EnclosureMaxX);
            entry.Key.Z.Should().BeInRange(BoardLayout.EnclosureMinZ, BoardLayout.EnclosureMaxZ);
        });

        floor.Should().HaveCount((BoardLayout.EnclosureMaxX - BoardLayout.EnclosureMinX + 1) * (BoardLayout.EnclosureMaxZ - BoardLayout.EnclosureMinZ + 1));
        World.Placed.Values.Should().NotContain(block => block.Name == "minecraft:bedrock");
    }
}
