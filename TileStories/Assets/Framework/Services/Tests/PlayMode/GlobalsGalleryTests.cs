// The gallery's Globals page (U-AT3a): the top bar and the Playful hand line, printed per look.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class GlobalsGalleryTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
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
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterGlobalsGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_GlobalsPage()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.Nav, ComponentGalleryHarness.Page.PageMarks,
                ComponentGalleryHarness.Page.States, ComponentGalleryHarness.Page.Lists, ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.Avatar,
                ComponentGalleryHarness.Page.Hello, ComponentGalleryHarness.Page.Choose, ComponentGalleryHarness.Page.Consent, ComponentGalleryHarness.Page.Assent }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-AT3a] " + written);
        }

        // U-AT3b: the part-2 globals in their gallery pages (segmented, chips, veils, show and scan frames, icons), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Part2Pages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.Hello, ComponentGalleryHarness.Page.Controls,
                ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Talk, ComponentGalleryHarness.Page.Recorder, ComponentGalleryHarness.Page.Overlays,
                ComponentGalleryHarness.Page.Camera, ComponentGalleryHarness.Page.States, ComponentGalleryHarness.Page.Fields }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-AT3b] " + written);
        }

        // U-AT4: the pages that show the worst kit diffs (hand line, segmented, fields, glass, volume, top bar, contrast, type), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_KitDiffPages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Lists,
                ComponentGalleryHarness.Page.Fields, ComponentGalleryHarness.Page.Controls, ComponentGalleryHarness.Page.PageBars, ComponentGalleryHarness.Page.MediaControls,
                ComponentGalleryHarness.Page.DemoSettings, ComponentGalleryHarness.Page.Start, ComponentGalleryHarness.Page.PageMarks }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-AT4] " + written);
        }

        // U-CL K2: every page that shows a head (bars, globals, sheet, the four demo pages), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_HeadPages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.PageBars, ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.Sheet,
                ComponentGalleryHarness.Page.Overlays, ComponentGalleryHarness.Page.DemoGallery, ComponentGalleryHarness.Page.DemoItem,
                ComponentGalleryHarness.Page.DemoGuide, ComponentGalleryHarness.Page.DemoSettings, ComponentGalleryHarness.Page.Avatar }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K2] " + written);
        }

        // U-CL K3a: every gallery page (the kit's text parts live on all of them), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_EveryPage()
        {
            string written = null;
            var pages = (ComponentGalleryHarness.Page[])System.Enum.GetValues(typeof(ComponentGalleryHarness.Page));
            yield return _harness.Capture(pages, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K3a] " + written);
        }

        // U-CL K4: the pages on the screen frame (TsScreen, TsBackdrop, TsScroll, TsButtonStack), 4 looks x 4 formats; their neighbours on phone
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_FramePages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Start, ComponentGalleryHarness.Page.Hello, ComponentGalleryHarness.Page.Consent,
                ComponentGalleryHarness.Page.Guardian, ComponentGalleryHarness.Page.Choose, ComponentGalleryHarness.Page.Camera,
                ComponentGalleryHarness.Page.CameraOff, ComponentGalleryHarness.Page.Explore }, w => written = w, null,
                new[] { "phone", "phone_land", "tablet", "tablet_land" });
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Sheet, ComponentGalleryHarness.Page.PageBars,
                ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.DemoGallery }, w => written += w, null, new[] { "phone" });
            Debug.Log("[U-CL K4] " + written);
        }

        // U-CL K4f: the Type options demo (Kit: no underline mark, AT-161) and the timeline lanes' date face (md-11, AT-162), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K4fPages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Timeline }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K4f] " + written);
        }

        // U-CL K4: the App tab's Pages templates (Sheet, Full, List, Form, AR) on the page frame, 4 looks, phone and tablet
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PageTemplates()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.TplSheet, ComponentGalleryHarness.Page.TplFull, ComponentGalleryHarness.Page.TplList,
                ComponentGalleryHarness.Page.TplForm, ComponentGalleryHarness.Page.TplAr }, w => written = w, null, new[] { "phone", "tablet" });
            Debug.Log("[U-CL K4 templates] " + written);
        }

        // U-CL K5: every page that shows a progress line, dots, a status dot or a word pill, phone, 4 looks (before / after sheets)
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K5Pages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Marks, ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Lists,
                ComponentGalleryHarness.Page.Media, ComponentGalleryHarness.Page.Nav, ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.Timeline,
                ComponentGalleryHarness.Page.Avatar, ComponentGalleryHarness.Page.Fields }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K5] " + written);
        }

        // U-CL K7: every page that shows a media part (tile, compare, frame, thumbs, transport, time bar, stops, empty state), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K7Pages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Media, ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.Marks,
                ComponentGalleryHarness.Page.Timeline, ComponentGalleryHarness.Page.Controls, ComponentGalleryHarness.Page.States, ComponentGalleryHarness.Page.Lists,
                ComponentGalleryHarness.Page.Nav, ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.Talk, ComponentGalleryHarness.Page.PageMarks,
                ComponentGalleryHarness.Page.CameraOff, ComponentGalleryHarness.Page.Globals, ComponentGalleryHarness.Page.DemoGallery,
                ComponentGalleryHarness.Page.DemoItem, ComponentGalleryHarness.Page.DemoGuide }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K7] " + written);
        }

        // U-CL K8: every page that shows an icon, the time bar or an illustration (icons, marks, bars, talk, lists, camera off, Explore), phone, 4 looks
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K8Pages()
        {
            string written = null;
            yield return _harness.Capture(new[] { ComponentGalleryHarness.Page.Kit, ComponentGalleryHarness.Page.MediaControls, ComponentGalleryHarness.Page.Marks,
                ComponentGalleryHarness.Page.Nav, ComponentGalleryHarness.Page.Talk, ComponentGalleryHarness.Page.Lists, ComponentGalleryHarness.Page.CameraOff,
                ComponentGalleryHarness.Page.Explore, ComponentGalleryHarness.Page.PageMarks, ComponentGalleryHarness.Page.States, ComponentGalleryHarness.Page.Controls,
                ComponentGalleryHarness.Page.Hello, ComponentGalleryHarness.Page.Choose, ComponentGalleryHarness.Page.DemoGuide }, w => written = w, null, new[] { "phone" });
            Debug.Log("[U-CL K8] " + written);
        }
    }
}
