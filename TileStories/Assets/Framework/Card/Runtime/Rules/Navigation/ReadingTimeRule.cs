// How many minutes a contents list (nav_contents) shows beside a block, pure.
// 0 = none. A composed kind shows its Reading Time set by hand, else Auto (the minutes its rows take at the visitor's words); any other kind its
// Reading Time field (whole minutes).
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public static class ReadingTimeRule
    {
        public static int Minutes(BlockKindDefinition kind, BlockInstanceData instance, WordAt at)
        {
            if (kind == null) return 0;
            if (BlockSurfaces.Composes(kind))
                return ElementRules.Minutes(new ElementScope(instance, kind, null, null, null), ElementRegistry.Shared, at);
            var field = kind.Field(BlockKindDefinition.MinutesField);
            if (field == null || instance == null) return 0;
            float typed = new BlockFieldReader(instance, WordAt.Author).Number(field);
            return Mathf.Max(0, Mathf.RoundToInt(typed));
        }
    }
}
