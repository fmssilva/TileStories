// On tap's tap: the place under the finger, its outcome, its buttons.
// Place: the nearest point within half the touch target, else the smallest region; outcome: a feature first, none in a tour, else the look;
// the row is an item list (ItemListRule, at most RowMax, media slot = one medium's button or Media + chooser); no action named but the slot.
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class OnTapRule
    {
        public const int RowMax = 5;

        public const string MediaSlotKey = "media";

        public static readonly ItemListSpec ButtonsSpec = new ItemListSpec("On tap › Buttons", ActionScope.Place, RowMax, "button");
        public static readonly ItemListSpec MediaSpec = new ItemListSpec("On tap › Media", ActionScope.Place, 0, "medium");
        public static readonly ItemListSpec FoundSpec = new ItemListSpec("On tap › From the search", ActionScope.Place, RowMax, "button");

        public static readonly IReadOnlyList<TapTag> Tags = new[]
        {
            new TapTag("tag_comp_1", "Label", "label", false, false, false), new TapTag("tag_comp_2", "Chip", "chip", true, false, false),
            new TapTag("tag_comp_3", "Compact card", "card", true, true, false), new TapTag("tag_comp_4", "Immersive card", "immersive", true, true, true),
            new TapTag("tag_comp_5", "Floating panel", "panel", false, true, true),
        };

        public static readonly IReadOnlyList<TapActs> Acts = new[]
        {
            new TapActs("act_comp_1", "Radial ring", "radial"), new TapActs("act_comp_2", "Capsule", "capsule"),
            new TapActs("act_comp_3", "Links in the tag", "in_tag"), new TapActs("act_comp_4", "Dock", "dock"), new TapActs("act_comp_5", "Tiles", "tiles"),
        };

        public static string Hit(IReadOnlyList<TapCandidate> candidates, double sx, double sy, double wx, double wy, double touchTargetPx)
        {
            string best = null;
            double bd = double.MaxValue, half = touchTargetPx / 2;
            foreach (var c in candidates ?? new List<TapCandidate>())
            {
                if (c == null || c.Presence == TapPresence.Region || !c.OnScreen) continue;
                double d = Math.Sqrt((c.ScreenX - sx) * (c.ScreenX - sx) + (c.ScreenY - sy) * (c.ScreenY - sy));
                if (d <= half && d < bd)
                {
                    bd = d;
                    best = c.Id;
                }
            }
            if (best != null) return best;
            double area = double.MaxValue;
            foreach (var c in candidates ?? new List<TapCandidate>())
            {
                if (c == null || c.Presence == TapPresence.Point) continue;
                foreach (var r in c.Regions ?? new List<List<WallPoint>>())
                {
                    if (r == null || r.Count < 3 || !WallShapeRule.Inside(r, wx, wy)) continue;
                    double a = WallShapeRule.Box(r).Area;
                    if (a < area)
                    {
                        area = a;
                        best = c.Id;
                    }
                }
            }
            return best;
        }

        public static WallTap Outcome(string hit, bool answered, bool tourPlaying, bool lookOpen)
        {
            if (answered) return new WallTap(WallTapKind.Handled, hit);
            if (tourPlaying) return new WallTap(WallTapKind.Nothing);
            if (!string.IsNullOrEmpty(hit)) return new WallTap(WallTapKind.Open, hit);
            return new WallTap(lookOpen ? WallTapKind.Close : WallTapKind.Nothing);
        }

        public static string LookId(string own, string level, string appDefault) =>
            !string.IsNullOrEmpty(own) ? own : !string.IsNullOrEmpty(level) ? level : appDefault ?? "";

        public static List<TapButton> Media(OnTapPlace p, OnTapSettings settings, ActionRegistry registry)
        {
            settings = settings ?? new OnTapSettings();
            if (p == null || p.Soon || !p.Card) return new List<TapButton>();
            var list = (settings.media ?? new List<ItemRef>()).Where(it => it != null && it.action != MediaSlotKey).ToList();
            return ItemListRule.Resolve(list, registry, MediaSpec, p.Context()).Shown.Select(s => TapButton.Of(s)).ToList();
        }

        public static OnTapRow Buttons(OnTapPlace p, OnTapSettings settings, ActionRegistry registry)
        {
            settings = settings ?? new OnTapSettings();
            var row = new OnTapRow();
            if (p == null || p.Soon || !p.Card) return row;
            var md = Media(p, settings, registry);
            var res = ItemListRule.Resolve(settings.buttons, registry, ButtonsSpec, p.Context());
            TapButton Slot(ShownItem s)
            {
                if (s.Action != MediaSlotKey) return TapButton.Of(s);
                if (md.Count == 1) return new TapButton(md[0].Action, md[0].Icon, md[0].Word, md[0].Stays, true);
                return TapButton.Of(s, true, md);
            }
            row.Buttons.AddRange(res.Shown.Select(Slot));
            row.Hidden.AddRange(res.Hidden.Select(Slot));
            row.Problems.AddRange(res.Problems);
            return row;
        }

        public static OnTapRow Found(OnTapPlace p, OnTapSettings settings, ActionRegistry registry)
        {
            settings = settings ?? new OnTapSettings();
            var row = new OnTapRow();
            if (p == null || p.Soon || !p.Card) return row;
            var res = ItemListRule.Resolve(settings.found, registry, FoundSpec, p.Context());
            row.Buttons.AddRange(res.Shown.Select(s => TapButton.Of(s)));
            row.Hidden.AddRange(res.Hidden.Select(s => TapButton.Of(s)));
            row.Problems.AddRange(res.Problems);
            return row;
        }

        public static ActionDef MediaSlot(Func<OnTapSettings> settings, ActionRegistry registry, Func<ActionContext, bool> run)
        {
            return new ActionDef(MediaSlotKey, "The place's media (one: its own button; several: Media and its chooser)", TsIcons.Media, "tap_media", run,
                offers: ctx =>
                {
                    var list = (settings?.Invoke()?.media ?? new List<ItemRef>()).Where(it => it != null && it.action != MediaSlotKey).ToList();
                    return ItemListRule.Resolve(list, registry, MediaSpec, ctx).Shown.Count > 0;
                },
                stays: true, scopes: new[] { ActionScope.Place }, role: ActionRole.Media);
        }

        public static List<ItemProblem> Problems(OnTapSettings settings, ActionRegistry registry)
        {
            settings = settings ?? new OnTapSettings();
            return ItemListRule.Problems(settings.buttons, registry, ButtonsSpec)
                .Concat(ItemListRule.Problems(settings.media, registry, MediaSpec))
                .Concat(ItemListRule.Problems(settings.found, registry, FoundSpec)).ToList();
        }

        public static TapFloatPlacement FloatPlacementOf(string facing, bool lifted) =>
            lifted || facing == "phone" ? TapFloatPlacement.Phone : TapFloatPlacement.Wall;

        public static TapLineEntrance LineEntrance(string line, EffectForm form)
        {
            if (line == "none") return TapLineEntrance.None;
            switch (form)
            {
                case EffectForm.Full: return line == "spring" || line == "pencil" ? TapLineEntrance.Shown : TapLineEntrance.Draw;
                case EffectForm.Reduced: return TapLineEntrance.Fade;
                default: return TapLineEntrance.Shown;
            }
        }

        public static string TagAction(OnTapPlace p) => p == null ? "" : p.Soon ? "soon" : p.Card ? "card" : "";

        public static bool ButtonsInTag(TapTag tag, TapActs acts) => acts?.Kind == "in_tag" || (tag != null && tag.Buttons && acts == null);

        public static TapTag TagOf(string key) => Tags.FirstOrDefault(t => t.Key == key);
        public static TapActs ActsOf(string key) => Acts.FirstOrDefault(a => a.Key == key);

        public static TapPlacement PlacementOf(bool fromSearch, bool inView) => fromSearch && !inView ? TapPlacement.Docked : TapPlacement.Anchored;
    }
}
