// The App tab's Helpers demo page (1.2.5): every helper over a wall.
// Frames over the normal or the interior wall, the screen UI on top (search, dock, nav bar), each helper asked of Helpers: the right edge, a corner,
// the dock, the phone and person pair, run lengths 1-2-3-5, the rim light, the light's peak options, the mini-plan beacon, Full / Calm / Reduced.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using Page = TileStories.DevTools.ComponentGalleryHarness.Page;

namespace TileStories.DevTools
{
    public static class ComponentGalleryHelpers
    {
        public const float Width = 358f, FrameH = 300f, Bar = 46f, Gap = 8f;
        public const string Owner = "helpers-page";
        private const float PictureHeight = 1180f;

        public static double? Pin = 0.27;
        public static readonly float[] Peaks = { 0.25f, 0.35f, 0.5f };

        private static readonly Dictionary<Page, Vector4> Walls = new()
        {
            [Page.Helpers] = new Vector4(1f, 1f, 1f, 0f),
            [Page.HelpersDark] = new Vector4(0.42f, 0.8f, 1f, 0f),
        };

        public static bool Shows(Page page) => Walls.ContainsKey(page);

        private sealed class Frame
        {
            public VisualElement Root, World;
            public Rect Area;
            public List<Rect> Screen = new();
            public readonly List<System.Action> Moves = new();
        }

        public static VisualElement Build(Page page, Texture2D wall)
        {
            var tint = Walls[page];
            var scroll = new ScrollView(ScrollViewMode.Vertical) { name = "helpers-page", verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.AddToClassList("cg-page");
            Add(scroll, "Run at the right edge · ellipse", "helpers-right", wall, tint, false, f => Turn(f, new Rect(Width - 128f, 120f, 116f, 76f), 0f));
            Add(scroll, "Corner under the search (315°)", "helpers-corner", wall, tint, false, f => Turn(f, new Rect(Width - 128f, Bar + 2 * Gap, 116f, 76f), 315f));
            Add(scroll, "Down, the dock open", "helpers-dock", wall, tint, true, f => Turn(f, new Rect(130f, f.Area.yMax - 80f, 116f, 76f), 90f));
            Add(scroll, "Phone and person, one side", "helpers-pair", wall, tint, false, Pair);
            Add(scroll, "Run length 1 · 2 · 3 · 5", "helpers-lengths", wall, tint, false, Lengths);
            Add(scroll, "Edge light: rim", "helpers-rim", wall, tint, false, f => Turn(f, new Rect(Width - 128f, 120f, 116f, 76f), 20f, light: HelperLookRule.Rim));
            foreach (float peak in Peaks)
                Add(scroll, "Edge light peak " + peak.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " (option)", "helpers-peak-" + Mathf.RoundToInt(peak * 100f), wall, tint, false,
                    f => Turn(f, new Rect(Width - 128f, 120f, 116f, 76f), 0f).Part<EdgeIndicatorView>().Peak = peak);
            Add(scroll, "Toward a place off screen · beacon on the mini-plan", "helpers-beacon", wall, tint, false, Beacon);
            Add(scroll, "Full .09 s · Full .27 s · Calm after one run · Reduced", "helpers-motion", wall, tint, false, Motion);
            return scroll;
        }

        private static void Add(ScrollView page, string words, string name, Texture2D wall, Vector4 tint, bool dock, System.Action<Frame> fill)
        {
            page.Add(new TsText(words, "caption") { name = name + "-words" });
            var f = Phone(name, wall, tint, dock);
            page.Add(f.Root);
            fill(f);
            f.Root.RegisterCallback<GeometryChangedEvent>(_ => { foreach (var m in f.Moves) m(); });
            f.Root.schedule.Execute(() => { foreach (var m in f.Moves) m(); }).Every(16);
        }

        private static Frame Phone(string name, Texture2D wall, Vector4 tint, bool dock)
        {
            var f = new Frame { Root = new VisualElement { name = name, pickingMode = PickingMode.Ignore } };
            Size(f.Root, Width, FrameH);
            f.Root.style.overflow = Overflow.Hidden;
            f.Root.style.marginBottom = Gap;
            var photo = new TsGlassSource { name = name + "-wall", pickingMode = PickingMode.Ignore };
            Place(photo, 0f, 0f, Width, FrameH);
            if (wall != null) photo.Show(wall, Placement(wall), tint);
            f.Root.Add(photo);
            f.World = new VisualElement { name = name + "-world", pickingMode = PickingMode.Ignore };
            Place(f.World, 0f, 0f, Width, FrameH);
            f.Root.Add(f.World);
            var search = new TsField("search", "Search or ask") { name = name + "-search", Context = "chrome" };
            Place(search, Gap, Gap, Width - 2 * Gap, Bar);
            f.Root.Add(search);
            f.Screen.Add(new Rect(Gap, Gap, Width - 2 * Gap, Bar));
            float navY = FrameH - Bar - 2 * Gap;
            var nav = ComponentGalleryLevel4.MainBar(Gap, navY, Width - 2 * Gap, false, name + "-nav");
            f.Root.Add(nav);
            f.Screen.Add(new Rect(Gap, navY, Width - 2 * Gap, Bar + Gap));
            float bottom = navY - Gap;
            if (dock)
            {
                var shelf = new TsPanel("glass") { name = name + "-dock" };
                Place(shelf, Gap, navY - Bar - Gap, Width - 2 * Gap, Bar);
                f.Root.Add(shelf);
                f.Screen.Add(new Rect(Gap, navY - Bar - Gap, Width - 2 * Gap, Bar));
                bottom = navY - Bar - 2 * Gap;
            }
            f.Area = Rect.MinMaxRect(0f, Gap + Bar + Gap, Width, bottom);
            return f;
        }

        private static VisualElement Piece(Frame f, Rect at)
        {
            var piece = new TsMediaFrame(ComponentGalleryV12Page.Picture("paco_before_1755")) { name = f.Root.name + "-piece", pickingMode = PickingMode.Ignore };
            Place(piece, at.x, at.y, at.width, at.height);
            piece.Frame.style.height = at.height;
            f.World.Add(piece);
            return piece;
        }

        private static HelperHandle Turn(Frame f, Rect at, float deg, int? run = null, string light = null, double? pinned = null, VisualElement host = null)
        {
            Piece(f, at);
            var h = Helpers.Show(HelperKind.Turn, HelperTarget.On(host ?? f.World, f.Root.name + "-turn-" + deg + "-" + run), Owner);
            h.RunLength = run;
            h.EdgeLight = light;
            h.Pinned = pinned ?? Pin;
            f.Moves.Add(() => h.Move(new HelperTarget
            {
                Side = SideOf(deg), Deg = deg, Point = at.center, Anchor = at, Area = f.Area, Avoid = f.Screen, Chevron = 1f, Glow = 1f, Plate = 1f,
            }));
            return h;
        }

        private static void Pair(Frame f)
        {
            var at = new Rect(12f, 110f, 116f, 76f);
            var phone = Turn(f, at, 180f);
            var walk = Helpers.Show(HelperKind.Walk, HelperTarget.On(f.World, "helpers-pair-walk"), Owner);
            walk.Pinned = Pin;
            walk.Part<EdgeIndicatorView>().Lead = phone.Part<EdgeIndicatorView>();
            f.Moves.Add(() => walk.Move(new HelperTarget { Side = EdgeSide.Left, Point = at.center, Anchor = at, Area = f.Area, Avoid = f.Screen, Chevron = 1f, Plate = 1f }));
        }

        private static void Lengths(Frame f)
        {
            int[] runs = { 1, 2, 3, 5 };
            for (int i = 0; i < runs.Length; i++)
            {
                var at = new Rect(10f, f.Area.yMin + 4f + i * 42f, 60f, 34f);
                var lane = new VisualElement { name = "helpers-lane-" + runs[i], pickingMode = PickingMode.Ignore };
                Place(lane, 0f, 0f, Width, FrameH);
                lane.AddToClassList(UiMotion.CalmClass);
                f.World.Add(lane);
                var h = Turn(f, at, 0f, runs[i], pinned: 2.0, host: lane);
                lane.BringToFront();
                f.Moves.RemoveAt(f.Moves.Count - 1);
                var room = new Rect(0f, at.y - 4f, Width, at.height + 8f);
                f.Moves.Add(() => h.Move(new HelperTarget { Side = EdgeSide.Right, Point = at.center, Anchor = at, Area = room, Chevron = 1f, Glow = 0f, Plate = 1f }));
            }
        }

        private static void Beacon(Frame f)
        {
            var toward = Helpers.Show(HelperKind.Toward, HelperTarget.On(f.World, "helpers-toward"), Owner);
            toward.Pinned = Pin;
            f.Moves.Add(() => toward.Move(new HelperTarget
            {
                Side = EdgeSide.Left, Point = new Vector2(0f, f.Area.center.y), Area = f.Area, Avoid = f.Screen, Chevron = 1f, Glow = 1f, Plate = 1f,
            }));
            var panel = new TsPanel("glass") { name = "helpers-plan-panel" };
            float side = f.Area.height - 2 * Gap;
            Place(panel, Width - side - Gap, f.Area.yMin + Gap, side, side);
            f.Root.Add(panel);
            var plan = new TsMiniPlan { name = "helpers-plan" };
            Place(plan, Gap, Gap, side - 2 * Gap, side - 2 * Gap);
            panel.Add(plan);
            plan.Show((300f, 345f));
            plan.Beacon(new Vector2(0.72f, 0.22f));
            if (plan.BeaconView != null) plan.BeaconView.Pinned = Pin;
        }

        private static void Motion(Frame f)
        {
            var forms = new (string Class, double Pinned)[] { ("", 0.09), ("", 0.27), (UiMotion.CalmClass, 2.0), (UiMotion.ReducedClass, 0.27) };
            for (int i = 0; i < forms.Length; i++)
            {
                var lane = new VisualElement { name = "helpers-motion-" + i, pickingMode = PickingMode.Ignore };
                Place(lane, 0f, 0f, Width, FrameH);
                if (forms[i].Class != "") lane.AddToClassList(forms[i].Class);
                f.World.Add(lane);
                var at = new Rect(10f, f.Area.yMin + 4f + i * 42f, 60f, 34f);
                var h = Turn(f, at, 0f, pinned: forms[i].Pinned, host: lane);
                lane.BringToFront();
                f.Moves.RemoveAt(f.Moves.Count - 1);
                var room = new Rect(0f, at.y - 4f, Width, at.height + 8f);
                f.Moves.Add(() => h.Move(new HelperTarget { Side = EdgeSide.Right, Point = at.center, Anchor = at, Area = room, Chevron = 1f, Glow = 0f, Plate = 1f }));
            }
        }

        public static EdgeSide SideOf(float deg)
        {
            var d = EdgeIndicatorView.Direction(deg);
            return Mathf.Abs(d.x) >= Mathf.Abs(d.y) ? (d.x >= 0f ? EdgeSide.Right : EdgeSide.Left) : (d.y >= 0f ? EdgeSide.Bottom : EdgeSide.Top);
        }

        private static Vector4 Placement(Texture wall)
        {
            float shownW = PictureHeight * wall.width / wall.height;
            float x = (Width - shownW) * 0.3f, y = (FrameH - PictureHeight) * 0.4f;
            return new Vector4(Width / shownW, FrameH / PictureHeight, -x / shownW, (PictureHeight - FrameH + y) / PictureHeight);
        }

        private static void Size(VisualElement e, float w, float h)
        {
            e.style.width = w;
            e.style.height = h;
        }

        private static void Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = w;
            e.style.height = h;
        }
    }
}
