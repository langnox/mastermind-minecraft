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

        commands.Begin("Create mm score; keep chunks loaded");
        commands.Describe("Create the mm objective").Add($"scoreboard objectives add {Objective} dummy");
        commands.Describe("Keep board and banner chunks loaded").Add($"tickingarea add {BoardLayout.TickMinX} {BoardLayout.BottomY} {BoardLayout.TickMinZ} {BoardLayout.TickMaxX} {BoardLayout.BottomY} {BoardLayout.TickMaxZ} {TickingAreaName}");
        commands.Describe("state = idle").Add(Set(State, Idle));

        commands.Begin($"Pick random colours 0..{rules.Colours.Count - 1} for s0..s3");

        for (var k = 0; k <= lastSlot; k++)
        {
            commands.Describe($"s{k} = random colour 0..{rules.Colours.Count - 1}").Add($"scoreboard players random {Secret(k)} {Objective} 0 {rules.Colours.Count - 1}");
        }

        commands.Begin("Zero row, black, white and flags");

        foreach (var player in new[] { Row, Black, White, BlackWhite, Match, Filled })
        {
            commands.Describe($"{player} = 0").Add(Set(player, 0));
        }

        commands.Begin("Empty slots, pegs, bases and code cover");

        for (var row = 0; row < rules.Guesses; row++)
        {
            commands.Add(ClearRowProcedure.ClearSlots(rules, row));
            commands.Describe($"Reset row {row + 1} peg cells").Add($"fill {layout.Feedback(row, 0)} {layout.Feedback(row, lastSlot)} {EmptyFeedbackBlock}");

            for (var k = 0; k <= lastSlot; k++)
            {
                commands.Describe($"Base of row {row + 1} slot {k + 1}: {(row == 0 ? "gold" : "gray")}").Add($"setblock {BoardLayout.Base(row, k)} {(row == 0 ? ActiveBase : InactiveBase)}");
            }
        }

        for (var k = 0; k <= lastSlot; k++)
        {
            commands.Describe($"Cover code slot {k + 1}").Add($"setblock {layout.Reveal(k)} {RevealCover}");
        }

        commands.Add(BannerProcedure.Clear());
        commands.Begin("Adventure mode, wool and shears");
        commands.Describe("Everyone to adventure mode").Add("gamemode adventure @a");
        commands.Describe("Empty all inventories").Add("clear @a");

        for (var i = 0; i < rules.Colours.Count; i++)
        {
            var wool = rules.Colours[i].Wool;
            commands.Describe($"Hotbar slot {i + 1}: {wool}").Add($$$"""replaceitem entity @a slot.hotbar {{{i}}} {{{wool}}} 64 0 {"minecraft:can_place_on":{"blocks":["{{{ActiveBase}}}"]},"minecraft:item_lock":{"mode":"lock_in_slot"}}""");
        }

        var destroyable = string.Join(',', rules.Colours.Select(colour => $"\"{colour.Wool}\""));
        commands.Describe($"Hotbar slot {rules.Colours.Count + 1}: shears for wool").Add($$$"""replaceitem entity @a slot.hotbar {{{rules.Colours.Count}}} shears 1 0 {"minecraft:can_destroy":{"blocks":[{{{destroyable}}}]},"minecraft:item_lock":{"mode":"lock_in_slot"}}""");

        commands.Begin("Announce; set state to playing");
        commands.Describe("Chat: welcome").Add(Tell("New game started. Place 4 wool in row 1 and press Submit."));
        commands.Describe("state = playing").Add(Set(State, Playing));
        return commands;
    }
}
