// 4.3 Blocks > Dock height by family (MD-191, 194, 399): how high the dock opens for each kind of block
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The card's dock heights by family: one line per family, by its name, the number in centimetres. An empty cell inherits the
    // framework's (greyed, "inherits"); a value of its own shows "Own · Reset" and is the only thing written (card.json > dock.height_cm,
    // one entry per changed family); Reset takes the entry out. Visit is screen only: it has no dock height. A block's own height and its
    // On the wall choice are a place's card block (3.3.6, with U-MD3b). One inherit helper for every number (Inherit, as the world container).
    public static class CardDockRows
    {
        public const string DockRow = "card.blocks.dock-height-by-family";
        public const float MinCm = 2f, MaxCm = 10f, StepCm = 0.5f;
        private const string Framework = "the framework";

        [EditorRow(DockRow)]
        private static void Draw(EditorPartContext ctx, EditorIndex.Row row)
        {
            var config = ctx.Documents?.Config;
            var settings = config?.card_settings;
            if (settings == null) return;
            var dock = settings.dock ??= new CardDockSettings();
            var changes = dock.height_cm ??= new List<CardDockHeight>();
            foreach (var family in Families())
            {
                string name = CardFamilyNames.Name(config, family);
                if (family.Key == BuiltInFamilies.Visit)
                {
                    POIEditorToolWindow.DrawReadOnlyField(name, "Screen only", "Visit blocks stay on the screen: they have no dock height.");
                    continue;
                }
                float framework = CardDockRule.FrameworkCm(family.Key);
                float own = CardDockRule.FamilyChangeCm(settings, family.Key);
                string help = "How high the dock opens for " + name + " blocks, in centimetres (" + N(MinCm) + "-" + N(MaxCm) + "). Empty = the framework's "
                    + N(framework) + ".";
                float now = Inherit.Number(name, own < 0f ? WorldCell.Empty : own, framework, Framework, MinCm, MaxCm, StepCm, help);
                float asked = WorldCell.IsSet(now) ? now : -1f;
                if (!Mathf.Approximately(asked, own)) SetChange(changes, family.Key, asked);
            }
        }

        // The families that have a dock: the registered ones a visitor can navigate to, in the card's order (Animate has none until it is registered)
        private static IEnumerable<FamilyDefinition> Families() =>
            BlockRegistry.Shared.Families.Where(f => f.InNav).OrderBy(f => f.Order);

        // One family's change: set, or taken out (a negative cm)
        internal static void SetChange(List<CardDockHeight> changes, string family, float cm)
        {
            changes.RemoveAll(c => c == null || c.family == family);
            if (cm >= 0f) changes.Add(new CardDockHeight { family = family, cm = cm });
        }

        private static string N(float v) => v.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
    }
}
