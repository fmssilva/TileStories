// The lost wall on LivingRoom: fade, question, answers, found, start-up.
// The device's loss is simulated (WallArSessionHost.DeviceStandIn, the mock's lock) until the device spike; a piece is laid by WorldStatesDemo.Lay (1.2.8's ▶).
// Real taps on the question's buttons; the prints walk Start, Before, Lost, Ask, Continued, Found and After over the gallery on the wall, and Found at home, in the 4 looks (U-WC2-8d).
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
        private static string Folder => Directory.CreateDirectory(Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-8d"))).FullName;
        private static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private NullHaptics _haptics;
        private IHaptics _hapticsWas;
        private (MotionLevel level, bool cut) _motionWas;

        private WallArSessionHost Ar => WallArSessionHost.Of(Session);
        private MockLocalizationProvider Mock => Session.GetComponent<MockLocalizationProvider>();
        private OffWallFlow Flow => WorldLayer.Of(Session).OffWall;
        private static ArPopHost Pop => MainScreenHost.Current?.ArPop;
        private MediaGalleryMount Mount => MediaGalleryMount.Current;

        [UnitySetUp]
        public IEnumerator Haptics()
        {
            _hapticsWas = UiCueService.Haptics;
            _motionWas = (ThemeController.Motion, ThemeController.ReduceCut);
            UiCueService.Haptics = _haptics = new NullHaptics();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            UiCueService.Haptics = _hapticsWas;
            AppSettings.Service.Set(ServicesSettings.SoundVibration, true);
            ThemeController.SetMotion(_motionWas.level, _motionWas.cut);
            Ar.DeviceStandIn = null;
            Mock.Device = DeviceTracking.Tracking;
            Mock.LockEveryS = 0.5f;
            Mock.Lock();
            yield return Until(() => Ar.State == ArSessionState.Tracking);
            if (MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
            MediaSettings.PlaceChoice = PagePlaceRule.Default;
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

        private static bool Asking => Pop?.View.Notice != null && Pop.Open && Pop.View.Notice.Words == AppWords.Get("off_wall_line") && Pop.View.Notice.Eyebrow != "";

        private static bool Says(string key) => Pop?.View.Notice != null && Pop.Open && Pop.View.Notice.Words == AppWords.Get(key) && Pop.View.Notice.worldBound.height > 0f;

        private int Buzzes => _haptics.Played.Count;

        private IEnumerable<WorldPiece> Pieces => WorldLayer.Of(Session).Places.SelectMany(g => g.Pieces).Where(p => p != null);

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
        public IEnumerator ARealLoss_NothingFor1s_ThenFades_KeepsThePage_AsksAt2s_ContinueOnScreen_SamePathRow()
        {
            yield return GalleryOnTheWall();
            var rows = AppScreens.Router.List().Select(r => r.Address).ToList();
            var piece = Lay(Place);
            yield return Wait(0.6f);
            var markers = Session.SpawnedMarkers.Where(m => m != null).ToList();
            var life = Session.GetComponent<EffectDirector>();

            float lostAt = Time.realtimeSinceStartup;
            yield return Lose();
            yield return Wait(0.4f);
            Assert.IsFalse(Flow.Faded, "0-1 s: nothing");
            Assert.IsTrue(markers.All(m => m.ContentShown), "0-1 s: the markers stay");
            Assert.IsFalse(piece.Frozen, "0-1 s: the piece as it was");
            if (life != null) StringAssert.Contains("out of view", life.Frame().Suspend, "Wall Life waits from the loss on");
            yield return Until(() => Flow.Faded, 2f);
            Assert.GreaterOrEqual(Time.realtimeSinceStartup - lostAt, (float)WallViewRule.FadeAfterS - 0.1f, "not before 1 s");
            Assert.IsFalse(Ar.ContentShown, "the content channel is off");
            Assert.IsTrue(markers.All(m => !m.ContentShown), "≥ 1 s: markers, names and clusters fade");
            Assert.AreEqual(PlaceState.Lost, WorldLayer.Of(Session).Place(Place).State, "the place: Lost");
            Assert.IsTrue(piece.Frozen, "the active piece freezes on the glass");
            Assert.AreEqual(PagePlace.World, Mount.Place, "the page being read stays");
            Assert.IsFalse(Asking, "under 2 s: no question");

            yield return UntilShown();
            Assert.IsTrue(Asking, "a real loss asks: " + Pop?.View.Notice?.Words);
            Assert.GreaterOrEqual(Time.realtimeSinceStartup - lostAt, WallViewRule.AskAfterS - 0.1f, "not before 2 s");
            Assert.AreEqual(AppWords.Get("off_wall_line"), Pop.View.Notice.Words, "the message is the action");
            Assert.AreEqual("info", Pop.View.Notice.Status, "no green");
            var acts = Pop.View.Notice.Actions.Children().OfType<TsButton>().ToList();
            Assert.AreEqual(2, acts.Count, "two buttons");
            Assert.AreEqual((ArStatusPanelView.ActName(ArStatusRule.ActContinue), TsIcons.Check, AppWords.Get("off_wall_continue"), "tonal"), (acts[0].name, acts[0].Icon, acts[0].Words, acts[0].Kind), "first: Continue as you are, soft");
            Assert.AreEqual((ArStatusPanelView.ActName(ArStatusRule.ActScreen), TsIcons.ToScreen, AppWords.Get("off_wall_screen"), "tonal"), (acts[1].name, acts[1].Icon, acts[1].Words, acts[1].Kind), "then: Continue on screen, soft");
            Assert.Greater(acts[1].worldBound.yMin, acts[0].worldBound.yMax - 1f, "stacked");
            yield return Wait(3f);
            Assert.IsTrue(Asking, "it never closes or jumps by itself");
            Assert.AreEqual(PagePlace.World, Mount.Place, "still on the wall");

            yield return Tap(Button(ArStatusRule.ActScreen));
            Assert.AreEqual(PagePlace.Screen, Mount.Place, "Continue on screen: the same page on the screen");
            CollectionAssert.AreEqual(rows, AppScreens.Router.List().Select(r => r.Address).ToList(), "the same path line, never a new row");
            Assert.IsFalse(Asking, "answered: the question goes");
            Assert.IsTrue(Flow.WasAsked(Place), "remembered for the visit");
            yield return Until(() => Pieces.All(p => p.Returning), 3f);
            Assert.IsTrue(Pieces.All(p => p.Returning), "the pieces go back to the dock");

            yield return Find();
            yield return Lose();
            yield return Wait((float)WallViewRule.AskAfterS + 1f);
            Assert.IsFalse(Asking, "once per place: never again this visit");
        }

        [UnityTest]
        public IEnumerator Back_Closes_ContinueAsYouAre_CornersAndPill_Found_GreenOk4s_PiecesBackWithoutParty_OneBuzz()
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
            yield return Until(() => Says("off_wall_point"), 2f);
            Assert.IsTrue(Says("off_wall_point"), "the pill: Point at the wall to see everything again");
            Assert.IsTrue(Pop.View.Notice.Compact, "a pill");
            Assert.IsNotNull(Pop.Scan, "the scan corners where the wall was");
            Assert.IsTrue(Pop.Scan.Hold, "they wait for the wall");
            Assert.IsNull(Pop.Scan.Q(className: ScanFrameView.DimClass), "corners only: no veil over the page");
            Assert.IsTrue(Pop.Docked, "the pill sits in the system notices' dock");
            Assert.IsTrue(double.IsNaN(WorldLayer.Of(Session).Standing.ArrivedAt), "the figure never shows in place while lost");
            yield return Wait(1f);
            Assert.IsTrue(Pop.Scan.Breathing, "and breathe");
            Assert.IsTrue(piece.Frozen, "the frozen piece stays");

            var scan = Pop.Scan;
            int buzzes = Buzzes;
            yield return Find();
            yield return Until(() => Says("ar_found"), 1f);
            Assert.IsTrue(Says("ar_found"), "Wall found. AR is working again.");
            float foundAt = Time.realtimeSinceStartup;
            Assert.AreEqual("ok", Pop.View.Notice.Status, "green");
            Assert.IsTrue(Pop.Docked, "Found sits in the dock");
            NoOverlapInTheDock();
            var ok = Button(ArStatusRule.ActOk);
            Assert.AreEqual(AppWords.Get("ar_found_ok"), ok.Words.Replace("<u>", "").Replace("</u>", ""), "its OK");
            Assert.IsNull(Pop.View.Notice.Q("ar-close"), "no close: OK closes it");
            Assert.AreEqual(1, Buzzes - buzzes, "one light buzz");
            Assert.AreEqual(HapticKind.Light, _haptics.Played.Last().Kind);
            Assert.IsFalse(scan.Finding, "the corners open");
            Assert.IsTrue(scan.ClassListContains(ScanFrameView.LockClass) || scan.parent == null, "open (700 ms), then gone");
            yield return Wait(OffWallFlow.SettleS + 0.1f);
            Assert.IsFalse(piece.Frozen, "the piece leaves the glass after the settle");
            yield return Wait((float)WorldFlyRule.Seconds(FlyKind.Switch) + 0.4f);
            Assert.IsTrue(piece.IsSnapped && !piece.Floating, "back at its spot");
            Assert.AreEqual(SnapParty.None, piece.Party, "no party");
            Assert.AreEqual(1f, piece.Alpha, 1e-3f);
            Assert.IsTrue(Ar.ContentShown, "the content back");
            Assert.AreNotEqual(PlaceState.Lost, WorldLayer.Of(Session).Place(Place).State, "the place leaves Lost");
            yield return Wait(Mathf.Max(0f, (float)WallViewRule.FoundForS - 0.7f - (Time.realtimeSinceStartup - foundAt)));
            Assert.IsTrue(Says("ar_found"), "still there before 4 s");
            yield return Wait(1.3f);
            Assert.IsFalse(Says("ar_found"), "gone by itself at ~4 s");

            yield return Lose();
            yield return Wait(1.5f);
            yield return Find();
            yield return Until(() => Says("ar_found"), 1f);
            var okNow = Button(ArStatusRule.ActOk);
            var picked = okNow.panel.Pick(okNow.worldBound.center);
            string path = "";
            for (var v = picked; v != null; v = v.parent) path += v.name + "<";
            yield return Tap(okNow);
            Assert.IsFalse(Says("ar_found"), "OK closes it sooner (flow found shown: " + Flow.FoundShown + ", picked " + path + ")");

            yield return Lose();
            yield return Wait(0.5f);
            buzzes = Buzzes;
            yield return Find();
            yield return Wait(0.5f);
            Assert.IsFalse(Says("ar_found"), "a loss under 1 s: no Wall found");
            Assert.AreEqual(buzzes, Buzzes, "and no buzz");

            WorldStatesDemo.Reset(Session);
            string other = Session.SpawnedMarkers.First(m => m != null && m.PoiId != Place).PoiId;
            Lay(other);
            yield return Wait(0.3f);
            yield return Lose();
            yield return UntilShown();
            Assert.AreEqual(other, Flow.Asking, "another place asks its own");
            yield return Tap(Button(ArStatusRule.ActContinue));
            Assert.IsFalse(Asking, "Continue as you are: the question goes");
            Assert.IsTrue(Flow.WasAsked(other), "remembered");
            yield return Find();
            yield return Lose();
            yield return Wait((float)WallViewRule.AskAfterS + 1f);
            Assert.IsFalse(Asking, "never again for it");
        }

        [UnityTest]
        public IEnumerator LayingWhileLost_JoinsLost_AFirstPieceAfterTheFadeToo_FoundRestoresEveryPlace()
        {
            var piece = Lay(Place);
            yield return Until(() => piece.IsSnapped, 3f);
            yield return Lose();
            yield return Until(() => Flow.Faded, 2f);
            var layer = WorldLayer.Of(Session);
            Assert.AreEqual(PlaceState.Lost, layer.Place(Place).State, "precondition: Lost");

            var again = Lay(Place);
            yield return Wait(0.3f);
            Assert.AreEqual(PlaceState.Lost, layer.Place(Place).State, "a piece laid while lost: the place stays Lost");
            Assert.IsTrue(layer.Place(Place).Pieces.All(p => p == null || p.Returning || p.Frozen || p.Alpha < 1f), "and nothing comes back on the lost wall: " + string.Join("; ", layer.Place(Place).Pieces.Where(p => p != null).Select(p => p.name + " frozen=" + p.Frozen + " alpha=" + p.Alpha + " returning=" + p.Returning)));

            string other = Session.SpawnedMarkers.First(m => m != null && m.PoiId != Place).PoiId;
            Lay(other);
            yield return Wait(0.3f);
            Assert.AreEqual(PlaceState.Lost, layer.Place(other).State, "a first piece after the fade joins Lost");

            yield return Find();
            yield return Wait(OffWallFlow.SettleS + (float)WorldFlyRule.Seconds(FlyKind.Switch) + 0.6f);
            Assert.IsTrue(layer.Places.All(g => g == null || g.State != PlaceState.Lost), "Found restores every place, whatever its state");
            Assert.IsTrue(Pieces.All(p => !p.Frozen), "no piece left on the glass");
            yield return Wait(1f);
            Assert.AreNotEqual(PlaceState.Lost, layer.Place(Place).State, "and never falls back to Lost on a found wall");
            Assert.AreNotEqual(PlaceState.Placing, layer.Place(Place).State, "nor sticks in Placing");
        }

        [UnityTest]
        public IEnumerator ANewVisit_AsksAgain()
        {
            var clockWas = AppVisit.Clock;
            AppVisit.Clock ??= new VisitClock();
            var piece = Lay(Place);
            yield return Until(() => piece.IsSnapped, 3f);
            yield return Lose();
            yield return UntilShown();
            yield return Tap(Button(ArStatusRule.ActContinue));
            Assert.IsTrue(Flow.WasAsked(Place), "precondition: asked");
            yield return Find();
            yield return Wait(0.5f);
            yield return Lose();
            yield return Wait((float)WallViewRule.AskAfterS + 1f);
            Assert.IsFalse(Asking, "the same visit: not again");
            yield return Find();
            yield return Wait(0.1f);
            AppVisit.Clock.Welcome();
            yield return Wait(0.6f);
            yield return Lose();
            yield return UntilShown();
            Assert.IsTrue(Asking, "a new visitor: asked again");
            AppVisit.Clock = clockWas;
        }

        [UnityTest]
        public IEnumerator FoundOk_Readable_In4Looks()
        {
            var piece = Lay(Place);
            yield return Until(() => piece.IsSnapped, 3f);
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Wait(0.3f);
                yield return Lose();
                yield return Wait((float)WallViewRule.FadeAfterS + 0.4f);
                yield return Find();
                yield return Until(() => Says("ar_found"), 1f);
                yield return Wait(0.4f);
                var words = Button(ArStatusRule.ActOk).Q(className: "ts-btn__words");
                Color ink = words.resolvedStyle.color, plate = Plate(Pop.View.Notice);
                double ratio = Contrast(ink, plate);
                Debug.Log("[OffWallSceneTests] OK " + theme + " " + mode + ": " + ink + " on " + plate + " = " + ratio.ToString("0.00"));
                Assert.GreaterOrEqual(ratio, 4.5, theme + " " + mode + ": the OK reads on its plate");
                Color said = Pop.View.Notice.Q(className: "ts-message__words").resolvedStyle.color;
                Assert.Less(Mathf.Abs(said.r - ink.r) + Mathf.Abs(said.g - ink.g) + Mathf.Abs(said.b - ink.b), 0.03f, "the OK wears the notice's own ink");
                yield return Tap(Button(ArStatusRule.ActOk));
                yield return Wait(0.3f);
            }
        }

        private static Color Plate(VisualElement notice)
        {
            var volume = notice.hierarchy.Children().OfType<TsVolume>().FirstOrDefault();
            if (volume != null && volume.FaceColour.a > 0f) return new Color(volume.FaceColour.r, volume.FaceColour.g, volume.FaceColour.b, 1f);
            ThemeController.TryResolverFor(notice, out var theme);
            theme.TryColour(SurfaceRule.GlassTint, out var face);
            return new Color(face.r, face.g, face.b, 1f);
        }

        private static double Contrast(Color a, Color b)
        {
            double la = Luminance(a) + 0.05, lb = Luminance(b) + 0.05;
            return la > lb ? la / lb : lb / la;
        }

        private static double Luminance(Color c)
        {
            static double L(float v) => v <= 0.03928 ? v / 12.92 : System.Math.Pow((v + 0.055) / 1.055, 2.4);
            return 0.2126 * L(c.r) + 0.7152 * L(c.g) + 0.0722 * L(c.b);
        }

        private static void NoOverlapInTheDock()
        {
            var dock = Pop.View.Root.parent;
            var shown = dock.Children().Where(e => e.resolvedStyle.display == DisplayStyle.Flex && e.worldBound.height > 0f).ToList();
            for (int i = 0; i < shown.Count; i++)
                for (int j = i + 1; j < shown.Count; j++)
                    Assert.IsFalse(shown[i].worldBound.Overlaps(new Rect(shown[j].worldBound.x, shown[j].worldBound.y + 1f, shown[j].worldBound.width, shown[j].worldBound.height - 2f)), shown[i].name + " and " + shown[j].name + ": stacked, never over each other");
        }

        [UnityTest]
        public IEnumerator Settings_ReducedMotion_CornersStill_VibrationOff_NoBuzz()
        {
            var piece = Lay(Place);
            yield return Until(() => piece.IsSnapped, 3f);
            ThemeController.SetMotion(MotionLevel.Reduced, true);
            AppSettings.Service.Set(ServicesSettings.SoundVibration, false);
            yield return Lose();
            yield return UntilShown();
            yield return Tap(Button(ArStatusRule.ActContinue));
            yield return Wait(1.2f);
            Assert.IsNotNull(Pop.Scan, "the corners show");
            Assert.IsFalse(Pop.Scan.Breathing, "motion.reduce: they do not breathe");
            var scan = Pop.Scan;
            int buzzes = Buzzes;
            yield return Find();
            yield return Until(() => Says("ar_found"), 1f);
            Assert.IsTrue(Says("ar_found"), "the notice still tells it");
            Assert.IsNull(scan.parent, "motion.reduce: the corners just go, no opening");
            Assert.AreEqual(buzzes, Buzzes, "sound.vibration off: no buzz");
        }

        [UnityTest]
        public IEnumerator StartUp_IsNeverALoss_CornersAndTheSearch_NoQuestion_NoFound()
        {
            var piece = Lay(Place);
            yield return Wait(0.5f);
            Ar.Session.Restart();
            Ar.DeviceStandIn = DeviceTracking.None;
            yield return Wait(0.2f);
            Assert.AreEqual(ArSessionState.Localising, Ar.State, "a new session: localising");
            Assert.AreEqual(ArStatusRule.Finding, Pop.StateId, "the AR button: the search");
            Assert.IsNotNull(AppLaunchHost.Host.ScreensLayer.Q<ScanFrameView>(), "the scan corners");
            yield return Wait(4f);
            Assert.IsFalse(Asking, "start-up never asks");
            Assert.IsFalse(Flow.Faded, "nor fades");
            Assert.IsTrue(Ar.ContentShown || Ar.State == ArSessionState.Localising, "the first search is the session's own");
            Assert.IsNotNull(AppLaunchHost.Host.ScreensLayer.Q<ScanFrameView>(), "the corners wait for the first lock");
            yield return Find();
            yield return Wait(0.6f);
            Assert.IsFalse(Says("ar_found"), "the first lock is never Wall found");
            Assert.IsFalse(Flow.FoundShown);
            yield return Wait(1f);
            Assert.IsNull(AppLaunchHost.Host.ScreensLayer.Q<ScanFrameView>(), "the corners open at the first lock and go");
        }

        [Explicit("prints: TestEvidence/rounds/U-WC2-8d/<stage>_<look>.png")]
        [UnityTest]
        public IEnumerator Print_TheWalk_StartLostAskContinuedFoundAfter_AndFoundAtHome_4Looks()
        {
            foreach (var (theme, mode) in Looks)
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
                yield return Wait(0.5f);
                Flow.Forget();
                Ar.Session.Restart();
                Ar.DeviceStandIn = DeviceTracking.None;
                yield return Wait(1.2f);
                yield return Shot("start", theme, mode);
                yield return Find();
                yield return GalleryOnTheWall();
                var cam = Camera.main;
                string near = Session.SpawnedMarkers.Where(m => m != null && m.PoiId != Place && m.gameObject.activeInHierarchy)
                    .OrderBy(m => Vector3.Angle(cam.transform.forward, m.transform.position - cam.transform.position)).First().PoiId;
                Lay(near);
                WorldStatesDemo.StandWell(Session);
                yield return Wait(1.5f);
                yield return Shot("before", theme, mode);
                yield return Lose();
                yield return Until(() => Flow.Faded, 2f);
                yield return Wait(0.5f);
                yield return Shot("lost", theme, mode);
                yield return UntilShown();
                yield return Shot("ask", theme, mode);
                yield return Tap(Button(ArStatusRule.ActContinue));
                yield return Wait(1.2f);
                yield return Shot("continued", theme, mode);
                yield return Find();
                yield return Wait(0.35f);
                yield return Shot("found", theme, mode);
                yield return Wait((float)WallViewRule.FoundForS + 0.5f);
                yield return Shot("after", theme, mode);
                if (MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
                MediaSettings.PlaceChoice = PagePlaceRule.Default;
                AppScreens.Router?.ClosePath();
                WorldStatesDemo.Reset(Session);
                SelectionEventBus.Clear();
                yield return Wait(0.8f);
                yield return Lose();
                yield return Wait(1.5f);
                yield return Find();
                yield return Wait(0.35f);
                yield return Shot("home", theme, mode);
                yield return Wait((float)WallViewRule.FoundForS);
                Flow.Forget();
                Pop?.Reset();
            }
        }

        private static IEnumerator Shot(string stage, string theme, string mode)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(Path.Combine(Folder, stage + "_" + theme + "_" + mode + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
