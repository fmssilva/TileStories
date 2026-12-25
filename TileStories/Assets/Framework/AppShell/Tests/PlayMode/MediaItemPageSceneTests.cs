using System.Collections;
using System.Collections.Generic;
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

namespace TileStories.Tests
{
    // The Media item page on the REAL LivingRoom (U-MD6b-2), through MediaService.
    // On the pages layer. Real taps: a point chosen and let go, See through's ruler, Full's commands hiding and back, a swipe on the Item bar, ‹ one page back.
    // Prints (Explicit): the seven screens (TestEvidence/U-MD6b/part2), the A5 gate, K8 audio, C4's stage and C6's command rows before and after.
    [Category("AppShell")]
    [Category("Media")]
    public class MediaItemPageSceneTests : SearchSceneFixture
    {
        private const string Folder = "U-MD6b/part2", Place = "painting";
        private static AppScreensHost Screens => Object.FindFirstObjectByType<AppScreensHost>();
        private MediaService Media => MediaService.Of(Session);
        private VisualElement Page => Screens.PagesLayer.Q("md-item");
        private string _suffix = "";
        private string _folder = Folder;

        private static MediaRecord Picture(string id, string file, string name, string year, string kind = MediaRecordKinds.Picture) =>
            new MediaRecord
            {
                id = id, kind = kind, file = file, name = name,
                when = year == "" ? new List<TimeTag>() : new List<TimeTag> { new TimeTag { from = year, to = year } },
                caption = new List<ScopeCell> { new ScopeCell("en", "The royal procession crosses the square. The painter stood where the square opens today: the procession crosses it on its way to the chapel.") },
                credit = new List<ScopeCell> { new ScopeCell("en", "Dirk Stoop, about 1662") },
            };

        private static List<MediaRecord> Records()
        {
            var procession = Picture("m_procession", "images/paco_hotspots.jpg", "The royal procession", "1662");
            procession.world = new MediaWorld { verb = MediaWorldVerbs.Fit };
            procession.regions = new List<MediaRegion>
            {
                new MediaRegion { id = "d1", rect = new[] { 0.05f, 0.3f, 0.2f, 0.3f }, name = { new ScopeCell("en", "The twin-tower church") }, text = { new ScopeCell("en", "Closes the square on the left") } },
                new MediaRegion { id = "d2", rect = new[] { 0.72f, 0.38f, 0.26f, 0.3f }, name = { new ScopeCell("en", "The Torre\u00e3o") }, text = { new ScopeCell("en", "Terzi's tower on the river, lost in 1755. Turn it in the 3D model and see it from the square.") }, opens = "m:m_palace_3d" },
            };
            var video = Picture("m_square", "images/paco_gallery_2.jpg", "The square at dusk", "", MediaRecordKinds.Video);
            video.length = 55;
            var then = Picture("m_palace_then", "images/paco_before_1755.jpg", "The palace and the square", "1750");
            then.then_now = new MediaThenNow { now = "m_palace_now" };
            then.caption = new List<ScopeCell> { new ScopeCell("en", "The palace stood where the square opens today. Slide to see the river front before the earthquake and the square that replaced it.") };
            then.world = new MediaWorld { verb = MediaWorldVerbs.Fit };
            var now = Picture("m_palace_now", "images/paco_after_today.jpg", "The square today", "");
            var tall = Picture("m_tower", "images/castle_photo_1.jpg", "The castle's tower", "1900");
            var list = new List<MediaRecord> { procession, video, then, tall, now };
            if (_withAudio) list.Add(new MediaRecord { id = "m_voice", kind = MediaRecordKinds.Audio, file = "audio/guide_paco_en.mp3", name = "The Palace Yard", length = 191 });
            if (_with3D) list.Add(new MediaRecord { id = "m_palace_3d", kind = MediaRecordKinds.Model, name = "The palace in 3D" });
            for (int i = 1; i <= 3; i++)
                list.Add(new MediaRecord { id = "m_anim_" + i, kind = MediaRecordKinds.Animation, animation = new MediaAnimation { @base = new MediaAnimationBase { m = "m:m_procession" } } });
            return list;
        }

        private static bool _with3D, _withAudio;

        private MediaSet Set(List<MediaRecord> records) => new MediaSet(MediaSet.PlacePrefix + Place,
            records.Where(r => r.kind != MediaRecordKinds.Animation && r.id != "m_palace_now" && r.id != "m_palace_3d").ToList());

        [UnityTearDown]
        public IEnumerator Restore()
        {
            _withAudio = false;
            Card.Audio?.Stop();
            if (Media.IsOpen) Media.Close();
            AppScreens.Router?.ClosePath();
            CardHost.Of(Session)?.UseMedia(null);
            Look("premium", "light");
            yield return null;
        }

        private IEnumerator Open(string item, bool path, bool inCard = false)
        {
            for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
            var records = Records();
            Media.UseRecords(records);
            var set = Set(records);
            if (path)
            {
                SelectionEventBus.Select(Place);
                yield return CardTestInput.UntilSettled(Card.Sheet);
                if (inCard)
                {
                    Card.Sheet.SetStop(SheetStopRule.Stop.Full);
                    yield return CardTestInput.UntilSettled(Card.Sheet);
                }
                Media.Open(set, "", new MediaOrigin("poi:" + Place, way: inCard ? MediaOrigin.Kind.SeeAll : MediaOrigin.Kind.None));
            }
            Media.Open(set, item, new MediaOrigin("poi:" + Place));
            yield return Frames(6);
            Assert.IsNotNull(Page, "the item page is mounted on the pages layer");
            Assert.AreEqual(DisplayStyle.Flex, Page.resolvedStyle.display);
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private static Vector2 Middle(VisualElement e) => e.worldBound.center;

        [UnityTest]
        public IEnumerator AnItemsAboutBlocks_ShowInItsPanel_InTheCardsViews()
        {
            var records = Records();
            records[0].about = new List<BlockInstanceData>
            {
                new BlockInstanceData
                {
                    key = "about_1", kind = BuiltInBlocks.RichTextKind,
                    fields = new List<BlockFieldValue> { new BlockFieldValue { key = BuiltInBlocks.RichTextBodyField, text = new List<ScopeCell> { new ScopeCell("en", "Painted for the king's own rooms.") } } },
                },
            };
            Media.UseRecords(records);
            SelectionEventBus.Select(Place);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Media.Open(Set(records), "m_procession", new MediaOrigin("poi:" + Place));
            yield return Frames(6);
            var about = MediaPageMount.Current.Page.Panel.About;
            Assert.AreEqual(DisplayStyle.Flex, about.resolvedStyle.display, "the About shows");
            var rich = about.Q("card-rich-text");
            Assert.IsNotNull(rich, "drawn by the card's rich text view");
            StringAssert.Contains("Painted for the king's own rooms.", string.Join(" ", rich.Query<TextElement>().ToList().Select(t => t.text)));
            Media.Close();
            yield return Frames(2);
            Media.Open(Set(records), "m_tower", new MediaOrigin("poi:" + Place));
            yield return Frames(6);
            Assert.AreEqual(DisplayStyle.None, MediaPageMount.Current.Page.Panel.About.resolvedStyle.display, "a record without About: caption and credit alone");
        }

        [UnityTest]
        public IEnumerator APoint_OpensItsRowAndSelectsIt_SeveralStayOpen_TheHighlightOnTheLast_TheSameAgainCloses()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_procession", false);
                Assert.IsFalse(Page.Q("entry-1").ClassListContains(TsPointList.Block + "__entry--open") || Page.Q("entry-2").ClassListContains(TsPointList.Block + "__entry--open"),
                    "the points list starts closed");
                var two = Page.Q<TsPointMarker>("point-2");
                Assert.IsTrue(two.ClassListContains(TsPointMarker.CategoryClass + "2"), "point 2 wears category colour 2");
                float headTop = Page.Q("entry-2").Q("entry-row").worldBound.yMin - Page.Q("entry-2").worldBound.yMin;
                yield return CardTestInput.Tap(Page.panel, Middle(two));
                yield return Frames(3);
                Assert.AreEqual("d:d2", Media.State.Page.Point);
                Assert.IsTrue(Page.Q<TsPointMarker>("point-2").Chosen, "its marker ringed");
                var frame = Page.Q<TsShowFrame>("chosen");
                Assert.IsNotNull(frame.Target, "its box in the show frame's corners");
                var gold = Color.clear;
                Assert.IsTrue(ThemeController.TryResolverFor(frame, out var theme) && theme.TryColour(TsShowFrame.GoldToken, out gold), "precondition: the gold");
                Assert.AreEqual((Color32)gold, (Color32)frame.Ink, "the chosen frame is the kit's soft gold, never the point's colour");
                var entry2 = Page.Q("entry-2");
                Assert.IsTrue(entry2.ClassListContains(TsPointList.Block + "__entry--open"), "its row opened");
                Assert.IsNotNull(entry2.Q<TsPanel>("entry-highlight"), "the highlight round the last tapped row");
                Assert.AreEqual(headTop, entry2.Q("entry-row").worldBound.yMin - entry2.worldBound.yMin, 0.5f, "opening keeps the row's margins");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsPointMarker>("point-1")));
                yield return Frames(3);
                Assert.AreEqual("d:d1", Media.State.Page.Point);
                CollectionAssert.AreEquivalent(new[] { "d:d2", "d:d1" }, Media.State.Page.Open, "both rows open");
                Assert.IsNull(Page.Q("entry-2").Q("entry-highlight"), "the highlight left row 2");
                Assert.IsNotNull(Page.Q("entry-1").Q("entry-highlight"), "and is on row 1, the last tapped");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q("entry-1").Q("entry-row")));
                yield return Frames(3);
                Assert.AreEqual("", Media.State.Page.Point, "its row tapped again: none selected");
                CollectionAssert.AreEqual(new[] { "d:d2" }, Media.State.Page.Open, "row 1 closed, row 2 still open");
                Assert.IsNull(Page.Q<TsShowFrame>("chosen").Target);
            }
        }

        [UnityTest]
        public IEnumerator WhileThePageIsOpen_NothingUnderThePagesLayerShows_AndItAllComesBack()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_procession", true);
                var host = Screens;
                var others = host.PagesLayer.parent.Children().Where(e => e != host.PagesLayer && e != host.OverlaysLayer && e != host.NoticesLayer && e != host.EntryLayer
                    && !(e is PathListView)).ToList();
                Assert.IsTrue(others.Any(e => e.name == "azu-world"), "precondition: Azu in the world hangs on the app's root");
                foreach (var e in others) Assert.AreEqual(Visibility.Hidden, e.resolvedStyle.visibility, "under the page: " + e.name + " " + string.Join(".", e.GetClasses()));
                var under = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None).Where(d => d.name == "PoiCard" || d.name == "TimeControl").ToList();
                Assert.AreEqual(2, under.Count, "precondition: the card and the time control are documents of their own");
                Assert.IsTrue(under.All(d => d.rootVisualElement.resolvedStyle.visibility == Visibility.Hidden && d.rootVisualElement.resolvedStyle.opacity == 0f),
                    "every document under the page is out of sight (clear too: the time control's entry sets its own visibility)");
                var markers = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.isRootCanvas && c.renderMode == RenderMode.WorldSpace).ToList();
                CollectionAssert.IsNotEmpty(markers, "precondition: the wall's markers are world canvases");
                Assert.IsTrue(markers.All(c => !c.enabled), "the wall's markers leave the camera's picture");
                Media.Close();
                yield return Frames(3);
                foreach (var e in others) Assert.AreEqual(Visibility.Visible, e.resolvedStyle.visibility, "back: " + e.name);
                Assert.IsTrue(under.All(d => d.rootVisualElement.resolvedStyle.visibility == Visibility.Visible), "every document back");
                Assert.IsTrue(markers.All(c => c == null || c.enabled), "the markers back");
            }
        }

        [UnityTest]
        public IEnumerator ThenAndNow_HasNoEye_AndADragMovesTheLine()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_palace_then", false);
                var page = MediaPageMount.Current.Page;
                Assert.IsNull(page.SeeThrough, "then & now has no See through (Q3)");
                float before = page.ThenNow.Position;
                var compare = page.ThenNow.Root;
                yield return CardTestInput.DragFrom(Page.panel, compare.worldBound.center, new Vector2(-compare.worldBound.width * 0.25f, 0f));
                yield return Frames(3);
                Assert.Less(page.ThenNow.Position, before - 0.1f, "a drag to the left moves the line left");
            }
        }

        [UnityTest]
        public IEnumerator SeeThrough_OpensItsRulerAtHalf_AndTheCheckClosesIt()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_procession", false);
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("see-through")));
                yield return Frames(3);
                Assert.AreEqual((SeeThroughRule.Mode.Slider, SeeThroughRule.First), (Media.State.Page.SeeThrough.Mode, Media.State.Page.SeeThrough.Value));
                Assert.Less(Page.Q("md-picture").Q("frame").resolvedStyle.opacity, 0.99f, "the camera shows through the picture");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("check")));
                yield return Frames(3);
                Assert.AreEqual(SeeThroughRule.Mode.Button, Media.State.Page.SeeThrough.Mode);
                Assert.IsTrue(Media.State.Page.SeeThrough.Selected, "See through stays on");
            }
        }

        [UnityTest]
        public IEnumerator Full_ShowsItsCommands_HidesThem_AndATouchBringsThemBack()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_procession", false);
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                yield return Frames(3);
                Assert.IsTrue(Page.ClassListContains(TsItemPage.Block + "--full"));
                Assert.IsFalse(Page.ClassListContains(TsItemPage.Block + "--bare"), "the commands show first");
                var whole = Page.Q("md-item-page").worldBound;
                var piece = Page.Q("md-picture").worldBound;
                Assert.AreEqual(whole.yMin, piece.yMin, 1f, "the picture runs under the head (md-23)");
                Assert.AreEqual(whole.yMax, piece.yMax, 1f, "and fills the page to its foot");
                float wait = Media.Settings.item.full_controls_s > 0f ? Media.Settings.item.full_controls_s : MediaKitDefaults.FullControlsS;
                yield return new WaitForSecondsRealtime(wait + 0.4f);
                Assert.IsTrue(Page.ClassListContains(TsItemPage.Block + "--bare"), "then only \u2303 stays");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q("stage")));
                yield return Frames(3);
                Assert.IsFalse(Page.ClassListContains(TsItemPage.Block + "--bare"), "a touch brings them back");
            }
        }

        [UnityTest]
        public IEnumerator Full_ThePointsStayInTheView_AndATapOnOneChoosesIt()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_procession", false);
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                yield return Frames(6);
                var view = Page.Q("stage").worldBound;
                foreach (var name in new[] { "point-1", "point-2" })
                {
                    var marker = Page.Q<TsPointMarker>(name);
                    Assert.AreEqual(DisplayStyle.Flex, marker.resolvedStyle.display, name + " shows in Full");
                    var whole = marker.worldBound;
                    Assert.IsTrue(whole.xMin >= view.xMin - 0.5f && whole.yMin >= view.yMin - 0.5f && whole.xMax <= view.xMax + 0.5f && whole.yMax <= view.yMax + 0.5f, name + " whole inside the shown picture, its target too (" + marker.worldBound + " in " + view + ")");
                }
                Assert.IsTrue(TsSurface.Worn(Page.Q<TsCommandRows>("commands")), "Full's commands wear their own glass capsule");
                Assert.IsFalse(TsSurface.Worn(Page.Q<TsCommandRows>("commands").ItemFloor), "the capsule is the one glass: its tier paints nothing");
                Assert.AreNotEqual("", Page.Q<TsText>("ts-topbar-spare").Words, "no path: the bar's line is the kind and date");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsPointMarker>("point-2")));
                yield return Frames(3);
                Assert.AreEqual("d:d2", Media.State.Page.Point, "a point is tappable in Full");
                Assert.IsTrue(Page.Q<TsPointMarker>("point-2").Chosen);
                Assert.IsTrue(Page.ClassListContains(TsItemPage.Block + "--full"), "and Full stays");
            }
        }

        [UnityTest]
        public IEnumerator TheMediaMini_XStopsTheSound_AndRemovesTheMini()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                _withAudio = true;
                for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
                SelectionEventBus.Select(Place);
                yield return CardTestInput.UntilSettled(Card.Sheet);
                yield return Open("m_voice", false);
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q("key-play")));
                for (int i = 0; i < 300 && !(Card.Audio.State == CardAudioState.Playing && Card.Audio.Position > 0.05f); i++) yield return null;
                Assert.AreEqual(CardAudioState.Playing, Card.Audio.State, "the item plays through the card's owner");
                Media.Close();
                AppScreens.Router?.ClosePath();
                SelectionEventBus.Clear();
                yield return Frames(10);
                Assert.IsTrue(Card.Mini.Shown, "the sound plays on in the Mini");
                var mini = Card.Mini.Mini;
                yield return CardTestInput.Tap(mini.panel, Middle(mini.CloseButton));
                yield return Frames(8);
                Assert.AreEqual(CardAudioState.Idle, Card.Audio.State, "X stops the sound");
                Assert.IsFalse(Card.Mini.Shown, "and the Mini goes away");
            }
        }

        [UnityTest]
        public IEnumerator ASwipeOnTheItemBar_OpensTheNextItem_AndBackGoesOnePageBack()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Open("m_procession", true);
                var bar = Page.Q<TsItemBar>("item-bar");
                yield return CardTestInput.TouchDrag(Page.panel, Middle(bar.Strip), new Vector2(-120f, 0f));
                yield return Frames(4);
                Assert.AreEqual("m_square", Media.State.Item, "the next item");
                Assert.AreEqual(1, Page.Q<TsItemBar>("item-bar").Current, "the bar rings it");
                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q("ts-topbar-back")));
                yield return Frames(4);
                yield return CardTestInput.EffectsDone();
                Assert.AreEqual(MediaDepthRule.Gallery, Media.Levels.LastOrDefault(), "\u2039 went one page back: the gallery's level");
                Assert.AreEqual(DisplayStyle.None, Page.resolvedStyle.display, "the gallery is not this page's (U-MD4b)");
            }
        }

        private static string Look(string style, string mode)
        {
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private IEnumerator FollowTheMissingLink()
        {
            yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsPointMarker>("point-2")));
            yield return CardTestInput.EffectsDone();
            var link = Page.Q<TsPictureLink>("link");
            link.GetFirstAncestorOfType<ScrollView>().ScrollTo(link);
            yield return Frames(2);
            yield return CardTestInput.Tap(Page.panel, Middle(link));
            yield return Frames(4);
        }

        [UnityTest]
        public IEnumerator ComingSoon_NamesTheLinksPoint_NeverAnId_AndItsCtaLandsOnTheGalleryInTheCard()
        {
            var poi = Session.Config.pois.First(p => p.id == Place);
            var shortName = poi.short_name;
            try
            {
                foreach (bool named in new[] { false, true })
                {
                    poi.short_name = named ? new List<ScopeCell> { new ScopeCell("en", "palace") } : new List<ScopeCell>();
                    yield return Open("m_procession", true, inCard: true);
                    yield return FollowTheMissingLink();
                    var page = MediaPageMount.Current.Page;
                    Assert.IsNotNull(page.Panel.Soon, "the missing target opens Coming soon");
                    string head = page.View.Bar.Title.text, title = page.Panel.Soon.Title.Words;
                    foreach (var id in Records().Select(r => r.id).Append("m_palace_3d"))
                    {
                        StringAssert.DoesNotContain(id, head, "the head never names a record id");
                        StringAssert.DoesNotContain(id, title, "the title never names a record id");
                    }
                    Assert.AreEqual("The Torreão", head, "the head = the name of the point whose link led here");
                    Assert.AreEqual(string.Format(AppWords.Get("md_soon_title"), "The Torreão"), title);
                    StringAssert.EndsWith("The royal procession · 2", page.Panel.Soon.Q<TsText>("soon-from-name").Words, "the link came from point 2 of the picture");
                    Assert.IsNotNull(page.Panel.Soon.Q("soon-from").Q<TsIcon>(), "its line opens on the info glyph");
                    var cta = page.Panel.Soon.Q<TsButton>("see-all");
                    int count = Media.Set.Items.Count;
                    Assert.Greater(count, 0, "the place's set has items");
                    Assert.AreEqual(named ? string.Format(AppWords.Get("md_soon_see_short"), "palace", count) : string.Format(AppWords.Get("md_soon_see_all"), count),
                        cta.Words, named ? "with a short name the CTA says it (MD-605)" : "without one: See all n");
                    yield return CardTestInput.Tap(Page.panel, Middle(cta));
                    yield return Frames(6);
                    Assert.IsTrue(Media.IsOpen && Media.Levels.Count == 1 && Media.Levels[0] == MediaDepthRule.Gallery, "the CTA lands on the place's gallery");
                    Assert.IsNotNull(MediaGalleryMount.Current?.Page, "the gallery sits in the card (MD-677)");
                    Assert.IsTrue(Card.Sheet.PageShown && MediaGalleryMount.Current.Page.Root.worldBound.height > 0f, "...and shows there, the card up");
                    Assert.IsTrue(Page == null || Page.resolvedStyle.display == DisplayStyle.None, "the item page is gone");
                    Media.Close();
                    AppScreens.Router.ClosePath();
                    yield return Frames(2);
                }
            }
            finally { poi.short_name = shortName; }
        }

        private IEnumerator Print(string id)
        {
            yield return Frames(4);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { string png = TestEvidence.PathFor(_folder, id + _suffix + ".png"); File.WriteAllBytes(png, tex.EncodeToPNG()); SurfaceCensus.Evidence(png); }
            finally { Object.Destroy(tex); }
        }

        private IEnumerator Screens7()
        {
            yield return Open("m_procession", true);
            yield return Print("md-09");
            yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsTopBar>().Path));
            yield return Frames(4);
            yield return Print("md-19");
            Page.panel.visualTree.Query<PathListView>().ForEach(l => l.Close());
            yield return Frames(4);
            Media.Close();
            AppScreens.Router.ClosePath();
            yield return Open("m_procession", false);
            yield return Print("md-12");
            yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsPointMarker>("point-2")));
            yield return Print("md-16");
            Media.Close();
            AppScreens.Router.ClosePath();
            yield return Open("m_procession", true, inCard: true);
            yield return FollowTheMissingLink();
            yield return Print("md-17");
            yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsButton>("see-all")));
            yield return Frames(6);
            yield return Print("md-17-cta");
            Media.Close();
            AppScreens.Router.ClosePath();
            yield return Open("m_procession", false);
            yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
            yield return Print("md-23");
            Media.Close();
            yield return Open("m_palace_then", true);
            yield return Print("md-07");
            Media.Close();
            AppScreens.Router.ClosePath();
            yield return Open("m_tower", false);
            yield return Print("md-12-tall");
            Media.Close();
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_B1Options()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        foreach (string item in new[] { "m_procession", "m_square" })
                            foreach (string option in MediaB1Options.Blocks)
                            {
                                yield return Open(item, false);
                                yield return CardTestInput.Settle(0.6f);
                                yield return MediaB1Options.Block(MediaPageMount.Current.Page, option);
                                yield return MediaB1Options.Shot("a_" + (item == "m_square" ? "video" : "photo") + "_" + option, pair);
                                Media.Close();
                                AppScreens.Router.ClosePath();
                            }
                        yield return Open("m_procession", false);
                        yield return CardTestInput.Settle(0.6f);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsPointMarker>("point-2")));
                        yield return CardTestInput.Settle(0.4f);
                        var page = MediaPageMount.Current.Page;
                        yield return MediaB1Options.Block(page, "a1_proposal");
                        foreach (string effect in MediaB1Options.Effects)
                        {
                            MediaB1Options.PhotoEffect(page.Picture, page.Record.regions[1].rect, effect);
                            yield return MediaB1Options.Shot("b_photo_" + effect, pair);
                        }
                        MediaB1Options.Palette = "family";
                        MediaB1Options.PhotoEffect(page.Picture, page.Record.regions[1].rect, "frame");
                        yield return MediaB1Options.Shot("b_photo_frame_family", pair);
                        MediaB1Options.Palette = "strong";
                        Media.Close();
                        AppScreens.Router.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_B1Palette()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_procession", false);
                        yield return CardTestInput.Settle(0.6f);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsPointMarker>("point-2")));
                        yield return CardTestInput.Settle(0.4f);
                        var page = MediaPageMount.Current.Page;
                        yield return MediaB1Options.Block(page, "a1_proposal");
                        MediaB1Options.Palette8(page);
                        yield return CardTestInput.Settle(0.3f);
                        yield return MediaB1Options.Shot("c_palette", pair);
                        Media.Close();
                        AppScreens.Router.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMediaInterior([Values("final")] string run)
        {
            MediaPagePrints.Over = MediaPagePrints.Interior;
            try
            {
                yield return Prints_PropMedia(run);
                yield return Prints_PropMediaWall(run);
            }
            finally { MediaPagePrints.Over = ""; }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMedia([Values("final")] string run)
        {
            var found = new System.Collections.Generic.List<string>();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                _with3D = true;
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_procession", true);
                        yield return CardTestInput.Settle(0.6f);
                        yield return MediaPagePrints.Shot(run, "s06_item", pair, "normal");
                        MediaPagePrints.Fit(Page, "s06_item", pair, found);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsPointMarker>("point-2")));
                        yield return CardTestInput.Settle(0.4f);
                        yield return MediaPagePrints.Shot(run, "s13_points", pair, "normal");
                        MediaPagePrints.Fit(Page, "s13_points", pair, found);
                        var link = Page.Q<TsPictureLink>("link");
                        link.GetFirstAncestorOfType<ScrollView>().ScrollTo(link);
                        yield return CardTestInput.Settle(0.2f);
                        yield return MediaPagePrints.Shot(run, "s13_link", pair, "normal");
                        Media.Close();
                        SelectionEventBus.Clear();
                        AppScreens.Router.ClosePath();
                        yield return Open("m_procession", false);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                        yield return CardTestInput.Settle(0.6f);
                        yield return MediaPagePrints.Shot(run, "s15_full", pair, "normal");
                        MediaPagePrints.Fit(Page, "s15_full", pair, found);
                        Media.Close();
                        yield return Open("m_palace_then", true);
                        yield return CardTestInput.Settle(0.6f);
                        yield return MediaPagePrints.Shot(run, "s11_then_now", pair, "normal");
                        MediaPagePrints.Fit(Page, "s11_then_now", pair, found);
                        Media.Close();
                        AppScreens.Router.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { _with3D = false; MediaPagePrints.Leave(Session); }
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMediaWall([Values("final")] string run)
        {
            var found = new System.Collections.Generic.List<string>();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_procession", false);
                        yield return CardTestInput.Settle(0.6f);
                        var item = MediaPageMount.Current.Page;
                        var picture = item.Plate.Query<VisualElement>().Where(e => e.resolvedStyle.backgroundImage.texture != null).First()?.resolvedStyle.backgroundImage.texture;

                        UiEffects.Play(item.Plate.Q(className: TsItemPage.Block + "__stage") ?? item.Plate, EffectRoles.Celebrate);
                        yield return new WaitForSecondsRealtime(0.45f);
                        yield return MediaPagePrints.Shot(run, "s16_lay", pair, "normal");
                        yield return new WaitForSecondsRealtime(1.2f);

                        var edge = new EdgeIndicatorView { name = "g3-edge", pickingMode = PickingMode.Ignore };
                        edge.style.position = Position.Absolute;
                        edge.style.left = edge.style.top = edge.style.right = edge.style.bottom = 0f;
                        Page.Add(edge);
                        edge.Hold(picture, item.Record.name + " \u00b7 1662");
                        var notice = new TsNotice(AppWords.Get("main_hint"), "toast") { name = "g3-notice" };
                        notice.style.position = Position.Absolute;
                        notice.style.left = notice.style.right = 16f;
                        notice.style.top = item.Plate.worldBound.yMin + 12f;
                        Page.Add(notice);
                        yield return null;
                        var spot = new Vector2(Page.layout.width, Page.layout.height * 0.3f);
                        edge.Show(EdgeSide.Right, spot, 1f, 0f, true, 1f);
                        yield return null;
                        edge.Show(EdgeSide.Right, spot, 1f, 0f, true, 1f);
                        yield return CardTestInput.Settle(0.4f);
                        yield return MediaPagePrints.Shot(run, "s17_lost", pair, "normal");
                        MediaPagePrints.Fit(Page, "s17_lost", pair, found);
                        edge.RemoveFromHierarchy();
                        notice.RemoveFromHierarchy();

                        var link = new TsPictureLink(picture as Texture2D, "", AppWords.Get("md_slot_on_the_wall")) { name = "g3-link" };
                        link.style.alignSelf = Align.FlexStart;
                        item.Panel.Scroll.Insert(1, link);
                        var read = TsReadAlong.On(item.Panel.FirstLine);
                        yield return CardTestInput.Settle(0.3f);
                        read?.Pose(3);
                        yield return CardTestInput.Settle(0.3f);
                        yield return MediaPagePrints.Shot(run, "s20_link", pair, "normal");
                        MediaPagePrints.Fit(Page, "s20_link", pair, found);
                        link.RemoveFromHierarchy();

                        var frame = new TsShowFrame { name = "g3-frame", pickingMode = PickingMode.Ignore };
                        frame.style.position = Position.Absolute;
                        frame.style.left = frame.style.top = frame.style.right = frame.style.bottom = 0f;
                        Page.Add(frame);
                        var mini = new TileStories.Guide.GuidePanelView(TileStories.Guide.GuidePanelPlace.Floating) { name = "g3-guide-mini" };
                        mini.Show(new TileStories.Guide.GuidePanelState { Collapsed = true, Field = false, Saying = "Here: the procession crosses the square." });
                        item.ItemBar.Bar.style.display = DisplayStyle.None;
                        Page.Add(mini);
                        mini.style.position = Position.Absolute;
                        mini.style.left = mini.style.right = mini.style.bottom = 8f;
                        yield return null;
                        var plate = item.Plate.worldBound;
                        frame.SetRect(new Rect(plate.x - Page.worldBound.x, plate.y - Page.worldBound.y, plate.width, plate.height * 0.55f));
                        yield return CardTestInput.Settle(0.4f);
                        yield return MediaPagePrints.Shot(run, "s21_guide", pair, "normal");
                        MediaPagePrints.Fit(Page, "s21_guide", pair, found);
                        frame.RemoveFromHierarchy();
                        mini.RemoveFromHierarchy();

                        Media.Close();
                        AppScreens.Router.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_PropMediaG4([Values("final")] string run)
        {
            var found = new System.Collections.Generic.List<string>();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                try
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        yield return Open("m_procession", true, inCard: true);
                        yield return FollowTheMissingLink();
                        yield return CardTestInput.Settle(0.6f);
                        Assert.IsNotNull(MediaPageMount.Current.Page.Panel.Soon, pair + ": the missing target opens Coming soon");
                        yield return MediaPagePrints.Shot(run, "s23_soon", pair, "normal");
                        MediaPagePrints.Fit(Page, "s23_soon", pair, found);
                        Media.Close();
                        AppScreens.Router.ClosePath();
                        SelectionEventBus.Clear();
                        yield return CardTestInput.Settle(0.4f);
                    }
                }
                finally { MediaPagePrints.Leave(Session); }
            }
            Assert.IsEmpty(found, string.Join("\n", found));
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_S15Full([Values("final")] string run)
        {
            _folder = "rounds/U-KIT-FIX-E/prints";
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        _suffix = "_" + pair;
                        yield return Open("m_procession", false);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                        yield return Frames(6);
                        yield return Print("full_shown");
                        float wait = Media.Settings.item.full_controls_s > 0f ? Media.Settings.item.full_controls_s : MediaKitDefaults.FullControlsS;
                        yield return new WaitForSecondsRealtime(wait + 0.6f);
                        yield return Print("full_hidden");
                        Media.Close();
                        AppScreens.Router?.ClosePath();
                        yield return Open("m_procession", false);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("see-through")));
                        yield return Frames(6);
                        yield return Print("see_through");
                        Media.Close();
                        AppScreens.Router?.ClosePath();
                        yield return Frames(2);
                    }
                }
            }
            finally
            {
                _suffix = "";
                _folder = Folder;
                MediaPagePrints.Leave(Session);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_ItemSkeleton([Values("final")] string run)
        {
            _folder = "rounds/U-KIT-ITEM/prints";
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    foreach (string pair in MediaPagePrints.Pairs)
                    {
                        MediaPagePrints.Look(pair);
                        yield return MediaPagePrints.Wall(Session, "normal");
                        _suffix = "_" + pair;
                        _with3D = true;
                        yield return Open("m_procession", false);
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("md_rest");
                        var item = MediaPageMount.Current.Page.Item;
                        float clock = 10f;
                        var drag = item.Panel.Motion.Drag;
                        drag.Clock = () => clock;
                        drag.Begin(500f);
                        for (int i = 1; i <= 4; i++) { clock += 0.5f; drag.To(500f - 30f * i); }
                        drag.End();
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("md_dragged");
                        item.HidePanel();
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("md_hidden");
                        item.ShowPanel();
                        yield return CardTestInput.Settle(0.6f);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                        yield return Frames(6);
                        yield return Print("md_full_shown");
                        float wait = Media.Settings.item.full_controls_s > 0f ? Media.Settings.item.full_controls_s : MediaKitDefaults.FullControlsS;
                        yield return new WaitForSecondsRealtime(wait + 0.6f);
                        yield return Print("md_full_after");
                        item.LeaveFull();
                        yield return CardTestInput.Settle(0.6f);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsPointMarker>("point-2")));
                        yield return CardTestInput.Settle(0.6f);
                        yield return Print("md_point");
                        Media.Close();
                        AppScreens.Router?.ClosePath();
                        yield return Frames(2);
                        yield return Open("m_procession", true);
                        yield return CardTestInput.Settle(0.6f);
                        yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                        yield return Frames(6);
                        yield return Print("md_full_path");
                        Media.Close();
                        SelectionEventBus.Clear();
                        AppScreens.Router?.ClosePath();
                        _with3D = false;
                        yield return Frames(2);
                    }
                }
            }
            finally
            {
                _with3D = false;
                _suffix = "";
                _folder = Folder;
                MediaPagePrints.Leave(Session);
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Screens_Phone([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            string look = Look(parts[0], parts[1]);
            _suffix = look == "premium_light" ? "" : "_" + look;
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                yield return Screens7();
            }
            _suffix = "";
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_IconClients([Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair,
            [Values("colour", "line", "labels")] string icons)
        {
            var parts = pair.Split('_');
            if (icons == "labels" && pair != "playful_light") Assert.Ignore("labels on: one look");
            Look(parts[0], parts[1]);
            AppDesignHost.ApplyIcons(new AppIconsSettings
            {
                color = new List<ScopeCell> { new ScopeCell("theme:" + parts[0], icons == "line" ? AppIconsSettings.Line : AppIconsSettings.Colour) },
                show_labels = icons == "labels",
            });
            _folder = "U-ICONS-2";
            _suffix = "_" + pair + "_" + icons;
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    yield return null;
                    yield return Open("m_procession", true);
                    yield return Print("md-09");
                    Media.Close();
                    AppScreens.Router.ClosePath();
                    yield return Open("m_procession", false);
                    yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                    yield return Print("md-23");
                    Media.Close();
                }
            }
            finally
            {
                AppDesignHost.ApplyIcons(null);
                _folder = Folder;
                _suffix = "";
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_Tablet()
        {
            Look("premium", "light");
            _suffix = "_tablet";
            using (new CardTestInput.FixedGameViewSize(820, 1180))
            {
                yield return null;
                yield return Open("m_procession", true);
                yield return Print("md-09");
                Media.Close();
            }
            _suffix = "";
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_A5Item([Values("before", "before2", "after", "after2", "p3a")] string run,
            [Values("premium_light", "premium_dark", "playful_light", "playful_dark")] string pair)
        {
            var parts = pair.Split('_');
            Look(parts[0], parts[1]);
            _folder = "U-CL/a5/item_" + run;
            _suffix = "_" + pair;
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    yield return null;
                    yield return Screens7();
                }
            }
            finally
            {
                _folder = Folder;
                _suffix = "";
                Look("premium", "light");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_K8Audio()
        {
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return null;
                foreach (var pair in new[] { "premium_light", "premium_dark", "playful_light", "playful_dark" })
                {
                    var parts = pair.Split('_');
                    Look(parts[0], parts[1]);
                    for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
                    var records = Records();
                    records.Add(Picture("m_k8_voice", "audio/guide_castle_en.mp3", "Guided tour of the castle", "", MediaRecordKinds.Audio));
                    Media.UseRecords(records);
                    Media.Open(Set(records), "m_k8_voice", new MediaOrigin("poi:" + Place));
                    yield return Frames(10);
                    yield return Print("k8_audio_" + pair);
                    Media.Close();
                    AppScreens.Router?.ClosePath();
                    yield return Frames(2);
                }
                Look("premium", "light");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C6Commands([Values("before", "after")] string run)
        {
            _folder = "U-CL/c6/item_" + run;
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    yield return null;
                    foreach (var pair in new[] { "premium_light", "premium_dark", "playful_light", "playful_dark" })
                    {
                        var parts = pair.Split('_');
                        Look(parts[0], parts[1]);
                        for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
                        var records = Records();
                        records.Add(Picture("m_c6_voice", "audio/guide_castle_en.mp3", "Guided tour of the castle", "", MediaRecordKinds.Audio));
                        records.Add(new MediaRecord { id = "m_c6_model", kind = MediaRecordKinds.Model, file = "default:azulejo_arch" });
                        records.Add(new MediaRecord { id = "m_c6_pano", kind = MediaRecordKinds.Panorama, file = "default:tiled_room_360" });
                        Media.UseRecords(records);
                        foreach (string id in new[] { "m_procession", "m_square", "m_c6_voice", "m_c6_model", "m_c6_pano", "full" })
                        {
                            Media.Open(Set(records), id == "full" ? "m_procession" : id, new MediaOrigin("poi:" + Place));
                            yield return Frames(20);
                            Assert.IsNotNull(Page.Q("commands"), "precondition: " + id + " shows its command rows");
                            if (id == "full")
                            {
                                yield return CardTestInput.Tap(Page.panel, Middle(Page.Q<TsIconButton>("slot-full")));
                                yield return Frames(6);
                            }
                            yield return Print(id + "_" + pair);
                            Media.Close();
                            AppScreens.Router?.ClosePath();
                            yield return Frames(2);
                        }
                    }
                }
            }
            finally
            {
                _folder = Folder;
                Look("premium", "light");
            }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_C4Stage([Values("before", "after")] string run)
        {
            _folder = "U-CL/c4/stage_" + run;
            try
            {
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    yield return null;
                    foreach (var pair in new[] { "premium_light", "premium_dark", "playful_light", "playful_dark" })
                    {
                        var parts = pair.Split('_');
                        Look(parts[0], parts[1]);
                        for (int i = 0; i < 120 && (Session.Config == null || Screens == null); i++) yield return null;
                        var records = Records();
                        records.Add(new MediaRecord { id = "m_c4_model", kind = MediaRecordKinds.Model, file = "default:azulejo_arch" });
                        records.Add(new MediaRecord { id = "m_c4_pano", kind = MediaRecordKinds.Panorama, file = "default:tiled_room_360" });
                        Media.UseRecords(records);
                        foreach (string id in new[] { "m_c4_model", "m_c4_pano" })
                        {
                            Media.Open(Set(records), id, new MediaOrigin("poi:" + Place));
                            yield return Frames(20);
                            Assert.AreEqual("stage", Page.Q<TsPanel>("plate")?.Kind, "precondition: " + id + " stands on the stage plate");
                            yield return Print(id + "_" + pair);
                            Media.Close();
                            AppScreens.Router?.ClosePath();
                            yield return Frames(2);
                        }
                    }
                }
            }
            finally
            {
                _folder = Folder;
                Look("premium", "light");
            }
        }
    }
}
