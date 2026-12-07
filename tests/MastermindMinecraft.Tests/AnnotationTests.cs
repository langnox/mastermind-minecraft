namespace MastermindMinecraft.Tests;

[TestClass]
public sealed class AnnotationTests
{
    private static readonly MastermindWorldBuilder Builder = new(GameRules.Standard);
    private static readonly WorldBlocks World = Builder.Build();

    [TestMethod]
    public void Command_block_names_describe_the_command_not_the_section()
    {
        foreach (var (control, commands) in Builder.Procedures())
        {
            var position = BoardLayout.ControlBlock(control);

            for (var i = 0; i < commands.Count; i++)
            {
                var entity = World.CommandBlocks[position];

                commands.SectionOf(i).Should().NotBeNullOrWhiteSpace();
                entity.CustomName.Should().Be(commands.DescriptionOf(i));
                entity.CustomName.Should().NotBe(commands.SectionOf(i));
                entity.CustomName.Length.Should().BeLessThanOrEqualTo(50, entity.CustomName);

                var facing = World.Placed[position].Identity.Split("facing_direction=")[1][0] - '0';
                position = position.Step((Direction)facing);
            }
        }
    }

    [TestMethod]
    public void Sections_are_contiguous_runs_with_unique_names()
    {
        foreach (var (_, commands) in Builder.Procedures())
        {
            var sections = commands.Sections().ToList();

            sections.Select(section => section.Name).Should().OnlyHaveUniqueItems();
            sections[0].Start.Should().Be(0);
            sections.Select(section => section.Start).Should().BeInAscendingOrder().And.OnlyHaveUniqueItems();
        }

        var submit = Builder.Procedures().Single(p => p.Control == Control.Submit).Commands.Sections().Select(s => s.Name).ToList();

        submit.Should().Contain(
        [
            "Announce; clear flags filled and m",
            "Read row 1 wool into g0..g3",
            "Read row 10 wool into g0..g3",
            "Black: right colour and place; mark both used",
            "White: right colour, wrong place; mark used",
            "Show row 10 pegs on the wall",
            "Win: state = won, say so",
            "Lose: state = lost, say so",
            "Add 1 to row and announce it"
        ]);
    }

    [TestMethod]
    public void Each_chain_has_a_start_sign_and_section_signs_sit_beside_their_block()
    {
        foreach (var (control, commands) in Builder.Procedures())
        {
            var start = BoardLayout.ControlBlock(control).Offset(x: 1, z: 1);
            var first = commands.Sections().First().Name;
            World.Signs[start].Text.Replace((char)10, ' ').Should().Be(BoardLayout.Heading(control));
            World.Signs[start.Offset(y: 1)].Text.Replace((char)10, ' ').Should().Be(first);

            var path = SnakePath.Lay(BoardLayout.ControlBlock(control), commands.Count, BoardLayout.WallZ + 1, BoardLayout.ChainMaxZ);
            var placed = commands.Sections().Where(section => section.Start > 0 && World.Signs.ContainsKey(path[section.Start].Position.Offset(x: 1))).ToList();

            placed.Should().NotBeEmpty();
            placed.Should().AllSatisfy(section => World.Placed[path[section.Start].Position.Offset(x: 1)].Should().Be(Blocks.WallSign(Direction.East)));
        }
    }

    [TestMethod]
    public void Every_sign_fits_four_short_lines()
    {
        foreach (var (_, commands) in Builder.Procedures())
        {
            commands.Sections().Select(section => section.Name).Should().OnlyContain(name => !string.IsNullOrWhiteSpace(name));
        }

        foreach (var sign in World.Signs.Values)
        {
            var lines = sign.Text.Split((char)10);

            lines.Length.Should().BeInRange(1, MastermindWorldBuilder.SignLines);
            lines.Should().AllSatisfy(line => line.Length.Should().BeInRange(1, MastermindWorldBuilder.SignLineLength));
        }
    }

    [TestMethod]
    public void Most_commands_are_described_with_their_arguments()
    {
        foreach (var (_, commands) in Builder.Procedures())
        {
            var described = Enumerable.Range(0, commands.Count).Count(i => commands.DescriptionOf(i).Length > 0);

            (described * 10).Should().BeGreaterThanOrEqualTo(commands.Count * 9);
        }

        var submit = Builder.Procedures().Single(p => p.Control == Control.Submit).Commands;
        var names = Enumerable.Range(0, submit.Count).Select(submit.DescriptionOf).ToList();

        names.Should().Contain(["If slot 2 is red wool, g1 = 0", "black += 1 when h0 = t0", "Cell 3: black peg if black >= 3"]);
    }
}
