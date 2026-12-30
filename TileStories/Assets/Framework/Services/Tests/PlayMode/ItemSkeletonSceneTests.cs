// The item page skeleton (TsItemPage, U-KIT-ITEM) on its demo page.
// The divider: the item whole above a block minimum, the magnets on release, a flick, the hide line and ⌃, instant under Reduce motion; full view a
// state (not on the path, ‹ leaves it first, the panel and scroll back); the state after a link and back; the play list, the points, the world door (U-MD10).
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class ItemSkeletonSceneTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;
        private MotionLevel _motionBefore;
        private bool _cutBefore;
        private float _clock;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _motionBefore = ThemeController.Motion;
            _cutBefore = ThemeController.ReduceCut;
            ThemeController.SetMotion(MotionLevel.Follow, false);
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            for (int i = 0; i < 60 && _harness == null; i++)
            {
                _harness = Object.FindFirstObjectByType<ComponentGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds ComponentGalleryHarness");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            ComponentGalleryItemPage.Moment = ComponentGalleryItemPage.Rest;
            ThemeController.SetMotion(_motionBefore, _cutBefore);
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterItemSkeletonTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private IEnumerator Show(string moment, int look = 0)
        {
            ComponentGalleryItemPage.Moment = moment;
            _harness.Show(ComponentGalleryHarness.Page.DemoItem, look);
            for (int f = 0; f < 8; f++) yield return null;
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.IsNotNull(ComponentGalleryItemPage.Shown, "precondition: the demo built its item page");
        }

        private static float Pt(string token) => DockHeightRule.ToPt(KitTheme.Number(token));

        private IEnumerator Drag(TsItemPage item, float by, float seconds)
        {
            var drag = item.Panel.Motion.Drag;
            drag.Clock = () => _clock;
            _clock = 10f;
            drag.Begin(500f);
            for (int i = 1; i <= 4; i++)
            {
                _clock += seconds / 4f;
                drag.To(500f - by * i / 4f);
            }
            drag.End();
            yield return new WaitForSecondsRealtime(0.5f);
        }

        [UnityTest]
        public IEnumerator AtRest_TheItemShowsWhole_ThePanelUnder_AndTheBlockNeverUnderItsMinimum()
        {
            yield return Show(ComponentGalleryItemPage.Rest);
            var item = ComponentGalleryItemPage.Shown;
            Assert.AreEqual(ItemSplitRule.Rest, item.State.Mode, "a new item opens at rest");
            Assert.Greater(item.Room.Available, 0f, "precondition: the room was measured");
            Assert.AreEqual(item.Room.RestPanel, item.PanelHeight, 1f, "the panel stands under the item's natural base");
            Assert.GreaterOrEqual(item.Room.Available - item.Room.MaxPanel, Pt(TsItemPage.BlockMinToken) - 0.5f, "the block keeps its minimum (a token)");
            var frame = item.Stage.Q("demo-picture");
            Assert.GreaterOrEqual(item.Stage.layout.height + 0.5f, frame.layout.height, "the item fits whole in its stage");
            Assert.IsFalse(item.View.Root.ClassListContains(TsItemPage.HiddenClass));
        }

        [UnityTest]
        public IEnumerator TheDivider_StaysWhereLetGo_TakesItsMagnets_AFlickUpIsMax_UnderTheHideLineItHides_AndUpBringsItBack()
        {
            yield return Show(ComponentGalleryItemPage.Rest);
            var item = ComponentGalleryItemPage.Shown;
            float rest = item.Room.RestPanel, magnet = Pt(TsItemPage.MagnetToken);
            Assert.Greater(item.Room.MaxPanel - rest, magnet * 2f, "precondition: room above the rest to drag in (" + (item.Room.MaxPanel - rest) + " pt)");

            yield return Drag(item, magnet * 1.5f, 1.5f);
            Assert.AreEqual(ItemSplitRule.Free, item.State.Mode, "let go away from a magnet: it stays");
            Assert.AreEqual(rest + magnet * 1.5f, item.PanelHeight, 2f, "where it was let go");

            yield return Drag(item, -magnet * 1.6f, 1.5f);
            Assert.AreEqual(ItemSplitRule.Rest, item.State.Mode, "near the item's natural base: the magnet takes it");
            Assert.AreEqual(rest, item.PanelHeight, 1f);

            yield return Drag(item, 80f, 0.04f);
            Assert.AreEqual(ItemSplitRule.Max, item.State.Mode, "a flick up: the highest");
            Assert.AreEqual(item.Room.MaxPanel, item.PanelHeight, 1f);

            yield return Drag(item, -(item.Room.MaxPanel - Pt(TsItemPage.HideToken) * 0.5f), 2f);
            Assert.AreEqual(ItemSplitRule.Hidden, item.State.Mode, "under the hide line: hidden");
            Assert.IsTrue(item.View.Root.ClassListContains(TsItemPage.HiddenClass), "only the \u2303 stays");
            Assert.AreEqual(DisplayStyle.Flex, item.PanelUp.resolvedStyle.display, "the \u2303 shows");

            item.ShowPanel();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(ItemSplitRule.Max, item.State.Mode, "\u2303 brings it back where it was");

            yield return Drag(item, -80f, 0.04f);
            Assert.AreEqual(ItemSplitRule.Hidden, item.State.Mode, "a flick down hides it");
        }

        [UnityTest]
        public IEnumerator UnderReduceMotion_TheMagnetsAreInstant()
        {
            yield return Show(ComponentGalleryItemPage.Rest);
            var item = ComponentGalleryItemPage.Shown;
            float rest = item.Room.RestPanel, magnet = Pt(TsItemPage.MagnetToken);
            yield return Drag(item, magnet * 2f, 1.5f);
            item.View.Root.AddToClassList(UiMotion.ReducedClass);
            yield return null;
            var drag = item.Panel.Motion.Drag;
            _clock = 20f;
            drag.Begin(500f);
            _clock += 1.5f;
            drag.To(500f + magnet * 1.6f);
            drag.End();
            Assert.AreEqual(ItemSplitRule.Rest, item.State.Mode);
            Assert.AreEqual(rest, item.PanelHeight, 1f, "at the magnet at once");
            Assert.IsFalse(item.Panel.Root.ClassListContains(TsItemPanel.SettlingClass), "no glide: instant");
            drag.Begin(500f);
            _clock += 1.5f;
            drag.To(500f + rest);
            drag.End();
            Assert.AreEqual(ItemSplitRule.Hidden, item.State.Mode);
            Assert.IsTrue(item.View.Root.ClassListContains(TsItemPage.HiddenClass), "hidden at once, no wait for a glide");
        }

        [UnityTest]
        public IEnumerator FullView_IsAState_CommandsGoAfterTheirSeconds_ATouchBringsThem_BackLeavesItFirst_ThePanelAndScrollComeBack()
        {
            yield return Show(ComponentGalleryItemPage.Rest);
            var item = ComponentGalleryItemPage.Shown;
            yield return Drag(item, Pt(TsItemPage.MagnetToken) * 2f, 1.5f);
            item.Panel.Scroll.scrollOffset = new Vector2(0f, 40f);
            yield return null;
            string mode = item.State.Mode, address = item.Path.Address;
            float cm = item.State.PanelCm, scroll = item.State.Scroll;

            item.ToggleFull();
            yield return null;
            Assert.IsTrue(item.IsFull && item.View.Root.ClassListContains(TsItemPage.FullClass), "full view");
            Assert.AreEqual(address, item.Path.Address, "full is no page on the path");
            Assert.IsFalse(item.Bare, "the commands show first");
            yield return new WaitForSecondsRealtime(0.2f);
            var picture = item.Stage.Q("demo-picture").worldBound;
            Assert.AreEqual(item.View.Page.worldBound.height, picture.height, 1f, "the item fills the page to its foot (md-23)");
            Assert.AreEqual(item.View.Page.worldBound.yMin, picture.yMin, 1f, "and runs under the head");
            yield return new WaitForSecondsRealtime(ItemFullRule.DefaultControlsS + 0.2f);
            Assert.IsTrue(item.Bare && item.View.Root.ClassListContains(TsItemPage.BareClass), "after their seconds only \u2303 stays");
            Assert.AreEqual(DisplayStyle.Flex, item.FullUp.resolvedStyle.display, "\u2303 shows");
            item.Touched();
            Assert.IsFalse(item.Bare, "a touch brings them back");

            item.Path.Back();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.IsFalse(item.IsFull, "\u2039 / back leaves full view first");
            Assert.IsTrue(item.View.IsOpen, "and the page stays");
            Assert.AreEqual((mode, cm), (item.State.Mode, item.State.PanelCm), "the panel's height as before");
            Assert.AreEqual(scroll, item.State.Scroll, 1f, "its scroll as before");
        }

        [UnityTest]
        public IEnumerator BackFromALink_ThePageComesBackAsLeft_FullWithItsCommandsAgain()
        {
            yield return Show(ComponentGalleryItemPage.Rest);
            var item = ComponentGalleryItemPage.Shown;
            yield return Drag(item, Pt(TsItemPage.MagnetToken) * 1.5f, 1.5f);
            Assert.AreEqual(ItemSplitRule.Free, item.State.Mode, "precondition: let go between the magnets");
            float cm = item.State.PanelCm;
            item.Panel.Scroll.scrollOffset = new Vector2(0f, 40f);
            yield return null;
            float scroll = item.State.Scroll;
            Assert.Greater(scroll, 0f, "precondition: the panel scrolled");
            item.ToggleFull();
            yield return new WaitForSecondsRealtime(ItemFullRule.DefaultControlsS + 0.4f);
            Assert.IsTrue(item.Bare, "precondition: the commands had gone");
            var kept = item.State.Copy();

            var view = item.View;
            view.Clear("demo/other");
            var other = ComponentGalleryItemPage.Fill(view, new ItemPageState(), null);
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreEqual(ItemSplitRule.Rest, other.State.Mode, "a new item opens at rest");

            view.Clear("demo/item");
            var back = ComponentGalleryItemPage.Fill(view, kept, null);
            yield return null;
            Assert.IsTrue(back.IsFull, "back from a link opened in full view: full view");
            Assert.IsFalse(back.Bare, "its commands shown again");
            back.LeaveFull();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual((ItemSplitRule.Free, cm), (back.State.Mode, back.State.PanelCm), "the panel height kept for this item");
            Assert.AreEqual(scroll, back.State.Scroll, 1f, "its scroll as left");
            Assert.AreEqual(scroll, back.Panel.Scroll.scrollOffset.y, 1f, "and shown there");
        }

        [UnityTest]
        public IEnumerator AHiddenPanel_StaysHiddenAcrossItems()
        {
            yield return Show(ComponentGalleryItemPage.Hidden);
            var item = ComponentGalleryItemPage.Shown;
            Assert.IsTrue(item.PanelHidden, "precondition: hidden");
            var view = item.View;
            view.Clear("demo/next");
            var next = new TsItemPage(view, new ItemPageState(), item);
            Assert.IsTrue(next.PanelHidden, "the next item opens hidden too");
            yield return null;
        }

        [UnityTest]
        public IEnumerator Animate_ScrollsToTheList_PlaysTheFirst_AndOpensItsRow_APointIsRevealed()
        {
            yield return Show(ComponentGalleryItemPage.Animate);
            var item = ComponentGalleryItemPage.Shown;
            Assert.AreEqual(0, item.PlayList.Playing, "the first plays");
            Assert.IsTrue(item.PlayList.Rows[0].Expanded, "its \u2304 row open");
            Assert.Greater(item.Panel.Scroll.scrollOffset.y, 0f, "the panel glid to \u00abWatch it come alive\u00bb");

            yield return Show(ComponentGalleryItemPage.Points);
            item = ComponentGalleryItemPage.Shown;
            Assert.AreEqual(3, item.Points.Entries.Count, "numbered points as entries");
            Assert.IsTrue(item.Points.Entries[1].ClassListContains(TsPointList.Block + "__entry--open"), "the point's row open");
            Assert.Greater(item.Panel.Scroll.scrollOffset.y, 0f, "the panel glid to it");
        }

        [UnityTest]
        public IEnumerator TheUpChevron_PullsThePanelBack_AsWellAsATap()
        {
            yield return Show(ComponentGalleryItemPage.Hidden);
            var item = ComponentGalleryItemPage.Shown;
            Assert.IsTrue(item.PanelHidden, "precondition: the panel hidden, only the \u2303");
            var up = item.PanelUp.worldBound.center;
            yield return CardTestInput.TouchDrag(item.View.Root.panel, up, new Vector2(0f, -Pt(TsItemPage.MagnetToken) * 6f), 30);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.IsFalse(item.PanelHidden, "a pull on the \u2303 brings the panel up (_media.md \u00a76)");
            Assert.Greater(item.PanelHeight, Pt(TsItemPage.HideToken), "above the hide line");
        }

        [UnityTest]
        public IEnumerator TheWorldDoor_TakesTheItemOffThePage_AndTheScreenGivesItBack()
        {
            yield return Show(ComponentGalleryItemPage.World);
            var item = ComponentGalleryItemPage.Shown;
            Assert.AreEqual(PagePlace.World, item.Place);
            Assert.IsNull(item.ItemBlock.panel, "the world stage (the demo's stand-in) shows the item; the page lends it its commands (U-MD10)");
            Assert.IsTrue(item.View.Root.ClassListContains(TsItemPage.WorldClass));
            item.SetPlace(PagePlace.Screen);
            yield return null;
            Assert.AreSame(item.Column, item.ItemBlock.parent, "back on the screen, first in the column");
            Assert.AreEqual(0, item.Column.IndexOf(item.ItemBlock));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TheItemPage_EveryMomentInFourLooks()
        {
            string folder = Path.GetDirectoryName(TestEvidence.PathFor("rounds/U-KIT-ITEM/prints", "demo.png"));
            string from = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            try
            {
                foreach (string moment in ComponentGalleryItemPage.Moments)
                {
                    ComponentGalleryItemPage.Moment = moment;
                    _harness.OneScreen = true;
                    _harness.Settle = moment == ComponentGalleryItemPage.Bare ? 0.8f : 0.4f;
                    bool wide = moment == ComponentGalleryItemPage.Rest || moment == ComponentGalleryItemPage.Full;
                    string[] formats = wide ? new[] { "phone", "phone_land", "tablet", "tablet_land" } : new[] { "phone" };
                    string written = "";
                    yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.DemoItem }, w => written = w, null, formats);
                    foreach (string name in written.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
                    {
                        string to = Path.Combine(folder, "demo_" + moment + "_" + name.Replace("demoitem_", ""));
                        if (File.Exists(to)) File.Delete(to);
                        File.Move(Path.Combine(from, name), to);
                    }
                    Assert.IsNotEmpty(written, moment + ": printed");
                }
            }
            finally { _harness.Settle = 0f; _harness.OneScreen = false; }
        }
    }
}
