namespace MastermindMinecraft.Commands;

internal static class NewGameProcedure
{
    private const string TickingAreaName = "mastermind";
    internal const string WallBlock = "stone_bricks";
    internal const string EmptyFeedbackBlock = "smooth_stone";
    internal const string InactiveBase = "gray_concrete";
    internal const string ActiveBase = "gold_block";
    internal const string RevealCover = "obsidian";

    internal static CommandSequence Build(GameRules rules, BoardLayout layout)
    {
        var commands = new CommandSequence();
        var lastSlot = rules.CodeLength - 1;

        commands.Add($"scoreboard objectives add {Objective} dummy");
        commands.Add($"tickingarea add {BoardLayout.TickMinX} {BoardLayout.BottomY} {BoardLayout.TickMinZ} {BoardLayout.TickMaxX} {BoardLayout.BottomY} {BoardLayout.TickMaxZ} {TickingAreaName}");
        commands.Add(Set(State, Idle));

        for (var k = 0; k <= lastSlot; k++)
        {
            commands.Add($"scoreboard players random {Secret(k)} {Objective} 0 {rules.Colours.Count - 1}");
        }

        foreach (var player in new[] { Row, Black, White, BlackWhite, Match, Filled })
        {
            commands.Add(Set(player, 0));
        }

        for (var row = 0; row < rules.Guesses; row++)
        {
            commands.Add(ClearRowProcedure.ClearSlots(rules, row));
            commands.Add($"fill {layout.Feedback(row, 0)} {layout.Feedback(row, lastSlot)} {EmptyFeedbackBlock}");

            for (var k = 0; k <= lastSlot; k++)
            {
                commands.Add($"setblock {BoardLayout.Base(row, k)} {(row == 0 ? ActiveBase : InactiveBase)}");
            }
        }

        for (var k = 0; k <= lastSlot; k++)
        {
            commands.Add($"setblock {layout.Reveal(k)} {RevealCover}");
        }

        commands.Add(BannerProcedure.Clear());
        commands.Add("gamemode adventure @a");
        commands.Add("clear @a");

        for (var i = 0; i < rules.Colours.Count; i++)
        {
            var wool = rules.Colours[i].Wool;
            commands.Add($$$"""replaceitem entity @a slot.hotbar {{{i}}} {{{wool}}} 64 0 {"minecraft:can_place_on":{"blocks":["{{{ActiveBase}}}"]},"minecraft:item_lock":{"mode":"lock_in_slot"}}""");
        }

        var destroyable = string.Join(',', rules.Colours.Select(colour => $"\"{colour.Wool}\""));
        commands.Add($$$"""replaceitem entity @a slot.hotbar {{{rules.Colours.Count}}} shears 1 0 {"minecraft:can_destroy":{"blocks":[{{{destroyable}}}]},"minecraft:item_lock":{"mode":"lock_in_slot"}}""");

        commands.Add(Tell("New game started. Place 4 wool in row 1 and press Submit."));
        commands.Add(Set(State, Playing));
        return commands;
    }
}
