using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    // Shared set-up for the wall-scene PlayMode suites: the REAL wall scene (LivingRoomScene -- its WallSession, mock camera, EventSystem,
    // zoom rig and SearchUI object with SearchUIHost + SearchUI.uss, the shipped config), acted on the way a visitor or the live Editor push
    // does (real raycast taps, real panel events, FindHost.Of(WallSession).ApplySearchSettings / ApplySearchDemo). Renders of the real Game
    // view (UI included) are saved as TestEvidence/Search/Search_*.png. Wall settings pinned for every test: LOD off, and the card's
    // navigation and container at the framework default (the wall's own kept in ShippedNavigation / ShippedContainer).
    // The scene loads ONCE per fixture and each test ends with a reset (ResetTheWall): the selection through the bus, the running config
    // through the live push's own appliers, the theme, zoom and camera, the card host's handed-over parts, the statics StaticState lists,
    // the objects a test added. The leak guard (SceneLeakGuard) then compares the wall with what it was after the load: a difference fails
    // that test by name. A failed test, a failed reset or a leak reloads the scene before the next test. A fixture whose tests change what no
    // reset gives back loads before every test instead (ReloadsEachTest, with its reason).
    // A "Layout update is struggling" line fails the test that heard it (LayoutStruggleGuard), the load included.
    public abstract class SearchSceneFixture
    {
        private const string ScenePath = TestPaths.WallScene;

        // Why this fixture loads a fresh wall before every test; null = its tests share one wall scene, reset between them
        protected virtual string ReloadsEachTest => null;

        // In the app the card's Peek stop is the Mini (MainScreenHost takes it a few frames after the wall loads, APPU-B4) and the action
        // bar stands at the foot. A fixture about the card's own stops (its peek strip, its drag from Peek) says so: each test gets the
        // card's own Peek and the bar steps aside (no buttons), given back in TearDown; every other fixture sees the app as it ships
        protected virtual bool TheCardsOwnPeek => false;
        private List<ItemRef> _barButtons;

        protected WallSession Session;
        protected SearchUIHost Host;
        // The POI Detail Card of the same scene (PoiCard object, _3.1)
        protected PoiCardHost Card;
        // The navigation the shipped wall sets (card_settings.navigation, null = the framework default). The load pins every fixture to the
        // framework default instead; a test about the wall's own choice pushes this back
        protected CardNavigationSettings ShippedNavigation;
        // The card container the shipped wall sets (open stop, Half's cap, Full Height...), pinned to the framework default the same way
        protected CardContainerSettings ShippedContainer;
        protected Camera Cam;
        private readonly List<string> _unexpectedErrors = new();
        // "Layout update is struggling" fails the test that logged it, from its SetUp to the end of its TearDown
        private readonly LayoutStruggleGuard _layoutGuard = new();
        // The visitor's saved state for THIS test (recent searches, last view, the card's language and mode), never the developer's
        // PlayerPrefs; a shared wall also holds one for its load (what the scene read while it loaded)
        private IsolatedVisitorState _visitorState;
        private IsolatedVisitorState _loadVisitorState;
        // The shared wall: loaded, to be reloaded before the next test, and how it was right after its load
        private bool _loaded;
        private bool _dirty;
        private Loaded _atLoad;

        private bool SharesTheWall => ReloadsEachTest == null;

        // The wall as it stood after its load: what each test's reset gives back
        private sealed class Loaded
        {
            public string ConfigJson;
            public WallConfigData Config;
            public StaticSnapshot Statics;
            public SceneLeakGuard Guard;
            public int Objects;
            public bool ObjectsSettled;
            public string ThemeMode, ThemeStyle, ThemeText;
            public MotionLevel ThemeMotion;
            public bool ThemeReduceCut, ThemeSunBright;
            public Vector3 CameraPlace;
            public Quaternion CameraTurn;
            public HashSet<GameObject> Roots;
            // - what a test may hand the card host or its sheet (its own store, events, clocks, opener): given back as loaded
            public ICardEvents Events;
            public CardServices Services;
            public System.Func<float> HostClock, DragClock, NavClock, LightClock, BarClock, ChromeClock;
            public System.Func<double> LocateClock;
            public IUrlOpener UrlOpener;
            // - the card's owners (a test swaps one for a manual device: no reset gives the app's own back, the wall reloads)
            public object Audio, Video, Preview, ArPlacement;
        }

        private void CollectUnexpectedErrors(string message, string stack, LogType type)
        {
            if ((type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                && !message.StartsWith("[ARFoundationSupport]"))
                _unexpectedErrors.Add(type + ": " + message);
        }

        // Load the wall once for the whole fixture (a fixture that reloads per test loads in SetUp instead)
        [UnityOneTimeSetUp]
        public IEnumerator LoadTheWallOnce()
        {
            if (!SharesTheWall) yield break;
            LogAssert.ignoreFailingMessages = true;
            _loadVisitorState = new IsolatedVisitorState();
            var loadGuard = new LayoutStruggleGuard();
            _unexpectedErrors.Clear();
            Application.logMessageReceived += CollectUnexpectedErrors;
            loadGuard.Begin(ScenePath);
            yield return LoadTheWall();
            Application.logMessageReceived -= CollectUnexpectedErrors;
            loadGuard.End();
            CollectionAssert.IsEmpty(_unexpectedErrors, "the wall scene logged errors while it loaded");
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            LogAssert.ignoreFailingMessages = true;
            _unexpectedErrors.Clear();
            Application.logMessageReceived += CollectUnexpectedErrors;
            _layoutGuard.Begin(ScenePath);
            if (SharesTheWall)
            {
                // - a shared wall reloads only when the last test left it dirty; it read its load's store, the test gets its own after
                if (_dirty || !_loaded)
                {
                    if (_loaded) yield return UnloadTheWall();
                    yield return LoadTheWall();
                }
                _visitorState = new IsolatedVisitorState();
            }
            else
            {
                // - fresh before the scene loads: the card reads it when it first binds
                _visitorState = new IsolatedVisitorState();
                yield return LoadTheWall();
            }
            // - the card's own state follows this test's store on its first use (PoiCardHost builds it from DeviceStateStore.Current)
            Card.State = null;
            if (TheCardsOwnPeek)
            {
                Card.PeekIsTheMini = false;
                _barButtons = AppLaunchHost.Settings.main.buttons;
                AppLaunchHost.Settings.main.buttons = new List<ItemRef>();
                yield return null;
            }
            _layoutGuard.Phase("the test");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            LogAssert.ignoreFailingMessages = true;
            Application.logMessageReceived -= CollectUnexpectedErrors;
            RemoveTheFinger();
            if (_barButtons != null) AppLaunchHost.Settings.main.buttons = _barButtons;
            _barButtons = null;
            List<string> leaks = null;
            if (SharesTheWall && _loaded)
            {
                _layoutGuard.Phase("TearDown, the reset");
                bool failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
                // - dirty until the reset ran through: an exception in it reloads the wall before the next test
                _dirty = true;
                // - the test's store goes first: what the reset makes the card read back is the load's
                _visitorState?.Dispose();
                _visitorState = null;
                yield return ResetTheWall();
                leaks = SceneLeakGuard.Diff(_atLoad.Guard, ReadTheWall());
                _dirty = failed || leaks.Count > 0 || MustReload();
            }
            else
            {
                _layoutGuard.Phase("TearDown, while the scene unloads");
                yield return UnloadTheWall();
                _visitorState?.Dispose();
                _visitorState = null;
            }
            _layoutGuard.End();
            CollectionAssert.IsEmpty(_unexpectedErrors, "the wall scene logged errors");
            if (leaks != null && leaks.Count > 0)
                Assert.Fail(TestContext.CurrentContext.Test.FullName + " left the wall changed after its reset: " + string.Join("; ", leaks));
        }

        // Unload the shared wall after the fixture's last test
        [UnityOneTimeTearDown]
        public IEnumerator UnloadTheWallOnce()
        {
            if (_loaded) yield return UnloadTheWall();
            _loadVisitorState?.Dispose();
            _loadVisitorState = null;
        }

        // The one load: the scene, its stand-ins dropped, the pins set, then wait until the wall is ready
        private IEnumerator LoadTheWall()
        {
            if (ShowsDevTestPlaces) ShowDevTestPlaces();
            SelectionEventBus.ResetState();
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the wall scene by path.");
#endif
            // - the visitor's app never holds the POI Editor's stand-in markers (a build with them is refused), but a
            //   scene saved while the rig was populated does -- the Test Runner saves the open scene before a run.
            //   They sit exactly on the real markers (a tap hit a stand-in with no POI id), so drop them here.
            var editorRig = GameObject.Find("POIEditorRig");
            if (editorRig != null) Object.Destroy(editorRig);
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (mb != null && mb.GetType().FullName == "Immersal.XR.ImmersalSession") mb.enabled = false;
            ARZoomState.SetZoom(1f, 1f, 4f);
            for (int frame = 0; frame < 300; frame++)
            {
                Session = Object.FindFirstObjectByType<WallSession>();
                Host = Object.FindFirstObjectByType<SearchUIHost>();
                Card = Object.FindFirstObjectByType<PoiCardHost>();
                if (Session != null && Session.SpawnedMarkers.Count > 0 && Host != null && Host.Root != null) break;
                yield return null;
            }
            Assert.IsNotNull(Session, "the wall scene has a WallSession");
            Assert.IsNotNull(Host, "the wall scene has the search UI (SearchUI object with a SearchUIHost)");
            Assert.IsNotNull(Host.Root, "precondition: the search UI was built when the wall spawned");
            Assert.IsNotNull(Card, "the wall scene has the POI Detail Card (PoiCard object with a PoiCardHost)");
            Assert.IsNotNull(Card.Sheet, "precondition: the card was built when it bound to the wall");
            Cam = Camera.main;
            // - LOD off: every POI stays visible, so what a test sees is the search's doing alone
            Session.ApplyLodSettings(new LodSettings { enabled = false });
            // - the card's navigation pinned to the FRAMEWORK default: a fixture measures the framework, never the preset the demo wall
            //   happens to ship (_3.2 8.2, step 17b). The wall's own choice is kept in ShippedNavigation for the test that is about it
            var config = ConfigCopy();
            ShippedNavigation = config.card_settings.navigation;
            config.card_settings.navigation = new CardNavigationSettings();
            // - the card's container too (the demo wall opens at Half since _3.3 S4a; the framework at Peek)
            ShippedContainer = config.card_settings.container;
            config.card_settings.container = new CardContainerSettings();
            CardHost.Of(Session).ApplyCardSettings(config);
            yield return UntilTheWallIsReady();
            // - the main screen takes the card's Peek once per card, finding it within a few frames: wait for it, so a test's own Peek
            //   (SetUp) is never taken back mid-test
            for (int frame = 0; frame < 60 && TheCardsOwnPeek && !Card.PeekIsTheMini; frame++) yield return null;
            _loaded = true;
            _dirty = false;
            if (SharesTheWall) TakeTheLoadedWall();
        }

        // The pinned frame the wall keeps for its tests: every marker revealed, the search UI and the card laid out on their panels. Capped
        // at the fixed 0.8 s this replaced (never slower); at the cap it goes on as before and is counted (CardTestInput.CapHits)
        private IEnumerator UntilTheWallIsReady()
        {
            const float Cap = 0.8f;
            const int MinFrames = 5;
            float end = Time.realtimeSinceStartup + Cap;
            for (int frame = 0; ; frame++)
            {
                string waitingFor = WhatTheWallWaitsFor();
                if (frame >= MinFrames && waitingFor == null) yield break;
                if (Time.realtimeSinceStartup >= end)
                {
                    CardTestInput.CountCapHit("SearchSceneFixture's ready wait: " + waitingFor);
                    yield break;
                }
                yield return null;
            }
        }

        // What the wall still waits for, or null when it is ready: a marker still revealing, the search UI not laid out, the card off its panel
        private string WhatTheWallWaitsFor()
        {
            int revealing = Session.SpawnedMarkers.Count(m => m != null && m.GetComponent<MarkerRevealEffect>() is { IsPlaying: true });
            if (revealing > 0) return revealing + " markers revealing";
            if (Host.Root.panel == null || !(Host.Root.layout.height > 0f)) return "the search UI not laid out";
            return Card.Sheet.Layer.panel == null ? "the card off its panel" : null;
        }

        // Remember the wall as it stands after its load: what every reset gives back and the leak guard compares against
        private void TakeTheLoadedWall()
        {
            var sheet = Card.Sheet;
            _atLoad = new Loaded
            {
                Config = ConfigCopy(),
                Statics = StaticSnapshot.Take(),
                ThemeMode = ThemeController.Mode, ThemeStyle = ThemeController.Theme, ThemeText = ThemeController.Text,
                ThemeMotion = ThemeController.Motion, ThemeReduceCut = ThemeController.ReduceCut, ThemeSunBright = ThemeController.SunBright,
                CameraPlace = Cam.transform.position,
                CameraTurn = Cam.transform.rotation,
                Roots = new HashSet<GameObject>(SceneManager.GetSceneByPath(ScenePath).GetRootGameObjects()),
                Objects = SceneLeakGuard.ObjectCount(),
                Events = Card.Events, Services = Card.Services, HostClock = Card.Clock,
                DragClock = sheet.Drag.Clock, NavClock = sheet.Nav.Clock, LightClock = sheet.Stack.Light.Clock, BarClock = sheet.Slots.Bar.Drawing.Clock,
                ChromeClock = sheet.Chrome.Clock, LocateClock = sheet.Locate.Clock, UrlOpener = sheet.UrlOpener,
                Audio = Card.Audio, Video = Card.VideoService, Preview = Card.PreviewService, ArPlacement = Card.ArPlacementService,
            };
            _atLoad.Guard = ReadTheWall();
        }

        private SceneLeakGuard ReadTheWall() => SceneLeakGuard.Read(Session, Card, Host, Cam, ScenePath);

        // Give the wall back as it was after its load (the reset between two tests of a shared wall)
        private IEnumerator ResetTheWall()
        {
            var at = _atLoad;
            var sheet = Card.Sheet;
            // - the open card's header runs on its own clock again (its view is pooled: reachable only while bound)
            if (sheet.Stack.HeaderView != null) sheet.Stack.HeaderView.Clock = () => Time.unscaledTime;
            // - On tap closed; the selection through the bus: the card closes as a visitor's close would
            var onTap = Session.GetComponent<OnTapHost>();
            if (onTap != null) onTap.Close(false);
            SelectionEventBus.Clear();
            // - the visitor's search: no query, no filter (either keeps a result set on the markers)
            Host.SetQuery("");
            Host.Tray.ClearAll();
            // - the running config through the live push's own appliers (only the domains a test moved)
            LiveConfigRestore.To(Session, at.Config);
            // - the theme through its own calls (screens re-marked, listeners told) before the statics are put back
            yield return null;
            RestoreTheTheme();
            // - zoom and camera
            var zoom = Object.FindFirstObjectByType<ARZoomController>();
            if (zoom != null) zoom.ResetToBase();
            ARZoomState.SetZoom(1f, 1f, 4f);
            Cam.transform.SetPositionAndRotation(at.CameraPlace, at.CameraTurn);
            // - the card host's and sheet's handed-over parts
            Card.State = null;
            Card.Events = at.Events;
            Card.Services = at.Services;
            Card.Clock = at.HostClock;
            sheet.Drag.Clock = at.DragClock;
            sheet.Nav.Clock = at.NavClock;
            sheet.Stack.Light.Clock = at.LightClock;
            sheet.Slots.Bar.Drawing.Clock = at.BarClock;
            sheet.Chrome.Clock = at.ChromeClock;
            sheet.Locate.Clock = at.LocateClock;
            sheet.UrlOpener = at.UrlOpener;
            sheet.Layer.parent?.Q("test-still-backdrop")?.RemoveFromHierarchy();
            // - the statics a test set directly (palettes, levels, listeners): back as loaded, then the theme re-marks every screen
            at.Statics.Restore();
            ThemeController.SetMode(ThemeController.Mode);
            // - the objects a test added at the scene's root
            foreach (var root in SceneManager.GetSceneByPath(ScenePath).GetRootGameObjects())
                if (!at.Roots.Contains(root)) Object.Destroy(root);
            // - the card closes and the frame settles (a frame for the camera's field of view, which ARZoomController sets late)
            for (int frame = 0; frame < 60 && sheet.IsOpen; frame++) yield return null;
            yield return null;
            yield return null;
        }

        // The theme's mode, style, text step, motion and bright light back as loaded, through ThemeController's own setters
        private void RestoreTheTheme()
        {
            var at = _atLoad;
            if (ThemeController.Mode != at.ThemeMode) ThemeController.SetMode(at.ThemeMode);
            if (ThemeController.Theme != at.ThemeStyle) ThemeController.SetTheme(at.ThemeStyle);
            if (ThemeController.Text != at.ThemeText) ThemeController.SetText(at.ThemeText);
            if (ThemeController.Motion != at.ThemeMotion || ThemeController.ReduceCut != at.ThemeReduceCut)
                ThemeController.SetMotion(at.ThemeMotion, at.ThemeReduceCut);
            if (ThemeController.SunBright != at.ThemeSunBright) ThemeController.SetSun(at.ThemeSunBright);
        }

        // What no reset gives back in place, so the wall reloads before the next test (never a failure): a card owner swapped for a manual
        // device, or objects that kept growing past the first test's (a lazily built pool is counted once)
        private bool MustReload()
        {
            var at = _atLoad;
            // - the wall holds one set of points: no live push ever hands the markers copies (WallSession.ApplyMarkerSettings writes
            //   into the wall's own by id)
            var configPois = new HashSet<POIData>(Session.Config.pois);
            Assert.IsFalse(FindHost.Of(Session).SearchPois.Any(p => !configPois.Contains(p)),
                TestContext.CurrentContext.Test.FullName + " left the markers on points that are not the wall's own");
            if (!ReferenceEquals(at.Audio, Card.Audio) || !ReferenceEquals(at.Video, Card.VideoService)
                || !ReferenceEquals(at.Preview, Card.PreviewService) || !ReferenceEquals(at.ArPlacement, Card.ArPlacementService))
            {
                CardTestInput.CountReload(TestContext.CurrentContext.Test.FullName + " swapped a card owner for its own device");
                return true;
            }
            int objects = SceneLeakGuard.ObjectCount();
            if (objects <= at.Objects) return false;
            if (!at.ObjectsSettled)
            {
                at.ObjectsSettled = true;
                at.Objects = objects;
                return false;
            }
            CardTestInput.CountReload(TestContext.CurrentContext.Test.FullName + " left " + (objects - at.Objects) + " more objects");
            return true;
        }

        // The leak guard's lines now, without the reset (the guard's own planted test reads it mid-test)
        protected List<string> LeakLinesNow() => SharesTheWall && _atLoad != null ? SceneLeakGuard.Diff(_atLoad.Guard, ReadTheWall()) : new List<string>();

        // A fixture that checks the wall's dev test places (dev_fixture) turns this on: they join the scene's wall only while it runs (the
        // Editor hook hands the wall the developer's own switches plus "Show dev test places" on, and the unload gives the hook back);
        // every other fixture sees the visitor's wall, without them
        protected virtual bool ShowsDevTestPlaces => false;
        private static System.Func<string, JsonObject> _devSwitchesBefore;
        private static bool _devPlacesShown;

        private static void ShowDevTestPlaces()
        {
            if (_devPlacesShown) return;
            _devPlacesShown = true;
            _devSwitchesBefore = AuthoringWallDataSource.DeveloperSwitchesOf;
            var before = _devSwitchesBefore;
            AuthoringWallDataSource.DeveloperSwitchesOf = wall =>
            {
                var own = before?.Invoke(wall) ?? new JsonObject();
                own.Set("dev_places_enabled", new JsonBool(true));
                return own;
            };
        }

        private static void RestoreDevSwitches()
        {
            if (!_devPlacesShown) return;
            AuthoringWallDataSource.DeveloperSwitchesOf = _devSwitchesBefore;
            _devSwitchesBefore = null;
            _devPlacesShown = false;
        }

        // The wall's own unload: the per-test path's TearDown and the fixture's end
        private IEnumerator UnloadTheWall()
        {
            RestoreDevSwitches();
            SelectionEventBus.ResetState();
            ARZoomState.SetZoom(1f, 1f, 4f);
            var wallScene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterSearchSceneTest"));
            if (wallScene.IsValid() && wallScene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(wallScene);
            yield return null;
            _loaded = false;
            _atLoad = null;
        }

        // The running wall's config (a copy to edit and push, like the Editor's live push does)
        protected WallConfigData ConfigCopy() => JsonUtility.FromJson<WallConfigData>(JsonUtility.ToJson(Session.Config));

        // How many of a point's blocks wait for its card to be read (Show After Reading): on a test's fresh visitor state nothing was read, so
        // their slots are hidden -- a test that walks every slot of the scroll measures the others
        protected int BlocksWaitingToBeRead(string poiId)
        {
            int waiting = 0;
            foreach (var block in ConfigCopy().pois.First(p => p.id == poiId).card.blocks)
                if (BlockRegistry.Shared.TryGet(block.kind, out var kind) && kind.ShowAfterViewedField != null
                    && new BlockFieldReader(block, WordAt.Author).Flag(kind.ShowAfterViewedField))
                    waiting++;
            return waiting;
        }

        // Edit the Select, Filter & Search settings and push them live (FindHost.Of(WallSession).ApplySearchSettings)
        protected IEnumerator ApplySearch(System.Action<SelectFilterSearchSettings> edit)
        {
            var copy = ConfigCopy();
            edit(copy.select_filter_search);
            FindHost.Of(Session).ApplySearchSettings(copy);
            yield return null;
        }

        protected static IEnumerator Wait(float seconds)
        {
            float end = Time.time + seconds;
            while (Time.time < end) yield return null;
        }

        protected MarkerView Marker(string id) => Session.SpawnedMarkers.First(m => m != null && m.PoiId == id);

        // The ids whose markers are fully shown / at a given selection alpha
        protected HashSet<string> MarkersAt(float alpha) =>
            new(Session.SpawnedMarkers.Where(m => m != null && Mathf.Abs(m.SelectionAlpha - alpha) < 1e-3f).Select(m => m.PoiId));

        protected HashSet<string> ListIds() => new(Host.List.Rows.Select(r => r.PoiId));

        protected HashSet<string> DotIds() => new(Host.Minimap.Positions.Keys.Where(Host.Minimap.IsDotShown));

        // Press a UI Toolkit button / toggle through the live panel (the submit path a click also ends in)
        protected static void Press(VisualElement element)
        {
            Assert.IsNotNull(element, "the element to press exists");
            Assert.IsNotNull(element.panel, element.name + " is on a live panel");
            using var e = NavigationSubmitEvent.GetPooled();
            e.target = element;
            element.SendEvent(e);
        }

        // A real tap where a finger would: everything under the screen point, topmost first, gets the click
        protected static GameObject TapScreen(Vector2 screenPoint)
        {
            var eventSystem = EventSystem.current;
            Assert.IsNotNull(eventSystem, "the wall scene has an EventSystem (uGUI taps need one)");
            var data = new PointerEventData(eventSystem) { position = screenPoint, button = PointerEventData.InputButton.Left };
            var hits = new List<RaycastResult>();
            eventSystem.RaycastAll(data, hits);
            if (hits.Count == 0) return null;
            data.pointerCurrentRaycast = hits[0];
            data.pointerPress = hits[0].gameObject;
            ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, data, ExecuteEvents.pointerClickHandler);
            return hits[0].gameObject;
        }

        // A real finger: the Input System's touchscreen (background-safe), added on first use and removed by the reset
        private BackgroundSafeInput _fingerInput;
        private Touchscreen _finger;
        private int _touchId = 1;

        // A real touch down and up at `px` (screen pixels, origin bottom left), through the EventSystem's input module as a finger's;
        // then a pause past the double-tap window
        protected IEnumerator Finger(Vector2 px)
        {
            if (_finger == null || !_finger.added)
            {
                _fingerInput ??= new BackgroundSafeInput();
                _finger = BackgroundSafeInput.AddEnabled<Touchscreen>();
            }
            int id = _touchId++;
            InputSystem.QueueStateEvent(_finger, new TouchState { touchId = id, phase = UnityEngine.InputSystem.TouchPhase.Began, position = px, pressure = 1f });
            for (int i = 0; i < 2; i++) yield return null;
            InputSystem.QueueStateEvent(_finger, new TouchState { touchId = id, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = px, pressure = 1f });
            for (int i = 0; i < 3; i++) yield return null;
            yield return new WaitForSecondsRealtime(0.45f);
        }

        private void RemoveTheFinger()
        {
            if (_finger != null && _finger.added) InputSystem.RemoveDevice(_finger);
            _finger = null;
            _fingerInput?.Dispose();
            _fingerInput = null;
        }

        // Where a finger presses `el` of a world-space document: its centre in the document's own space (a world-space panel's
        // coordinates are the document's local ones, centred on its pivot) through the document's transform to the screen
        protected Vector2 ScreenOf(UIDocument doc, VisualElement el)
        {
            var c = el.worldBound.center;
            return Cam.WorldToScreenPoint(doc.transform.TransformPoint(new Vector3(c.x, c.y, 0f)));
        }

        // A finger on `el` of the world-space document `doc`, checked first: the EventSystem reaches `el` there (nothing covers it)
        protected IEnumerator FingerOn(UIDocument doc, VisualElement el)
        {
            Assert.IsNotNull(el?.panel, "a live element of the panel");
            var px = ScreenOf(doc, el);
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = px }, hits);
            var reached = hits.Count > 0 ? hits[0].element : null;
            var under = reached;
            while (under != null && under != el) under = under.parent;
            Assert.AreEqual(el, under, "a finger at " + px + " reaches " + el.name + " (it reached " + (reached?.name ?? (hits.Count > 0 ? HitPath(hits[0].gameObject) : "nothing")) + ")");
            yield return Finger(px);
        }

        // A hit object's name with its parents' (a marker's Symbol names its place's marker)
        private static string HitPath(GameObject go)
        {
            var path = go.name;
            for (var t = go.transform.parent; t != null && path.Length < 120; t = t.parent) path = t.name + "/" + path;
            return path;
        }

        // The wall's On tap (OT-21: a tap on a place's marker opens it; About opens the card)
        protected OnTapHost OnTap => OnTapHost.Of(Session);

        // Whether the place of `m` has a card (On tap then offers About)
        protected bool HasCard(MarkerView m) =>
            Session.Config.pois.Any(p => p != null && p.id == m.PoiId && p.card?.blocks != null && p.card.blocks.Count > 0);

        // The real way to a place's card: its marker tapped opens On tap; a finger on About opens the card
        protected IEnumerator AboutThroughOnTap(MarkerView m)
        {
            Assert.AreEqual(m.PoiId, OnTap.OpenPoiId, "the marker's tap opened its On tap (OT-21)");
            // - its entrance played (OT-39)
            yield return new WaitForSecondsRealtime(0.8f);
            yield return FingerOn(OnTap.Panel.Document, OnTap.View.Button(CardActions.Card));
        }

        // The screen point of a marker's symbol, or null when it is off screen or behind the camera
        protected Vector2? ScreenPointOf(MarkerView marker)
        {
            Vector3 sp = Cam.WorldToScreenPoint(marker.transform.position);
            if (sp.z <= 0f || sp.x < 0f || sp.y < 0f || sp.x > Screen.width || sp.y > Screen.height) return null;
            return new Vector2(sp.x, sp.y);
        }

        // Half the 44 px minimum tap target (UIAccessibility.MeetsMinTapTarget): how far around a tap a finger reaches
        private const float FingerRadiusPx = 22f;

        // Nothing the EventSystem can hit anywhere under a finger at `p`: the point itself and eight points on the finger's rim.
        // Checking one pixel was not enough -- a second tap a few pixels away, or a marker still growing in, landed on a marker's
        // edge and selected it (seen once the run used the phone frame, where the wall's markers sit closer together on screen)
        private static bool IsEmptyAround(Vector2 p)
        {
            if (ScreenUIHit.IsOverAnything(p)) return false;
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                if (ScreenUIHit.IsOverAnything(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * FingerRadiusPx)) return false;
            }
            return true;
        }

        // A finger-sized screen spot (pixels) with nothing the EventSystem can hit under it, above the open card -- and at least
        // `minDistance` pixels from `awayFrom` when one is given
        protected Vector2 EmptyScreenPoint(Vector2? awayFrom = null, float minDistance = 0f)
        {
            var sheet = Card.Sheet;
            float cardTop = Screen.height - sheet.TargetHeight * Screen.height / sheet.Layer.layout.height;
            for (float y = Screen.height * 0.35f; y < cardTop - 10f && y < Screen.height * 0.8f; y += 17f)
                for (float x = Screen.width * 0.1f; x < Screen.width * 0.9f; x += 23f)
                {
                    var p = new Vector2(x, Screen.height - y);
                    if (awayFrom.HasValue && Vector2.Distance(p, awayFrom.Value) < minDistance) continue;
                    if (IsEmptyAround(p)) return p;
                }
            Assert.Fail("precondition: the camera view has an empty spot");
            return default;
        }

        // Save what the Game view shows (3D and UI) under TestEvidence/Search
        protected static IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Search", "Search_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
