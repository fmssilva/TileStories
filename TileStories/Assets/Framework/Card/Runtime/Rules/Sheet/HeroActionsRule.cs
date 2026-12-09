using System.Collections.Generic;

namespace TileStories.Card
{
    // The card's action at the foot of its hero (_3.3 R11 v3, R10.9), pure: the card's sticky call to action (the first Actions block in a
    // footer look, BlockKindDefinition.FooterVariants) -- the ONE focal action, drawn in the hero while the hero is in view and in the
    // sticky bar once it scrolled away (CardChromeRule). No Listen pill (DC-02: the audio plays in its block) and no guide start (DC-54:
    // the guide panel's head). It may be missing; the stack binds a second view of the block into the hero's action row.
    public static class HeroActionsRule
    {
        // The index of the picked entry (-1 = none)
        public static int Primary(IReadOnlyList<BlockStackBuilder.Entry> entries)
        {
            if (entries == null) return -1;
            for (int i = 0; i < entries.Count; i++)
            {
                var kind = entries[i].Definition;
                if (kind != null && kind.Key == BuiltInBlocks.ActionsKind && kind.IsFooter(entries[i].Variant)) return i;
            }
            return -1;
        }
    }
}
