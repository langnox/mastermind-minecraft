namespace MastermindMinecraft.Layout;

internal enum Control
{
    NewGame,
    Submit,
    ClearRow
}

internal sealed class BoardLayout(GameRules rules)
{
    internal const int WallZ = 3;
    internal const int SlotZ = WallZ - 1;
    internal const int ChainMaxZ = 15;
    internal const int MinX = 0;
    internal const int BottomY = -63;
    private const int ControlY = -62;
    internal const int EnclosureMinX = -9;
    internal const int EnclosureMaxX = 23;
    internal const int EnclosureMinZ = -23;
    internal const int EnclosureMaxZ = 16;
    internal const int FloorY = BottomY - 1;
    internal const int BannerZ = -25;
    internal const int BannerScale = 2;
    internal const int BannerCentreX = 7;
    internal const int TickMinX = -16;
    internal const int TickMaxX = 31;
    internal const int TickMinZ = -32;
    internal const int TickMaxZ = 15;
    internal const int BannerBottomY = BottomY + 2;

    internal GameRules Rules => rules;

    internal int LadderX => SlotX(rules.CodeLength / 2 - 1) + 1;

    internal int MaxX => FeedbackX(rules.CodeLength - 1) + 1;

    private int RevealY => RowY(rules.Guesses) + 1;

    internal int TopY => RevealY + 1;

    internal int EnclosureTopY => TopY + 3;

    internal Position Spawn => new(LadderX, BottomY, 0);

    private static int SlotX(int slot) => 1 + 2 * slot;

    private int FeedbackX(int cell) => 2 * rules.CodeLength + 2 + cell;

    internal static int RowY(int row) => BottomY + 3 + row;

    internal static Position Slot(int row, int slot) => new(SlotX(slot), RowY(row), SlotZ);

    internal static Position Base(int row, int slot) => new(SlotX(slot), RowY(row), WallZ);

    internal Position Feedback(int row, int cell) => new(FeedbackX(cell), RowY(row), WallZ);

    internal Position Reveal(int slot) => new(SlotX(slot), RevealY, WallZ);

    private static int ControlX(Control control) => control switch
    {
        Control.ClearRow => 2,
        Control.Submit => 6,
        Control.NewGame => 10,
        _ => throw new ArgumentOutOfRangeException(nameof(control))
    };

    internal static Position ControlBlock(Control control) => new(ControlX(control), ControlY, WallZ);

    internal static Position Button(Control control) => new(ControlX(control), ControlY, SlotZ);

    internal static Position Sign(Control control) => Button(control).Offset(y: 1);

    internal static string Heading(Control control) => control switch
    {
        Control.ClearRow => "CLEAR ROW chain: empty the active row",
        Control.Submit => "SUBMIT chain: check the guess",
        Control.NewGame => "NEW GAME chain: reset the board",
        _ => throw new ArgumentOutOfRangeException(nameof(control))
    };

    internal static string Label(Control control) => control switch
    {
        Control.ClearRow => "Clear row",
        Control.Submit => "Submit",
        Control.NewGame => "New game",
        _ => throw new ArgumentOutOfRangeException(nameof(control))
    };
}
