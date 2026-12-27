// Shared set-up for the wall-scene PlayMode suites.
// Real LivingRoom scene, framework defaults pinned, visitor state isolated per test.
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
    public abstract class SearchSceneFixture
    {
        private const string ScenePath = TestPaths.WallScene;

        protected virtual string ReloadsEachTest => null;

        protected virtual bool TheCardsOwnPeek => false;
        private List<ItemRef> _barButtons;

        protected WallSession Session;
        protected SearchUIHost Host;
        protected PoiCardHost Card;
        protected CardNavigationSettings ShippedNavigation;
        protected CardContainerSettings ShippedContainer;
        protected Camera Cam;
        private readonly List<string> _unexpectedErrors = new();
        private readonly LayoutStruggleGuard _layoutGuard = new();
        private IsolatedVisitorState _visitorState;
        private IsolatedVisitorState _loadVisitorState;
        private bool _loaded;
        private bool _dirty;
        private Loaded _atLoad;

        private bool SharesTheWall => ReloadsEachTest == null;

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
            public ICardEvents Events;
            public CardServices Services;
            public System.Func<float> HostClock, DragClock, LightClock, BarClock;
            public IUrlOpener UrlOpener;
            public object Audio, Video, Preview, ArPlacement;
        }

        private void CollectUnexpectedErrors(string message, string stack, LogType type)
        {
            if ((type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                && !message.StartsWith("[ARFoundationSupport]"))
                _unexpectedErrors.Add(type + ": " + message);
        }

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
                if (_dirty || !_loaded)
                {
                    if (_loaded) yield return UnloadTheWall();
                    yield return LoadTheWall();
                }
                _visitorState = new IsolatedVisitorState();
            }
            else
            {
                _visitorState = new IsolatedVisitorState();
                yield return LoadTheWall();
            }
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
                _dirty = true;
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

        [UnityOneTimeTearDown]
        public IEnumerator UnloadTheWallOnce()
        {
            if (_loaded) yield return UnloadTheWall();
            _loadVisitorState?.Dispose();
            _loadVisitorState = null;
        }

        private IEnumerator LoadTheWall()
        {
            if (ShowsDevTestPlaces) ShowDevTestPlaces();
            SelectionEventBus.ResetState();
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the wall scene by path.");
#endif
            var editorRig = GameObject.Find("POIEditorRig");
            if (editorRig != null) Object.Destroy(editorRig);
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (mb != null && mb.GetType().FullName == "Immersal.XR.ImmersalSession") mb.enabled = false;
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
            Session.ApplyLodSettings(new LodSettings { enabled = false });
            var config = ConfigCopy();
            ShippedNavigation = config.card_settings.navigation;
            config.card_settings.navigation = new CardNavigationSettings();
            ShippedContainer = config.card_settings.container;
            config.card_settings.container = new CardContainerSettings();
            CardHost.Of(Session).ApplyCardSettings(config);
            yield return UntilTheWallIsReady();
            for (int frame = 0; frame < 60 && TheCardsOwnPeek && !Card.PeekIsTheMini; frame++) yield return null;
            _loaded = true;
            _dirty = false;
            if (SharesTheWall) TakeTheLoadedWall();
        }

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

        private string WhatTheWallWaitsFor()
        {
            int revealing = Session.SpawnedMarkers.Count(m => m != null && m.GetComponent<MarkerRevealEffect>() is { IsPlaying: true });
            if (revealing > 0) return revealing + " markers revealing";
            if (Host.Root.panel == null || !(Host.Root.layout.height > 0f)) return "the search UI not laid out";
            return Card.Sheet.Layer.panel == null ? "the card off its panel" : null;
        }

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
                DragClock = sheet.Drag.Clock, LightClock = sheet.Stack.Light.Clock, BarClock = sheet.Slots.Bar.Drawing.Clock,
                UrlOpener = sheet.UrlOpener,
                Audio = Card.Audio, Video = Card.VideoService, Preview = Card.PreviewService, ArPlacement = Card.ArPlacementService,
            };
            _atLoad.Guard = ReadTheWall();
        }

        private SceneLeakGuard ReadTheWall() => SceneLeakGuard.Read(Session, Card, Host, Cam, ScenePath);

        private IEnumerator ResetTheWall()
        {
            var at = _atLoad;
            var sheet = Card.Sheet;
            if (sheet.Stack.HeaderView != null) sheet.Stack.HeaderView.Clock = () => Time.unscaledTime;
            var onTap = Session.GetComponent<OnTapHost>();
            if (onTap != null) onTap.Close(false);
            SelectionEventBus.Clear();
            Host.SetQuery("");
            Host.Tray.ClearAll();
            LiveConfigRestore.To(Session, at.Config);
            yield return null;
            RestoreTheTheme();
            var flat = WallArSessionHost.Of(Session).FlatView;
            if (flat != null) flat.ZoomTo(1f);
            Cam.transform.SetPositionAndRotation(at.CameraPlace, at.CameraTurn);
            Card.State = null;
            Card.Events = at.Events;
            Card.Services = at.Services;
            Card.Clock = at.HostClock;
            sheet.Drag.Clock = at.DragClock;
            sheet.Stack.Light.Clock = at.LightClock;
            sheet.Slots.Bar.Drawing.Clock = at.BarClock;
            sheet.UrlOpener = at.UrlOpener;
            sheet.Layer.parent?.Q("test-still-backdrop")?.RemoveFromHierarchy();
            at.Statics.Restore();
            ThemeController.SetMode(ThemeController.Mode);
            foreach (var root in SceneManager.GetSceneByPath(ScenePath).GetRootGameObjects())
                if (!at.Roots.Contains(root)) Object.Destroy(root);
            for (int frame = 0; frame < 60 && sheet.IsOpen; frame++) yield return null;
            yield return null;
            yield return null;
        }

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

        private bool MustReload()
        {
            var at = _atLoad;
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

        protected List<string> LeakLinesNow() => SharesTheWall && _atLoad != null ? SceneLeakGuard.Diff(_atLoad.Guard, ReadTheWall()) : new List<string>();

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

        private IEnumerator UnloadTheWall()
        {
            RestoreDevSwitches();
            yield return AppTestScene.Leave(ScenePath, "AfterSearchSceneTest");
            _loaded = false;
            _atLoad = null;
        }

        protected WallConfigData ConfigCopy() => JsonUtility.FromJson<WallConfigData>(JsonUtility.ToJson(Session.Config));

        protected int BlocksWaitingToBeRead(string poiId)
        {
            int waiting = 0;
            foreach (var block in ConfigCopy().pois.First(p => p.id == poiId).card.blocks)
                if (BlockRegistry.Shared.TryGet(block.kind, out var kind) && kind.ShowAfterViewedField != null
                    && new BlockFieldReader(block, WordAt.Author).Flag(kind.ShowAfterViewedField))
                    waiting++;
            return waiting;
        }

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

        protected HashSet<string> MarkersAt(float alpha) =>
            new(Session.SpawnedMarkers.Where(m => m != null && Mathf.Abs(m.SelectionAlpha - alpha) < 1e-3f).Select(m => m.PoiId));

        protected HashSet<string> ListIds() => new(Host.List.Rows.Select(r => r.PoiId));

        protected HashSet<string> DotIds() => new(Host.Minimap.Positions.Keys.Where(Host.Minimap.IsDotShown));

        protected static void Press(VisualElement element)
        {
            Assert.IsNotNull(element, "the element to press exists");
            Assert.IsNotNull(element.panel, element.name + " is on a live panel");
            using var e = NavigationSubmitEvent.GetPooled();
            e.target = element;
            element.SendEvent(e);
        }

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

        private BackgroundSafeInput _fingerInput;
        private Touchscreen _finger;
        private int _touchId = 1;

        protected IEnumerator Finger(Vector2 px) => Finger(px, null);

        protected IEnumerator Finger(Vector2 px, System.Func<IEnumerator> whileDown, Vector2? liftAt = null)
        {
            if (_finger == null || !_finger.added)
            {
                _fingerInput ??= new BackgroundSafeInput();
                _finger = BackgroundSafeInput.AddEnabled<Touchscreen>();
            }
            int id = _touchId++;
            InputSystem.QueueStateEvent(_finger, new TouchState { touchId = id, phase = UnityEngine.InputSystem.TouchPhase.Began, position = px, pressure = 1f });
            for (int i = 0; i < 2; i++) yield return null;
            if (whileDown != null) yield return whileDown();
            if (liftAt is Vector2 to)
            {
                InputSystem.QueueStateEvent(_finger, new TouchState { touchId = id, phase = UnityEngine.InputSystem.TouchPhase.Moved, position = to, pressure = 1f });
                for (int i = 0; i < 2; i++) yield return null;
            }
            InputSystem.QueueStateEvent(_finger, new TouchState { touchId = id, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = liftAt ?? px, pressure = 1f });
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

        protected Vector2 ScreenOf(UIDocument doc, VisualElement el)
        {
            var c = el.worldBound.center;
            return Cam.WorldToScreenPoint(doc.transform.TransformPoint(new Vector3(c.x, c.y, 0f)));
        }

        protected IEnumerator FingerOn(UIDocument doc, VisualElement el)
        {
            Assert.IsNotNull(el?.panel, "a live element of the panel");
            Vector2 px = default;
            var hits = new List<RaycastResult>();
            VisualElement reached = null, under = null;
            float t0 = Time.realtimeSinceStartup;
            Vector2 last = new Vector2(float.NaN, float.NaN);
            int still = 0;
            while (true)
            {
                px = ScreenOf(doc, el);
                hits.Clear();
                EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = px }, hits);
                reached = under = hits.Count > 0 ? hits[0].element : null;
                while (under != null && under != el) under = under.parent;
                still = under == el && UiEffects.Driver.Playing == 0 && (px - last).sqrMagnitude < 4f ? still + 1 : 0;
                last = px;
                if (still >= 3 || Time.realtimeSinceStartup - t0 > 2.5f) break;
                yield return null;
            }
            Assert.AreEqual(el, under, "a finger at " + px + " reaches " + el.name + " (it reached " + (reached?.name ?? (hits.Count > 0 ? HitPath(hits[0].gameObject) : "nothing")) + ")");
            yield return Finger(px);
        }

        private static string HitPath(GameObject go)
        {
            var path = go.name;
            for (var t = go.transform.parent; t != null && path.Length < 120; t = t.parent) path = t.name + "/" + path;
            return path;
        }

        protected OnTapHost OnTap => OnTapHost.Of(Session);

        protected bool HasCard(MarkerView m) =>
            Session.Config.pois.Any(p => p != null && p.id == m.PoiId && p.card?.blocks != null && p.card.blocks.Count > 0);

        protected IEnumerator AboutThroughOnTap(MarkerView m)
        {
            Assert.AreEqual(m.PoiId, OnTap.OpenPoiId, "the marker's tap opened its On tap (OT-21)");
            yield return new WaitForSecondsRealtime(0.8f);
            yield return FingerOn(OnTap.Panel.Document, OnTap.View.Button(CardActions.Card));
        }

        protected Vector2? ScreenPointOf(MarkerView marker)
        {
            Vector3 sp = Cam.WorldToScreenPoint(marker.transform.position);
            if (sp.z <= 0f || sp.x < 0f || sp.y < 0f || sp.x > Screen.width || sp.y > Screen.height) return null;
            return new Vector2(sp.x, sp.y);
        }

        private const float FingerRadiusPx = 22f;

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

        protected static IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Search", "Search_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        protected static IEnumerator RoundPrint(string round, string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("rounds/" + round, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        protected static string PickLook(string style, string mode)
        {
            AppProfileHost.Service?.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
            AppProfileHost.Service?.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        protected static readonly (string Style, string Mode)[] TwoLooks = { ("premium", "light"), ("playful", "dark") };
    }
}
