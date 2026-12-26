// The Media item page in the world on the REAL LivingRoom (U-MD10).
// media.place picks the screen or the wall; the skeleton lays the item through the world door (one call from Media), snapped with a spot, floating else; 3D, 360, audio stay on the screen;
// the On the wall key and the Where disc switch on one path line; full fades the piece, See through draws it; ‹ leaves the states, then the page, the world put back. Prints (Explicit): 4 looks.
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
    public class MediaWorldPageSceneTests : SearchSceneFixture
    {
        private const string Place = "painting", Folder = "rounds/U-MD10/prints";
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private MediaService Media => MediaService.Of(Session);
        private WorldLayer Layer => WorldLayer.Of(Session);
        private VisualElement Page => Screens.PagesLayer.Q("md-item");
        private static TsItemPage Item => MediaPageMount.Current?.Page?.Item;

        private static List<MediaRecord> Records()
        {
            MediaRecord Poster(MediaRecord r) { r.picture = new List<string> { "video/lisbon_square_castle_poster.jpg" }; return r; }
            MediaRecord R(string id, string kind, MediaWorld world, string file = "images/paco_hotspots.jpg") => new()
            {
                id = id, kind = kind, file = file, name = id, world = world,
                caption = new List<ScopeCell> { new ScopeCell("en", "The royal procession crosses the square, where the painter stood.") },
            };
            return new List<MediaRecord>
            {
                R("m_snap", MediaRecordKinds.Picture, new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Place }),
                Poster(R("m_video", MediaRecordKinds.Video, new MediaWorld { verb = MediaWorldVerbs.Float }, "video/lisbon_square_castle_55s.mp4")),
                R("m_model", MediaRecordKinds.Model, new MediaWorld { verb = MediaWorldVerbs.Float }),
                R("m_pano", MediaRecordKinds.Panorama, new MediaWorld { verb = MediaWorldVerbs.Float }),
                R("m_audio", MediaRecordKinds.Audio, new MediaWorld { verb = MediaWorldVerbs.Float }),
                R("m_plain", MediaRecordKinds.Picture, new MediaWorld()),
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
            if (AppLaunchHost.OwnPhoto) AppLaunchHost.UseWallPhoto(false);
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

        private IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e, "precondition: the element to tap");
            yield return CardTestInput.Tap(Page.panel, e.worldBound.center);
            yield return Frames(3);
        }

        private IEnumerator Back() => Tap(Page.Q("ts-topbar-back"));

        private IEnumerator UntilSnapped(WorldPiece piece, float cap = 4f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (piece != null && !piece.IsSnapped && Time.realtimeSinceStartup - t0 < cap) yield return null;
        }

        [UnityTest]
        public IEnumerator TheWallChoice_LaysThePictureSnapped_ItsCommandsOnThePiecesBar_ThePlaceInside()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                yield return Open("m_snap", PagePlace.World);
                Assert.AreEqual(PagePlace.World, Item.Place, "the visitor's Wall choice: the page in the world");
                Assert.AreEqual(PagePlace.World, MediaPageMount.Current.View.Place, "the page view says so too");
                var piece = Layer.PieceOf("m_snap");
                Assert.IsNotNull(piece, "the item is laid by the container");
                Assert.AreEqual(WorldVerb.Snap, piece.Verb, "with a spot: snapped");
                Assert.IsTrue(piece.Pinned, "pinned: the page's item never goes back on its own");
                Assert.AreEqual(Item.Path.Address, piece.Item.Owner, "owned by the page's path line");
                Assert.IsNull(Item.ItemBlock.panel, "the item block left the page");
                Assert.IsNotNull(piece.Commands.Q<TsIconButton>("slot-full"), "the page's commands on the piece's bar");
                Assert.AreNotEqual(PlaceState.Rest, Layer.StateOf(Place), "the place is Inside, also after the placing");
                yield return UntilSnapped(piece);
                Assert.IsTrue(piece.IsSnapped, "it lands on its spot");
                yield return Frames(10);
                Assert.IsTrue(piece.BarOpen && !piece.Commands.Folded && piece.BarRect.HasValue,
                    "the page's commands stand open under the piece (md-13)");
                Assert.AreEqual(Visibility.Visible, piece.Commands.resolvedStyle.visibility, "the world's aids are not hidden under the page");
                Assert.AreEqual(PagePlace.World, MediaSettings.PlaceChoice, "the choice is kept");
            }
        }

        [UnityTest]
        public IEnumerator TheScreenChoice_LaysNothing_And3D360Audio_StayOnTheScreen_ByTheWallChoiceToo()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_snap", PagePlace.Screen);
                Assert.AreEqual(PagePlace.Screen, Item.Place, "Screen: on the screen");
                Assert.IsNull(Layer.PieceOf("m_snap"), "nothing laid");
                Assert.IsNotNull(Item.ItemBlock.panel, "the item block in the page");
                foreach (string id in new[] { "m_model", "m_pano", "m_audio", "m_plain" })
                {
                    Media.Close();
                    yield return Open(id, PagePlace.World);
                    Assert.AreEqual(PagePlace.Screen, Item.Place, id + ": the world does not take it (3D waits U-MD-3D-WORLD; 360, audio a mockup; no world cell)");
                    Assert.IsNull(Layer.PieceOf(id), id + ": nothing laid");
                    Assert.AreEqual(PagePlace.World, MediaSettings.PlaceChoice, id + ": the choice is not changed");
                }
            }
        }

        [UnityTest]
        public IEnumerator AVideo_Floats_ItsLiveFrameOnThePiece()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_video", PagePlace.World);
                Assert.AreEqual(PagePlace.World, Item.Place, "a video goes in the world");
                var piece = Layer.PieceOf("m_video");
                Assert.IsNotNull(piece, "laid");
                Assert.AreEqual(WorldVerb.Float, piece.Verb, "no spot: it floats");
                var frame = new RenderTexture(16, 9, 0);
                try
                {
                    Item.UseFace(frame);
                    Assert.AreSame(frame, piece.Body.Renderer.sharedMaterials[0].mainTexture, "the live frame on the piece");
                }
                finally { Object.Destroy(frame); }
                yield return new WaitForSecondsRealtime(1.5f);
                Assert.IsTrue(piece.BarOpen && piece.BarRect.HasValue, "its bar stands open");
                var shown = piece.Commands.Item.Children().Where(k => k.resolvedStyle.display != DisplayStyle.None).ToList();
                Assert.Greater(shown.Count, 3, "the page's keys on the piece's bar");
                foreach (var k in shown)
                    Assert.IsTrue(k.worldBound.xMin >= -0.5f && k.worldBound.xMax <= Screen.width + 0.5f, "every key whole on the screen, none clipped: " + k.name + " " + k.worldBound);
            }
        }

        [UnityTest]
        public IEnumerator TheOnTheWallKey_AndTheWhereDisc_SwitchThePlace_WriteTheChoice_OnOnePathLine()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_snap", PagePlace.Screen);
                int lines = AppScreens.Router.List().Count;
                yield return Tap(Page.Q<TsIconButton>("slot-" + CommonSlotsRule.OnTheWall));
                yield return Frames(3);
                Assert.AreEqual(PagePlace.World, Item.Place, "On the wall: in the world");
                Assert.AreEqual(PagePlace.World, MediaSettings.PlaceChoice, "the choice written");
                Assert.IsNotNull(Layer.PieceOf("m_snap"), "laid");
                Assert.AreEqual(lines, AppScreens.Router.List().Count, "the same path line");
                yield return Tap(Page.Q("ts-topbar-where"));
                yield return Frames(3);
                Assert.AreEqual(PagePlace.Screen, Item.Place, "the Where disc: back on the screen");
                Assert.AreEqual(PagePlace.Screen, MediaSettings.PlaceChoice, "the choice written");
                Assert.IsNotNull(Item.ItemBlock.panel, "the item block back in the page");
                Assert.IsNotNull(Item.Commands.Q<TsIconButton>("slot-full"), "its commands back in it");
                Assert.AreEqual(lines, AppScreens.Router.List().Count, "still one path line");
            }
        }

        [UnityTest]
        public IEnumerator FullFadesThePiece_SeeThroughDrawsIt_BackLeavesTheStatesThenThePage_TheWorldPutBack()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_snap", PagePlace.World);
                var piece = Layer.PieceOf("m_snap");
                yield return UntilSnapped(piece);
                Item.ToggleFull();
                yield return Frames(30);
                Assert.IsTrue(Layer.Inert, "full: the wall's marks inert");
                Assert.Less(piece.Alpha, 0.05f, "full: the piece faded in place");
                Assert.IsNotNull(Item.ItemBlock.panel, "full: the item on the screen");
                yield return Back();
                yield return Frames(30);
                Assert.IsFalse(Item.IsFull, "‹ leaves full first");
                Assert.IsTrue(Media.IsOpen, "the page stays");
                Assert.Greater(piece.Alpha, 0.95f, "the piece back where it was");
                Assert.IsFalse(Layer.Inert, "the marks live again");
                Item.ToggleSeeThrough();
                yield return Frames(30);
                Assert.AreEqual(1, Layer.Sights.Count, "See through on its spot");
                Assert.Less(piece.Alpha, 0.05f, "the laid piece gives way to it");
                Assert.AreEqual(0, piece.Commands.Item.childCount, "See through: the commands back on the page, its ruler on the page's capsule");
                Assert.IsFalse(piece.BarRect.HasValue, "the faded piece shows no bar");
                yield return Back();
                yield return Frames(30);
                Assert.AreEqual(0, Layer.Sights.Count, "‹ leaves See through");
                Assert.Greater(piece.Alpha, 0.95f, "the piece back");
                Assert.IsTrue(Media.IsOpen && Item.Place == PagePlace.World, "the page stays in the world");
                Assert.IsTrue(Layer.PieceOf("m_snap") == piece, "‹ never sends the page's own piece back");
                yield return Back();
                yield return Frames(10);
                Assert.IsFalse(Media.IsOpen, "‹ then leaves the page");
                Assert.IsNull(Layer.PieceOf("m_snap"), "its piece flies back");
                for (int i = 0; i < 120 && Layer.StateOf(Place) != PlaceState.Rest; i++) yield return null;
                Assert.AreEqual(PlaceState.Rest, Layer.StateOf(Place), "the place at rest once the page has left");
                Assert.IsFalse(Layer.Inert, "the marks live");
            }
        }

        [UnityTest]
        public IEnumerator OnItsTiles_LaysIt_ThenHides_AndShowsNotForAKindTheWorldCannotDraw()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_snap", PagePlace.Screen);
                var invite = Page.Q("invite-" + InviteBlocksRule.OnItsTiles);
                Assert.IsNotNull(invite, "precondition: the invitation");
                Assert.AreEqual(DisplayStyle.Flex, invite.resolvedStyle.display, "on the screen: invited");
                var tap = invite.Query<TsIconButton>().Last();
                yield return CardTestInput.Tap(Page.panel, tap.worldBound.center);
                yield return Frames(4);
                Assert.AreEqual(PagePlace.World, Item.Place, "«On its tiles» lays it");
                Assert.AreEqual(DisplayStyle.None, invite.resolvedStyle.display, "there: no more invitation");
                Media.Close();
                yield return Frames(4);
                yield return Open("m_model", PagePlace.Screen);
                var model = Page.Q("invite-" + InviteBlocksRule.OnItsTiles);
                Assert.IsTrue(model == null || model.resolvedStyle.display == DisplayStyle.None, "3D not in the world yet: not invited");
            }
        }

        [UnityTest]
        public IEnumerator SeeThroughLeft_WhileTheFullPageStands_ThePieceStaysFaded_UntilFullEnds()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_snap", PagePlace.World);
                var piece = Layer.PieceOf("m_snap");
                yield return UntilSnapped(piece);
                Item.ToggleSeeThrough();
                yield return Frames(10);
                Item.ToggleFull();
                yield return Frames(10);
                Assert.IsTrue(Item.IsFull, "full over See through");
                Item.LeaveSeeThrough();
                yield return Frames(30);
                Assert.Less(piece.Alpha, 0.05f, "See through gone, the page still full: the piece stays away");
                Item.LeaveFull();
                yield return Frames(30);
                Assert.Greater(piece.Alpha, 0.95f, "full ended: the piece back");
            }
        }

        [UnityTest]
        public IEnumerator ThePiecesClose_PutsThePageOnTheScreen_TheChoiceKept()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_snap", PagePlace.World);
                var piece = Layer.PieceOf("m_snap");
                piece.Close();
                yield return Frames(4);
                Assert.AreEqual(PagePlace.Screen, Item.Place, "the ✕ on the page's own piece: back on the screen");
                Assert.AreEqual(PagePlace.World, MediaSettings.PlaceChoice, "the visitor's choice unchanged");
                Assert.IsTrue(Media.IsOpen, "the page stays");
            }
        }

        [UnityTest]
        public IEnumerator ReduceMotion_TheFlightToTheWallIsInstant()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                ThemeController.SetMotion(MotionLevel.Reduced, false);
                yield return Open("m_snap", PagePlace.World);
                var piece = Layer.PieceOf("m_snap");
                Assert.IsNotNull(piece, "laid");
                yield return Frames(3);
                Assert.IsTrue(piece.IsSnapped, "Reduce motion: on its spot at once, no flight");
            }
        }

        [UnityTest]
        public IEnumerator OnTheFlatWall_TheSamePageLaysOnThePhoto()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return MediaPagePrints.Wall(Session, "normal");
                Assert.IsNotNull(Layer.Flat, "precondition: the flat wall");
                yield return Open("m_snap", PagePlace.World);
                Assert.AreEqual(PagePlace.World, Item.Place, "the flat wall takes it too");
                var piece = Layer.PieceOf("m_snap");
                Assert.IsNotNull(piece, "laid on the photo");
                yield return UntilSnapped(piece);
                Assert.IsTrue(piece.IsSnapped, "on its spot");
                var zoom = Layer.Flat.Zoom;
                yield return new WaitForSecondsRealtime(1f);
                var dock = Item.Panel.Root.worldBound;
                Assert.Less(piece.SeenRect.yMax, dock.yMin, "the spot framed above the dock, the piece clear of it");
                Assert.IsTrue(piece.BarRect.HasValue && !piece.BarInside, "its bar under the piece, not across it");
                Assert.LessOrEqual(piece.BarRect.Value.yMax, dock.yMin + 0.5f, "the bar above the dock");
                Media.Close();
                for (int i = 0; i < 120 && Layer.Flat.Zoom == zoom; i++) yield return null;
                Assert.AreNotEqual(zoom, Layer.Flat.Zoom, "the page gone: the flat wall put back");
            }
        }

        [UnityTest, Explicit("prints: 4 looks (TestEvidence/rounds/U-MD10/prints)")]
        public IEnumerator Prints_4Looks()
        {
            var real = LivingRoom(Procession, SquareFilm);
            AppLaunchHost.UseWallPhoto(true);
            using (new CardTestInput.FixedGameViewSize(390, 844))
                foreach (string pair in MediaPagePrints.Pairs)
                {
                    MediaPagePrints.Leave(Session);
                    MediaPagePrints.Look(pair);
                    yield return Frames(3);
                    yield return MediaPagePrints.Wall(Session, "normal");
                    yield return OpenReal(real, Procession);
                    yield return UntilSnapped(Layer.PieceOf(Procession));
                    yield return new WaitForSecondsRealtime(2.5f);
                    yield return Print("1_snapped_" + pair);
                    Item.ToggleFull();
                    yield return Frames(30);
                    yield return Print("3_full_" + pair);
                    Item.LeaveFull();
                    Item.ToggleSeeThrough();
                    yield return new WaitForSecondsRealtime(1.5f);
                    yield return Print("4_see_through_" + pair);
                    Media.Close();
                    yield return Frames(30);
                    yield return OpenReal(real, SquareFilm);
                    yield return new WaitForSecondsRealtime(2.5f);
                    yield return Print("2_floating_" + pair);
                    Media.Close();
                    yield return Frames(30);
                    if (pair != MediaPagePrints.Pairs[MediaPagePrints.Pairs.Length - 1]) continue;
                    AppLaunchHost.UseWallPhoto(false);
                    MediaPagePrints.Leave(Session);
                    MediaPagePrints.Look(MediaPagePrints.Pairs[0]);
                    WorldStatesDemo.Look(Session, Layer.Place(Place), Place, DemoView.Front);
                    yield return Frames(10);
                    yield return OpenReal(real, Procession);
                    yield return UntilSnapped(Layer.PieceOf(Procession));
                    yield return new WaitForSecondsRealtime(2.5f);
                    yield return Print("5_live_" + MediaPagePrints.Pairs[0]);
                    Media.Close();
                    yield return Frames(30);
                }
        }

        private const string Procession = "m_painting_2", SquareFilm = "m_painting_8";

        // The LivingRoom's own records (their world cells, U-MD10), read from the app's data as the app ships them
        private static List<MediaRecord> LivingRoom(params string[] ids) => ids.Select(id => JsonUtility.FromJson<MediaRecord>(
            System.IO.File.ReadAllText(System.IO.Path.Combine(Application.dataPath, "Apps/LivingRoom/Data/media", id + ".json")))).ToList();

        private IEnumerator OpenReal(List<MediaRecord> records, string item)
        {
            MediaSettings.PlaceChoice = PagePlace.World;
            Media.UseRecords(records);
            Media.Open(new MediaSet(MediaSet.PlacePrefix + Place, records), item, new MediaOrigin("poi:" + Place));
            yield return Frames(6);
            Assert.AreEqual(PagePlace.World, Item.Place, "precondition: " + item + " on the wall");
        }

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
