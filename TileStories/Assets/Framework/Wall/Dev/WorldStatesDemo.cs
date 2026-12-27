// The place-states stage: one place on the running wall, each state.
// The world container's place-states stage (Dev; TileStories.DevTools): one place on the running wall put in each state of PlaceGroupRule; the group applies each state's look (PlaceView), the stage only opens On tap, the card and lays a piece.
// 1.2.8's ▶ (Place states, Placing hints with Toward: the place whose spot lies farthest off at that angle on the flat wall, a dock open; Follow / Stay (Hold: laid and snapped in that mode, TurnAway: the Mock yaws the camera by TurnShare 0.75 of the horizontal field of view, the flat wall pans by PanShare 0.9 of the screen width; again turns back), Off the wall (Start, Lost, Continued, Found, Away: a piece laid, the Mock turns (right, or left: side −1) by AwayStepDeg till the whole wall leaves the free area, WallPlanFlow.SeenFrom), Flight, Visitor position (AR only; Walk steps VisitorSteps (StandOff: the visitor that far off the best spot): the place to the left, right, far, near, diagonal, the arrival (off, then at the best spot once the hint shows), Toward (the chosen place farthest off screen); Standing frames the place from the front, Step back asks the piece to be seen from Too close + the Ok band + StepM; the flat wall has none), Handling with its View and Depth (the move arrows open; Between with a depth: laid and posed from the front, then the camera steps between), At once (AtOnceCases: 1-10 floats from the wall's card pictures (Pictures: distinct files, alternating shapes), real sizes AtOnceCm (the crowded card CrowdCm over a tall dock), every marker standing in front of the wall moved onto the wall plane (OnTheWall, MarkerCm, reseated; the test room's mid-room markers would stand in front of the gallery; Reset puts them back), one a 3D (Model: its still, no frame), the scroll flow (StaggerS: the snapped piece, then one float each), laid together from their own thumbnails in the dock, the place's own snapped, a tall dock for the tight case), Record (5.1's ▶: a record that fits a place flies to its spot, its 3 points or its place's box, a model sized by its bounds (U-WC2-6), else it floats; on the wall's shape now, a U kept): the visitor standing well, the camera framing the piece), 3.1.3's ▶ and the prints (WorldLayerHoldSceneTests, WorldPlacingSceneTests, OffWallSceneTests, WorldPrintSceneTests, StandingSceneTests, PieceHandlingSceneTests, WorldArrangeSceneTests) call the same Show, Lay, OffWall, Print, Standing, Handling; the docks are kit parts only; Handling's dock thumbnail lays the piece again. U-WC2-MARK: no state hides the wall's markers; they draw under the pieces (WorldStackRule) and the place's own one shows as a tab at its piece's edge. U-WC2-DEPTH: Layers (1.2.8 › World layers ▶, LayerViews: Front, 45°): the place's own snapped + 2 floats, the newest pushed back to PushedCm (PushBack) once they settle, and the reserved rows' placeholders (Reserve, seated through WorldLayers, each over what it must read against: Surface flat under the snapped piece's corner, 3D helpers under the move arrows, Opaque 3D 20 cm off over a float's corner, or where the caller says; U-WORLD-LAYERS-1); prints on the Panorama wall. Shape: the wall as its own faces, a U (UArmShare, two +90 turns) or Round12 (12 faces 30 degrees apart), in memory only, Reset puts its own back; each helper (Look, Reserve, OnTheWall, At) stands on its place's face (FaceOf), a placeholder only over a drawing within OverFaceCm of that face (U-WORLD-FACES). U-WC2-SELECT-1: KeepCases (1.2.8 › Which stay ▶ «Who stays»: the study's F1 and F3 before and after; Steps: f<importance> a float from its own thumbnail, s another place's snapped; Pin: the place's own snapped is the pinned item), laid one by one.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class WorldStatesDemo
    {
        public static PlaceWorldGroup Staged(WallSession session) =>
            session != null && session.TryGetComponent(out WorldLayer layer) ? layer.Places.FirstOrDefault(g => g.State != PlaceState.Rest) : null;

        public static PlaceState ShownOn(WallSession session) => Staged(session)?.State ?? PlaceState.Rest;

        public static string PlaceOf(WallSession session, string poiId = null)
        {
            if (session == null) return null;
            if (!string.IsNullOrEmpty(poiId) && session.SpawnedMarkers.Any(m => m != null && m.PoiId == poiId)) return poiId;
            var cam = Camera.main;
            return session.SpawnedMarkers.Where(m => m != null && m.gameObject.activeInHierarchy)
                .OrderBy(m => cam != null ? Vector3.Angle(cam.transform.forward, m.transform.position - cam.transform.position) : 0f)
                .Select(m => m.PoiId).FirstOrDefault();
        }

        public static PlaceState Next(WallSession session)
        {
            var all = PlaceGroupRule.States;
            var next = all[(all.ToList().IndexOf(ShownOn(session)) + 1) % all.Count];
            Show(session, next, Staged(session)?.PoiId);
            return next;
        }

        public static PlaceWorldGroup Show(WallSession session, PlaceState state, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            string place = PlaceOf(session, poiId);
            if (layer == null || place == null) return null;
            Reset(session);
            var group = layer.Place(place);
            var view = PlaceGroupRule.Of(state);
            if (view.OnTap == PlaceSeen.Shown && OnTapHost.Actions != null) OnTapHost.Of(session).TapPlace(place);
            if (view.Page != PlaceSeen.None && view.Page != PlaceSeen.Kept || state == PlaceState.Handling || state == PlaceState.Lost)
                group.Open(WorldClasses.Panel, null, WallPanelDemo.Card(session, place));
            if (view.Laid != PlaceSeen.None) Lay(session, group, place, state == PlaceState.Placing);
            group.Enter(state);
            return group;
        }

        public static WorldPiece Placing(WallSession session, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            string place = PlaceOf(session, poiId);
            if (layer == null || place == null) return null;
            Reset(session);
            return Lay(session, layer.Place(place), place, false);
        }

        public static WorldPiece Hold(WallSession session, PlacingHold hold, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            string place = PlaceOf(session, poiId);
            if (layer == null || place == null) return null;
            Reset(session);
            var group = layer.Place(place);
            Look(session, group, place, DemoView.Front);
            return Lay(session, group, place, false, null, hold);
        }

        public static bool TurnedAway => _facing.HasValue || _panned.HasValue;
        private static Pose? _facing;
        private static Vector2? _panned;
        public const float TurnShare = 0.75f, PanShare = 0.9f;

        public static bool TurnAway(WallSession session, bool away)
        {
            var cam = Camera.main;
            if (cam == null || session == null) return false;
            var flat = Object.FindFirstObjectByType<FlatWallView>();
            if (cam.orthographic && flat != null)
            {
                if (away == _panned.HasValue) return true;
                var by = new Vector2(-PanShare * Screen.width, 0f);
                flat.Pan(away ? by : -_panned.Value);
                _panned = away ? by : (Vector2?)null;
                return true;
            }
            if (away)
            {
                _facing ??= new Pose(cam.transform.position, cam.transform.rotation);
                float yaw = TurnShare * (float)StandingRule.Hfov(cam.fieldOfView, cam.aspect);
                return Face(session, new Pose(_facing.Value.position, Quaternion.AngleAxis(yaw, Vector3.up) * _facing.Value.rotation));
            }
            if (!_facing.HasValue) return true;
            bool back = Face(session, _facing.Value);
            _facing = null;
            return back;
        }

        private static bool Face(WallSession session, Pose pose)
        {
#if UNITY_EDITOR
            if (session.TryGetComponent(out MockLocalizationProvider mock)) mock.Place(pose);
            else Camera.main.transform.SetPositionAndRotation(pose.position, pose.rotation);
            return true;
#else
            return false;
#endif
        }

        public static WorldPiece Lay(WallSession session, PlaceWorldGroup group, string place, bool carried, Rect? origin = null, PlacingHold hold = PlacingHold.Follow, bool pinned = false)
        {
            var item = new WorldItem { Id = "demo-" + place, Picture = WallPanelDemo.Guide(session, place).Photo, Pinned = pinned, Owner = pinned ? AtOnceOwner : "" };
            item.World.w = WorldMediaRule.Address(place);
            var aids = Aids(session, hold);
            var piece = group.Lay(item, carried ? aids.Carried() : aids, origin ?? DockRect());
            Commands(piece);
            return piece;
        }

        private static PlacingAids Aids(WallSession session, PlacingHold hold = PlacingHold.Follow) => PlacingAids.Visit(WorldClassResolver.SnapOverlapOf(WorldLayer.Of(session).World, WorldLayer.Of(session).App), hold);

        public static readonly string[] BarIcons = { "eye", "sparkle", "ar", "expand" };

        public static void Commands(WorldPiece piece)
        {
            if (piece == null || piece.Commands.Item.childCount > 0) return;
            foreach (var icon in BarIcons) piece.Commands.Item.Add(new TsIconButton(icon, "glass", "m") { name = "piece-" + icon });
        }

        public sealed class Printer
        {
            public TsTextPanel Dock;
            public TsScroll Text;
            public PathPage Page;
            public PlaceWorldGroup Group;
            public List<PrintSlot> Slots = new();
            public System.Action Unrow;

            public void Close()
            {
                Page?.Close();
                Unrow?.Invoke();
                Unrow = null;
                Dock?.RemoveFromHierarchy();
            }
        }

        public const string PrintOwner = "demo:printer";
        public static Printer Printing { get; private set; }

        public static Printer Print(WallSession session, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            string place = PlaceOf(session, poiId);
            var root = WorldLayers.Root(layer, WorldLayerId.ScreenUi);
            if (layer == null || place == null || root == null) return null;
            Reset(session);
            var p = Printing = new Printer { Group = layer.Place(place) };
            var guide = WallPanelDemo.Guide(session, place);
            p.Dock = new TsTextPanel("About", guide.Name, "") { name = "print-dock" };
            Seat(p.Dock, layer, root, 20f);
            p.Text = new TsScroll { name = "print-text" };
            p.Text.style.flexGrow = 1;
            p.Dock.Add(p.Text);
            var others = session.SpawnedMarkers.Where(m => m != null && m.PoiId != place).Select(m => m.PoiId).Distinct().Where(o => WallPanelDemo.Guide(session, o).Photo != null).Take(2).ToList();
            var pictures = new List<(string id, Texture photo, string spot)> { (place, guide.Photo, WorldMediaRule.Address(place)) };
            foreach (var o in others) pictures.Add((o, WallPanelDemo.Guide(session, o).Photo, ""));
            for (int i = 0; i < pictures.Count; i++)
            {
                p.Text.Add(new TsText(PrintWords[i % PrintWords.Length], "body") { name = "print-words-" + i });
                var (id, photo, spot) = pictures[i];
                var link = new TsPictureLink(photo as Texture2D, "", WallPanelDemo.Guide(session, id).Name) { name = "print-slot-" + i };
                p.Text.Add(link);
                var item = new WorldItem { Id = "print-" + id, Picture = photo, Owner = PrintOwner };
                item.World.w = spot;
                if (spot == "") item.World.verb = MediaWorldVerbs.Float;
                p.Slots.Add(new PrintSlot { Item = item, Slot = () => Rect(link) });
            }
            for (int i = 0; i < 9; i++) p.Text.Add(new TsText(PrintWords[(i + 1) % PrintWords.Length], "body") { name = "print-tail-" + i });
            root.Add(p.Dock);
            p.Unrow = layer.Add(WorldRow.Dock, () => ScreenFrame.RectOf(p.Dock));
            p.Page = new PathPage(PrintOwner, p.Dock) { Router = () => null, Motion = false };
            p.Page.Open(PrintOwner, "demo");
            p.Group.Laid += Commands;
            p.Group.Print(p.Slots, () => Rect(p.Text)?.yMin, Aids(session));
            return p;
        }

        public static TsTextPanel DemoDock { get; private set; }
        public static PathPage DemoPage { get; private set; }
        public static TsPictureLink Thumbnail { get; private set; }
        private static System.Action _undock;

        public const string HandlingOwner = "demo:handling";
        public static readonly PiecePose Sample = new(12f, Quaternion.AngleAxis(25f, new Vector3(1f, 1f, 0f).normalized), 1.3f);

        public static PiecePose PoseFor(DemoDepth depth, DemoView view)
        {
            var tilt = view == DemoView.Between && depth == DemoDepth.Front ? Quaternion.identity : Sample.Tilt;
            return new PiecePose(Sample.Twist, tilt, Sample.Scale, DemoViewRule.Metres(depth));
        }

        public static WorldPiece Handling(WallSession session, DemoView view = DemoView.Front, bool turned = true, string poiId = null, DemoDepth depth = DemoDepth.Wall, bool arrows = false)
        {
            var layer = WorldLayer.Of(session);
            if (layer == null) return null;
            Reset(session);
            string place = PlaceOf(session, poiId);
            if (place == null) return null;
            var group = layer.Place(place);
            bool after = turned && view == DemoView.Between && DemoViewRule.Metres(depth) > 0f;
            Look(session, group, place, after ? DemoView.Front : view, turned ? Sample.Scale : 1f, turned && !after ? DemoViewRule.Metres(depth) : 0f);
            var flow = layer.Standing;
            flow.PoseStandIn = () => Visitor(session, flow, StandingHint.Ok);
            OpenDock(session, layer, place);
            DemoPage = new PathPage(HandlingOwner, DemoDock) { Router = () => null, Motion = false };
            DemoPage.Open(HandlingOwner, "demo");
            WorldPiece piece = null;
            void LayIt()
            {
                piece = Lay(session, group, place, false, Rect(Thumbnail));
                if (piece != null && turned) piece.Snapped += Turn;
            }
            void Turn(WorldPiece p)
            {
                p.Snapped -= Turn;
                p.SetPose(PoseFor(depth, view));
                if (arrows) p.OpenGizmo();
                if (after) Look(session, group, place, view, Sample.Scale, DemoViewRule.Metres(depth));
            }
            Thumbnail = new TsPictureLink(WallPanelDemo.Guide(session, place).Photo as Texture2D, "", WallPanelDemo.Guide(session, place).Name, LayIt) { name = "demo-thumbnail" };
            DemoDock.Add(Thumbnail);
            LayIt();
            return piece;
        }

        public static void Look(WallSession session, PlaceWorldGroup group, string place, DemoView view, float scale = 1f, float depthM = 0f, float widthM = 0f, float slideM = 0f,
            float fill = DemoViewRule.Fill, float raise = DemoViewRule.Raise, bool fillWall = false)
        {
#if UNITY_EDITOR
            var cam = Camera.main;
            var wall = FaceOf(session, place);
            if (cam == null || wall == null || cam.orthographic || !session.TryGetComponent(out MockLocalizationProvider mock)) return;
            var spot = group.Spot(place, Vector2.one * (float)WorldItem.DefaultWidthM)?.Invoke();
            if (spot == null) return;
            var centre = (spot[0] + spot[1] + spot[2] + spot[3]) / 4f + Vector3.ProjectOnPlane(spot[1] - spot[0], wall.forward).normalized * slideM;
            float width = widthM > 0f ? widthM : Vector3.Distance(spot[0], spot[1]) * scale;
            float d = DemoViewRule.Distance(width, (float)StandingRule.Hfov(cam.fieldOfView, cam.aspect), fill);
            if (fillWall && PrintedSpan(centre) is var (top, bottom)) d = DemoViewRule.Within(d, raise, top, bottom, cam.fieldOfView);
            mock.Place(DemoViewRule.Of(view, centre, wall.forward, wall.up, d, cam.fieldOfView, raise, depthM));
            var seat = WorldLayers.Place(wall, centre, depthM * 100f);
            MockLocalizationProvider.OrbitTarget = () => seat;
#endif
        }

        internal static (float Top, float Bottom)? PrintedSpan(Vector3 at)
        {
            var root = UnityEngine.Object.FindFirstObjectByType<WallPrintsBackdrop>()?.Root;
            if (root == null) return null;
            var all = root.GetComponentsInChildren<Renderer>();
            if (all.Length == 0) return null;
            var b = all[0].bounds;
            foreach (var r in all) b.Encapsulate(r.bounds);
            return (b.max.y - at.y, at.y - b.min.y);
        }

        public static List<WorldPiece> Toward(WallSession session, float deg, bool dock = false, bool two = false, string poiId = null, StandingHint? walk = null)
        {
            var layer = WorldLayer.Of(session);
            var cam = Camera.main;
            var flat = Object.FindFirstObjectByType<FlatWallView>();
            if (layer == null || cam == null || flat == null) return null;
            Reset(session);
            if (dock) OpenDock(session, layer, PlaceOf(session, poiId));
            flat.ZoomTo(4f);
            var markers = session.SpawnedMarkers.Where(m => m != null && m.gameObject.activeInHierarchy && WallPanelDemo.Guide(session, m.PoiId).Photo != null && (poiId == null || m.PoiId == poiId)).ToList();
            float rad = deg * Mathf.Deg2Rad;
            var dir = new Vector2(Mathf.Cos(rad), -Mathf.Sin(rad));
            var mid = new Vector2(Screen.width / 2f, Screen.height / 2f);
            float Aim(MarkerView m)
            {
                var want = mid + dir * (0.85f * Mathf.Max(Screen.width, Screen.height));
                for (int i = 0; i < 6; i++) flat.Pan(want - WorldLayer.OnScreenPx(cam, m.transform.position));
                var v = WorldLayer.OnScreenPx(cam, m.transform.position) - mid;
                bool off = Mathf.Abs(v.x) > mid.x || Mathf.Abs(v.y) > mid.y;
                return off ? Vector2.Dot(v.normalized, dir) : -2f;
            }
            var best = markers.OrderByDescending(Aim).FirstOrDefault();
            if (best == null) return null;
            Aim(best);
            string place = best.PoiId;
            var group = layer.Place(place);
            if (walk is StandingHint hint)
            {
                layer.Standing.Forget();
                layer.Standing.PoseStandIn = () => Visitor(session, layer.Standing, hint);
            }
            if (!two) return new List<WorldPiece> { Lay(session, group, place, false) };
            var laid = new List<WorldPiece> { LayEntry(session, group, place, place, GalleryEntry) };
            var at = WorldLayer.OnScreenPx(cam, best.transform.position);
            string other = markers.Where(m => m.PoiId != place)
                .OrderByDescending(m => Vector2.Distance(WorldLayer.OnScreenPx(cam, m.transform.position), at)).Select(m => m.PoiId).FirstOrDefault();
            if (other != null) laid.Add(LayEntry(session, group, other, other, GalleryEntry));
            return laid;
        }

        public readonly struct AtOnceCase
        {
            public readonly string Name;
            public readonly int Floats;
            public readonly bool Snapped, Tight, Crowd, Model, Pin;
            public readonly float StaggerS;
            public readonly string[] Steps;

            public AtOnceCase(string name, int floats, bool snapped = false, bool tight = false, bool crowd = false, bool model = false, float staggerS = 0f) =>
                (Name, Floats, Snapped, Tight, Crowd, Model, StaggerS, Pin, Steps) = (name, floats, snapped, tight, crowd, model, staggerS, false, null);

            public AtOnceCase(string name, string steps, bool pin) =>
                (Name, Steps, Floats, Snapped, Pin, StaggerS, Tight, Crowd, Model) = (name, steps.Split(' '), steps.Split(' ').Length, pin, pin, WorldStatesDemo.StaggerS, false, false, false);
        }

        public static readonly AtOnceCase[] KeepCases =
        {
            new("F1 before: importance 1, 2, 5", "f1 f2 f5", false), new("F1 after: then 6, 3, none", "f1 f2 f5 f6 f3 f0", false),
            new("F3 before: the item pinned + 1, 2, 5", "f1 f2 f5", true), new("F3 after: two more snapped, then 6", "f1 f2 f5 s s f6", true),
        };

        public static readonly AtOnceCase[] AtOnceCases =
        {
            new("1 floating", 1), new("2 floating", 2), new("3 floating", 3), new("a 4th floating", 4), new("6 floating", 6), new("10 floating", 10),
            new("1 snapped + 2", 2, true), new("1 snapped + 3", 3, true), new("1 snapped + 5", 5, true), new("4 with a 3D", 4, model: true),
            new("1 snapped, then 3 by scrolling", 3, true, staggerS: StaggerS), new("tight", 3, false, true), new("crowded card", 10, false, false, true),
        };

        public const float StaggerS = 0.8f;

        public static readonly float[] AtOnceCm = { 50, 40, 35, 45, 40, 40, 30, 45, 35, 30 };

        public const string AtOnceOwner = "demo:at-once";
        public const float AtOnceFrame = 1.2f, TightFrame = 0.6f, TightDock = 55f;
        public static List<TsPictureLink> AtOnceThumbnails { get; } = new();

        public static void AtOnce(WallSession session, AtOnceCase c, string poiId = null, DemoView view = DemoView.Front, System.Action<List<WorldPiece>> laid = null)
        {
            var layer = WorldLayer.Of(session);
            string place = PlaceOf(session, poiId);
            if (layer == null || place == null) return;
            Reset(session);
            OnTheWall(session, place);
            var group = layer.Place(place);
            float wide = Camera.main != null ? Mathf.Pow(Mathf.Max(1f, Camera.main.aspect), 1.5f) : 1f;
            Look(session, group, place, view, 1f, 0f, (c.Tight ? TightFrame : AtOnceFrame) * wide * (float)WorldItem.DefaultWidthM);
            OpenDock(session, layer, place, c.Tight || c.Crowd ? TightDock : 20f);
            var row = new VisualElement { name = "demo-at-once-row" };
            row.style.flexDirection = FlexDirection.Row;
            DemoDock.Add(row);
            var photos = session.SpawnedMarkers.Where(m => m != null && m.PoiId != place).Select(m => m.PoiId).Distinct().Where(o => WallPanelDemo.Guide(session, o).Photo != null).ToList();
            if (photos.Count == 0) photos.Add(place);
            var pictures = Pictures(session);
            var thumbs = new List<(TsPictureLink link, WorldItem item, string snapOf)>();
            var steps = c.Steps ?? Enumerable.Repeat("f", c.Floats).ToArray();
            int floats = 0, snaps = 0;
            if (c.Snapped)
            {
                var own = new TsPictureLink(WallPanelDemo.Guide(session, place).Photo as Texture2D, "", WallPanelDemo.Guide(session, place).Name) { name = "at-once-own" };
                row.Add(own);
                AtOnceThumbnails.Add(own);
            }
            foreach (var step in steps)
            {
                if (step == "s")
                {
                    thumbs.Add((null, null, photos[snaps++ % photos.Count]));
                    continue;
                }
                int i = floats++;
                string o = photos[i % photos.Count];
                var picture = pictures.Count > 0 ? pictures[i % pictures.Count] : WallPanelDemo.Guide(session, o).Photo;
                var item = new WorldItem { Id = "at-once-" + i + "-" + o, Picture = picture, Owner = AtOnceOwner };
                item.World.verb = MediaWorldVerbs.Float;
                item.World.width_cm = c.Crowd ? CrowdCm : AtOnceCm[i % AtOnceCm.Length];
                if (c.Model && i == 1) item.Kind = MediaKind.Model;
                item.Importance = step.Length > 1 ? int.Parse(step.Substring(1)) : 0;
                var link = new TsPictureLink(item.Picture as Texture2D, "", WallPanelDemo.Guide(session, o).Name) { name = "at-once-" + i };
                row.Add(link);
                AtOnceThumbnails.Add(link);
                thumbs.Add((link, item, null));
            }
            DemoPage = new PathPage(AtOnceOwner, DemoDock) { Router = () => null, Motion = false };
            DemoPage.Open(AtOnceOwner, "demo");
            void LayAll()
            {
                if (c.Snapped) AtOncePieces.Add(Lay(session, group, place, false, Rect(AtOnceThumbnails[0]), pinned: c.Pin));
                if (c.StaggerS > 0f) { session.StartCoroutine(Stagger()); return; }
                foreach (var (link, item, snapOf) in thumbs) LayOne(link, item, snapOf);
                laid?.Invoke(AtOncePieces);
            }
            void LayOne(TsPictureLink link, WorldItem item, string snapOf)
            {
                if (snapOf != null)
                {
                    AtOncePieces.Add(LayEntry(session, group, snapOf, snapOf, ""));
                    return;
                }
                var piece = group.Lay(item, Aids(session), Rect(link) ?? DockRect());
                Commands(piece);
                AtOncePieces.Add(piece);
            }
            System.Collections.IEnumerator Stagger()
            {
                foreach (var (link, item, snapOf) in thumbs)
                {
                    float t = Time.realtimeSinceStartup;
                    while (Time.realtimeSinceStartup - t < c.StaggerS) yield return null;
                    if (DemoDock == null) yield break;
                    LayOne(link, item, snapOf);
                }
                laid?.Invoke(AtOncePieces);
            }
            void Laid(GeometryChangedEvent e)
            {
                row.UnregisterCallback<GeometryChangedEvent>(Laid);
                if (DemoDock != null && row.panel != null) LayAll();
            }
            row.RegisterCallback<GeometryChangedEvent>(Laid);
        }

        public static List<WorldPiece> AtOncePieces { get; } = new();

        public const float CrowdCm = 150f, StepAspect = 0.2f;

        public static List<Texture2D> Pictures(WallSession session)
        {
            var config = session != null ? session.Config : null;
            var all = new List<Texture2D>();
            if (config?.pois == null) return all;
            var media = new ResourcesMediaSource(config.card_settings != null ? config.card_settings.media_resources_path : "");
            var seen = new HashSet<string>();
            foreach (var poi in config.pois)
                foreach (var f in TileStories.Card.CardMediaFilesRule.Files(poi, config.card_settings, TileStories.Card.BlockRegistry.Shared))
                    if (f.Kind == MediaRecordKinds.Picture && seen.Add(f.File) && media.Load<Texture2D>(f.File) is Texture2D t && t.height > 0) all.Add(t);
            var order = new List<Texture2D>();
            while (all.Count > 0)
            {
                float last = order.Count > 0 ? (float)order[^1].width / order[^1].height : 0f;
                var next = all.FirstOrDefault(t => Mathf.Abs((float)t.width / t.height - last) >= StepAspect) ?? all[0];
                order.Add(next);
                all.Remove(next);
            }
            return order;
        }

        private static readonly Dictionary<Transform, Vector3> _moved = new();

        private static void OnTheWall(WallSession session, string place)
        {
            var root = session != null ? session.MarkerSpawnRoot : null;
            if (root == null) return;
            foreach (var marker in session.SpawnedMarkers)
            {
                var at = marker != null ? marker.GetComponentInParent<POIAnchor>()?.transform : null;
                var face = marker != null ? marker.Face : null;
                if (at == null || at.parent != root || WorldDepth.Cm(marker.transform.position, face.position, face.forward) <= WorldDepth.MarkerCm + 0.01f) continue;
                if (!_moved.ContainsKey(at)) _moved[at] = at.localPosition;
                var p = face.InverseTransformPoint(at.position);
                at.position = face.TransformPoint(new Vector3(p.x, p.y, 0f) + WorldDepth.Off(Vector3.forward, WorldDepth.MarkerCm));
                marker.StackOn(face);
            }
        }

        private static void BackInTheRoom()
        {
            foreach (var kv in _moved)
                if (kv.Key != null)
                {
                    kv.Key.localPosition = kv.Value;
                    var m = kv.Key.GetComponentInChildren<MarkerView>();
                    if (m != null && kv.Key.parent != null) m.StackOn(kv.Key.parent);
                }
            _moved.Clear();
        }

        public static readonly AtOnceCase LayersCase = new("layers", 2, true);
        public static readonly DemoView[] LayerViews = { DemoView.Front, DemoView.Left45 };
        public const float PushedCm = 3f;

        public static void Layers(WallSession session, DemoView view, string poiId = null) =>
            AtOnce(session, LayersCase, poiId, view, pieces =>
            {
                PushedBack = pieces.LastOrDefault(p => p != null && p.Item.World.verb == MediaWorldVerbs.Float);
                Reserve(session, poiId);
            });

        public static readonly List<Renderer> Placeholders = new();
        public static readonly (WorldLayerId Id, float Cm, string Token)[] Reserved =
        {
            (WorldLayerId.Surface, 0f, "--ts-surf-category-3"), (WorldLayerId.Opaque3D, 20f, "--ts-surf-category-1"),
        };
        public const float PlaceholderM = 0.12f;

        public static void Reserve(WallSession session, string poiId = null, IReadOnlyDictionary<WorldLayerId, Vector3> at = null)
        {
            Unreserve();
            var layer = WorldLayer.Of(session);
            var root = session != null ? session.MarkerSpawnRoot : null;
            string place = PlaceOf(session, poiId);
            if (layer == null || root == null || place == null) return;
            var face = FaceOf(session, place);
            var spot = layer.Place(place).Spot(place, Vector2.one * (float)WorldItem.DefaultWidthM)?.Invoke();
            var centre = spot != null ? (spot[0] + spot[1] + spot[2] + spot[3]) / 4f - face.up * (float)WorldItem.DefaultWidthM : face.position;
            ThemeController.TryResolverFor(layer.WorldRoot(), out var theme);
            int seen = session.SpawnedMarkers.FirstOrDefault(m => m != null)?.gameObject.layer ?? root.gameObject.layer;
            for (int i = 0; i < Reserved.Length; i++)
            {
                var (id, cm, token) = Reserved[i];
                var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.Destroy(go.GetComponent<Collider>());
                go.name = "reserved " + id;
                go.layer = seen;
                go.transform.SetParent(root, false);
                var over = at != null && at.TryGetValue(id, out var given) ? given : Over(id, face) ?? centre + face.right * ((i - 0.5f) * PlaceholderM * 1.5f);
                go.transform.SetPositionAndRotation(WorldLayers.Place(face, WorldDepth.OnWall(over, face.position, face.forward), cm), face.rotation);
                go.transform.localScale = Vector3.one * PlaceholderM / Mathf.Max(1e-4f, root.lossyScale.x);
                var r = go.GetComponent<MeshRenderer>();
                r.sharedMaterial = new Material(Shader.Find(id == WorldLayerId.Opaque3D ? "Universal Render Pipeline/Unlit" : "Sprites/Default"))
                {
                    color = theme != null && theme.TryColour(token, out var c) ? c : default,
                };
                WorldLayers.Seat(r, id, cm);
                Placeholders.Add(r);
            }
        }

        private static Transform FaceOf(WallSession session, string place)
        {
            if (session == null) return null;
            var m = session.SpawnedMarkers.FirstOrDefault(v => v != null && v.PoiId == place);
            return m != null ? m.Face : session.Faces.Root;
        }

        public const float OverFaceCm = 60f;

        private static Vector3? Over(WorldLayerId id, Transform wall)
        {
            Renderer Drawn(WorldLayerId layer) => Object.FindObjectsByType<WorldLayerTag>(FindObjectsSortMode.InstanceID)
                .Where(t => t.Layer == layer && !t.OfRenderer.Under && t.TryGetComponent(out Renderer r) && r.enabled && r.gameObject.activeInHierarchy)
                .Select(t => t.GetComponent<Renderer>()).FirstOrDefault(r => Mathf.Abs(WorldDepth.Cm(r.bounds.center, wall.position, wall.forward)) < OverFaceCm);
            var target = id switch
            {
                WorldLayerId.Surface => Drawn(WorldLayerId.LaidPiece),
                _ => Drawn(WorldLayerId.FloatingPieces),
            };
            if (target == null) return null;
            var b = target.bounds;
            float Half(Vector3 axis) => Mathf.Abs(b.extents.x * axis.x) + Mathf.Abs(b.extents.y * axis.y) + Mathf.Abs(b.extents.z * axis.z);
            return id switch
            {
                WorldLayerId.Surface => b.center - wall.right * Half(wall.right) - wall.up * Half(wall.up),
                _ => b.center + wall.right * Half(wall.right) + wall.up * Half(wall.up),
            };
        }

        public static void Unreserve()
        {
            foreach (var r in Placeholders)
                if (r != null)
                {
                    Object.Destroy(r.sharedMaterial);
                    Object.Destroy(r.gameObject);
                }
            Placeholders.Clear();
        }

        public static WorldPiece PushedBack { get; private set; }

        public static bool PushBack(WorldPiece piece, float cm = PushedCm)
        {
            if (piece == null || !piece.Handling.Can(PieceHandle.Depth)) return false;
            piece.SetPose(piece.Pose.With(depth: piece.Depth + (cm - piece.WallCm) / 100f));
            return true;
        }

        private static void OpenDock(WallSession session, WorldLayer layer, string place, float heightPct = 20f)
        {
            var root = WorldLayers.Root(layer, WorldLayerId.ScreenUi);
            if (root == null) return;
            DemoDock = new TsTextPanel("About", WallPanelDemo.Guide(session, place).Name, PrintWords[0]) { name = "demo-dock" };
            Seat(DemoDock, layer, root, heightPct);
            root.Add(DemoDock);
            var shown = DemoDock;
            _undock = layer.Add(WorldRow.Dock, () => ScreenFrame.RectOf(shown));
        }

        private static void Seat(VisualElement dock, WorldLayer layer, VisualElement root, float heightPct)
        {
            dock.style.position = Position.Absolute;
            float rootW = root.worldBound.width, rootH = root.worldBound.height, gap = (float)WorldLayer.Gap;
            var bars = layer.Rows(WorldRow.Bar);
            var bar = bars.FirstOrDefault(b => b.W > b.H);
            var rail = bars.FirstOrDefault(b => b.H > b.W);
            dock.style.left = Length.Percent(3);
            dock.style.right = rail.H > 0 && rootW > 0 ? rootW - (float)rail.L + gap : Length.Percent(3);
            if (rootH <= 0) { dock.style.bottom = Length.Percent(2); dock.style.height = Length.Percent(heightPct); return; }
            float bottom = bar.W > 0 ? rootH - (float)bar.T + gap : rootH * 0.02f;
            float top = layer.Rows(WorldRow.Top).Select(t => (float)(t.T + t.H) + gap).DefaultIfEmpty(0f).Max();
            dock.style.bottom = bottom;
            dock.style.height = Mathf.Max(0f, Mathf.Min(rootH * heightPct / 100f, rootH - bottom - top));
        }

        public static void Scroll(Printer p, float to)
        {
            if (p?.Text == null) return;
            p.Text.scrollOffset = new Vector2(0, Mathf.Clamp(to, 0f, Mathf.Max(0f, p.Text.verticalScroller.highValue)));
        }

        private static Rect? Rect(VisualElement e)
        {
            var r = ScreenFrame.RectOf(e);
            return r.HasValue ? new Rect((float)r.Value.L, (float)r.Value.T, (float)r.Value.W, (float)r.Value.H) : (Rect?)null;
        }

        private static readonly string[] PrintWords =
        {
            "The palace stood right here, at the river's edge.",
            "In 1662 the royal procession crossed the square on its way to the chapel.",
            "On 1 November 1755 the earthquake and the fire took it.",
        };

        public enum OffWallStage { Start, Lost, Continued, Found, Away }

        public static OffWallStage OffWallShown { get; private set; } = OffWallStage.Away;

        public static OffWallStage OffWallNext => OffWallShown == OffWallStage.Away ? OffWallStage.Start : OffWallShown + 1;

        public static bool OffWallLost(WallSession session) =>
            session != null && session.TryGetComponent(out WallArSessionHost ar) && ar.DeviceStandIn == DeviceTracking.None;

        public static bool OffWall(WallSession session, string poiId = null) => OffWall(session, OffWallNext, poiId);

        public static bool OffWall(WallSession session, OffWallStage stage, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            if (layer == null) return false;
            var ar = WallArSessionHost.Of(session);
            var mock = session.GetComponent<MockLocalizationProvider>();
            OffWallShown = stage;
            switch (stage)
            {
                case OffWallStage.Start:
                    Reset(session);
                    layer.OffWall.Forget();
                    ar.Session.Restart();
                    ar.DeviceStandIn = DeviceTracking.None;
                    return true;
                case OffWallStage.Lost:
                    ar.DeviceStandIn = null;
                    if (mock != null) mock.Lock();
                    if (!layer.Places.Any(g => g.Pieces.Any(p => p != null)))
                    {
                        string place = PlaceOf(session, poiId);
                        if (place == null) return false;
                        Lay(session, layer.Place(place), place, false);
                    }
                    StandWell(session);
                    layer.StartCoroutine(LoseSoon(ar));
                    return true;
                case OffWallStage.Continued:
                    if (layer.OffWall.Asking == "") return false;
                    layer.OffWall.Answer(OffWallAnswer.Continue);
                    return true;
                case OffWallStage.Away:
                    return Away(session, true, poiId);
                default:
                    ar.DeviceStandIn = null;
                    if (mock != null) mock.Lock();
                    return true;
            }
        }

        public const float AwayStepDeg = 15f;

        public static bool Away(WallSession session, bool away, string poiId = null, int side = 1)
        {
            var layer = WorldLayer.Of(session);
            var cam = Camera.main;
            if (layer == null || cam == null) return false;
            if (!away) return TurnAway(session, false);
            var ar = WallArSessionHost.Of(session);
            if (ar != null) ar.DeviceStandIn = null;
            if (!layer.Places.Any(g => g.Pieces.Any(p => p != null)))
            {
                string place = PlaceOf(session, poiId);
                if (place == null) return false;
                Lay(session, layer.Place(place), place, false);
            }
            StandWell(session);
            if (_facing.HasValue) return true;
            var from = new Pose(cam.transform.position, cam.transform.rotation);
            for (float yaw = AwayStepDeg; yaw <= 180f; yaw += AwayStepDeg)
            {
                var pose = new Pose(from.position, Quaternion.AngleAxis(side < 0 ? -yaw : yaw, Vector3.up) * from.rotation);
                if (layer.WallPlan.SeenFrom(pose) && yaw < 180f) continue;
                _facing = from;
                return Face(session, pose);
            }
            return false;
        }

        public static void StandWell(WallSession session)
        {
            var flow = WorldLayer.Of(session)?.Standing;
            if (flow != null) flow.PoseStandIn = () => Visitor(session, flow, StandingHint.Ok);
        }

        private static System.Collections.IEnumerator LoseSoon(WallArSessionHost ar)
        {
            while (ar != null && ar.State != ArSessionState.Tracking && ar.State != ArSessionState.Limited) yield return null;
            yield return null;
            if (ar != null) ar.DeviceStandIn = DeviceTracking.None;
        }

        public const string GalleryEntry = "demo:gallery";
        public const double StepM = 1.2;

        public static List<WorldPiece> Standing(WallSession session, StandingHint hint, bool two = false, string poiId = null)
        {
            var layer = WorldLayer.Of(session);
            string place = PlaceOf(session, poiId);
            if (layer == null || place == null) return null;
            Reset(session);
            var group = layer.Place(place);
            Look(session, group, place, DemoView.Front);
            var laid = new List<WorldPiece> { LayEntry(session, group, place, place, two ? GalleryEntry : "") };
            if (two)
            {
                string other = session.SpawnedMarkers.Where(m => m != null && m.PoiId != place && m.gameObject.activeInHierarchy).Select(m => m.PoiId)
                    .FirstOrDefault(o => WallPanelDemo.Guide(session, o).Photo != null);
                if (other != null) laid.Add(LayEntry(session, group, other, other, GalleryEntry));
            }
            if (hint == StandingHint.StepBack)
            {
                double tooClose = session.Config?.standing?.too_close_m ?? WallStanding.TooCloseDefaultM;
                foreach (var p in laid) if (p != null) p.Item.World.stand_m = (float)(tooClose + StandingRule.OkBandM + StepM);
            }
            var flow = layer.Standing;
            flow.Forget();
            flow.PoseStandIn = () => Visitor(session, flow, hint);
            return laid;
        }

        public enum VisitorStep { Left, Right, Far, Near, Diagonal, Arrival, Toward }

        public static readonly VisitorStep[] VisitorSteps = (VisitorStep[])System.Enum.GetValues(typeof(VisitorStep));

        public static List<WorldPiece> Walk(WallSession session, VisitorStep step, string poiId = null)
        {
            var hint = step switch
            {
                VisitorStep.Left or VisitorStep.Arrival => StandingHint.Left,
                VisitorStep.Right => StandingHint.Right,
                VisitorStep.Far or VisitorStep.Diagonal => StandingHint.ComeCloser,
                VisitorStep.Near => StandingHint.StepBack,
                _ => StandingHint.Ok,
            };
            var laid = Standing(session, hint, false, poiId);
            if (laid == null) return null;
            var layer = WorldLayer.Of(session);
            var flow = layer.Standing;
            if (step == VisitorStep.Diagonal) StandOff(session, StepM, StepM * 1.5);
            if (step == VisitorStep.Arrival)
            {
                bool shown = false;
                flow.PoseStandIn = () =>
                {
                    shown |= flow.Shown != StandingHint.Ok;
                    return shown ? At(session, flow.Best.Along, flow.Best.Back) : Visitor(session, flow, StandingHint.Left);
                };
            }
            if (step == VisitorStep.Toward && FarOff(session) is MarkerView far) layer.Chosen.Show(far.PoiId, () => PlaceWorldGroup.FrameOf(far));
            return laid;
        }

        public static void StandOff(WallSession session, double along, double back)
        {
            var flow = WorldLayer.Of(session)?.Standing;
            if (flow != null) flow.PoseStandIn = () => At(session, flow.Best.Along + along, flow.Best.Back + back);
        }

        public static MarkerView FarOff(WallSession session)
        {
            var cam = Camera.main;
            if (session == null || cam == null) return null;
            return session.SpawnedMarkers.Where(m => m != null && m.gameObject.activeInHierarchy)
                .OrderByDescending(m => Mathf.Abs(cam.WorldToViewportPoint(m.transform.position).x - 0.5f)).FirstOrDefault();
        }

        public static WorldPiece StandAt(WallSession session, StandSpot spot, string poiId = null)
        {
            var laid = Standing(session, StandingHint.Ok, false, poiId);
            if (laid == null) return null;
            var layer = WorldLayer.Of(session);
            layer.Standing.PoseStandIn = () => At(session, spot.Along, spot.Back);
            return laid[0];
        }

        public const string RecordOwner = "demo:record";

        public static WorldPiece Record(WallSession session, MediaWorld world, Texture picture, MediaKind kind, string poiId = null, Bounds? box = null)
        {
            var layer = WorldLayer.Of(session);
            bool fits = WorldMediaRule.Verb(world) == WorldVerb.Snap;
            string place = PlaceOf(session, fits ? WorldMediaRule.Spot(world) : poiId);
            if (layer == null || place == null) return null;
            var shape = Shaped;
            Reset(session);
            Shape(session, shape);
            var group = layer.Place(place);
            var item = new WorldItem { Id = "record-" + place, Picture = picture != null ? picture : WallPanelDemo.Guide(session, place).Photo, Owner = RecordOwner, Kind = kind, Box = box };
            item.World.verb = fits ? MediaWorldVerbs.Fit : MediaWorldVerbs.Float;
            item.World.w = fits ? WorldMediaRule.Address(place) : "";
            item.World.match = fits && world?.match != null ? new List<MediaMatch>(world.match) : new List<MediaMatch>();
            item.World.width_cm = world?.width_cm ?? -1f;
            item.World.frame = world?.frame ?? "";
            var fit = fits ? PlaceWorldGroup.Fit(session.Config, place, item) : null;
            Look(session, group, place, DemoView.Front, 1f, 0f, AtOnceFrame * (fit is WorldMatch m ? WorldMatchRule.SizeM(m, item.Aspect, item.Shape).x : item.WidthM));
            var piece = group.Lay(item, Aids(session), DockRect());
            Commands(piece);
            return piece;
        }

        public static WorldPiece LayEntry(WallSession session, PlaceWorldGroup group, string photoOf, string spotOf, string entry)
        {
            var item = new WorldItem { Id = "demo-" + photoOf, Picture = WallPanelDemo.Guide(session, photoOf).Photo, Entry = entry };
            item.World.w = WorldMediaRule.Address(spotOf);
            var piece = group.Lay(item, Aids(session), DockRect());
            Commands(piece);
            return piece;
        }

        private static Vector3? Visitor(WallSession session, StandingFlow flow, StandingHint hint)
        {
            var best = flow.Best;
            double tooClose = session.Config?.standing?.too_close_m ?? WallStanding.TooCloseDefaultM;
            return hint switch
            {
                StandingHint.TooClose => At(session, best.Along, tooClose * 0.6),
                StandingHint.StepBack => At(session, best.Along, Mathf.Max(0.1f, (float)(best.Back - StepM))),
                StandingHint.ComeCloser => At(session, best.Along, best.Back + StepM * 1.5),
                StandingHint.Left => At(session, best.Along + StepM, best.Back),
                StandingHint.Right => At(session, best.Along - StepM, best.Back),
                _ => At(session, best.Along, best.Back),
            };
        }

        private static Vector3? At(WallSession session, double along, double back)
        {
            var wall = session != null ? WorldLayer.Of(session)?.Standing.Lead?.Wall ?? session.Faces.Root : null;
            var cam = Camera.main;
            if (wall == null) return null;
            bool facing = cam != null && Vector3.Dot(cam.transform.position - wall.position, wall.forward) < 0;
            return wall.position + wall.right.normalized * (float)along + WorldDepth.Off(wall.forward, (facing ? 1f : -1f) * (float)back * 100f);
        }

        public static Rect DockRect()
        {
            var cam = Camera.main;
            if (cam == null) return new Rect(0, 0, 0, 0);
            var f = ScreenFrame.Of(cam);
            return new Rect((float)(f.W * 0.3), (float)(f.H * 0.72), (float)(f.W * 0.4), (float)(f.H * 0.1));
        }

        public enum WallShape { Own, U, Round12 }

        public const double UArmShare = 0.3;

        public static WallShape Shaped { get; private set; }
        private static List<WallFace> _ownFaces;

        public static List<WallFace> FacesOf(WallShape shape, double widthCm, double heightCm)
        {
            var o = new List<WallFace>();
            if (shape == WallShape.U)
            {
                double arm = widthCm * UArmShare;
                o.Add(DemoFace("u_left", 0, arm, heightCm, "", 0));
                o.Add(DemoFace("u_back", arm, widthCm - 2 * arm, heightCm, "u_left", 90));
                o.Add(DemoFace("u_right", widthCm - arm, arm, heightCm, "u_back", 90));
            }
            else if (shape == WallShape.Round12)
                for (int i = 0; i < 12; i++)
                    o.Add(DemoFace("round_" + i, widthCm * i / 12, widthCm / 12, heightCm, i == 0 ? "" : "round_" + (i - 1), i == 0 ? 0 : 30));
            return o;
        }

        private static WallFace DemoFace(string id, double x0, double w, double h, string joins, float turn) =>
            new() { id = id, x0_cm = (float)x0, w_cm = (float)w, h_cm = (float)h, joins = joins, turn_deg = turn };

        public static void Shape(WallSession session, WallShape shape)
        {
            var plane = session != null ? session.Config?.plane : null;
            if (plane == null || shape == Shaped) return;
            if (Shaped == WallShape.Own) _ownFaces = plane.faces;
            var units = new WallUnits(plane);
            session.ApplyFaces(shape == WallShape.Own ? _ownFaces : FacesOf(shape, units.WidthCm, units.HeightCm));
            Shaped = shape;
        }

        public static void Reset(WallSession session)
        {
            var layer = WorldLayer.Of(session);
            if (layer == null) return;
            HelpersWorldDemo.Clear();
            Shape(session, WallShape.Own);
            if (OnTapHost.Actions != null) OnTapHost.Of(session).Close(false);
            if (TurnedAway) TurnAway(session, false);
            _facing = null;
            _panned = null;
            if (Printing != null)
            {
                var printer = Printing;
                Printing = null;
                if (printer.Group != null) printer.Group.Laid -= Commands;
                printer.Group?.StopPrint(PrintOwner);
                printer.Close();
            }
            BackInTheRoom();
            foreach (var g in layer.Places.ToList())
            {
                foreach (var p in g.Pieces.ToList()) if (p != null) p.Back();
                g.ClosePanel();
                g.Enter(PlaceState.Rest);
            }
            _undock?.Invoke();
            _undock = null;
            DemoPage?.Close();
            DemoPage = null;
            Thumbnail = null;
            AtOnceThumbnails.Clear();
            AtOncePieces.Clear();
            PushedBack = null;
            Unreserve();
#if UNITY_EDITOR
            MockLocalizationProvider.OrbitTarget = null;
#endif
            DemoDock?.RemoveFromHierarchy();
            DemoDock = null;
            layer.Chosen.Clear();
            layer.Standing.PoseStandIn = null;
            layer.Standing.Forget();
            foreach (var m in session.SpawnedMarkers)
                if (m != null) m.SetGivenWay(false, 0f);
        }
    }
}
