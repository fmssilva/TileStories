using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TileStories.Tests
{
    // On tap's flows on the REAL LivingRoom scene (flat wall, phone portrait): the marker by a real finger (the Input System's touchscreen,
    // the marker's uGUI click), the panel's buttons by a tap its own panel dispatches where the screen's ray reaches it (PanelTap): the
    // marker opens On tap (not the card) and closes it again; About opens the card; Guide starts the place's tour; Media opens its kinds
    // in place, the chevron closes them, a kind opens the card at its block; Save saves and unsaves, On tap open; off the screen the edge
    // guide takes the panel. Prints: TestEvidence/Wall/OnTapFlow_<step>_<style>.png.
    [Category("Wall")]
    public class OnTapFlowTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private Touchscreen _screen;
        private BackgroundSafeInput _input;
        private int _touch = 1;
        private readonly System.Collections.Generic.List<GameObject> _hidden = new();

        [SetUp]
        public void AddFinger()
        {
            _input = new BackgroundSafeInput();
            _screen = BackgroundSafeInput.AddEnabled<Touchscreen>();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (Session != null)
            {
                var host = Session.GetComponent<OnTapHost>();
                if (host != null) host.Close(false);
                GuideTourHost.Of(Session)?.Runner?.Stop();
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            SelectionEventBus.Clear();
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            if (_screen != null && _screen.added) InputSystem.RemoveDevice(_screen);
            _input?.Dispose();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return null;
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Wall", "OnTapFlow_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        // The flat wall, the place in the screen's lower middle, the look `style`
        private IEnumerator Stage(string style)
        {
            Assert.IsNotNull(OnTapHost.Actions, "precondition: the app composed On tap at boot (AppActions.Boot)");
            ThemeController.SetTheme(style);
            ThemeController.SetMode("light");
            TileStories.Data.AppScreensSettings screens = null;
            var read = Session.Documents.Read(TileStories.AppShell.AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, TileStories.AppShell.AppLaunchHost.Picture(Session, screens));
            ARZoomState.SetZoom(2f, 1f, 12f);
            yield return Frames(4);
            // - the flat wall panned (as a finger would) until the place sits in the screen's lower middle (the float opens above it)
            var flat = WallArSessionHost.Of(Session).FlatView;
            for (int i = 0; i < 4; i++)
            {
                Vector2 px = Camera.main.WorldToScreenPoint(Marker().transform.position);
                flat.Pan(new Vector2(Screen.width * 0.5f, Screen.height * 0.3f) - px);
                yield return Frames(2);
            }
            Vector2 seen = Camera.main.WorldToScreenPoint(Marker().transform.position);
            // - the demo wall's category variants of the place stand on its very spot (dev fixtures): out of the finger's way
            foreach (var m in Session.SpawnedMarkers)
                if (m != null && m.PoiId != Place && m.gameObject.activeSelf && Vector2.Distance(Camera.main.WorldToScreenPoint(m.transform.position), seen) < 30f)
                {
                    _hidden.Add(m.gameObject);
                    m.gameObject.SetActive(false);
                }
            Assert.IsTrue(seen.x > 4 && seen.x < Screen.width - 4 && seen.y > 30 && seen.y < Screen.height - 30, "precondition: the place on the screen: " + seen);
        }

        private MarkerView Marker() => Session.SpawnedMarkers.First(m => m != null && m.PoiId == Place);
        private OnTapHost Host => OnTapHost.Of(Session);

        // A real finger: down and up at `px` (screen pixels, origin bottom left); then a pause past the double-tap window
        private IEnumerator Touch(Vector2 px)
        {
            int id = _touch++;
            InputSystem.QueueStateEvent(_screen, new TouchState { touchId = id, phase = TouchPhase.Began, position = px, pressure = 1f });
            yield return Frames(2);
            InputSystem.QueueStateEvent(_screen, new TouchState { touchId = id, phase = TouchPhase.Ended, position = px, pressure = 1f });
            yield return Frames(3);
            yield return new WaitForSecondsRealtime(0.45f);
        }

        private IEnumerator TapMarker()
        {
            Vector2 px = Camera.main.WorldToScreenPoint(Marker().transform.position);
            yield return Touch(px);
            yield return Frames(6);
        }

        // Where `el` of the open panel is on the screen (pixels, origin bottom left): its place in the document's root, across the box its
        // renderer draws (the panel faces the camera, turned at most a few degrees)
        private Vector2 ScreenOf(VisualElement el)
        {
            var rb = Host.Panel.Document.rootVisualElement.worldBound;
            var c = el.worldBound.center;
            var b = Host.Panel.GetComponentInChildren<Renderer>().bounds;
            var cam = Camera.main;
            Vector2 lo = cam.WorldToScreenPoint(b.min), hi = cam.WorldToScreenPoint(b.max);
            float fx = (c.x - rb.xMin) / rb.width, fy = (c.y - rb.yMin) / rb.height;
            return new Vector2(Mathf.Lerp(Mathf.Min(lo.x, hi.x), Mathf.Max(lo.x, hi.x), fx), Mathf.Lerp(Mathf.Max(lo.y, hi.y), Mathf.Min(lo.y, hi.y), fy));
        }

        private IEnumerator Press(string action)
        {
            var b = Host.View.Button(action);
            Assert.IsNotNull(b, "the row holds " + action);
            yield return PanelTap(b);
        }

        // A press on a button of the open panel: the panel picks it at its own place (nothing covers it), then it is submitted (its click,
        // as a finger's would end). A finger on the screen reaches the world-space panel's raycast (OnTapHost.Reach) but its click does not
        // arrive in the Editor (neither IMGUI nor Input System pointer events): the open device-input item of the U-OT5 report
        private IEnumerator PanelTap(VisualElement el)
        {
            Assert.IsNotNull(el?.panel, "a live element of the panel");
            var picked = el.panel.Pick(el.worldBound.center);
            while (picked != null && picked != el) picked = picked.parent;
            Assert.AreEqual(el, picked, "the panel picks " + el.name + " (nothing over it)");
            using (var e = NavigationSubmitEvent.GetPooled())
            {
                e.target = el;
                el.SendEvent(e);
            }
            yield return Frames(4);
        }

        private IEnumerator Open(string style)
        {
            yield return Stage(style);
            yield return TapMarker();
            Assert.AreEqual(Place, Host.OpenPoiId, "the marker's tap opened On tap");
            yield return new WaitForSecondsRealtime(0.8f);
            // - the presses' precondition: the row's buttons on the screen, clear of its edges
            foreach (var b in Host.View.Buttons)
            {
                var px = ScreenOf(b);
                Assert.IsTrue(px.x > 10 && px.x < Screen.width - 10 && px.y > 10 && px.y < Screen.height - 10, "precondition: " + b.name + " on the screen at " + px);
            }
        }

        [UnityTest]
        public IEnumerator TheMarker_OpensOnTapNotTheCard_EnteringFromItsAnchor_AndATapAgainCloses([Values("premium", "playful")] string style)
        {
            yield return Stage(style);
            yield return TapMarker();
            Assert.AreEqual(Place, Host.OpenPoiId, "On tap opened on the tapped place");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "the card stays closed (About opens it)");
            Assert.AreEqual("guide,card,media,save", string.Join(",", Host.Row.Buttons.Select(b => b.Action)), "the row OT-11 over the app's registry");
            Assert.AreEqual(4, Host.View.Kinds.Kinds.Count, "Media's four kinds (the place's card holds each block)");
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.AreEqual(1f, Host.View.resolvedStyle.opacity, 0.01f, "entered: fully seen");
            var drawn = Host.Panel.GetComponentsInChildren<Renderer>();
            Assert.IsTrue(drawn.Length > 0 && drawn.All(r => r.sortingOrder == OnTapHost.SortingOrder), "drawn over the other places' markers (OT-67)");
            yield return Print("open_" + style);
            yield return TapMarker();
            Assert.IsNull(Host.OpenPoiId, "a second tap on the marker closes it");
            yield return new WaitForSecondsRealtime(OnTapHost.LeaveS + 0.2f);
            Assert.IsFalse(Object.FindObjectsByType<WallPanelView>(FindObjectsSortMode.None).Any(p => p.AnchorId == Place), "its panel gone");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "and nothing selected");
        }

        [UnityTest]
        public IEnumerator About_OpensTheCard_AndOnTapGivesWay()
        {
            yield return Open("premium");
            yield return Press("card");
            yield return Frames(6);
            Assert.AreEqual(Place, SelectionEventBus.CurrentPoiId, "About selected the place");
            Assert.AreEqual(Place, Card.ShownPoiId, "the card shows it");
            Assert.IsNull(Host.OpenPoiId, "On tap closed for the card");
            yield return Print("about_premium");
        }

        [UnityTest]
        public IEnumerator Guide_StartsThePlacesTour_AndOnTapCloses()
        {
            yield return Open("premium");
            yield return Press("guide");
            yield return Frames(4);
            Assert.AreEqual(Place, GuideTourHost.Of(Session).Place?.id, "the guide tells this place's tour");
            Assert.IsNull(Host.OpenPoiId, "On tap closed for the tour");
        }

        [UnityTest]
        public IEnumerator Media_OpensItsKindsInPlace_TheChevronCloses_AKindOpensTheCardAtItsBlock([Values("premium", "playful")] string style)
        {
            yield return Open(style);
            yield return Press("media");
            yield return Frames(6);
            Assert.IsTrue(Host.View.MediaOpen, "Media opened its kinds");
            Assert.IsTrue(Host.View.Button("media").Open, "Media shows Selected");
            Assert.AreEqual(Place, Host.OpenPoiId, "in the same On tap (OT-15)");
            // - the kinds past the row's line slide; the mist at its far edge says so (OT-47)
            var k = Host.View.Kinds;
            float line = k.Slide.contentViewport.layout.width, all = k.Q(className: SubRowView.Block + "__subs").layout.width;
            Debug.Log("[OnTap] kinds " + style + ": line " + line + " kinds " + all + " over " + k.Over + " end " + k.AtEnd);
            if (style == "premium")
            {
                Assert.Greater(all, line, "precondition: Media's four kinds pass the panel's line");
                Assert.IsTrue(k.Over && !k.AtEnd, "the row is over its line, at its start");
                Assert.AreEqual(DisplayStyle.Flex, k.Mist.resolvedStyle.display, "the mist shows at the far edge");
                Assert.AreEqual(1f, k.Mist.resolvedStyle.opacity, 0.01f);
            }
            yield return Print("media_" + style);
            yield return PanelTap(Host.View.Kinds.Chevron);
            Assert.IsFalse(Host.View.MediaOpen, "the chevron closed them (OT-66)");
            Assert.IsFalse(Host.View.Button("media").Open);
            yield return Press("media");
            yield return Frames(6);
            var gallery = Host.View.Kinds.Kinds.FirstOrDefault(k => k.name.Contains("gallery") || k.Label == AppWords.Get("tap_gallery"));
            Assert.IsNotNull(gallery, "the Gallery kind");
            yield return PanelTap(gallery);
            yield return Frames(10);
            Assert.AreEqual(Place, Card.ShownPoiId, "Gallery opened the place's card (at its gallery block)");
            Assert.IsNull(Host.OpenPoiId, "On tap closed for it");
        }

        [UnityTest]
        public IEnumerator Save_SavesAndUnsaves_OnTapStaysOpen([Values("premium", "playful")] string style)
        {
            yield return Open(style);
            Assert.IsFalse(Host.View.Saved, "precondition: a fresh visitor saved nothing");
            yield return Press("save");
            Assert.IsTrue(Host.View.Saved, "saved: the heart full");
            Assert.IsTrue(TileStories.AppShell.AppShellActions.IsSaved(Place), "in My list");
            Assert.AreEqual(Place, Host.OpenPoiId, "Save keeps On tap open");
            yield return Print("saved_" + style);
            yield return Press("save");
            Assert.IsFalse(Host.View.Saved);
            Assert.IsFalse(TileStories.AppShell.AppShellActions.IsSaved(Place), "out of My list");
        }

        [UnityTest]
        public IEnumerator OffTheScreen_TheEdgeGuideTakesTheOpenPanel()
        {
            yield return Open("premium");
            // - the wall panned (a finger dragging left) until the place leaves by the screen's left edge
            var flat = WallArSessionHost.Of(Session).FlatView;
            for (int i = 0; i < 40 && Host.Panel.Guide?.Stage == EdgeStage.InView; i++)
            {
                flat.Pan(new Vector2(-40f, 0f));
                yield return Frames(2);
            }
            Assert.IsNotNull(Host.Panel.Guide, "the panel guides");
            Assert.AreNotEqual(EdgeStage.InView, Host.Panel.Guide.Stage, "off the screen: the edge guide's stage");
            Assert.AreEqual(Place, Host.OpenPoiId, "On tap stays open, guided to its place");
            yield return Print("edge_premium");
        }
    }
}
