namespace MastermindMinecraft.World;

internal sealed class MastermindWorldBuilder(GameRules rules)
{
    private readonly BoardLayout layout = new(rules);

    internal BoardLayout Layout => layout;

    internal WorldBlocks Build()
    {
        var world = new WorldBlocks();

        BuildWall(world);
        BuildBoard(world);
        BuildLadder(world);
        BuildFloor(world);
        BuildEnclosure(world);

        foreach (var (control, commands) in Procedures())
        {
            BuildControl(world, control, commands);
            BuildSectionSigns(world, control, commands);
        }

        return world;
    }

    internal IReadOnlyList<(Control Control, CommandSequence Commands)> Procedures() =>
    [
        (Control.NewGame, NewGameProcedure.Build(rules, layout)),
        (Control.Submit, SubmitProcedure.Build(rules, layout)),
        (Control.ClearRow, ClearRowProcedure.Build(rules))
    ];

    private void BuildWall(WorldBlocks world) => world.Fill(
        new Position(BoardLayout.MinX, BoardLayout.BottomY, BoardLayout.WallZ),
        new Position(layout.MaxX, layout.TopY, BoardLayout.WallZ),
        Blocks.Simple(NewGameProcedure.WallBlock));

    private void BuildBoard(WorldBlocks world)
    {
        for (var row = 0; row < rules.Guesses; row++)
        {
            for (var slot = 0; slot < rules.CodeLength; slot++)
            {
                world.Set(BoardLayout.Base(row, slot), Blocks.Simple(row == 0 ? NewGameProcedure.ActiveBase : NewGameProcedure.InactiveBase));
                world.Set(layout.Feedback(row, slot), Blocks.Simple(NewGameProcedure.EmptyFeedbackBlock));
            }
        }

        for (var slot = 0; slot < rules.CodeLength; slot++)
        {
            world.Set(layout.Reveal(slot), Blocks.Simple(NewGameProcedure.RevealCover));
        }
    }

    private void BuildLadder(WorldBlocks world)
    {
        for (var y = BoardLayout.BottomY; y <= BoardLayout.RowY(rules.Guesses - 1); y++)
        {
            world.Set(new Position(layout.LadderX, y, BoardLayout.SlotZ), Blocks.Ladder(Direction.North));
        }
    }

    private static void BuildFloor(WorldBlocks world) => world.Fill(
        new Position(BoardLayout.EnclosureMinX, BoardLayout.FloorY, BoardLayout.EnclosureMinZ),
        new Position(BoardLayout.EnclosureMaxX, BoardLayout.FloorY, BoardLayout.EnclosureMaxZ),
        Blocks.Simple("polished_andesite"));

    private void BuildEnclosure(WorldBlocks world)
    {
        var barrier = Blocks.Simple("barrier");
        var bottom = BoardLayout.BottomY;
        var top = layout.EnclosureTopY;

        world.Fill(new Position(BoardLayout.EnclosureMinX, bottom, BoardLayout.EnclosureMinZ), new Position(BoardLayout.EnclosureMaxX, top, BoardLayout.EnclosureMinZ), barrier);
        world.Fill(new Position(BoardLayout.EnclosureMinX, bottom, BoardLayout.EnclosureMaxZ), new Position(BoardLayout.EnclosureMaxX, top, BoardLayout.EnclosureMaxZ), barrier);
        world.Fill(new Position(BoardLayout.EnclosureMinX, bottom, BoardLayout.EnclosureMinZ), new Position(BoardLayout.EnclosureMinX, top, BoardLayout.EnclosureMaxZ), barrier);
        world.Fill(new Position(BoardLayout.EnclosureMaxX, bottom, BoardLayout.EnclosureMinZ), new Position(BoardLayout.EnclosureMaxX, top, BoardLayout.EnclosureMaxZ), barrier);
    }

    private static void BuildControl(WorldBlocks world, Control control, CommandSequence commands)
    {
        var start = BoardLayout.ControlBlock(control);
        var path = SnakePath.Lay(start, commands.Count, BoardLayout.WallZ + 1, BoardLayout.ChainMaxZ);

        world.Set(BoardLayout.Button(control), Blocks.StoneButton(Direction.North));
        world.PlaceSign(BoardLayout.Sign(control), Direction.North, BoardLayout.Label(control));

        for (var i = 0; i < path.Count; i++)
        {
            var (position, facing) = path[i];
            world.PlaceCommandBlock(position, facing, i == 0 ? CommandMode.Impulse : CommandMode.Chain, commands[i], commands.DescriptionOf(i));
        }
    }

    private const char Newline = (char)10;
    internal const int SignLineLength = 15;
    internal const int SignLines = 4;

    private static void BuildSectionSigns(WorldBlocks world, Control control, CommandSequence commands)
    {
        var path = SnakePath.Lay(BoardLayout.ControlBlock(control), commands.Count, BoardLayout.WallZ + 1, BoardLayout.ChainMaxZ);

        foreach (var (name, start) in commands.Sections())
        {
            if (start == 0)
            {
                var below = path[0].Position.Offset(x: 1, z: 1);

                world.PlaceSign(below, Direction.South, Wrap(BoardLayout.Heading(control)));
                world.PlaceSign(below.Offset(y: 1), Direction.South, Wrap(name));
                continue;
            }

            var position = path[start].Position.Offset(x: 1);

            if (!world.Placed.ContainsKey(position))
            {
                world.PlaceSign(position, Direction.East, Wrap(name));
            }
        }
    }

    private static string Wrap(string text)
    {
        var lines = new List<string>();
        var line = "";

        foreach (var word in text.Split(' '))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > SignLineLength)
            {
                lines.Add(line);
                line = word;
            }
            else
            {
                line = line.Length == 0 ? word : $"{line} {word}";
            }
        }

        lines.Add(line);
        return string.Join(Newline, lines);
    }
}
