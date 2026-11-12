namespace MastermindMinecraft.Tests;

public class AnnotationTests
{
    private static readonly MastermindWorldBuilder Builder = new(GameRules.Standard);
    private static readonly WorldBlocks World = Builder.Build();

    [Fact]
    public void Command_block_names_describe_the_command_not_the_section()
    {
        foreach (var (control, commands) in Builder.Procedures())
        {
            var position = BoardLayout.ControlBlock(control);

            for (var i = 0; i < commands.Count; i++)
            {
                var entity = World.CommandBlocks[position];

                Assert.False(string.IsNullOrWhiteSpace(commands.SectionOf(i)));
                Assert.Equal(commands.DescriptionOf(i), entity.CustomName);
                Assert.NotEqual(commands.SectionOf(i), entity.CustomName);
                Assert.True(entity.CustomName.Length <= 50, entity.CustomName);

                var facing = World.Placed[position].Identity.Split("facing_direction=")[1][0] - '0';
                position = position.Step((Direction)facing);
            }
        }
    }

    [Fact]
    public void Sections_are_contiguous_runs_with_unique_names()
    {
        foreach (var (_, commands) in Builder.Procedures())
        {
            var sections = commands.Sections().ToList();

            Assert.Equal(sections.Count, sections.Select(section => section.Name).Distinct().Count());
            Assert.Equal(0, sections[0].Start);
            Assert.True(sections.Zip(sections.Skip(1)).All(pair => pair.First.Start < pair.Second.Start));
        }

        var submit = Builder.Procedures().Single(p => p.Control == Control.Submit).Commands.Sections().Select(s => s.Name).ToList();

        Assert.Contains("Announce; clear flags filled and m", submit);
        Assert.Contains("Read row 1 wool into g0..g3", submit);
        Assert.Contains("Read row 10 wool into g0..g3", submit);
        Assert.Contains("Black: right colour and place; mark both used", submit);
        Assert.Contains("White: right colour, wrong place; mark used", submit);
        Assert.Contains("Show row 10 pegs on the wall", submit);
        Assert.Contains("Win: state = won, say so", submit);
        Assert.Contains("Lose: state = lost, say so", submit);
        Assert.Contains("Add 1 to row and announce it", submit);
    }

    [Fact]
    public void Each_chain_has_a_start_sign_and_section_signs_sit_beside_their_block()
    {
        foreach (var (control, commands) in Builder.Procedures())
        {
            var start = BoardLayout.ControlBlock(control).Offset(x: 1, z: 1);
            var first = commands.Sections().First().Name;
            Assert.Equal(BoardLayout.Heading(control), World.Signs[start].Text.Replace((char)10, ' '));
            Assert.Equal(first, World.Signs[start.Offset(y: 1)].Text.Replace((char)10, ' '));

            var path = SnakePath.Lay(BoardLayout.ControlBlock(control), commands.Count, BoardLayout.WallZ + 1, BoardLayout.ChainMaxZ);
            var placed = commands.Sections().Where(section => section.Start > 0 && World.Signs.ContainsKey(path[section.Start].Position.Offset(x: 1))).ToList();

            Assert.NotEmpty(placed);
            Assert.All(placed, section => Assert.Equal(Blocks.WallSign(Direction.East), World.Placed[path[section.Start].Position.Offset(x: 1)]));
        }
    }

    [Fact]
    public void Every_sign_fits_four_short_lines()
    {
        foreach (var (_, commands) in Builder.Procedures())
        {
            Assert.All(commands.Sections(), section => Assert.False(string.IsNullOrWhiteSpace(section.Name)));
        }

        Assert.All(World.Signs.Values, sign =>
        {
            var lines = sign.Text.Split((char)10);

            Assert.InRange(lines.Length, 1, MastermindWorldBuilder.SignLines);
            Assert.All(lines, line => Assert.InRange(line.Length, 1, MastermindWorldBuilder.SignLineLength));
        });
    }

    [Fact]
    public void Most_commands_are_described_with_their_arguments()
    {
        foreach (var (_, commands) in Builder.Procedures())
        {
            var described = Enumerable.Range(0, commands.Count).Count(i => commands.DescriptionOf(i).Length > 0);

            Assert.True(described * 10 >= commands.Count * 9);
        }

        var submit = Builder.Procedures().Single(p => p.Control == Control.Submit).Commands;
        var names = Enumerable.Range(0, submit.Count).Select(submit.DescriptionOf).ToList();

        Assert.Contains("If slot 2 is red wool, g1 = 0", names);
        Assert.Contains("black += 1 when h0 = t0", names);
        Assert.Contains("Cell 3: black peg if black >= 3", names);
    }
}
