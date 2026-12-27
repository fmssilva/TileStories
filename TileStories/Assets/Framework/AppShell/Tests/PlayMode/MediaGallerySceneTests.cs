// Media's gallery page on the real LivingRoom painting, by real taps.
// In the card (U-MD4b, md-01 / md-22): the bar's Media opens it, the Field the panel, a kind or period filters, a tile its item, Back returns with
// the filter; the kits kinds order; in the dock (U-KIT-DOCKHEAD) line and panel ride its head, ‹ closes the panel first, its room ends at the nav bar's top; Explicit prints.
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
using GridLayout = TileStories.Media.GridLayout;

namespace TileStories.Tests
{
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
            MediaSettings.PlaceChoice = PagePlaceRule.Default;
            if (_recordsBefore != null)
            {
                CardHost.Of(Session).UseMedia(_recordsBefore);
                Session.Config.pois.First(p => p != null && p.id == Place).media = _placeBefore;
                _recordsBefore = null;
            }
            AppScreens.Router?.ClosePath();
            Clock?.Home();
            MediaPagePrints.Leave(Session);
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

        private IEnumerator TapBarMedia()
        {
            var bar = Card.Sheet.Slots.Bar;
            int index = bar.Entries.ToList().FindIndex(e => e.Item.Families != null && e.Item.Families.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(index, 0, "the painting's bar has Media");
            for (int i = 0; i < 120 && bar.Drawing.Items[index + bar.Actions.Count].Button.worldBound.height <= 0f; i++) yield return null;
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

        private IEnumerator WithTheMockupKinds(int onWall = 0)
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
            for (int i = 0, n = 0; i < records.Count && n < onWall; i++)
            {
                if (!ids.Contains(records[i].id) || (ids.IndexOf(records[i].id) % 2) != 0) continue;
                var copy = JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(records[i]));
                copy.world = new MediaWorld { verb = "lay" };
                records[i] = copy;
                n++;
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
            Assert.AreEqual(string.Format(AppWords.Get("md_gal_lead"), AppWords.Get("md_gal_all_items"), Media.Set.Items.Count), Page.Field.Lead, "the Field: All · N (MD-699, md-01)");

            var bar = Card.Sheet.Slots.Bar;
            int other = bar.Entries.ToList().FindIndex(e => e.Item.Families == null || e.Item.Families.Count == 0 || e.Item.Families[0] != BuiltInFamilies.Media);
            Assert.GreaterOrEqual(other, 0);
            yield return Tap(bar.Drawing.Items[other + bar.Actions.Count].Button);
            yield return CardTestInput.Settle(0.5f);
            Assert.IsFalse(Media.IsOpen, "another group closes the gallery");
            Assert.IsFalse(Card.Sheet.PageShown, "the page slot empties");
        }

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
            Assert.AreEqual(Card.Sheet.Root.worldBound.yMin + Card.Sheet.ButtonsFoot(), strip.worldBound.yMin, 1f, "flush under the head's buttons (md-01)");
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

        [UnityTest]
        public IEnumerator Collapse_ScrollPinsTheLine_FieldOpensOver_VeilCloses_TopOpens()
        {
            yield return OpenGallery();
            Assert.AreEqual(GalleryBar.Open, Page.Bar);
            Page.Scroll.scrollOffset = new Vector2(0f, 300f);
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(GalleryBar.Collapsed, Page.Bar, "a scroll down collapses the bar");
            var head = Card.Sheet.Flow.Bar;
            Assert.AreSame(head.FiltersBox, Page.Line.parent, "the top line is pinned inside the card's top bar (U-KIT-TOPBAR)");
            float words = head.Path.Shown ? Mathf.Max(head.Title.worldBound.yMax, head.Path.worldBound.yMax) : head.Title.worldBound.yMax;
            float gap = 0f;
            Assert.IsTrue(ThemeController.TryResolverFor(head, out var theme) && theme.TryPixels(SurfaceRule.TopLineGap, out gap), "precondition: the top line gap token");
            Assert.AreEqual(words + gap, head.FiltersBox.worldBound.yMin, 1f, "the line the bar's line gap under the head's lowest words (U-KIT-TOPBAR-D)");
            Assert.AreEqual(Page.Root.worldBound.width, head.FiltersBox.worldBound.width, 1f, "across the whole page");
            Assert.Greater(head.TopBand.worldBound.yMax, head.FiltersBox.worldBound.yMax, "the bar's one band grown past the filters: only the height changes (U-KIT-TOPBAR-C)");
            Assert.AreEqual(DisplayStyle.None, Page.Pinned.resolvedStyle.display, "no second pinned bar");
            Assert.Greater(Page.Top.resolvedStyle.minHeight.value, 0f, "its place in the flow kept (no jump)");
            yield return Tap(Page.Field);
            Assert.AreEqual(GalleryBar.Over, Page.Bar, "the Field opens the panel over the page");
            Assert.IsTrue(Page.FiltersOpen);
            Assert.AreEqual(DisplayStyle.Flex, Page.Veil.resolvedStyle.display, "with the veil");
            var veil = Page.Veil.worldBound;
            Assert.AreSame(head.FiltersBox, Page.Panel.parent, "Over: the panel inside the top bar");
            float below = Mathf.Max(veil.yMin, head.FiltersBox.worldBound.yMax);
            Assume.That(veil.yMax - below, Is.GreaterThan(20f), "precondition: the veil shows below the panel");
            yield return CardTestInput.Tap(Page.Veil.panel, new Vector2(veil.center.x, (below + veil.yMax) * 0.5f));
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual(GalleryBar.Collapsed, Page.Bar, "the veil closes it");
            Assert.IsFalse(Page.FiltersOpen);
            Page.Scroll.scrollOffset = Vector2.zero;
            yield return CardTestInput.Settle(0.5f);
            Assert.AreEqual(GalleryBar.Open, Page.Bar, "the top opens it");
            Assert.AreSame(Page.Top, Page.Line.parent, "the line back in the flow");
            Assert.IsFalse(head.FiltersShown, "the top bar lets it go");
            Assert.AreEqual(DisplayStyle.None, Page.Pinned.resolvedStyle.display);
        }

        [UnityTest]
        public IEnumerator Pinch_TogetherGivesMoreColumns_DotsShow_ColumnsPinned()
        {
            yield return OpenGallery();
            Assert.AreEqual(2, Page.Columns);
            Page.Pinch.Begin();
            Page.Pinch.Spread(0.5f);
            yield return null;
            Assert.AreEqual(DisplayStyle.Flex, Page.Density.resolvedStyle.display, "the dots show while the fingers move");
            Assert.AreEqual(4, Page.Density.Children().Count(d => d.ClassListContains(TsDots.Block + "__dot--now")), "4 lit (the kit's dots, U-CH M4)");
            Page.Pinch.End();
            yield return CardTestInput.Settle(0.4f);
            Assert.AreEqual(4, Page.Columns, "the lift sets 4 columns");
            Assert.AreEqual(4, MediaSettings.PinnedColumns);
            Assert.IsTrue(AppSettings.Service.Picked(MediaSettings.Columns, out _), "pinned: a key kept for every visit");
            Assert.IsTrue(Page.Tiles.All(t => t.TileShape == TileShape.Square), "4 columns: squares, marks only");
            foreach (var t in Page.Tiles)
                Assert.AreEqual((t.Chip.Words, t.Chip.resolvedStyle.display == DisplayStyle.Flex), (MediaTileView.MarkWords(t.Record, t.Kind), MediaTileView.MarkOf(t.Kind).Length > 0),
                    t.Kind + ": the mark, a time or 360 at most (md-02, ly_gal_pinch_s); a picture none (no empty plate)");
            Assert.AreEqual(1f, Page.Grid.resolvedStyle.opacity, 0.01f, "faded in");
            yield return new WaitForSecondsRealtime(MediaGalleryPage.DensityShownMs / 1000f + 0.3f);
            Assert.AreEqual(DisplayStyle.None, Page.Density.resolvedStyle.display, "the dots go after DensityShownMs");
            Page.Pinch.Begin();
            Page.Pinch.Spread(4f);
            Page.Pinch.End();
            yield return CardTestInput.Settle(0.4f);
            Assert.AreEqual(1, Page.Columns, "apart: one column");
            MediaSettings.PinnedColumns = 0;
        }

        [UnityTest]
        public IEnumerator Previews_EveryVideoInViewLoops_PoolCapped_OffScreenPaused_ReduceMotionStill()
        {
            yield return OpenGallery();
            var pool = MediaGalleryMount.Current.Previews;
            Assert.IsNotNull(pool, "the gallery's preview pool");
            var videos = Page.Motions.Where(m => m.Kind == MediaRecordKinds.Video).ToList();
            Assert.IsNotEmpty(videos, "the painting's set has a video");
            Assert.IsTrue(videos.All(m => m.Motion == MediaTileMotionRule.Motion.Loop && m.Loop != null), "every video tile loops (MD-698)");
            Assert.IsFalse(Card.VideoService.PlayingLoop, "the card's one player is not used");
            Page.Scroll.ScrollTo(videos[0].Tile.Root);
            yield return CardTestInput.Settle(0.4f);
            var view = Page.Scroll.contentViewport.worldBound;
            int seen = videos.Count(m => m.Tile.Root.worldBound.Overlaps(view));
            Assert.Greater(seen, 0, "a video tile in view");
            Assert.AreEqual(Mathf.Min(seen, VideoPreviewPool.Cap), pool.Leased, "one owner per video tile in view, Cap at most");
            Assert.IsTrue(videos.Where(m => m.Tile.Root.worldBound.Overlaps(view)).All(m => !m.Paused), "in view: moving");
            var lead = videos[0];
            Page.Scroll.scrollOffset = new Vector2(0f, 100000f);
            yield return CardTestInput.Settle(0.4f);
            if (!lead.Tile.Root.worldBound.Overlaps(Page.Scroll.contentViewport.worldBound))
            {
                lead.Tick(0.1f);
                Assert.IsTrue(lead.Paused, "off screen = paused");
                Assert.IsFalse(lead.Playing, "...its owner given back");
            }
            Assert.LessOrEqual(pool.Leased, VideoPreviewPool.Cap);
            Page.UseMotion(null, Card.VideoService, true, Place, pool);
            yield return null;
            Assert.IsTrue(Page.Motions.All(m => m.Motion == MediaTileMotionRule.Motion.Still), "Reduce Motion: every tile still");
            Assert.AreEqual(0, pool.Leased, "...and no owner leased");
        }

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
                Assert.AreEqual(1, Page.Panel.Query<TsButton>(className: TsFilterPanel.Block + "__order").ToList().Count, "the order stays one button, in the panel's foot");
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
            Assert.That(Page.Field.Lead, Does.EndWith(string.Format(AppWords.Get("md_gal_lead"), "", Page.Tiles.Count)));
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

        [UnityTest]
        public IEnumerator TheOpenFilters_AreOneKitPanel_RoundTheLine_ClosedTheLineIsBare()
        {
            yield return OpenGallery();
            Assert.IsNull(Page.Panel.parent, "closed: no panel");
            Assert.AreSame(Page.Top, Page.Line.parent, "closed: the line bare in the page");
            yield return Tap(Page.Field);
            Assert.AreSame(Page.Top, Page.Panel.parent, "open: the panel in the line's place");
            Assert.IsInstanceOf<TsFilterPanel>(Page.Panel, "the App tab's Filters panel (MD-686, KIT-U4A)");
            Assert.AreSame(Page.Panel.Head, Page.Line.parent, "the line is the panel's head (MD-481)");
            Assert.AreSame(Page.Panel.Body, Page.Filters.Root.parent, "the filters its body");
            Assert.AreEqual(DisplayStyle.None, Page.Panel.Title.resolvedStyle.display, "untitled: the page's overline names it");
            var rows = Page.Filters.Rows;
            Assert.IsTrue(rows.ClassListContains(SubRowView.Block + "--well-" + rows.ShownWellLook), "the When block in the kit's own well (KIT-U4A; SubRowLooksTests owns its look)");
            Assert.AreEqual(0, Page.Root.Query<TsPanel>().ToList().Count, "no second plate round the kit's panel");
            Assert.LessOrEqual(Page.Panel.worldBound.yMin, Page.Line.worldBound.yMin, "the panel round the line...");
            Assert.GreaterOrEqual(Page.Panel.worldBound.yMax, Page.Filters.Root.worldBound.yMax, "...and the filters");
            Assert.AreSame(Page.Panel.Foot, Page.Filters.Order.parent, "the order in the panel's foot");
            Assert.AreEqual("outline", Page.Filters.Order.Kind, "the order button: the kit's hairline outline pill (md-22, AT-105)");
            yield return Tap(Page.Panel.Close);
            Assert.IsFalse(Page.FiltersOpen);
            Assert.IsNull(Page.Panel.parent, "closed again: no panel");
            Assert.AreSame(Page.Top, Page.Line.parent);

            Page.Scroll.scrollOffset = new Vector2(0f, 300f);
            yield return CardTestInput.Settle(0.5f);
            Assume.That(Page.Bar, Is.EqualTo(GalleryBar.Collapsed), "the painting's gallery scrolls");
            var head = Card.Sheet.Flow.Bar;
            Assert.AreSame(head.FiltersBox, Page.Line.parent, "collapsed: the line pinned in the top bar, bare");
            yield return Tap(Page.Field);
            Assert.AreEqual(GalleryBar.Over, Page.Bar);
            Assert.AreSame(head.FiltersBox, Page.Panel.parent, "Over: the same panel, in the top bar");
            Assert.Greater(head.TopBand.worldBound.yMax, Page.Panel.worldBound.yMax, "the band reaches past the panel's foot");
            Assert.AreSame(Page.Panel.Head, Page.Line.parent);
        }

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

        private MediaGalleryMount Mount => MediaGalleryMount.Current;

        private IEnumerator OpenInDock(bool open = true)
        {
            if (open) yield return OpenGallery();
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
            Assert.IsTrue(Card.Sheet.Flow.Shown, "precondition: the card's head with its disc");
            yield return Tap(Card.Sheet.Flow.Where);
            yield return CardTestInput.Settle(0.6f);
            Assert.AreEqual(PagePlace.World, Mount.Place, "the disc puts the gallery on the wall");
        }

        private string Measures() =>
            "dock " + Mount.Dock.Surface.worldBound + " target " + Mount.Dock.Motion.TargetHeight + " stops " + Mount.Dock.Motion.Stops.Peek + "/" + Mount.Dock.Motion.Stops.Half + "/" + Mount.Dock.Motion.Stops.Full
            + " layer " + Mount.Dock.worldBound + " line " + Mount.Dock.HeadLine?.worldBound + " content " + Mount.Dock.contentContainer.worldBound + " layout " + Page.Layout + " " + Page.Columns
            + " field " + Page.Field.worldBound + " '" + Page.Field.Lead + Page.Field.Rest + "' slot " + Card.Sheet.PageSlot.worldBound + " bar " + Card.Sheet.Slots.Bar.Drawing.worldBound
            + " tiles " + string.Join(" ", Page.Tiles.Take(8).Select(t => t.TileShape + ":" + t.Root.worldBound + (t.WallDot.resolvedStyle.display == DisplayStyle.Flex ? "*" : "")));

        private IEnumerator HandleTo(float pt)
        {
            var dock = Mount.Dock;
            var at = dock.Surface.Q("grabber").worldBound.center;
            float to = at.y - (pt - dock.Motion.TargetHeight);
            CardTestInput.TouchDown(dock.panel, at);
            yield return null;
            for (int i = 1; i <= 10; i++)
            {
                CardTestInput.TouchMove(dock.panel, new Vector2(at.x, Mathf.Lerp(at.y, to, i / 10f)));
                yield return null;
            }
            yield return CardTestInput.Settle(0.4f);
            _held = new Vector2(at.x, to);
        }

        private Vector2 _held;

        private IEnumerator Lift()
        {
            CardTestInput.TouchUp(Mount.Dock.panel, _held);
            yield return CardTestInput.Settle(0.6f);
        }

        [UnityTest]
        public IEnumerator TheCardsDisc_PutsTheSamePage_InTheDockOverTheWall_AndBack()
        {
            yield return WithTheMockupKinds(6);
            yield return OpenGallery();
            var page = Page;
            Assert.IsTrue(page.Tiles.All(t => t.WallDot == null || t.WallDot.resolvedStyle.display == DisplayStyle.None), "the screen has no gold dots (MD-640)");
            yield return OpenInDock(false);
            Assert.AreSame(page, Page, "the same page instance (MD-670: never a second page)");
            Assert.IsTrue(Page.InDock);
            Assert.AreSame(Card.Sheet.PageSlot, Mount.Dock.parent, "the dock in the card's page slot");
            Assert.IsTrue(Card.Sheet.PageOverWall, "the card's page over the wall");
            Assert.AreEqual(TsIcons.ToScreen, Card.Sheet.Flow.Where.Icon, "the disc shows the screen's glyph (MD-278)");
            Assert.AreNotSame(Card.Sheet.Flow.Where, Card.Sheet.Flow.Where.focusController?.focusedElement, "the disc left raised, no focus ring after the tap");
            Assert.AreEqual(SheetStopRule.Stop.Full, Card.Sheet.Stop, "the card's head at the top");
            Assert.Greater(Card.Sheet.Slots.Bar.Drawing.worldBound.height, 0f, "the card's bar stays");
            Assert.LessOrEqual(Mount.Dock.Surface.worldBound.yMax, Card.Sheet.Slots.Bar.Drawing.worldBound.yMax, "the dock stands on the bar");
            Assert.AreEqual(Color.clear, Card.Sheet.PageSlot.resolvedStyle.backgroundColor, "no paper between the head and the dock: the wall seen");
            Assert.AreEqual(DisplayStyle.None, Card.Sheet.PageStrip.resolvedStyle.display, "no compact strip over the wall (MD-677 is the screen's)");
            Assert.AreEqual(DisplayStyle.None, Page.Overline.resolvedStyle.display, "no overline in the dock");
            int onWall = GalleryFilterRule.OnWall(Media.Set.Items);
            Assert.AreEqual(9, onWall, "precondition: nine records with a place on the wall (U-MD11: m_painting_3, 4, 5)");
            Assert.AreSame(Page.Layout == GridLayout.Grid ? Page.Line : Page.StripHead, Mount.Dock.HeadLine, "the page's line held in the dock's head (its Top bar), seated by the one path");
            Assert.AreSame(Mount.Dock, Page.Root.parent, "the page in the dock's body (TsSheet.Seat)");
            Assert.AreEqual(DockHead.FilterRow, Mount.Dock.Head, "DockHeadRule: 2+ kinds = the filter row");
            Assert.AreEqual(string.Format(AppWords.Get("md_gal_lead"), AppWords.Get("md_gal_all_items"), Media.State.List.Count), Page.Field.Lead, "the Field: All · N, as on the screen (MD-699, md-01)");
            Assert.AreEqual("", Page.Field.Rest, "...and nothing after it: no all time, no wall count (MD-699)");
            Assert.AreEqual(onWall, Page.Tiles.Count(t => t.WallDot.resolvedStyle.display == DisplayStyle.Flex), "a gold dot on each tile with a place on the wall");
            Assert.IsTrue(Page.Tiles.Where(t => t.WallDot.resolvedStyle.display == DisplayStyle.Flex).All(t => CommonSlotsRule.HasWallPlace(t.Record)), "...and only those");

            yield return Tap(Card.Sheet.Flow.Where);
            yield return CardTestInput.Settle(0.6f);
            Assert.AreEqual(PagePlace.Screen, Mount.Place, "the disc again: the screen");
            Assert.AreSame(page, Page, "still the same page");
            Assert.IsFalse(Page.InDock);
            Assert.IsFalse(Card.Sheet.PageOverWall);
            Assert.AreSame(Card.Sheet.PageSlot, Page.Root.parent, "back over the blocks");
            Assert.AreSame(Page.Top, Page.Line.parent, "the line back in the page");
            Assert.IsNull(Mount.Dock.parent, "the dock away");

            yield return OpenInDock();
            Media.Close();
            yield return CardTestInput.Settle(0.4f);
            Assert.IsFalse(Card.Sheet.PageOverWall, "closed: the card's own form again");
            yield return TapBarMedia();
            Assert.AreEqual(PagePlace.World, Mount.Place, "it opens where the visitor last had it (place.last, MD-670)");
            yield return Tap(Card.Sheet.Flow.Where);
        }

        [UnityTest]
        public IEnumerator TheDocksRoom_EndsAtTheNavBarsTop_OpenAndLow_AndAtTheScreensFootWithNoBar()
        {
            yield return WithTheMockupKinds(6);
            yield return OpenInDock();
            var bar = Card.Sheet.Slots.Bar.Drawing;
            float Top() => TsSheet.BarTop(bar);
            Mount.Dock.SetStop("full");
            yield return CardTestInput.Settle(0.6f);
            yield return Tap(Page.Field);
            yield return CardTestInput.Settle(0.8f);
            var view = Page.Scroll.contentViewport.worldBound;
            Debug.Log("[U-KIT-DOCK-ROOM] open: bar top " + Top() + " body top " + (bar.worldBound.yMax - bar.BarHeight) + " inset " + Mount.Dock.Inset + " room " + Mount.Dock.Room + " " + Measures());
            Assert.AreEqual(Top(), Mount.Dock.Surface.worldBound.yMax, 1f, "the open dock ends at the nav bar's top");
            Assert.LessOrEqual(view.yMax, Top() + 0.5f, "the grid's room ends above the nav bar");
            var last = Page.Grid.Children().Where(r => r.resolvedStyle.display == DisplayStyle.Flex && r.worldBound.yMin < view.yMax).OrderBy(r => r.worldBound.yMax).LastOrDefault();
            Assert.IsNotNull(last, "a grid row in view");
            Assert.LessOrEqual(Mathf.Min(last.worldBound.yMax, view.yMax), Top() + 0.5f, "the last row seen is never behind the nav bar");
            Assert.LessOrEqual(Mount.Dock.Motion.Stops.Full, Mount.Dock.Room + 0.5f, "Full is clamped to the room");
            AppScreens.Router.Back();
            yield return CardTestInput.Settle(0.6f);
            Mount.Dock.BlockKey = Mount.Dock.BlockKey;
            yield return CardTestInput.Settle(0.6f);
            Debug.Log("[U-KIT-DOCK-ROOM] low: " + Measures());
            Assert.AreEqual(Top(), Mount.Dock.Surface.worldBound.yMax, 1f, "low: no empty band under its row, the dock sits on the bar's top");
            bar.style.display = DisplayStyle.None;
            try
            {
                yield return CardTestInput.Settle(0.6f);
                Debug.Log("[U-KIT-DOCK-ROOM] no bar: " + Measures());
                Assert.AreEqual(0f, Mount.Dock.Inset, 0.01f, "no nav bar: the room is the layer's foot");
                Assert.AreEqual(Mount.Dock.worldBound.yMax, Mount.Dock.Surface.worldBound.yMax, 1f);
            }
            finally { bar.style.display = StyleKeyword.Null; }
            yield return CardTestInput.Settle(0.4f);
            Assert.AreEqual(Top(), Mount.Dock.Surface.worldBound.yMax, 1f, "the bar back: the room ends at its top again");
            yield return Tap(Card.Sheet.Flow.Where);
        }

        [UnityTest]
        public IEnumerator TheDock_ScalesWithItsHeight_ByARealHandleDrag_AndSideways()
        {
            yield return WithTheMockupKinds(6);
            yield return OpenInDock();
            var table = new System.Text.StringBuilder();
            yield return HandleTo(440f);
            table.Append("440 -> " + Page.Layout + " " + Page.Columns + "; ");
            Assert.AreEqual(440f, Mount.Dock.Motion.TargetHeight, 2f, "the finger holds the dock at 440");
            Assert.AreEqual((GridLayout.Grid, 3), (Page.Layout, Page.Columns), "440: 3 columns (md-02)");
            var big = Page.Tiles[0].Root.worldBound;
            var small = Page.Tiles[1].Root.worldBound;
            float gap = CardTestInput.TokenPx("--ts-space-2");
            Assert.AreEqual(TileShape.Big, Page.Tiles[0].TileShape);
            Assert.AreEqual(2f * small.width + gap, big.width, 1.5f, "the big tile 2 columns wide");
            Assert.AreEqual(2f * small.height + gap, big.height, 1.5f, "...and 2 rows tall");
            Assert.AreEqual(GalleryTileRule.LaneAspect, small.height / small.width, 0.02f, "md-02's 6:5 tiles");
            Assert.IsTrue(Page.Tiles.All(t => t.Root.ClassListContains(MediaTileView.Block + "--mark")), "marks only in the dock");
            yield return Lift();
            yield return HandleTo(300f);
            table.Append("300 -> " + Page.Layout + " " + Page.Columns + "; ");
            Assert.AreEqual((GridLayout.Grid, 4), (Page.Layout, Page.Columns), "300: 4 columns");
            float row = Page.Grid[0].worldBound.height;
            yield return Lift();
            yield return HoldAt(Mount.Dock.Motion.TargetHeight + row * 0.5f);
            Assert.AreEqual((GridLayout.Grid, 4), (Page.Layout, Page.Columns), "half a row higher: still 4 columns");
            var view = Page.Scroll.contentViewport.worldBound;
            var cut = Page.Grid.Children().FirstOrDefault(r => r.worldBound.yMin < view.yMax - 1f && r.worldBound.yMax > view.yMax + 1f);
            Assert.IsNotNull(cut, "half a row higher: a row cut by the dock's foot");
            Assert.Less(cut.resolvedStyle.opacity, 0.99f, "...fades out (FadeEdgeRule, MD-700)");
            Assert.IsTrue(Page.Grid.Children().Where(r => r.worldBound.yMax <= view.yMax).All(r => r.resolvedStyle.opacity > 0.99f), "whole rows stay whole");
            yield return HandleTo(260f);
            table.Append("260 -> " + Page.Layout + "; ");
            Assert.AreEqual(GridLayout.Strip, Page.Layout, "260: layout C (md-28)");
            Assert.AreSame(Page.StripHead, Mount.Dock.HeadLine, "the strip's head held in the same band");
            Assert.AreEqual(string.Format(AppWords.Get("md_gal_strip"), Page.Tiles.Count, 9), Page.StripHead.Words,
                "13 media . (dot) 9 on the wall (MD-388; the items shown, MD-702)");
            Assert.IsTrue(Page.StripHead.WallDot, "the dot in the wall's gold (a bare list row's words, U-CL A5)");
            Assert.AreEqual(DisplayStyle.Flex, Page.Strip.resolvedStyle.display);
            Assert.AreEqual(DisplayStyle.None, Page.Grid.resolvedStyle.display);
            var tile = Page.Tiles[0].Root.worldBound;
            Assert.AreEqual(KitTheme.Number("--ts-media-strip-tile"), tile.width, 0.6f, "74 pt tiles (the theme's --ts-media-strip-tile)");
            Assert.AreEqual(tile.width, tile.height, 0.6f);
            Assert.Greater(Page.Tiles.Last().Root.worldBound.xMax, Page.Strip.worldBound.xMax, "one row scrolling sideways, cut at the right");
            yield return Lift();
            table.Append("260 released -> " + Mathf.Round(Mount.Dock.Motion.TargetHeight) + " pt; ");
            Assert.Less(Mount.Dock.Motion.TargetHeight, 260f, "released under 280: the dock draws down to its one row (MD-700)");
            Assert.AreEqual(GridLayout.Strip, Page.Layout, "...still layout C");
            Assert.AreEqual(Page.Scroll.contentViewport.worldBound.yMax, Page.Strip.worldBound.yMax + Page.Scroll.contentContainer.resolvedStyle.paddingBottom, 2f,
                "the row fits: no glass under it (md-28)");
            Debug.Log("[U-MD4b p2] GridScaleRule measured: " + table + "Half " + Mount.Dock.Motion.Stops.Half + " Full " + Mount.Dock.Motion.Stops.Full);
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return CardTestInput.Settle(0.8f);
                Mount.Dock.SetStop("half");
                yield return CardTestInput.Settle(0.6f);
                Assert.AreEqual(GridLayout.Strip, Page.Layout, "sideways: layout C (MD-248)");
            }
        }

        [UnityTest]
        public IEnumerator TheStripsButton_RaisesTheDock_WithThePanelOpen_APeriodMovesTheClock_BackClosesItFirst()
        {
            yield return OpenInDock();
            yield return HandleTo(220f);
            yield return Lift();
            Assume.That(Page.Layout, Is.EqualTo(GridLayout.Strip), "precondition: the dock low");
            float low = Mount.Dock.Motion.TargetHeight;
            yield return Tap(Page.StripFilter);
            yield return CardTestInput.Settle(0.6f);
            Assert.Greater(Mount.Dock.Motion.TargetHeight, low + 1f, "the dock rose");
            var first = Page.Tiles[0].Root.worldBound;
            bool full = Mount.Dock.Motion.TargetHeight >= Mount.Dock.Motion.Stops.Full - 1f;
            Assert.IsTrue(full || first.yMax <= Mount.Dock.Surface.worldBound.yMax + 1f, "to show a full row under the panel (or Full): row " + first + " dock " + Mount.Dock.Surface.worldBound);
            Assert.IsTrue(Page.FiltersOpen, "with the panel open");
            Assert.AreSame(Page.Panel, Mount.Dock.OpenPanel, "held in the dock's head under line A, not in the scroll");
            Assert.AreSame(Page.Panel.Body, Page.Filters.Root.parent);
            double before = Clock.ValueOf(Clock.Rule.YearsId);
            var points = Page.Filters.Points.ToList();
            int at = points.FindIndex(st => TimeRule.StopIndex(Clock.Rule.YearsAxis, st.id) != (int)before);
            Assume.That(at, Is.GreaterThanOrEqualTo(0));
            yield return Tap(Page.Filters.Rows.PeriodDots[at]);
            double after = Clock.ValueOf(Clock.Rule.YearsId);
            Debug.Log("[U-MD4b p2] period tap in the dock: years " + before + " -> " + after);
            Assert.AreNotEqual(before, after, "a period tap in the dock moves the wall's clock (MD-51)");
            Assert.IsNotNull(Media.State.Filter.Period, "and filters");
            AppScreens.Router.Back();
            yield return CardTestInput.Settle(0.6f);
            Assert.IsFalse(Page.FiltersOpen, "the app's ‹ closes the open filters first");
            Assert.IsNull(Mount.Dock.OpenPanel);
            Assert.AreEqual(PagePlace.World, Mount.Place, "the gallery stays in the dock");
            Assert.AreEqual(low, Mount.Dock.Motion.TargetHeight, 1f, "the dock back at its earlier height");
        }

        [UnityTest]
        public IEnumerator APinch_InTheDock_KeepsItsColumns_LowIsStillTheStrip()
        {
            try
            {
                yield return OpenInDock();
                yield return HandleTo(300f);
                yield return Lift();
                Assume.That((Page.Layout, Page.Columns), Is.EqualTo((GridLayout.Grid, 4)));
                Page.Pinch.Begin();
                Page.Pinch.Spread(2f);
                Page.Pinch.End();
                yield return CardTestInput.Settle(0.4f);
                Assert.AreEqual(2, Page.Columns, "the pinch: 2 columns");
                yield return HandleTo(340f);
                Assert.AreEqual(2, Page.Columns, "a new height keeps the pinched columns");
                yield return Lift();
                yield return HandleTo(250f);
                Assert.AreEqual(GridLayout.Strip, Page.Layout, "under 280: still the strip");
                yield return Lift();
                yield return HandleTo(320f);
                Assert.AreEqual((GridLayout.Grid, 2), (Page.Layout, Page.Columns), "back up: the pinched 2");
                yield return Lift();
            }
            finally
            {
                MediaSettings.PinnedColumns = 0;
            }
        }

        private string NowLineMeasure()
        {
            var tl = Page.Timeline.Timeline;
            if (tl.Now < 0 || tl.Now >= tl.LaneList.Count) return "no now lane";
            var box = tl.LaneList[tl.Now].Box;
            var view = Page.Scroll.contentViewport.worldBound;
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "line y {0:0.#}, now box top {1:0.#} (pad {2:0.#}, card top {3:0.#}), scroll {4:0.#} of {5:0.#}, lead {6:0.#}, viewport {7:0.#}..{8:0.#}, content {9:0.#}, pad bottom {10:0.#}",
                tl.NowLine.worldBound.center.y, box.worldBound.y, box.resolvedStyle.paddingTop, tl.LaneList[tl.Now].Card.worldBound.y,
                Page.Scroll.scrollOffset.y, Page.Scroll.verticalScroller.highValue, tl.Lead.layout.height, view.yMin, view.yMax,
                Page.Scroll.contentContainer.layout.height, tl.resolvedStyle.paddingBottom);
        }

        private IEnumerator HoldAt(float pt)
        {
            Mount.Dock.Motion.ApplyHeight(pt);
            yield return CardTestInput.Settle(0.6f);
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Dock([Values("pl", "pd", "yl", "yd")] string look)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetTheme(look[0] == 'p' ? "premium" : "playful");
                ThemeController.SetMode(look[1] == 'l' ? "light" : "dark");
                yield return WithTheMockupKinds(6);
                yield return OpenInDock();
                Mount.Dock.Motion.ApplyHeight(Mount.Dock.Motion.Stops.Half);
                yield return CardTestInput.Settle(0.6f);
                Debug.Log("[U-KIT-DOCK-ROOM] closed " + look + ": " + Measures());
                yield return Print("closed_" + look, DockFolder);
                yield return Tap(Page.Field);
                yield return CardTestInput.Settle(0.8f);
                Debug.Log("[U-KIT-DOCK-ROOM] open " + look + ": " + Measures());
                yield return Print("open_" + look, DockFolder);
                AppScreens.Router.Back();
                yield return CardTestInput.Settle(0.6f);
                yield return HandleTo(260f);
                yield return Lift();
                Debug.Log("[U-KIT-DOCK-ROOM] low " + look + ": " + Measures());
                yield return Print("low_" + look, DockFolder);
            }
            using (new CardTestInput.FixedGameViewSize(844, 390))
            {
                yield return CardTestInput.Settle(0.8f);
                Mount.Dock.Motion.ApplyHeight(Mount.Dock.Motion.Stops.Half);
                yield return CardTestInput.Settle(0.6f);
                Debug.Log("[U-KIT-DOCK-ROOM] landscape " + look + ": " + Measures());
                yield return Print("landscape_" + look, DockFolder);
            }
            yield return Tap(Card.Sheet.Flow.Where);
        }

        private const string DockFolder = "rounds/U-KIT-DOCK-ROOM/prints";

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TopBar([Values("pl", "pd", "yl", "yd")] string look)
        {
            string pair = (look[0] == 'p' ? "premium_" : "playful_") + (look[1] == 'l' ? "light" : "dark");
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    MediaPagePrints.Look(pair);
                    yield return WithTheMockupKinds();
                    yield return OpenGallery();
                    Page.Scroll.scrollOffset = new Vector2(0f, 300f);
                    yield return CardTestInput.Settle(0.6f);
                    Assume.That(Page.Bar, Is.EqualTo(GalleryBar.Collapsed), "the gallery pinned its line");
                    yield return Print("pinned_" + look, "rounds/U-KIT-TOPBAR/raw");
                    yield return Tap(Page.Field);
                    yield return CardTestInput.Settle(0.6f);
                    yield return Print("open_" + look, "rounds/U-KIT-TOPBAR/raw");
                    Page.Step(GalleryBarEvent.VeilTap);
                    yield return CardTestInput.Settle(0.4f);
                }
                finally
                {
                    MediaPagePrints.Look("premium_light");
                }
            }
        }

        private IEnumerator Print(string id, string folder = Folder)
        {
            for (int i = 0; i < 6; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(2);
            try { string png = TestEvidence.PathFor(folder, id + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K5([Values("before", "after")] string run, [Values("pl", "pd", "yl", "yd")] string look)
        {
            string folder = "U-CL/k5/" + run;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetTheme(look[0] == 'p' ? "premium" : "playful");
                ThemeController.SetMode(look[1] == 'l' ? "light" : "dark");
                yield return WithTheMockupKinds(6);
                yield return OpenInDock();
                yield return HoldAt(300f);
                yield return Print("md_dock300_" + look, folder);
                yield return HoldAt(260f);
                yield return Print("md_dock260_" + look, folder);
                yield return HoldAt(440f);
                Page.SetColumns(3);
                yield return Print("md_density_" + look, folder);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Round4c([Values("pl", "pd", "yl", "yd")] string look)
        {
            const string folder = "U-MD4c";
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetTheme(look[0] == 'p' ? "premium" : "playful");
                ThemeController.SetMode(look[1] == 'l' ? "light" : "dark");
                yield return WithTheMockupKinds(6);
                yield return OpenGallery();
                var video = Page.Motions.FirstOrDefault(m => m.Kind == MediaRecordKinds.Video);
                if (video != null) Page.Scroll.ScrollTo(video.Tile.Root);
                yield return CardTestInput.Settle(1f);
                for (int f = 0; f < 3; f++)
                {
                    yield return Print("motion_" + f + "_" + look, folder);
                    yield return new WaitForSecondsRealtime(1f);
                }
                Debug.Log("[U-MD4c] motion " + look + ": leased " + MediaGalleryMount.Current.Previews.Leased + " playing "
                    + string.Join(",", Page.Motions.Where(m => m.Playing || !m.Paused).Select(m => m.Kind + (m.Playing ? "*" : ""))));
                Page.Scroll.scrollOffset = Vector2.zero;
                if (look == "pl")
                {
                    yield return Tap(Page.Field);
                    yield return CardTestInput.Settle(0.6f);
                    int quake = Page.Filters.Points.ToList().FindIndex(st => st.id == "quake");
                    if (quake >= 0) yield return Tap(Page.Filters.Rows.PeriodDots[quake]);
                    yield return CardTestInput.Settle(0.6f);
                    Debug.Log("[U-MD4c] M2 screen kinds with 1755: " + string.Join(",", Page.Filters.KindKeys));
                    yield return Print("rail_1755_screen_pl", folder);
                    Page.ShowFilters(false);
                    yield return Tap(Page.Views.Items[1]);
                    yield return CardTestInput.Settle(0.6f);
                    yield return Print("timeline_bare_pl", folder);
                    yield return Tap(Page.Field);
                    yield return CardTestInput.Settle(0.6f);
                    Debug.Log("[U-MD4c] M2 Timeline kinds with 1755: " + string.Join(",", Page.Filters.KindKeys));
                    yield return Print("rail_1755_timeline_pl", folder);
                    Page.ShowFilters(false);
                    yield return Tap(Page.Views.Items[0]);
                    yield return CardTestInput.Settle(0.4f);
                }
                yield return OpenInDock(false);
                yield return HandleTo(300f);
                yield return Lift();
                Debug.Log("[U-MD4c] 300 " + look + ": " + Measures());
                yield return Print("dock_300_" + look, folder);
                yield return HandleTo(250f);
                yield return Lift();
                Debug.Log("[U-MD4c] low release " + look + ": " + Measures() + " strip " + Page.Strip.worldBound + " view " + Page.Scroll.contentViewport.worldBound);
                yield return Print("dock_low_" + look, folder);
                if (look == "pl")
                {
                    yield return Tap(Page.StripFilter);
                    yield return CardTestInput.Settle(0.6f);
                    int quake = Page.Filters.Points.ToList().FindIndex(st => st.id == "quake");
                    if (quake >= 0)
                    {
                        Page.Scroll.ScrollTo(Page.Filters.Rows.PeriodDots[quake]);
                        yield return CardTestInput.Settle(0.3f);
                        yield return Tap(Page.Filters.Rows.PeriodDots[quake]);
                    }
                    yield return CardTestInput.Settle(0.6f);
                    Page.Scroll.scrollOffset = Vector2.zero;
                    yield return CardTestInput.Settle(0.3f);
                    Debug.Log("[U-MD4c] M2 dock kinds with 1755: " + string.Join(",", Page.Filters.KindKeys));
                    yield return Print("rail_1755_dock_pl", folder);
                    Media.Filter(new GalleryFilter(), Clock.Rule, System.DateTime.Now.Year);
                }
            }
        }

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

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_A5Gallery([Values("before", "after", "p3a")] string run, [Values("pl", "pd", "yl", "yd")] string look)
        {
            string folder = "U-CL/a5/gal_" + run;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                ThemeController.SetTheme(look[0] == 'p' ? "premium" : "playful");
                ThemeController.SetMode(look[1] == 'l' ? "light" : "dark");
                yield return WithTheMockupKinds(6);
                yield return OpenGallery();
                yield return CardTestInput.Settle(1f);
                yield return Print("01_grid_" + look, folder);
                yield return Tap(Page.Field);
                yield return CardTestInput.Settle(0.6f);
                yield return Print("02_open_" + look, folder);
                int quake = Page.Filters.Points.ToList().FindIndex(st => st.id == "quake");
                if (quake >= 0) yield return Tap(Page.Filters.Rows.PeriodDots[quake]);
                yield return CardTestInput.Settle(0.6f);
                if (Page.Filters.MomentStops.Count > 1) yield return Tap(Page.Filters.MomentStops[1]);
                yield return CardTestInput.Settle(0.6f);
                yield return Print("03_open_moment_" + look, folder);
                Page.ShowFilters(false);
                Media.Filter(new GalleryFilter(), Clock.Rule, System.DateTime.Now.Year);
                yield return CardTestInput.Settle(0.4f);
                yield return Tap(Page.Views.Items[1]);
                yield return CardTestInput.Settle(0.8f);
                yield return Print("04_timeline_" + look, folder);
                Debug.Log("[U-CL A5] now line " + look + ": " + NowLineMeasure());
                string soonKind = null;
                foreach (string kind in Page.Filters.KindKeys.Where(k => k != "").ToList())
                {
                    Media.Filter(new GalleryFilter { Kind = kind }, Clock.Rule, System.DateTime.Now.Year);
                    yield return CardTestInput.Settle(0.4f);
                    if (Page.Soon.resolvedStyle.display == DisplayStyle.Flex) { soonKind = kind; break; }
                }
                Debug.Log("[U-CL A5] Coming soon " + look + ": kind " + (soonKind ?? "none (no kind lacks a Timeline)"));
                if (soonKind != null) yield return Print("11_timeline_soon_" + look, folder);
                Media.Filter(new GalleryFilter(), Clock.Rule, System.DateTime.Now.Year);
                yield return CardTestInput.Settle(0.4f);
                yield return Tap(Page.Views.Items[0]);
                yield return CardTestInput.Settle(0.4f);
                Page.Scroll.scrollOffset = new Vector2(0f, 400f);
                yield return CardTestInput.Settle(0.8f);
                yield return Print("05_pinned_" + look, folder);
                yield return Tap(Page.Field);
                yield return CardTestInput.Settle(0.6f);
                yield return Print("06_over_" + look, folder);
                yield return Tap(Page.Veil);
                Page.Scroll.scrollOffset = Vector2.zero;
                yield return CardTestInput.Settle(0.4f);
                Page.Pinch.Begin();
                Page.Pinch.Spread(0.67f);
                yield return CardTestInput.Settle(0.2f);
                yield return Print("07_pinch_" + look, folder);
                Page.Pinch.End();
                yield return CardTestInput.Settle(0.6f);
                MediaSettings.PinnedColumns = 0;
                yield return OpenInDock();
                foreach (float pt in new[] { 440f, 300f, 260f })
                {
                    yield return HoldAt(pt);
                    yield return Print("08_dock_" + pt + "_" + look, folder);
                }
                yield return HandleTo(260f);
                yield return Lift();
                yield return CardTestInput.Settle(0.8f);
                yield return Print("12_dock_low_released_" + look, folder);
                yield return HoldAt(440f);
                yield return Tap(Page.Views.Items[1]);
                yield return CardTestInput.Settle(0.6f);
                yield return Print("09_dock_timeline_" + look, folder);
                Debug.Log("[U-CL A5] now line dock " + look + ": " + NowLineMeasure());
                yield return Tap(Page.Views.Items[0]);
                Media.Filter(new GalleryFilter { Kind = MediaRecordKinds.Picture }, Clock.Rule, System.DateTime.Now.Year);
                yield return HoldAt(260f);
                yield return Print("10_dock_low_filtered_" + look, folder);
                Media.Filter(new GalleryFilter(), Clock.Rule, System.DateTime.Now.Year);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_FiltersPeriod([Values(390, 320)] int width, [Values("pl", "pd", "yl", "yd")] string look)
        {
            using (new CardTestInput.FixedGameViewSize(width, width == 390 ? 844 : 693))
            {
                MediaPagePrints.Look((look[0] == 'p' ? "premium_" : "playful_") + (look[1] == 'l' ? "light" : "dark"));
                yield return WithTheMockupKinds();
                yield return OpenGallery();
                yield return Print("closed_" + width + "_" + look, "rounds/U-KIT-FIX-C/raw");
                Debug.Log("[U-KIT-FIX-C] closed " + width + " " + look + ": line " + Page.Line.worldBound + " views " + Page.Views.worldBound + " field " + Page.Field.worldBound);
                Page.Pinch.Begin();
                Page.Pinch.Spread(0.5f);
                yield return CardTestInput.Settle(0.2f);
                yield return Print("dots_" + width + "_" + look, "rounds/U-KIT-FIX-C/raw");
                Page.Pinch.Spread(1f);
                Page.Pinch.End();
                MediaSettings.PinnedColumns = 0;
                yield return CardTestInput.Settle(0.4f);
                yield return Tap(Page.Field);
                yield return CardTestInput.Settle(0.6f);
                yield return TapAPeriod();
                yield return Print("filters_" + width + "_" + look, "rounds/U-KIT-FIX-C/raw");
                Debug.Log("[U-KIT-FIX-C] " + width + " " + look + ": inner " + Page.Panel.Inner.worldBound + " line " + Page.Line.worldBound + " field " + Page.Field.worldBound);
                MediaPagePrints.Look("premium_light");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_DotsOverAPicture([Values(390, 320)] int width, [Values("pl", "pd", "yl", "yd")] string look)
        {
            using (new CardTestInput.FixedGameViewSize(width, width == 390 ? 844 : 693))
            {
                MediaPagePrints.Look((look[0] == 'p' ? "premium_" : "playful_") + (look[1] == 'l' ? "light" : "dark"));
                yield return WithTheMockupKinds();
                yield return OpenGallery();
                Page.Pinch.Begin();
                Page.Pinch.Spread(0.5f);
                yield return CardTestInput.Settle(0.2f);
                yield return Print("dots_" + width + "_" + look, "rounds/U-KIT-FIX-D/raw");
                Debug.Log("[U-KIT-FIX-D] dots " + width + " " + look + ": pill " + Page.Density.worldBound);
                Page.Pinch.Spread(1f);
                Page.Pinch.End();
                MediaSettings.PinnedColumns = 0;
                MediaPagePrints.Look("premium_light");
            }
        }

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

        [UnityTest]
        public IEnumerator TheGallery_NoClipNoOverlap([Values(390, 320)] int width)
        {
            using (new CardTestInput.FixedGameViewSize(width, width == 390 ? 844 : 693))
            {
                var found = new System.Collections.Generic.List<string>();
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return OpenGallery();
                        yield return CardTestInput.Settle(0.6f);
                        found.AddRange(LayoutFit.NoClipNoOverlap(Page.Root).Select(f => pair + " page: " + f));
                        yield return Tap(Page.Field);
                        yield return CardTestInput.Settle(0.6f);
                        found.AddRange(LayoutFit.NoClipNoOverlap(Page.Root).Select(f => pair + " filters: " + f));
                        yield return TapAPeriod();
                        found.AddRange(LayoutFit.NoClipNoOverlap(Page.Root).Select(f => pair + " period: " + f));
                        found.AddRange(LayoutFit.OutOf(Page.Line, Page.Panel.Inner).Select(f => pair + " period head: " + f));
                        found.AddRange(LayoutFit.OutOf(Page.Field, Page.Panel.Inner).Select(f => pair + " period field: " + f));
                        found.AddRange(WordsApart(Page.Filters.Rows.PeriodDots).Select(f => pair + " period words: " + f));
                        found.AddRange(NextKindHalf().Select(f => pair + " kinds: " + f));
                        string first = Page.Field.Lead.Split(TsField.PartBreak)[0].Trim();
                        if (!Page.Field.Words.text.Contains(first)) found.Add(pair + " period field: the lead's first part «" + first + "» dropped");
                        Media.Filter(new GalleryFilter(), Clock.Rule, System.DateTime.Now.Year);
                        Page.ShowFilters(false);
                        yield return CardTestInput.Settle(0.3f);
                    }
                }
                finally { MediaPagePrints.Look("premium_light"); }
                Assert.IsEmpty(found, width + " pt:\n" + string.Join("\n", found));
            }
        }

        private static System.Collections.Generic.IEnumerable<string> WordsApart(System.Collections.Generic.IReadOnlyList<Button> stops)
        {
            float gap = ThemeController.TryResolverFor(stops[0], out var theme) && theme.TryPixels(SubRowView.WordsLeastToken, out float px) ? px : 0f;
            var lines = stops.Select(s => s.Q(className: SubRowView.Block + "__stop-line").worldBound).ToList();
            for (int i = 0; i + 1 < lines.Count; i++)
                if (lines[i + 1].xMin - lines[i].xMax < gap - 0.5f)
                    yield return "stop " + i + " " + lines[i] + " and " + (i + 1) + " " + lines[i + 1] + " closer than " + gap.ToString("0") + " pt";
        }

        private System.Collections.Generic.IEnumerable<string> NextKindHalf()
        {
            var rows = Page.Filters.Rows;
            if (!rows.Over) yield break;
            var view = rows.Slide.contentViewport.worldBound;
            var cut = rows.Kinds.FirstOrDefault(k => k.worldBound.xMax > view.xMax + 0.5f);
            if (cut == null) { yield return "over, yet every kind is whole: view " + view + ", last " + rows.Kinds[rows.Kinds.Count - 1].worldBound; yield break; }
            float seen = (view.xMax - cut.worldBound.xMin) / cut.worldBound.width;
            if (seen < 0.3f || seen > 0.7f) yield return "the next kind shows " + seen.ToString("0.00") + " of itself, not about half";
        }

        private IEnumerator TapAPeriod()
        {
            var points = Page.Filters.Points.ToList();
            int at = points.FindIndex(s => s.id == "quake");
            if (at < 0) at = points.FindIndex(s => TimeRule.StopIndex(Clock.Rule.YearsAxis, s.id) != (int)Clock.ValueOf(Clock.Rule.YearsId));
            Assert.GreaterOrEqual(at, 0, "a period to choose");
            yield return Tap(Page.Filters.Rows.PeriodDots[at]);
            yield return CardTestInput.Settle(0.6f);
            Assert.IsNotEmpty(Page.Field.Rest, "the Field says the period");
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMediaInterior([Values("final")] string run)
        {
            MediaPagePrints.Over = MediaPagePrints.Interior;
            try
            {
                yield return Prints_PropMedia(run);
            }
            finally { MediaPagePrints.Over = ""; }
        }

        private IEnumerator WithBlockAKinds()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            var place = Session.Config.pois.First(p => p != null && p.id == Place);
            _recordsBefore = Media.Records.ToList();
            _placeBefore = place.media;
            var real = Media.SetOf(MediaSet.PlacePrefix + Place).Items.Where(r => !string.IsNullOrEmpty(r.id)).ToList();
            var video = real.FirstOrDefault(r => r.kind == MediaRecordKinds.Video);
            Assume.That(video, Is.Not.Null, "precondition: the painting has a video");
            video = JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(video));
            video.length = 55;
            if (string.IsNullOrEmpty(video.preview?.image)) video.preview = new MediaPreview { image = "video/lisbon_square_castle_poster.jpg" };
            MediaChapter Chapter(float at, string name) => new MediaChapter { at = at, name = new System.Collections.Generic.List<ScopeCell> { new ScopeCell("en", name) } };
            var extras = new System.Collections.Generic.List<MediaRecord>
            {
                video,
                new MediaRecord { id = "m_g_model", kind = MediaRecordKinds.Model, file = "default:azulejo_arch" },
                new MediaRecord { id = "m_g_pano", kind = MediaRecordKinds.Panorama, file = "default:tiled_room_360" },
                new MediaRecord { id = "m_g_anim", kind = MediaRecordKinds.Animation, name = "Lights on at dusk", preview = new MediaPreview { image = "images/paco_gallery_2.jpg" } },
                new MediaRecord
                {
                    id = "m_g_audio", kind = MediaRecordKinds.Audio, file = "audio/guide_paco_en.mp3", name = "The palace by the river", length = 191,
                    preview = new MediaPreview { image = "images/paco_hotspots.jpg" },
                    chapters = new System.Collections.Generic.List<MediaChapter> { Chapter(0, "The palace on the water"), Chapter(19, "The king moves down"), Chapter(90, "The earthquake") },
                    when = new System.Collections.Generic.List<TimeTag> { new TimeTag { stops = new System.Collections.Generic.List<string> { "y1580" } } },
                },
            };
            var lead = real.First(r => r.kind != MediaRecordKinds.Video);
            var rest = real.Where(r => r != lead && r.id != video.id).ToList();
            var records = _recordsBefore.Where(r => r.id != video.id).Concat(extras).ToList();
            var ids = new System.Collections.Generic.List<string> { lead.id }.Concat(extras.Select(r => r.id)).Concat(rest.Select(r => r.id)).ToList();
            for (int i = 0, n = 0; i < records.Count && n < 6; i++)
            {
                if (!ids.Contains(records[i].id) || records[i].kind == MediaRecordKinds.Audio || (ids.IndexOf(records[i].id) % 2) != 0) continue;
                var copy = JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(records[i]));
                copy.world = new MediaWorld { verb = "lay" };
                records[i] = copy;
                n++;
            }
            CardHost.Of(Session).UseMedia(records);
            place.media = new PlaceMediaSet { items = ids };
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_BlockA()
        {
            const string folder = "U-MD-A-BUILD/raw";
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    yield return WithBlockAKinds();
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return OpenGallery();
                        yield return CardTestInput.Settle(0.8f);
                        yield return Print("a1_gallery_" + pair, folder);
                        Debug.Log("[U-MD-A] " + pair + " tiles " + string.Join(" ", Page.Tiles.Select(t => t.Kind + ":" + t.TileShape)));
                        var row = Page.Tiles.FirstOrDefault(t => t.TileShape == TileShape.Wide);
                        if (row != null)
                        {
                            float y = row.Root.worldBound.yMax - Page.Scroll.contentContainer.worldBound.yMin - Page.Scroll.contentViewport.worldBound.height * 0.6f;
                            Page.Scroll.scrollOffset = new Vector2(0f, Mathf.Max(0f, y));
                            yield return CardTestInput.Settle(0.8f);
                        }
                        yield return Print("a2_gallery_audio_" + pair, folder);
                        Page.Scroll.scrollOffset = Vector2.zero;
                        yield return CardTestInput.Settle(0.4f);
                        yield return Tap(Page.Field);
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("b1_filters_" + pair, folder);
                        int quake = Page.Filters.Points.ToList().FindIndex(x => x.id == "quake");
                        if (quake >= 0) yield return Tap(Page.Filters.Rows.PeriodDots[quake]);
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("b2_filters_second_line_" + pair, folder);
                        Page.ShowFilters(false);
                        Media.Filter(new GalleryFilter(), Clock.Rule, System.DateTime.Now.Year);
                        yield return CardTestInput.Settle(0.4f);
                        if (Page.Views.resolvedStyle.display == DisplayStyle.Flex)
                        {
                            yield return Tap(Page.Views.Items[1]);
                            yield return CardTestInput.Settle(1f);
                            yield return Print("c1_timeline_" + pair, folder);
                            Page.Timeline.Timeline.ScrollToLane(Page.Timeline.Lanes.Count - 1, false);
                            yield return CardTestInput.Settle(0.8f);
                            yield return Print("c2_timeline_end_" + pair, folder);
                            Debug.Log("[U-MD-A] " + pair + " lanes " + string.Join(" | ", Page.Timeline.Lanes.Select(l => (l.StopId == "" ? "undated" : l.StopId) + " " + l.Items.Count)));
                            yield return Tap(Page.Views.Items[0]);
                            yield return CardTestInput.Settle(0.4f);
                        }
                        Page.Scroll.scrollOffset = Vector2.zero;
                        yield return OpenInDock(false);
                        yield return HoldAt(560f);
                        yield return Print("d1_dock_" + pair, folder);
                        yield return HoldAt(260f);
                        yield return Print("e1_dock_low_" + pair, folder);
                        Media.Close();
                        MediaSettings.PlaceChoice = PagePlaceRule.Default;
                        AppScreens.Router?.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.UntilSettled(Card.Sheet);
                        yield return CardTestInput.Settle(1f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMedia([Values("final")] string run)
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    yield return WithTheMockupKinds(6);
                    foreach (string wall in MediaPagePrints.Walls)
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, wall);
                        yield return OpenGallery();
                        yield return CardTestInput.Settle(0.8f);
                        yield return MediaPagePrints.Shot(run, "s01_gallery", pair, wall);
                        yield return Tap(Page.Field);
                        yield return CardTestInput.Settle(0.6f);
                        yield return MediaPagePrints.Shot(run, "s02_filters", pair, wall);
                        Page.ShowFilters(false);
                        yield return CardTestInput.Settle(0.4f);
                        yield return OpenInDock(false);
                        yield return HoldAt(440f);
                        yield return MediaPagePrints.Shot(run, "s04_dock", pair, wall);
                        yield return HoldAt(260f);
                        yield return MediaPagePrints.Shot(run, "s05_dock_low", pair, wall);
                        Media.Close();
                        MediaSettings.PlaceChoice = PagePlaceRule.Default;
                        AppScreens.Router?.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.UntilSettled(Card.Sheet);
                        yield return CardTestInput.Settle(1f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
        }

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
                        MediaSettings.PinnedColumns = 0;
                    }
                    Media.Close();
                    yield return CardTestInput.Settle(0.3f);
                }
            }
        }
    }
}
