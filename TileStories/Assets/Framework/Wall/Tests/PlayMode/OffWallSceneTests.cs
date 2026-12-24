// The lost wall on the real LivingRoom wall: question, answers, settle.
// The device's loss is simulated (WallArSessionHost.DeviceStandIn, the mock's lock) until the device spike; a piece is laid by WorldStatesDemo.Lay (1.2.8's ▶).
// Real taps on the question's buttons; the print puts the question over the gallery on the wall with a laid piece, in the 4 looks.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class OffWallSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private static string Folder => Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-3"))).FullName;
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private WallArSessionHost Ar => WallArSessionHost.Of(Session);
        private MockLocalizationProvider Mock => Session.GetComponent<MockLocalizationProvider>();
        private OffWallFlow Flow => WorldLayer.Of(Session).OffWall;
        private static ArPopHost Pop => MainScreenHost.Current?.ArPop;
        private MediaGalleryMount Mount => MediaGalleryMount.Current;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Ar.DeviceStandIn = null;
            Mock.Device = DeviceTracking.Tracking;
            Mock.LockEveryS = 0.5f;
            Mock.Lock();
            yield return Until(() => Ar.State == ArSessionState.Tracking);
            if (MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
            Mount?.ForgetLast();
            AppScreens.Router?.ClosePath();
            WorldStatesDemo.Reset(Session);
            Flow.Forget();
            Pop?.Reset();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return Wait(0.3f);
        }

        private static IEnumerator Until(System.Func<bool> done, float seconds = 5f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        private static bool Asking => Pop?.View.Notice != null && Pop.Open && Pop.View.Notice.Words == AppWords.Get("off_wall_title");

        private static bool Shown => Asking && Pop.View.Notice.worldBound.height > 0f && !float.IsNaN(Pop.View.Notice.worldBound.height);

        private static IEnumerator UntilShown()
        {
            yield return Until(() => Shown);
            yield return Wait(0.5f);
        }

        private static TsButton Button(string key) => Pop.View.Notice.Actions.Q<TsButton>(ArStatusPanelView.ActName(key));

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e?.panel, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return CardTestInput.Settle(0.3f);
        }

        private WorldPiece Lay(string place)
        {
            var layer = WorldLayer.Of(Session);
            return WorldStatesDemo.Lay(Session, layer.Place(place), place, false);
        }

        private IEnumerator Lose()
        {
            Mock.LockEveryS = 0f;
            Ar.DeviceStandIn = DeviceTracking.None;
            yield return Until(() => Ar.State == ArSessionState.Lost);
            Assert.AreEqual(ArSessionState.Lost, Ar.State, "the simulated loss: Lost");
        }

        private IEnumerator Find()
        {
            Ar.DeviceStandIn = null;
            Mock.Device = DeviceTracking.Tracking;
            Mock.Lock();
            yield return Until(() => Ar.State == ArSessionState.Tracking);
            Assert.AreEqual(ArSessionState.Tracking, Ar.State, "found again");
        }

        private IEnumerator GalleryOnTheWall()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(index, 0, "precondition: the painting's bar has Media");
            for (int i = 0; i < 120 && bar.Drawing.Items[index + bar.Actions.Count].Button.worldBound.height <= 0f; i++) yield return null;
            yield return Tap(bar.Drawing.Items[index + bar.Actions.Count].Button);
            yield return CardTestInput.Settle(0.5f);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
            yield return Tap(Card.Sheet.Flow.Where);
            yield return CardTestInput.Settle(0.6f);
            Assert.AreEqual(PagePlace.World, Mount.Place, "precondition: the gallery on the wall");
        }

        [UnityTest]
        public IEnumerator ARealLoss_AsksOnce_MarkersStay_SeeItOnScreen_PutsTheSamePageOnTheScreen()
        {
            yield return GalleryOnTheWall();
            var rows = AppScreens.Router.List().Select(r => r.Address).ToList();
            var piece = Lay(Place);
            yield return Wait(0.6f);
            var markers = Session.SpawnedMarkers.Where(m => m != null).ToList();

            float lostAt = Time.realtimeSinceStartup;
            yield return Lose();
            yield return Wait(1f);
            Assert.IsFalse(Asking, "under 2 s: no question");
            Assert.AreEqual(PlaceState.Lost, WorldLayer.Of(Session).Place(Place).State, "the place: Lost");
            Assert.IsTrue(piece.Floating, "the piece floats");
            yield return UntilShown();
            Assert.IsTrue(Asking, "a real loss asks: " + Pop?.View.Notice?.Words);
            Assert.GreaterOrEqual(Time.realtimeSinceStartup - lostAt, WallViewRule.AskAfterS - 0.1f, "not before 2 s");
            Assert.IsTrue(markers.All(m => m.ContentShown), "nothing fades: the markers stay");
            Assert.AreEqual(AppWords.Get("off_wall_line"), Pop.View.Notice.Sub);
            var screen = Button(ArStatusRule.ActScreen);
            var go = Button(ArStatusRule.ActContinue);
            Assert.AreEqual((TsIcons.ToScreen, AppWords.Get("off_wall_screen")), (screen.Icon, screen.Words.Replace("<u>", "").Replace("</u>", "")), "See it on screen, its icon");
            Assert.AreEqual(("ar", AppWords.Get("off_wall_continue")), (go.Icon, go.Words.Replace("<u>", "").Replace("</u>", "")), "Continue on the wall, its icon");
            yield return Wait(3f);
            Assert.IsTrue(Asking, "it never closes or jumps by itself");
            Assert.AreEqual(PagePlace.World, Mount.Place, "still on the wall");

            yield return Tap(Button(ArStatusRule.ActScreen));
            Assert.AreEqual(PagePlace.Screen, Mount.Place, "See it on screen: the same page on the screen");
            CollectionAssert.AreEqual(rows, AppScreens.Router.List().Select(r => r.Address).ToList(), "the same path line, never a new row");
            Assert.IsFalse(Asking, "answered: the question goes");
            Assert.IsTrue(Flow.WasAsked(Place), "remembered for the visit");

            yield return Find();
            yield return Lose();
            yield return Wait((float)WallViewRule.AskAfterS + 1f);
            Assert.IsFalse(Asking, "once per place: never again this visit");
        }

        [UnityTest]
        public IEnumerator Back_ClosesTheQuestion_Continue_IsRemembered_Relocalised_FloatsThenSettles()
        {
            var piece = Lay(Place);
            yield return Until(() => piece.IsSnapped, 3f);
            yield return Lose();
            yield return UntilShown();
            Assert.IsTrue(Asking, "precondition: the question");
            Assert.AreEqual("inner", AppScreens.Router.Back(), "‹: the question is the inner step");
            yield return Wait(0.3f);
            Assert.IsFalse(Asking, "‹ closes it");
            Assert.IsTrue(Flow.WasAsked(Place), "‹ counts as answered");
            Assert.AreEqual(ArSessionState.Lost, Ar.State, "and stays on the wall, still lost");

            bool snapped = piece.IsSnapped;
            yield return Find();
            Assert.IsTrue(piece.Floating || piece.Settling, "found: the piece still floats for the settle");
            yield return Wait(OffWallFlow.SettleS + (float)WorldFlyRule.Seconds(FlyKind.Switch) + 0.4f);
            Assert.IsFalse(piece.Floating, "then it settles");
            Assert.AreEqual(snapped, piece.IsSnapped, "snapped again at its spot");
            Assert.AreNotEqual(PlaceState.Lost, WorldLayer.Of(Session).Place(Place).State, "the place leaves Lost");

            WorldStatesDemo.Reset(Session);
            string other = Session.SpawnedMarkers.First(m => m != null && m.PoiId != Place).PoiId;
            Lay(other);
            yield return Wait(0.3f);
            yield return Lose();
            yield return UntilShown();
            Assert.AreEqual(other, Flow.Asking, "another place asks its own");
            yield return Tap(Button(ArStatusRule.ActContinue));
            Assert.IsFalse(Asking, "Continue: the question goes");
            Assert.IsTrue(Flow.WasAsked(other), "Continue is remembered");
            yield return Wait((float)WallViewRule.AskAfterS + 0.5f);
            Assert.IsNull(Pop.Open ? Pop.View.Notice : null, "answered: the lost hint stays quiet too");
            yield return Find();
            yield return Lose();
            yield return Wait((float)WallViewRule.AskAfterS + 1f);
            Assert.IsFalse(Asking, "never again for it");
        }

        [Explicit("print: TestEvidence/rounds/U-WC2-3/question_<look>.png")]
        [UnityTest]
        public IEnumerator Print_TheQuestion_OverTheGalleryOnTheWall_WithALaidPiece_4Looks()
        {
            yield return GalleryOnTheWall();
            var cam = Camera.main;
            string near = Session.SpawnedMarkers.Where(m => m != null && m.PoiId != Place && m.gameObject.activeInHierarchy)
                .OrderBy(m => Vector3.Angle(cam.transform.forward, m.transform.position - cam.transform.position)).First().PoiId;
            var piece = Lay(near);
            yield return Wait(1.2f);
            Assert.IsNotNull(piece, "precondition: a piece laid on the wall");
            yield return Lose();
            yield return UntilShown();
            Assert.IsTrue(Asking, "precondition: the question");
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Wait(0.8f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                try { File.WriteAllBytes(Path.Combine(Folder, "question_" + theme + "_" + mode + ".png"), tex.EncodeToPNG()); }
                finally { Object.Destroy(tex); }
            }
        }
    }
}
