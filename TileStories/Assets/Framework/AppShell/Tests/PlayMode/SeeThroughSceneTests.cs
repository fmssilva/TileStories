// See through and the full background on the REAL LivingRoom.
// U-WC2-6b, through MediaService and the item skeleton. The key only for a picture or animation with a spot; its ruler at the token's first value, the piece cut on its spot within the fit's 4th-pair error;
// the flat wall framed on the spot and put back; Reduce motion: at once; ‹ leaves See through, then Full, the wall live again. Prints (Explicit): 4 looks, Full with the picture shrunk by hand (a pinch out) so its ground shows; the ground's blur options (U-WC2-7b skin, TokenTrial).
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    public class SeeThroughSceneTests : SearchSceneFixture
    {
        private const string Place = "painting", Folder = "rounds/U-WC2-6b/prints";
        private const float WidthM = 0.8f, ShotWidthM = 0.3f, ShrunkShare = 0.6f;
        private static readonly float[] Fourth = { 0.25f, 0.5f };
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private MediaService Media => MediaService.Of(Session);
        private WorldLayer Layer => WorldLayer.Of(Session);
        private VisualElement Page => MediaPageMount.Current?.View.Root;
        private TsIconButton Key => Page?.Q<TsIconButton>("see-through");
        private SeeThroughView Sight => Layer.Sights.FirstOrDefault();

        private Vector3 PlaceAt()
        {
            var poi = Session.Config.pois.First(p => p != null && p.id == Place);
            Assert.IsTrue(POIPositionResolver.TryResolvePosition(poi, out var at, false), "precondition: the painting has a position");
            return at;
        }

        private List<MediaMatch> Match(double aspect)
        {
            var c = PlaceAt();
            float h = (float)(WidthM * aspect);
            MediaMatch Pair(float u, float v) => new() { item = new[] { u, v }, wall = new[] { c.x - WidthM / 2f + u * WidthM, c.y + h / 2f - v * h, c.z } };
            return new List<MediaMatch> { Pair(0f, 0f), Pair(1f, 0f), Pair(0f, 1f), Pair(Fourth[0], Fourth[1]) };
        }

        private List<MediaRecord> Records()
        {
            var picture = Resources.Load<Texture2D>("images/paco_hotspots");
            double aspect = picture != null && picture.width > 0 ? (double)picture.height / picture.width : 0.75;
            MediaRecord R(string id, string kind, string w, string file = "images/paco_hotspots.jpg") => new()
            {
                id = id, kind = kind, file = file, name = id == "m_see" ? SeeName : id, world = new MediaWorld { w = w, match = w != "" ? Match(aspect) : new List<MediaMatch>() },
                caption = new List<ScopeCell> { new ScopeCell("en", "The royal procession crosses the square, where the painter stood.") },
            };
            return new List<MediaRecord>
            {
                R("m_see", MediaRecordKinds.Picture, WorldMediaRule.SpotPrefix + Place),
                R("m_free", MediaRecordKinds.Picture, ""),
                R("m_video", MediaRecordKinds.Video, WorldMediaRule.SpotPrefix + Place, "images/paco_gallery_2.jpg"),
            };
        }

        [UnityTearDown]
        public IEnumerator Restore()
        {
            ThemeController.SetMotion(MotionLevel.Follow, false);
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            MediaPagePrints.Leave(Session);
            yield return null;
        }

        private IEnumerator Open(string item)
        {
            for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
            var records = Records();
            Media.UseRecords(records);
            Media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), item, new MediaOrigin("poi:" + Place));
            yield return Frames(6);
            Assert.IsNotNull(Page, "the item page is mounted");
            Assert.AreSame(Layer, WorldStage.Current, "precondition: the wall's layer is the world stage");
            Assert.IsNotNull(Layer.Records, "precondition: the media records are linked to the layer");
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static Vector2 Middle(VisualElement e) => e.worldBound.center;

        private IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e, "precondition: the element to tap");
            yield return CardTestInput.Tap(Page.panel, Middle(e));
            yield return Frames(3);
        }

        private IEnumerator Back() => Tap(Page.Q("ts-topbar-back"));

        [UnityTest]
        public IEnumerator TheKey_ShowsOnlyForAKindThatFitsItsPlace_WithASpot()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_see");
                Assert.IsNotNull(Key, "a picture with a spot: the key");
                Assert.AreEqual(AppWords.Get("item_see_through"), Key.Label, "its words are the skeleton's");
                Media.Close();
                yield return Open("m_free");
                Assert.IsNull(Key, "a picture without a spot: no key");
                Media.Close();
                yield return Open("m_video");
                Assert.IsNull(Key, "a video: no key");
            }
        }

        [UnityTest]
        public IEnumerator TheKey_OpensTheRulerAtTheFirstValue_ThePieceCutOnItsSpot()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_see");
                yield return Tap(Key);
                yield return Frames(30);
                Assert.IsNotNull(Sight, "the piece is drawn on its spot");
                Assert.AreEqual(KitTheme.Number(ItemSeeThroughRule.FirstToken), Sight.Amount, 1e-4f, "the ruler opens at the token's first value");
                Assert.IsNotNull(Screens.PagesLayer.Q(className: TsItemPage.SeeThroughClass), "the page clears to the ruler");
                Assert.AreEqual(DisplayStyle.Flex, Page.Q("see-through-ruler").resolvedStyle.display, "the ruler shows");
                Assert.IsTrue(Sight.Body.SeeingThrough, "flush in the Surface row");

                var record = Records()[0];
                double aspect = Sight.Item.Aspect;
                double? fitError = WorldMatchRule.ErrorCm(record.world.match, aspect);
                Assert.IsTrue(fitError.HasValue, "precondition: 4 pairs");
                var c = PlaceAt();
                var face = Session.Faces.At(c.x * 100.0);
                var wall = record.world.match[3].wall;
                var want = WorldDepth.OnWall(face.TransformPoint(WorldMatchRule.Wall(wall)), face.position, face.forward);
                double cutCm = Vector3.Distance(SeeThroughRule.At(Sight.Corners, Fourth[0], Fourth[1]), want) * 100.0;
                Assert.LessOrEqual(cutCm, fitError.Value + 0.5, "the cut: within the fit's own 4th-pair error (" + fitError.Value.ToString("0.00") + " cm)");

                Sight.Amount = 0.8f;
                yield return Frames(2);
                Assert.AreEqual(1f - 0.8f, Sight.Body.Alpha, 0.02f, "the ruler's amount shows through");
            }
        }

        [UnityTest]
        public IEnumerator Back_LeavesSeeThroughThenFull_TheWallLiveAgain()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_see");
                yield return Tap(Page.Q<TsIconButton>("slot-full"));
                Assert.IsTrue(WorldStage.Current.Inert, "full: the marks inert");
                Assert.IsNull(Page.Q("full-ground"), "live: the camera is the ground, no picture");
                yield return Tap(Key);
                Assert.IsNotNull(Sight, "See through from full");
                yield return Back();
                Assert.IsNull(Sight, "‹ leaves See through first");
                Assert.IsTrue(Media.IsOpen, "the page stays");
                Assert.IsTrue(WorldStage.Current.Inert, "still full");
                yield return Back();
                Assert.IsTrue(Media.IsOpen, "‹ then leaves full, the page stays");
                Assert.IsFalse(WorldStage.Current.Inert, "the wall live again");
            }
        }

        [UnityTest]
        public IEnumerator OnTheFlatWall_TheSpotIsFramed_AndPutBack_FullStandsOnThePictureBlurred()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return MediaPagePrints.Wall(Session, "normal");
                var flat = Layer.Flat;
                Assert.IsNotNull(flat, "precondition: the flat wall");
                Assert.AreEqual(WorldGround.Photo, WorldStage.Current.Ground, "the flat wall's ground is the photo");
                var (zoom, centre) = (flat.Zoom, flat.Centre);
                yield return Open("m_see");
                yield return Tap(Key);
                yield return Frames(4);
                Assert.IsNotNull(Sight, "See through on the flat wall");
                Assert.AreNotEqual(zoom, flat.Zoom, "the flat wall frames the spot");
                var cam = flat.ViewCamera;
                foreach (var c in Sight.Corners)
                {
                    var v = cam.WorldToViewportPoint(c);
                    Assert.IsTrue(v.x >= 0f && v.x <= 1f && v.y >= 0f && v.y <= 1f, "every corner of the spot on screen: " + v);
                }
                var mid = cam.WorldToViewportPoint((Sight.Corners[0] + Sight.Corners[2]) / 2f);
                Assert.Less(Vector2.Distance(new Vector2(mid.x, mid.y), new Vector2(0.5f, 0.5f)), 0.02f, "the spot centred");
                yield return Back();
                Assert.AreEqual(zoom, flat.Zoom, 1e-4f, "put back: the zoom");
                Assert.Less(Vector2.Distance(centre, flat.Centre), 1e-3f, "put back: the centre");

                yield return Tap(Page.Q<TsIconButton>("slot-full"));
                yield return Frames(4);
                var ground = Page.Q<TsGlassSource>("full-ground");
                Assert.IsNotNull(ground, "full on the flat wall stands on the picture");
                Assert.IsTrue(ground.HasWorld && ground.Blurry && ground.Covers, "blurred, covering");
            }
        }

        [UnityTest]
        public IEnumerator ReduceMotion_ShowsThePieceAtOnce_ElseItFadesIn()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_see");
                yield return Tap(Key);
                yield return null;
                float amount = Sight.Amount;
                Assert.Less(Sight.Body.Alpha, 1f - amount - 0.01f, "it fades in");
                yield return Back();
                ThemeController.SetMotion(MotionLevel.Reduced, false);
                yield return Tap(Key);
                yield return null;
                Assert.AreEqual(1f - amount, Sight.Body.Alpha, 0.01f, "Reduce motion: at once");
            }
        }

        [UnityTest, Explicit("prints: 4 looks (TestEvidence/rounds/U-WC2-6b/prints)")]
        public IEnumerator Prints_4Looks()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Leave(Session);
                    MediaPagePrints.Look(pair);
                    WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front, 1f, 0f, ShotWidthM);
                    yield return Frames(10);
                    yield return Open("m_see");
                    yield return Print("1_key_" + pair);
                    yield return Tap(Key);
                    yield return Frames(30);
                    yield return Print("2_ruler_live_" + pair);
                    yield return Back();
                    yield return Full(pair, "5_full_live_");
                    Media.Close();
                    yield return Frames(2);
                    yield return MediaPagePrints.Wall(Session, "normal");
                    yield return Open("m_see");
                    yield return Tap(Key);
                    yield return Frames(30);
                    yield return Print("3_ruler_flat_" + pair);
                    yield return Back();
                    yield return Full(pair, "4_full_flat_");
                    Media.Close();
                    yield return Frames(2);
                }
        }

        private static string SkinRaw => Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-7b", "raw"))).FullName;

        public const string SeeName = "The royal procession";
        public static readonly (string Name, float Blur)[] GroundBlurs = { ("today", 24f), ("o012", 12f), ("o048", 48f) };

        [UnityTest, Explicit("prints: the full ground's blur options, 4 looks (TestEvidence/rounds/U-WC2-7b/raw)")]
        public IEnumerator Prints_TheFullGroundBlur_Options()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Leave(Session);
                    MediaPagePrints.Look(pair);
                    yield return MediaPagePrints.Wall(Session, "normal");
                    foreach (var (name, blur) in GroundBlurs)
                        using (new TokenTrial((TsItemPage.GroundBlurToken, blur)))
                        {
                            yield return Open("m_see");
                            yield return Tap(Page.Q<TsIconButton>("slot-full"));
                            var piece = Page.Q(className: "ts-item-page__stage");
                            if (piece != null) piece.style.scale = new Scale(new Vector3(ShrunkShare, ShrunkShare, 1f));
                            yield return Frames(12);
                            Assert.IsNotNull(Page.Q<TsGlassSource>("full-ground"), pair + ": full stands on the picture");
                            yield return new WaitForEndOfFrame();
                            var tex = ScreenCapture.CaptureScreenshotAsTexture();
                            try { File.WriteAllBytes(Path.Combine(SkinRaw, "full_" + name + "__" + pair + ".png"), tex.EncodeToPNG()); }
                            finally { Object.Destroy(tex); }
                            if (piece != null) piece.style.scale = StyleKeyword.Null;
                            Media.Close();
                            yield return Frames(2);
                        }
                }
        }

        private IEnumerator Full(string pair, string id)
        {
            yield return Tap(Page.Q<TsIconButton>("slot-full"));
            var piece = Page.Q(className: "ts-item-page__stage");
            if (piece != null) piece.style.scale = new Scale(new Vector3(ShrunkShare, ShrunkShare, 1f));
            yield return Frames(10);
            yield return Print(id + pair);
            if (piece != null) piece.style.scale = StyleKeyword.Null;
        }

        private static IEnumerator Print(string id)
        {
            yield return Frames(4);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(Folder, id + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
