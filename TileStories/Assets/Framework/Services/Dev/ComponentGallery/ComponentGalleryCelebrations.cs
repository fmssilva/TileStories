// The App tab's Celebration demo page (1.2.7): every form over a wall.
// The Helpers page's phone frames over the normal or the interior wall, each form asked of Helpers.Celebrate and pinned at a key moment: snap Rim at 0.3, 0.6 and 0.9 s,
// the re-snap, Seal, Burst, the still Rim and re-snap; the goal Stars with 3, 1 and 0 of 3, the Medal, Confetti, the still Stars; the stars part (TsStars) 0-3 as its options sheet.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using Page = TileStories.DevTools.ComponentGalleryHarness.Page;
using Frame = TileStories.DevTools.ComponentGalleryHelpers.Frame;

namespace TileStories.DevTools
{
    public static class ComponentGalleryCelebrations
    {
        public const string Owner = "celebrations-page";

        public static readonly (string Name, string Words, CelebrateKind Kind, string Form, double At, int Stars, bool Still)[] Frames =
        {
            ("celebrate-rim-30", "Snap \u00b7 Rim at 0.3 s: the glow swells, the light runs round", CelebrateKind.Snap, CelebrateRule.Rim, 0.3, 0, false),
            ("celebrate-rim-60", "Snap \u00b7 Rim at 0.6 s: the wave on the wall", CelebrateKind.Snap, CelebrateRule.Rim, 0.6, 0, false),
            ("celebrate-rim-90", "Snap \u00b7 Rim at 0.9 s: sparks (Playful: stars) and the check", CelebrateKind.Snap, CelebrateRule.Rim, 0.9, 0, false),
            ("celebrate-resnap", "Re-snap at 0.5 s: the light run and the check only", CelebrateKind.Resnap, CelebrateRule.Rim, 0.5, 0, false),
            ("celebrate-seal", "Snap \u00b7 Seal (option) at 0.5 s", CelebrateKind.Snap, CelebrateRule.Seal, 0.5, 0, false),
            ("celebrate-burst", "Snap \u00b7 Burst (option) at 0.3 s", CelebrateKind.Snap, CelebrateRule.Burst, 0.3, 0, false),
            ("celebrate-rim-still", "Snap \u00b7 Rim under Reduce motion: the still glow and check", CelebrateKind.Snap, CelebrateRule.Rim, 0.6, 0, true),
            ("celebrate-resnap-still", "Re-snap under Reduce motion: the still check only", CelebrateKind.Resnap, CelebrateRule.Rim, 0.6, 0, true),
            ("celebrate-stars-3", "Goal \u00b7 Stars, 3 of 3 at 1.4 s", CelebrateKind.Goal, CelebrateRule.Stars, 1.4, 3, false),
            ("celebrate-stars-1", "Goal \u00b7 Stars, 1 of 3 at 0.6 s", CelebrateKind.Goal, CelebrateRule.Stars, 0.6, 1, false),
            ("celebrate-stars-0", "Goal \u00b7 Stars, 0 of 3 at 1.4 s", CelebrateKind.Goal, CelebrateRule.Stars, 1.4, 0, false),
            ("celebrate-medal", "Route complete \u00b7 Medal at 1.0 s", CelebrateKind.Route, CelebrateRule.Medal, 1.0, 0, false),
            ("celebrate-confetti", "Goal \u00b7 Confetti (option) at 0.5 s", CelebrateKind.Goal, CelebrateRule.Confetti, 0.5, 0, false),
            ("celebrate-stars-still", "Goal \u00b7 Stars under Reduce motion", CelebrateKind.Goal, CelebrateRule.Stars, 0.6, 2, true),
        };

        public static bool Shows(Page page) => page is Page.Celebrations or Page.CelebrationsDark;

        public static VisualElement Build(Page page, Texture2D wall)
        {
            var tint = ComponentGalleryHelpers.Walls[page];
            var scroll = new ScrollView(ScrollViewMode.Vertical) { name = "celebrations-page", verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-page");
            foreach (var form in Frames)
                ComponentGalleryHelpers.Add(scroll, form.Words, form.Name, wall, tint, false, f => Show(f, form.Kind, form.Form, form.At, form.Stars, form.Still));
            scroll.Add(new TsText("Stars (TsStars): 0 \u00b7 1 \u00b7 2 \u00b7 3", "caption") { name = "celebrate-stars-sheet-words" });
            for (int n = 0; n <= CelebrateRule.MaxStars; n++) scroll.Add(new TsStars { name = "celebrate-stars-sheet-" + n, Count = n });
            return scroll;
        }

        private static void Show(Frame f, CelebrateKind kind, string form, double at, int stars, bool still)
        {
            bool snap = kind is CelebrateKind.Snap or CelebrateKind.Resnap;
            var piece = new Rect(ComponentGalleryHelpers.Width * 0.32f, f.Area.yMin + f.Area.height * 0.28f, ComponentGalleryHelpers.Width * 0.36f, f.Area.height * 0.36f);
            if (snap) ComponentGalleryHelpers.Piece(f, piece);
            var lane = new VisualElement { name = f.Root.name + "-lane", pickingMode = PickingMode.Ignore };
            ComponentGalleryHelpers.Place(lane, 0f, 0f, ComponentGalleryHelpers.Width, ComponentGalleryHelpers.FrameH);
            if (still) lane.AddToClassList(UiMotion.ReducedClass);
            (snap ? f.World : f.Root).Add(lane);
            var target = HelperTarget.On(lane, f.Root.name + "-celebration");
            target.Anchor = piece;
            target.Form = form;
            target.Stars = stars;
            if (!snap) target.Next = () => { };
            var h = Helpers.Celebrate(kind, target, Owner);
            if (h != null) h.Pinned = at;
        }
    }
}
