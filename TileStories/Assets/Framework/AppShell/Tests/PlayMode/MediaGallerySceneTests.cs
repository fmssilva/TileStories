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
using TileStories.Guide;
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
    // filter; another bar group closes the gallery. The open panel is the App tab's solid panel round the line and the filters, the line
    // bare when closed (MD-686); the rail keeps the kit's kinds order, never the set's (MD-683: the painting's set with md-22's 3D, 360
    // and animation added in memory). The Explicit prints feed the md-01 / md-22 sheets (TestEvidence/U-MD4b, x2).
    [Category("AppShell")]
    [Category("Media")]
    public class MediaGallerySceneTests : SearchSceneFixture
    {
        private const string Folder = "U-MD4b", Place = "painting";
        private MediaService Media => MediaService.Of(Session);
        private MediaGalleryPage Page => MediaGalleryMount.Current?.Page;
        private TimeState Clock => WallTimeHost.Of(Session)?.State;

        private System.Collections.Generic.List<MediaRecord> _recordsBefore;
        private PlaceMediaSet _placeBefore;

        [UnityTearDown]
        public IEnumerator Restore()
        {
            if (Media.IsOpen) Media.Close();
            if (_recordsBefore != null)
            {
                CardHost.Of(Session).UseMedia(_recordsBefore);
                Session.Config.pois.First(p => p != null && p.id == Place).media = _placeBefore;
                _recordsBefore = null;
            }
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

        // md-22's kinds on the painting: an animation, a 3D and a 360 put first in its set (in memory; Restore puts the wall's back)
        private IEnumerator WithTheMockupKinds()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var place = Session.Config.pois.First(p => p != null && p.id == Place);
            var real = Media.SetOf(MediaSet.PlacePrefix + Place).Items.ToList();
            _recordsBefore = Media.Records.ToList();
            _placeBefore = place.media;
            var extras = new System.Collections.Generic.List<MediaRecord>
            {
                new MediaRecord { id = "m_g_anim", kind = MediaRecordKinds.Animation, name = "Lights on at dusk", preview = new MediaPreview { image = "images/paco_gallery_2.jpg" } },
                new MediaRecord { id = "m_g_model", kind = MediaRecordKinds.Model, file = "default:azulejo_arch" },
                new MediaRecord { id = "m_g_pano", kind = MediaRecordKinds.Panorama, file = "default:tiled_room_360" },
            };
            var records = _recordsBefore.Concat(extras).ToList();
            var ids = extras.Select(r => r.id).ToList();
            for (int i = 0; i < real.Count; i++)
            {
                var r = real[i];
                if (string.IsNullOrEmpty(r.id))
                {
                    r = JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(r));
                    r.id = "m_g_file_" + i;
                    records.Add(r);
                }
                ids.Add(r.id);
            }
            CardHost.Of(Session).UseMedia(records);
            place.media = new PlaceMediaSet { items = ids };
            Assert.Greater(real.Count, 3, "precondition: the painting's own set");
        }

        private IEnumerator OpenGallery()
        {
            yield return OpenCard();
            yield return TapBarMedia();
            Assert.IsNotNull(Page, "the gallery page is mounted");
            Assert.IsTrue(Card.Sheet.PageShown, "in the card's page slot");
        }

        // md-22 (AT-104): the gallery covers the hero, so the card's head sits on the page, never «over a picture»
        [UnityTest]
        public IEnumerator TheGalleryPage_PutsTheCardsHead_OnThePageSurface()
        {
            yield return OpenCard();
            Card.Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
            Card.Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return CardTestInput.Settle(0.4f);
            Assume.That(Card.Sheet.Root.ClassListContains(PoiCardSheetView.HeadOnPictureClass), "precondition: at the top of Full the head is over the hero");
            yield return TapBarMedia();
            Assert.IsTrue(Card.Sheet.PageShown, "precondition: the gallery in the page slot");
            yield return CardTestInput.Settle(0.3f);
            Assert.IsFalse(Card.Sheet.Root.ClassListContains(PoiCardSheetView.HeadOnPictureClass), "AT-104: the head is on the page, not over the hidden hero");
            Assert.IsFalse(Card.Sheet.Flow.Bar.OverMedia, "AT-104: no dark capsule or discs on the gallery");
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
            Assert.AreEqual(MediaHighlightsRule.Lead(Media.Set), Page.Tiles[0].Record, "the gallery's lead: the first star (MD-681, one reader)");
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

        // MD-677: the gallery opened from the card's bar or See all is the card's own page -- no line on the router's path, the card's head
        // keeps its down (no back), an item opened from a tile returns to the gallery on the card's address, and the card's down closes it.
        // DC-190/192: the page over the blocks puts no Azu in the hidden stack, so the bar's Guide still wears his face (not the out mark)
        [UnityTest]
        public IEnumerator TheGallery_IsTheCardsOwnPage_NoPathLine_TheCardsDown_AndTheGuideKeepsAzu()
        {
            yield return OpenCard();
            var router = AppScreens.Router;
            string here = router.Here;
            int rows = router.List().Count;
            yield return TapBarMedia();
            Assert.IsNotNull(Page, "the gallery shows");
            Debug.Log("[U-MD4b] in-card gallery: here '" + router.Here + "' rows " + router.List().Count + " flow " + Card.Sheet.Flow.Shown);
            Assert.AreEqual(here, router.Here, "no page on the path (MD-677)");
            Assert.AreEqual(rows, router.List().Count, "the path's list unchanged");
            if (Card.Sheet.Flow.Shown)
            {
                Assert.AreEqual(DisplayStyle.Flex, Card.Sheet.Flow.Down.resolvedStyle.display, "the card's down stays");
                Assert.AreNotEqual(DisplayStyle.Flex, Card.Sheet.Flow.Back.resolvedStyle.display, "no back in the head");
            }
            var strip = Card.Sheet.PageStrip;
            Assert.AreEqual(DisplayStyle.Flex, strip.resolvedStyle.display, "the card's compact strip shows over the page (MD-677, md-01)");
            Assert.Greater(strip.worldBound.height, 0f);
            Assert.AreEqual(Card.Sheet.TopShade.worldBound.yMax - CardTestInput.TokenPx("--ts-topbar-under"), strip.worldBound.yMin, 1f, "flush under the head's buttons (md-01)");
            Assert.AreEqual(Card.Sheet.Root.worldBound.yMin, Card.Sheet.PageSlot.worldBound.yMin, 1f, "the page's paper from the card's top: nothing behind the card under the head's fade");
            var presence = MainScreenHost.Current.Presence;
            Assert.AreNotEqual(MascotPlace.Out, presence.Place, "Azu is not out over the gallery");
            Assert.IsNotNull(presence.Holder, "a button wears his face");
            Assert.IsTrue(AvatarSlots.Seen(presence.Holder) && !presence.Holder.Out, "the holder shows Azu, not the out mark (DC-190)");

            yield return Tap(Page.Tiles[0].Root);
            Assert.AreEqual(MediaDepthRule.Item, Media.Levels.Last(), "a tile opens its item (the big video: its Play disc is a mark, the tap is the tile's)");
            Media.Back();
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.Last(), "back on the gallery");
            Assert.AreEqual(here, router.Here, "on the card's address again");

            if (Card.Sheet.Flow.Shown) yield return Tap(Card.Sheet.Flow.Down);
            else yield return Tap(Card.Sheet.CloseButton);
            yield return CardTestInput.Settle(0.5f);
            Assert.IsFalse(Media.IsOpen, "the card's down closes the gallery");
            Assert.IsFalse(Card.Sheet.PageShown, "the page slot empties");
        }

        // MD-130/323/450 (GalleryCollapseRule): a scroll down pins the top line flush at the page's top; its Field opens the panel Over
        // the page with the veil; the veil closes it to Collapsed; the top again = the line back in the page's flow
        [UnityTest]
        public IEnumerator Collapse_ScrollPinsTheLine_FieldOpensOver_VeilCloses_TopOpens()
        {
            yield return OpenGallery();
            Assert.AreEqual(GalleryBar.Open, Page.Bar);
            Page.Scroll.scrollOffset = new Vector2(0f, 300f);
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(GalleryBar.Collapsed, Page.Bar, "a scroll down collapses the bar");
            Assert.AreSame(Page.Pinned, Page.Line.parent, "the top line is pinned");
            Assert.AreEqual(Page.Root.worldBound.yMin, Page.Pinned.worldBound.yMin, 1f, "flush at the page's top, under the head's strip");
            Assert.Greater(Page.Top.resolvedStyle.minHeight.value, 0f, "its place in the flow kept (no jump)");
            yield return Tap(Page.Field);
            Assert.AreEqual(GalleryBar.Over, Page.Bar, "the Field opens the panel over the page");
            Assert.IsTrue(Page.FiltersOpen);
            Assert.AreEqual(DisplayStyle.Flex, Page.Veil.resolvedStyle.display, "with the veil");
            yield return Tap(Page.Veil);
            Assert.AreEqual(GalleryBar.Collapsed, Page.Bar, "the veil closes it");
            Assert.IsFalse(Page.FiltersOpen);
            Page.Scroll.scrollOffset = Vector2.zero;
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(GalleryBar.Open, Page.Bar, "the top opens it");
            Assert.AreSame(Page.Top, Page.Line.parent, "the line back in the flow");
            Assert.AreEqual(DisplayStyle.None, Page.Pinned.resolvedStyle.display);
        }

        // MD-133/323/338 (GridDensityRule): two fingers apart = fewer columns, together = more; the density dots show while they move and
        // DensityShownMs after; the columns stay for the session (ColumnsPinned); MarkOnly from 4. The steps of TwoFingerPinch (Begin /
        // Spread / End) are its fingers' (two-finger input is not simulated here)
        [UnityTest]
        public IEnumerator Pinch_TogetherGivesMoreColumns_DotsShow_ColumnsPinned()
        {
            yield return OpenGallery();
            Assert.AreEqual(2, Page.Columns);
            Page.Pinch.Begin();
            Page.Pinch.Spread(0.5f);
            yield return null;
            Assert.AreEqual(DisplayStyle.Flex, Page.Density.resolvedStyle.display, "the dots show while the fingers move");
            Assert.AreEqual(4, Page.Density.Children().Count(d => d.ClassListContains(MediaGalleryPage.Block + "__density-dot--on")), "4 lit");
            Page.Pinch.End();
            yield return CardTestInput.Settle(0.4f);
            Assert.AreEqual(4, Page.Columns, "the lift sets 4 columns");
            Assert.AreEqual(4, Media.State.Columns);
            Assert.IsTrue(Media.State.ColumnsPinned, "pinned for the session");
            Assert.IsTrue(Page.Tiles.All(t => t.TileShape == TileShape.Square), "4 columns: squares, marks only");
            foreach (var t in Page.Tiles)
                Assert.AreEqual((t.Chip.Words, t.Chip.resolvedStyle.display == DisplayStyle.Flex), ("", MediaTileView.MarkOf(t.Kind).Length > 0),
                    t.Kind + ": the mark alone, no words; a picture none (no empty plate)");
            Assert.AreEqual(1f, Page.Grid.resolvedStyle.opacity, 0.01f, "faded in");
            yield return new WaitForSecondsRealtime(MediaGalleryPage.DensityShownMs / 1000f + 0.3f);
            Assert.AreEqual(DisplayStyle.None, Page.Density.resolvedStyle.display, "the dots go after DensityShownMs");
            Page.Pinch.Begin();
            Page.Pinch.Spread(4f);
            Page.Pinch.End();
            yield return CardTestInput.Settle(0.4f);
            Assert.AreEqual(1, Page.Columns, "apart: one column");
            Media.State.Columns = 0;
            Media.State.ColumnsPinned = false;
        }

        // The tiles' previews (step 5): the first video loops through the card's one video player, any other video keeps its cover; Reduce
        // Motion = all still; a tile off screen is paused
        [UnityTest]
        public IEnumerator Previews_FirstVideoLoops_ReduceMotionStill_OffScreenPaused()
        {
            yield return OpenGallery();
            var videos = Page.Motions.Where(m => m.Kind == MediaRecordKinds.Video).ToList();
            Assert.IsNotEmpty(videos, "the painting's set has a video");
            Assert.AreEqual(MediaTileMotionRule.Motion.Loop, videos[0].Motion, "the first video loops");
            Assert.IsNotNull(videos[0].Loop, "...through the card's video player");
            Assert.IsTrue(videos.Skip(1).All(m => m.Loop == null), "one video player: the others keep their cover");
            var lead = videos[0];
            Page.Scroll.scrollOffset = new Vector2(0f, 100000f);
            yield return CardTestInput.Settle(0.4f);
            if (!lead.Tile.Root.worldBound.Overlaps(Page.Scroll.contentViewport.worldBound))
            {
                lead.Tick(0.1f);
                Assert.IsTrue(lead.Paused, "off screen = paused");
            }
            Page.UseMotion(null, Card.VideoService, true, Place);
            yield return null;
            Assert.IsTrue(Page.Motions.All(m => m.Motion == MediaTileMotionRule.Motion.Still), "Reduce Motion: every tile still");
        }

        // 1.2.12 Gallery looks (step 7): Periods look Header (default, md-22) = each era key over its own points, the keys spanning the
        // points' row; Tabs = plain tabs; Titled sections (MD-682) = the titles Kind / When / Order only, the order one button in the foot
        [UnityTest]
        public IEnumerator Looks_HeaderSpansTheEraKeys_TabsAndTitledSections()
        {
            yield return OpenGallery();
            var (app, wall) = (Media.App, Media.Kit);
            try
            {
                yield return Tap(Page.Field);
                yield return CardTestInput.Settle(0.3f);
                var rows = Page.Filters.Rows;
                Assert.IsTrue(rows.ClassListContains(SubRowView.Block + "--keys-header"), "Header row by default (md-22)");
                var keys = rows.Query(className: SubRowView.Block + "__key").ToList();
                Assume.That(keys.Count, Is.GreaterThan(1), "the painting has eras");
                var dots = rows.Q(className: SubRowView.Block + "__dots").worldBound;
                Assert.Greater(keys.Sum(k => k.worldBound.width), dots.width * 0.8f, "the keys span the points' row");
                Assert.IsEmpty(Page.Filters.Titles, "Sub-row: no titles");

                Media.UseKit(app, new MediaKitDocument { changes = new MediaKitSettings { gallery = new MediaGallerySettings
                    { filter_bar_look = "titled", periods = new MediaPeriodsSettings { look = "tabs" } } } });
                Page.ShowFilters(true);
                yield return CardTestInput.Settle(0.3f);
                rows = Page.Filters.Rows;
                Assert.IsTrue(rows.ClassListContains(SubRowView.Block + "--keys-tabs"), "Tabs");
                Assert.That(Page.Filters.Titles.OrderBy(t => t.worldBound.y).Select(t => t.text).ToArray(), Is.EqualTo(new[] { AppWords.Get("md_gal_title_kind"),
                    AppWords.Get("md_gal_title_when"), AppWords.Get("md_gal_title_order") }).IgnoreCase, "Kind / When / Order, top to bottom (MD-682)");
                Assert.AreEqual(1, Page.Filters.Root.Query<TsButton>(className: GalleryFilterBar.Block + "__order").ToList().Count, "the order stays one button");
            }
            finally
            {
                Media.UseKit(app, wall);
            }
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
            var disc = Page.Filters.Rows.PeriodDots[at].Q(className: SubRowView.Block + "__dot");
            Assert.AreEqual(30f, disc.worldBound.width, 1f, "the chosen disc ~30 pt (MD-680)");
            yield return Tap(Page.Filters.Rows.PeriodDots[Page.Filters.Points.ToList().FindIndex(s => s.id == stop)]);
            Assert.IsNull(Media.State.Filter.Period, "tapped again = all time");

            int quake = Page.Filters.Points.ToList().FindIndex(s => s.id == "quake");
            Assume.That(quake, Is.GreaterThanOrEqualTo(0), "the painting has the quake moment");
            yield return Tap(Page.Filters.Rows.PeriodDots[quake]);
            var stops = Page.Filters.MomentStops;
            Assert.Greater(stops.Count, 1, "the moment's second line");
            var line = stops[0].parent.Q(className: SubRowView.Block + "__track-line");
            Assert.IsNotNull(line, "the moment's stops on their own track");
            foreach (var m in stops)
                Assert.AreEqual(line.worldBound.center.y, m.Q(className: SubRowView.Block + "__dot").worldBound.center.y, 1.5f, m.name + " sits on the track");
        }

        // MD-683: the rail = All, then the kinds present in the kit's kinds order (md-22: 3D, 360, Animations, Then & now, Photos, Videos,
        // Audio), never the order the set holds them in
        [UnityTest]
        public IEnumerator TheRail_FollowsTheKitsKindsOrder_NotTheSets()
        {
            yield return WithTheMockupKinds();
            yield return OpenGallery();
            yield return Tap(Page.Field);
            var inSet = Media.Set.Items.Select(MediaKindsRule.KindOf).Where(k => k != "").Distinct().ToList();
            var expected = MediaKitDefaults.KindsOrder.Where(inSet.Contains).ToList();
            Assert.AreEqual(MediaRecordKinds.Animation, inSet[0], "precondition: the set holds the animation first");
            CollectionAssert.AreNotEqual(inSet, expected, "precondition: the set's order is not the kit's");
            CollectionAssert.AreEqual(new[] { "" }.Concat(expected).ToList(), Page.Filters.KindKeys.ToList(), "All, then the kit's order (MD-683, md-22)");
            Assert.AreEqual(MediaRecordKinds.Model, Page.Filters.KindKeys[1], "3D first");
        }

        // MD-686 (md-22): open = ONE panel, the App tab's solid panel, round the top line and the filters, the When block raised inside it
        // (the Sub-row's well); closed = the line bare in the page (MD-480), no panel; Over (pinned) = the same panel
        [UnityTest]
        public IEnumerator TheOpenFilters_AreOneKitPanel_RoundTheLine_ClosedTheLineIsBare()
        {
            yield return OpenGallery();
            Assert.IsNull(Page.Panel.parent, "closed: no panel");
            Assert.AreSame(Page.Top, Page.Line.parent, "closed: the line bare in the page");
            yield return Tap(Page.Field);
            Assert.AreSame(Page.Top, Page.Panel.parent, "open: the panel in the line's place");
            Assert.AreEqual("solid", Page.Panel.Kind, "the App tab's solid panel (MD-686, MD-688)");
            Assert.AreSame(Page.Panel, Page.Line.parent, "the line is the panel's head (MD-481)");
            Assert.AreSame(Page.Panel, Page.Filters.Root.parent, "the filters on the same panel");
            Assert.IsTrue(Page.Filters.Rows.ClassListContains(SubRowView.Block + "--well-raised"), "the When block raised (MD-166: the Sub-row's well)");
            var well = Page.Filters.Rows.Periods;
            Assert.Greater(well.resolvedStyle.borderTopWidth, 0f, "the raised well wears the raised panel's edge (md-22)");
            Color edge = default;
            Assert.IsTrue(ThemeController.TryResolverFor(well, out var theme) && theme.TryColour("--ts-glass-over-edge", out edge), "precondition: the edge token resolves");
            Assert.AreEqual((Color32)edge, (Color32)well.resolvedStyle.borderTopColor, "...in --ts-glass-over-edge");
            Assert.AreEqual("well", well.Children().OfType<TsVolume>().First().Kind, "the When well wears the raised well's shadow (AT-108, md-22)");
            Assert.AreEqual(1, Page.Root.Query<TsPanel>().ToList().Count, "one panel, no second plate");
            Assert.LessOrEqual(Page.Panel.worldBound.yMin, Page.Line.worldBound.yMin, "the panel round the line...");
            Assert.GreaterOrEqual(Page.Panel.worldBound.yMax, Page.Filters.Root.worldBound.yMax, "...and the filters");
            Assert.AreEqual(TsChevron.Primary, Page.Filters.Close.Form, "the foot's close is the Primary chevron: it closes a panel (MD-483, MD-392)");
            Assert.AreEqual("outline", Page.Filters.Order.Kind, "the order button: the kit's hairline outline pill (md-22, AT-105)");
            yield return Tap(Page.Filters.Close);
            Assert.IsFalse(Page.FiltersOpen);
            Assert.IsNull(Page.Panel.parent, "closed again: no panel");
            Assert.AreSame(Page.Top, Page.Line.parent);

            Page.Scroll.scrollOffset = new Vector2(0f, 300f);
            yield return CardTestInput.Settle(0.5f);
            Assume.That(Page.Bar, Is.EqualTo(GalleryBar.Collapsed), "the painting's gallery scrolls");
            Assert.AreSame(Page.Pinned, Page.Line.parent, "collapsed: the line pinned, bare");
            yield return Tap(Page.Field);
            Assert.AreEqual(GalleryBar.Over, Page.Bar);
            Assert.AreSame(Page.Pinned, Page.Panel.parent, "Over: the same panel, pinned");
            Assert.AreSame(Page.Panel, Page.Line.parent);
        }

        // MD-282 (md-01): the audio record = one wide row; its kind line over its one-line title, both inside the row
        [UnityTest]
        public IEnumerator TheAudioRow_ShowsItsKindLine_OverItsTitle_InsideTheRow()
        {
            yield return OpenGallery();
            var row = Page.Tiles.FirstOrDefault(t => t.TileShape == TileShape.Wide);
            Assume.That(row, Is.Not.Null, "the painting has an audio record");
            Page.Scroll.ScrollTo(row.Root);
            yield return CardTestInput.Settle(0.4f);
            Assert.IsNotEmpty(row.WideLine.text, "the kind line");
            var box = row.Root.worldBound;
            foreach (var part in new VisualElement[] { row.WideLine, row.WideTitle })
                Assert.IsTrue(part.worldBound.yMin >= box.yMin - 0.5f && part.worldBound.yMax <= box.yMax + 0.5f, part.name + " inside the row " + part.worldBound + " " + box);
            Assert.Less(row.WideLine.worldBound.yMax, row.WideTitle.worldBound.yMin + 0.5f, "the line over the title");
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

        // The card's own Media section start (the tile row the gallery's strip copies, MD-677): the reference print before the strip
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_CardsMediaSectionStart()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return OpenCard();
                var media = Card.Sheet.Stack.Sheets.All.First(x => x.Family != null && x.Family.Key == BuiltInFamilies.Media);
                var start = media.Open?.StartTiles;
                Debug.Log("[U-MD4b] media section: start " + (start != null ? start.worldBound + " " + start.resolvedStyle.display : "none") + " root " + media.Root.layout);
                Card.Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, media.Root.layout.y - 120f);
                yield return CardTestInput.Settle(1f);
                yield return Print("card_media_start_pl");
            }
        }

        // md-22 in the four looks: the panel open over the painting with md-22's kinds (filters_md22_<look>), and the quake's moment open
        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Filters([Values("pl", "pd", "yl", "yd")] string look)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetTheme(look[0] == 'p' ? "premium" : "playful");
                ThemeController.SetMode(look[1] == 'l' ? "light" : "dark");
                yield return WithTheMockupKinds();
                yield return OpenGallery();
                yield return Tap(Page.Field);
                yield return CardTestInput.Settle(0.6f);
                yield return Print("filters_md22_" + look);
                int quake = Page.Filters.Points.ToList().FindIndex(s => s.id == "quake");
                if (quake >= 0) yield return Tap(Page.Filters.Rows.PeriodDots[quake]);
                yield return CardTestInput.Settle(0.6f);
                yield return Print("filters_md22_quake_" + look);
                if (Page.Filters.MomentStops.Count > 1) yield return Tap(Page.Filters.MomentStops[1]);
                yield return CardTestInput.Settle(0.6f);
                yield return Print("filters_md22_moment_" + look);
                Debug.Log("[U-MD4c] md-22 " + look + ": panel " + Page.Panel.worldBound + " line " + Page.Line.worldBound + " field " + Page.Field.worldBound
                    + " kinds " + string.Join(",", Page.Filters.KindKeys));
            }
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
                        Page.ShowFilters(false);
                        Media.Filter(new GalleryFilter(), Clock.Rule, System.DateTime.Now.Year);
                        yield return CardTestInput.Settle(0.3f);
                        Page.Scroll.scrollOffset = new Vector2(0f, 400f);
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("scroll_pl");
                        yield return Tap(Page.Field);
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("over_pl");
                        yield return Tap(Page.Veil);
                        Page.Scroll.scrollOffset = Vector2.zero;
                        yield return CardTestInput.Settle(0.4f);
                        Page.Pinch.Begin();
                        Page.Pinch.Spread(0.67f);
                        yield return CardTestInput.Settle(0.2f);
                        yield return Print("pinch_dots_pl");
                        Page.Pinch.End();
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("pinch3_pl");
                        foreach (int columns in new[] { 1, 4, 6 })
                        {
                            Page.SetColumns(columns);
                            yield return CardTestInput.Settle(0.6f);
                            yield return Print("columns" + columns + "_pl");
                        }
                        Media.State.Columns = 0;
                        Media.State.ColumnsPinned = false;
                    }
                    Media.Close();
                    yield return CardTestInput.Settle(0.3f);
                }
            }
        }
    }
}
