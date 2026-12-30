// The Navigation Bar on the real scene with real input.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Card")]
    public class PoiCardNavBarSceneTests : SearchSceneFixture
    {
        private const string Domain = "Premium/P2";
        private const string Painting = ReferenceCard.Golden;

        private PoiCardSheetView Sheet => Card.Sheet;
        private BlockStackView Stack => Sheet.Stack;
        private ScrollView Scroll => Stack.Scroll;
        private NavBarView Bar => Sheet.Slots.Bar;
        private float OnePixel => Sheet.Layer.panel.visualTree.layout.height / Screen.height;

        [UnityTearDown]
        public IEnumerator BackToLight()
        {
            ThemeController.SetMode(CardOptions.ModeLight);
            ThemeController.SetPartOptions(null);
            VisitorMotion.Restore();
            yield return null;
        }

        private IEnumerator Push(System.Action<CardNavBarSettings> look, System.Action<WallConfigData> wall = null)
        {
            var copy = ConfigCopy();
            copy.card_settings.navigation.bar = new CardNavBarSettings { actions = new List<ItemRef>() };
            look?.Invoke(copy.card_settings.navigation.bar);
            wall?.Invoke(copy);
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.UntilSettled(Sheet, 0.3f);
        }

        private IEnumerator Open(System.Action<CardNavBarSettings> look = null, System.Action<WallConfigData> wall = null)
        {
            CardTestInput.HoldTheWallStill(Sheet);
            yield return Push(look, wall);
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Scroll.scrollOffset = Vector2.zero;
            Assert.IsTrue(Sheet.IsOpen, "precondition: the Ribeira Palace's card is open");
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            Stack.HeaderView.Clock = () => 0f;
            Stack.HeaderView.Animate();
            CardTestInput.HoldTheWallStill(Sheet);
            yield return CardTestInput.UntilStill(Sheet);
            Assert.IsTrue(Sheet.Slots.TopKey == NavBarView.ElementKey || Sheet.Slots.BottomKey == NavBarView.ElementKey, "precondition: the bar is on the card");
            yield return UntilSettled();
        }

        private IEnumerator ScrollTo(float y)
        {
            Scroll.scrollOffset = new Vector2(0f, y);
            yield return null;
            yield return CardTestInput.UntilSettled(Sheet, 0.4f);
            yield return UntilSettled();
        }

        private IEnumerator PastTheHero() => ScrollTo(Stack.HeaderView.HeroBottom() + 240f);

        private IEnumerator UntilSettled()
        {
            yield return CardTestInput.UntilSettled(Sheet, 2f);
            Assert.IsFalse(Bar.Drawing.Sliding, "precondition: the indicator came to rest (chosen " + Bar.Drawing.ChosenIndex + ", centre " + Bar.Drawing.Centre + ", in sections " + Sheet.Nav.InSections + ", offset " + Scroll.scrollOffset.y + ")");
        }

        private bool BottomShown => !Sheet.BottomArea.ClassListContains(CardChromeView.BottomHiddenClass);
        private Rect Band => Bar.Drawing.Row.worldBound;
        private float Highest => Bar.Drawing.PaintedPath.SelectMany(PointsOf).Min(p => p.y);

        private List<Vector2> Outline()
        {
            var points = new List<Vector2>();
            var at = Bar.Drawing.PaintedPath[0].P1;
            foreach (var c in Bar.Drawing.PaintedPath.Skip(1))
            {
                if (c.Op == NavBarShapeRule.Op.Close) continue;
                for (int i = 1; i <= 60; i++)
                {
                    float t = i / 60f, u = 1f - t;
                    points.Add(c.Op == NavBarShapeRule.Op.Line ? Vector2.Lerp(at, c.P1, t)
                        : c.Op == NavBarShapeRule.Op.Quad ? u * u * at + 2f * u * t * c.P1 + t * t * c.P2
                        : u * u * u * at + 3f * u * u * t * c.P1 + 3f * u * t * t * c.P2 + t * t * t * c.P3);
                }
                at = c.End;
            }
            return points;
        }

        private Vector2 Peak() => Outline().OrderBy(p => p.y).First();

        private static IEnumerable<Vector2> PointsOf(NavBarShapeRule.Command c)
        {
            if (c.Op == NavBarShapeRule.Op.Close) yield break;
            yield return c.P1;
            if (c.Op == NavBarShapeRule.Op.Quad || c.Op == NavBarShapeRule.Op.Cubic) yield return c.P2;
            if (c.Op == NavBarShapeRule.Op.Cubic) yield return c.P3;
        }

        private static Color Theme(VisualElement from, string token)
        {
            Assert.IsTrue(CardTokenColours.TryResolve(from, token, out Color c), "precondition: the theme has " + token);
            return c;
        }

        private static void AreSame(Color expected, Color actual, string what) =>
            Assert.Less(((Vector4)expected - (Vector4)actual).magnitude, 0.01f, what + ": expected " + (Color32)expected + ", drawn " + (Color32)actual);

        [Category("CardSmoke")]
        [Category("Core")]
        [UnityTest]
        public IEnumerator TheDefaultBar_IsTheKitsAppBar_FloatingAtTheBottom_OnThePageAtRest_TheHerosWordsClearOfIt()
        {
            yield return Open();
            Assert.AreEqual(NavBarView.ElementKey, Sheet.Slots.BottomKey, "the default bar is the bottom slot's element");
            Assert.IsNull(Sheet.Slots.TopKey, "...no top element (the old Top Bar defaults to none)");
            Assert.IsNull(Sheet.Slots.MenuKey);
            Assert.GreaterOrEqual(Bar.Drawing.Items.Count, NavBarRule.MinEntries, "the card's groups");
            Assert.IsTrue(BottomShown, "Show Always: there at rest");
            Assert.IsFalse(Bar.Drawing.OverHero, "at rest the bar floats on the page's foot, below the picture (hero foot "
                + Stack.HeaderView.HeroPart.worldBound.yMax.ToString("F1") + ", bar top " + Band.yMin.ToString("F1") + ", sheet top "
                + Sheet.Root.worldBound.yMin.ToString("F1") + ")");
            Assert.IsFalse(Bar.Drawing.OverImage, "on the page, not over the picture");
            Assert.AreEqual(TsNavBar.AppLook().Fill, Bar.Drawing.Shown.Fill, "the card passes no look: the kit's app bar (U-KIT-ONE-LOOK)");
            Assert.IsTrue(Bar.Drawing.Shown.IsRaised && Bar.Drawing.Shown.IsFloating && Bar.Drawing.Shown.AtBottom, "...the raised disc on a floating bar at the foot (NB-101)");
            var sheet = Sheet.Root.worldBound;
            Assert.Greater(Band.xMin, sheet.xMin + 4f, "floating: inset from the side");
            Assert.AreEqual(sheet.xMax - Band.xMax, Band.xMin - sheet.xMin, OnePixel, "...the same on both sides");
            Assert.Less(Band.yMax, sheet.yMax - 4f, "...a gap above the screen's foot");
            Assert.Greater(Scroll.worldBound.yMax, Band.yMin, "the stack runs under the bar (it floats, out of the flow)");
            Assert.AreEqual(-1, Bar.Drawing.ChosenIndex, "NB-02: at the hero's top no group is chosen");
            Assert.LessOrEqual(Stack.HeaderView.Foot.worldBound.yMax, Band.yMin + OnePixel, "the hero's words rise clear of the bar (v5)");
            yield return Save("default_bottom_light_AtRest_Top");
            yield return PastTheHero();
            Assert.GreaterOrEqual(Bar.Drawing.ChosenIndex, 0, "past the hero the group in view is chosen");
            Assert.AreEqual(TsNavBar.DepthDefault, TsNavBar.AppDepth, "precondition: the App tab's default Deformation");
            Assert.Less(Bar.Drawing.BumpHeight, 0f, "the card's bar reads the App's Deformation: a cradle");
            Assert.AreEqual(Bar.Drawing.Room, Highest, 0.01f, "...no bell above the flat edge");
            float trough = Bar.Drawing.PaintedPath.Where(c => c.Op == NavBarShapeRule.Op.Cubic).Select(c => c.P3.y)
                .Where(py => py < Bar.Drawing.Room + Bar.Drawing.BarHeight * 0.5f).Max();
            Assert.Greater(trough, Bar.Drawing.Room + 1f, "...the painted edge dips into the bar");
            Assert.AreEqual(DisplayStyle.Flex, Bar.Drawing.Disc.resolvedStyle.display, "the disc");
            Assert.Less(Bar.Drawing.Disc.worldBound.yMin, Band.yMin - 4f, "...rides up past the bar's edge");
            var chosenButton = Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Button.worldBound;
            Assert.AreEqual(chosenButton.center.x, Bar.Drawing.Disc.worldBound.center.x, chosenButton.width * 0.5f, "...over the chosen group");
            AreSame(Theme(Bar.Root, Bar.Entries[Bar.Drawing.ChosenIndex].Item.ColorToken), Bar.Drawing.Disc.DiscFace.hierarchy.Children().OfType<TsVolume>().First().FaceColour, "the disc in its group's colour");
            Assert.AreEqual(0f, Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Icon.resolvedStyle.opacity, 0.01f, "the chosen icon rides in the disc, not twice");
            yield return Save("default_bottom_light_AtRest");
        }

        [Category("Core")]
        [UnityTest]
        public IEnumerator FromHalfToFull_TheSectionInViewIsChosen_TheHerosTopChoosesNone()
        {
            yield return Open();
            Sheet.SetStop(SheetStopRule.Stop.Half);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            Assert.AreEqual(-1, Bar.Drawing.ChosenIndex, "precondition: at Half no section is chosen (NB-02)");
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            yield return PastTheHero();
            Assert.IsTrue(Sheet.Nav.InSections, "precondition: past the hero a section holds the spy line");
            Assert.GreaterOrEqual(Bar.Drawing.ChosenIndex, 0, "a section in view is chosen on the bar, not left from Half's none");
            yield return ScrollTo(0f);
            Assert.IsFalse(Sheet.Nav.InSections, "precondition: at the top the hero holds the spy line");
            Assert.AreEqual(-1, Bar.Drawing.ChosenIndex, "at the hero's top no section is chosen");
        }

        [UnityTest]
        public IEnumerator ARealTap_JumpsToTheGroup_TheBumpSlidesThereWithAnOvershoot_AndFollowsRealDrags()
        {
            ThemeController.SetPartOption(KitOptions.NavDepth.Name, "1");
            yield return Open();
            yield return PastTheHero();
            int from = Bar.Drawing.ChosenIndex, last = Bar.Drawing.Items.Count - 1;
            Assert.Less(from, last, "precondition: the last group is not the chosen one");
            float target = Bar.Drawing.Items[last].Button.worldBound.center.x - Bar.Root.worldBound.xMin;
            var button = Bar.Drawing.Items[last].Button;
            float furthest = float.MinValue;
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            for (int i = 0; i < 90 && (Bar.Drawing.Sliding || i < 2); i++)
            {
                furthest = Mathf.Max(furthest, Bar.Drawing.Centre);
                yield return null;
            }
            yield return CardTestInput.UntilSettled(Sheet, 1f);
            yield return UntilSettled();
            Assert.AreEqual(last, Bar.Drawing.ChosenIndex, "the tapped group is the chosen one");
            Assert.Greater(furthest, target + 1f, "the bump passed its target on the way (v5's overshoot)");
            Assert.AreEqual(target, Bar.Drawing.Centre, 0.5f, "...and settled on it");
            string first = Bar.Entries[last].FirstTarget;
            Assert.AreEqual(Stack.LandingTop(Stack.SlotOfBlock(first)), Scroll.scrollOffset.y, 2f, "the jump rests on the group's first block");
            Assert.AreEqual(button.worldBound.center.x, Bar.Drawing.Disc.worldBound.center.x, 1f, "the disc over the tapped group");
            var peak = Peak();
            Assert.AreEqual(NavBarShapeRule.DiscTop(Bar.Drawing.Room, Bar.Drawing.BumpHeight), peak.y, 0.5f, "the bell's peak is the disc's top");
            Assert.AreEqual(Bar.Drawing.Disc.worldBound.center.x - Bar.Root.worldBound.xMin, peak.x, 0.5f, "...over the disc, on the tapped group");
            Assert.AreEqual(FontStyle.Bold, Bar.Drawing.Items[last].Label.resolvedStyle.unityFontStyleAndWeight, "the chosen words bolder (never colour alone)");
            yield return Save("tapped_last_light");

            for (int i = 0; i < 8 && Bar.Drawing.ChosenIndex == last; i++)
            {
                var reach = CardTestInput.ReachableStack(Sheet);
                yield return CardTestInput.TouchDrag(Scroll.panel, new Vector2(reach.center.x, reach.yMin + 40f), new Vector2(0f, reach.height * 0.6f));
                yield return CardTestInput.UntilStill(Sheet);
            }
            yield return CardTestInput.UntilSettled(Sheet, 1f);
            yield return UntilSettled();
            Assert.Less(Bar.Drawing.ChosenIndex, last, "after real drags up the card, an earlier group is the one being read");
            Assert.AreEqual(Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Button.worldBound.center.x, Bar.Drawing.Disc.worldBound.center.x, 1f, "the disc followed it");
        }

        [UnityTest]
        public IEnumerator TheBarsClearRoom_IsTheCards_ARealStrokeThereScrollsTheStack_TheBandAndTheDiscStillTakeTheirTaps()
        {
            yield return Open();
            yield return PastTheHero();
            Assert.IsTrue(BottomShown, "precondition: the bar shows");
            var panel = Sheet.Layer.panel;
            var band = Band;
            int chosen = Bar.Drawing.ChosenIndex;
            Assert.GreaterOrEqual(chosen, 0, "precondition: a group is chosen");
            int far = chosen < Bar.Drawing.Items.Count / 2 ? Bar.Drawing.Items.Count - 1 : 0;
            var spots = new (string name, Vector2 at)[]
            {
                ("the gutter left of the bar", new Vector2(band.xMin - 8f, band.center.y)),
                ("the gutter right of the bar", new Vector2(band.xMax + 8f, band.center.y)),
                ("the room above the bar's edge", new Vector2(Bar.Drawing.Items[far].Button.worldBound.center.x, band.yMin - 12f)),
                ("the gap under the bar", new Vector2(band.center.x, band.yMax + 8f)),
            };
            foreach (var (name, at) in spots)
            {
                Assert.IsTrue(Scroll.contentViewport.worldBound.Contains(at), "precondition: " + name + " " + at + " lies over the stack " + Scroll.contentViewport.worldBound);
                var picked = panel.Pick(at);
                Assert.IsTrue(picked == Scroll.contentContainer || Scroll.contentContainer.Contains(picked), name + ": a finger lands on the card, not on " + picked?.name);
                float before = Scroll.scrollOffset.y;
                yield return CardTestInput.TouchDrag(panel, at, new Vector2(0f, -120f));
                yield return CardTestInput.UntilStill(Sheet);
                Assert.Greater(Scroll.scrollOffset.y, before + 20f, name + ": a real stroke from there scrolled the stack (" + before + " -> " + Scroll.scrollOffset.y + ")");
                yield return PastTheHero();
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            }

            var button = Bar.Drawing.Items[far].Button;
            var onBand = panel.Pick(button.worldBound.center);
            Assert.IsTrue(onBand == button || button.Contains(onBand), "the band: the group's own button takes the finger, not " + onBand?.name);
            chosen = Bar.Drawing.ChosenIndex;
            var discTop = new Vector2(Bar.Drawing.Disc.worldBound.center.x, (Bar.Drawing.Disc.worldBound.yMin + band.yMin) * 0.5f);
            Assert.Less(Bar.Drawing.Disc.worldBound.yMin, band.yMin - 4f, "precondition: the disc rises past the band's edge");
            var onDisc = panel.Pick(discTop);
            Assert.IsTrue(onDisc == Bar.Drawing.Disc || Bar.Drawing.Disc.Contains(onDisc), "the disc above the band takes the finger, not " + onDisc?.name);
            string first = Bar.Entries[chosen].FirstTarget;
            yield return CardTestInput.Tap(panel, discTop);
            yield return CardTestInput.UntilSettled(Sheet, 1f);
            yield return UntilSettled();
            Assert.AreEqual(Stack.LandingTop(Stack.SlotOfBlock(first)), Scroll.scrollOffset.y, 2f, "a real tap on the disc jumps to the chosen group's first block");
        }

        [UnityTest]
        public IEnumerator RealDragsToEachGroupInTurn_TheBumpAndTheDiscFollowTheChosenGroup()
        {
            ThemeController.SetPartOption(KitOptions.NavDepth.Name, "1");
            bool renders = TestEvidence.IsOn("NavBar", "RENDERS");
            yield return Open();
            yield return Push(null);
            Assert.AreEqual(-1, Bar.Drawing.ChosenIndex, "precondition: at the top of the card no group is chosen, NB-02");
            var visited = new List<int>();
            var checkedAtRest = new HashSet<int>();
            for (int stroke = 0; stroke < 100 && Bar.Drawing.ChosenIndex < Bar.Drawing.Items.Count - 1; stroke++)
            {
                var reach = CardTestInput.ReachableStack(Sheet);
                var drag = CardTestInput.TouchDrag(Scroll.panel, new Vector2(reach.center.x, reach.yMax - 40f), new Vector2(0f, -reach.height * 0.15f));
                while (drag.MoveNext())
                {
                    if (Bar.Drawing.ChosenIndex >= 0 && !visited.Contains(Bar.Drawing.ChosenIndex)) visited.Add(Bar.Drawing.ChosenIndex);
                    yield return drag.Current;
                }
                var rest = CardTestInput.UntilStill(Sheet);
                while (rest.MoveNext())
                {
                    if (Bar.Drawing.ChosenIndex >= 0 && !visited.Contains(Bar.Drawing.ChosenIndex)) visited.Add(Bar.Drawing.ChosenIndex);
                    yield return rest.Current;
                }
                if (Bar.Drawing.ChosenIndex >= 0 && !visited.Contains(Bar.Drawing.ChosenIndex)) visited.Add(Bar.Drawing.ChosenIndex);
                if (Bar.Drawing.ChosenIndex < 0 || !checkedAtRest.Add(Bar.Drawing.ChosenIndex)) continue;
                yield return UntilSettled();
                var button = Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Button;
                float centre = button.worldBound.center.x - Bar.Root.worldBound.xMin;
                string what = $"'{Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Label.text}'";
                Assert.AreEqual(centre, Bar.Drawing.Centre, 0.5f, what + ": the indicators' centre came to the chosen group");
                Assert.AreEqual(button.worldBound.center.x, Bar.Drawing.Disc.worldBound.center.x, 1f, what + ": the disc sits on the chosen group");
                var peak = Peak();
                float expected = NavBarShapeRule.BumpX(centre, Bar.Root.layout.width, Bar.Drawing.RaisedDiscRadius);
                Assert.AreEqual(expected, peak.x, 0.5f, what + ": the bell's peak is drawn under the chosen group, over its disc");
                if (renders) yield return Save($"follows_bottom_{Bar.Drawing.ChosenIndex}", "NavBar");
            }
            visited.Sort();
            var holding = Enumerable.Range(0, Bar.Drawing.Items.Count).Where(i => Bar.Entries[i].Targets.Count > 0).ToList();
            Assert.Greater(holding.Count, 2, "precondition: groups that hold blocks (Media's item holds none: its tap opens the gallery)");
            CollectionAssert.AreEqual(holding, visited,
                "real strokes down the card chose every group that holds blocks, in turn");
            Assert.GreaterOrEqual(checkedAtRest.Count, holding.Count - 1, "the indicators judged at rest on almost every group (" + checkedAtRest.Count + ")");
        }

        [UnityTest]
        public IEnumerator TheMediaItem_ShowsForAPlaceWithMediaRecords_WithNoMediaBlock_AndARealTapOpensTheGallery()
        {
            yield return Open();
            var media = MediaService.Of(Session);
            int item = Bar.Entries.ToList().FindIndex(e => e.Item.Families?.Count > 0 && e.Item.Families[0] == BuiltInFamilies.Media);
            Assert.GreaterOrEqual(item, 0, "the place has media records: the bar shows Média");
            Assert.IsEmpty(Bar.Entries[item].Targets, "precondition: no Média block on the card");
            Assert.IsFalse(media.IsOpen, "precondition: nothing of Média open");
            var button = Bar.Drawing.Items[item + Bar.Actions.Count].Button;
            try
            {
                yield return CardTestInput.Tap(button.panel, button.worldBound.center);
                yield return CardTestInput.UntilSettled(Sheet, 0.4f);
                Assert.IsTrue(media.IsOpen, "a real tap on Média opens it");
                Assert.AreEqual(MediaDepthRule.Gallery, media.Levels.LastOrDefault(), "...at the place's gallery");
            }
            finally { if (media.IsOpen) media.Close(); }
            yield return CardTestInput.UntilSettled(Sheet, 0.4f);
        }

        [UnityTest]
        public IEnumerator AMergedGroupLandsOnEitherFamily_AndOffTakesTheBarAway()
        {
            yield return Open(b =>
            {
                b.items = new List<CardNavBarItem>
                {
                    new() { key = "group_1", families = new List<string> { BuiltInFamilies.Media, BuiltInFamilies.Visit },
                        label = new List<ScopeCell> { new ScopeCell("en", "Watch"), new ScopeCell("pt", "Ver") } },
                    new() { key = BuiltInFamilies.About, families = new List<string> { BuiltInFamilies.About } },
                };
            });
            Assert.AreEqual(2, Bar.Drawing.Items.Count, "the two groups the wall made");
            Assert.That(Bar.Drawing.Items[0].Label.text, Is.EqualTo("Watch").Or.EqualTo("Ver"), "the group's own words");
            string first = Sheet.Nav.Model.Targets.First(t =>
            {
                Sheet.Nav.TryGetEntry(t, out var e);
                return e.Family == BuiltInFamilies.Media || e.Family == BuiltInFamilies.Visit;
            });
            Assert.AreEqual(first, Bar.Entries[0].FirstTarget, "the merged group lands on the first block of either family");

            yield return Push(b => b.enabled = false);
            yield return CardTestInput.UntilSettled(Sheet, 0.4f);
            Assert.IsNull(Bar.Root.parent, "off: the bar is out of the card");
            Assert.IsFalse(Sheet.Root.ClassListContains(NavSlots.SheetBarBottomClass), "...and the stack's end no longer keeps clear of it");
        }

        [UnityTest]
        public IEnumerator StickyActionShown_BringsTheStickyActionBack_InTheShowOnWallWords_AndARealTapShowsThePointOnTheWall()
        {
            yield return Open();
            Assert.AreEqual(0, Stack.Footer.childCount, "the default (Automatic under the bottom bar): no sticky footer");
            Assert.IsFalse(Stack.HeroActionViews.OfType<ActionsBlockView>().Any(), "...and no sticky action on the hero");

            foreach (var (language, words) in new[] { ("pt", "Mostra-me onde fica"), ("en", "Show me where it is") })
            {
                yield return Open(b => b.sticky_action = CardOptions.NavBarStickyShown, w => w.langs = WallLanguageRule.Of(language, "en"));
                var footer = Stack.BoundViews.OfType<ActionsBlockView>().Single(v => Stack.SlotOf(v).parent == Stack.Footer);
                Assert.AreEqual(words, footer.Actions.Single().Label.text, language + ": the pinned footer says the action's words");
                Assert.AreEqual(words, Stack.BoundViews.OfType<ShowOnWallBlockView>().Single().ButtonLabel.text, language + ": the Show On Wall block the same");
                var primary = (ActionsBlockView)Stack.HeroActionViews.Single();
                var label = primary.Actions.Single().Label;
                Assert.AreEqual(words, label.text, language + ": at the top of the card the sticky action is the hero's, alone (DC-02: no Listen)");
                Assert.IsTrue(primary.Root.ClassListContains(BlockStackView.HeroPrimaryClass));
                float wants = label.MeasureTextSize(label.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
                Assert.LessOrEqual(wants, label.contentRect.width + OnePixel, language + ": its words whole at 390 pt (" + wants + " in " + label.contentRect.width + ")");
                yield return Save("sticky_action_shown_" + language, "Card/M3");
            }
            var button = ((ActionsBlockView)Stack.HeroActionViews[0]).Actions.Single().Button;
            Assert.Less(button.worldBound.yMax, Band.yMin, "precondition: the hero's action stands clear of the bar");
            yield return CardTestInput.Tap(button.panel, button.worldBound.center);
            yield return CardTestInput.UntilSettled(Sheet);
            Assert.AreEqual(SheetStopRule.Stop.Peek, Sheet.Stop, "the card lowers to its title");
            Assert.AreEqual(Painting, SelectionEventBus.CurrentPoiId, "the point stays selected: its marker stays highlighted on the wall");
        }

        private IEnumerator Save(string name, string domain = Domain)
        {
            Texture2D shot = null;
            yield return ThemePixelSet.GrabStill(name, null, r => shot = r);
            if (shot == null) yield break;
            System.IO.File.WriteAllBytes(TestEvidence.PathFor(domain, name + ".png"), shot.EncodeToPNG());
            Object.Destroy(shot);
        }
    }
}
