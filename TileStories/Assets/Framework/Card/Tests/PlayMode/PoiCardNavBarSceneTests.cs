using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // The Navigation Bar on the REAL scene (_3.3 S4 third round, v5; NavBarView) with the Ribeira Palace's card and real input:
    //   - the framework's default bar: floating at the bottom, Solid with its shadow, Raised (the edge bent into a bump under the chosen
    //     group, its icon riding up in a disc of its group's colour), over the hero from the start -- the hero's words rise clear of it
    //   - a real tap on a group jumps there; the bump and the disc slide to it with an overshoot, and follow real drags of the stack
    //   - every option value changes what the visitor sees (one case per value), and the pairs that interact: Raised x Top (the bump hangs
    //     down), Fill x over the hero (a non-solid bar turns white on dark glass, Clear transparent there and solid after it)
    //   - the labels read at 7:1 on the real render on every fill, over the hero and after it, light and dark, Bottom and Top
    //   - a merged group; the bar off; Sticky Action Shown brings the old sticky action back (hero + footer, the Show On Wall words) and
    //     a real tap on it shows the point on the wall (the option's owner; its matrix is NavBarRuleTests')
    // Renders in TestEvidence/Premium/P2/. Core: the default bar, and a real tap that jumps and real drags the bar follows -- the option
    // matrix and the renders are this component's own BLOCK selection, never CORE's.
    [Category("Card")]
    public class PoiCardNavBarSceneTests : SearchSceneFixture
    {
        private const string Domain = "Premium/P2";
        private const string Painting = ReferenceCard.Golden;
        private const float Aaa = 7f;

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
            yield return null;
        }

        // The bar as `look` sets it on the framework's default (and the card's other settings as `card` sets them), pushed to the running card
        private IEnumerator Push(System.Action<CardNavBarSettings> look, System.Action<WallConfigData> wall = null)
        {
            var copy = ConfigCopy();
            // - the groups alone: the bar's Guide item (its action items, DC-97) has its own fixture, PoiCardGuideButtonSceneTests, so an
            //   item's index here is its group's
            copy.card_settings.navigation.bar = new CardNavBarSettings { actions = new List<ItemRef>() };
            look?.Invoke(copy.card_settings.navigation.bar);
            wall?.Invoke(copy);
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.UntilSettled(Sheet, 0.3f);
        }

        // The Ribeira Palace's card at Full, scrolled to the top (the hero), the bar as `look` sets it on the framework's default
        private IEnumerator Open(System.Action<CardNavBarSettings> look = null, System.Action<WallConfigData> wall = null)
        {
            CardTestInput.HoldTheWallStill(Sheet);
            yield return Push(look, wall);
            // - a card already open on the point is rebound by the push (selecting it again would close it)
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Sheet);
            Scroll.scrollOffset = Vector2.zero;
            Assert.IsTrue(Sheet.IsOpen, "precondition: the Ribeira Palace's card is open");
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            // - the hero's pan and zoom stand at time 0, so a render of the card holds still
            Stack.HeaderView.Clock = () => 0f;
            Stack.HeaderView.Animate();
            // - and the lights that came with the card (the guide's Live panel after the hero) stand at time 0 as well
            CardTestInput.HoldTheWallStill(Sheet);
            yield return CardTestInput.UntilStill(Sheet);
            Assert.IsTrue(Sheet.Slots.TopKey == NavBarView.ElementKey || Sheet.Slots.BottomKey == NavBarView.ElementKey, "precondition: the bar is on the card");
            yield return UntilSettled();
        }

        // Scroll the stack to `y` and let the chrome decide
        private IEnumerator ScrollTo(float y)
        {
            Scroll.scrollOffset = new Vector2(0f, y);
            yield return null;
            yield return CardTestInput.UntilSettled(Sheet, 0.4f);
            yield return UntilSettled();
        }

        // Past the hero: the bar no longer lies on its picture
        private IEnumerator PastTheHero() => ScrollTo(Stack.HeaderView.HeroBottom() + 240f);

        // The indicators at rest (the slide over): the card held still (its own frame, the bar's slide among it), then the slide proven over
        private IEnumerator UntilSettled()
        {
            yield return CardTestInput.UntilSettled(Sheet, 2f);
            Assert.IsFalse(Bar.Drawing.Sliding, "precondition: the indicator came to rest (chosen " + Bar.Drawing.ChosenIndex + ", centre " + Bar.Drawing.Centre + ", in sections " + Sheet.Nav.InSections + ", offset " + Scroll.scrollOffset.y + ")");
        }

        private bool BottomShown => !Sheet.BottomArea.ClassListContains(CardChromeView.BottomHiddenClass);
        private Rect Band => Bar.Drawing.Row.worldBound;
        private float Highest => Bar.Drawing.PaintedPath.SelectMany(PointsOf).Min(p => p.y);
        private float Lowest => Bar.Drawing.PaintedPath.SelectMany(PointsOf).Max(p => p.y);

        // The painted outline as points along its curves (a cubic's control points can lie off the curve: sample it)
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

        // The bell's peak in the bar's box: its highest point at the Bottom, its lowest at Top (it hangs down)
        private Vector2 Peak(bool bottom) => bottom ? Outline().OrderBy(p => p.y).First() : Outline().OrderByDescending(p => p.y).First();

        // Where the outline's bump side crosses x (box units): the top edge at the Bottom, the foot at Top -- between the two samples of
        // that side that bracket x (a long flat line is sampled sparsely)
        private float EdgeAt(float x, bool bottom)
        {
            var side = Outline().Where(p => bottom ? p.y <= Bar.Drawing.Room + 0.01f : p.y >= Bar.Drawing.BarHeight - 0.01f)
                .GroupBy(p => Mathf.Round(p.x * 100f)).Select(g => bottom ? g.OrderBy(p => p.y).First() : g.OrderByDescending(p => p.y).First())
                .OrderBy(p => p.x).ToList();
            int i = side.FindIndex(p => p.x >= x);
            Assert.Greater(i, 0, "precondition: the outline's bump side spans x " + x);
            var a = side[i - 1];
            var b = side[i];
            return b.x - a.x < 1e-4f ? b.y : Mathf.Lerp(a.y, b.y, (x - a.x) / (b.x - a.x));
        }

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
        public IEnumerator TheDefaultBar_FloatsAtTheBottom_SolidRaisedFilled_OnThePageAtRest_TheHerosWordsClearOfIt()
        {
            yield return Open();
            Assert.AreEqual(NavBarView.ElementKey, Sheet.Slots.BottomKey, "the default bar is the bottom slot's element");
            Assert.IsNull(Sheet.Slots.TopKey, "...no top element (the old Top Bar defaults to none)");
            Assert.IsNull(Sheet.Slots.MenuKey);
            Assert.GreaterOrEqual(Bar.Drawing.Items.Count, NavBarRule.MinEntries, "the card's groups");
            Assert.IsTrue(BottomShown, "Show Always: there at rest");
            // U-DC25 (DC-310..312, NB-96/97; the LY2 s03 print): at rest the guide panel and "See it as" fill the hero's foot, so the bar floats
            // over them on the page, not on the picture; it lies on the picture only while the hero reaches under it (scrolled up: the
            // over-hero tests below)
            Assert.IsFalse(Bar.Drawing.OverHero, "at rest the bar floats on the page's foot, below the picture (hero foot "
                + Stack.HeaderView.HeroPart.worldBound.yMax.ToString("F1") + ", bar top " + Band.yMin.ToString("F1") + ", sheet top "
                + Sheet.Root.worldBound.yMin.ToString("F1") + ")");
            Assert.IsFalse(Bar.Drawing.OverImage, "Solid stays solid over the hero");
            // - it floats: inset by its side gap, over the stack's foot (the stack runs under it)
            var sheet = Sheet.Root.worldBound;
            Assert.Greater(Band.xMin, sheet.xMin + 4f, "floating: inset from the side");
            Assert.AreEqual(sheet.xMax - Band.xMax, Band.xMin - sheet.xMin, OnePixel, "...the same on both sides");
            Assert.Less(Band.yMax, sheet.yMax - 4f, "...a gap above the screen's foot");
            Assert.Greater(Scroll.worldBound.yMax, Band.yMin, "the stack runs under the bar (it floats, out of the flow)");
            // - Solid: the shadow, the opaque bar colour
            Assert.IsTrue(Bar.Drawing.PaintedShadow, "Solid + Floating: the shadow");
            AreSame(Theme(Bar.Root, "--ts-bar"), Bar.Drawing.PaintedFill, "the fill");
            // - Raised + Filled at the App's Deformation (-1, NB-19/20): the edge sinks into a cradle under the chosen group, the disc
            //   riding up out of it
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
            Assert.AreEqual(Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Button.worldBound.center.x, Bar.Drawing.Disc.worldBound.center.x, 1f, "...over the chosen group");
            // - the P3c review, second pass c: Chosen Colour's default is Group -- the disc in the chosen group's own colour
            AreSame(Theme(Bar.Root, Bar.Entries[Bar.Drawing.ChosenIndex].Item.ColorToken), Bar.Drawing.Disc.resolvedStyle.backgroundColor, "the disc in its group's colour");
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
            ThemeController.SetPartOption(KitOptions.NavDepth.Name, "1"); // the bell's shape (the App's Deformation at +1); TearDown puts the default back
            yield return Open();
            yield return PastTheHero();
            int from = Bar.Drawing.ChosenIndex, last = Bar.Drawing.Items.Count - 1;
            Assert.Less(from, last, "precondition: the last group is not the chosen one");
            float target = Bar.Drawing.Items[last].Button.worldBound.center.x - Bar.Root.worldBound.xMin;
            var button = Bar.Drawing.Items[last].Button;
            // - a real tap on the last group's button, then every frame of the slide sampled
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
            var peak = Peak(true);
            Assert.AreEqual(NavBarShapeRule.DiscTop(Bar.Drawing.Room, Bar.Drawing.BumpHeight), peak.y, 0.5f, "the bell's peak is the disc's top");
            Assert.AreEqual(Bar.Drawing.Disc.worldBound.center.x - Bar.Root.worldBound.xMin, peak.x, 0.5f, "...over the disc, on the tapped group");
            Assert.AreEqual(FontStyle.Bold, Bar.Drawing.Items[last].Label.resolvedStyle.unityFontStyleAndWeight, "the chosen words bolder (never colour alone)");
            yield return Save("tapped_last_light");

            // - real drags back up the card: the chosen group follows the scroll, and the disc follows the chosen group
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

        // The bar's clear room is the card's: its host is full width and the bar draws its own margins, so the gutters beside the bar, the gap
        // under it and the room above its edge show the card -- a finger there lands on the card (a real stroke scrolls the stack), while the
        // bar's band and its disc still take their taps (the disc = the chosen group)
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
            // - above the group furthest from the chosen one: no bump rises there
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
                // - a real stroke started there, up the card: the stack scrolls
                float before = Scroll.scrollOffset.y;
                yield return CardTestInput.TouchDrag(panel, at, new Vector2(0f, -120f));
                yield return CardTestInput.UntilStill(Sheet);
                Assert.Greater(Scroll.scrollOffset.y, before + 20f, name + ": a real stroke from there scrolled the stack (" + before + " -> " + Scroll.scrollOffset.y + ")");
                yield return PastTheHero();
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
            }

            // - the band: a group's button under the finger
            var button = Bar.Drawing.Items[far].Button;
            var onBand = panel.Pick(button.worldBound.center);
            Assert.IsTrue(onBand == button || button.Contains(onBand), "the band: the group's own button takes the finger, not " + onBand?.name);
            // - the disc where it rises past the band's edge: a real tap there is a tap on the chosen group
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

        // The P2 review's bug (_3.3 fourth round > P2 review (c)): the bump and the disc follow the chosen group on every scroll, not only the
        // first. The card is pushed live twice before reading (a live push rebinds: the bar is taken off its slot and put back), then real
        // finger strokes walk it down group by group; at each new group, once the slide rests, the bump's peak is where the rule puts it for
        // that group's centre and the disc sits on the group. One walk on the default bar (Bottom): the follow rule is one function
        // (NavBarShapeRule.BumpX, NavBarShapeRuleTests), Top only flips the bump (RaisedAtTop_TheBumpHangsDown) and the mode moves nothing.
        // Its renders (one per group) only while TestEvidence/NavBar/RENDERS exists
        [UnityTest]
        public IEnumerator RealDragsToEachGroupInTurn_TheBumpAndTheDiscFollowTheChosenGroup()
        {
            ThemeController.SetPartOption(KitOptions.NavDepth.Name, "1"); // the bell's shape (the App's Deformation at +1); TearDown puts the default back
            const string position = CardOptions.NavBarBottom;
            bool renders = TestEvidence.IsOn("NavBar", "RENDERS");
            yield return Open(b => b.position = position);
            yield return Push(b => b.position = position);
            Assert.AreEqual(-1, Bar.Drawing.ChosenIndex, "precondition: at the top of the card no group is chosen, NB-02 (" + position + ")");
            var visited = new List<int>();
            var checkedAtRest = new HashSet<int>();
            for (int stroke = 0; stroke < 100 && Bar.Drawing.ChosenIndex < Bar.Drawing.Items.Count - 1; stroke++)
            {
                // - short strokes, and the chosen group read on every frame of the stroke and of its fling: a short section (one
                //   block) passed within a stroke was chosen on the way -- a reading only at rest missed it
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
                // - the indicators judged on each group the strokes come to REST on (once each)
                if (Bar.Drawing.ChosenIndex < 0 || !checkedAtRest.Add(Bar.Drawing.ChosenIndex)) continue;
                yield return UntilSettled();
                var button = Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Button;
                float centre = button.worldBound.center.x - Bar.Root.worldBound.xMin;
                string what = $"{position} '{Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Label.text}'";
                Assert.AreEqual(centre, Bar.Drawing.Centre, 0.5f, what + ": the indicators' centre came to the chosen group");
                Assert.AreEqual(button.worldBound.center.x, Bar.Drawing.Disc.worldBound.center.x, 1f, what + ": the disc sits on the chosen group");
                var peak = Peak(position == CardOptions.NavBarBottom);
                float expected = NavBarShapeRule.BumpX(centre, Bar.Root.layout.width, Bar.Drawing.RaisedDiscRadius);
                Assert.AreEqual(expected, peak.x, 0.5f, what + ": the bell's peak is drawn under the chosen group, over its disc");
                if (renders) yield return Save($"follows_{position}_{Bar.Drawing.ChosenIndex}", "NavBar");
            }
            visited.Sort();
            CollectionAssert.AreEqual(Enumerable.Range(0, Bar.Drawing.Items.Count).ToList(), visited,
                $"{position}: real strokes down the card chose every group in turn");
            Assert.GreaterOrEqual(checkedAtRest.Count, Bar.Drawing.Items.Count - 1, $"{position}: the indicators judged at rest on almost every group (" + checkedAtRest.Count + ")");
        }

        // _3.3 P3a / P3b reviews: Raised is ONE fluid fish-eye bell on the render, Bottom and Top, light and dark -- the disc's top IS the
        // bell's peak (3 pt beyond it: the hero, no band of bar over the disc); seen from beyond, the first thing drawn is the disc's top at
        // the item's centre (+-1 px) and its outline at 0.6 of its radius (+-3 px): the bar hugs it there; the bar follows the painted bell
        // down a shoulder that rises visibly beside the disc (1.5 pt inside: the bar's fill; outside: the hero), and well beside the bell the
        // edge is flat. Read on the solid default bar over the hero (the wall's own bar: the shipped LivingRoom one is this default). Renders
        // zoomed on the bell in TestEvidence/Premium/P3c/
        [Ignore("redesign: the Raised bump's bell shape on the render; the card onto the global tokens G1-G43, M2b")]
        [UnityTest]
        public IEnumerator TheRaisedBump_IsOneBellWhosePeakIsTheDiscsTop_OnTheRender([Values("bottom", "top")] string position,
            [Values("light", "dark")] string mode)
        {
            yield return Open(b => b.position = position);
            ThemeController.SetMode(mode);
            yield return CardTestInput.UntilSettled(Sheet, 0.2f);
            Assert.AreEqual(mode, ThemeController.CurrentMode, "precondition: the card shows " + mode);
            Assert.IsTrue(Bar.Drawing.OverHero, "precondition: the bar lies on the hero's picture");
            Assert.AreEqual(DisplayStyle.Flex, Bar.Drawing.Disc.resolvedStyle.display, "precondition: the raised disc");
            bool bottom = position == CardOptions.NavBarBottom;
            var box = Bar.Drawing.Surface.worldBound;
            float rise = bottom ? -1f : 1f;
            var peak = Peak(bottom);
            var disc = Bar.Drawing.Disc.worldBound;
            float cx = box.xMin + peak.x, peakY = box.yMin + peak.y;
            Assert.AreEqual(cx, disc.center.x, 1f, "the bell is centred on the disc");
            Assert.AreEqual(peakY, bottom ? disc.yMin : disc.yMax, 0.5f, "the bell's peak is the disc's " + (bottom ? "top" : "foot") + ": no band of bar beyond it");
            Texture2D shot = null, bare = null;
            yield return ThemePixelSet.GrabStill($"raised_bell_{position}_{mode}", null, r => shot = r);
            // - the same frame without the bar's painted surface and its disc: a pixel neither changed is the hero's, whatever its colour
            Bar.Drawing.Surface.style.visibility = Visibility.Hidden;
            Bar.Drawing.Disc.style.visibility = Visibility.Hidden;
            yield return null;
            yield return ThemePixelSet.GrabStill($"raised_bell_bare_{position}_{mode}", null, r => bare = r);
            Bar.Drawing.Surface.style.visibility = StyleKeyword.Null;
            Bar.Drawing.Disc.style.visibility = StyleKeyword.Null;
            try
            {
                var origin = RuntimePanelUtils.ScreenToPanel(Bar.Root.panel, Vector2.zero);
                float unit = ThemePixelSet.PanelUnitsPerPixel(Bar.Root);
                Vector2Int Px(float x, float y) => new(Mathf.RoundToInt((x - origin.x) / unit), shot.height - 1 - Mathf.RoundToInt((y - origin.y) / unit));
                Color At(Texture2D t, float x, float y) { var p = Px(x, y); return t.GetPixel(p.x, p.y); }
                float Off(Color a, Color b) => ((Vector4)a - (Vector4)b).magnitude;
                var fill = Bar.Drawing.PaintedFill;
                // - the bar's fill: the solid default fill, exactly; no bar: the bare frame's pixel, unchanged (the shadow under the foot at Top
                //   is the bar's too, so "not the fill" also reads as no bar there)
                void IsBar(float x, float y, string what) =>
                    Assert.Less(Off(At(shot, x, y), fill), 0.04f, $"{position} {mode}: {what} the bar's fill " + (Color32)At(shot, x, y) + " (fill " + (Color32)fill + ")");
                void NoBar(float x, float y, string what) =>
                    Assert.IsTrue(Off(At(shot, x, y), At(bare, x, y)) < 0.03f || Off(At(shot, x, y), fill) > 0.04f,
                        $"{position} {mode}: {what} no bar " + (Color32)At(shot, x, y) + " (bare " + (Color32)At(bare, x, y) + ", fill " + (Color32)fill + ")");
                // - 3 pt beyond the peak: no bar (the hero)
                NoBar(cx, peakY + rise * 3f, "3 pt beyond the disc's top");
                // - walking in from 8 pt beyond the disc, the first pixel that is not the hero's: the disc's own outline, no band of bar first
                //   (one pixel at the centre: the antialiased edge; three at 0.6 R, the brief's)
                float discR = Bar.Drawing.RaisedDiscRadius;
                float FirstDrawn(float x, float expected)
                {
                    for (float y = expected + rise * 8f, steps = 0; steps < 16f / unit; steps++, y -= rise * unit)
                        if (Off(At(shot, x, y), At(bare, x, y)) > 0.1f) return y;
                    Assert.Fail($"{position} {mode}: nothing drawn within 8 pt of the disc's outline at x {x}");
                    return float.NaN;
                }
                float discTop = bottom ? disc.yMin : disc.yMax;
                Assert.AreEqual(discTop, FirstDrawn(cx, discTop), unit, $"{position} {mode}: at the item's centre the first thing drawn is the disc's top");
                foreach (float s in new[] { -1f, 1f })
                {
                    float x = cx + s * 0.6f * discR, outline = disc.center.y + rise * 0.8f * discR;
                    Assert.AreEqual(outline, FirstDrawn(x, outline), 3f * unit, $"{position} {mode}: at {s * 0.6f} R the bar hugs the disc's outline");
                }
                // - down the shoulder on the open side (past the disc: 26 and 38 pt from its centre), the bar's edge where the bell was painted:
                //   3 pt inside it the fill, 3 pt outside the hero (clear of the hairline's antialiasing); at the disc's side (one radius out) it
                //   stands a quarter of the disc's radius off the flat edge at least: a shoulder the eye sees, not one hidden under the disc
                float side = Bar.Drawing.Centre > box.width * 0.5f ? -1f : 1f;
                Assert.Greater(Mathf.Abs(EdgeAt(peak.x + side * discR, bottom) - (bottom ? Bar.Drawing.Room : Bar.Drawing.BarHeight)), 0.25f * discR, "the shoulder rises visibly beside the disc");
                foreach (float along in new[] { 26f, 38f })
                {
                    float x = peak.x + side * along, edge = box.yMin + EdgeAt(x, bottom);
                    Assert.AreNotEqual(bottom ? Bar.Drawing.Room : Bar.Drawing.BarHeight, EdgeAt(x, bottom), "precondition: " + along + " pt out the shoulder still rises");
                    IsBar(box.xMin + x, edge - rise * 3f, "inside the shoulder at " + along + " pt");
                    NoBar(box.xMin + x, edge + rise * 3f, "outside the shoulder at " + along + " pt");
                }
                // - well beside the bell (its foot plus 20): the edge is flat, 3 pt beyond it the hero
                float flatX = peak.x + side * (Bar.Drawing.BumpHalf + 20f);
                Assert.AreEqual(bottom ? Bar.Drawing.Room : Bar.Drawing.BarHeight, EdgeAt(flatX, bottom), 0.01f, "precondition: the edge is flat beside the bell");
                NoBar(box.xMin + flatX, box.yMin + (bottom ? Bar.Drawing.Room : Bar.Drawing.BarHeight) + rise * 3f, "beside the bell, over the flat edge");
                System.IO.File.WriteAllBytes(TestEvidence.PathFor("Premium/P3c", $"raised_bell_{position}_{mode}.png"), shot.EncodeToPNG());
                // - the bell zoomed x4 for the eye (the developer's sketch is compared on it)
                int px = Mathf.RoundToInt((cx - origin.x) / unit), py = shot.height - 1 - Mathf.RoundToInt((peakY - origin.y) / unit);
                int w = Mathf.RoundToInt((Bar.Drawing.BumpHalf * 2f + 40f) / unit), h = Mathf.RoundToInt(70f / unit);
                int x0 = Mathf.Clamp(px - w / 2, 0, shot.width - w), y0 = Mathf.Clamp(bottom ? py - h + Mathf.RoundToInt(16f / unit) : py - Mathf.RoundToInt(16f / unit), 0, shot.height - h);
                var zoom = new Texture2D(w * 4, h * 4, TextureFormat.RGBA32, false);
                for (int y = 0; y < h * 4; y++)
                    for (int x = 0; x < w * 4; x++)
                        zoom.SetPixel(x, y, shot.GetPixel(x0 + x / 4, y0 + y / 4));
                zoom.Apply();
                System.IO.File.WriteAllBytes(TestEvidence.PathFor("Premium/P3c", $"raised_bell_{position}_{mode}_zoom.png"), zoom.EncodeToPNG());
                Object.Destroy(zoom);
            }
            finally
            {
                Object.Destroy(shot);
                Object.Destroy(bare);
            }
        }

        // One case per option value: what each value draws, read off the running card
        private static IEnumerable<string> OptionValues() => new[]
        {
            "position=bottom", "position=top", "shape=floating", "shape=full_width", "fill=solid", "fill=glass", "fill=clear",
            "indicator=raised", "indicator=pill", "indicator=underline", "indicator=none", "chosen_icon=plain", "chosen_icon=filled",
            "labels=icon_and_text", "labels=icon", "labels=text", "labels=selected_only", "selected_color=accent", "selected_color=ink",
            "selected_color=group", "bold=on", "bold=off", "show=always", "show=after_hero", "hide=off", "hide=on",
        };

        [Ignore("redesign: the bar's option values rendered; the card onto the global tokens G1-G43, M2b")]
        [UnityTest]
        public IEnumerator EveryOptionValue_ChangesWhatTheVisitorSees([ValueSource(nameof(OptionValues))] string option)
        {
            string key = option.Split('=')[0], value = option.Split('=')[1];
            // - the indicator / chosen icon / labels / colour cases on the pill, so the chosen icon is in its own place to read
            bool onPill = key == "chosen_icon" || key == "bold" || key == "selected_color";
            yield return Open(b =>
            {
                if (onPill) b.indicator = CardOptions.NavBarIndicatorPill;
                switch (key)
                {
                    case "position": b.position = value; break;
                    case "shape": b.shape = value; break;
                    case "fill": b.fill = value; break;
                    case "indicator": b.indicator = value; break;
                    case "chosen_icon": b.chosen_icon = value; break;
                    case "labels": b.labels = value; break;
                    case "selected_color": b.selected_color = value; break;
                    case "bold":
                        b.bold_selected = value == "on";
                        // - the chosen icon in its own place, where its lines are measured
                        b.chosen_icon = CardOptions.NavBarChosenIconPlain;
                        break;
                    case "show": b.show = value; break;
                    case "hide": b.hide_on_scroll = value == "on" ? CardOptions.NavBarHideDown : CardOptions.NavBarHideNever; break;
                }
            });
            var sheet = Sheet.Root.worldBound;
            var chosen = Bar.Drawing.Items[Bar.Drawing.ChosenIndex];
            switch (option)
            {
                case "position=bottom":
                    Assert.AreEqual(NavBarView.ElementKey, Sheet.Slots.BottomKey);
                    Assert.Greater(Band.center.y, sheet.center.y, "at the bottom of the card");
                    break;
                case "position=top":
                    Assert.AreEqual(NavBarView.ElementKey, Sheet.Slots.TopKey, "in the top host");
                    Assert.Less(Band.center.y, sheet.center.y, "at the top of the card");
                    // - the chrome row is the X and the title's row (the Fade band runs on below it, fading out over what lies there)
                    Assert.GreaterOrEqual(Band.yMin, Mathf.Max(Sheet.CloseButton.worldBound.yMax, Stack.HeaderSlot.worldBound.yMax) - OnePixel,
                        "under the chrome row");
                    break;
                case "shape=floating":
                    Assert.AreEqual(sheet.width - 2f * (Band.xMin - sheet.xMin), Band.width, OnePixel, "inset the same on both sides");
                    Assert.Greater(Band.xMin - sheet.xMin, 4f);
                    break;
                case "shape=full_width":
                    Assert.AreEqual(sheet.width, Band.width, OnePixel, "edge to edge");
                    Assert.IsTrue(Bar.Drawing.PaintedPath.Any(c => c.Op == NavBarShapeRule.Op.Move && Mathf.Abs(c.P1.x) < 0.01f), "square corners: the path starts at x 0");
                    Assert.IsFalse(Bar.Drawing.PaintedShadow, "full width: no shadow");
                    break;
                case "fill=solid":
                    Assert.IsTrue(Bar.Drawing.PaintedShadow, "the shadow only under Solid");
                    Assert.AreEqual(1f, Bar.Drawing.PaintedFill.a, 0.01f, "opaque");
                    break;
                case "fill=glass":
                    Assert.IsFalse(Bar.Drawing.PaintedShadow, "no shadow under glass (it shows through as a grey haze)");
                    Assert.Less(Bar.Drawing.PaintedFill.a, 1f, "see-through");
                    Assert.IsTrue(Bar.Drawing.OverImage, "over the hero: white on dark glass");
                    AreSame(Theme(Bar.Root, "--ts-chrome-glass-hero"), Bar.Drawing.PaintedFill, "the dark glass over the hero");
                    yield return PastTheHero();
                    AreSame(Theme(Bar.Root, "--ts-navbar-glass"), Bar.Drawing.PaintedFill, "the bar's glass after it");
                    break;
                case "fill=clear":
                    Assert.IsFalse(Bar.Drawing.PaintedShadow);
                    Assert.AreEqual(0f, Bar.Drawing.PaintedFill.a, 0.001f, "transparent over the hero");
                    AreSame(Theme(Bar.Root, "--ts-on-scrim"), chosen.Label.resolvedStyle.color, "...its words white on the picture");
                    yield return PastTheHero();
                    AreSame(Theme(Bar.Root, "--ts-bar"), Bar.Drawing.PaintedFill, "solid after the hero");
                    break;
                case "indicator=raised":
                    Assert.Less(Highest, Bar.Drawing.Room - 1f, "the bump");
                    Assert.Less(Bar.Drawing.Disc.worldBound.yMin, Band.yMin, "the disc rides up past the edge");
                    break;
                case "indicator=pill":
                    Assert.AreEqual(Bar.Drawing.Room, Highest, 0.01f, "a flat edge");
                    Assert.AreEqual(DisplayStyle.Flex, Bar.Drawing.Pill.resolvedStyle.display, "the pill");
                    Assert.AreEqual(chosen.Button.worldBound.center.x, Bar.Drawing.Pill.worldBound.center.x, 1f, "...behind the chosen group");
                    Assert.AreEqual(DisplayStyle.None, Bar.Drawing.Underline.resolvedStyle.display);
                    break;
                case "indicator=underline":
                    Assert.AreEqual(Bar.Drawing.Room, Highest, 0.01f, "a flat edge");
                    Assert.AreEqual(DisplayStyle.Flex, Bar.Drawing.Underline.resolvedStyle.display, "the underline");
                    Assert.AreEqual(chosen.Button.worldBound.center.x, Bar.Drawing.Underline.worldBound.center.x, 1f, "...under the chosen group");
                    Assert.Greater(Bar.Drawing.Underline.worldBound.center.y, chosen.Label.worldBound.yMax - OnePixel, "...below its words");
                    break;
                case "indicator=none":
                    Assert.AreEqual(Bar.Drawing.Room, Highest, 0.01f, "a flat edge");
                    Assert.AreEqual(DisplayStyle.None, Bar.Drawing.Pill.resolvedStyle.display);
                    Assert.AreEqual(DisplayStyle.None, Bar.Drawing.Underline.resolvedStyle.display);
                    Assert.AreEqual(FontStyle.Bold, chosen.Label.resolvedStyle.unityFontStyleAndWeight, "still marked by its bolder words");
                    break;
                case "chosen_icon=plain":
                    Assert.AreEqual(DisplayStyle.None, Bar.Drawing.Disc.resolvedStyle.display, "no disc");
                    Assert.AreEqual(1f, chosen.Icon.resolvedStyle.opacity, 0.01f, "the chosen icon in its place");
                    break;
                case "chosen_icon=filled":
                    Assert.AreEqual(DisplayStyle.Flex, Bar.Drawing.Disc.resolvedStyle.display, "a filled disc");
                    Assert.AreEqual(chosen.Icon.worldBound.center.y, Bar.Drawing.Disc.worldBound.center.y, 1f, "...at the icon's own place");
                    Assert.AreEqual(chosen.Icon.worldBound.center.x, Bar.Drawing.Disc.worldBound.center.x, 1f);
                    Assert.Less(Bar.Drawing.Disc.worldBound.width, Bar.Drawing.BarHeight, "Filled's smaller disc, inside the bar");
                    break;
                case "labels=icon_and_text":
                    Assert.IsTrue(Bar.Drawing.Items.All(i => i.Label.resolvedStyle.display == DisplayStyle.Flex), "every word");
                    Assert.IsTrue(Bar.Drawing.Items.Where(i => i != chosen).All(i => i.Icon.resolvedStyle.display == DisplayStyle.Flex), "every icon");
                    break;
                case "labels=icon":
                    Assert.IsTrue(Bar.Drawing.Items.All(i => i.Label.resolvedStyle.display == DisplayStyle.None), "no words");
                    Assert.AreEqual(Bar.Drawing.BarHeight, Band.height, OnePixel, "the shorter bar (no row of words)");
                    break;
                case "labels=text":
                    Assert.IsTrue(Bar.Drawing.Items.All(i => i.Icon.resolvedStyle.display == DisplayStyle.None), "no icons");
                    Assert.IsTrue(Bar.Drawing.Items.All(i => i.Label.resolvedStyle.display == DisplayStyle.Flex), "every word");
                    Assert.AreEqual(DisplayStyle.Flex, Bar.Drawing.Disc.resolvedStyle.display, "Raised still rides its disc");
                    break;
                case "labels=selected_only":
                    Assert.AreEqual(DisplayStyle.Flex, chosen.Label.resolvedStyle.display, "the chosen group's words");
                    Assert.IsTrue(Bar.Drawing.Items.Where(i => i != chosen).All(i => i.Label.resolvedStyle.display == DisplayStyle.None), "...only");
                    break;
                case "selected_color=accent":
                    AreSame(Theme(Bar.Root, "--ts-accent"), chosen.Label.resolvedStyle.color, "the chosen words in the accent");
                    break;
                case "selected_color=ink":
                    AreSame(Theme(Bar.Root, "--ts-ink"), chosen.Label.resolvedStyle.color, "the chosen words in the ink");
                    AreSame(Theme(Bar.Root, "--ts-ink"), Bar.Drawing.Disc.resolvedStyle.backgroundColor, "...and the disc");
                    break;
                case "selected_color=group":
                    AreSame(Theme(Bar.Root, Bar.Entries[Bar.Drawing.ChosenIndex].Item.ColorToken), Bar.Drawing.Disc.resolvedStyle.backgroundColor, "the disc in the group's colour");
                    AreSame(Theme(Bar.Root, "--ts-ink"), chosen.Label.resolvedStyle.color, "...its words stay text colour");
                    break;
                case "bold=on":
                case "bold=off":
                    Assert.AreEqual(value == "on", Bar.Root.ClassListContains(TsNavBar.BoldClass));
                    // - the heavier stroke is pixels: the chosen icon's ink on the render, bold against plain
                    yield return CompareIconInk(value == "on");
                    break;
                case "show=always":
                    Assert.IsTrue(BottomShown, "there at rest, over the hero");
                    break;
                case "show=after_hero":
                    Assert.IsFalse(BottomShown, "at rest the hero is the screen: the bar waits");
                    yield return ScrollTo(Stack.HeaderView.HeroHeight * 0.7f);
                    Assert.IsTrue(BottomShown, "the hero scrolled away: the bar comes");
                    break;
                case "hide=off":
                case "hide=on":
                    yield return PastTheHero();
                    for (int i = 0; i < 3; i++)
                    {
                        // - real finger strokes down the card, inside the part of the stack a finger reaches
                        var reach = CardTestInput.ReachableStack(Sheet);
                        yield return CardTestInput.TouchDrag(Scroll.panel, new Vector2(reach.center.x, reach.yMax - 40f), new Vector2(0f, -reach.height * 0.3f));
                        if (value == "on" && !BottomShown) break;
                    }
                    yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                    Assert.AreEqual(value == "off", BottomShown, value == "on" ? "reading down: it slides away" : "off: it stays while reading down");
                    break;
            }
            yield return Save("option_" + key + "_" + value);
        }

        // The chosen icon's ink on the render: bold draws more of it than plain (both rendered, the same card, the same group)
        private IEnumerator CompareIconInk(bool boldNow)
        {
            int Ink(Texture2D t, RectInt r, Color ground)
            {
                int count = 0;
                for (int y = r.yMin; y < r.yMax; y++)
                    for (int x = r.xMin; x < r.xMax; x++)
                        if (((Vector4)t.GetPixel(x, y) - (Vector4)ground).magnitude > 0.25f) count++;
                return count;
            }
            Texture2D a = null, b = null;
            var icon = Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Icon;
            try
            {
                yield return ThemePixelSet.GrabStill("bold_" + boldNow, Sheet.Root, r => a = r);
                Bar.Root.EnableInClassList(TsNavBar.BoldClass, !boldNow);
                yield return null;
                yield return null;
                yield return ThemePixelSet.GrabStill("bold_" + !boldNow, Sheet.Root, r => b = r);
                var area = ThemePixelSet.ScreenRectOf(icon, a);
                var ground = a.GetPixel(area.xMin, area.yMin);
                int now = Ink(a, area, ground), other = Ink(b, area, ground);
                Assert.Greater(now + other, 0, "precondition: the icon draws pixels");
                if (boldNow) Assert.Greater(now, other * 1.1f, "bold draws heavier lines than plain (" + now + " vs " + other + " px)");
                else Assert.Less(now * 1.1f, other, "plain draws thinner lines than bold (" + now + " vs " + other + " px)");
            }
            finally
            {
                Bar.Root.EnableInClassList(TsNavBar.BoldClass, boldNow);
                if (a != null) Object.Destroy(a);
                if (b != null) Object.Destroy(b);
            }
        }

        [UnityTest]
        public IEnumerator RaisedAtTop_TheBumpHangsDown_TheDiscBelowTheBarsFoot()
        {
            ThemeController.SetPartOption(KitOptions.NavDepth.Name, "1"); // the bell's shape (the App's Deformation at +1); TearDown puts the default back
            yield return Open(b => b.position = CardOptions.NavBarTop);
            yield return PastTheHero();
            Assert.AreEqual(Bar.Drawing.BarHeight + Bar.Drawing.BumpHeight, Lowest, 0.01f, "the path's lowest point is the bump, its height below the bar's foot");
            Assert.AreEqual(0f, Highest, 0.01f, "...its top edge straight");
            Assert.AreEqual(Band.yMax + Bar.Drawing.BumpHeight, Bar.Drawing.Disc.worldBound.yMax, 1f, "the disc hangs in the bell, its foot the bell's lowest point");
            Assert.Greater(Bar.Drawing.Disc.worldBound.yMax, Band.yMax + 4f, "...below the bar's foot");
            Assert.AreEqual(Bar.Drawing.Items[Bar.Drawing.ChosenIndex].Button.worldBound.center.x, Bar.Drawing.Disc.worldBound.center.x, 1f, "...under the chosen group");
            yield return Save("raised_top_light_AfterTheHero");
        }

        [Ignore("redesign: the bar labels' contrast on every fill on the render; the card onto the global tokens G1-G43, M2b")]
        [UnityTest]
        public IEnumerator TheLabels_ReadAt7To1_OnTheRealRender_OnEveryFill_OverTheHeroAndAfterIt(
            [Values(CardOptions.NavBarBottom, CardOptions.NavBarTop)] string position, [Values("light", "dark")] string mode)
        {
            ThemeController.SetMode(mode);
            CardHost.Of(Session).CardSettings.container.reduce_motion = true;
            var report = new List<string>();
            float worst = float.MaxValue;
            string worstWhat = "";
            foreach (string fill in CardOptions.NavBarFills)
            {
                yield return Open(b =>
                {
                    b.position = position;
                    b.fill = fill;
                    // - Labels Text On The Chosen would leave words out: every word read
                    b.labels = CardOptions.NavBarLabelsIconAndText;
                });
                // - the push re-applies the wall's Default Mode: the mode measured is set after it, and proven
                ThemeController.SetMode(mode);
                yield return CardTestInput.UntilSettled(Sheet, 0.2f);
                Assert.AreEqual(mode, ThemeController.CurrentMode, "precondition: the card shows " + mode);
                foreach (bool overHero in new[] { true, false })
                {
                    if (!overHero) yield return PastTheHero();
                    else yield return ScrollTo(0f);
                    if (overHero && !Bar.Drawing.OverHero)
                    {
                        // - the Top bar lies on the hero only while the picture reaches past its foot: at the top of the card it does
                        Assert.Fail("precondition: at the top of the card the " + position + " bar lies on the hero (" + fill + ")");
                    }
                    Assert.AreEqual(overHero, Bar.Drawing.OverHero, "precondition: the bar is " + (overHero ? "" : "not ") + "over the hero");
                    string place = overHero ? "OverTheHero" : "AfterTheHero";
                    var labels = Bar.Drawing.Items.Select(i => i.Label).Where(l => l.resolvedStyle.display == DisplayStyle.Flex).ToList();
                    var colours = labels.ToDictionary(l => l, l => l.resolvedStyle.color);
                    Texture2D drawn = null, under = null;
                    try
                    {
                        yield return ThemePixelSet.GrabStill($"labels_{position}_{fill}_{mode}_{place}", null, r => drawn = r);
                        foreach (var l in labels) l.style.color = Color.clear;
                        yield return null;
                        yield return ThemePixelSet.GrabStill($"labels_under_{position}_{fill}_{mode}_{place}", null, r => under = r);
                        foreach (var l in labels)
                        {
                            var (ratio, worstPixel, inked) = ThemePixelSet.RingContrast(drawn, under, ThemePixelSet.ScreenRectOf(l, drawn), colours[l]);
                            Assert.Greater(inked, 0, "precondition: the words '" + l.text + "' draw pixels");
                            string role = l.parent.ClassListContains(TsNavBar.ChosenClass) ? "chosen" : "unchosen";
                            report.Add($"{position} {fill} {mode} {place} {role} '{l.text}': {ratio:0.00}:1 (worst {(Color32)worstPixel}, words {(Color32)colours[l]})");
                            if (ratio < worst) { worst = ratio; worstWhat = $"'{l.text}' {position} {fill} {mode} {place}"; }
                        }
                        System.IO.File.WriteAllBytes(TestEvidence.PathFor(Domain, $"labels_{position}_{fill}_{mode}_{place}.png"), drawn.EncodeToPNG());
                    }
                    finally
                    {
                        foreach (var l in labels) l.style.color = colours[l];
                        if (drawn != null) Object.Destroy(drawn);
                        if (under != null) Object.Destroy(under);
                    }
                }
            }
            // - one fresh file per case (a file appended run after run mixed old measurements with the new)
            System.IO.File.WriteAllText(TestEvidence.PathFor(Domain, $"labels_ratios_{position}_{mode}.txt"), string.Join("\n", report) + "\n");
            Assert.GreaterOrEqual(worst, Aaa, "every group's words keep 7:1 against what they are drawn over -- worst: " + worstWhat + "\n" + string.Join("\n", report));
        }

        // Deformation (App tab 1.2.4, TsNavBar.AppDepth) on the card's render at -1 / 0 / +1, Bottom and Top: the disc stands where it stands at +1 whatever the
        // depth; over the disc's centre the painted edge is at the depth's extreme -- the bell's peak (+1), the flat edge (0), the cradle's
        // trough (-1: the gap under the disc) -- with the bar's fill 3 pt inside it and no bar 3 pt outside (the disc hidden in both renders,
        // so the bar's own shape is read). Renders in TestEvidence/Premium/P3c/depth/
        [Ignore("redesign: the Deformation's edge shapes on the render; the card onto the global tokens G1-G43, M2b")]
        [UnityTest]
        public IEnumerator Deformation_OnTheCardsRender_ABellAFlatEdgeOrACradle_TheDiscNeverMoves([Values("bottom", "top")] string position)
        {
            Rect? discAtOne = null;
            foreach (float depth in new[] { 1f, 0f, -1f })
            {
                ThemeController.SetPartOption(KitOptions.NavDepth.Name, KitOption.Text(depth));
                yield return Open(b => b.position = position);
                yield return PastTheHero();
                bool bottom = position == CardOptions.NavBarBottom;
                Assert.AreEqual(depth, TsNavBar.AppDepth, 1e-4f, "precondition: the App tab's depth");
                Assert.AreEqual(DisplayStyle.Flex, Bar.Drawing.Disc.resolvedStyle.display, "precondition: the raised disc");
                var disc = Bar.Drawing.Disc.worldBound;
                discAtOne ??= disc;
                Assert.AreEqual(discAtOne.Value.y, disc.y, OnePixel, $"depth {depth}: the disc never moves");
                Assert.AreEqual(discAtOne.Value.center.x, disc.center.x, OnePixel);

                var box = Bar.Drawing.Surface.worldBound;
                float rise = Bar.Drawing.BumpHeight;
                Assert.AreEqual(NavBarShapeRule.EdgeRise(depth, Bar.Drawing.RaisedDiscRadius, CardTestInput.TokenPx("--ts-navbar-cradle-gap")), rise, 1e-3f, "the rule's rise");
                // - the edge over the disc's centre, in the bar's box (bottom: y down from the room; Top: mirrored), and which way is "out"
                float edge = bottom ? box.yMin + Bar.Drawing.Room - rise : box.yMin + Bar.Drawing.BarHeight + rise;
                float outward = bottom ? -1f : 1f;
                Texture2D shot = null, bare = null;
                Bar.Drawing.Disc.style.visibility = Visibility.Hidden;
                try
                {
                    yield return null;
                    yield return ThemePixelSet.GrabStill($"depth_{position}_{depth}", null, r => shot = r);
                    Bar.Drawing.Surface.style.visibility = Visibility.Hidden;
                    yield return null;
                    yield return ThemePixelSet.GrabStill($"depth_bare_{position}_{depth}", null, r => bare = r);
                    var origin = RuntimePanelUtils.ScreenToPanel(Bar.Root.panel, Vector2.zero);
                    float unit = ThemePixelSet.PanelUnitsPerPixel(Bar.Root);
                    Color At(Texture2D t, float x, float y) => t.GetPixel(Mathf.RoundToInt((x - origin.x) / unit), shot.height - 1 - Mathf.RoundToInt((y - origin.y) / unit));
                    float Off(Color a, Color b) => ((Vector4)a - (Vector4)b).magnitude;
                    var fill = Bar.Drawing.PaintedFill;
                    float cx = disc.center.x;
                    Assert.Less(Off(At(shot, cx, edge - outward * 3f), fill), 0.04f, $"{position} depth {depth}: 3 pt inside the edge, the bar's fill");
                    var outside = At(shot, cx, edge + outward * 3f);
                    Assert.IsTrue(Off(outside, At(bare, cx, edge + outward * 3f)) < 0.03f || Off(outside, fill) > 0.04f,
                        $"{position} depth {depth}: 3 pt outside the edge, no bar " + (Color32)outside);
                    System.IO.File.WriteAllBytes(TestEvidence.PathFor("Premium/P3c/depth", $"{position}_{depth:0}.png"), shot.EncodeToPNG());
                }
                finally
                {
                    Bar.Drawing.Disc.style.visibility = StyleKeyword.Null;
                    Bar.Drawing.Surface.style.visibility = StyleKeyword.Null;
                    if (shot != null) Object.Destroy(shot);
                    if (bare != null) Object.Destroy(bare);
                }
                yield return Save($"depth_{position}_{depth:0}", "Premium/P3c/depth");
            }
        }

        // Icon Colour on the render (the P3c review, second pass c), light and dark: Group (the default) -- every idle icon in its group's
        // -text tone, >= 4.5:1 against what it is drawn over on every fill after the hero (and Solid over it); each group chosen in turn (a
        // tap on it), its disc wears the group's colour and the disc's icon reads >= 4.5:1 on it; Accent / Neutral -- every idle icon in the
        // accent's text tone / the idle ink, >= 4.5:1. The labels' 7:1 is TheLabels_ReadAt7To1_... Renders in TestEvidence/Premium/P3c/icons/
        [Ignore("redesign: Icon Colour's contrast on every fill on the render; the card onto the global tokens G1-G43, M2b")]
        [UnityTest]
        public IEnumerator IconColour_EveryGroupsIconReadsOnEveryFill_AndEachChosenDiscWearsItsGroup_LightAndDark([Values("light", "dark")] string mode)
        {
            CardHost.Of(Session).CardSettings.container.reduce_motion = true;
            var report = new List<string>();
            float worst = float.MaxValue;
            string worstWhat = "";
            void Note(string what, float ratio)
            {
                report.Add($"{what}: {ratio:0.00}:1");
                if (ratio < worst) { worst = ratio; worstWhat = what; }
            }
            // - the idle icons: every option on Solid after the hero, Group on every fill (after the hero; Solid over it too)
            var cases = CardOptions.NavBarFills.Select(f => (Fill: f, Icons: CardOptions.NavBarIconGroup, OverHero: false))
                .Append((CardOptions.NavBarSolid, CardOptions.NavBarIconGroup, true))
                .Append((CardOptions.NavBarSolid, CardOptions.NavBarIconAccent, false))
                .Append((CardOptions.NavBarSolid, CardOptions.NavBarIconNeutral, false));
            foreach (var (fill, icons, overHero) in cases)
            {
                yield return Open(b => { b.fill = fill; b.icon_color = icons; b.labels = CardOptions.NavBarLabelsIconAndText; });
                ThemeController.SetMode(mode);
                yield return CardTestInput.UntilSettled(Sheet, 0.2f);
                Assert.AreEqual(mode, ThemeController.CurrentMode, "precondition: the card shows " + mode);
                if (!overHero) yield return PastTheHero();
                Assert.AreEqual(overHero, Bar.Drawing.OverHero, "precondition: the bar is " + (overHero ? "" : "not ") + "over the hero");
                var idle = Bar.Drawing.Items.Where(i => i.Index != Bar.Drawing.ChosenIndex && i.Icon.resolvedStyle.display == DisplayStyle.Flex).ToList();
                Assert.GreaterOrEqual(idle.Count, 3, "precondition: idle icons to read");
                Texture2D drawn = null, under = null;
                try
                {
                    yield return ThemePixelSet.GrabStill($"icons_{fill}_{icons}_{mode}_{overHero}", null, r => drawn = r);
                    foreach (var i in idle) i.Icon.style.visibility = Visibility.Hidden;
                    yield return null;
                    yield return ThemePixelSet.GrabStill($"icons_under_{fill}_{icons}_{mode}_{overHero}", null, r => under = r);
                    foreach (var i in idle)
                    {
                        string token = NavBarLookRule.IconToken(icons, Bar.Entries[i.Index].Item.ColorToken);
                        Color ink = Theme(Bar.Root, token);
                        var (ratio, _, inked) = ThemePixelSet.RingContrast(drawn, under, ThemePixelSet.ScreenRectOf(i.Icon, drawn), ink);
                        Assert.Greater(inked, 0, $"precondition: '{i.Label.text}''s icon draws in {token} ({fill}, {icons}, {mode})");
                        Note($"{mode} {fill} {icons}{(overHero ? " over the hero" : "")} '{i.Label.text}' icon ({token})", ratio);
                    }
                    System.IO.File.WriteAllBytes(TestEvidence.PathFor("Premium/P3c/icons", $"{fill}_{icons}_{mode}{(overHero ? "_over" : "")}.png"), drawn.EncodeToPNG());
                }
                finally
                {
                    foreach (var i in idle) i.Icon.style.visibility = StyleKeyword.Null;
                    if (drawn != null) Object.Destroy(drawn);
                    if (under != null) Object.Destroy(under);
                }
            }

            // - each group chosen in turn (Solid, the defaults): its disc in its group's colour, the disc's icon readable on it
            yield return Open(b => b.labels = CardOptions.NavBarLabelsIconAndText);
            ThemeController.SetMode(mode);
            yield return CardTestInput.UntilSettled(Sheet, 0.2f);
            yield return PastTheHero();
            for (int g = 0; g < Bar.Entries.Count; g++)
            {
                Assert.IsTrue(Bar.Tap(g), "precondition: group " + g + " takes a tap");
                yield return CardTestInput.UntilSettled(Sheet, 0.6f);
                yield return UntilSettled();
                if (Bar.Drawing.ChosenIndex != g) continue; // - a short last group whose landing marks the one before: read the groups it marks
                string colour = Bar.Entries[g].Item.ColorToken;
                AreSame(Theme(Bar.Root, colour), Bar.Drawing.Disc.resolvedStyle.backgroundColor, $"{mode}: group {g}'s disc in its colour");
                Color ink = Theme(Bar.Root, NavBarLookRule.InkOn(colour));
                Texture2D drawn = null, under = null;
                try
                {
                    yield return ThemePixelSet.GrabStill($"disc_{g}_{mode}", null, r => drawn = r);
                    Bar.Drawing.DiscIcon.style.visibility = Visibility.Hidden;
                    yield return null;
                    yield return ThemePixelSet.GrabStill($"disc_under_{g}_{mode}", null, r => under = r);
                    var (ratio, _, inked) = ThemePixelSet.RingContrast(drawn, under, ThemePixelSet.ScreenRectOf(Bar.Drawing.DiscIcon, drawn), ink);
                    Assert.Greater(inked, 0, "precondition: group " + g + "'s disc icon draws");
                    Note($"{mode} group {g} '{Bar.Drawing.Items[g].Label.text}' disc icon ({NavBarLookRule.InkOn(colour)} on {colour})", ratio);
                    System.IO.File.WriteAllBytes(TestEvidence.PathFor("Premium/P3c/icons", $"disc_{g}_{mode}.png"), drawn.EncodeToPNG());
                }
                finally
                {
                    Bar.Drawing.DiscIcon.style.visibility = StyleKeyword.Null;
                    if (drawn != null) Object.Destroy(drawn);
                    if (under != null) Object.Destroy(under);
                }
            }
            Assert.GreaterOrEqual(report.Count(r => r.Contains("disc icon")), 3, "precondition: discs of at least three groups read\n" + string.Join("\n", report));
            System.IO.File.AppendAllText(TestEvidence.PathFor("Premium/P3c/icons", "ratios.txt"), string.Join("\n", report) + "\n");
            Assert.GreaterOrEqual(worst, 4.5f, "every icon reads at 4.5:1 -- worst: " + worstWhat + "\n" + string.Join("\n", report));
        }

        [UnityTest]
        public IEnumerator AMergedGroupLandsOnEitherFamily_AndOffTakesTheBarAway()
        {
            yield return Open(b =>
            {
                b.items = new List<CardNavBarItem>
                {
                    new() { key = "group_1", families = new List<string> { BuiltInFamilies.Media, BuiltInFamilies.Guides },
                        label = new List<ScopeCell> { new ScopeCell("en", "Watch"), new ScopeCell("pt", "Ver") } },
                    new() { key = BuiltInFamilies.About, families = new List<string> { BuiltInFamilies.About } },
                };
            });
            Assert.AreEqual(2, Bar.Drawing.Items.Count, "the two groups the wall made");
            Assert.That(Bar.Drawing.Items[0].Label.text, Is.EqualTo("Watch").Or.EqualTo("Ver"), "the group's own words");
            string first = Sheet.Nav.Model.Targets.First(t =>
            {
                Sheet.Nav.TryGetEntry(t, out var e);
                return e.Family == BuiltInFamilies.Media || e.Family == BuiltInFamilies.Guides;
            });
            Assert.AreEqual(first, Bar.Entries[0].FirstTarget, "the merged group lands on the first block of either family");

            yield return Push(b => b.enabled = false);
            yield return CardTestInput.UntilSettled(Sheet, 0.4f);
            Assert.IsNull(Bar.Root.parent, "off: the bar is out of the card");
            Assert.IsFalse(Sheet.Root.ClassListContains(NavSlots.SheetBarBottomClass), "...and the stack's end no longer keeps clear of it");
        }

        // Sticky Action (_3.3 P3d; its matrix is NavBarRuleTests'): Automatic leaves the old sticky action out under the bottom bar -- no
        // footer, no action on the hero; Shown brings it back on the golden card's Sticky look, in the hero at the top of the card (alone
        // since DC-02, its words whole at 390 pt: the P4.3 / P4.4a findings) and as the pinned footer, saying the Show On Wall block's words
        // in each language (it has none of its own); a real tap on it shows the point on the wall: the card lowers, the selection stays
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

        // The card as the visitor sees it now -> TestEvidence/Premium/P2/<name>.png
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
