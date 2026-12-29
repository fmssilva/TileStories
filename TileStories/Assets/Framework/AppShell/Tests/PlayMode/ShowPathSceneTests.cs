// The hand shows the way on the real scene: taps, scrolls, opens.
// The card starts in another section than the story's picture (About), so the way has its bar tap.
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
using TileStories.DevTools;
using TileStories.Guide;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class ShowPathSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Story = "block_19", Text = "block_21";
        private const string Says = "Here: the tower by the river.";
        private static AppRouter Router => AppScreens.Router;
        private PoiCardSheetView Sheet => Card.Sheet;
        private GuideTourHost _tour;
        private GuideShowDirector Director => _tour.Shows;

        [UnityTearDown]
        public IEnumerator BackOnTheWall()
        {
            Director?.Stop();
            _tour?.Voice?.Stop();
            _tour?.Threads.Clear();
            if (Session?.Config?.guide != null) Session.Config.guide.focus = new FocusSettings();
            MediaSettings.PlaceChoice = PagePlace.Screen;
            if (_addedItem != null) Session?.Config?.pois?.FirstOrDefault(p => p.id == Painting)?.media?.items?.Remove(_addedItem);
            _addedItem = null;
            CardHost.Of(Session)?.UseMedia(null);
            ThemeController.SetMotion(MotionLevel.Follow, false);
            if (Router != null)
            {
                foreach (var o in Router.State.Overlays.ToList()) Router.Close(o);
                if (Router.View != RouterRule.Main) Router.Go(RouterRule.Main, RouterRule.Closed, true);
            }
            SelectionEventBus.Clear();
            Look("premium", "light");
            yield return Frames(3);
            yield return CardTestInput.EffectsDone();
        }

        private static IEnumerator Frames(int n = 3)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator OpenAtTheTop()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            _tour = GuideTourHost.Of(Session);
            _tour.UseOutput(new ManualAudioOutput());
            _tour.Voice.Secrets = () => new MemorySecretStore();
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            Sheet.Stack.Scroll.scrollOffset = Vector2.zero;
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.IsTrue(Sheet.IsOpen && Card.ShownPoiId == Painting, "precondition: the painting's card");
        }

        private string _from;

        private IEnumerator OpenInAnotherSection()
        {
            yield return OpenAtTheTop();
            var other = Sheet.Nav.Model.BarSections.LastOrDefault(s => s.Key != SectionOf(Story) && s.Targets.Count > 0);
            Assert.IsNotNull(other, "precondition: a bar section besides the story's");
            _from = other.Targets[0];
            Sheet.Nav.JumpToBlock(_from, "", _ => 0f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
            Assert.AreEqual(other.Key, Sheet.Nav.CurrentSection?.Key, "precondition: the card stands in " + other.Key);
        }

        private string TowerPath(bool world = false, int picture = 0)
        {
            var place = Session.Config.pois.Single(p => p.id == Painting);
            var block = place.card.blocks.Single(b => b.key == Story);
            string file = _towerFile = BlockMediaRule.Images(block)[picture];
            var records = new List<MediaRecord>();
            foreach (string json in Directory.GetFiles(Path.Combine(Application.dataPath, "Apps/LivingRoom/Data/media"), "*.json"))
            {
                var real = JsonUtility.FromJson<MediaRecord>(File.ReadAllText(json));
                if (real == null) continue;
                if (real.file == file)
                {
                    _towerRecord = real.id;
                    real.regions = new List<MediaRegion> { new MediaRegion { id = "tower", rect = new[] { 0.1f, 0.2f, 0.25f, 0.4f },
                        name = new List<ScopeCell> { new ScopeCell("en", "the tower") } } };
                    real.world = world ? new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Painting } : new MediaWorld();
                }
                records.Add(real);
            }
            if (place.media?.items != null && !place.media.items.Contains(_towerRecord)) { place.media.items.Add(_towerRecord); _addedItem = _towerRecord; }
            CardHost.Of(Session).UseMedia(records);
            return "poi:" + Painting + "/b:" + Story + "/m:" + picture + "/d:tower";
        }

        private string _towerRecord, _addedItem;
        private string _towerFile;

        private string PicturesSeen()
        {
            var slot = Sheet.Stack.SlotOfBlock(Story);
            return slot == null ? "no slot" : string.Join(" | ", CardImage.FramesIn(slot).Select(f => string.Join(".", f.GetClasses().Take(3)) + ":" + (f.Q(className: "card-image__picture") ?? f).resolvedStyle.backgroundImage.texture?.name))
                + " images " + string.Join(",", BlockMediaRule.Images(Session.Config.pois.Single(p => p.id == Painting).card.blocks.Single(b => b.key == Story)));
        }

        private static bool Show(string target) =>
            AppActions.Current.Run(GuideActions.Show, new ActionContext
            {
                Host = "main", From = "the guide", Place = Painting,
                Args = new Dictionary<string, string> { [GuideActions.TargetArg] = target, [GuideActions.SaysArg] = Says },
            });

        private IEnumerator UntilEnded(float cap = 8f)
        {
            float t0 = Time.realtimeSinceStartup;
            while (Director.Playing && Time.realtimeSinceStartup - t0 < cap) yield return null;
            Assert.IsFalse(Director.Playing, "the show ended within " + cap + " s: " + string.Join(" | ", Director.Log));
            yield return CardTestInput.EffectsDone();
            yield return Frames(4);
        }

        private IEnumerator Until(System.Func<bool> what, string why, float cap = 4f)
        {
            float t0 = Time.realtimeSinceStartup;
            var trace = new System.Text.StringBuilder();
            while (!what() && Time.realtimeSinceStartup - t0 < cap)
            {
                trace.Append(Director.Index).Append(':').Append(Director.Now).Append('@').Append(Director.PhaseTime.ToString("0.00"))
                    .Append(Director.Hand != null && Director.Hand.HandShown ? "h" : "").Append(' ');
                yield return null;
            }
            if (!what()) Debug.Log("[U-DC17] trace " + why + ": " + trace);
            Assert.IsTrue(what(), why + " (" + string.Join(" | ", Director.Log) + ")");
        }

        private bool InView(string block)
        {
            var slot = Sheet.Stack.SlotOfBlock(block);
            var view = Sheet.Stack.Scroll.contentViewport.worldBound;
            return slot != null && slot.worldBound.yMin < view.yMax && slot.worldBound.yMax > view.yMin;
        }

        private string SectionOf(string block) => Sheet.Nav.Model.Sections.First(s => s.Targets.Contains(block)).Key;

        [UnityTest]
        public IEnumerator TheHand_TapsTheBarItem_TheStackScrolls_ThePageOpens_ThenTheDetailIsLitOnIt()
        {
            yield return OpenInAnotherSection();
            Assert.IsTrue(Show(TowerPath()), "the show runs");
            Assert.IsTrue(Director.Playing, "the hand plays the way");
            CollectionAssert.AreEqual(new[] { ReachKind.BarItem, ReachKind.Scroll, ReachKind.Link }, Director.Steps.Select(s => s.Reach).ToArray(),
                "bar -> scroll -> link: 3 steps, all shown");
            yield return Until(() => Director.Hand != null && Director.Hand.HandShown, "the hand comes in");
            Assert.AreEqual(GuideShowDirector.Phase.Glide, Director.Now, "it glides to the bar item first");
            yield return Until(() => Sheet.Nav.CurrentSection?.Key == SectionOf(Story), "the bar's tap changed the section");
            yield return UntilEnded();
            CollectionAssert.AreEqual(new[] { "tap BarItem " + SectionOf(Story), "Scroll " + Story, "tap Link 0", "show" }, Director.Log);
            var media = MediaService.Of(Session);
            Assert.IsTrue(media.IsOpen && media.Levels.Last() == MediaDepthRule.Item, "Media's item page opened from the picture's preview");
            Assert.IsTrue(media.Set.Items.Any(r => r.id == media.State.Item || r.file == media.State.Item), "the item is a record of the painting's media set: " + media.State.Item);
            Assert.AreEqual(_towerRecord, media.State.Item, "the story's cover opens its own record, not the place's hero (U-MD11): " + PicturesSeen());
            Assert.IsTrue(MediaPageMount.Current.View.IsOpen, "the item page is up");
            Assert.AreEqual(PagePlace.Screen, MediaPageMount.Current.View.Place, "in the visitor's chosen place: Screen");
            Assert.IsFalse(Sheet.Takeover.IsOpen, "not the Card's own page");
            Assert.IsFalse(Director.Hand.HandShown || Director.Hand.PillShown, "the hand and the pill are gone");
        }

        [UnityTest]
        public IEnumerator TheGuidesLink_ToAPictureWithAWorldCell_OpensItsItemPage_OnTheWall_ByTheVisitorsChoice()
        {
            for (int i = 0; i < 120 && Session.Config == null; i++) yield return null;
            MediaSettings.PlaceChoice = PagePlace.World;
            string path = TowerPath(true);
            for (int i = 0; i < 4 && MediaService.Of(Session).IsOpen; i++) MediaService.Of(Session).Close();
            OnTheWall();
            SelectionEventBus.Clear();
            yield return CardTestInput.UntilSettled(Sheet);
            yield return OpenAtTheTop();
            Assert.IsTrue(Show(path), "the show runs");
            yield return UntilEnded();
            var media = MediaService.Of(Session);
            Assert.IsTrue(media.IsOpen && media.Levels.Last() == MediaDepthRule.Item, "Media's item page opened from the picture's preview: open " + media.IsOpen + " levels " + string.Join(",", media.Levels) + " log " + string.Join(" / ", Director.Log) + " " + PicturesSeen());
            var page = MediaPageMount.Current.Page.Item;
            Assert.AreEqual(Path.GetFileNameWithoutExtension(_towerFile), Path.GetFileNameWithoutExtension(media.Set.Items.FirstOrDefault(r => r.id == media.State.Item)?.file ?? media.State.Item),
                "the story's cover opens its own record on the wall too (U-MD11), not the place's hero");
            Assert.AreEqual(PagePlace.World, MediaPageMount.Current.View.Place, "in the visitor's chosen place: the wall (U-MD10); item " + page.ItemId);
            Assert.AreEqual(PagePlace.World, page.Place, "the skeleton put it in the world");
            Assert.IsNotNull(WorldLayer.Of(Session).PieceOf(page.ItemId), "its item laid by the container");
            for (int i = 0; i < 4 && media.IsOpen; i++) media.Close();
            yield return Frames(30);
        }

        private void OnTheWall()
        {
            var media = MediaService.Of(Session);
            var records = media.Records.Where(r => r != null && !string.IsNullOrEmpty(r.id)).ToList();
            foreach (string json in Directory.GetFiles(Path.Combine(Application.dataPath, "Apps/LivingRoom/Data/media"), "*.json"))
            {
                var real = JsonUtility.FromJson<MediaRecord>(File.ReadAllText(json));
                if (real != null && !records.Any(r => r.id == real.id)) records.Add(real);
            }
            var files = MediaService.FilesOf(Session.Config.pois.Single(p => p.id == Painting), Session.Config.card_settings).Where(f => f.Kind == MediaRecordKinds.Picture).Select(f => f.File).ToList();
            records = records.Select(r => JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(r))).ToList();
            foreach (var r in records)
                if (files.Contains(r.file)) r.world = new MediaWorld { verb = MediaWorldVerbs.Fit, w = WorldMediaRule.SpotPrefix + Painting };
            CardHost.Of(Session).UseMedia(records);
        }

        [UnityTest]
        public IEnumerator TheScroll_TakesItsTimeByDistance_WithThePill_ThatTakesNoTap()
        {
            yield return OpenAtTheTop();
            string section = SectionOf(Text);
            Sheet.Nav.JumpToBlock(Sheet.Nav.Model.Sections.First(s => s.Key == section).Targets[0], "");
            yield return CardTestInput.UntilStill(Sheet);
            yield return Frames(4);
            float from = Sheet.Stack.Scroll.scrollOffset.y;
            Assert.IsTrue(Show("poi:" + Painting + "/b:" + Text));
            yield return Until(() => Director.Hand != null && Director.Hand.PillShown, "the pill shows while the page moves");
            Assert.AreEqual(PickingMode.Ignore, Director.Hand.pickingMode, "the pill and the hand never take a tap");
            float t0 = Time.realtimeSinceStartup;
            yield return Until(() => !Director.Hand.PillShown, "the pill goes when it lands");
            float took = Time.realtimeSinceStartup - t0, d = Mathf.Abs(Sheet.Stack.Scroll.scrollOffset.y - from);
            yield return UntilEnded();
            Debug.Log("[U-DC17] scroll " + d.ToString("0") + " pt took " + took.ToString("0.00") + " s (rule " + DemoHandRule.ScrollSeconds(d).ToString("0.00") + " s)");
            if (d > 20f) Assert.AreEqual(DemoHandRule.ScrollSeconds(d), took, 0.35f, "clamp(450 + 0.75 d, 500, 1200) ms, + its landing");
            Assert.IsTrue(InView(Text), "the block in view");
            Assert.AreSame(Sheet.Stack.SlotOfBlock(Text), Card.ShowMark.On, "and lit");
        }

        [UnityTest]
        public IEnumerator AVisitorsRealTap_MidWay_JumpsToTheEnd()
        {
            yield return OpenInAnotherSection();
            Assert.IsTrue(Show("poi:" + Painting + "/b:" + Story + "/m:0/@0.3,0.3,0.06,0.06"));
            yield return Until(() => Director.Now == GuideShowDirector.Phase.Glide, "the hand on its way");
            var here = Sheet.Stack.SlotOfBlock(_from);
            yield return CardTestInput.Tap(here.panel, new Vector2(here.worldBound.center.x, Mathf.Max(here.worldBound.yMin, Sheet.Stack.Scroll.contentViewport.worldBound.yMin) + 12f));
            yield return Frames(2);
            Assert.IsFalse(Director.Playing, "the visitor's hand wins: " + string.Join(" | ", Director.Log));
            Assert.Contains("skip", Director.Log);
            Assert.IsFalse(Director.Hand.HandShown, "the hand gone");
            for (int i = 0; i < 240 && Card.ShowMark.On == null; i++) yield return null;
            Assert.IsNotNull(Card.ShowMark.Frame, "the target shown at once: the corners on the story's picture (DC-245)");
            Assert.IsFalse(MediaService.Of(Session).IsOpen, "an @area opens no page");
            yield return CardTestInput.UntilStill(Sheet);
            Assert.IsTrue(InView(Story), "the card at the target");
        }

        [UnityTest]
        public IEnumerator TheHandOff_TakesTheSameSteps_WithNoHand()
        {
            yield return OpenInAnotherSection();
            Session.Config.guide.focus.hand = false;
            Assert.IsTrue(Show("poi:" + Painting + "/b:" + Story));
            bool seen = false;
            while (Director.Playing) { seen |= Director.Hand != null && (Director.Hand.HandShown || Director.Hand.RippleShown); yield return null; }
            Assert.IsFalse(seen, "7.2 The hand shows the way Off: no hand, no ring");
            CollectionAssert.AreEqual(new[] { "tap BarItem " + SectionOf(Story), "Scroll " + Story, "show" }, Director.Log, "the same steps");
            yield return CardTestInput.UntilStill(Sheet);
            Assert.IsTrue(InView(Story));
        }

        [UnityTest]
        public IEnumerator ReduceMotion_NoGlideNoTrail_TheRingAndTheTap()
        {
            yield return OpenInAnotherSection();
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            Assert.IsTrue(Show("poi:" + Painting + "/b:" + Story));
            bool hand = false, ring = false;
            while (Director.Playing) { hand |= Director.Hand != null && Director.Hand.HandShown; ring |= Director.Hand != null && Director.Hand.RippleShown; yield return null; }
            Assert.IsFalse(hand, "no hand gliding");
            Assert.IsTrue(ring, "the ring on the tap");
            Assert.AreEqual("show", Director.Log.Last());
        }

        [UnityTest]
        public IEnumerator ALongWay_TheFirst_AFadeWithThePath_TheLast_InAbout3s()
        {
            yield return OpenAtTheTop();
            string tower = TowerPath();
            SelectionEventBus.Clear();
            yield return CardTestInput.EffectsDone();
            yield return Frames(6);
            float t0 = Time.realtimeSinceStartup;
            Assert.IsTrue(Show(tower), "from the wall, the card closed");
            Assert.AreEqual(3, Director.Steps.Count, "sheet stop, fade, link");
            Assert.AreEqual(ShowPathRule.StepKind.Fade, Director.Steps[1].Kind);
            StringAssert.Contains("›", Director.Steps[1].Label, "the path's label");
            yield return Until(() => Director.Hand != null && Director.Hand.Label.resolvedStyle.opacity > 0.5f, "the label over the veil", 6f);
            yield return UntilEnded();
            float took = Time.realtimeSinceStartup - t0;
            Debug.Log("[U-DC17] long way took " + took.ToString("0.00") + " s: " + string.Join(" | ", Director.Log));
            Assert.LessOrEqual(took, ShowPathRule.LongWayMaxS + 1.2f, "about 3 s (+ the card's own rise)");
            var media = MediaService.Of(Session);
            Assert.IsTrue(media.IsOpen && media.Levels.Last() == MediaDepthRule.Item, "the detail opens Media's item page (DC-245), not the card's full view");
            Assert.IsFalse(Sheet.Takeover.IsOpen);
            Assert.AreEqual(_towerRecord, media.State.Item, "the story's cover opens its own record's item page");
            Assert.AreEqual("d:tower", media.State.Page.Point, "the item page's gold frame on the detail");
            for (int i = 0; i < 4 && media.IsOpen; i++) media.Close();
        }


        private static string Look(string style, string mode)
        {
            var service = AppProfileHost.Service;
            if (service != null)
            {
                service.Set(ProfileService.Theme, style, ProfileService.SettingsSource);
                service.Set(ProfileService.Mode, mode, ProfileService.SettingsSource);
            }
            ThemeController.SetTheme(style);
            ThemeController.SetMode(mode);
            return style + "_" + mode;
        }

        private static IEnumerator Print(string name)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("Guide", "udc17_" + name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("prints: U-CARD-FULLVIEW-PAGE before/after")]
        public IEnumerator Prints_FullViewPage([Values("before", "after")] string phase)
        {
            foreach (var (style, mode) in new[] { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") })
            {
                string look = Look(style, mode);
                using (new CardTestInput.FixedGameViewSize(390, 844))
                {
                    yield return Frames(4);
                    yield return OpenAtTheTop();
                    Sheet.Nav.JumpToBlock(Story, "", _ => 0f);
                    yield return CardTestInput.UntilStill(Sheet);
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(6);
                    yield return Shot(phase, "1_card", look);
                    Sheet.OpenFullView(Story);
                    yield return CardTestInput.EffectsDone();
                    yield return new WaitForSecondsRealtime(0.6f);
                    yield return Shot(phase, "2_fullview", look);
                    if (Sheet.Takeover.IsOpen) Sheet.Takeover.Close();
                    yield return CardTestInput.EffectsDone();
                    yield return Frames(6);
                    Assert.IsTrue(Show(TowerPath()), "the show runs");
                    yield return UntilEnded();
                    yield return new WaitForSecondsRealtime(0.8f);
                    var media = MediaService.Of(Session);
                    Debug.Log("[FullViewPage] " + look + " media " + media.IsOpen + " levels " + media.Levels.Count() + ": " + string.Join(" | ", Director.Log));
                    yield return Shot(phase, "3_detail", look);
                    for (int i = 0; i < 4 && media.IsOpen; i++) media.Close();
                    if (Sheet.Takeover.IsOpen) Sheet.Takeover.Close();
                    CardHost.Of(Session).UseMedia(null);
                    SelectionEventBus.Clear();
                    yield return Frames(6);
                }
            }
        }

        private void CloseMedia()
        {
            var media = MediaService.Of(Session);
            for (int i = 0; i < 4 && media.IsOpen; i++) media.Close();
        }

        private static IEnumerator Shot(string phase, string what, string look)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor("rounds/U-CARD-FULLVIEW-PAGE/raw", phase + "_" + what + "_" + look + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }

        [UnityTest, Explicit("prints")]
        public IEnumerator Prints_TheWay_FourFrames_FourLooks_TheFade(
            [Values("premium", "playful")] string style, [Values("light", "dark")] string mode)
        {
            string look = Look(style, mode);
            foreach (var f in new (int w, int h, string name)[] { (390, 844, "phone"), (820, 1180, "tablet") })
            {
                using (new CardTestInput.FixedGameViewSize(f.w, f.h))
                {
                    yield return Frames(4);
                    string tag = "_" + f.name + "_" + look;
                    yield return OpenInAnotherSection();
                    Show(TowerPath());
                    yield return Until(() => Director.Index == 0 && Director.Now == GuideShowDirector.Phase.Glide && Director.PhaseTime > 0.5f, "arriving at the bar item");
                    yield return Print("1_bar" + tag);
                    if (style == "premium" && mode == "light")
                    {
                        yield return Until(() => Director.Index == 2 && Director.Now == GuideShowDirector.Phase.Glide && Director.PhaseTime > 0.5f, "arriving at the picture");
                        yield return Print("3_link" + tag);
                    }
                    yield return UntilEnded();
                    yield return new WaitForSecondsRealtime(0.3f);
                    yield return Print("4_lit" + tag);
                    if (style == "premium" && mode == "light")
                    {
                        CloseMedia();
                        yield return OpenAtTheTop();
                        Show("poi:" + Painting + "/b:" + Text);
                        yield return Until(() => Director.Hand != null && Director.Hand.PillShown, "scrolling", 6f);
                        yield return new WaitForSecondsRealtime(0.2f);
                        yield return Print("2_scroll" + tag);
                        yield return UntilEnded();
                        yield return Print("2b_scroll_lit" + tag);
                        SelectionEventBus.Clear();
                        yield return CardTestInput.EffectsDone();
                        yield return Frames(6);
                        Show(TowerPath());
                        yield return Until(() => Director.Hand != null && Director.Hand.Label.resolvedStyle.opacity > 0.9f, "the fade", 6f);
                        yield return Print("5_fade" + tag);
                        yield return UntilEnded();
                    }
                    CloseMedia();
                    SelectionEventBus.Clear();
                    yield return Frames(4);
                }
            }
        }
    }
}
