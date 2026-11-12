namespace MastermindMinecraft.Commands;

internal sealed class CommandSequence : IReadOnlyList<string>
{
    private const string ExecutePrefix = "execute ";

    private readonly List<(string Command, string Section, string Description)> entries = [];
    private string currentSection = "";
    private string pendingDescription = "";

    public int Count => entries.Count;

    public string this[int index] => entries[index].Command;

    internal string SectionOf(int index) => entries[index].Section;

    internal string DescriptionOf(int index) => entries[index].Description;

    internal IEnumerable<(string Name, int Start)> Sections()
    {
        for (var i = 0; i < entries.Count; i++)
        {
            if (i == 0 || entries[i].Section != entries[i - 1].Section)
            {
                yield return (entries[i].Section, i);
            }
        }
    }

    internal CommandSequence Begin(string section)
    {
        currentSection = section;
        return this;
    }

    internal CommandSequence Describe(string description)
    {
        pendingDescription = description;
        return this;
    }

    internal CommandSequence Add(string command)
    {
        entries.Add((command, currentSection, pendingDescription));
        pendingDescription = "";
        return this;
    }

    internal CommandSequence Add(CommandSequence sequence)
    {
        foreach (var (command, section, description) in sequence.entries.ToList())
        {
            entries.Add((command, section.Length > 0 ? section : currentSection, description));
        }

        return this;
    }

    internal CommandSequence Add(CommandSequence sequence, params string[] conditions) => Add(sequence.When(conditions));

    internal CommandSequence Add(string command, params string[] conditions) => Add(Wrap(command, conditions));

    internal CommandSequence When(params string[] conditions)
    {
        var result = new CommandSequence();

        foreach (var (command, section, description) in entries)
        {
            result.entries.Add((Wrap(command, conditions), section, description));
        }

        return result;
    }

    public IEnumerator<string> GetEnumerator() => entries.Select(entry => entry.Command).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static string Wrap(string command, string[] conditions)
    {
        var condition = string.Join(' ', conditions);

        return command.StartsWith(ExecutePrefix, StringComparison.Ordinal)
            ? $"{ExecutePrefix}{condition} {command[ExecutePrefix.Length..]}"
            : $"{ExecutePrefix}{condition} run {command}";
    }
}
