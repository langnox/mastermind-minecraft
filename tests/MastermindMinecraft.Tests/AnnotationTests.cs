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

                Assert.IsFalse(string.IsNullOrWhiteSpace(commands.SectionOf(i)));
                Assert.AreEqual(commands.DescriptionOf(i), entity.CustomName);
                Assert.AreNotEqual(commands.SectionOf(i), entity.CustomName);
                Assert.IsTrue(entity.CustomName.Length <= 50, entity.CustomName);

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

            Assert.AreEqual(sections.Count, sections.Select(section => section.Name).Distinct().Count());
            Assert.AreEqual(0, sections[0].Start);
            Assert.IsTrue(sections.Zip(sections.Skip(1)).All(pair => pair.First.Start < pair.Second.Start));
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

    [TestMethod]
    public void Each_chain_has_a_start_sign_and_section_signs_sit_beside_their_block()
    {
        foreach (var (control, commands) in Builder.Procedures())
        {
            var start = BoardLayout.ControlBlock(control).Offset(x: 1, z: 1);
            var first = commands.Sections().First().Name;
            Assert.AreEqual(BoardLayout.Heading(control), World.Signs[start].Text.Replace((char)10, ' '));
            Assert.AreEqual(first, World.Signs[start.Offset(y: 1)].Text.Replace((char)10, ' '));

            var path = SnakePath.Lay(BoardLayout.ControlBlock(control), commands.Count, BoardLayout.WallZ + 1, BoardLayout.ChainMaxZ);
            var placed = commands.Sections().Where(section => section.Start > 0 && World.Signs.ContainsKey(path[section.Start].Position.Offset(x: 1))).ToList();

            Assert.IsNotEmpty(placed);
            foreach (var (_, sectionStart) in placed)
            {
                Assert.AreEqual(Blocks.WallSign(Direction.East), World.Placed[path[sectionStart].Position.Offset(x: 1)]);
            }
        }
    }

    [TestMethod]
    public void Every_sign_fits_four_short_lines()
    {
        foreach (var (_, commands) in Builder.Procedures())
        {
            foreach (var (name, _) in commands.Sections())
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(name));
            }
        }

        foreach (var sign in World.Signs.Values)
        {
            var lines = sign.Text.Split((char)10);

            Assert.IsInRange(1, MastermindWorldBuilder.SignLines, lines.Length);
            foreach (var line in lines)
            {
                Assert.IsInRange(1, MastermindWorldBuilder.SignLineLength, line.Length);
            }
        }
    }

    [TestMethod]
    public void Most_commands_are_described_with_their_arguments()
    {
        foreach (var (_, commands) in Builder.Procedures())
        {
            var described = Enumerable.Range(0, commands.Count).Count(i => commands.DescriptionOf(i).Length > 0);

            Assert.IsTrue(described * 10 >= commands.Count * 9);
        }

        var submit = Builder.Procedures().Single(p => p.Control == Control.Submit).Commands;
        var names = Enumerable.Range(0, submit.Count).Select(submit.DescriptionOf).ToList();

        Assert.Contains("If slot 2 is red wool, g1 = 0", names);
        Assert.Contains("black += 1 when h0 = t0", names);
        Assert.Contains("Cell 3: black peg if black >= 3", names);
    }
}
