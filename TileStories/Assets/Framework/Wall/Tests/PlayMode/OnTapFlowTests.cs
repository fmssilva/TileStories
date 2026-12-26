// On tap's flows on the real LivingRoom flat wall, by finger
// The Input System's touchscreen through the EventSystem: the marker opens On tap and closes it again;
// About opens the card, Guide starts the place's tour, Media opens its kinds.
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
    [Category("Wall")]
    public class OnTapFlowTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private readonly System.Collections.Generic.List<GameObject> _hidden = new();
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

        private IEnumerator Stage(string style)
        {
            Assert.IsNotNull(OnTapHost.Actions, "precondition: the app composed On tap at boot (AppActions.Boot)");
            ThemeController.SetTheme(style);
            ThemeController.SetMode("light");
            TileStories.Data.AppScreensSettings screens = null;
            var read = Session.Documents.Read(TileStories.AppShell.AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            WallArSessionHost.Of(Session).ShowFlat(true, TileStories.AppShell.AppLaunchHost.Picture(Session, screens));
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(2f);
            yield return Frames(4);
            var flat = WallArSessionHost.Of(Session).FlatView;
            for (int i = 0; i < 4; i++)
            {
                Vector2 px = Camera.main.WorldToScreenPoint(Marker().transform.position);
                flat.Pan(new Vector2(Screen.width * 0.5f, Screen.height * 0.3f) - px);
                yield return Frames(2);
            }
            Vector2 seen = Camera.main.WorldToScreenPoint(Marker().transform.position);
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
            Assert.IsTrue(Marker().Selected && Host.Marker == Marker(), "the tapped place's marker Selected");
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.AreEqual(1f, Host.View.Root.resolvedStyle.opacity, 0.01f, "entered: fully seen");
            var drawn = Host.Panel.GetComponentsInChildren<Renderer>();
            Assert.IsTrue(drawn.Length > 0 && drawn.All(r => r.sortingOrder == OnTapHost.SortingOrder), "drawn over the other places' markers (OT-67)");
            yield return Print("open_" + style);
            yield return TapMarker();
            Assert.IsNull(Host.OpenPoiId, "a second tap on the marker closes it");
            Assert.IsFalse(Marker().Selected, "OT-128: closed, its marker back to its own look");
            yield return new WaitForSecondsRealtime(1.2f);
            bool Left() => !Object.FindObjectsByType<WallPanelView>(FindObjectsSortMode.None).Any(p => p.AnchorId == Place);
            Assert.IsTrue(Left(), "its panel gone");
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

        [UnityTest]
        public IEnumerator TheLineDrawsIn_TheEyebrowShowsTheCategory_ATapOnThePanel_IsAbout([Values("premium", "playful")] string style)
        {
            yield return Stage(style);
            TapScreen(Camera.main.WorldToScreenPoint(Marker().transform.position));
            Assert.AreEqual(Place, Host.OpenPoiId, "precondition: open");
            Assert.AreEqual(0f, Host.Panel.Line.Drawn, "the line starts at the marker, nothing drawn yet");
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.AreEqual(1f, Host.Panel.Line.Drawn, "then whole");
            var icon = Host.View.Root.Q("place-float-category");
            Assert.IsNotNull(icon, "the eyebrow's category icon");
            Assert.AreEqual(Marker().CategoryIcon, icon.resolvedStyle.backgroundImage.sprite, "its marker's own icon");
            Assert.IsTrue(icon is TileStories.Services.TsIcon { Sprite: not null } && icon.ClassListContains(TileStories.Services.TsIcon.SpriteClass), "the kit's icon showing author art (TsIcon Sprite, D-10)");
            Assert.IsFalse(icon.ClassListContains(TileStories.Services.TsIcon.UssClass), "...sized by its place (the eyebrow), not the kit's icon box");
            Assert.AreEqual(icon.layout.width, icon.layout.height, 0.5f, "...a square");
            var title = Host.View.Root.Q("place-float-title");
            var px = ScreenOf(Host.Panel.Document, title);
            var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = px }, hits);
            var owner = style == "premium" ? Host.View.Root.Q("place-float-face") : Host.View.Root.Q("place-float-body");
            var under = hits.Count > 0 ? hits[0].element : null;
            while (under != null && under != owner) under = under.parent;
            Assert.AreEqual(owner, under, "a finger on the title reaches the float's tappable body (" + owner?.name + ")");
            yield return Finger(px);
            yield return Frames(6);
            Assert.AreEqual(Place, Card.ShownPoiId, "the panel's tap opened the card (About)");
            Assert.IsNull(Host.OpenPoiId, "On tap gave way to it");
        }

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

        [UnityTest]
        public IEnumerator ARowEdit_ReachesTheOpenOnTap_AndTheFloatWaitsForItsLine()
        {
            yield return Open("premium");
            Assert.IsFalse(Host.View.Balloon, "precondition: Premium's panel (Fan-out's Card body)");
            _settingsBefore = JsonUtility.FromJson<TileStories.Data.OnTapSettings>(JsonUtility.ToJson(Host.Settings));
            var edit = JsonUtility.FromJson<TileStories.Data.OnTapSettings>(JsonUtility.ToJson(Host.Settings));
            edit.compose.Add(new TileStories.Data.TapComposeCells { part = OnTapComposeRule.Body, cells = { new ScopeCell("theme:premium|mode:light", "balloon") } });
            edit.compose.Add(new TileStories.Data.TapComposeCells { part = OnTapComposeRule.Entrance, cells = { new ScopeCell("theme:premium|mode:light", "grow") } });
            edit.buttons.RemoveAll(b => b.action == "save");
            Host.Use(edit);
            yield return null;
            yield return null;
            Assert.AreEqual(Place, Host.OpenPoiId, "open again on the same place (the next frame)");
            Assert.IsTrue(Host.View.Balloon, "Compose > Body Balloon: the bunch");
            Assert.IsNull(Host.View.Button("save"), "Save taken out of Buttons: gone from the row");
            Assert.IsTrue(Hidden(), "hidden while its line draws in");
            yield return null;
            Assert.IsTrue(Hidden(), "still hidden the next frame (no flash)");
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(1f, Host.View.Root.resolvedStyle.opacity, 0.01f, "entered once the line reached it");
            yield return Print("live_body_balloon");
        }

        private bool Hidden() => Host.View.Root.resolvedStyle.visibility == Visibility.Hidden || Host.View.Root.resolvedStyle.opacity < 0.01f;
    }
}
