// The app's path on the real LivingRoom scene, real taps.
// The one head (card and pages), its path line and «Path history» (NB-79..97, MD-284/539/540), phone portrait, Premium light;
// a block page and a Media item grow from their slot or tile and come back as left. Prints: TestEvidence/U-AP1c/*.png
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Card;
using TileStories.Data;
using TileStories.LookKit;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class AppPathSceneTests : SearchSceneFixture
    {
        private const string Evidence = "U-AP1c";
        private const string Painting = "painting", Lamp = "lamp";

        private PoiCardSheetView Sheet => Card.Sheet;
        private TakeoverView Takeover => Sheet.Takeover;
        private CardFlowHeader Head => Sheet.Flow;
        private static AppRouter Router => AppScreens.Router;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (Session != null && MediaService.Of(Session).IsOpen) MediaService.Of(Session).Close();
            Sheet?.PathList?.Close();
            Takeover?.List?.Close();
            if (Takeover != null && Takeover.IsOpen) Takeover.Close();
            Router?.ClosePath();
            SelectionEventBus.Clear();
            if (AppProfile.Service != null && AppProfile.Service.Profile.lang != "en") AppProfile.Service.Set(ProfileService.Lang, "en", ProfileService.BarSource);
            if (Router != null && Router.View != RouterRule.Main) Router.Go(RouterRule.Main);
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return CardTestInput.Settle(0.3f);
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(Evidence, name + ".png"), shot.EncodeToPNG()); }
            finally { Object.Destroy(shot); }
        }

        private static IEnumerator PixelContrast(string what, params TextElement[] labels)
        {
            yield return new WaitForSecondsRealtime(0.4f);
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                var pixels = shot.GetPixels32();
                foreach (var label in labels)
                {
                    if (label == null || label.resolvedStyle.display != DisplayStyle.Flex || string.IsNullOrEmpty(label.text)) continue;
                    var origin = RuntimePanelUtils.ScreenToPanel(label.panel, Vector2.zero);
                    float unit = RuntimePanelUtils.ScreenToPanel(label.panel, Vector2.right).x - origin.x;
                    var r = label.worldBound;
                    int x0 = Mathf.Clamp(Mathf.CeilToInt((r.xMin - origin.x) / unit), 0, shot.width), x1 = Mathf.Clamp(Mathf.FloorToInt((r.xMax - origin.x) / unit), 0, shot.width);
                    int yTop = Mathf.Clamp(Mathf.CeilToInt((r.yMin - origin.y) / unit), 0, shot.height), yBottom = Mathf.Clamp(Mathf.FloorToInt((r.yMax - origin.y) / unit), 0, shot.height);
                    Color32 ink = label.resolvedStyle.color;
                    int w = x1 - x0, h = yBottom - yTop, top = shot.height - yBottom;
                    var near = new bool[w * h];
                    for (int y = 0; y < h; y++)
                        for (int x = 0; x < w; x++)
                        {
                            var c = pixels[(top + y) * shot.width + x0 + x];
                            near[y * w + x] = Mathf.Abs(c.r - ink.r) + Mathf.Abs(c.g - ink.g) + Mathf.Abs(c.b - ink.b) <= 200;
                        }
                    var ground = new System.Collections.Generic.List<float>();
                    for (int y = 2; y < h - 2; y++)
                        for (int x = 2; x < w - 2; x++)
                        {
                            bool clear = true;
                            for (int dy = -2; dy <= 2 && clear; dy++)
                                for (int dx = -2; dx <= 2; dx++)
                                    if (near[(y + dy) * w + x + dx]) { clear = false; break; }
                            if (clear) ground.Add(Lum(pixels[(top + y) * shot.width + x0 + x]));
                        }
                    Assert.Greater(ground.Count, 20, what + " '" + label.text + "': ground pixels found");
                    ground.Sort();
                    float inkLum = Lum(ink), worst = Ratio(inkLum, inkLum > 0.5f ? ground[ground.Count - 1 - ground.Count / 20] : ground[ground.Count / 20]);
                    float median = Ratio(inkLum, ground[ground.Count / 2]);
                    UnityEngine.Debug.Log("[contrast] " + what + " '" + label.text + "': ink #" + ColorUtility.ToHtmlStringRGB(label.resolvedStyle.color) + ", worst " + worst.ToString("0.00") + ":1, median " + median.ToString("0.00") + ":1 (" + ground.Count + " ground px)");
                    Assert.GreaterOrEqual(worst, UIAccessibility.MinRatioNormalText, what + " '" + label.text + "': >= 4.5:1 on the real pixels (worst)");
                }
            }
            finally { Object.Destroy(shot); }
        }

        private static float Lum(Color32 c) => 0.2126f * Mathf.GammaToLinearSpace(c.r / 255f) + 0.7152f * Mathf.GammaToLinearSpace(c.g / 255f) + 0.0722f * Mathf.GammaToLinearSpace(c.b / 255f);
        private static float Ratio(float a, float b) => (Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f);

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e?.panel, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return CardTestInput.Settle(0.3f);
            yield return CardTestInput.EffectsDone();
        }

        private IEnumerator OpenCard(string poi)
        {
            Assert.IsNotNull(Router, "precondition: the app's router runs in the scene");
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Sheet);
            SelectionEventBus.Select(poi);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(CardPath.AddressOf(poi), Router.Here, "precondition: the card is the path's page");
        }

        private string BlockOf(string poi, string kind) =>
            Sheet.Context.Poi.id == poi ? Sheet.Context.Poi.card.blocks.First(b => b.kind == kind).key : "";

        private IEnumerator OpenPage(string kind)
        {
            string key = BlockOf(Sheet.Context.Poi.id, kind);
            Sheet.OpenFullView(key);
            yield return CardTestInput.Settle(0.4f);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Takeover.IsOpen && Sheet.FullView.BlockKey == key, "precondition: the " + kind + "'s page is open");
        }

        private IEnumerator LongPath()
        {
            yield return OpenCard(Painting);
            yield return OpenPage(BuiltInBlocks.TimelineKind);
            Sheet.Path.OpenOther(Lamp);
            SelectionEventBus.Select(Lamp);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(CardPath.AddressOf(Lamp), Router.Here, "precondition: the lamp's card is the page shown");
            Assert.AreEqual(3, Router.Crumb().Pages, "precondition: card › page › card");
        }

        private static void AssertOneRow(TsTopBar bar, VisualElement close, string where)
        {
            Assert.AreEqual(48f, bar.worldBound.height, 0.5f, where + ": one 48 pt row");
            float middle = close.worldBound.center.y;
            foreach (var b in new VisualElement[] { bar.Where, bar.Back, bar.Down, bar.Head })
                if (b.resolvedStyle.display == DisplayStyle.Flex)
                    Assert.AreEqual(middle, b.worldBound.center.y, 1f, where + ": " + b.name + " on the ✕'s line");
            Assert.IsTrue(bar.Title.ClassListContains(ElementStyle.DisplayClass), where + ": the title in the app's serif (NB-90)");
        }

        [UnityTest]
        public IEnumerator RootCard_NoPath_TheDiscAndDown_TheTitleOnlyAtFull()
        {
            yield return OpenCard(Painting);
            Assert.IsTrue(Head.Shown, "the head at Half");
            Assert.IsFalse(Head.PathShown, "one page: no path (NB-95)");
            Assert.IsFalse(Head.Path.IsTarget, "no path: the line takes no press");
            Assert.AreEqual(DisplayStyle.None, Head.Title.resolvedStyle.display, "Half: the hero says the name, no title in the head");
            Assert.AreEqual(DisplayStyle.Flex, Head.Where.resolvedStyle.display, "ONE other-place disc (MD-284)");
            Assert.AreEqual("map", Head.Where.Icon, "on the screen the disc offers the wall (V12d, Q-V12-1: the plain map disc)");
            Assert.IsFalse(Head.Where.Cta, "V12d (Q-V12-1): the map disc unlit, no glow (was AT-124's lit On-the-wall disc)");
            Assert.AreEqual(DisplayStyle.Flex, Head.Down.resolvedStyle.display, "⌄ kept on the root");
            Assert.AreEqual(DisplayStyle.None, Head.Back.resolvedStyle.display, "no ‹ on the root");
            var close = Sheet.CloseButton;
            AssertOneRow(Head.Bar, close, "root card");
            Assert.Less(close.worldBound.xMax, Head.Where.worldBound.xMin, "✕ at the left, the disc after it");
            Assert.Less(Head.Where.worldBound.xMax, Head.Down.worldBound.xMin + 0.5f, "⌄ at the right end");
            Assert.GreaterOrEqual(Sheet.ButtonsFoot() + 0.5f, Sheet.Root.WorldToLocal(Head.Root.worldBound.max).y, "the top strip reaches the head (NB-96)");
            Assert.AreEqual(AppWords.Get("path_close_main"), close.tooltip, "✕: «Back to Home»");
            yield return Print("01_root_card_half");

            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(DisplayStyle.Flex, Head.Title.resolvedStyle.display, "Full: the title in the head");
            Assert.AreEqual(Sheet.Stack.HeaderView.TitleText, Head.Title.text, "the card's name");
            Assert.IsFalse(Head.PathShown, "still one page: no path");
            AssertOneRow(Head.Bar, close, "root card at Full");
            yield return Print("02_root_card_full");
        }

        [UnityTest]
        public IEnumerator SectionPage_TitleAlone_CloseLeft_BackRight_OneRow()
        {
            yield return OpenCard(Painting);
            yield return OpenPage(BuiltInBlocks.TimelineKind);
            var bar = Takeover.Bar;
            Assert.AreEqual(Takeover.NameOf(Takeover.PageIndex), Takeover.TitleText, "the page's name is its title");
            Assert.AreEqual(2, Router.Crumb().Pages, "precondition: card › page");
            Assert.IsFalse(bar.Path.Shown, "two pages: no path (NB-95)");
            AssertOneRow(bar, bar.Close, "section page");
            Assert.Less(bar.Close.worldBound.xMax, bar.Head.worldBound.xMin + 0.5f, "✕ at the left");
            Assert.Less(bar.Head.worldBound.xMax, bar.Back.worldBound.xMin + 0.5f, "‹ at the right");
            Assert.AreEqual(AppWords.Get("path_close_main"), bar.Close.tooltip);
            Assert.AreEqual(AppWords.Get("path_back"), bar.Back.tooltip);
            yield return Print("04_section_page_depth2");
        }

        [UnityTest]
        public IEnumerator LinkPath_CapsuleAtHalf_PlainAtFull_SkipsTheMiddle_BackReturnsToThePageBefore()
        {
            yield return LongPath();
            Assert.IsTrue(Head.PathShown, "the 3rd page: the path (NB-95)");
            Assert.IsTrue(Head.Path.Capsule, "Half: the path a glass capsule over the hero (NB-97)");
            var glass = Head.Path.Q<TsVolume>();
            Assert.Greater(glass != null ? glass.FaceColour.a : Head.Path.resolvedStyle.backgroundColor.a, 0.5f, "the capsule's glass (the one glass its surface's volume paints)");
            Assert.AreEqual("Home", Head.Path.Parts[0], "Home first, never cut");
            Assert.IsTrue(Head.Path.IsTarget);
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(Head.Path.worldBound.width, PathLineView.MinTarget), "the line a whole target");
            Assert.AreEqual(DisplayStyle.None, Head.Down.resolvedStyle.display, "off the root: no ⌄");
            Assert.AreEqual(DisplayStyle.Flex, Head.Back.resolvedStyle.display, "‹ where ⌄ was");
            AssertOneRow(Head.Bar, Sheet.CloseButton, "link card");
            Assert.AreEqual(Sheet.CloseButton.worldBound.xMin - Sheet.Root.worldBound.xMin, Sheet.Root.worldBound.xMax - Head.Back.worldBound.xMax, 1f,
                "‹ at the row's right end, the ✕'s inset from the edge");
            foreach (var part in new[] { Head.Path.BaseLabel, Head.Path.PlaceLabel })
                if (part.resolvedStyle.display == DisplayStyle.Flex)
                    Assert.GreaterOrEqual(CardTestInput.Contrast(part.resolvedStyle.color, glass != null ? glass.Composite : Head.Path.resolvedStyle.backgroundColor), UIAccessibility.MinRatioNormalText,
                        part.text + ": >= 4.5:1 on the capsule (its glass as seen over the picture)");
            yield return PixelContrast("link card at Half (capsule)", Head.Path.BaseLabel, Head.Path.PlaceLabel);
            yield return Print("05_link_card_half");

            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(DisplayStyle.Flex, Head.Title.resolvedStyle.display);
            bool alone = Head.Bar.OverMedia && !Head.Bar.TitleIn;
            Assert.AreEqual(alone, Head.Path.Capsule, "Full: over the picture with the title out, the path alone in its capsule (AT-74); else plain text under the title (NB-97)");
            if (!alone) Assert.GreaterOrEqual(Head.Path.worldBound.yMin, Head.Title.worldBound.yMax - 0.5f, "the path under the title");
            yield return Print("06_link_card_full");
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet);

            yield return OpenPage(BuiltInBlocks.TimelineKind);
            var line = Takeover.Bar.Path;
            var crumb = Router.Crumb();
            Assert.AreEqual(4, crumb.Pages);
            Assert.AreEqual(1, crumb.Skipped, "one page between the place and the previous");
            Assert.IsFalse(line.Capsule, "a page: plain text under the title");
            Assert.AreEqual("Home", line.Parts[0]);
            CollectionAssert.DoesNotContain(line.Parts, Takeover.TitleText, "the current page is never in the path");
            Assert.AreEqual(crumb.Previous, line.Parts.Last(), "it ends with the page before");
            Assert.IsTrue(line.Parts.Contains(PathCrumbFitRule.Ellipsis), "the skipped page as «…»");
            Assert.Greater(line.EllipsisPill.resolvedStyle.backgroundColor.a, 0f, "«…» in its grey pill (NB-79)");
            Assert.AreNotEqual(CardTestInput.EffectiveBackground(Takeover.Bar), line.EllipsisPill.resolvedStyle.backgroundColor, "the pill seen on the head");
            AssertOneRow(Takeover.Bar, Takeover.Bar.Close, "link page");
            foreach (var part in new[] { line.BaseLabel, line.PreviousLabel })
                Assert.GreaterOrEqual(CardTestInput.Contrast(part.resolvedStyle.color, CardTestInput.EffectiveBackground(part)), UIAccessibility.MinRatioNormalText,
                    part.text + ": the path's link colour >= 4.5:1 on the head");
            Assert.AreEqual(line.PreviousCut, line.PreviousLabel.text.EndsWith("…", System.StringComparison.Ordinal), "a previous ends in «…» only when it alone does not fit");
            Assert.IsTrue(line.PreviousLabel.text.IndexOf("<alpha", System.StringComparison.Ordinal) < 0, "never a mid-word fade");
            yield return PixelContrast("page at depth 4", line.BaseLabel, line.PreviousLabel);
            yield return Print("07_page_depth4");

            yield return Tap(Takeover.Back);
            Assert.IsFalse(Takeover.IsOpen, "‹: the page closed");
            Assert.AreEqual(CardPath.AddressOf(Lamp), Router.Here, "the lamp's card again");
            yield return Tap(Head.Back);
            yield return CardTestInput.UntilSettled(Sheet);
            yield return CardTestInput.Settle(0.4f);
            Assert.AreEqual(CardPath.AddressOf(Painting), CardPath.CardOf(Router.Here), "‹ on the card: back on the painting's line (" + Router.Here + ")");
            Assert.AreEqual(Painting, Sheet.Context.Poi.id, "the painting's card is bound again");
            Assert.IsTrue(Takeover.IsOpen, "‹ on the card: the page before");
        }

        [UnityTest]
        public IEnumerator BlockPage_APictureOpensItsItem_BackShowsThePageAtItsScroll()
        {
            yield return OpenCard(Painting);
            string key = BlockOf(Painting, BuiltInBlocks.StoryKind);
            yield return OpenPage(BuiltInBlocks.StoryKind);
            Assert.AreSame(Sheet.Stack.SlotOfBlock(key), Takeover.Path.Origin, "the page grew from its block's slot");
            var scroll = Sheet.FullView.Scroll;
            var story = (ComposedBlockView)Sheet.FullView.View;
            var picture = story.Shown.Select(s => s.Component).OfType<PictureElement>().Last(p => p.OpensItem != "");
            scroll.ScrollTo(picture.Frame.Root);
            yield return CardTestInput.Settle(0.3f);
            float y = scroll.scrollOffset.y;
            Assert.Greater(y, 60f, "precondition: the story's page scrolled down to its picture");
            string page = Router.Here;

            yield return Tap(picture.Frame.Root);
            yield return CardTestInput.Settle(0.4f);
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.LastOrDefault(), "a real tap on the story's picture opens Média's item page");
            Assert.AreEqual(picture.OpensItem, Media.State.Item, "...of that picture's record");
            Assert.AreEqual(Media.Address, Router.Here, "the item is the line over the page");
            Assert.IsTrue(Takeover.IsOpen && Sheet.FullView.BlockKey == key, "the story's page stays under it");

            yield return Tap(Item.View.Bar.Back);
            yield return CardTestInput.Settle(0.4f);
            Assert.IsFalse(Media.IsOpen, "‹ on the item: closed");
            Assert.AreEqual(page, Router.Here, "‹: the block page's line again");
            Assert.IsTrue(Takeover.IsOpen && Sheet.FullView.BlockKey == key, "the block page shows again");
            Assert.AreEqual(y, scroll.scrollOffset.y, 1f, "at the scroll it was left");
            yield return Print("09_block_page_back_at_scroll");

            yield return Tap(Takeover.Back);
            Assert.IsFalse(Takeover.IsOpen, "‹ on the page: closed");
            Assert.AreEqual(CardPath.AddressOf(Painting), Router.Here, "the card's line");
            Assert.AreEqual(DisplayStyle.None, Takeover.Root.resolvedStyle.display, "the page went back into its slot and is gone");
        }

        [UnityTest]
        public IEnumerator BlockPage_ReopenedWhileItCloses_IsWholeAgain()
        {
            yield return OpenCard(Painting);
            string key = BlockOf(Painting, BuiltInBlocks.StoryKind);
            yield return OpenPage(BuiltInBlocks.StoryKind);
            var keep = UiEffects.Driver;
            double t = 0;
            UiEffects.Driver = new UiEffectDriver(() => t);
            try
            {
                Takeover.View.Path.Back();
                yield return Frames(3);
                t = 0.1;
                yield return Frames(2);
                var page = Takeover.Root;
                Assert.IsTrue(page.parent != null && page.parent.ClassListContains("ts-fx-clip"), "precondition: caught mid-close");
                Assert.AreEqual(PickingMode.Ignore, Takeover.Bar.Back.pickingMode, "a closing page takes no tap");
                Sheet.OpenFullView(key);
                yield return Frames(3);
                t = 10;
                yield return Frames(3);
                Assert.IsTrue(Takeover.IsOpen && Sheet.FullView.BlockKey == key);
                Assert.IsFalse(page.parent.ClassListContains("ts-fx-clip"), "out of the close's clip box");
                Assert.AreEqual(1f, page.resolvedStyle.opacity, 0.01f, "whole: full opacity");
                Assert.AreEqual(Vector3.one, page.resolvedStyle.scale.value, "no scale left from the close");
                Assert.AreEqual(Vector3.zero, (Vector3)page.resolvedStyle.translate, "no move left from the close");
                Assert.AreEqual(page.parent.worldBound.width, page.worldBound.width, 1f, "fills its layer");
                Assert.AreEqual(PickingMode.Position, Takeover.Bar.Back.pickingMode, "takes taps again");
            }
            finally { UiEffects.Driver = keep; }
        }

        private MediaService Media => MediaService.Of(Session);
        private static MediaPageMount Item => MediaPageMount.Current;

        private IEnumerator OpenGalleryTile(int tile)
        {
            var gallery = MediaGalleryMount.Current?.Page;
            Assert.IsNotNull(gallery, "precondition: the card's gallery");
            for (int i = 0; i < 120 && (gallery.Tiles.Count <= tile || gallery.Tiles[tile].Root.worldBound.height <= 0f); i++) yield return null;
            yield return Tap(gallery.Tiles[tile].Root);
            yield return CardTestInput.Settle(0.4f);
            yield return CardTestInput.EffectsDone();
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.LastOrDefault(), "the tile opens its item");
            Assert.AreEqual(Media.Address, Router.Here, "the item's line on the path");
            Assert.AreSame(gallery.Tiles[tile].Root, Item.View.Path.Origin, "the item page grew from its tile");
        }

        private IEnumerator OpenCardsGallery()
        {
            yield return OpenCard(Painting);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet);
            Assert.IsTrue(Card.OpenMedia(Card.MediaSetOf(MediaSet.PlacePrefix + Painting), "", null, MediaOrigin.Kind.CardBar), "the bar's Media");
            yield return CardTestInput.Settle(0.5f);
        }

        [UnityTest]
        public IEnumerator MediaItem_LeftInFull_ComesBackInFull_ControlsShown_AndBackLeavesFullFirst()
        {
            yield return OpenCardsGallery();
            yield return OpenGalleryTile(0);
            string first = Router.Here, item = Media.State.Item;
            yield return Tap(Item.View.Root.Q<TsIconButton>("slot-full"));
            Assert.IsTrue(Item.Page.IsFull, "precondition: Full");
            float wait = Media.Settings.item.full_controls_s > 0f ? Media.Settings.item.full_controls_s : MediaKitDefaults.FullControlsS;
            yield return new WaitForSecondsRealtime(wait + 0.4f);
            Assert.IsTrue(Item.Page.Bare, "precondition: the controls hid");

            Media.Follow("poi:" + Painting + "/m:" + Media.State.List.First(k => k != item), Media.Address);
            yield return CardTestInput.Settle(0.5f);
            Router.Back();
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(first, Router.Here, "‹: the first item's line");
            Assert.IsTrue(Item.Page.IsFull, "it comes back in Full, as left");
            Assert.IsFalse(Item.Page.Bare, "with its controls shown");

            Router.Back();
            yield return CardTestInput.Settle(0.3f);
            Assert.IsFalse(Item.Page.IsFull, "Back leaves Full first");
            Assert.AreEqual(first, Router.Here, "and stays on the item's line");
            Router.Back();
            yield return CardTestInput.Settle(0.5f);
            Assert.AreNotEqual(first, Router.Here, "then Back leaves the page");
        }

        [UnityTest]
        public IEnumerator MediaItem_PointAndStop_AfterAPlaceLink_BackAsLeft()
        {
            yield return OpenCardsGallery();
            yield return OpenGalleryTile(0);
            string first = Router.Here;
            Item.Page.State.Point = "d:x";
            Item.Page.State.Item.Mode = ItemSplitRule.Max;
            Media.Follow("poi:" + Lamp, Media.Address);
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(CardPath.AddressOf(Lamp), Router.Here, "a place link: the place's line");
            Assert.AreEqual(PathJump.Link, Router.List()[0].Jump);
            Assert.IsFalse(Item.View.IsOpen, "Media closed");
            Router.Back();
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(first, Router.Here, "‹: the item's line");
            Assert.AreEqual("d:x", Item.Page.State.Point, "its point as left");
            Assert.AreEqual(ItemSplitRule.Max, Item.Page.State.Item.Mode, "its panel height as left");
        }

        [UnityTest]
        public IEnumerator ALinkedCard_ItsMenuClosesFirst_ThenBackGoesAlongThePath_NotDownItsStops()
        {
            yield return OpenCardsGallery();
            yield return OpenGalleryTile(0);
            string first = Router.Here;
            Media.Follow("poi:" + Lamp, Media.Address);
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(CardPath.AddressOf(Lamp), Router.Here, "precondition: the linked card's line");
            var stop = Sheet.Stop;
            Sheet.Overlay.Open("back-test", new VisualElement(), null);
            Assert.IsTrue(Sheet.Overlay.IsOpen, "precondition: a menu over the linked card");
            Router.Back();
            yield return CardTestInput.Settle(0.3f);
            Assert.IsFalse(Sheet.Overlay.IsOpen, "‹ 1: the menu closed");
            Assert.AreEqual(CardPath.AddressOf(Lamp), Router.Here, "still the card's line");
            Assert.AreEqual(stop, Sheet.Stop, "and the card where it was");
            Router.Back();
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(first, Router.Here, "‹ 2: back along the path, not down the card's stops");
        }

        [UnityTest]
        public IEnumerator ACardWithNoPathLine_StillStepsDownItsStops()
        {
            yield return OpenCard(Lamp);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet);
            var path = Router.State.History;
            path.RemoveRange(1, path.Count - 1);
            Assert.AreEqual("", Router.Here, "precondition: no line on the path");
            Router.Back();
            yield return CardTestInput.UntilSettled(Sheet);
            Assert.IsTrue(Sheet.IsOpen, "the card stays open");
            Assert.AreEqual(SheetStopRule.Stop.Half, Sheet.Stop, "‹: Full -> Half, as the base did");
        }

        [UnityTest]
        public IEnumerator TheCardOnTheWall_Back_ClosesItsPanel_TheCardGoesToTheMini()
        {
            yield return OpenCard(Painting);
            Assert.IsTrue(Card.FlowOn, "the main screen runs the card's flow");
            Card.GoTo(CardFlowRule.Place.Tablet);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(CardFlowRule.Place.Tablet, Card.FlowPlace, "precondition: the card on the wall");
            var panel = Card.OnWall.Opened;
            Router.Back();
            yield return CardTestInput.Settle(0.3f);
            Assert.IsFalse(panel.IsOpen, "‹ closes the card's panel");
            Assert.IsTrue(Sheet.IsOpen, "the card stays");
            Assert.AreEqual(CardFlowRule.Place.Mini, Card.FlowPlace, "‹ at Tablet -> the Mini (Q3)");
        }

        [UnityTest]
        public IEnumerator MediaItem_FromTheCardsGallery_BackAsLeft_TheFilter_ThenThePanelTimeAndFilterAfterALink()
        {
            yield return OpenCardsGallery();
            string card = CardPath.AddressOf(Painting);
            Assert.AreEqual(card, Router.Here, "MD-677: the card's gallery has no line");
            Media.Filter(new GalleryFilter { Kind = MediaRecordKinds.Picture }, WallTimeHost.Of(Session)?.State?.Rule, System.DateTime.Now.Year);
            yield return CardTestInput.Settle(0.4f);
            int shown = Media.State.List.Count;
            Assert.Greater(shown, 1, "precondition: two pictures at least");

            yield return OpenGalleryTile(0);
            Router.Back();
            yield return CardTestInput.Settle(0.5f);
            yield return CardTestInput.EffectsDone();
            Assert.AreEqual(card, Router.Here, "‹: the card's line");
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery }, Media.Levels, "Media steps back to the card's gallery");
            Assert.AreEqual(MediaRecordKinds.Picture, Media.State.Filter.Kind, "with its filter");
            Assert.AreEqual(shown, Media.State.List.Count);
            Assert.IsFalse(Item.View.IsOpen, "the item page went back into its tile");
            Assert.AreEqual(DisplayStyle.None, Item.View.Root.resolvedStyle.display);

            yield return OpenGalleryTile(0);
            string first = Router.Here, item = Media.State.Item;
            Item.Page.State.Item.Mode = ItemSplitRule.Max;
            Item.Page.State.At = 3.25f;
            string other = Media.State.List.First(k => k != item);
            Media.Follow("poi:" + Painting + "/m:" + other, Media.Address);
            yield return CardTestInput.Settle(0.5f);
            Assert.AreNotEqual(first, Router.Here, "a link: a new line");
            Assert.AreEqual(PathJump.Link, Router.List()[0].Jump);
            Assert.AreEqual(first, Router.List()[1].Address, "over the first item's line");

            Router.Back();
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(first, Router.Here, "‹: the first item's line");
            Assert.IsTrue(Item.View.IsOpen);
            Assert.AreEqual(item, Media.State.Item, "the first item again");
            Assert.AreEqual(ItemSplitRule.Max, Item.Page.State.Item.Mode, "its panel as left");
            Assert.AreEqual(3.25f, Item.Page.State.At, 0.001f, "its time as left (paused there)");
            Assert.AreEqual(shown, Media.State.List.Count, "its filtered list as left (not the whole set)");
            Assert.AreEqual(MediaRecordKinds.Picture, Media.State.Filter.Kind, "with its filter");

            Router.Back();
            yield return CardTestInput.Settle(0.5f);
            yield return CardTestInput.EffectsDone();
            Assert.AreEqual(card, Router.Here, "‹: the card's line");
            Assert.IsFalse(Item.View.IsOpen, "the item page left");
            CollectionAssert.AreEqual(new[] { MediaDepthRule.Gallery }, Media.Levels, "the card's gallery under it came back");
            Assert.AreEqual(MediaRecordKinds.Picture, Media.State.Filter.Kind, "its filter chip still on");
            Assert.AreEqual(shown, MediaGalleryMount.Current.Page.Tiles.Count, "the same 7 tiles");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "the card as left");
        }

        [UnityTest, Explicit("prints: U-KIT-PAGE build A sheet")]
        public IEnumerator Prints_BlockPage_OpenCloseReturn_FourLooks()
        {
            var keep = UiEffects.Driver;
            double t = 0;
            UiEffects.Driver = new UiEffectDriver(() => t);
            try
            {
                foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
                {
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode(mode);
                    string look = style + "_" + mode;
                    yield return OpenCard(Painting);
                    string key = BlockOf(Painting, BuiltInBlocks.StoryKind);
                    var slot = Sheet.Stack.SlotOfBlock(key);
                    Sheet.Stack.Scroll.ScrollTo(slot);
                    yield return CardTestInput.Settle(0.3f);

                    t = 0;
                    Sheet.OpenFullView(key);
                    yield return Frames(3);
                    yield return Shot("open-block_" + look + "_0");
                    t = 0.15;
                    yield return Frames(2);
                    yield return Shot("open-block_" + look + "_1");
                    t = 10;
                    yield return Frames(2);
                    yield return CardTestInput.Settle(0.3f);
                    yield return Shot("open-block_" + look + "_2");

                    var scroll = Sheet.FullView.Scroll;
                    scroll.scrollOffset = new Vector2(0f, Mathf.Round(scroll.verticalScroller.highValue * 0.6f));
                    yield return CardTestInput.Settle(0.3f);
                    yield return Shot("return-as-left_" + look + "_0");
                    Card.OpenMedia(Card.MediaSetOf(MediaSet.PlacePrefix + Painting), "m_painting_4", null);
                    t = 20;
                    yield return Frames(3);
                    t = 30;
                    yield return CardTestInput.Settle(0.3f);
                    Item.View.Path.Back();
                    yield return Frames(3);
                    t = 40;
                    yield return Frames(2);
                    yield return CardTestInput.Settle(0.3f);
                    yield return Shot("return-as-left_" + look + "_1");

                    t = 50;
                    Takeover.View.Path.Back();
                    yield return Frames(3);
                    yield return Shot("close-block_" + look + "_0");
                    t = 50.15;
                    yield return Frames(2);
                    yield return Shot("close-block_" + look + "_1");
                    t = 60;
                    yield return Frames(2);
                    yield return CardTestInput.Settle(0.3f);
                    yield return Shot("close-block_" + look + "_2");
                    Router.ClosePath();
                    yield return CardTestInput.Settle(0.3f);
                }

                ThemeController.SetTheme("premium");
                ThemeController.SetMode("light");
                ThemeController.SetMotion(MotionLevel.Reduced, false);
                yield return OpenCard(Painting);
                string block = BlockOf(Painting, BuiltInBlocks.StoryKind);
                Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOfBlock(block));
                yield return CardTestInput.Settle(0.3f);
                t = 100;
                Sheet.OpenFullView(block);
                yield return Frames(3);
                t = 100.1;
                yield return Frames(2);
                yield return Shot("reduce_open_premium_light_1");
                t = 110;
                yield return Frames(2);
                Takeover.View.Path.Back();
                yield return Frames(3);
                t = 110.1;
                yield return Frames(2);
                yield return Shot("reduce_close_premium_light_1");
                t = 120;
                yield return Frames(2);
            }
            finally
            {
                UiEffects.Driver = keep;
                ThemeController.SetMotion(MotionLevel.Follow, false);
                ThemeController.SetTheme("premium");
                ThemeController.SetMode("light");
            }
        }

        [UnityTest, Explicit("prints: U-KIT-PAGE build B sheet")]
        public IEnumerator Prints_MediaItem_OpenReturnClose_FourLooks()
        {
            const string B = "U-KIT-PAGE-B";
            var keep = UiEffects.Driver;
            double t = 0;
            UiEffects.Driver = new UiEffectDriver(() => t);
            try
            {
                foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
                {
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode(mode);
                    string look = style + "_" + mode;
                    yield return OpenCard(Painting);
                    Sheet.SetStop(SheetStopRule.Stop.Full);
                    yield return CardTestInput.UntilSettled(Sheet);
                    Card.OpenMedia(Card.MediaSetOf(MediaSet.PlacePrefix + Painting), "", null, MediaOrigin.Kind.CardBar);
                    Media.Filter(new GalleryFilter { Kind = MediaRecordKinds.Picture }, WallTimeHost.Of(Session)?.State?.Rule, System.DateTime.Now.Year);
                    t += 10;
                    yield return CardTestInput.Settle(0.6f);
                    var gallery = MediaGalleryMount.Current.Page;
                    for (int i = 0; i < 120 && (gallery.Tiles.Count < 2 || gallery.Tiles[1].Root.worldBound.height <= 0f); i++) yield return null;
                    var tile = gallery.Tiles[1];
                    yield return Shot("open-item_" + look + "_0", B);
                    double at = t;
                    Media.Open(Media.Set, CarouselRule.KeyOf(tile.Record), new MediaOrigin(Media.Origin?.Path ?? "", tile.Root, "", MediaOrigin.Kind.GalleryTile));
                    yield return Frames(3);
                    t = at + 0.15;
                    yield return Frames(2);
                    yield return Shot("open-item_" + look + "_1", B);
                    t = at + 10;
                    yield return Frames(2);
                    yield return CardTestInput.Settle(0.4f);
                    yield return Shot("open-item_" + look + "_2", B);

                    string item = Media.State.Item;
                    Item.Page.State.Item.Mode = ItemSplitRule.Max;
                    Media.Follow("poi:" + Painting + "/m:" + Media.State.List.First(k => k != item), Media.Address);
                    t += 10;
                    yield return CardTestInput.Settle(0.4f);
                    yield return Shot("return-item_" + look + "_0", B);
                    Router.Back();
                    t += 10;
                    yield return CardTestInput.Settle(0.4f);
                    yield return Shot("return-item_" + look + "_1", B);

                    Router.ClosePath();
                    t += 10;
                    yield return CardTestInput.Settle(0.3f);
                    yield return OpenCard(Painting);
                    Sheet.SetStop(SheetStopRule.Stop.Full);
                    yield return CardTestInput.UntilSettled(Sheet);
                    Card.OpenMedia(Card.MediaSetOf(MediaSet.PlacePrefix + Painting), "", null, MediaOrigin.Kind.CardBar);
                    Media.Filter(new GalleryFilter { Kind = MediaRecordKinds.Picture }, WallTimeHost.Of(Session)?.State?.Rule, System.DateTime.Now.Year);
                    t += 10;
                    yield return CardTestInput.Settle(0.6f);
                    gallery = MediaGalleryMount.Current.Page;
                    for (int i = 0; i < 120 && (gallery.Tiles.Count < 2 || gallery.Tiles[1].Root.worldBound.height <= 0f); i++) yield return null;
                    tile = gallery.Tiles[1];
                    Media.Open(Media.Set, CarouselRule.KeyOf(tile.Record), new MediaOrigin(Media.Origin?.Path ?? "", tile.Root, "", MediaOrigin.Kind.GalleryTile));
                    t += 10;
                    yield return CardTestInput.Settle(0.4f);
                    at = t;
                    Item.View.GoBack();
                    yield return Frames(3);
                    yield return Shot("close-item_" + look + "_0", B);
                    t = at + 0.15;
                    yield return Frames(2);
                    yield return Shot("close-item_" + look + "_1", B);
                    t = at + 10;
                    yield return Frames(2);
                    yield return CardTestInput.Settle(0.4f);
                    yield return Shot("close-item_" + look + "_2", B);
                    if (Media.IsOpen) Media.Close();
                    Router.ClosePath();
                    t += 10;
                    yield return CardTestInput.Settle(0.3f);
                }
            }
            finally
            {
                UiEffects.Driver = keep;
                ThemeController.SetTheme("premium");
                ThemeController.SetMode("light");
            }
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static IEnumerator Shot(string name, string folder = "U-KIT-PAGE-A")
        {
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(folder, name + ".png"), shot.EncodeToPNG()); }
            finally { Object.Destroy(shot); }
        }

        [UnityTest, Explicit("prints: U-NAV-CRUMB sheet")]
        public IEnumerator Prints_LongPathLine_WholeNames_FourLooks()
        {
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                string look = style + "_" + mode;
                yield return LongPath();
                yield return OpenPage(BuiltInBlocks.TimelineKind);
                var line = Takeover.Bar.Path;
                Assert.AreEqual(4, Router.Crumb().Pages, "precondition: a 4-page path");
                foreach (float width in new[] { 0f, 190f, 120f })
                {
                    if (width > 0f) { line.style.width = width; line.style.flexGrow = 0f; }
                    yield return CardTestInput.Settle(0.3f);
                    Debug.Log("[U-NAV-CRUMB] " + look + " " + width + " pt: " + line.Text + (line.PreviousCut ? "  (previous cut)" : ""));
                    yield return Shot("path_" + look + "_" + (int)width, "U-NAV-CRUMB");
                }
                line.style.width = StyleKeyword.Null;
                line.style.flexGrow = StyleKeyword.Null;
                Takeover.Close();
                Router.ClosePath();
                yield return Frames(4);
            }
        }

        [UnityTest, Explicit("prints: U-VEIL-GLASS veil sheet")]
        public IEnumerator Prints_PathListAndGalleryFilters_TheGlassVeil_FourLooks()
        {
            const string R = "rounds/U-VEIL-GLASS/raw";
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                string look = style + "_" + mode;
                yield return OpenCardsGallery();
                var gallery = MediaGalleryMount.Current.Page;
                gallery.Scroll.scrollOffset = new Vector2(0f, 400f);
                yield return CardTestInput.Settle(0.8f);
                yield return Tap(gallery.Field);
                yield return CardTestInput.Settle(0.6f);
                Assert.AreEqual(DisplayStyle.Flex, gallery.Veil.resolvedStyle.display, "precondition: the filters over the gallery, with the veil");
                yield return Shot("veil_filters_" + look, R);
                gallery.ShowFilters(false);
                gallery.Scroll.scrollOffset = Vector2.zero;
                yield return CardTestInput.Settle(0.5f);
                yield return OpenGalleryTile(0);
                Item.View.OpenList();
                yield return CardTestInput.Settle(0.5f);
                Assert.IsTrue(Item.View.List != null && Item.View.List.IsOpen, "precondition: the list over the item");
                yield return Shot("veil_item_" + look, R);
                Item.View.List.Close();
                if (Media.IsOpen) Media.Close();
                Router.ClosePath();
                yield return CardTestInput.Settle(0.3f);

                yield return LongPath();
                yield return OpenPage(BuiltInBlocks.TimelineKind);
                yield return Tap(Takeover.Bar.Path);
                yield return CardTestInput.Settle(0.4f);
                yield return Shot("veil_page_" + look, R);
                Takeover.List.Close();
                Takeover.Close();
                Router.ClosePath();
                yield return Frames(4);
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
        }

        [UnityTest, Explicit("prints: U-NAV-LIST sheet")]
        public IEnumerator Prints_PathList_FourAndTwelvePages_FourLooks()
        {
            const string R = "rounds/U-NAV-LIST/raw";
            string[] others = { "painting_economic", "lamp_economic", "painting_military", "lamp_military", "painting_religious", "lamp_religious",
                "painting_residential", "lamp_residential", "camera" };
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                ThemeController.SetTheme(style);
                ThemeController.SetMode(mode);
                string look = style + "_" + mode;
                yield return LongPath();
                yield return OpenPage(BuiltInBlocks.TimelineKind);
                yield return Tap(Takeover.Bar.Path);
                Assert.AreEqual(3, Takeover.List.PageRows.Count, "precondition: 4 pages");
                yield return Shot("list4_" + look, R);
                Takeover.List.Close();
                Takeover.Close();
                Router.ClosePath();
                yield return Frames(4);

                yield return OpenCard(Painting);
                foreach (string poi in others) Router.Visit(CardPath.AddressOf(poi), CardPath.Kind, "link");
                Sheet.Path.OpenOther(Lamp);
                SelectionEventBus.Select(Lamp);
                yield return CardTestInput.UntilSettled(Sheet);
                Sheet.SetStop(SheetStopRule.Stop.Half);
                yield return CardTestInput.UntilSettled(Sheet);
                yield return CardTestInput.Settle(0.3f);
                yield return OpenPage(BuiltInBlocks.TimelineKind);
                yield return Tap(Takeover.Bar.Path);
                var list = Takeover.List;
                Debug.Log("[U-NAV-LIST] " + look + " rows " + list.PageRows.Count);
                yield return Shot("long_top_" + look, R);
                TsScroll.Drag(list.Scroll, -list.Scroll.verticalScroller.highValue * 0.5f);
                yield return CardTestInput.Settle(0.3f);
                yield return Shot("long_mid_" + look, R);
                list.Close();
                Takeover.Close();
                Router.ClosePath();
                yield return Frames(4);
            }
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
        }

        [UnityTest]
        public IEnumerator OffTheRoot_ARealDragDownAtHalf_StillMinimisesTheCard()
        {
            yield return LongPath();
            Assert.AreEqual(DisplayStyle.None, Head.Down.resolvedStyle.display, "precondition: off the root, no ⌄");
            Assert.AreEqual(CardFlowRule.Place.Half, Card.FlowPlace, "precondition: the card at Half");
            string here = Router.Here;
            var panel = Sheet.Root.panel;
            var strip = Sheet.Handle.worldBound;
            Vector2 at = new(float.NaN, strip.center.y);
            for (float x = strip.xMin + 2f; x < strip.xMax && float.IsNaN(at.x); x += 2f)
            {
                var picked = panel.Pick(new Vector2(x, strip.center.y));
                if (Sheet.DragsFrom(picked)) at.x = x;
            }
            Assert.IsFalse(float.IsNaN(at.x), "the card's top is open to a finger at Half " + strip);
            float now = 0f;
            Sheet.Drag.Clock = () => now;
            float down = (Sheet.Stops.Half - Sheet.Stops.Peek) * 0.8f;
            CardTestInput.TouchDown(panel, at);
            yield return null;
            Assert.IsTrue(Sheet.Drag.IsDragging, "the card's top takes the finger at Half off the root");
            for (int i = 1; i <= 6; i++)
            {
                now += 0.1f;
                CardTestInput.TouchMove(panel, at + new Vector2(0f, down * i / 6f));
                yield return null;
            }
            now += 0.1f;
            CardTestInput.TouchUp(panel, at + new Vector2(0f, down));
            Sheet.Drag.Clock = () => Time.unscaledTime;
            yield return CardTestInput.UntilSettled(Sheet);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(CardFlowRule.Place.Mini, Card.FlowPlace, "the drag down minimised the card (NB-69)");
            Assert.AreEqual(here, Router.Here, "the path kept: the Mini is no line of it (NB-62)");
        }

        [UnityTest]
        public IEnumerator PathTap_OpensTheList_RowsNewestFirst_HereChosen_StartMarked_ARowReturnsToItsPage()
        {
            yield return LongPath();
            yield return OpenPage(BuiltInBlocks.TimelineKind);
            yield return Tap(Takeover.Bar.Path);
            var list = Takeover.List;
            Assert.IsNotNull(list, "a tap on the path opened the list");
            Assert.IsTrue(list.IsOpen && Router.IsOpen(PathList.Overlay), "the list is the router's overlay");
            Assert.AreEqual(AppWords.Get("path_list_title"), list.Title.Words, "«Path history», no count");
            Assert.AreEqual(AppWords.Get("path_current"), list.Current.Words, "«Current page»");
            Assert.AreEqual(AppWords.Get("path_previous"), list.Section.Words, "«Previous pages»");
            Assert.AreEqual(list.Current.GetClasses().ToArray(), list.Section.GetClasses().ToArray(), "the two subtitles at one level");
            Assert.AreEqual(Takeover.TitleText, list.Here.Words, "the page's own name, no «You are here:»");
            Assert.IsTrue(list.Here.Chosen && list.Here.pickingMode == PickingMode.Ignore && !list.Here.focusable, "Chosen, not a target");
            Assert.AreEqual("glass", TsSurface.KindOf(list.Panel), "the normal glass, like the other panels");
            float thumb = float.NaN;
            foreach (var row in list.PageRows.Prepend(list.Here))
            {
                var face = row.Q(className: TsListRow.Block + "__pic") ?? row.Q(className: TsListRow.Block + "__well");
                Assert.IsNotNull(face, row.Words + ": a picture, else its kind's icon in a well");
                if (float.IsNaN(thumb)) thumb = face.resolvedStyle.width;
                Assert.Greater(thumb, 0f);
                Assert.AreEqual(thumb, face.resolvedStyle.width, 0.5f, row.Words + ": one thumbnail size (the row's token) for pictures and icon wells");
                Assert.AreEqual(thumb, face.resolvedStyle.height, 0.5f);
            }
            var rows = Router.List().Where(r => !r.Here).ToList();
            Assert.AreEqual(3, list.PageRows.Count, "the three pages before");
            CollectionAssert.AreEqual(rows.Select(r => r.Address).ToList(), list.PageAddresses.ToList(), "newest first");
            StringAssert.Contains(AppWords.Get("path_started"), PathListView.LineOf(rows.Last()), "the root: «Where you started»");
            Assert.GreaterOrEqual(list.Panel.worldBound.yMin, Takeover.Bar.worldBound.yMax - 1f, "the panel grows from the head's foot");
            yield return Print("08_path_list");

            yield return Tap(list.PageRows[2]);
            Assert.IsFalse(list.IsOpen, "a row closes the list");
            Assert.AreEqual(CardPath.AddressOf(Painting), Router.Here, "back at the painting's card");
            Assert.IsFalse(Takeover.IsOpen);
        }

        [UnityTest]
        public IEnumerator LongPressBack_OpensTheList_WithoutGoingBack_CancelVeilAndBackCloseIt()
        {
            yield return LongPath();
            string here = Router.Here;
            int asked = 0, backs = 0;
            Head.ListAsked += () => asked++;
            Head.BackPressed += () => backs++;
            yield return CardTestInput.Hold(Head.Back.panel, Head.Back.worldBound.center, LongPress.Seconds, () => asked > 0);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(0, backs, "the long press is no Back");
            Assert.AreEqual(1, asked, "‹ held asks for the list once");
            var list = Sheet.PathList;
            Assert.IsNotNull(list, "‹ held: the list");
            Assert.IsTrue(list.IsOpen);
            Assert.AreEqual(here, Router.Here, "the long press did not go back");
            yield return Print("08b_list_from_long_press");
            yield return Tap(list.Cancel);
            Assert.IsFalse(list.IsOpen, "Cancel closes it");
            Assert.AreEqual(here, Router.Here);

            yield return Tap(Head.Path);
            Assert.IsTrue(list.IsOpen);
            var below = list.Veil.worldBound;
            yield return CardTestInput.Tap(list.Veil.panel, new Vector2(below.center.x, below.yMax - 10f));
            yield return CardTestInput.Settle(0.3f);
            Assert.IsFalse(list.IsOpen, "a tap on the veil closes it");

            yield return Tap(Head.Path);
            Assert.IsTrue(list.IsOpen);
            Router.Back();
            yield return CardTestInput.Settle(0.3f);
            Assert.IsFalse(list.IsOpen, "Back closes the list first");
            Assert.AreEqual(here, Router.Here, "and nothing else");
        }

        [UnityTest]
        public IEnumerator GuideLanding_IsMarked_InTheList()
        {
            yield return OpenCard(Painting);
            Router.BeginGuide();
            yield return OpenPage(BuiltInBlocks.TimelineKind);
            Router.EndGuide();
            yield return OpenPage(BuiltInBlocks.StoryKind);
            yield return Tap(Takeover.Bar.Path);
            var rows = Router.List();
            Assert.AreEqual(3, rows.Count, "the story, the gallery the guide opened, the card");
            Assert.AreEqual(PathJump.Guide, rows[1].Jump, "precondition: the gallery is the guide's landing");
            StringAssert.Contains(AppWords.Get("path_guide"), PathListView.LineOf(rows[1]), "a page the guide opened reads «Azu showed you»");
            StringAssert.DoesNotContain(AppWords.Get("path_guide"), PathListView.LineOf(rows[2]));
            yield return Print("11_guide_list");
        }

        [UnityTest]
        public IEnumerator Close_EmptiesThePath_ToItsBase_HomeAndExplore()
        {
            yield return OpenCard(Painting);
            yield return OpenPage(BuiltInBlocks.TimelineKind);
            yield return Tap(Takeover.CloseAll);
            Assert.IsFalse(Takeover.IsOpen, "✕ closed the page");
            Assert.IsNull(Router.Crumb(), "the path is empty");
            Assert.AreEqual(RouterRule.Main, Router.View, "on Home");
            yield return Print("09_close_to_home");

            Router.Go(RouterRule.Explore);
            yield return CardTestInput.Settle(0.3f);
            SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(AppWords.Get("explore_title"), Router.Crumb().Base, "a path started in Explore says so");
            Assert.AreEqual(AppWords.Get("path_close_explore"), Sheet.CloseButton.tooltip, "✕: «Back to Explore»");
        }

        [UnityTest]
        public IEnumerator PathWords_Portuguese()
        {
            AppProfile.Service.Set(ProfileService.Lang, "pt", ProfileService.BarSource);
            yield return CardTestInput.Settle(0.3f);
            yield return OpenCard(Painting);
            yield return OpenPage(BuiltInBlocks.TimelineKind);
            yield return OpenPage(BuiltInBlocks.StoryKind);
            Assert.AreEqual("Início", Takeover.Bar.Path.Parts[0], "«Início» in Portuguese (the 3rd page: the path shows)");
            Assert.AreEqual("Voltar ao Início", Takeover.Bar.Close.tooltip);
            Assert.AreEqual("Voltar uma página", Takeover.Bar.Back.tooltip);
            yield return Tap(Takeover.Bar.Path);
            Assert.AreEqual("Histórico do caminho", Takeover.List.Title.Words);
            Assert.AreEqual("Página atual", Takeover.List.Current.Words);
            yield return Print("12_pt_list");
        }
    }
}
