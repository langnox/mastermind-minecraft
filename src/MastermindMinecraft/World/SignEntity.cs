namespace MastermindMinecraft.World;

internal sealed record SignEntity(Position Position, string Text)
{
    internal NbtCompound ToNbt() =>
    [
        with(""),
        new NbtString("id", "Sign"),
        new NbtInt("x", Position.X),
        new NbtInt("y", Position.Y),
        new NbtInt("z", Position.Z),
        new NbtByte("isMovable", 1),
        SideText("FrontText", Text),
        SideText("BackText", ""),
        new NbtByte("IsWaxed", 1)
    ];

    private static NbtCompound SideText(string name, string text) =>
    [
        with(name),
        new NbtString("Text", text),
        new NbtString("TextOwner", ""),
        new NbtInt("SignTextColor", -16777216),
        new NbtByte("IgnoreLighting", 0),
        new NbtByte("HideGlowOutline", 0),
        new NbtByte("PersistFormatting", 1)
    ];
}
