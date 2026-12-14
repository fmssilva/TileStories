using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    // Phase A of the POI Detail Card (_3.1 section 7, 40-testing.md 4.4): the real PoiCardSheetView + header view in
    // the isolated gallery scene (Assets/Dev/CardGallery), fed CardGalleryDefinitions -- the same list the harness
    // shows. Per entry: it builds, sits at its stop, the half stop stays within 40%, the peek shows the whole title
    // and chip, no text runs out of the phone-width frame or under the X, text contrast >= 4.5:1, the X >= 44x44,
    // and a render Card_<entry>.png for the vision pass. Plus the sheet's own gestures on the gallery card.
    public partial class CardGalleryTests
    {
        private const string ScenePath = FrameworkPaths.CardGalleryScene;
        private CardGalleryHarness _harness;

        // One case per behaviour (_Test_Suite_1.md section 5); the whole entry matrix stays in the gallery scene for the eye.
        // - headers: per look, the long texts at every stop (the worst fit at each) and every other content at Full. A dropped short or
        //   no-subtitle entry at Peek / Half is proven by the long one at that stop (same look, same asserts, longer words) and by its own
        //   content at Full (whether the subtitle shows is the look's rule, not the stop's)
        private static string[] HeaderEntryNames => CardGalleryDefinitions.All
            .Where(e => e.IsHeader && (e.Content == "long" || e.Stop == SheetStopRule.Stop.Full)).Select(e => e.Name).ToArray();

        // - blocks: per kind, every content once (at its first look: a row left out, a missing file, no question is the kind's builder's
        //   rule, the same under every look, and that first entry carries the gallery's heading); per look, its long entry (its first when it
        //   has none): the look's worst fit, contrast and targets. A dropped (look, content) entry is proven by those two
        private static string[] BlockEntryNames
        {
            get
            {
                var blocks = CardGalleryDefinitions.All.Where(e => !e.IsHeader).ToList();
                var kept = new System.Collections.Generic.HashSet<string>();
                foreach (var kind in blocks.GroupBy(e => e.Kind))
                {
                    foreach (var content in kind.GroupBy(e => e.Content)) kept.Add(content.First().Name);
                    foreach (var look in kind.GroupBy(e => e.Variant))
                        kept.Add(look.Any(e => e.Content == "long") ? look.First(e => e.Content == "long").Name : look.First().Name);
                }
                return blocks.Where(e => kept.Contains(e.Name)).Select(e => e.Name).ToArray();
            }
        }

        private static int IndexOf(string name) => CardGalleryDefinitions.All.ToList().FindIndex(e => e.Name == name);

        // One screen pixel in panel units: layout snaps each edge to a physical pixel, so a width and a height set by the
        // same token may differ by up to that much (the honest tolerance whatever the Game view's size)
        private static float OnePixel(VisualElement e) => CardGalleryChecks.OnePixel(e);

        // Show a block entry and scroll its block into view; returns the block's view
        private IEnumerator ShowBlock(string name, System.Action<IBlockView> got)
        {
            _harness.Show(IndexOf(name));
            yield return CardGalleryChecks.SettledBlock(_harness, name, got);
        }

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
                _harness = Object.FindFirstObjectByType<CardGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds CardGalleryHarness");
            // - the 390 x 844 frame is already pinned for the whole run (FixedFrameForTheRun)
            _harness.EnsureBuilt();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            // - the harness configures the static marker palettes for the status entries, like a wall does
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterCardGalleryTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator EveryHeaderEntry_BuildsFitsReadsAndRenders([ValueSource(nameof(HeaderEntryNames))] string name)
        {
            int index = CardGalleryDefinitions.All.ToList().FindIndex(e => e.Name == name);
            var entry = CardGalleryDefinitions.All[index];
            _harness.Show(index);
            yield return CardTestInput.Settle();

            var sheet = _harness.Sheet;
            var header = (HeaderBlockView)sheet.Stack.BoundViews[0];
            Assert.AreEqual(entry.Stop, sheet.Stop, "rests at its stop");
            // - layout snaps to physical pixels: one screen pixel in panel units is the honest tolerance
            float onePixel = RuntimePanelUtils.ScreenToPanel(sheet.Root.panel, Vector2.right).x - RuntimePanelUtils.ScreenToPanel(sheet.Root.panel, Vector2.zero).x;
            Assert.AreEqual(sheet.Stops.HeightOf(entry.Stop), sheet.Root.resolvedStyle.height, onePixel + 0.01f, "the sheet is that stop's height once the animation ends");
            Assert.LessOrEqual(sheet.Stops.Half, sheet.Layer.layout.height * CardContainerSettings.HalfMaxRatioMax + 0.5f, "half is at most 40% of the screen");
            Assert.Greater(sheet.Stops.Peek, 0f, "peek was measured");

            // content
            Assert.AreEqual(entry.Title, header.TitleText);
            // - _3.3 P4.4a: the header names no category (Quick Facts > Show Category does)
            Assert.IsNull(header.Root.Q(className: "card-chip"), "no category chip in the header");
            var line = HeroLineRule.Of(entry.Subtitle, sheet.Context.Poi, sheet.Context.Taxonomy, sheet.Context.Language);
            bool subtitleExpected = entry.Variant != BuiltInBlocks.HeaderCompact && line.Words.Length > 0;
            Assert.AreEqual(subtitleExpected, header.SubtitleShown, "compact never shows the hero's line; every other look does when it has words (DC-311: no Subtitle = category and condition)");
            // - the picture looks: a hero first in the scroll, its picture really loaded; without a picture, the text-only look
            bool pictureLook = System.Array.IndexOf(BuiltInBlocks.HeaderImageVariants, entry.Variant) >= 0 || entry.Variant == BuiltInBlocks.HeaderVideoLoop || entry.Variant == BuiltInBlocks.HeaderModelTurntable;
            bool heroExpected = pictureLook && entry.Content != CardGalleryDefinitions.NoPicture;
            // - every header has a hero (P4.4a): over its picture for a picture look that has one, else the plain plate
            Assert.IsTrue(header.HasHero, "every header has a hero");
            Assert.AreEqual(0, sheet.Stack.Scroll.contentContainer.IndexOf(header.HeroPart), "the hero opens what scrolls, under the pinned bar");
            Assert.AreEqual(heroExpected, header.HasPicture, "a picture exactly for a picture look that has its picture");
            Assert.AreEqual(!heroExpected, header.HeroPart.ClassListContains(HeaderBlockView.PlateClass), "...else the plate");
            if (heroExpected)
            {
                if (entry.Variant == BuiltInBlocks.HeaderModelTurntable)
                    Assert.AreSame(header.Media, header.ModelView.Root.parent, "the hero holds the model view, not a picture");
                else
                {
                    Assert.IsNotNull(header.Picture.Texture, "the picture was loaded (lazily, on bind)");
                    Assert.AreEqual(1, _harness.Media.RefCount(header.Picture.Path), "...once, through the header's own media scope");
                }
            }

            // fit: inside the phone-width frame, the title clear of the X
            Rect frame = _harness.Frame.worldBound, card = sheet.Root.worldBound;
            Assert.AreEqual(frame.width, card.width, 0.5f, "the sheet spans the phone-width frame");
            var title = header.Root.Q<Label>("card-header-title");
            Assert.GreaterOrEqual(title.worldBound.xMin, sheet.CloseButton.worldBound.xMax - 0.5f, "the bar's title starts after the X (v5: the X at the left)");
            Assert.LessOrEqual(title.worldBound.xMax, sheet.Root.worldBound.xMax - (sheet.CloseButton.worldBound.xMax - sheet.Root.worldBound.xMin) + 0.5f, "...and ends as far from the right edge");
            Assert.AreEqual(WhiteSpace.NoWrap, title.resolvedStyle.whiteSpace, "...on one line");
            Assert.LessOrEqual(header.PeekPart.worldBound.yMax, card.yMin + sheet.Stops.Peek + 0.5f, "peek shows the whole bar");
            if (entry.Stop != SheetStopRule.Stop.Peek && subtitleExpected)
            {
                var subtitle = header.HeroPart.Q<Label>("card-header-subtitle");
                Assert.LessOrEqual(subtitle.worldBound.xMax, card.xMax + 0.5f, "the subtitle wraps inside the card");
                // - the hero takes its picture's proportion within its range (HeroRule.Height) and grows when its words need more (never squashed): the title always
                //   starts inside the card; a long title + line may push the line under Half's edge (the gallery's long entries), Full shows it all
                // - _3.3 S4a review: a picture's words sit FIXED at the hero's foot (the whole sheet at Full), so at Half they are still below
                //   the card's edge -- Half shows the picture's top; Full shows them
                if (!(header.HasPicture && entry.Stop == SheetStopRule.Stop.Half))
                    Assert.Less(header.HeroTitle.worldBound.yMin, card.yMax, "the hero's title starts inside the card at " + entry.Stop);
                if (entry.Stop == SheetStopRule.Stop.Full)
                    Assert.LessOrEqual(subtitle.worldBound.yMax, card.yMax + 0.5f, "the whole subtitle is visible at full");
            }

            // accessibility: the X's size and name; the contrast below, as SEEN
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(sheet.CloseButton.worldBound.width, sheet.CloseButton.worldBound.height),
                "the X is " + sheet.CloseButton.worldBound.size + ", below 44x44");
            Assert.AreEqual("Close", sheet.CloseButton.tooltip, "the X is named from the framework string table");
            // - _3.3 S4 third round (v5): the X is a thin mark in a 36 pt glass disc centred in its touch target; the card's ink on that glass
            //   everywhere, over the hero's picture too (mockup dc-01)
            bool onHero = sheet.Root.ClassListContains(BlockStackView.BarsOnHeroClass);
            var disc = sheet.CloseGlyph.parent;
            Assert.IsTrue(disc.ClassListContains(PoiCardSheetView.MarkDiscClass), "the X sits in its disc");
            Assert.AreEqual(CardTestInput.TokenPx("--ts-chrome-disc"), disc.worldBound.width, 0.5f, "a 36 pt disc");
            Assert.AreEqual(sheet.CloseButton.worldBound.center.x, disc.worldBound.center.x, 0.5f, "centred in its touch target");
            if (onHero)
            {
                Assert.IsTrue(CardTokenColours.TryResolve(sheet.Root, "--ts-ink", out var ink), "precondition: the card's ink resolves");
                Assert.AreEqual((Color32)ink, (Color32)sheet.CloseGlyph.resolvedStyle.color, "over the picture too: the mark in the card's ink on its glass disc (mockup dc-01, NB-98)");
                Assert.AreEqual(1f, sheet.TopShade.resolvedStyle.opacity, 0.01f, "...under the top strip");
            }

            // - the contrast as SEEN on the render, over the darkest and the lightest camera behind the card: since _3.3 P4.4b the bar is clear
            //   and what the words and the X lie on is drawn as pictures (the sheet's glass, the Top Band's fade, the plate) -- a colour walk
            //   up the parents finds none of them
            // - the bar's title only while the bar shows it (Peek, or the hero's title scrolled away): hidden, it draws nothing to read
            var seen = new System.Collections.Generic.List<(VisualElement Ink, VisualElement Area)>();
            if (header.BarTitleShown) seen.Add((title, title));
            else Assert.AreEqual(0f, title.resolvedStyle.opacity, 0.01f, "the bar's title is hidden while the hero's shows: nothing to read");
            // - the plate's line where a visitor sees it bare (a picture's words are measured over the picture: PoiCardHeroSceneTests)
            var sub = header.HeroPart.Q<Label>("card-header-subtitle");
            if (!header.HasPicture && CardTestInput.IsShown(sub, sheet.Root) && CardTestInput.VisibleStack(sheet).Contains(sub.worldBound.center))
                seen.Add((sub, sub));
            // - off the hero the X on its glass at 7:1 (D1); over the picture it is measured on the wall's renders (PoiCardChromeMarksSceneTests)
            if (!onHero) seen.Add((sheet.CloseGlyph, disc));
            if (seen.Count > 0)
            {
                // - a still frame: the open sections' drift, the card's light and the hero's pan / zoom held where
                //   they are (the hero's clock handed back after: its view is pooled for the next entry)
                CardTestInput.HoldSectionsStill(sheet);
                sheet.Stack.Light.Clock = () => 0f;
                sheet.Stack.Light.Tick();
                var heroClock = header.Clock;
                float heroNow = heroClock();
                header.Clock = () => heroNow;
                try
                {
                    yield return ThemePixelSet.SeenOverBackdrops("Card_" + entry.Name, seen, (backdrop, ink, read) =>
                    {
                        string what = ink == title ? "the bar's title" : ink == sub ? "the plate's line" : "the X";
                        float bar = ink == sheet.CloseGlyph ? 7f : UIAccessibility.MinRatioNormalText;
                        Assert.Greater(read.InkPixels, 0, "precondition: " + what + " draws pixels over " + backdrop);
                        Assert.GreaterOrEqual(read.Ratio, bar, what + " reads as seen over " + backdrop + ": " + read.Ratio.ToString("F2") + ":1 (worst pixel " + (Color32)read.Worst + ")");
                    });
                }
                finally { header.Clock = heroClock; }
            }

            yield return Render("Card_" + entry.Name);
        }

        // Every block entry, whatever its kind (CardGalleryChecks.AssertBlockEntry: it builds at the full stop, every shown text sits
        // inside the phone-width card and reads against what is behind it, every tap target is >= 44x44, its heading and gap are the
        // card's one look), and a render Card_<kind>_<variant>_<content>.png is saved for the vision pass
        [UnityTest]
        public IEnumerator EveryBlockEntry_BuildsFitsReadsAndRenders([ValueSource(nameof(BlockEntryNames))] string name)
        {
            var entry = CardGalleryDefinitions.All[IndexOf(name)];
            IBlockView view = null;
            yield return ShowBlock(name, v => view = v);
            CardGalleryChecks.AssertBlockEntry(_harness, entry, view);
            yield return Render("Card_" + entry.Name);
        }


        // The cause of the old 1.5 px flake: a height measured while the sheet still animated. The gallery sheet has no
        // height transition at all, so every geometry assert above measures a sheet at rest -- whatever the frame rate.
        [Category("CardSmoke")]
        [UnityTest]
        public IEnumerator TheGallerySheet_HasNoHeightAnimation_SoNoMeasurementRacesOne()
        {
            _harness.Show(IndexOf("header_text_only_long_peek"));
            yield return null;
            var sheet = _harness.Sheet;
            Assert.AreEqual("height", sheet.Root.resolvedStyle.transitionProperty.Single().ToString(), "precondition: the card animates its height (PoiCard.uss)");
            Assert.IsTrue(sheet.Root.resolvedStyle.transitionDuration.All(d => d.value == 0f), "the gallery runs it with a zero duration");
            var real = new PoiCardSheetView(new VisualElement(), BlockRegistry.Shared, System.Array.Empty<StyleSheet>());
            Assert.AreEqual(StyleKeyword.Null, real.Root.style.transitionDuration.keyword, "the real card keeps the stylesheet's duration: only the harness sets one");
        }

        [UnityTest]
        public IEnumerator TheSheet_DragsUpThroughItsStops_AndPullingItDownCloses()
        {
            _harness.Show(CardGalleryDefinitions.All.ToList().FindIndex(e => e.Stop == SheetStopRule.Stop.Peek && e.Variant == BuiltInBlocks.HeaderTextOnly));
            yield return CardTestInput.Settle();
            var sheet = _harness.Sheet;

            yield return CardTestInput.Drag(sheet.Handle, -(sheet.Stops.Half - sheet.Stops.Peek), slowSheet: sheet);
            yield return CardTestInput.Settle();
            Assert.AreEqual(SheetStopRule.Stop.Half, sheet.Stop, "a slow drag up by the peek-half gap lands on half");

            yield return CardTestInput.Drag(sheet.Stack.HeaderSlot, -(sheet.Stops.Full - sheet.Stops.Half), slowSheet: sheet);
            yield return CardTestInput.Settle();
            Assert.AreEqual(SheetStopRule.Stop.Full, sheet.Stop, "the header drags the sheet too");
            // - layout snaps to physical pixels: one screen pixel in panel units is the honest tolerance (as for every header entry)
            float onePixel = RuntimePanelUtils.ScreenToPanel(sheet.Root.panel, Vector2.right).x - RuntimePanelUtils.ScreenToPanel(sheet.Root.panel, Vector2.zero).x;
            Assert.AreEqual(sheet.Stops.Full, sheet.Root.resolvedStyle.height, onePixel + 0.01f);

            yield return CardTestInput.Drag(sheet.Handle, sheet.Stops.Full - sheet.Stops.Peek * 0.3f, frames: 20);
            Assert.IsFalse(sheet.IsOpen, "pulled below peek: the card closes (the harness closes on CloseRequested)");
        }

        [UnityTest]
        public IEnumerator AQuickSwipeUpFromPeek_GoesToHalf_EvenReleasedNearPeek()
        {
            _harness.Show(CardGalleryDefinitions.All.ToList().FindIndex(e => e.Stop == SheetStopRule.Stop.Peek));
            yield return CardTestInput.Settle();
            var sheet = _harness.Sheet;
            float shortMove = (sheet.Stops.Half - sheet.Stops.Peek) * 0.3f;
            yield return CardTestInput.Drag(sheet.Handle, -shortMove, frames: 2);
            yield return CardTestInput.Settle();
            Assert.AreEqual(SheetStopRule.Stop.Half, sheet.Stop, "a flick counts, not only where the finger stopped");
        }

        [UnityTest]
        public IEnumerator TheX_AsksToClose()
        {
            _harness.Show(0);
            yield return CardTestInput.Settle();
            int asked = 0;
            _harness.Sheet.CloseRequested += () => asked++;
            using (var e = NavigationSubmitEvent.GetPooled())
            {
                e.target = _harness.Sheet.CloseButton;
                _harness.Sheet.CloseButton.SendEvent(e);
            }
            yield return null;
            Assert.AreEqual(1, asked);
            Assert.IsFalse(_harness.Sheet.IsOpen);
        }

        // Save what the Game view shows under TestEvidence/Card
        private static IEnumerator Render(string name) => CardGalleryChecks.Render(name);

        // A star glyph's own centre in panel units: CardIcons.StarCentre inside the largest centred square of the glyph (as Draw paints it)
        private static Vector2 StarCentreOf(VisualElement glyph)
        {
            Rect box = glyph.worldBound;
            float side = Mathf.Min(box.width, box.height);
            var origin = new Vector2(box.x + (box.width - side) * 0.5f, box.y + (box.height - side) * 0.5f);
            return origin + CardIcons.StarCentre * side;
        }
            // ---------------- Tier 2: pictures (_3.1 step 7) ----------------

        // The colour a real render shows at a panel position (the shared helper)
        private static IEnumerator PixelAt(VisualElement inPanel, Vector2 panelPoint, System.Action<Color> got) =>
            CardGalleryChecks.PixelAt(inPanel, panelPoint, got);

        private static void AssertColour(Color expected, Color seen, string what)
        {
            Assert.AreEqual(expected.r, seen.r, 0.04f, what + " (red)");
            Assert.AreEqual(expected.g, seen.g, 0.04f, what + " (green)");
            Assert.AreEqual(expected.b, seen.b, 0.04f, what + " (blue)");
        }

        private static Color PictureColour(string name) => CardGalleryDefinitions.Pictures[name].Colour;

        private IEnumerator ShowHeader(string name)
        {
            _harness.Show(IndexOf(name));
            yield return CardTestInput.Settle();
        }

        private HeaderBlockView GalleryHeader => (HeaderBlockView)_harness.Sheet.Stack.BoundViews[0];

        // A real body field long enough that the Full stop's stack genuinely overflows its viewport (a lone header never
        // does at the 390x844 fixed frame: 224pt of content vs 532-658pt of viewport)
        private static BlockFieldValue LongBody() => new()
        {
            key = BuiltInBlocks.RichTextBodyField,
            text = new System.Collections.Generic.List<ScopeCell>
            {
                new ScopeCell("en", string.Join(" ", System.Linq.Enumerable.Repeat(
                    "A real paragraph of visitor text, long enough on its own that the stack truly overflows the Full stop's viewport and a wheel genuinely scrolls it.", 24))),
            },
        };

        private static BlockFieldValue LocalizedField(string key, string value) => new()
        {
            key = key,
            text = new System.Collections.Generic.List<ScopeCell> { new ScopeCell("en", value) },
        };


        // The events the gallery card's sink was told, in order: a real ICardEvents implementation that keeps them
        private sealed class RecordingEvents : ICardEvents
        {
            public readonly System.Collections.Generic.List<CardEvent> Raised = new();
            public void Raise(CardEvent cardEvent) => Raised.Add(cardEvent);
        }

        // Scroll `target` where a finger reaches, then a real tap on its centre: what a visitor does when the block is taller than what
        // shows (an answer's verdict pushes Previous / Next below the visible part of the card; the Navigation Bar floats over its foot)
        private IEnumerator ScrollAndTap(VisualElement target)
        {
            yield return CardTestInput.TapInReach(_harness.Sheet, target);
            yield return null;
        }

        private static string StateKeyOf(string entry, int row = 0) =>
            "ts.card.gallery." + entry + "." + CardGalleryDefinitions.QuizBlockKey + ".answer-" + row;
    }
}
