// The 3D item page in the world on the REAL LivingRoom (U-MD-3D-WORLD).
// Wall chosen: one call lays one Object3DContent piece over its ring (an ellipse at its foot), no frame, its bar under it; the 3D class holds its size at rest, carried and dropped, alike in 4 looks; 3 point pairs snap it;
// a turn is free; Screen lays nothing; Reduce motion: no flight, no spin; Full shows the page's model; the video piece playing: time bar and caption clear of each other (md-13), 4 looks; ‹ order. Prints (Explicit).
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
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
    [Category("Media")]
    public class Media3DWorldSceneTests : SearchSceneFixture
    {
        private const string Place = "painting", Arch = "default:azulejo_arch", Floats = "m3_float", Snaps = "m3_snap", Video = "m3_video";
        private const float SizeM = 0.5f, FourthOffM = 0.004f;
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private MediaService Media => MediaService.Of(Session);
        private WorldLayer Layer => WorldLayer.Of(Session);
        private VisualElement Page => Screens.PagesLayer.Q("md-item");
        private static TsItemPage Item => MediaPageMount.Current?.Page?.Item;

        private Bounds ArchBox()
        {
            var models = Layer.Models?.Invoke();
            Assert.IsNotNull(models, "precondition: the composition root hands the layer its model loader");
            var prefab = models.Load<GameObject>(Arch);
            var box = Object3DContent.BoundsOf(prefab);
            if (prefab != null) models.Release(Arch);
            Assert.IsTrue(box.HasValue, "precondition: the framework arch loads");
            return box.Value;
        }

        private WorldMatch Pose(Bounds b)
        {
            var poi = Session.Config.pois.Find(p => p != null && p.id == Place);
            Assert.IsTrue(POIPositionResolver.TryResolvePosition(poi, out var at, false), "precondition: the place's position");
            float s = SizeM / Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
            return new WorldMatch(at - new Vector3(b.center.x, b.center.y, b.max.z) * s, Quaternion.AngleAxis(4f, Vector3.forward), s);
        }

        private static Vector3 Fourth(Bounds b) => b.max;

        private List<MediaMatch> Pairs(Bounds b)
        {
            var m = Pose(b);
            Vector3 lo = b.min, hi = b.max;
            var pairs = new List<MediaMatch>();
            foreach (var p in new[] { new Vector3(lo.x, lo.y, hi.z), new Vector3(hi.x, lo.y, hi.z), new Vector3(lo.x, hi.y, hi.z) })
                pairs.Add(Pair(p, m.Apply(p)));
            pairs.Add(Pair(Fourth(b), m.Apply(Fourth(b)) + new Vector3(FourthOffM, 0f, 0f)));
            return pairs;
        }

        private static MediaMatch Pair(Vector3 item, Vector3 wall) => new() { item = new[] { item.x, item.y, item.z }, wall = new[] { wall.x, wall.y, wall.z } };

        private List<MediaRecord> Records()
        {
            MediaRecord Model(string id, string name, MediaWorld world) => new()
            {
                id = id, kind = MediaRecordKinds.Model, file = Arch, name = name, world = world, model = new MediaModel { size_m = SizeM },
                caption = new List<ScopeCell> { new ScopeCell("en", "The tiled arch of the old chapel door.") },
            };
            return new List<MediaRecord>
            {
                Model(Floats, "The chapel door arch", new MediaWorld { verb = MediaWorldVerbs.Float }),
                Model(Snaps, "The arch on its door", new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place, match = Pairs(ArchBox()) }),
                new()
                {
                    id = Video, kind = MediaRecordKinds.Video, file = "video/lisbon_square_castle_55s.mp4", name = "The procession in the square", world = new MediaWorld { verb = MediaWorldVerbs.Float },
                    picture = new List<string> { "video/lisbon_square_castle_poster.jpg" },
                    transcript = "video/lisbon_square_castle_55s.vtt",
                    caption = new List<ScopeCell> { new ScopeCell("en", "The royal procession crosses the square, where the painter stood.") },
                },
            };
        }

        [UnityTearDown]
        public IEnumerator Restore()
        {
            ThemeController.SetMotion(MotionLevel.Follow, false);
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            MediaSettings.PlaceChoice = PagePlace.Screen;
            MediaPagePrints.Leave(Session);
            SelectionEventBus.Clear();
            yield return null;
        }

        private IEnumerator Open(string item, PagePlace choice)
        {
            for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
            MediaSettings.PlaceChoice = choice;
            var records = Records();
            Media.UseRecords(records);
            Media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), item, new MediaOrigin("poi:" + Place));
            yield return Frames(6);
            Assert.IsNotNull(Page, "the item page is mounted");
            Assert.AreSame(Layer, WorldStage.Current, "precondition: the wall's layer is the world stage");
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Back()
        {
            var back = Page.Q("ts-topbar-back");
            Assert.IsNotNull(back, "precondition: the page's ‹");
            _backHit = "";
            for (var e = Page.panel.Pick(back.worldBound.center); e != null && _backHit.Length < 240; e = e.parent) _backHit += (e.name.Length > 0 ? e.name : e.GetType().Name) + " < ";
            CardTestInput.TouchDown(Page.panel, back.worldBound.center);
            CardTestInput.TouchUp(Page.panel, back.worldBound.center);
            yield return Frames(3);
        }

        private string _backHit = "";

        private static IEnumerator UntilSnapped(WorldPiece piece, float cap = 4f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (piece != null && (!piece.IsSnapped || piece.Flying) && Time.realtimeSinceStartup - t0 < cap) yield return null;
        }

        private static IEnumerator UntilLanded(WorldPiece piece, float cap = 4f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (piece != null && (piece.Flying || piece.SeenRect.width <= 0f) && Time.realtimeSinceStartup - t0 < cap) yield return null;
        }

        private static Vector2 Pt(Camera cam, Vector3 world) => ScreenFrame.Of(cam).ToPt(cam.WorldToScreenPoint(world));

        private static float ShortShare(WorldPiece piece)
        {
            var cam = Camera.main;
            var f = ScreenFrame.Of(cam);
            var wall = piece.Wall;
            var at = piece.Model.FaceAt;
            var size = piece.Model.SizeM;
            float w = Vector2.Distance(Pt(cam, at - wall.right * size.x / 2f), Pt(cam, at + wall.right * size.x / 2f));
            float h = Vector2.Distance(Pt(cam, at - wall.up * size.y / 2f), Pt(cam, at + wall.up * size.y / 2f));
            return Mathf.Max(w, h) / (float)System.Math.Min(f.W, f.H);
        }

        private static void AssertFullShowsTheModel()
        {
            var model = MediaPageMount.Current.Page.Model;
            Assert.IsNotNull(model, "precondition: a 3D page");
            var tex = model.Slot?.Texture;
            string why = "ready " + model.IsReady + ", shows " + model.ShowsModel + ", loading " + model.Slot?.IsLoading + ", root " + model.Root.worldBound +
                ", in a panel " + (model.Root.panel != null) + ", texture " + (tex != null ? tex.width + "x" + tex.height : "none");
            Assert.IsTrue(model.ShowsModel && model.Root.panel != null && model.Root.worldBound.width > 1f && model.Root.worldBound.height > 1f, "full: the page's model shows, with a size (" + why + ")");
            Assert.Greater(Drawn(tex), 0.01f, "full: the model drawn on its texture (" + why + ")");
        }

        private static void AssertTheTimeBarReads(WorldPiece piece, VisualElement bar, VisualElement caption, string look)
        {
            var b = bar.worldBound;
            string rects = look + " bar " + b + ", caption " + caption.worldBound + ", command bar " + piece.BarRect + ", piece " + piece.SeenRect;
            Assert.IsTrue(b.width > 1f && b.height > 0.5f, "the time bar has a size: " + rects);
            Assert.IsFalse(b.Overlaps(caption.worldBound), "the caption leaves the time bar clear: " + rects);
            Assert.IsTrue(piece.BarRect.HasValue, "precondition: the command bar: " + rects);
            Assert.IsFalse(b.Overlaps(piece.BarRect.Value), "the command bar leaves the time bar clear: " + rects);
            Assert.IsFalse(caption.worldBound.Overlaps(piece.BarRect.Value), "the command bar leaves the caption clear: " + rects);
            Assert.LessOrEqual(caption.worldBound.height, piece.SeenRect.height * 0.5f, "the caption covers at most half the picture: " + rects);
        }

        private static float Drawn(RenderTexture tex)
        {
            if (tex == null) return 0f;
            var was = RenderTexture.active;
            RenderTexture.active = tex;
            var read = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
            RenderTexture.active = was;
            var px = read.GetPixels32();
            Object.Destroy(read);
            int on = px.Count(c => c.a > 25);
            return px.Length == 0 ? 0f : (float)on / px.Length;
        }

        private static Rect SeenBox(Bounds b)
        {
            var cam = Camera.main;
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var p = Pt(cam, b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); y0 = Mathf.Min(y0, p.y); y1 = Mathf.Max(y1, p.y);
            }
            return Rect.MinMaxRect(x0, y0, x1, y1);
        }

        private static void AssertTheRingReads(WorldPiece piece)
        {
            var ring = SeenBox(piece.Model.Ring.bounds);
            var model = piece.Model.Renderers[0].bounds;
            foreach (var r in piece.Model.Renderers) model.Encapsulate(r.bounds);
            var body = SeenBox(model);
            string rects = "ring " + ring + ", model " + body;
            Assert.GreaterOrEqual(ring.width, body.width * 0.9f, "the ring as wide as the model (md-27): " + rects);
            Assert.GreaterOrEqual(ring.height, ring.width * 0.15f, "an ellipse, not a line seen edge-on: " + rects);
            Assert.Greater(ring.yMax, body.yMax, "it reaches below the model's foot: " + rects);
        }

        private int ModelPieces() => Object.FindObjectsByType<WorldPiece>(FindObjectsSortMode.None).Count(p => p.Model != null && !p.Returning);

        [UnityTest]
        public IEnumerator TheWallChoice_LaysOneModelPiece_FloatingOverItsRing_AtItsRealSize_NoFrame_ItsBarUnder()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                yield return Open(Floats, PagePlace.World);
                Assert.AreEqual(PagePlace.World, Item.Place, "the visitor's Wall choice: the 3D page in the world");
                var piece = Layer.PieceOf(Floats);
                Assert.IsNotNull(piece, "laid by the container");
                Assert.IsNotNull(piece.Model, "an Object3DContent body");
                Assert.IsNull(piece.Body, "no picture quad: no frame");
                Assert.AreEqual(1, ModelPieces(), "one call, one piece");
                Assert.AreEqual(WorldVerb.Float, piece.Verb, "no spot: it floats, free in front of the wall");
                Assert.AreEqual(Item.Path.Address, piece.Item.Owner, "owned by the page's path line");
                Assert.IsNull(Item.ItemBlock.panel, "the item block left the page");
                yield return UntilLanded(piece);
                Assert.IsTrue(!piece.Flying && piece.SeenRect.width > 0f, "landed in front of the wall");
                yield return new WaitForSecondsRealtime(1f);
                Assert.IsTrue(piece.Model.RingShown, "floating over its ring");
                Assert.IsTrue(piece.Model.ModelShown, "the model drawn");
                AssertTheRingReads(piece);
                var box = piece.Model.Box;
                float largest = Mathf.Max(box.size.x, Mathf.Max(box.size.y, box.size.z));
                Assert.AreEqual(SizeM, largest * piece.Item.ModelScale, 0.005f, "its Real size (model.size_m) on its largest side");
                float share = ShortShare(piece);
                Assert.That(share, Is.InRange(0.19f, 0.61f), "drawn within the 3D class: 20-60 % of the short side, was " + share);
                Assert.IsTrue(piece.BarOpen && piece.BarRect.HasValue, "the page's commands on its bar");
                Assert.GreaterOrEqual(piece.BarRect.Value.yMin, piece.SeenRect.yMax - 1f, "the bar under the piece (md-27), not across it");
                Assert.IsNotNull(piece.Commands.Q<TsIconButton>("slot-full"), "the same commands as a picture's");
            }
        }

        [UnityTest]
        public IEnumerator The3DClass_HoldsAtRest_Carried_AndAfterTheDrop_TheSameSizeInAll4Looks()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                float? first = null;
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Leave(Session);
                    MediaPagePrints.Look(pair);
                    WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                    yield return Frames(10);
                    yield return Open(Floats, PagePlace.World);
                    var piece = Layer.PieceOf(Floats);
                    yield return UntilLanded(piece);
                    yield return new WaitForSecondsRealtime(1f);
                    float rest = piece.Model.SizeM.y, share = ShortShare(piece);
                    Assert.That(share, Is.InRange(0.19f, 0.61f), pair + ": at rest within the 3D class (20-60 % of the short side), was " + share);

                    var cam = Camera.main;
                    var from = piece.SeenRect.center;
                    piece.Press(cam, from);
                    for (int i = 1; i <= 10; i++)
                    {
                        piece.DragTo(cam, from + new Vector2(3f * i, 0f));
                        yield return null;
                    }
                    Assert.IsTrue(piece.Carried, pair + ": precondition: carried");
                    float carried = piece.Model.SizeM.y;
                    piece.Release();
                    yield return UntilLanded(piece);
                    yield return new WaitForSecondsRealtime(0.5f);
                    float dropped = piece.Model.SizeM.y;
                    Assert.AreEqual(rest, carried, rest * 0.03f, pair + ": no jump on the pick-up");
                    Assert.AreEqual(rest, dropped, rest * 0.03f, pair + ": none on the drop");
                    first ??= rest;
                    Assert.AreEqual(first.Value, rest, first.Value * 0.02f, pair + ": the same state, the same size as in " + MediaPagePrints.Pairs[0]);
                    Media.Close();
                    yield return Frames(30);
                }
            }
        }

        [UnityTest]
        public IEnumerator ThreePoints_SnapIt_The4thPairWithinItsError_ATurnIsFree()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                yield return Open(Snaps, PagePlace.World);
                var piece = Layer.PieceOf(Snaps);
                Assert.IsNotNull(piece, "laid");
                Assert.AreEqual(WorldVerb.Snap, piece.Verb, "with a spot: snapped");
                Assert.IsTrue(piece.Item.Fit.HasValue, "its 3 points solve its pose");
                yield return UntilSnapped(piece);
                yield return Frames(5);
                Assert.IsTrue(piece.IsSnapped, "on its spot");
                Assert.IsFalse(piece.Model.RingShown, "on the wall: no ring");

                var record = Media.Records.First(r => r.id == Snaps);
                double? error = WorldMatchRule.ErrorCm(record.world.match, 1);
                Assert.IsTrue(error.HasValue, "precondition: 4 pairs");
                Assert.AreEqual(FourthOffM * 100f, error.Value, 0.05, "the 4th pair measures its own offset");
                var box = piece.Model.Box;
                var wall4 = WorldMatchRule.Wall(record.world.match[3].wall);
                var c = WorldMatchRule.Centre(piece.Item.Fit.Value, 1, box);
                var face = Session.Faces.At(c.x * 100.0);
                double offCm = Vector3.Distance(piece.Model.Model.transform.TransformPoint(Fourth(box)), face.TransformPoint(wall4)) * 100.0;
                Assert.LessOrEqual(offCm, error.Value + 0.5, "the 4th item point lands within its pair's error (" + offCm.ToString("0.00") + " cm)");

                var before = piece.Model.Model.transform.rotation;
                piece.SetPose(PiecePose.Auto.With(tilt: Quaternion.AngleAxis(120f, Vector3.up)));
                yield return Frames(5);
                Assert.IsTrue(piece.Handled, "the visitor turned it");
                Assert.AreEqual(120f, piece.Pose.TiltDeg, 0.5f, "120°: past the 75° a picture may tilt, a model turns freely");
                Assert.Greater(Quaternion.Angle(before, piece.Model.Model.transform.rotation), 100f, "the model turned with it");
            }
        }

        [UnityTest]
        public IEnumerator TheScreenChoice_LaysNothing_TheModelInThePage()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open(Floats, PagePlace.Screen);
                Assert.AreEqual(PagePlace.Screen, Item.Place, "Screen: on the screen");
                Assert.IsNull(Layer.PieceOf(Floats), "nothing laid");
                Assert.AreEqual(0, ModelPieces(), "no model in the world");
                Assert.IsNotNull(Item.ItemBlock.panel, "the item block in the page");
            }
        }

        [UnityTest]
        public IEnumerator ReduceMotion_NoFlight_NoIdleSpin()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                ThemeController.SetMotion(MotionLevel.Reduced, false);
                yield return Open(Floats, PagePlace.World);
                var piece = Layer.PieceOf(Floats);
                Assert.IsNotNull(piece, "laid");
                yield return Frames(5);
                Assert.IsTrue(!piece.Flying && piece.SeenRect.width > 0f, "landed at once, no flight");
                float yaw = piece.Model.Yaw;
                yield return new WaitForSecondsRealtime(1f);
                Assert.AreEqual(yaw, piece.Model.Yaw, 0.01f, "no idle spin");
                ThemeController.SetMotion(MotionLevel.Follow, false);
                yield return new WaitForSecondsRealtime(1f);
                Assert.AreNotEqual(yaw, piece.Model.Yaw, "with motion it turns, one lap in --ts-duration-model-lap");
            }
        }

        [UnityTest]
        public IEnumerator Back_LeavesTheHandling_ThenFull_ThenThePage_OnOnePathLine()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                yield return Open(Floats, PagePlace.World);
                int lines = AppScreens.Router.List().Count;
                var piece = Layer.PieceOf(Floats);
                yield return UntilLanded(piece);
                piece.SetPose(PiecePose.Auto.With(tilt: Quaternion.AngleAxis(60f, Vector3.up)));
                yield return Frames(3);
                Assert.IsTrue(piece.ControlsOpen, "precondition: handled, its controls open");
                Assert.AreEqual(lines, AppScreens.Router.List().Count, "handling adds no path line");
                yield return Back();
                Assert.IsFalse(piece.ControlsOpen, "‹ leaves the handling first (a short tap, not a long press: the finger lands on " + _backHit + ")");
                Assert.IsTrue(Media.IsOpen, "the page stays");
                Assert.AreSame(piece, Layer.PieceOf(Floats), "the piece stays");
                Item.ToggleFull();
                yield return Frames(30);
                Assert.IsTrue(Item.IsFull, "precondition: full");
                Assert.IsFalse(piece.Model.ModelShown, "full: the opaque model hides (under half alpha)");
                AssertFullShowsTheModel();
                Assert.AreEqual(lines, AppScreens.Router.List().Count, "full adds no path line");
                yield return Back();
                yield return Frames(30);
                Assert.IsFalse(Item.IsFull, "‹ then leaves Full");
                Assert.IsTrue(piece.Model.ModelShown, "the model back");
                Assert.IsTrue(Media.IsOpen, "the page stays");
                yield return Back();
                yield return Frames(10);
                Assert.IsFalse(Media.IsOpen, "‹ then leaves the page");
                Assert.IsNull(Layer.PieceOf(Floats), "its piece flies back");
            }
        }

        [UnityTest]
        public IEnumerator TheVideoPiece_Playing_CarriesItsTimeBarAndCaption_ClearOfEachOther_InAll4Looks()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Look(pair);
                    WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                    yield return Open(Video, PagePlace.World);
                    var piece = Layer.PieceOf(Video);
                    Assert.IsNotNull(piece, "the video laid");
                    yield return UntilSnapped(piece);
                    yield return UntilLanded(piece);
                    var playback = MediaPageMount.Current.Page.Playback;
                    if (!playback.Playing) playback.Toggle();
                    float t0 = Time.realtimeSinceStartup;
                    while (!playback.Playing && Time.realtimeSinceStartup - t0 < 8f) yield return null;
                    yield return new WaitForSecondsRealtime(1.5f);
                    Assert.IsTrue(playback.Playing, pair + ": it plays (owner " + playback.HasOwner + ", mine " + playback.Mine + ")");
                    Assert.Greater(playback.Position, 0.5f, pair + ": time goes on");
                    var over = piece.View.Over;
                    var bar = over.Q<TsProgress>("time-bar");
                    var caption = over.Q(className: TsStage.CaptionClass);
                    Assert.IsNotNull(bar, "the time bar rides the piece (md-13)");
                    Assert.IsNotNull(caption, "and the caption");
                    Assert.AreEqual(DisplayStyle.Flex, over.resolvedStyle.display, "the Over box stands on the piece");
                    Assert.AreEqual(DisplayStyle.Flex, bar.resolvedStyle.display, "the time bar shows while it plays");
                    Assert.AreEqual(DisplayStyle.Flex, caption.resolvedStyle.display, "the caption shows while it plays");
                    Assert.IsNotEmpty((caption as TsBadge)?.Words, "its words: the transcript's line now");
                    Assert.Less(Mathf.Abs(over.worldBound.yMax - piece.SeenRect.yMax), 2f, pair + ": on the piece's bottom edge: " + over.worldBound + " / " + piece.SeenRect);
                    AssertTheTimeBarReads(piece, bar, caption, pair);
                    Media.Close();
                    float tc = Time.realtimeSinceStartup;
                    while (Media.Playback.Playing != null && Time.realtimeSinceStartup - tc < 4f) yield return null;
                    yield return Frames(30);
                }
            }
        }

        [UnityTest, Explicit("prints: 4 looks (TestEvidence/rounds/U-MD-3D-WORLD/prints)")]
        public IEnumerator Prints_4Looks()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Leave(Session);
                    MediaPagePrints.Look(pair);
                    WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                    yield return Frames(10);
                    yield return Open(Floats, PagePlace.World);
                    yield return UntilLanded(Layer.PieceOf(Floats));
                    yield return new WaitForSecondsRealtime(2f);
                    yield return Print("1_floating_" + pair);
                    Media.Close();
                    yield return Frames(30);

                    yield return Open(Snaps, PagePlace.World);
                    var snapped = Layer.PieceOf(Snaps);
                    yield return UntilSnapped(snapped);
                    yield return new WaitForSecondsRealtime(2f);
                    yield return Print("2_snapped_" + pair);
                    snapped.SetPose(PiecePose.Auto.With(tilt: Quaternion.AngleAxis(120f, Vector3.up)));
                    yield return new WaitForSecondsRealtime(1f);
                    yield return Print("3_handled_" + pair);
                    snapped.HideControls();
                    Item.ToggleFull();
                    yield return new WaitForSecondsRealtime(1.5f);
                    yield return Print("4_full_" + pair);
                    Media.Close();
                    yield return Frames(30);

                        yield return Open(Video, PagePlace.World);
                    yield return UntilLanded(Layer.PieceOf(Video));
                    if (!MediaPageMount.Current.Page.Playback.Playing) MediaPageMount.Current.Page.Playback.Toggle();
                    yield return new WaitForSecondsRealtime(4f);
                    yield return Print("5_video_playing_" + pair);
                    Media.Close();
                    float tc = Time.realtimeSinceStartup;
                    while (Media.Playback.Playing != null && Time.realtimeSinceStartup - tc < 4f) yield return null;
                    yield return Frames(30);
                }
                MediaPagePrints.Leave(Session);
                MediaPagePrints.Look(MediaPagePrints.Pairs[0]);
                yield return MediaPagePrints.Wall(Session, "normal");
                yield return Open(Snaps, PagePlace.World);
                yield return UntilSnapped(Layer.PieceOf(Snaps));
                yield return new WaitForSecondsRealtime(2f);
                yield return Print("6_flat_snapped_" + MediaPagePrints.Pairs[0]);
                Media.Close();
                yield return Frames(30);
                yield return Open(Floats, PagePlace.World);
                yield return UntilLanded(Layer.PieceOf(Floats));
                yield return new WaitForSecondsRealtime(2f);
                yield return Print("7_flat_floating_" + MediaPagePrints.Pairs[0]);
                AssertTheRingReads(Layer.PieceOf(Floats));
                yield return RingShows(Layer.PieceOf(Floats));
                Assert.Greater(_ringChanged, 0.05f, "on the flat wall the ring reads: its pixels change when it is taken away");
                Media.Close();
                yield return Frames(30);
            }
        }

        private float _ringChanged;

        private IEnumerator RingShows(WorldPiece piece)
        {
            var cam = Camera.main;
            var b = piece.Model.Ring.bounds;
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var p = cam.WorldToScreenPoint(b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); y0 = Mathf.Min(y0, p.y); y1 = Mathf.Max(y1, p.y);
            }
            yield return new WaitForEndOfFrame();
            var with = ScreenCapture.CaptureScreenshotAsTexture();
            piece.Model.Ring.enabled = false;
            yield return Frames(2);
            yield return new WaitForEndOfFrame();
            var without = ScreenCapture.CaptureScreenshotAsTexture();
            piece.Model.Ring.enabled = true;
            int changed = 0, all = 0;
            for (int y = Mathf.Max(0, (int)y0); y < Mathf.Min(with.height, (int)y1); y += 2)
                for (int x = Mathf.Max(0, (int)x0); x < Mathf.Min(with.width, (int)x1); x += 2)
                {
                    all++;
                    Color a = with.GetPixel(x, y), c = without.GetPixel(x, y);
                    if (Mathf.Abs(a.r - c.r) + Mathf.Abs(a.g - c.g) + Mathf.Abs(a.b - c.b) > 0.06f) changed++;
                }
            Object.Destroy(with);
            Object.Destroy(without);
            _ringChanged = all == 0 ? 0f : (float)changed / all;
        }

        private const string Folder = "rounds/U-MD-3D-WORLD/prints";

        private static IEnumerator Print(string id)
        {
            yield return Frames(4);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { System.IO.File.WriteAllBytes(TestEvidence.PathFor(Folder, id + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
