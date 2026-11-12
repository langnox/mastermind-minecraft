namespace MastermindMinecraft.World;

internal sealed class Block : IEquatable<Block>
{
    private readonly SortedDictionary<string, object> states = [with(StringComparer.Ordinal)];

    internal Block(string name, params (string Key, object Value)[] states)
    {
        Name = name;

        foreach (var (key, value) in states)
        {
            this.states[key] = value;
        }

        Identity = $"{name}[{string.Join(",", this.states.Select(state => $"{state.Key}={state.Value}"))}]";
    }

    internal string Name { get; }

    internal string Identity { get; }

    internal NbtCompound ToNbt()
    {
        var statesTag = new NbtCompound("states");

        foreach (var (key, value) in states)
        {
            statesTag.Add(value switch
            {
                bool flag => new NbtByte(key, (byte)(flag ? 1 : 0)),
                int number => new NbtInt(key, number),
                string text => new NbtString(key, text),
                _ => throw new NotSupportedException($"Unsupported block state type {value.GetType()}.")
            });
        }

        return
        [
            with(""),
            new NbtString("name", Name),
            statesTag,
            new NbtInt("version", 18168865)
        ];
    }

    public bool Equals(Block? other) => other is not null && Identity == other.Identity;

    public override bool Equals(object? obj) => Equals(obj as Block);

    public override int GetHashCode() => Identity.GetHashCode();

    public override string ToString() => Identity;
}
