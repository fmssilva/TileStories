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
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Tests
{
    // Media's gallery page in the card on the REAL LivingRoom painting (U-MD4b part 1, md-01 / md-22; its implicit set, dated in step 0):
    // a real tap on the card bar's Media opens the gallery over the blocks (MD-326 CardBar, All; the card's head and bar stay); the
    // Field-button opens the one panel (MD-481); a kind filters the grid and the Field's words; a period filters and moves the wall's
    // clock (TimeState, MD-51/75); a tile opens its item with the filtered list (GalleryTile) and Back returns to the gallery with its
    // filter; another bar group closes the gallery. The Explicit prints feed the md-01 / md-22 sheets (TestEvidence/U-MD4b, x2).
    [Category("AppShell")]
    [Category("Media")]
    public class MediaGallerySceneTests : SearchSceneFixture
    {
        private const string Folder = "U-MD4b", Place = "painting";
        private MediaService Media => MediaService.Of(Session);
        private MediaGalleryPage Page => MediaGalleryMount.Current?.Page;
        private TimeState Clock => WallTimeHost.Of(Session)?.State;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            Clock?.Home();
            ThemeController.SetTheme("premium");
            ThemeController.SetMode("light");
            yield return null;
        }

        private IEnumerator OpenCard()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Card.Sheet);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
        }

        // The bar's Media item, tapped for real
        private IEnumerator TapBarMedia()
        {
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(index, 0, "the painting's bar has Media");
            yield return Tap(bar.Drawing.Items[index + bar.Actions.Count].Button);
            yield return CardTestInput.Settle(0.5f);
        }

        private static IEnumerator Tap(VisualElement e)
        {
            Assert.IsNotNull(e?.panel, "a live element");
            Assert.Greater(e.worldBound.height, 0f, e.name + ": on the screen");
            yield return CardTestInput.Tap(e.panel, e.worldBound.center);
            yield return CardTestInput.Settle(0.3f);
            yield return CardTestInput.EffectsDone();
        }

        private IEnumerator OpenGallery()
        {
            yield return OpenCard();
            yield return TapBarMedia();
            Assert.IsNotNull(Page, "the gallery page is mounted");
            Assert.IsTrue(Card.Sheet.PageShown, "in the card's page slot");
        }

        [UnityTest]
        public IEnumerator TheBarsMedia_OpensTheGallery_All_OverTheBlocks_AndAnotherGroupClosesIt()
        {
            yield return OpenGallery();
            Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.Last(), "the gallery level (MD-326: the card bar -> the gallery)");
            Assert.AreEqual(MediaOrigin.Kind.CardBar, Media.Origin.Way);
            Assert.IsTrue(GalleryFilterRule.IsAll(Media.State.Filter), "All");
            Assert.AreEqual(Media.Set.Items.Count, Page.Tiles.Count, "every record of the set is a tile");
            Assert.AreEqual(TileShape.Big, Page.Tiles[0].TileShape, "the big tile first (MD-131)");
            Assert.AreEqual(MediaHighlightsRule.Pick(Media.Set).First(), Page.Tiles[0].Record, "the highlights' first (one reader)");
            Assert.Greater(Page.Root.worldBound.height, 0f, "the page shows");
            Assert.AreEqual(Visibility.Hidden, Card.Sheet.Stack.Scroll.resolvedStyle.visibility, "the blocks under it out of sight");
            Assert.Greater(Card.Sheet.Slots.Bar.Drawing.worldBound.height, 0f, "the card's bar stays");
            Assert.That(Page.Field.Lead, Does.EndWith(Media.Set.Items.Count.ToString()), "the Field: All and the count");

            var bar = Card.Sheet.Slots.Bar;
            int other = bar.Entries.ToList().FindIndex(e => e.Item.Families == null || e.Item.Families.Count == 0 || e.Item.Families[0] != BuiltInFamilies.Media);
            Assert.GreaterOrEqual(other, 0);
            yield return Tap(bar.Drawing.Items[other + bar.Actions.Count].Button);
            yield return CardTestInput.Settle(0.5f);
            Assert.IsFalse(Media.IsOpen, "another group closes the gallery");
            Assert.IsFalse(Card.Sheet.PageShown, "the page slot empties");
        }

        [UnityTest]
        public IEnumerator TheField_OpensThePanel_AKindFilters_APeriodFiltersAndMovesTheClock()
        {
            yield return OpenGallery();
            yield return Tap(Page.Field);
            Assert.IsTrue(Page.FiltersOpen, "the Field opens the one panel (MD-481)");
            Assert.IsTrue(Page.Field.Open);
            int all = Page.Tiles.Count;

            int picture = Page.Filters.KindKeys.ToList().IndexOf(MediaRecordKinds.Picture);
            Assert.Greater(picture, 0, "the rail holds Photos");
            yield return Tap(Page.Filters.Rows.Kinds[picture]);
            Assert.AreEqual(MediaRecordKinds.Picture, Media.State.Filter.Kind);
            Assert.Less(Page.Tiles.Count, all, "the grid filters");
            Assert.IsTrue(Page.Tiles.All(t => t.Kind == MediaRecordKinds.Picture), "only pictures");
            Assert.IsTrue(Page.Field.Chosen, "the Field is chosen");
            Assert.That(Page.Field.Lead, Does.EndWith(Page.Tiles.Count.ToString()));
            yield return Tap(Page.Filters.Rows.Kinds[picture]);
            Assert.AreEqual("", Media.State.Filter.Kind, "the kind again = All");

            double before = Clock.ValueOf(Clock.Rule.YearsId);
            var points = Page.Filters.Points.ToList();
            int at = points.FindIndex(s => TimeRule.StopIndex(Clock.Rule.YearsAxis, s.id) != (int)before);
            Assert.GreaterOrEqual(at, 0, "a point away from the wall's time shows");
            string stop = points[at].id;
            yield return Tap(Page.Filters.Rows.PeriodDots[at]);
            Assert.IsNotNull(Media.State.Filter.Period, "a period chosen");
            Assert.Less(Page.Tiles.Count, all, "the grid filters by the period");
            double after = Clock.ValueOf(Clock.Rule.YearsId);
            Debug.Log("[U-MD4b] period tap " + stop + ": years " + before + " -> " + after + ", tiles " + Page.Tiles.Count + " of " + all);
            Assert.AreNotEqual(before, after, "the wall's clock moves (MD-51/75)");
            Assert.AreEqual(TimeRule.StopIndex(Clock.Rule.YearsAxis, stop), after, 1e-6, "...to the period");
            Assert.IsNotEmpty(Page.Field.Rest, "the Field says the period");
            yield return Tap(Page.Filters.Rows.PeriodDots[Page.Filters.Points.ToList().FindIndex(s => s.id == stop)]);
            Assert.IsNull(Media.State.Filter.Period, "tapped again = all time");
        }

        [UnityTest]
        public IEnumerator ATile_OpensItsItem_WithTheFilteredList_AndBackReturnsWithTheFilter()
        {
            yield return OpenGallery();
            yield return Tap(Page.Field);
            int picture = Page.Filters.KindKeys.ToList().IndexOf(MediaRecordKinds.Picture);
            yield return Tap(Page.Filters.Rows.Kinds[picture]);
            int shown = Page.Tiles.Count;
            yield return Tap(Page.Tiles[0].Root);
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.Last(), "the tile opens its item");
            Assert.AreEqual(shown, Media.State.List.Count, "with the filtered list (MD-111/326)");
            Media.Back();
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.Last(), "back on the gallery");
            Assert.AreEqual(MediaRecordKinds.Picture, Media.State.Filter.Kind, "with its filter");
            Assert.AreEqual(shown, Page.Tiles.Count);
        }

        [UnityTest]
        public IEnumerator AGuideShow_OfAnItemTheFilterHides_SetsAllFirst()
        {
            yield return OpenGallery();
            Media.Filter(new GalleryFilter { Kind = MediaRecordKinds.Picture }, Clock.Rule, System.DateTime.Now.Year);
            yield return null;
            var hidden = Media.Set.Items.First(r => MediaKindsRule.KindOf(r) != MediaRecordKinds.Picture);
            string key = CarouselRule.KeyOf(hidden);
            Assert.IsFalse(Media.State.List.Contains(key), "precondition: the filter hides it");
            Assert.IsTrue(Media.Open(Media.Set, key, new MediaOrigin("", null, "", MediaOrigin.Kind.GuideShow)));
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.Last(), "the item opens");
            Assert.AreEqual(key, Media.State.Item);
            Media.Back();
            yield return CardTestInput.Settle(0.3f);
            Assert.IsTrue(GalleryFilterRule.IsAll(Media.State.Filter), "the gallery went to All first (MD-326)");
            Assert.AreEqual(Media.Set.Items.Count, Page.Tiles.Count);
        }

        private IEnumerator Print(string id)
        {
            for (int i = 0; i < 6; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { File.WriteAllBytes(TestEvidence.PathFor(Folder, id + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        // md-01 in the four looks, then md-22 (the panel open) and the Field's states
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Gallery()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                foreach (var (style, mode, id) in new[] { ("premium", "light", "pl"), ("premium", "dark", "pd"), ("playful", "light", "yl"), ("playful", "dark", "yd") })
                {
                    ThemeController.SetTheme(style);
                    ThemeController.SetMode(mode);
                    yield return OpenGallery();
                    yield return CardTestInput.Settle(1f);
                    yield return Print("gal_" + id);
                    if (id == "pl")
                    {
                        var t = Page.Tiles;
                        Debug.Log("[U-MD4b] md-01: page " + Page.Root.worldBound + " line " + Page.Line.worldBound + " field " + Page.Field.worldBound
                            + " tiles " + string.Join(" ", t.Select(x => x.TileShape + ":" + x.Root.worldBound)));
                        yield return Tap(Page.Field);
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("filters_pl");
                        int quake = Page.Filters.Points.ToList().FindIndex(s => s.id == "quake");
                        if (quake >= 0) yield return Tap(Page.Filters.Rows.PeriodDots[quake]);
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("filters_quake_pl");
                        Page.Scroll.scrollOffset = new Vector2(0f, 200f);
                        yield return Print("filters_quake_low_pl");
                    }
                    Media.Close();
                    yield return CardTestInput.Settle(0.3f);
                }
            }
        }
    }
}
