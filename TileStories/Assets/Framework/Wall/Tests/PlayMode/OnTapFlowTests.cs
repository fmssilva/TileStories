using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // On tap's flows on the REAL LivingRoom scene (flat wall, phone portrait): the marker and the panel's buttons by a real finger (the Input
    // System's touchscreen through the EventSystem: the marker's uGUI click, the world-space document's raycaster for the buttons): the
    // marker opens On tap (not the card) and closes it again; About opens the card; Guide starts the place's tour; Media opens its kinds
    // in place, the chevron closes them, a kind opens the card at its block; Save saves and unsaves, On tap open; off the screen the edge
    // guide takes the panel. Prints: TestEvidence/Wall/OnTapFlow_<step>_<style>.png.
    [Category("Wall")]
    public class OnTapFlowTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private readonly System.Collections.Generic.List<GameObject> _hidden = new();
        // The settings a test handed On tap live, put back after it (the session outlives the test)
        private TileStories.Data.OnTapSettings _settingsBefore;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (Session != null && _settingsBefore != null)
            {
                OnTapHost.Of(Session).Close(false);
                OnTapHost.Of(Session).Use(_settingsBefore);
            }
            _settingsBefore = null;
            if (Session != null)
            {
                GuideTourHost.Of(Session)?.Runner?.Stop();
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            SelectionEventBus.Clear();
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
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

        private IEnumerator TapMarker()
        {
            Vector2 px = Camera.main.WorldToScreenPoint(Marker().transform.position);
            yield return Finger(px);
            yield return Frames(6);
        }

        private IEnumerator Press(string action)
        {
            var b = Host.View.Button(action);
            Assert.IsNotNull(b, "the row holds " + action);
            yield return FingerOn(Host.Panel.Document, b);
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
                var px = ScreenOf(Host.Panel.Document, b);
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
            // - OT-128: its marker in sight, Selected while open
            Assert.IsTrue(Marker().Selected && Host.Marker == Marker(), "the tapped place's marker Selected");
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.AreEqual(1f, Host.View.resolvedStyle.opacity, 0.01f, "entered: fully seen");
            var drawn = Host.Panel.GetComponentsInChildren<Renderer>();
            Assert.IsTrue(drawn.Length > 0 && drawn.All(r => r.sortingOrder == OnTapHost.SortingOrder), "drawn over the other places' markers (OT-67)");
            yield return Print("open_" + style);
            yield return TapMarker();
            Assert.IsNull(Host.OpenPoiId, "a second tap on the marker closes it");
            Assert.IsFalse(Marker().Selected, "OT-128: closed, its marker back to its own look");
            yield return new WaitForSecondsRealtime(1.2f);
            bool Left() => !Object.FindObjectsByType<WallPanelView>(FindObjectsSortMode.None).Any(p => p.AnchorId == Place);
            Assert.IsTrue(Left(), "its panel gone");
            // - U-OT12: it leaves by the style's panel entrance played backward (its role's duration, never a local one): seen leaving,
            //   then gone (closed here straight after the tap's open, the finger's own waits would hide the leave)
            yield return TapMarker();
            yield return new WaitForSecondsRealtime(0.8f);
            Host.Close();
            float t0 = Time.realtimeSinceStartup;
            while (!Left() && Time.realtimeSinceStartup - t0 < 2f) yield return null;
            float leftS = Time.realtimeSinceStartup - t0;
            Debug.Log("[OnTap] " + style + " left in " + leftS.ToString("F2") + " s");
            Assert.IsTrue(Left(), "its panel gone after its leave");
            Assert.Greater(leftS, 0.05f, "seen leaving (the role played), not gone at once");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "and nothing selected");
        }

        // OT-39: the line draws in from the marker as On tap opens; OT-14: a finger on the panel's words (not a button) is About; the eyebrow
        // carries the place's category icon (its marker's)
        [UnityTest]
        public IEnumerator TheLineDrawsIn_TheEyebrowShowsTheCategory_ATapOnThePanel_IsAbout([Values("premium", "playful")] string style)
        {
            yield return Stage(style);
            // - the marker's click without the finger's pauses: the line read at the open itself (a frame may outlast the draw)
            TapScreen(Camera.main.WorldToScreenPoint(Marker().transform.position));
            Assert.AreEqual(Place, Host.OpenPoiId, "precondition: open");
            Assert.AreEqual(0f, Host.Panel.Line.Drawn, "the line starts at the marker, nothing drawn yet");
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.AreEqual(1f, Host.Panel.Line.Drawn, "then whole");
            var icon = Host.View.Q("ontap-category");
            Assert.IsNotNull(icon, "the eyebrow's category icon");
            Assert.AreEqual(Marker().CategoryIcon, icon.resolvedStyle.backgroundImage.sprite, "its marker's own icon");
            Assert.IsTrue(icon is TileStories.Services.TsIcon { Sprite: not null } && icon.ClassListContains(TileStories.Services.TsIcon.SpriteClass), "the kit's icon showing author art (TsIcon Sprite, D-10)");
            Assert.IsFalse(icon.ClassListContains(TileStories.Services.TsIcon.UssClass), "...sized by its place (the eyebrow), not the kit's icon box");
            Assert.AreEqual(icon.layout.width, icon.layout.height, 0.5f, "...a square");
            yield return FingerOn(Host.Panel.Document, Host.View.Q("ontap-title"));
            yield return Frames(6);
            Assert.AreEqual(Place, Card.ShownPoiId, "the panel's tap opened the card (About)");
            Assert.IsNull(Host.OpenPoiId, "On tap gave way to it");
        }

        // A tap on empty space closes On tap (the card's one tap-outside path; nothing selected)
        [UnityTest]
        public IEnumerator ATapOnEmptySpace_ClosesOnTap()
        {
            yield return Open("premium");
            var empty = EmptyScreenPoint(Camera.main.WorldToScreenPoint(Marker().transform.position), 120f);
            yield return Finger(empty);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.IsNull(Host.OpenPoiId, "the empty tap closed it");
            Assert.IsNull(SelectionEventBus.CurrentPoiId, "and opened nothing");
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
            Assert.IsTrue(Host.View.Button("media").Strong, "Media shows Selected");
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
            yield return FingerOn(Host.Panel.Document, Host.View.Kinds.Chevron);
            Assert.IsFalse(Host.View.MediaOpen, "the chevron closed them (OT-66)");
            Assert.IsFalse(Host.View.Button("media").Strong);
            yield return Press("media");
            yield return Frames(6);
            var gallery = Host.View.Kinds.Kinds.FirstOrDefault(k => k.name.Contains("gallery") || k.Label == AppWords.Get("tap_gallery"));
            Assert.IsNotNull(gallery, "the Gallery kind");
            yield return FingerOn(Host.Panel.Document, gallery);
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

        // Marker Config > 2.7 live (the POI Editor's push: LivePlayModeOnTapApplier > OnTapHost.Use): a row edited while On tap is open opens it
        // again on the same place with the edit: a Body cell of Balloon turns Premium's panel into the bunch, a button taken out of the row
        // leaves it; with an entrance after the line (Grow) the float stays hidden until its line has drawn in, then enters (U-OT6 Q3: no frame of the panel before its entrance)
        [UnityTest]
        public IEnumerator ARowEdit_ReachesTheOpenOnTap_AndTheFloatWaitsForItsLine()
        {
            yield return Open("premium");
            Assert.IsFalse(Host.View.Balloon, "precondition: Premium's panel (Fan-out's Card body)");
            _settingsBefore = JsonUtility.FromJson<TileStories.Data.OnTapSettings>(JsonUtility.ToJson(Host.Settings));
            var edit = JsonUtility.FromJson<TileStories.Data.OnTapSettings>(JsonUtility.ToJson(Host.Settings));
            edit.compose.Add(new TileStories.Data.TapComposeCells { part = OnTapComposeRule.Body, cells = { new ScopeCell("theme:premium|mode:light", "balloon") } });
            // - an entrance after the line (Fan-out's own, Fly from the marker, leaves with the line: OnTapComposeRule.EntranceAfterLine)
            edit.compose.Add(new TileStories.Data.TapComposeCells { part = OnTapComposeRule.Entrance, cells = { new ScopeCell("theme:premium|mode:light", "grow") } });
            edit.buttons.RemoveAll(b => b.action == "save");
            Host.Use(edit);
            yield return null;
            yield return null;
            Assert.AreEqual(Place, Host.OpenPoiId, "open again on the same place (the next frame)");
            Assert.IsTrue(Host.View.Balloon, "Compose > Body Balloon: the bunch");
            Assert.IsNull(Host.View.Button("save"), "Save taken out of Buttons: gone from the row");
            Assert.AreEqual(0f, Host.View.style.opacity.value, 0.001f, "hidden while its line draws in");
            yield return null;
            Assert.AreEqual(0f, Host.View.resolvedStyle.opacity, 0.01f, "still hidden the next frame (no flash)");
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(1f, Host.View.resolvedStyle.opacity, 0.01f, "entered once the line reached it");
            yield return Print("live_body_balloon");
        }
    }
}
