// The App tab's Helpers demo page (1.2.5): every helper over a wall.
// Frames over the normal or the interior wall, the home's screen UI on top (the app's search row, dock, main bar), each helper asked of Helpers: the right edge, a corner,
// the dock, Toward with its edge light + the mini-plan beacon, Full / Calm / Reduced, the show frame's 4 uses at 3 moments + Reduced, its card forms
// (bar, ring, corners zooming a detail); run lengths, the rim light and the light's peaks sit on the options sheet; the 3D helpers have their own stage on the running wall (HelpersWorldDemo).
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

        internal static readonly Dictionary<Page, Vector4> Walls = new()
        {
            [Page.Helpers] = new Vector4(1f, 1f, 1f, 0f),
            [Page.HelpersDark] = new Vector4(0.42f, 0.8f, 1f, 0f),
            [Page.Celebrations] = new Vector4(1f, 1f, 1f, 0f),
            [Page.CelebrationsDark] = new Vector4(0.42f, 0.8f, 1f, 0f),
        };

        public static bool Shows(Page page) => page is Page.Helpers or Page.HelpersDark;

        internal sealed class Frame
        {
            public VisualElement Root, World;
            public Rect Area;
            public float Height = FrameH;
            public List<Rect> Screen = new();
            public readonly List<System.Action> Moves = new();
        }

        public static VisualElement Build(Page page, Texture2D wall)
        {
            var tint = Walls[page];
            var scroll = new TsScroll { name = "helpers-page" };
            scroll.AddToClassList("cg-page");
            Add(scroll, "Run at the right edge · ellipse", "helpers-right", wall, tint, false, f => Turn(f, new Rect(Width - 128f, 120f, 116f, 76f), 0f));
            Add(scroll, "Corner under the search (315°)", "helpers-corner", wall, tint, false, f => Turn(f, new Rect(Width - 128f, Bar + 2 * Gap, 116f, 76f), 315f));
            Add(scroll, "Down, the dock open", "helpers-dock", wall, tint, true, f => Turn(f, new Rect(130f, f.Area.yMax - 80f, 116f, 76f), 90f));
            Add(scroll, "Toward a place off screen · beacon on the mini-plan", "helpers-beacon", wall, tint, false, Beacon);
            Add(scroll, "Full .09 s · Full .27 s · Calm after one run · Reduced", "helpers-motion", wall, tint, false, Motion);
            foreach (var (words, key, at) in FrameMoments)
                Add(scroll, "Highlight: the show frame " + words + " · a wall region, a point in a photo, look here, a piece's spot", "helpers-frame-" + key, wall, tint, false,
                    f => Highlights(f, at, key == "reduced"));
            Add(scroll, "Highlight on a card: a block's bar · the ring round a block · the corners on a picture's detail, zoomed", "helpers-card", wall, tint, false, f => CardForms(f, wall));
            ComponentGalleryOptions.Helpers(scroll, wall, tint);
            return scroll;
        }

        private static void CardForms(Frame f, Texture2D wall)
        {
            var lane = new TsPanel { name = f.Root.name + "-lane", pickingMode = PickingMode.Ignore }; // a card's blocks sit on its glass, as in the app (W4c)
            Place(lane, 0f, f.Area.yMin, Width, f.Area.height);
            f.World.Add(lane);
            var block = new TsText("A block the guide shows", "body") { name = f.Root.name + "-block" };
            Place(block, 28f, 10f, Width - 56f, 48f);
            var ringed = new TsText("A block in a ring", "body") { name = f.Root.name + "-ringed" };
            Place(ringed, 28f, 70f, Width - 56f, 48f);
            var frame = new VisualElement { name = f.Root.name + "-picture-frame" };
            Place(frame, 28f, 132f, 168f, 96f);
            frame.style.overflow = Overflow.Hidden;
            var picture = new VisualElement { name = f.Root.name + "-picture", pickingMode = PickingMode.Ignore };
            Place(picture, 0f, 0f, 168f, 96f);
            if (wall != null) picture.style.backgroundImage = wall;
            frame.Add(picture);
            lane.Add(block);
            lane.Add(ringed);
            lane.Add(frame);
            var bar = HelperTarget.On(lane, f.Root.name + "-bar");
            (bar.Form, bar.Follow) = (Helpers.Bar, block);
            Helpers.Show(HelperKind.Highlight, bar, Owner);
            var ring = HelperTarget.On(lane, f.Root.name + "-ring");
            (ring.Form, ring.Follow) = (Helpers.Ring, ringed);
            Helpers.Show(HelperKind.Highlight, ring, Owner);
            var corners = HelperTarget.On(frame, f.Root.name + "-corners");
            corners.Zoom = picture;
            var h = Helpers.Show(HelperKind.Highlight, corners, Owner);
            h.Pinned = Pin;
            var detail = new Rect(72f, 30f, 36f, 26f);
            h.Part<TsShowFrame>().SetRect(detail);
            float zoom = ShowFrameRule.Factor(detail.size, new Vector2(168f, 96f));
            h.Zoom.Glide(ShowFrameRule.ZoomS, u =>
            {
                float k = Mathf.Lerp(1f, zoom, u);
                var at = new Vector2(84f, 48f) - detail.center * k;
                picture.style.transformOrigin = new TransformOrigin(0f, 0f);
                picture.style.scale = new Scale(new Vector3(k, k, 1f));
                picture.style.translate = new Translate(at.x * Mathf.Clamp01(u), at.y * Mathf.Clamp01(u));
                h.Part<TsShowFrame>().SetRect(new Rect(at * Mathf.Clamp01(u) + detail.position * k, detail.size * k));
            });
        }

        internal static void Add(ScrollView page, string words, string name, Texture2D wall, Vector4 tint, bool dock, System.Action<Frame> fill, float height = FrameH)
        {
            page.Add(new TsText(words, "caption") { name = name + "-words" });
            var f = Phone(name, wall, tint, dock, height);
            page.Add(f.Root);
            fill(f);
            f.Root.RegisterCallback<GeometryChangedEvent>(_ => { foreach (var m in f.Moves) m(); });
            f.Root.schedule.Execute(() => { foreach (var m in f.Moves) m(); }).Every(16);
        }

        // a demo's wall picture as the glass source: the parts on it see the real wall under them (a plain picture gave TsVolume a wrong ground)
        internal static VisualElement Wall(Texture2D backdrop, string cls = "cg-pic")
        {
            var wall = new TsGlassSource { Covers = true, pickingMode = PickingMode.Ignore };
            wall.AddToClassList(cls);
            if (backdrop != null) wall.Show(backdrop, new Vector4(1f, 1f, 0f, 0f), new Vector4(1f, 1f, 1f, 0f));
            return wall;
        }

        internal static Frame Phone(string name, Texture2D wall, Vector4 tint, bool dock, float height = FrameH)
        {
            var f = new Frame { Root = new VisualElement { name = name, pickingMode = PickingMode.Ignore }, Height = height };
            Size(f.Root, Width, height);
            f.Root.style.overflow = Overflow.Hidden;
            f.Root.style.marginBottom = Gap;
            var photo = new TsGlassSource { name = name + "-wall", pickingMode = PickingMode.Ignore };
            Place(photo, 0f, 0f, Width, height);
            if (wall != null) photo.Show(wall, Placement(wall, height), tint);
            f.Root.Add(photo);
            f.World = new VisualElement { name = name + "-world", pickingMode = PickingMode.Ignore };
            Place(f.World, 0f, 0f, Width, height);
            f.Root.Add(f.World);
            f.Root.Add(ComponentGalleryV12Page.HomeSearch(name, Gap, Gap, Width - 2 * Gap));
            f.Screen.Add(new Rect(Gap, Gap, Width - 2 * Gap, Bar));
            float navY = height - Bar - 2 * Gap;
            var nav = ComponentGalleryLevel4.MainBar(Gap, navY, Width - 2 * Gap, false, name + "-nav");
            nav.style.top = StyleKeyword.Auto; // the bar keeps its own height (words under the icons), its foot on the frame's foot
            nav.style.bottom = Gap;
            f.Root.Add(nav);
            f.Screen.Add(new Rect(Gap, navY, Width - 2 * Gap, Bar + Gap));
            float bottom = navY - Gap;
            if (dock)
            {
                var shelf = new TsPanel() { name = name + "-dock" };
                Place(shelf, Gap, navY - Bar - Gap, Width - 2 * Gap, Bar);
                f.Root.Add(shelf);
                f.Screen.Add(new Rect(Gap, navY - Bar - Gap, Width - 2 * Gap, Bar));
                bottom = navY - Bar - 2 * Gap;
            }
            f.Area = Rect.MinMaxRect(0f, Gap + Bar + Gap, Width, bottom);
            return f;
        }

        internal static VisualElement Piece(Frame f, Rect at)
        {
            var piece = new TsMediaFrame(ComponentGalleryV12Page.Picture("paco_before_1755")) { name = f.Root.name + "-piece", pickingMode = PickingMode.Ignore };
            Place(piece, at.x, at.y, at.width, at.height);
            piece.Frame.style.height = at.height;
            f.World.Add(piece);
            return piece;
        }

        internal static HelperHandle Turn(Frame f, Rect at, float deg, int? run = null, string light = null, double? pinned = null, VisualElement host = null)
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

        internal static void Lengths(Frame f)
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
            var panel = new TsPanel() { name = "helpers-plan-panel" };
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

        public static readonly (string Words, string Key, double At)[] FrameMoments =
        {
            ("flying in", "fly", 0.16), ("running its light", "run", 0.9), ("breathing", "breathe", 2.5), ("under Reduce motion", "reduced", 0.16),
        };

        private static void Highlights(Frame f, double at, bool reduced)
        {
            var lane = new TsPanel { name = f.Root.name + "-lane", pickingMode = PickingMode.Ignore }; // a card's blocks sit on its glass, as in the app (W4c)
            Place(lane, 0f, 0f, Width, FrameH);
            if (reduced) lane.AddToClassList(UiMotion.ReducedClass);
            f.World.Add(lane);
            var photo = new Rect(Width - 168f, f.Area.yMin + 6f, 156f, 88f);
            Piece(f, photo);
            lane.BringToFront();
            var uses = new (string Name, HelperKind Kind, Rect At)[]
            {
                ("region", HelperKind.Highlight, new Rect(12f, f.Area.yMin + 6f, 150f, 88f)),
                ("point", HelperKind.Highlight, new Rect(photo.x + 44f, photo.y + 16f, 52f, 40f)),
                ("look", HelperKind.Highlight, new Rect(24f, f.Area.yMax - 62f, 96f, 56f)),
                ("spot", HelperKind.Target, new Rect(Width - 162f, f.Area.yMax - 62f, 130f, 56f)),
            };
            foreach (var (name, kind, rect) in uses)
            {
                var h = Helpers.Show(kind, HelperTarget.On(lane, f.Root.name + "-" + name), Owner);
                h.Pinned = at;
                h.Part<TsShowFrame>().SetRect(rect);
            }
        }

        public static EdgeSide SideOf(float deg)
        {
            var d = EdgeIndicatorView.Direction(deg);
            return Mathf.Abs(d.x) >= Mathf.Abs(d.y) ? (d.x >= 0f ? EdgeSide.Right : EdgeSide.Left) : (d.y >= 0f ? EdgeSide.Bottom : EdgeSide.Top);
        }

        private static Vector4 Placement(Texture wall, float height)
        {
            float shownW = PictureHeight * wall.width / wall.height;
            float x = (Width - shownW) * 0.3f, y = (height - PictureHeight) * 0.4f;
            return new Vector4(Width / shownW, height / PictureHeight, -x / shownW, (PictureHeight - height + y) / PictureHeight);
        }

        private static void Size(VisualElement e, float w, float h)
        {
            e.style.width = w;
            e.style.height = h;
        }

        internal static void Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = w;
            e.style.height = h;
        }
    }
}
