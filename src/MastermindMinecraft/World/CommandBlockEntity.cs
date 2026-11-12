namespace MastermindMinecraft.World;

internal enum CommandMode
{
    Impulse = 0,
    Chain = 1,
    Repeat = 2
}

internal sealed record CommandBlockEntity(Position Position, CommandMode Mode, string Command, string CustomName = "")
{
    internal NbtCompound ToNbt()
    {
        var chain = Mode == CommandMode.Chain;

        return
        [
            with(""),
            new NbtString("id", "CommandBlock"),
            new NbtInt("x", Position.X),
            new NbtInt("y", Position.Y),
            new NbtInt("z", Position.Z),
            new NbtByte("isMovable", 1),
            new NbtString("Command", Command),
            new NbtString("CustomName", CustomName),
            new NbtInt("LPCommandMode", (int)Mode),
            new NbtByte("LPConditionalMode", 0),
            new NbtByte("LPRedstoneMode", (byte)(chain ? 0 : 1)),
            new NbtByte("auto", (byte)(chain ? 1 : 0)),
            new NbtInt("TickDelay", 0),
            new NbtByte("ExecuteOnFirstTick", 1),
            new NbtByte("TrackOutput", 1),
            new NbtInt("SuccessCount", 0),
            new NbtString("LastOutput", ""),
            new NbtList("LastOutputParams", NbtTagType.String),
            new NbtLong("LastExecution", 0),
            new NbtByte("conditionalMode", 0),
            new NbtByte("powered", 0),
            new NbtInt("Version", 36)
        ];
    }
}
