namespace MastermindMinecraft.World;

internal static class Blocks
{
    internal static readonly Block Air = Simple("air");

    internal static Block Simple(string name) => new($"minecraft:{name}");

    internal static Block CommandBlock(CommandMode mode, Direction facing) => new(
        mode == CommandMode.Chain ? "minecraft:chain_command_block" : "minecraft:command_block",
        ("facing_direction", (int)facing),
        ("conditional_bit", false));

    internal static Block StoneButton(Direction facing) => new(
        "minecraft:stone_button",
        ("facing_direction", (int)facing),
        ("button_pressed_bit", false));

    internal static Block WallSign(Direction facing) => new(
        "minecraft:wall_sign",
        ("facing_direction", (int)facing));

    internal static Block Ladder(Direction facing) => new(
        "minecraft:ladder",
        ("facing_direction", (int)facing));
}
