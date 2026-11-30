using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.Wall
{
    // On tap (the Lab's src/world/on-tap.js and src/world/world.js worldHit and its click; Unity PROPOSED OnTapLayout; Editor node 1.3
    // app.screens.on-tap: rows the-app-s-default-layout, on-tap-layouts, button-groups, the-base-button-order-the-auto-rule,
    // coming-soon-on-the-wall). What a tap on the wall opens, and the pure parts of what the On-tap look shows:
    //   - the place under the finger: a point within half the touch target (the nearest), else the smallest region the tap falls in;
    //   - the outcome: a feature answers first (also during a tour), else nothing during a tour, else the place's On-tap look, else
    //     the open look closes;
    //   - the look's pick: the place's own, else its level's, else the app's default (a design cell, 1.3);
    //   - the row: Story, Tour, Ask, Save and the media the card has, in the app's order, at most 8; a coming-soon place offers none,
    //     and its tag opens its card's Coming soon state; the row wraps at the media buttons when it does not fit.
    // Whether a press is a tap (a drag of the wall never taps a place) is one rule with the card's: README question 5.
    public static class OnTapRule
    {
        // One row holds every button the place offers, up to 8 (call 60 a)
        public const int RowMax = 8;

        public static readonly IReadOnlyList<TapButton> Base = new[]
        {
            new TapButton("card", "lines", "tap_story", false), new TapButton("tour", "tour", "tap_tour", false),
            new TapButton("ask", "spark", "tap_ask", false), new TapButton("save", "heart", "tap_save", false),
        };

        public static readonly IReadOnlyList<TapButton> MediaButtons = new[]
        {
            new TapButton("then_now", "compare", "tap_then_now", true), new TapButton("gallery", "gallery", "tap_gallery", true),
            new TapButton("model_screen", "ar", "tap_3d", true), new TapButton("pano", "compass", "tap_360", true),
        };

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

        // The media buttons a place shows: each On ("auto") when its card has the medium; none for a coming-soon place or one with no
        // card (Lab tapMedia)
        public static List<TapButton> Media(OnTapPlace p, OnTapSettings settings)
        {
            settings = settings ?? new OnTapSettings();
            if (p == null || p.Soon || !p.Card) return new List<TapButton>();
            return MediaButtons.Where(m => SwitchOf(settings, m.Action) != "off" && Has(p, m.Action)).ToList();
        }

        // The place's buttons in the app's order, at most 8; a coming-soon place offers none (its tag says Coming soon) (Lab tapButtons)
        public static List<TapButton> Buttons(OnTapPlace p, OnTapSettings settings)
        {
            settings = settings ?? new OnTapSettings();
            if (p == null || p.Soon || !p.Card) return new List<TapButton>();
            var order = settings.order ?? new List<string>();
            int Rank(TapButton b)
            {
                int i = order.IndexOf(b.Action);
                return i;
            }
            return Base.Concat(Media(p, settings)).Select((b, i) => (b, i)).OrderBy(x => Rank(x.b)).ThenBy(x => x.i).Select(x => x.b).Take(RowMax).ToList();
        }

        // Where the row may wrap: the first media button that follows a base button (Story, Tour, Ask and Save on top, the media below),
        // or -1 when the row has no such break (Lab tapRowHtml's break)
        public static int BreakAt(IReadOnlyList<TapButton> buttons)
        {
            for (int k = 1; k < (buttons?.Count ?? 0); k++)
                if (buttons[k].Media && !buttons[k - 1].Media) return k;
            return -1;
        }

        // What the tag does when tapped: a coming-soon place opens its card's Coming soon state, a place with a card its card
        public static string TagAction(OnTapPlace p) => p == null ? "" : p.Soon ? "soon" : p.Card ? "card" : "";

        // The buttons sit inside the tag: the group "Links in the tag", or a tag that holds buttons with no group of its own
        public static bool ButtonsInTag(TapTag tag, TapActs acts) => acts?.Kind == "in_tag" || (tag != null && tag.Buttons && acts == null);

        public static TapTag TagOf(string key) => Tags.FirstOrDefault(t => t.Key == key);
        public static TapActs ActsOf(string key) => Acts.FirstOrDefault(a => a.Key == key);

        // Docked while a place opened from the search is off the screen; anchored at its place once in view (Lab tapDocked)
        public static TapPlacement PlacementOf(bool fromSearch, bool inView) => fromSearch && !inView ? TapPlacement.Docked : TapPlacement.Anchored;

        private static string SwitchOf(OnTapSettings s, string action) =>
            action == "then_now" ? s.then_now : action == "gallery" ? s.gallery : action == "model_screen" ? s.model_screen : action == "pano" ? s.pano : "off";

        private static bool Has(OnTapPlace p, string action) =>
            action == "then_now" ? p.HasThenNow : action == "gallery" ? p.HasGallery : action == "model_screen" ? p.HasModel : action == "pano" && p.HasPano;
    }
}
