using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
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
    // Shared set-up for the Select, Filter & Search PlayMode suites: the REAL wall scene (LivingRoomScene --
    // its WallSession, mock camera, EventSystem, zoom rig and SearchUI object with SearchUIHost + SearchUI.uss,
    // the shipped config) is loaded, the tests act the way a visitor or the live Editor push does (real
    // raycast taps, real panel events, FindHost.Of(WallSession).ApplySearchSettings / ApplySearchDemo), and it is unloaded
    // after. Renders of the real Game view (UI included) are saved as TestEvidence/Search/Search_*.png. Wall settings pinned for every
    // test: LOD off, and the card's navigation and container at the framework default (the wall's own kept in ShippedNavigation /
    // ShippedContainer).
    // A "Layout update is struggling" line from the load to the end of the unload fails the test (LayoutStruggleGuard).
    public abstract class SearchSceneFixture
    {
        private const string ScenePath = TestPaths.WallScene;

        protected WallSession Session;
        protected SearchUIHost Host;
        // The POI Detail Card of the same scene (PoiCard object, _3.1)
        protected PoiCardHost Card;
        // The navigation the shipped wall sets (card_settings.navigation, null = the framework default). SetUp pins every fixture to the
        // framework default instead; a test about the wall's own choice pushes this back
        protected CardNavigationSettings ShippedNavigation;
        // The card container the shipped wall sets (open stop, Half's cap, Full Height...), pinned to the framework default the same way
        protected CardContainerSettings ShippedContainer;
        protected Camera Cam;
        private readonly List<string> _unexpectedErrors = new();
        // "Layout update is struggling" fails the test that logged it, from the load to the end of the unload (the collector above stops sooner)
        private readonly LayoutStruggleGuard _layoutGuard = new();
        // The visitor's saved state for THIS test (recent searches, last view, the card's language and mode): fresh before the scene
        // loads -- the card reads it when it first binds -- and never the developer's PlayerPrefs
        private IsolatedVisitorState _visitorState;

        private void CollectUnexpectedErrors(string message, string stack, LogType type)
        {
            if ((type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                && !message.StartsWith("[ARFoundationSupport]"))
                _unexpectedErrors.Add(type + ": " + message);
        }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            LogAssert.ignoreFailingMessages = true;
            _unexpectedErrors.Clear();
            Application.logMessageReceived += CollectUnexpectedErrors;
            _visitorState = new IsolatedVisitorState();
            SelectionEventBus.ResetState();
            _layoutGuard.Begin(ScenePath);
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
            yield return Wait(0.8f);
            _layoutGuard.Phase("the test");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            LogAssert.ignoreFailingMessages = true;
            Application.logMessageReceived -= CollectUnexpectedErrors;
            _layoutGuard.Phase("TearDown, while the scene unloads");
            SelectionEventBus.ResetState();
            ARZoomState.SetZoom(1f, 1f, 4f);
            MarkerHierarchyResolver.ResetToDefaults();
            StatusRamp.ResetToDefaults();

            var wallScene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterSearchSceneTest"));
            if (wallScene.IsValid() && wallScene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(wallScene);
            yield return null;
            _visitorState?.Dispose();
            _visitorState = null;
            _layoutGuard.End();
            CollectionAssert.IsEmpty(_unexpectedErrors, "the wall scene logged errors");
        }

        // The running wall's config (a copy to edit and push, like the Editor's live push does)
        protected WallConfigData ConfigCopy()
        {
            var config = (WallConfigData)typeof(WallSession)
                .GetField("_config", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .GetValue(Session);
            return JsonUtility.FromJson<WallConfigData>(JsonUtility.ToJson(config));
        }

        // How many of a point's blocks wait for its card to be read (Show After Reading): on a test's fresh visitor state nothing was read, so
        // their slots are hidden -- a test that walks every slot of the scroll measures the others
        protected int BlocksWaitingToBeRead(string poiId)
        {
            int waiting = 0;
            foreach (var block in ConfigCopy().pois.First(p => p.id == poiId).card.blocks)
                if (BlockRegistry.Shared.TryGet(block.kind, out var kind) && kind.ShowAfterViewedField != null
                    && new BlockFieldReader(block, null, null).Flag(kind.ShowAfterViewedField))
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
