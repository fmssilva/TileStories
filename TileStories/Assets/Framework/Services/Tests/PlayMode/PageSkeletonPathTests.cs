// Every page skeleton on the app's path, with no page code.
// It opens from its button, comes back as left (own state and scroll) and closes back into it.
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Tests
{
    [Category("Services")]
    public class PageSkeletonPathTests
    {
        private const float WidthPx = 390f, HeightPx = 700f, LeftAt = 600f;
        private const string Address = "poi:a/p:1";

        private GameObject _host;
        private PanelSettings _panel;
        private RenderTexture _texture;
        private VisualElement _root;
        private AppRouter _router;

        [UnitySetUp]
        public IEnumerator OpenAPanel()
        {
            PathPage.ResetStaticState();
            _router = new AppRouter(AppScreens.Build());
            _router.Go("main", RouterRule.Half, true);
            _router.Visit("poi:a", "card", start: true);
            var shared = AssetDatabase.LoadAssetAtPath<PanelSettings>(FrameworkPaths.PanelSettings);
            Assert.IsNotNull(shared, "precondition: the shared PanelSettings");
            _panel = Object.Instantiate(shared);
            _panel.scaleMode = PanelScaleMode.ConstantPixelSize;
            _panel.scale = 1f;
            _texture = new RenderTexture((int)WidthPx, (int)HeightPx, 24);
            _panel.targetTexture = _texture;
            _host = new GameObject("PageSkeletonPathTests") { hideFlags = HideFlags.HideAndDontSave };
            var document = _host.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            _root = new VisualElement();
            _root.style.width = WidthPx;
            _root.style.height = HeightPx;
            ThemeController.ApplyLook(_root, "premium", "light");
            document.rootVisualElement.Add(_root);
            yield return null;
        }

        [TearDown]
        public void Close()
        {
            PathPage.ResetStaticState();
            Object.DestroyImmediate(_host);
            Object.DestroyImmediate(_panel);
            _texture.Release();
            Object.DestroyImmediate(_texture);
        }

        private static void Fill(VisualElement content)
        {
            for (int i = 0; i < 20; i++)
            {
                var block = new VisualElement { name = "block-" + i };
                block.style.height = 200f;
                content.Add(block);
            }
        }

        private (VisualElement page, PathPage path, ScrollView scroll, System.Action<VisualElement> open, System.Action close) Skeleton(string kind)
        {
            if (kind == "screen")
            {
                var screen = new TsScreen(TsScreen.PageForm) { name = "skel-screen" };
                Fill(screen.PageBody);
                return (screen, screen.Path, screen.PageBody, o => screen.Open(Address, "page", o, "poi:a"), screen.Close);
            }
            var scrollPage = new TsScrollPage("skel-scroll", "Media", 4);
            Fill(scrollPage.Scroll);
            return (scrollPage.Root, scrollPage.Path, scrollPage.Scroll, o => scrollPage.Open(Address, "page", o, "poi:a"), scrollPage.Close);
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator ASkeletonPage_OpensFromItsButton_ComesBackAsLeft_ClosesBackToIt([Values("screen", "scroll")] string kind)
        {
            var button = new VisualElement { name = "button" };
            button.style.position = Position.Absolute;
            button.style.width = 60f;
            button.style.height = 60f;
            _root.Add(button);
            var (page, path, scroll, open, close) = Skeleton(kind);
            page.style.position = Position.Absolute;
            page.style.width = WidthPx;
            page.style.height = HeightPx;
            page.style.display = DisplayStyle.None;
            _root.Add(page);
            path.Router = () => _router;
            path.Capture = () => "own";
            object restored = null;
            path.Restore = s => restored = s.Own;
            yield return Frames(2);

            open(button);
            Assert.AreEqual(DisplayStyle.Flex, page.style.display.value, kind + ": shown on open");
            Assert.AreEqual(Address, _router.Here, kind + ": on the path");
            Assert.AreSame(button, path.Origin, kind + ": grows from the button that opened it");
            yield return Frames(4);

            scroll.scrollOffset = new Vector2(0f, LeftAt);
            yield return Frames(2);
            Assert.AreEqual(LeftAt, scroll.scrollOffset.y, 1f, "precondition: scrolled");
            new PathPage("child", new VisualElement()) { Router = () => _router }.Open(Address + "/m:0", "item");
            scroll.scrollOffset = Vector2.zero;
            _router.Back();
            yield return Frames(4);
            Assert.AreEqual(Address, _router.Here);
            Assert.AreEqual("own", restored, kind + ": its own state handed back");
            Assert.AreEqual(LeftAt, scroll.scrollOffset.y, 1f, kind + ": its body's scroll as left");

            close();
            Assert.AreEqual("poi:a", _router.Here, kind + ": the page under it back on the path");
            Assert.AreEqual("", path.Address, kind + ": off the path");
            float until = Time.realtimeSinceStartup + 3f;
            while (page.style.display.value != DisplayStyle.None && Time.realtimeSinceStartup < until) yield return null;
            Assert.AreEqual(DisplayStyle.None, page.style.display.value, kind + ": hidden once closed back into its button");
        }
    }
}
