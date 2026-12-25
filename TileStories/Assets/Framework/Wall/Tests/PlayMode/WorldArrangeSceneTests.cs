// Several pieces at once on the real wall: arranged, sent back, avoided.
// WorldStatesDemo.AtOnce (1.2.8 › At once's ▶) in AR and on the flat wall: floats laid together from their own dock thumbnails make a gallery wall (the hero tier 0, the others at most 80 % or at the floor, layers 5/10 cm behind it, covered at most Overlap at most, one bar, every marker under the piece it sits on), six on a phone send the oldest non-heroes back to their own thumbnails, a snapped anchor keeps its spot and may be covered, the open card panel is an obstacle the gallery gives way to (never on a piece), an old document arranges by the defaults. U-WC2-SELECT-1: an item page pins its item in place (no re-fly), it stays when room runs out, leaving unpins it and returns the page's own pieces.
// Prints (Explicit, one job a format): phone 1/2/3 + 1 snapped + 3 + the scroll flow (1 snapped, then 3), phone lying 4, tablet 6, 10 and 4 with a 3D, the flat wall 3, × 4 looks → TestEvidence/Wall/gallery_*.png, sheet TestEvidence/rounds/U-WC2-8f2/wall.jpg. Who stays (KeepCases: F1 and F3 before and after, phone, Premium light) → TestEvidence/Wall/keep_*.png, sheet TestEvidence/rounds/U-WC2-SELECT-1/keep.jpg.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WorldArrangeSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        private static readonly (string name, int w, int h)[] Formats = { ("phone", 390, 844), ("phone_land", 844, 390), ("tablet", 820, 1180), ("tablet_land", 1180, 820) };
        private readonly List<GameObject> _hidden = new();
        private readonly List<WallPanelView> _panels = new();
        private Pose _camera;
        private float _fov;

        [UnitySetUp]
        public IEnumerator KeepState()
        {
            _camera = new Pose(Camera.main.transform.position, Camera.main.transform.rotation);
            _fov = Camera.main.fieldOfView;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            foreach (var p in _panels) if (p != null) Object.Destroy(p.gameObject);
            _panels.Clear();
            if (Session != null)
            {
                WorldStatesDemo.Reset(Session);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            yield return null;
            if (Camera.main != null)
            {
                Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                Camera.main.fieldOfView = _fov;
            }
            SelectionEventBus.Clear();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            yield return null;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Until(System.Func<bool> done, float s = 4f)
        {
            float t = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t < s) yield return null;
        }

        private static IEnumerator Wait(float s)
        {
            float t = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t < s) yield return null;
        }

        private static WorldStatesDemo.AtOnceCase Case(string name) => WorldStatesDemo.AtOnceCases.First(c => c.Name == name);

        private IEnumerator Lay(string name, bool flat = false, float waitS = 4f)
        {
            if (flat) yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.45f), _hidden);
            else WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            Assert.AreEqual(flat, Camera.main.orthographic, "precondition: " + (flat ? "the flat wall" : "the AR camera, no flat wall left over"));
            var c = Case(name);
            WorldStatesDemo.AtOnce(Session, c, Place);
            int n = c.Floats + (c.Snapped ? 1 : 0);
            yield return Until(() => WorldStatesDemo.AtOncePieces.Count == n, waitS + c.StaggerS * c.Floats);
            Assert.AreEqual(n, WorldStatesDemo.AtOncePieces.Count, "precondition: the demo laid " + n + " pieces through group.Lay");
            yield return Until(() => Live.All(p => !p.Flying && (p.IsSnapped || p.Floating && p.Slot.HasValue)), 5f);
            yield return Wait(WorldLayer.BackHoldS + 0.3f);
            yield return Until(() => Live.All(p => !p.Flying), 4f);
            yield return Frames(4);
        }

        private static IEnumerable<WorldPiece> Live => WorldStatesDemo.AtOncePieces.Where(p => p != null && !p.Returning);

        private static ScreenRect Sr(Rect r) => new(r.x, r.y, r.width, r.height);

        private string Why()
        {
            var layer = WorldLayer.Of(Session);
            var area = layer.FreeArea(ScreenFrame.Of(Camera.main));
            var arr = layer.Arranged;
            return " [free area " + area.L + "," + area.T + "," + area.W + "×" + area.H + "; back " + (arr == null ? "-" : string.Join(",", arr.Back)) + "; relief " + (arr == null ? "-" : arr.Relief + " overlap " + arr.Overlap)
                + "; pieces " + string.Join(" | ", WorldStatesDemo.AtOncePieces.Select(p => p == null ? "gone" : p.Item.Id + (p.Returning ? " returning" : "") + " " + p.SeenRect))
                + "; camera " + Camera.main.transform.position + " " + Camera.main.transform.eulerAngles + " fov " + Camera.main.fieldOfView + " aspect " + Camera.main.aspect + " ortho " + Camera.main.orthographic + " screen " + Screen.width + "×" + Screen.height + "]";
        }

        private static double Share(Rect under, Rect over)
        {
            float w = Mathf.Max(0, Mathf.Min(under.xMax, over.xMax) - Mathf.Max(under.xMin, over.xMin)), h = Mathf.Max(0, Mathf.Min(under.yMax, over.yMax) - Mathf.Max(under.yMin, over.yMin));
            return under.width * under.height > 0 ? w * h / (under.width * under.height) : 0;
        }

        private void Gallery(List<WorldPiece> floats, string what, WorldPiece anchor = null)
        {
            var layer = WorldLayer.Of(Session);
            var area = layer.FreeArea(ScreenFrame.Of(Camera.main));
            what += Why();
            Assert.IsNotNull(layer.Arranged, what + ": arranged");
            double max = WorldClassResolver.ArrangeOf(layer.World, layer.App).Max;
            var all = anchor != null ? floats.Prepend(anchor).ToList() : floats;
            for (int i = 0; i < floats.Count; i++)
            {
                var p = floats[i].SeenRect;
                Assert.IsTrue(floats[i].Slot.HasValue, what + ": piece " + i + " has its slot");
                Assert.IsTrue(p.xMin >= area.L - 2 && p.xMax <= area.Right + 2 && p.yMin >= area.T - 2 && p.yMax <= area.Bottom + 2, what + ": piece " + i + " inside the free area: " + p);
                double covered = all.Where(o => o != floats[i]).Sum(o => Share(p, o.SeenRect));
                Assert.LessOrEqual(covered, max + 0.05, what + ": piece " + i + " covered at most Overlap at most");
            }
            if (anchor == null && floats.Count > 1)
            {
                var hero = floats[0];
                Assert.AreEqual(0, hero.Slot.Value.Tier, what + ": the first piece is the hero");
                foreach (var o in floats.Skip(1))
                {
                    Assert.Greater(o.Slot.Value.Tier, 0, what + ": a satellite, never a grid of equals");
                    var sr = o.Slot.Value.Rect;
                    Assert.IsTrue(o.Slot.Value.Scale <= 0.82 || System.Math.Max(sr.W, sr.H) <= ArrangeShares.MinCmDefault * WorldSizeRule.DpPerCm + 1, what + ": a satellite at most 80 % of its real size, or at the floor");
                    float d = o.ArrangeDepth - hero.ArrangeDepth;
                    Assert.IsTrue(Mathf.Abs(d - 0.05f) < 2e-3f || Mathf.Abs(d - 0.10f) < 2e-3f, what + ": a layer 5 or 10 cm behind the hero's front, not " + d);
                }
            }
            Assert.LessOrEqual(all.Count(x => x.BarOpen), 1, what + ": only the active piece shows its bar");
            var root = Session.MarkerSpawnRoot;
            foreach (var m in Session.SpawnedMarkers.Where(m => m != null && m.isActiveAndEnabled && m.TryGetComponent(out Canvas _)))
            {
                var sp = Camera.main.WorldToScreenPoint(m.transform.position);
                var at = new Vector2(sp.x, Screen.height - sp.y) * (float)ScreenFrame.Of(Camera.main).PtPerPx;
                foreach (var x in all.Where(x => x.SeenRect.Contains(at)))
                    Assert.Less(m.GetComponent<Canvas>().sortingOrder, x.Body.Renderer.sortingOrder, what + ": marker " + m.PoiId + " at " + WorldDepth.Cm(m.transform.position, root.position, root.forward).ToString("0.0") + " cm draws under the piece " + x.Item.Id + " it sits on");
            }
        }

        private static Rect Own(int i) => ScreenFrame.RectOf(WorldStatesDemo.AtOnceThumbnails[i]) is ScreenRect r ? new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H) : default;

        [UnityTest]
        public IEnumerator ThreeFloating_AGalleryWall_TheHeroLargest_Layers_InsideTheFreeArea_OneBar()
        {
            yield return Lay("3 floating");
            var layer = WorldLayer.Of(Session);
            var floats = Live.OrderBy(p => p.Order).ToList();
            Assert.Greater(floats.Count, 1, "a gallery, not one piece" + Why());
            Assert.IsTrue(floats.All(p => p.Floating), "they float");
            Gallery(floats, "AR");
            Assert.IsTrue(floats[floats.Count - 1].BarOpen, "the newest is the active one, its bar open");
        }

        [UnityTest]
        public IEnumerator TenOnAPhone_TheOldestNonHeroGoBack_ToTheirOwnThumbnails_TheHeroStays_NoPathEntry()
        {
            int paths = 0;
            void Count() => paths++;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                WallArSessionHost.Of(Session).ShowFlat(false);
                yield return Frames(4);
                if (AppScreens.Router != null) AppScreens.Router.PathChanged += Count;
                try
                {
                    WorldStatesDemo.AtOnce(Session, Case("10 floating"), Place);
                    yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 10);
                    var all = WorldStatesDemo.AtOncePieces.ToList();
                    Assert.AreEqual(10, all.Count, "precondition: ten laid together");
                    Assert.AreEqual(10, WorldLayer.Of(Session).Laid.Count(v => v == WorldVerb.Float), "the budget holds them (10); what fits is the gallery's");
                    yield return Until(() => all.Skip(1).Any(p => p == null || p.Returning), 4f);
                    var back = Enumerable.Range(0, 10).Where(i => all[i] == null || all[i].Returning).ToList();
                    Assert.IsNotEmpty(back, "no room for ten on a phone: some go back" + Why());
                    Assert.IsFalse(back.Contains(0), "never the hero" + Why());
                    foreach (int i in back)
                        if (all[i] != null) Assert.Less(Vector2.Distance(all[i].Origin.Value.center, Own(i).center), 2f, "piece " + i + " returns to its own thumbnail");
                    CollectionAssert.AreEqual(Enumerable.Range(1, back.Count).ToList(), back, "the oldest non-heroes, oldest first" + Why());
                    yield return Until(() => Live.All(p => !p.Flying), 5f);
                    yield return Frames(4);
                    var kept = Live.OrderBy(p => p.Order).ToList();
                    Assert.AreEqual(10 - back.Count, kept.Count, "the rest stay" + Why());
                    Assert.AreSame(all[0], kept[0], "the hero stays");
                    Assert.IsTrue(kept.Contains(all[9]), "the newest stays out");
                    Gallery(kept, "after ten");
                    Assert.AreEqual(0, paths, "no path entry");
                }
                finally
                {
                    if (AppScreens.Router != null) AppScreens.Router.PathChanged -= Count;
                }
            }
        }

        [UnityTest]
        public IEnumerator Tight_TheOverlapGrowsOrTheOldestNonHeroGoesBack_TheHeroAndTheNewestStay()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            var layer = WorldLayer.Of(Session);
            layer.App.arrange.overlap_max = 0.1f;
            try
            {
                WorldStatesDemo.AtOnce(Session, Case("tight"), Place);
                yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 3);
                yield return Until(() => Live.All(p => !p.Flying) && layer.Arranged != null, 5f);
                yield return Wait(WorldLayer.BackHoldS + 0.3f);
                yield return Until(() => Live.All(p => !p.Flying), 5f);
                var all = WorldStatesDemo.AtOncePieces;
                var kept = Live.OrderBy(p => p.Order).ToList();
                Assert.IsTrue(kept.Contains(all[0]), "the hero stays" + Why());
                Assert.IsTrue(kept.Count == 1 || kept.Contains(all[2]), "only the hero fits, or the newest stays out with it" + Why());
                Assert.LessOrEqual(layer.Arranged.Overlap, 0.1 + 1e-6, "Overlap at most caps the ladder");
                Gallery(kept, "tight");
            }
            finally
            {
                layer.App.arrange.overlap_max = Data.WorldCell.Empty;
            }
        }

        [UnityTest]
        public IEnumerator ASnappedAnchor_KeepsItsSpot_TheFloatsMayCoverIt_UpToTheLaddersMax_OneBar()
        {
            yield return Lay("1 snapped + 3");
            var snap = Live.First(p => p.IsSnapped);
            var pic = snap.SeenRect;
            var floats = Live.Where(p => !p.IsSnapped).OrderBy(p => p.Order).ToList();
            Assert.Greater(floats.Count, 0, "floats beside it" + Why());
            Gallery(floats, "anchor", snap);
            double covered = floats.Sum(x => Share(pic, x.SeenRect));
            Assert.LessOrEqual(covered, WorldClassResolver.ArrangeOf(WorldLayer.Of(Session).World, WorldLayer.Of(Session).App).Max + 0.05, "the anchor may be covered, at most the ladder's max: " + covered);
            foreach (var x in floats) Assert.Greater(x.ArrangeDepth, 0f, "in front of the anchor");
            yield return Frames(10);
            Assert.IsTrue(snap.IsSnapped, "it stays snapped");
            Assert.Less(Vector2.Distance(snap.SeenRect.center, pic.center), 2f, "and keeps its spot");
        }

        [UnityTest]
        public IEnumerator TheCardPanel_StandsClearOfTheLaidPieces()
        {
            yield return Lay("2 floating");
            var layer = WorldLayer.Of(Session);
            var view = WallPanelView.Make(Session, Place, WorldClasses.Panel, null, WallPanelDemo.Card(Session, Place));
            _panels.Add(view);
            yield return Until(() => view != null && view.Placed, 2f);
            bool Clear()
            {
                var b = new Rect((float)view.Box.X, (float)view.Box.Y, (float)view.Box.W, (float)view.Box.H);
                return layer.LaidRects().All(r => !(b.xMin < r.L + r.W - 2f && b.xMax > r.L + 2f && b.yMin < r.T + r.H - 2f && b.yMax > r.T + 2f));
            }
            yield return Until(() => Clear() && Live.All(p => !p.Flying), WorldLayer.BackHoldS + 2f);
            yield return Frames(6);
            Assert.IsNotNull(view, "the card panel opens");
            Assert.IsFalse(view.Crowded, "precondition: room for it beside the pieces");
            Assert.Greater(layer.LaidRects().Count, 0, "the pieces stay on the wall, round the card (it is an obstacle of the gallery)");
            var box = new Rect((float)view.Box.X, (float)view.Box.Y, (float)view.Box.W, (float)view.Box.H);
            foreach (var r in layer.LaidRects())
            {
                var laid = new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H);
                Assert.IsFalse(box.xMin < laid.xMax - 2f && box.xMax > laid.xMin + 2f && box.yMin < laid.yMax - 2f && box.yMax > laid.yMin + 2f,
                    "the card never on a laid piece: " + box + " / " + laid + " (crowded " + view.Crowded + ", docked " + view.Docked + ")" + Why());
            }
        }

        [UnityTest]
        public IEnumerator TheCardPanel_InACrowdedGallery_ThePiecesGiveWay_TheCardStaysShown_NeverOnAPiece()
        {
            yield return Lay("crowded card");
            int before = Live.Count();
            var layer = WorldLayer.Of(Session);
            var group = layer.Place(Place);
            try
            {
                var view = group.Open(WorldClasses.Panel, null, WallPanelDemo.Card(Session, Place));
                Assert.IsNotNull(view, "the card panel opens through its place group");
                bool Clear()
                {
                    var b = new Rect((float)view.Box.X, (float)view.Box.Y, (float)view.Box.W, (float)view.Box.H);
                    return layer.LaidRects().All(r => !(b.xMin < r.L + r.W - 2f && b.xMax > r.L + 2f && b.yMin < r.T + r.H - 2f && b.yMax > r.T + 2f));
                }
                yield return Until(() => view.Placed && Clear() && Live.All(p => !p.Flying), WorldLayer.BackHoldS + 3f);
                yield return Frames(6);
                Assert.IsTrue(view.Shown || view.Docked, "the card is shown, or docked when even the Fit ladder finds no spot" + Why());
                Assert.IsTrue(Clear(), "never shown on a laid piece: the gallery treats the open card as an obstacle" + Why());
                Assert.LessOrEqual(Live.Count(), before, "pieces with no room clear of the card go back to the dock" + Why());
            }
            finally
            {
                group.ClosePanel();
            }
        }

        [UnityTest]
        public IEnumerator AnOldDocument_WithNoArrangeBlock_Loads_AndArrangesByTheDefaults()
        {
            var layer = WorldLayer.Of(Session);
            var app = typeof(WorldLayer).GetProperty(nameof(WorldLayer.App));
            var was = layer.App;
            var old = JsonUtility.FromJson<Data.AppWorldDocument>("{\"format\":\"app.world\",\"version\":1,\"placing\":{\"snap_overlap\":0.3}}");
            Assert.IsNotNull(old.arrange, "precondition: an old app/world.json without arrange loads");
            app.SetValue(layer, old);
            try
            {
                yield return Lay("2 floating");
                var floats = Live.OrderBy(p => p.Order).ToList();
                Assert.AreEqual(2, floats.Count, "both out" + Why());
                Assert.AreEqual(ArrangeShares.Default.Overlap, WorldClassResolver.ArrangeOf(layer.World, old).Overlap, 1e-6, "the framework's shares");
                Gallery(floats, "old document");
            }
            finally
            {
                app.SetValue(layer, was);
            }
        }

        private WorldItem PageItem(string id, Texture picture, bool pinned) =>
            new() { Id = id, Picture = picture, Owner = "test:item-page", Pinned = pinned, World = new Data.MediaWorld { verb = Data.MediaWorldVerbs.Float, width_cm = 35 } };

        [UnityTest]
        public IEnumerator AnItemPage_PinsItsItemInPlace_NoReFly_TheHero_ItStaysWhenRoomRunsOut_LeavingUnpinsIt_ItsOwnPiecesReturn()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Frames(4);
                yield return Lay("3 floating");
                var layer = WorldLayer.Of(Session);
                var group = layer.Place(Place);
                var laid = Live.OrderBy(p => p.Order).ToList();
                Assert.AreEqual(3, laid.Count, "precondition: three in the gallery" + Why());
                var item = laid[1];
                var aids = PlacingAids.Visit(WorldClassResolver.SnapOverlapOf(layer.World, layer.App));
                var got = group.Lay(PageItem(item.Item.Id, item.Item.Picture, true), aids);
                Assert.AreSame(item, got, "the item already in the world is pinned in place, not laid again");
                Assert.IsTrue(item.Pinned && !item.Flying, "pinned, no re-fly");
                Assert.AreEqual(3, Live.Count(), "no new piece");
                yield return Wait(WorldLayer.BackHoldS + 0.4f);
                yield return Until(() => Live.All(p => !p.Flying), 4f);
                Assert.AreEqual(0, item.Slot?.Tier ?? -1, "pinned and floating: it is the hero (it glides to the hero's slot)" + Why());
                var more = new List<WorldPiece>();
                for (int i = 0; i < 3; i++)
                {
                    more.Add(group.Lay(PageItem("test-linked-" + i, laid[0].Item.Picture, false), aids, WorldStatesDemo.DockRect()));
                    yield return Wait(WorldLayer.BackHoldS + 0.4f);
                    yield return Until(() => Live.Concat(more).Where(p => p != null && !p.Returning).All(p => !p.Flying), 4f);
                }
                Assert.IsFalse(item == null || item.Returning, "room ran out three times: the pinned item stays" + Why());
                Assert.IsTrue(new[] { laid[0], laid[2] }.All(p => p == null || p.Returning), "the unpinned ones went back instead, the oldest first" + Why());
                layer.Return("test:item-page");
                yield return Frames(2);
                Assert.IsTrue(more.All(p => p == null || p.Returning), "leaving the page: its own pieces return, as today");
                Assert.IsTrue(item != null && !item.Returning && !item.Pinned, "the item laid by another owner stays, unpinned");
            }
        }

        [UnityTest]
        public IEnumerator TheFlatWall_TheSameArrangement()
        {
            yield return Lay("3 floating", flat: true);
            Assert.IsTrue(Camera.main.orthographic, "precondition: the flat wall");
            var floats = Live.OrderBy(p => p.Order).ToList();
            Assert.Greater(floats.Count, 1, "a gallery" + Why());
            Assert.IsTrue(floats.All(p => p.Slot.HasValue), "arranged");
            Gallery(floats, "flat");
        }

        private static IEnumerator Shot(string name, float settleS = 0.6f)
        {
            yield return Wait(settleS);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        private static readonly (string format, int w, int h, string[] cases)[] Walk =
        {
            ("phone", 390, 844, new[] { "1 floating", "2 floating", "3 floating", "1 snapped + 3", "1 snapped, then 3 by scrolling" }),
            ("phone_land", 844, 390, new[] { "a 4th floating" }),
            ("tablet", 820, 1180, new[] { "6 floating", "10 floating", "4 with a 3D" }),
        };

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_Gallery_OneFormat_FourLooks([Values("phone", "phone_land", "tablet", "flat")] string format)
        {
            if (format == "flat")
            {
                foreach (var (theme, mode) in Looks)
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    yield return Lay("3 floating", flat: true);
                    yield return Shot("gallery_flat_3floating_" + theme + "_" + mode, 1.2f);
                    WorldStatesDemo.Reset(Session);
                    WallArSessionHost.Of(Session).ShowFlat(false);
                    yield return Frames(2);
                    Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                }
                yield break;
            }
            var (_, w, h, cases) = Walk.First(x => x.format == format);
            using (new CardTestInput.FixedGameViewSize(w, h))
            {
                yield return Frames(4);
                foreach (var (theme, mode) in Looks)
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    foreach (var c in cases)
                    {
                        yield return Lay(c);
                        yield return Wait(WorldLayer.BackHoldS + 0.4f);
                        yield return Until(() => Live.All(p => !p.Flying), 4f);
                        yield return Shot("gallery_" + format + "_" + c.Replace(" ", "").Replace("+", "_").Replace(",", "_") + "_" + theme + "_" + mode, 1.2f);
                        WorldStatesDemo.Reset(Session);
                        Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                    }
                }
            }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_WhoStays_F1AndF3_BeforeAndAfter_PhonePremiumLight()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Frames(4);
                WallArSessionHost.Of(Session).ShowFlat(false);
                for (int k = 0; k < WorldStatesDemo.KeepCases.Length; k++)
                {
                    var c = WorldStatesDemo.KeepCases[k];
                    WorldStatesDemo.AtOnce(Session, c, Place);
                    int n = c.Floats + (c.Snapped ? 1 : 0);
                    yield return Until(() => WorldStatesDemo.AtOncePieces.Count == n, 4f + c.StaggerS * c.Floats);
                    yield return Wait(WorldLayer.BackHoldS + 0.6f);
                    yield return Until(() => Live.All(p => !p.Flying), 4f);
                    yield return Shot("keep_" + k + "_" + c.Name.Substring(0, 2) + (c.Name.Contains("before") ? "_before" : "_after"), 1.2f);
                    TestContext.WriteLine(c.Name + ": " + string.Join(", ", Live.OrderBy(p => p.Order).Select(p => p.Item.Id + " imp " + p.Item.Importance + (p.Pinned ? " pinned" : "") + (p.IsSnapped ? " snapped" : ""))));
                    foreach (var open in Live.Where(p => p.BarOpen && p.BarRect.HasValue))
                    {
                        var bar = open.BarRect.Value;
                        TestContext.WriteLine(c.Name + ": bar of " + open.Item.Id + " " + bar + (open.BarInside ? " inside its piece" : " outside") + ", piece " + open.SeenRect);
                        foreach (var other in Live.Where(p => p != open))
                            Assert.LessOrEqual(Share(bar, other.SeenRect), 0.05, c.Name + ": the open bar of " + open.Item.Id + " sits on another piece " + other.Item.Id);
                        Assert.IsTrue(!open.BarInside || open.SeenRect.Overlaps(bar), c.Name + ": a bar inside sits inside its own piece");
                    }
                    WorldStatesDemo.Reset(Session);
                    Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                    yield return Frames(2);
                }
            }
        }
    }
}
