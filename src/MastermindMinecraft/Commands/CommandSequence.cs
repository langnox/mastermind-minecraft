namespace MastermindMinecraft.Commands;

internal sealed class CommandSequence : IReadOnlyList<string>
{
    private const string ExecutePrefix = "execute ";

    private readonly List<string> commands = [];

    public int Count => commands.Count;

    public string this[int index] => commands[index];

    internal CommandSequence Add(string command)
    {
        commands.Add(command);
        return this;
    }

    internal CommandSequence Add(CommandSequence sequence)
    {
        commands.AddRange(sequence);
        return this;
    }

    internal CommandSequence Add(CommandSequence sequence, params string[] conditions) => Add(sequence.When(conditions));

    internal CommandSequence Add(string command, params string[] conditions) => Add(Wrap(command, conditions));

    internal CommandSequence When(params string[] conditions)
    {
        var result = new CommandSequence();

        foreach (var command in commands)
        {
            result.Add(Wrap(command, conditions));
        }

        return result;
    }

    public IEnumerator<string> GetEnumerator() => commands.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static string Wrap(string command, string[] conditions)
    {
        var condition = string.Join(' ', conditions);

        return command.StartsWith(ExecutePrefix, StringComparison.Ordinal)
            ? $"{ExecutePrefix}{condition} {command[ExecutePrefix.Length..]}"
            : $"{ExecutePrefix}{condition} run {command}";
    }
}
