// Flat wall camera hand-over and item page root, REAL LivingRoom.
// Live and photo switched both ways, one or two switches a frame: each rendered frame has one wall camera in the right lens;
// one md-item root after any UseWall; the switch writes no visitor key; ‹ from an item page leaves to the wall (U-WALL-FLATCAM).
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class FlatWallCameraSceneTests : SearchSceneFixture
    {
        private const string Place = "painting", Folder = "rounds/U-WALL-FLATCAM/prints";
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private WallArSessionHost Ar => WallArSessionHost.Of(Session);
        private MediaService Media => MediaService.Of(Session);

        private sealed class Drawn
        {
            public int Frame;
            public bool Want;
            public List<string> Cameras = new();
            public bool Ortho;
            public int LiveViews;
            public bool PhotoOn;
            public bool SeesTheWall;
        }

        private readonly List<Drawn> _drawn = new();
        private bool _want;
        private int _wallLayer;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            RenderPipelineManager.beginCameraRendering -= OnCamera;
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            MediaSettings.PlaceChoice = PagePlace.Screen;
            if (AppLaunchHost.OwnPhoto) AppLaunchHost.UseWallPhoto(false);
            MediaPagePrints.Leave(Session);
            yield return null;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private void OnCamera(ScriptableRenderContext _, Camera cam)
        {
            if (cam.cameraType != CameraType.Game || cam.targetTexture != null) return;
            var d = _drawn.Count > 0 && _drawn[^1].Frame == Time.frameCount ? _drawn[^1] : null;
            if (d == null)
            {
                d = new Drawn { Frame = Time.frameCount, Want = _want };
                _drawn.Add(d);
            }
            d.Cameras.Add(cam.name);
            if ((cam.cullingMask & (1 << _wallLayer)) == 0) return;
            d.SeesTheWall = true;
            d.Ortho = cam.orthographic;
            var live = Object.FindObjectsByType<FlatWallView>(FindObjectsSortMode.None).Where(v => v != null && !v.HandedOn).ToList();
            d.LiveViews = live.Count;
            d.PhotoOn = live.Count == 1 && live[0].Photo != null && live[0].Photo.enabled && live[0].Photo.gameObject.activeInHierarchy
                && (cam.cullingMask & (1 << live[0].Photo.gameObject.layer)) != 0;
        }

        private void Switch(params bool[] steps)
        {
            foreach (bool on in steps) AppLaunchHost.UseWallPhoto(on);
            _want = steps[^1];
        }

        private static int ItemRoots() =>
            Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Sum(d => d.rootVisualElement?.Query<VisualElement>("md-item").ToList().Count ?? 0);

        [UnityTest]
        public IEnumerator TwoViewsInOneFrame_TheLastOneLeavingPutsTheCameraBack()
        {
            var cam = Camera.main;
            Assert.IsNotNull(cam, "a main camera");
            var (pos, rot, ortho, mask) = (cam.transform.position, cam.transform.rotation, cam.orthographic, cam.cullingMask);
            var photo = new Texture2D(8, 8);
            FlatWallView first = null, second = null;
            try
            {
                first = FlatWallView.Make(Session, photo);
                second = FlatWallView.Make(Session, photo);
                Assert.IsTrue(first.HandedOn, "the first view handed its camera on");
                Assert.AreSame(second, WorldLayer.Of(Session).Flat, "the layer reads the live view");
                Object.Destroy(first.gameObject);
                yield return null;
                Assert.IsTrue(cam.orthographic, "the old view leaving keeps the new one's camera");
                Object.Destroy(second.gameObject);
                yield return null;
                Assert.AreEqual(ortho, cam.orthographic, "projection back");
                Assert.AreEqual(mask, cam.cullingMask, "culling mask back");
                Assert.Less(Vector3.Distance(pos, cam.transform.position), 0.001f, "position back");
                Assert.Less(Quaternion.Angle(rot, cam.transform.rotation), 0.1f, "rotation back");
            }
            finally
            {
                if (first != null) Object.Destroy(first.gameObject);
                if (second != null) Object.Destroy(second.gameObject);
                Object.Destroy(photo);
            }
        }

        [UnityTest]
        public IEnumerator LiveToPhotoToLive_EveryFrameDrawsTheWallWithOneCamera_BothWays_AlsoTwoSwitchesInAFrame()
        {
            var cam = Camera.main;
            Switch(false);
            yield return Frames(3);
            Assert.IsFalse(Ar.Flat, "precondition: live");
            _wallLayer = Session.SpawnedMarkers.First(m => m != null).gameObject.layer;
            var (pos, rot, mask) = (cam.transform.position, cam.transform.rotation, cam.cullingMask);
            _drawn.Clear();
            RenderPipelineManager.beginCameraRendering += OnCamera;
            yield return Frames(3);
            Switch(true);
            yield return Frames(4);
            Switch(false);
            yield return Frames(4);
            Switch(true, false);
            yield return Frames(4);
            Switch(true);
            yield return Frames(3);
            Switch(false, true);
            yield return Frames(4);
            Switch(false);
            yield return Frames(4);
            RenderPipelineManager.beginCameraRendering -= OnCamera;
            Assert.Greater(_drawn.Count, 20, "precondition: the frames were drawn");
            var bad = new List<string>();
            foreach (var d in _drawn)
            {
                string at = "frame " + d.Frame + " (" + (d.Want ? "photo" : "live") + "): ";
                if (d.Cameras.Count != 1) bad.Add(at + d.Cameras.Count + " screen cameras [" + string.Join(", ", d.Cameras) + "]");
                if (!d.SeesTheWall) { bad.Add(at + "no camera draws the wall"); continue; }
                if (d.Ortho != d.Want) bad.Add(at + "lens " + (d.Ortho ? "orthographic" : "perspective"));
                if (d.Want && (d.LiveViews != 1 || !d.PhotoOn)) bad.Add(at + d.LiveViews + " live flat views, photo drawn " + d.PhotoOn);
                if (!d.Want && d.LiveViews != 0) bad.Add(at + d.LiveViews + " flat views still live");
            }
            CollectionAssert.IsEmpty(bad, "every drawn frame: one camera draws the wall, in the state's lens, the photo under it when flat");
            Assert.AreEqual(mask, cam.cullingMask, "culling mask back");
            Assert.Less(Vector3.Distance(pos, cam.transform.position), 0.001f, "position back");
            Assert.Less(Quaternion.Angle(rot, cam.transform.rotation), 0.1f, "rotation back");
            Assert.AreEqual(0, Object.FindObjectsByType<FlatWallView>(FindObjectsSortMode.None).Length, "no flat view left");
        }

        [UnityTest]
        public IEnumerator AnyUseWallOrFlatSwitch_LeavesOneItemPageRoot()
        {
            for (int i = 0; i < 120 && Screens == null; i++) yield return null;
            Assert.IsNotNull(Screens, "precondition: the screens host");
            var counts = new List<string>();
            void Count(string step) => counts.Add(step + " " + ItemRoots());
            Count("at load");
            Screens.UseWall(Session);
            yield return Frames(2);
            Count("UseWall again");
            Switch(true);
            yield return Frames(2);
            Count("photo");
            Screens.UseWall(Session);
            yield return Frames(2);
            Count("UseWall on the photo");
            Switch(false);
            yield return Frames(2);
            Count("live");
            Screens.UseWall(Session);
            Screens.UseWall(Session);
            yield return Frames(2);
            Count("UseWall twice in a frame");
            CollectionAssert.AreEqual(counts.Select(c => c.Substring(0, c.LastIndexOf(' ')) + " 1").ToList(), counts, "one md-item root after each step");
            Assert.AreSame(MediaPageMount.Current.View.Root, Screens.PagesLayer.Q("md-item"), "the root is the live mount's, in the pages layer");
        }

        [UnityTest]
        public IEnumerator TheWallPhotoSwitch_ReadsAndWritesNoVisitorKey()
        {
            var settings = AppSettings.Service;
            var changed = new List<string>();
            void Heard(string id) => changed.Add(id);
            bool picked = settings.Picked(WallRegistrations.Photo, out string before);
            settings.Changed += Heard;
            try
            {
                Switch(true);
                yield return Frames(2);
                Assert.IsTrue(AppLaunchHost.OwnPhoto && Ar.Flat, "the visitor's photo: the flat wall");
                Switch(false);
                yield return Frames(2);
                Assert.IsFalse(AppLaunchHost.OwnPhoto || Ar.Flat, "back to live");
            }
            finally { settings.Changed -= Heard; }
            CollectionAssert.IsEmpty(changed, "the switch writes no visitor key (today it is the run's own choice, as before)");
            Assert.AreEqual(picked, settings.Picked(WallRegistrations.Photo, out string after), "wall.photo picked as before");
            Assert.AreEqual(before, after, "wall.photo's value as before");
        }

        [UnityTest]
        public IEnumerator BackFromTheItemPage_OnThePhotoAsLive_LeavesToTheWall()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
                var seen = new List<string>();
                foreach (bool photo in new[] { false, true })
                {
                    Switch(photo);
                    if (!photo) WorldStatesDemo.Look(Session, WorldLayer.Of(Session).Place(Place), Place, DemoView.Front);
                    yield return Frames(3);
                    string here = AppScreens.Router.Here, view = AppScreens.Router.View;
                    float zoom = Ar.FlatView != null ? Ar.FlatView.Zoom : 0f;
                    yield return Open("m_snap");
                    var page = Screens.PagesLayer.Q("md-item");
                    Assert.IsTrue(Media.IsOpen && page != null, "precondition: the item page open");
                    var back = page.Q("ts-topbar-back");
                    yield return CardTestInput.Tap(back.panel, back.worldBound.center);
                    for (int i = 0; i < 120 && Media.IsOpen; i++) yield return null;
                    for (int i = 0; i < 120 && Ar.FlatView != null && !Mathf.Approximately(Ar.FlatView.Zoom, zoom); i++) yield return null;
                    seen.Add((photo ? "photo" : "live") + ": open " + Media.IsOpen + ", view " + (AppScreens.Router.View == view)
                        + ", here " + (AppScreens.Router.Here == here) + ", flat " + (Ar.Flat == photo) + ", lens " + (Camera.main.orthographic == photo)
                        + ", zoom " + (Ar.FlatView == null || Mathf.Approximately(Ar.FlatView.Zoom, zoom)) + ", roots " + ItemRoots());
                }
                const string Left = ": open False, view True, here True, flat True, lens True, zoom True, roots 1";
                Assert.AreEqual("live" + Left + " | photo" + Left, string.Join(" | ", seen), "a real tap on ‹ leaves the page to the wall, on the photo as live");
            }
        }

        private IEnumerator Open(string item)
        {
            MediaSettings.PlaceChoice = PagePlace.World;
            var records = new List<MediaRecord>
            {
                new() { id = item, kind = MediaRecordKinds.Picture, file = "images/paco_hotspots.jpg", name = item,
                    world = new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place } },
            };
            Media.UseRecords(records);
            Media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), item, new MediaOrigin("poi:" + Place));
            yield return Frames(6);
            var piece = WorldLayer.Of(Session).PieceOf(item);
            float t0 = Time.realtimeSinceStartup;
            while (piece != null && !piece.IsSnapped && Time.realtimeSinceStartup - t0 < 4f) yield return null;
            yield return Frames(10);
        }

        [UnityTest, Explicit("prints: live and photo, 4 looks (TestEvidence/rounds/U-WALL-FLATCAM/prints)")]
        public IEnumerator Prints_LiveAndPhoto_4Looks()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Look(pair);
                    foreach (bool photo in new[] { false, true })
                    {
                        Switch(photo);
                        yield return Frames(10);
                        yield return new WaitForSecondsRealtime(0.6f);
                        yield return new WaitForEndOfFrame();
                        var tex = ScreenCapture.CaptureScreenshotAsTexture();
                        try { System.IO.File.WriteAllBytes(TestEvidence.PathFor(Folder, (photo ? "photo_" : "live_") + pair + ".png"), tex.EncodeToPNG()); }
                        finally { Object.Destroy(tex); }
                    }
                    Switch(false);
                    yield return Frames(3);
                }
        }
    }
}
