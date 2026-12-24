// Several pieces at once on the real wall: arranged, sent back, avoided.
// WorldStatesDemo.AtOnce (1.2.8 › At once's ▶) in AR and on the flat wall: floats laid together from their own dock thumbnails arrange in one grid (overlap, the newest nearer), a 4th sends the oldest back to its own thumbnail, a snapped anchor keeps its spot, the card panel stands clear of the laid pieces or docks when crowded, an old document arranges by the defaults.
// Prints (Explicit): 4 formats × 4 looks × (2, 3 floating, 1 snapped + 2) + the flat wall → TestEvidence/Wall/arrange_*.png, sheet TestEvidence/rounds/U-WC2-8f/arrange.jpg.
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

        private IEnumerator Lay(string name, bool flat = false)
        {
            if (flat) yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.45f), _hidden);
            else WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            Assert.AreEqual(flat, Camera.main.orthographic, "precondition: " + (flat ? "the flat wall" : "the AR camera, no flat wall left over"));
            var c = Case(name);
            WorldStatesDemo.AtOnce(Session, c, Place);
            int n = c.Floats + (c.Snapped ? 1 : 0);
            yield return Until(() => WorldStatesDemo.AtOncePieces.Count == n);
            Assert.AreEqual(n, WorldStatesDemo.AtOncePieces.Count, "precondition: the demo laid " + n + " pieces through group.Lay");
            yield return Until(() => Live.All(p => !p.Flying && (p.IsSnapped || p.Floating && p.Slot.HasValue)), 5f);
            yield return Frames(4);
        }

        private static IEnumerable<WorldPiece> Live => WorldStatesDemo.AtOncePieces.Where(p => p != null && !p.Returning);

        private static ScreenRect Sr(Rect r) => new(r.x, r.y, r.width, r.height);

        private string Why()
        {
            var layer = WorldLayer.Of(Session);
            var area = layer.FreeArea(ScreenFrame.Of(Camera.main));
            var arr = layer.Arranged;
            return " [free area " + area.L + "," + area.T + "," + area.W + "×" + area.H + "; back " + (arr == null ? "-" : string.Join(",", arr.Back)) + "; grid " + (arr == null ? "-" : arr.Columns + "×" + arr.Rows)
                + "; pieces " + string.Join(" | ", WorldStatesDemo.AtOncePieces.Select(p => p == null ? "gone" : p.Item.Id + (p.Returning ? " returning" : "") + " " + p.SeenRect))
                + "; camera " + Camera.main.transform.position + " " + Camera.main.transform.eulerAngles + " fov " + Camera.main.fieldOfView + " aspect " + Camera.main.aspect + " ortho " + Camera.main.orthographic + " screen " + Screen.width + "×" + Screen.height + "]";
        }

        private static double Share(Rect under, Rect over)
        {
            float w = Mathf.Max(0, Mathf.Min(under.xMax, over.xMax) - Mathf.Max(under.xMin, over.xMin)), h = Mathf.Max(0, Mathf.Min(under.yMax, over.yMax) - Mathf.Max(under.yMin, over.yMin));
            return under.width * under.height > 0 ? w * h / (under.width * under.height) : 0;
        }

        private void Arranged(List<WorldPiece> floats, string what)
        {
            var layer = WorldLayer.Of(Session);
            var area = layer.FreeArea(ScreenFrame.Of(Camera.main));
            what += Why();
            Assert.IsNotNull(layer.Arranged, what + ": arranged");
            for (int i = 0; i < floats.Count; i++)
            {
                var p = floats[i].SeenRect;
                Assert.IsTrue(floats[i].Slot.HasValue, what + ": piece " + i + " has its slot");
                Assert.IsTrue(p.xMin >= area.L - 1 && p.xMax <= area.Right + 1 && p.yMin >= area.T - 1 && p.yMax <= area.Bottom + 1, what + ": piece " + i + " inside the free area: " + p);
                if (i == 0) continue;
                var older = floats[i - 1].SeenRect;
                Assert.AreEqual(0.1f, floats[i].ArrangeDepth - floats[i - 1].ArrangeDepth, 1e-3f, what + ": piece " + i + " 10 cm in front of the one before");
                bool sameRow = Mathf.Abs(older.y - p.y) < 2f;
                if (sameRow)
                {
                    Assert.Greater(p.xMin, older.xMin, what + ": piece " + i + " to the right of the one before, over it");
                    Assert.AreEqual(layer.Arranged.Overlap, Share(older, p), 0.015, what + ": piece " + i + " covers the arrangement's share of the one before's area: " + older + " / " + p);
                }
                else
                {
                    Assert.GreaterOrEqual(p.yMin, older.yMax - 1f, what + ": piece " + i + " on the next row, below the one before (rows never overlap): " + older + " / " + p);
                    for (int j = 0; j < i; j++) Assert.Less(Share(floats[j].SeenRect, p), 1e-3, what + ": piece " + i + " over no piece of the row above");
                }
            }
        }

        private static Rect Own(int i) => ScreenFrame.RectOf(WorldStatesDemo.AtOnceThumbnails[i]) is ScreenRect r ? new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H) : default;

        [UnityTest]
        public IEnumerator ThreeFloating_OneGrid_TenPercent_NewestNearer_InsideTheFreeArea()
        {
            yield return Lay("3 floating");
            var layer = WorldLayer.Of(Session);
            var floats = Live.OrderBy(p => p.Order).ToList();
            Assert.AreEqual(3, floats.Count, "all three stay out" + Why());
            Assert.IsNotNull(layer.Arranged, "arranged" + Why());
            Assert.IsEmpty(layer.Arranged.Back, "none sent back" + Why());
            Assert.IsTrue(floats.All(p => p.Floating), "they float");
            Assert.AreEqual(0.1, layer.Arranged.Overlap, 1e-6, "room: 10 %" + Why());
            Arranged(floats, "AR");
            var newest = floats[2];
            Assert.IsTrue(newest.BarOpen, "the newest's bar open");
            Assert.IsFalse(floats[0].BarOpen || floats[1].BarOpen, "the older ones folded");
        }

        [UnityTest]
        public IEnumerator AFourth_SendsTheOldestBack_ToItsOwnThumbnail_TheBudgetHoldsThree_NoPathEntry()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            int paths = 0;
            void Count() => paths++;
            if (AppScreens.Router != null) AppScreens.Router.PathChanged += Count;
            try
            {
                WorldStatesDemo.AtOnce(Session, Case("a 4th floating"), Place);
                yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 4);
                var all = WorldStatesDemo.AtOncePieces.ToList();
                Assert.AreEqual(4, all.Count, "precondition: four laid together");
                var first = all[0];
                Assert.IsTrue(first != null && first.Returning, "the oldest float goes back at once (budget ≤ 3 Float)");
                var own = Own(0);
                Assert.Greater(own.width, 0f, "precondition: its own thumbnail");
                Assert.Less(Vector2.Distance(first.Origin.Value.center, own.center), 2f, "it returns to its own thumbnail, not another's");
                Assert.Greater(Vector2.Distance(own.center, Own(1).center), 4f, "precondition: the thumbnails apart");
                Assert.AreEqual(3, WorldLayer.Of(Session).Laid.Count(v => v == WorldVerb.Float), "three floats on the wall");
                float was = Vector2.Distance(first.SeenRect.center, own.center);
                yield return Frames(6);
                if (first != null && first.SeenRect.width > 0) Assert.Less(Vector2.Distance(first.SeenRect.center, own.center), was + 1f, "flying towards it");
                yield return Until(() => first == null, 2f);
                Assert.IsTrue(first == null, "it flew back and left the wall");
                yield return Until(() => Live.All(p => !p.Flying), 3f);
                yield return Frames(4);
                Assert.AreEqual(3, Live.Count(), "three arranged");
                Arranged(Live.OrderBy(p => p.Order).ToList(), "after the 4th");
                Assert.AreEqual(0, paths, "no path entry");
            }
            finally
            {
                if (AppScreens.Router != null) AppScreens.Router.PathChanged -= Count;
            }
        }

        [UnityTest]
        public IEnumerator Tight_TheOverlapGrowsOrTheOldestGoesBack_ToItsOwnThumbnail()
        {
            WallArSessionHost.Of(Session).ShowFlat(false);
            yield return Frames(2);
            var layer = WorldLayer.Of(Session);
            layer.App.arrange.overlap_max = 0.1f;
            try
            {
                WorldStatesDemo.AtOnce(Session, Case("tight"), Place);
                yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 3);
                yield return Until(() => WorldStatesDemo.AtOncePieces[0] == null || WorldStatesDemo.AtOncePieces[0].Returning);
                var oldest = WorldStatesDemo.AtOncePieces[0];
                Assert.IsTrue(oldest == null || oldest.Returning, "no room at Overlap at most 10 % (a free area " + layer.FreeArea(ScreenFrame.Of(Camera.main)).H + " pt tall): the oldest goes back");
                if (oldest != null) Assert.Less(Vector2.Distance(oldest.Origin.Value.center, Own(0).center), 2f, "to its own thumbnail");
                yield return Until(() => Live.All(p => !p.Flying), 5f);
                var kept = Live.OrderBy(p => p.Order).ToList();
                var all = WorldStatesDemo.AtOncePieces;
                Assert.IsTrue(kept.Contains(all[2]), "the newest stays out");
                int firstKept = all.IndexOf(kept[0]);
                Assert.IsTrue(all.Take(firstKept).All(p => p == null || p.Returning), "only older ones go back, the oldest first");
                Assert.IsNotNull(layer.Arranged, "the ones left are arranged again");
                Assert.IsEmpty(layer.Arranged.Back, "with room for them");
                Arranged(kept, "tight");
            }
            finally
            {
                layer.App.arrange.overlap_max = Data.WorldCell.Empty;
            }
        }

        [UnityTest]
        public IEnumerator ASnappedAnchor_KeepsItsSpot_TheFloatsCoverAtMostTenPercentOfIt()
        {
            yield return Lay("1 snapped + 2");
            var snap = Live.First(p => p.IsSnapped);
            var floats = Live.Where(p => !p.IsSnapped).OrderBy(p => p.Order).ToList();
            Assert.AreEqual(2, floats.Count);
            var pic = snap.SeenRect;
            foreach (var x in floats)
            {
                var cut = Rect.MinMaxRect(Mathf.Max(x.SeenRect.xMin, pic.xMin), Mathf.Max(x.SeenRect.yMin, pic.yMin), Mathf.Min(x.SeenRect.xMax, pic.xMax), Mathf.Min(x.SeenRect.yMax, pic.yMax));
                bool covers = cut.width > 1f && cut.height > 1f;
                Assert.IsFalse(covers && cut.width > pic.width * 0.12f && cut.height > pic.height * 0.12f, "at most 10 % of a side: " + x.SeenRect + " over " + pic);
                Assert.Greater(x.ArrangeDepth, 0f, "in front of the anchor");
            }
        }

        [UnityTest]
        public IEnumerator TheCardPanel_StandsClearOfTheLaidPieces()
        {
            yield return Lay("2 floating");
            var layer = WorldLayer.Of(Session);
            var view = WallPanelView.Make(Session, Place, WorldClasses.Panel, null, WallPanelDemo.Card(Session, Place));
            _panels.Add(view);
            yield return Until(() => view != null && view.Placed, 2f);
            yield return Frames(6);
            Assert.IsNotNull(view, "the card panel opens");
            Assert.IsFalse(view.Crowded, "precondition: room for it beside the pieces");
            var box = new Rect((float)view.Box.X, (float)view.Box.Y, (float)view.Box.W, (float)view.Box.H);
            foreach (var r in layer.LaidRects())
            {
                var laid = new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H);
                Assert.IsFalse(box.xMin < laid.xMax - 2f && box.xMax > laid.xMin + 2f && box.yMin < laid.yMax - 2f && box.yMax > laid.yMin + 2f,
                    "the card never on a laid piece: " + box + " / " + laid);
            }
        }

        [UnityTest]
        public IEnumerator TheCardPanel_NoRoomClearOfTheLaidPieces_ShrinksThenDocks_ComesBackWhenTheyGo()
        {
            yield return Lay("crowded card");
            var group = WorldLayer.Of(Session).Place(Place);
            try
            {
                var view = group.Open(WorldClasses.Panel, null, WallPanelDemo.Card(Session, Place));
                Assert.IsNotNull(view, "the card panel opens through its place group");
                yield return Until(() => view.Placed && view.Crowded, 2f);
                Assert.IsTrue(view.Crowded, "no spot clear of the laid pieces even through the Fit ladder" + Why());
                Assert.IsTrue(view.Docked, "so the place group docks it");
                Assert.IsTrue(view.Hidden && !view.Shown, "never shown on a laid piece");
                foreach (var p in Live.ToList()) p.Return();
                yield return Until(() => !view.Crowded, 3f);
                yield return Frames(2);
                Assert.IsFalse(view.Crowded, "the pieces gone: room again");
                Assert.IsFalse(view.Docked, "it comes back from the dock");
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
                Assert.AreEqual(ArrangeShares.OverlapDefault, layer.Arranged.Overlap, 1e-6, "the framework's 10 %");
                Arranged(floats, "old document");
            }
            finally
            {
                app.SetValue(layer, was);
            }
        }

        [UnityTest]
        public IEnumerator TheFlatWall_TheSameArrangement()
        {
            yield return Lay("3 floating", flat: true);
            Assert.IsTrue(Camera.main.orthographic, "precondition: the flat wall");
            var floats = Live.OrderBy(p => p.Order).ToList();
            Assert.AreEqual(3, floats.Count);
            Assert.IsTrue(floats.All(p => p.Slot.HasValue), "arranged");
            Arranged(floats, "flat");
        }

        private static IEnumerator Shot(string name, float settleS = 0.6f)
        {
            yield return Wait(settleS);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("print walk")]
        public IEnumerator Prints_AtOnce_FourFormats_FourLooks_AndTheFlatWall()
        {
            foreach (var (format, w, h) in Formats)
                using (new CardTestInput.FixedGameViewSize(w, h))
                {
                    yield return Frames(4);
                    foreach (var (theme, mode) in Looks)
                    {
                        ThemeController.SetTheme(theme);
                        ThemeController.SetMode(mode);
                        foreach (var c in new[] { "2 floating", "3 floating", format.StartsWith("tablet") ? "1 snapped + 3" : "1 snapped + 2" })
                        {
                            yield return Lay(c);
                            yield return Shot("arrange_" + format + "_" + c.Replace(" ", "").Replace("+", "_") + "_" + theme + "_" + mode, 1.2f);
                            WorldStatesDemo.Reset(Session);
                            Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
                        }
                    }
                }
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Lay("3 floating", flat: true);
                yield return Shot("arrange_flat_3floating_" + theme + "_" + mode, 1.2f);
                WorldStatesDemo.Reset(Session);
                WallArSessionHost.Of(Session).ShowFlat(false);
                yield return Frames(2);
                Camera.main.transform.SetPositionAndRotation(_camera.position, _camera.rotation);
            }
        }
    }
}
