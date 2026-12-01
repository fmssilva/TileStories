using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // On tap (the Lab's src/world/on-tap.js and src/world/world.js worldHit and its click; round M2, the developer's review of
    // 2026-12-01; Unity PROPOSED OnTapLayout, OnTapButtons; Editor node 1.3 app.screens.on-tap). What a tap on the wall opens, and the
    // pure parts of what the On-tap look shows:
    //   - the place under the finger: a point within half the touch target (the nearest), else the smallest region the tap falls in;
    //   - the outcome: a feature answers first (also during a tour), else nothing during a tour, else the place's On-tap look, else
    //     the open look closes;
    //   - the look's pick: the place's own, else its level's, else the app's default (a design cell, 1.3);
    //   - the row: OnTapSettings.buttons, an item list over the app's one action registry (ItemListRule: the author's order, what the
    //     place offers, at most RowMax in one row that never wraps, more a warning); the media slot ("media") is the place's one
    //     medium's own button, or Media with its chooser when it offers several (OnTapSettings.media); the search's summary card has
    //     its own list (found). A coming-soon place, or one with no card, offers none: its tag opens its card's Coming soon state;
    //   - in the world: the placement (On the wall, Facing the phone; a lifted look always faces the phone), the Line (a design cell,
    //     each style's own) and its entrance; where the float stands is OnTapSpotRule's.
    // No action, medium or word is named here but the media slot's own key: each is the registry's.
    // Whether a press is a tap (a drag of the wall never taps a place) is one rule with the card's: README question 5.
    public static class OnTapRule
    {
        // One row, never wrapping: at most 5 shown (TAP_ROW_MAX; more is a warning in the Editor, never a lock)
        public const int RowMax = 5;

        // The media slot's action key: the one key On tap itself owns (it registers it: MediaSlot)
        public const string MediaSlotKey = "media";

        public static readonly ItemListSpec ButtonsSpec = new ItemListSpec("On tap › Buttons", ActionScope.Place, RowMax, "button");
        public static readonly ItemListSpec MediaSpec = new ItemListSpec("On tap › Media", ActionScope.Place, 0, "medium");
        public static readonly ItemListSpec FoundSpec = new ItemListSpec("On tap › From the search", ActionScope.Place, RowMax, "button");

        // On tap's Line: a design field, each style's own (Premium Straight, Playful Spring)
        public static readonly KnobDef LineDef = new KnobDef("line", "app.onTap.line", "Line", new[] { "straight", "spring", "none" },
            new Dictionary<string, string> { ["premium"] = "straight", ["playful"] = "spring" });

        // The On-tap components the looks pick by key (W's catalogue, the Lab's TAP_TAGS and TAP_ACTS)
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

        // The place under the finger (Lab worldHit): the nearest point within half the touch target (screen px), else the smallest
        // region (by its box) holding the tap's wall point; null when none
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

        // What a tap does (the Lab's click on the wall): a feature that answered first; else nothing while a tour plays; else the
        // place's look opens; else an open look closes
        public static WallTap Outcome(string hit, bool answered, bool tourPlaying, bool lookOpen)
        {
            if (answered) return new WallTap(WallTapKind.Handled, hit);
            if (tourPlaying) return new WallTap(WallTapKind.Nothing);
            if (!string.IsNullOrEmpty(hit)) return new WallTap(WallTapKind.Open, hit);
            return new WallTap(lookOpen ? WallTapKind.Close : WallTapKind.Nothing);
        }

        // The look a place picks for On tap: its own, else its level's, else the app's default (Lab placeLookId for "on tap")
        public static string LookId(string own, string level, string appDefault) =>
            !string.IsNullOrEmpty(own) ? own : !string.IsNullOrEmpty(level) ? level : appDefault ?? "";

        // The media the place offers (the media slot's chooser; the slot itself is never one of them) (Lab tapMedia)
        public static List<TapButton> Media(OnTapPlace p, OnTapSettings settings, ActionRegistry registry)
        {
            settings = settings ?? new OnTapSettings();
            if (p == null || p.Soon || !p.Card) return new List<TapButton>();
            var list = (settings.media ?? new List<ItemRef>()).Where(it => it != null && it.action != MediaSlotKey).ToList();
            return ItemListRule.Resolve(list, registry, MediaSpec, p.Context()).Shown.Select(s => TapButton.Of(s)).ToList();
        }

        // The place's row (Lab tapButtons): the buttons it offers in the author's order, the media slot as its one medium's own button
        // or Media with its chooser, at most RowMax; the ones past the cap and every problem returned. None for a coming-soon place.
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

        // The summary card's row from the search (D.app.onTap.found): the same kind of list; none for a coming-soon place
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

        // The media slot as an action On tap registers at boot (the Lab's actionDef("media")): offered when the place offers a medium
        // of the Media list; it stays (its chooser opens in place). settings: the app's On tap now (read at each offer)
        public static ActionDef MediaSlot(Func<OnTapSettings> settings, ActionRegistry registry, Func<ActionContext, bool> run)
        {
            return new ActionDef(MediaSlotKey, "The place's media (one: its own button; several: Media and its chooser)", "image", "tap_media", run,
                offers: ctx =>
                {
                    var list = (settings?.Invoke()?.media ?? new List<ItemRef>()).Where(it => it != null && it.action != MediaSlotKey).ToList();
                    return ItemListRule.Resolve(list, registry, MediaSpec, ctx).Shown.Count > 0;
                },
                stays: true, scopes: new[] { ActionScope.Place });
        }

        // The Editor's warnings for On tap's three lists, as written: an unknown action, more buttons than one row holds
        public static List<ItemProblem> Problems(OnTapSettings settings, ActionRegistry registry)
        {
            settings = settings ?? new OnTapSettings();
            return ItemListRule.Problems(settings.buttons, registry, ButtonsSpec)
                .Concat(ItemListRule.Problems(settings.media, registry, MediaSpec))
                .Concat(ItemListRule.Problems(settings.found, registry, FoundSpec)).ToList();
        }

        // Where the float stands: Facing the phone when the author says so or the look lifts its parts off the wall (Floating panels:
        // on_wall, depth_cm), else on the wall's plane
        public static TapFloatPlacement FloatPlacementOf(string placement, bool lifted) =>
            lifted || placement == "phone" ? TapFloatPlacement.Phone : TapFloatPlacement.Wall;

        // The Line for the phone's style and mode (a design cell: the cell, else the style's own)
        public static TapLine LineOf(OnTapSettings settings, string style, string mode)
        {
            string v = ThemeCellRule.Resolve(LineDef, settings?.line, null, style, mode).Value;
            return v == "spring" ? TapLine.Spring : v == "none" ? TapLine.None : TapLine.Straight;
        }

        // How the line enters with the float, by the look's form (its gate): Straight draws, Spring settles; Calm shows it still;
        // Reduced fades it in; Still shows it at once
        public static TapLineEntrance LineEntrance(TapLine line, EffectForm form)
        {
            if (line == TapLine.None) return TapLineEntrance.None;
            switch (form)
            {
                case EffectForm.Full: return line == TapLine.Spring ? TapLineEntrance.Settle : TapLineEntrance.Draw;
                case EffectForm.Reduced: return TapLineEntrance.Fade;
                default: return TapLineEntrance.Shown;
            }
        }

        // What the tag does when tapped: a coming-soon place opens its card's Coming soon state, a place with a card its card
        public static string TagAction(OnTapPlace p) => p == null ? "" : p.Soon ? "soon" : p.Card ? "card" : "";

        // The buttons sit inside the tag: the group "Links in the tag", or a tag that holds buttons with no group of its own
        public static bool ButtonsInTag(TapTag tag, TapActs acts) => acts?.Kind == "in_tag" || (tag != null && tag.Buttons && acts == null);

        public static TapTag TagOf(string key) => Tags.FirstOrDefault(t => t.Key == key);
        public static TapActs ActsOf(string key) => Acts.FirstOrDefault(a => a.Key == key);

        // Docked while a place opened from the search is off the screen; anchored at its place once in view (Lab tapDocked)
        public static TapPlacement PlacementOf(bool fromSearch, bool inView) => fromSearch && !inView ? TapPlacement.Docked : TapPlacement.Anchored;
    }
}
