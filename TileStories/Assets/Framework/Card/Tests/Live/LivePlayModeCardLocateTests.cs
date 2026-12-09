using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // Phase B of Detail Card > Locate Button (_3.3 P3d review b): while Play Mode runs on the real wall, edits in the REAL POI Editor window
    // reach the OPEN card's pin through the live-sync path every Detail Card row uses (DrawConfigMutationScope -> the card applier ->
    // CardHost.Of(WallSession).ApplyCardSettings): Style Glass + Ping (the disc, no words), Colour Cyan (the pin's rim token), a REAL click on Float off (its
    // motion stops); Ctrl+Z walks each back on the running card
    [Category("Card")]
    public class LivePlayModeCardLocateTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string WallScenePath = TestPaths.WallScene;
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            EditorPopup.CloseAll();
            _window?.Close();
            _window = null;
        }

        private void Pick(Action edit) =>
            typeof(POIEditorToolWindow).GetMethod("DrawConfigMutationScope", Instance).Invoke(_window.Editor, new object[] { edit, false });

        [UnityTest]
        public IEnumerator StyleColourAndFloat_WhilePlayModeRuns_ReachTheOpenCardsPin_AndCtrlZWalksThemBack()
        {
            LogAssert.ignoreFailingMessages = true;
            Assert.IsFalse(EditorApplication.isPlaying, "precondition: Edit Mode");
            yield return new EnterPlayMode(expectDomainReload: false);
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(WallScenePath, new LoadSceneParameters(LoadSceneMode.Single));
                var editorRig = GameObject.Find("POIEditorRig");
                if (editorRig != null) UnityEngine.Object.Destroy(editorRig);
                WallSession session = null;
                PoiCardHost card = null;
                for (int i = 0; i < 900 && (session == null || FindHost.Of(session).SearchPois.Count == 0 || card == null || card.Sheet == null); i++)
                {
                    session = UnityEngine.Object.FindFirstObjectByType<WallSession>();
                    card = UnityEngine.Object.FindFirstObjectByType<PoiCardHost>();
                    yield return null;
                }
                Assert.IsNotNull(session, "the wall scene runs a WallSession");
                SelectionEventBus.Select("painting");
                yield return PoiEditorWindowHost.UntilPlayShows(() => card.Sheet.IsOpen);
                var sheet = card.Sheet;
                sheet.SetStop(SheetStopRule.Stop.Half);
                var config = TestWall.Load();
                _window = new PoiEditorWindowHost(config, "_showCardLocate");
                _window.SetWindowField("_selectedTab", "card");
                yield return _window.WaitForRepaint();
                // - the Locate Button on (off by default since DC-79), through the window's own edit path
                Pick(() => _window.Config.card_settings.navigation.bar.locate_button = true);
                yield return _window.WaitForRepaint();
                yield return PoiEditorWindowHost.UntilPlayShows(() => sheet.Locate.IsShown && sheet.Locate.Moving, 30);
                var fab = sheet.Locate;
                Assert.IsTrue(fab.IsShown, "precondition: the Locate Button on, on the open card");
                Assert.AreEqual(CardOptions.LocatePinLabel, fab.Style, "precondition: the default Pin + Label");
                Assert.IsTrue(fab.Moving, "precondition: Float on, its motion running");

                Pick(() => _window.Config.card_settings.locate.style = CardOptions.LocateGlassPing);
                yield return _window.WaitForRepaint();
                yield return PoiEditorWindowHost.UntilPlayShows(() => fab.Style == CardOptions.LocateGlassPing && !fab.LabelShown);
                Assert.AreEqual(CardOptions.LocateGlassPing, fab.Style, "Glass + Ping on the open card");
                Assert.AreEqual(UnityEngine.UIElements.DisplayStyle.Flex, fab.Glass.style.display.value, "...its glass disc drawn");
                Assert.IsFalse(fab.LabelShown, "...no words");

                Pick(() => _window.Config.card_settings.locate.colour = CardOptions.LocateCyan);
                yield return _window.WaitForRepaint();
                yield return PoiEditorWindowHost.UntilPlayShows(() => fab.Pin.Tokens.Rim == "--ts-locate-cyan-rim");
                Assert.AreEqual("--ts-locate-cyan-rim", fab.Pin.Tokens.Rim, "Cyan: the open card's pin painted from the cyan tokens");

                yield return _window.ScrollTo("Float");
                _window.Click("Float");
                yield return _window.WaitForRepaint();
                yield return PoiEditorWindowHost.UntilPlayShows(() => !fab.Moving);
                Assert.IsFalse(_window.Config.card_settings.locate.float_motion, "precondition: the real click turned Float off");
                Assert.IsFalse(fab.Moving, "Float off: the open card's pin still");

                yield return _window.PressUndo();
                yield return PoiEditorWindowHost.UntilPlayShows(() => fab.Moving);
                Assert.IsTrue(fab.Moving, "Ctrl+Z: it floats again");
                yield return _window.PressUndo();
                yield return PoiEditorWindowHost.UntilPlayShows(() => fab.Pin.Tokens.Rim == "--ts-locate-teal-rim");
                Assert.AreEqual("--ts-locate-teal-rim", fab.Pin.Tokens.Rim, "Ctrl+Z: AR Teal again");
                yield return _window.PressUndo();
                yield return PoiEditorWindowHost.UntilPlayShows(() => fab.Style == CardOptions.LocatePinLabel);
                Assert.AreEqual(CardOptions.LocatePinLabel, fab.Style, "Ctrl+Z: Pin + Label again");
                // - its words: laid out again (not folded: the card was not scrolled); whether they show is LabelFits' call over the hero's
                //   words, which since DC-02 sit one row lower, across the chip's band on The Painting (PoiCardLocateFabSceneTests' note)
                Assert.IsFalse(fab.Chip.ClassListContains(LocateFabView.FoldedClass), "...its words back, not folded (the card was not scrolled)");
            }
            finally
            {
                _window?.Close();
                _window = null;
            }
            yield return new ExitPlayMode();
        }
    }
}
