// The App tab's Celebration demo page (1.2.7): each celebration as the app asks for it, over a wall.
// The Helpers page's phone frames over the normal or the interior wall, each asked of Helpers.Celebrate with its kind only (the form is the kit's default)
// and pinned at a key moment: snap Rim at 0.3, 0.6 and 0.9 s, the re-snap, the still Rim and re-snap; the goal's star panel with 3, 1 and 0 of 3,
// the route's Medal, the still stars; the stars part (TsStars) 0-3. Form is the default each frame expects; the other forms sit on the options sheet.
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
            ("celebrate-rim-still", "Snap \u00b7 Rim under Reduce motion: the still glow and check", CelebrateKind.Snap, CelebrateRule.Rim, 0.6, 0, true),
            ("celebrate-resnap-still", "Re-snap under Reduce motion: the still check only", CelebrateKind.Resnap, CelebrateRule.Rim, 0.6, 0, true),
            ("celebrate-stars-3", "Goal \u00b7 Stars, 3 of 3 at 1.4 s", CelebrateKind.Goal, CelebrateRule.Stars, 1.4, 3, false),
            ("celebrate-stars-1", "Goal \u00b7 Stars, 1 of 3 at 0.6 s", CelebrateKind.Goal, CelebrateRule.Stars, 0.6, 1, false),
            ("celebrate-stars-0", "Goal \u00b7 Stars, 0 of 3 at 1.4 s", CelebrateKind.Goal, CelebrateRule.Stars, 1.4, 0, false),
            ("celebrate-medal", "Route complete \u00b7 Medal at 1.0 s", CelebrateKind.Route, CelebrateRule.Medal, 1.0, 0, false),
            ("celebrate-stars-still", "Goal \u00b7 Stars under Reduce motion", CelebrateKind.Goal, CelebrateRule.Stars, 0.6, 2, true),
        };

        public static bool Shows(Page page) => page is Page.Celebrations or Page.CelebrationsDark;

        public static VisualElement Build(Page page, Texture2D wall)
        {
            var tint = ComponentGalleryHelpers.Walls[page];
            var scroll = new TsScroll { name = "celebrations-page" };
            scroll.AddToClassList("cg-page");
            foreach (var form in Frames)
                ComponentGalleryHelpers.Add(scroll, form.Words, form.Name, wall, tint, false, f => Show(f, form.Kind, null, form.At, form.Stars, form.Still), HeightOf(form.Kind));
            scroll.Add(new TsText("Stars (TsStars): 0 \u00b7 1 \u00b7 2 \u00b7 3", "caption") { name = "celebrate-stars-sheet-words" });
            for (int n = 0; n <= CelebrateRule.MaxStars; n++) scroll.Add(new TsStars { name = "celebrate-stars-sheet-" + n, Count = n });
            ComponentGalleryOptions.Celebrations(scroll, wall, tint);
            return scroll;
        }

        // a goal's panel or medal is seen on a phone's height, between the search and the bar (the short strip put it on both bars)
        public const float GoalFrameH = 640f;

        internal static float HeightOf(CelebrateKind kind) => kind is CelebrateKind.Snap or CelebrateKind.Resnap ? ComponentGalleryHelpers.FrameH : GoalFrameH;

        internal static void Show(Frame f, CelebrateKind kind, string form, double at, int stars, bool still)
        {
            bool snap = kind is CelebrateKind.Snap or CelebrateKind.Resnap;
            var piece = new Rect(ComponentGalleryHelpers.Width * 0.32f, f.Area.yMin + f.Area.height * 0.28f, ComponentGalleryHelpers.Width * 0.36f, f.Area.height * 0.36f);
            if (snap) ComponentGalleryHelpers.Piece(f, piece);
            var lane = new VisualElement { name = f.Root.name + "-lane", pickingMode = PickingMode.Ignore };
            // a snap plays on the wall (the whole frame); a goal's layer is the free room between the chrome, as the app hosts it above its bar
            var room = snap ? new Rect(0f, 0f, ComponentGalleryHelpers.Width, f.Height) : f.Area;
            ComponentGalleryHelpers.Place(lane, room.x, room.y, room.width, room.height);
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
