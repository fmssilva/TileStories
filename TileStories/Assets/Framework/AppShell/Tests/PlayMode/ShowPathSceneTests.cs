// The hand shows the way (U-DC17; DC-164, DC-179, DC-199, DC-216) on the real LivingRoom scene: the guide's show reaches its target the
// visitor's way -- the bar item tapped, the stack scrolled, a picture's page opened -- then lights it; a visitor's real tap jumps to the
// end; the hand Off and Reduce Motion keep the steps. Outcomes, never pixels. The prints test is the round's visual walk
// (TestEvidence/Guide/udc17_<what>.png).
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
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("AppShell")]
    public class ShowPathSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting", Gallery = "block_5", Text = "block_21";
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

        // The painting's card at Full (its bar shown, as LY2 screen 10), read from its top (About in view)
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

        // A named detail on the gallery's 2nd picture (the guide's tower; U-DC16's regions)
        private string TowerPath()
        {
            var block = Session.Config.pois.Single(p => p.id == Painting).card.blocks.Single(b => b.key == Gallery);
            string file = BlockMediaRule.Images(block)[1];
            CardHost.Of(Session).UseMedia(new List<MediaRecord>
            {
                new MediaRecord
                {
                    id = "m_painting_tower", file = file,
                    regions = new List<MediaRegion> { new MediaRegion { id = "tower", rect = new[] { 0.1f, 0.2f, 0.25f, 0.4f },
                        name = new List<ScopeCell> { new ScopeCell("en", "the tower") } } },
                },
            });
            return "poi:" + Painting + "/b:" + Gallery + "/m:1/d:tower";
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
            yield return OpenAtTheTop();
            string about = Sheet.Nav.CurrentSection.Key;
            Assert.AreNotEqual(SectionOf(Gallery), about, "precondition: the gallery is in another section");
            Assert.IsTrue(Show(TowerPath()), "the show runs");
            Assert.IsTrue(Director.Playing, "the hand plays the way");
            CollectionAssert.AreEqual(new[] { ReachKind.BarItem, ReachKind.Scroll, ReachKind.Link }, Director.Steps.Select(s => s.Reach).ToArray(),
                "bar -> scroll -> link: 3 steps, all shown");
            yield return Until(() => Director.Hand != null && Director.Hand.HandShown, "the hand comes in");
            Assert.AreEqual(GuideShowDirector.Phase.Glide, Director.Now, "it glides to the bar item first");
            yield return Until(() => Sheet.Nav.CurrentSection?.Key == SectionOf(Gallery), "the bar's tap changed the section");
            yield return UntilEnded();
            CollectionAssert.AreEqual(new[] { "tap BarItem " + SectionOf(Gallery), "Scroll " + Gallery, "tap Link 1", "show" }, Director.Log);
            Assert.IsTrue(Sheet.Takeover.IsOpen, "the picture's page opened from its preview");
            Assert.IsNotNull(Card.ShowMark.Frame, "the detail's camera corners (U-DC15)");
            Assert.IsTrue(Sheet.Takeover.Page.Contains(Card.ShowMark.Frame), "on the page, where the visitor looks");
            Assert.IsFalse(Director.Hand.HandShown || Director.Hand.PillShown, "the hand and the pill are gone");
        }

        [UnityTest]
        public IEnumerator TheScroll_TakesItsTimeByDistance_WithThePill_ThatTakesNoTap()
        {
            yield return OpenAtTheTop();
            string section = SectionOf(Text);
            // - from the section's first block to Text: one scroll in the same section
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
            yield return OpenAtTheTop();
            Assert.IsTrue(Show("poi:" + Painting + "/b:" + Gallery + "/m:0/@0.3,0.3,0.06,0.06"));
            yield return Until(() => Director.Now == GuideShowDirector.Phase.Glide, "the hand on its way");
            var title = Sheet.Stack.HeaderSlot;
            yield return CardTestInput.Tap(title.panel, new Vector2(title.worldBound.center.x, title.worldBound.yMin + 12f));
            yield return Frames(2);
            Assert.IsFalse(Director.Playing, "the visitor's hand wins: " + string.Join(" | ", Director.Log));
            Assert.Contains("skip", Director.Log);
            Assert.IsFalse(Director.Hand.HandShown, "the hand gone");
            for (int i = 0; i < 240 && Card.ShowMark.On == null; i++) yield return null;
            Assert.IsNotNull(Card.ShowMark.Frame, "the target shown at once");
            yield return CardTestInput.UntilStill(Sheet);
            Assert.IsTrue(InView(Gallery), "the card at the target");
        }

        [UnityTest]
        public IEnumerator TheHandOff_TakesTheSameSteps_WithNoHand()
        {
            yield return OpenAtTheTop();
            Session.Config.guide.focus.hand = false;
            Assert.IsTrue(Show("poi:" + Painting + "/b:" + Gallery));
            bool seen = false;
            while (Director.Playing) { seen |= Director.Hand != null && (Director.Hand.HandShown || Director.Hand.RippleShown); yield return null; }
            Assert.IsFalse(seen, "7.2 The hand shows the way Off: no hand, no ring");
            CollectionAssert.AreEqual(new[] { "tap BarItem " + SectionOf(Gallery), "Scroll " + Gallery, "show" }, Director.Log, "the same steps");
            yield return CardTestInput.UntilStill(Sheet);
            Assert.IsTrue(InView(Gallery));
        }

        [UnityTest]
        public IEnumerator ReduceMotion_NoGlideNoTrail_TheRingAndTheTap()
        {
            yield return OpenAtTheTop();
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            Assert.IsTrue(Show("poi:" + Painting + "/b:" + Gallery));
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
            yield return Until(() => Director.Hand != null && Director.Hand.PathLabel.resolvedStyle.opacity > 0.5f, "the label over the veil", 6f);
            yield return UntilEnded();
            float took = Time.realtimeSinceStartup - t0;
            Debug.Log("[U-DC17] long way took " + took.ToString("0.00") + " s: " + string.Join(" | ", Director.Log));
            Assert.LessOrEqual(took, ShowPathRule.LongWayMaxS + 1.2f, "about 3 s (+ the card's own rise)");
            Assert.IsTrue(Sheet.Takeover.IsOpen && Card.ShowMark.Frame != null, "the page open, the detail's corners");
        }

        // ---- the visual walk (prints only) ----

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

        // Frames: 1 the hand pressing the bar item · 2 the stack scrolling (pill) · 3 the hand pressing the picture · 4 the page, lit;
        // the 4 looks for frame 1; the fade of a long way; phone and tablet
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
                    yield return OpenAtTheTop();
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
                        Sheet.Takeover.Close();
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
                        yield return Until(() => Director.Hand != null && Director.Hand.PathLabel.resolvedStyle.opacity > 0.9f, "the fade", 6f);
                        yield return Print("5_fade" + tag);
                        yield return UntilEnded();
                    }
                    if (Sheet.Takeover.IsOpen) Sheet.Takeover.Close();
                    SelectionEventBus.Clear();
                    yield return Frames(4);
                }
            }
        }
    }
}
