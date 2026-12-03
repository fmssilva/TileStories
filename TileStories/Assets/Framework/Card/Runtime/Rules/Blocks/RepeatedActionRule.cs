using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The actions a card offers more than once (_3.1 audit 15.B): every button a SHOWN block draws -- an Actions block's buttons (the sticky
    // look's one pinned button included) and the Show On Wall kind -- counted per action, so "the same action four times on one screen" is a
    // unit test, not a product pass. An Open Block button counts per action AND target (_3.2 step 4): two buttons that open DIFFERENT blocks
    // are two shortcuts, not a repeat; two that open the same block are. Pure; the Editor words the warning (one per action, naming the
    // blocks), the card never warns.
    public static class RepeatedActionRule
    {
        // One place the card offers an action
        public sealed class Offer
        {
            public BlockInstanceData Block;
            public BlockKindDefinition Definition;
            public string Variant;
            // The words the offering button carries itself ("" when none: the card's own words show), and whether it is the pinned footer button
            public string Words = "";
            public bool Pinned;
        }

        public sealed class Repeat
        {
            public string Action;
            // Open Block: the key of the block every offer opens ("" for every other action)
            public string Target = "";
            public readonly List<Offer> Offers = new();
        }

        // The actions offered two times or more across `entries` (a built stack: a block the card leaves out offers nothing), in the
        // order each action is first offered; each with every offer in card order. Every block of the card counts as revealed: the
        // warning is about what the card holds, not about what one visitor has read so far
        public static List<Repeat> Find(IReadOnlyList<BlockStackBuilder.Entry> entries)
        {
            var all = new List<Repeat>();
            Repeat Of(string action, string target)
            {
                var found = all.Find(r => r.Action == action && r.Target == target);
                if (found == null) all.Add(found = new Repeat { Action = action, Target = target });
                return found;
            }

            var jumpTargets = BlockRefRule.JumpTargets(entries, _ => true);
            foreach (var entry in entries)
            {
                if (entry.Definition.Key == BuiltInBlocks.ActionsKind)
                {
                    var read = new BlockFieldReader(entry.Instance, WordAt.Author);
                    foreach (var button in ActionsRule.Buttons(read, entry.Variant, jumpTargets))
                        Of(button.Action, button.Target).Offers.Add(new Offer
                        {
                            Block = entry.Instance, Definition = entry.Definition, Variant = entry.Variant, Words = button.Words,
                            Pinned = entry.Variant == BuiltInBlocks.ActionsStickyCta,
                        });
                }
                else if (entry.Definition.Key == BuiltInBlocks.ShowOnWallKind)
                    Of(BuiltInBlocks.ActionShowOnWall, "").Offers.Add(new Offer { Block = entry.Instance, Definition = entry.Definition, Variant = entry.Variant });
            }
            all.RemoveAll(r => r.Offers.Count < 2);
            return all;
        }
    }
}
