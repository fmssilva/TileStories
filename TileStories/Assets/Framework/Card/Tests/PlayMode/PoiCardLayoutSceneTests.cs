using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Phase B of step 13 on the REAL LivingRoomScene with real taps.
    // real drags and a (_3.2 section 6.1, the accordion and tabs layouts) real Escape, and the card's REAL owners (the video owner over a stand-in picture device, as in
    // every video scene test). The layout is pushed through the live seam, as the POI Editor's Layout row does. Asserted on the stack, the
    [Category("Card")]
    public class PoiCardLayoutSceneTests : SearchSceneFixture
    {
        protected const string Lamp = "lamp";

        protected const string LampMilitary = "lamp_military";

        protected PoiCardSheetView Sheet => Card.Sheet;

        protected BlockStackView Stack => Sheet.Stack;

        protected NavController Nav => Sheet.Nav;

        protected ScrollView Scroll => Stack.Scroll;

        protected FamilyPagerNavView Pager => Sheet.Slots.TopView as FamilyPagerNavView;

        protected float OnePixel => Sheet.Layer.panel.visualTree.layout.height / Screen.height;

        protected ManualVideoOutput _videoOut;

        protected MediaVideoService _video;

        protected BackgroundSafeInput _backgroundInput;

        protected Keyboard _keyboard;

        [UnitySetUp]
        public IEnumerator UseAStandInPictureDevice()
        {
            _videoOut = new ManualVideoOutput();
            _video = new MediaVideoService(_videoOut, () => Card.Media);
            Card.UseVideoService(_video);
            Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);
            yield break;
        }

        [UnityTearDown]
        public IEnumerator LetTheStandInsGo()
        {
            _video.CardClosed();
            _videoOut.Release();
            if (_keyboard != null) InputSystem.RemoveDevice(_keyboard);
            _keyboard = null;
            _backgroundInput?.Dispose();
            _backgroundInput = null;
            yield break;
        }

        protected IEnumerator UseNavigation(Action<CardNavigationSettings> edit)
        {
            var copy = ConfigCopy();
            edit(copy.card_settings.navigation);
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        protected IEnumerator OpenFull(string poi)
        {
            if (SelectionEventBus.CurrentPoiId != poi)
            {
                SelectionEventBus.Clear();
                yield return CardTestInput.UntilSettled(Card.Sheet);
                SelectionEventBus.Select(poi);
                yield return CardTestInput.UntilSettled(Card.Sheet);
            }
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "precondition: the card rests at full");
            float rest = Sheet.Stops.HeightOf(Sheet.Stop);
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - rest) > OnePixel; frame++) yield return null;
            Assert.AreEqual(rest, Sheet.Root.layout.height, OnePixel, "precondition: the sheet rests at its full height");
        }

        protected IEnumerator InViewAndStill(VisualElement target)
        {
            Rect last = default;
            int still = 0;
            for (int frame = 0; frame < 240 && still < 3; frame++)
            {
                var reach = CardTestInput.ReachableStack(Sheet);
                if (!reach.Contains(target.worldBound.center))
                    Scroll.scrollOffset = new Vector2(0f, Scroll.scrollOffset.y + target.worldBound.center.y - reach.center.y);
                yield return null;
                var now = target.worldBound;
                still = now == last && CardTestInput.ReachableStack(Sheet).Contains(now.center) ? still + 1 : 0;
                last = now;
            }
            Assert.IsTrue(CardTestInput.ReachableStack(Sheet).Contains(target.worldBound.center),
                "precondition: " + target.name + " is inside the reachable part of the card: " + target.worldBound + " in " + CardTestInput.ReachableStack(Sheet));
        }

        protected IEnumerator TapRow(string key)
        {
            var row = Stack.CompactRowOf(key);
            Assert.IsNotNull(row, "precondition: " + key + " is drawn as a compact row");
            yield return InViewAndStill(row.Toggle);
            yield return CardTestInput.Tap(row.Toggle.panel, row.Toggle.worldBound.center);
            yield return CardTestInput.Settle(0.2f);
        }

        protected IEnumerator ShowSection(int index)
        {
            Assert.IsNotNull(Pager, "precondition: the top slot holds the Family Pager");
            if (Sheet.Slots.Top.ClassListContains(CardChromeView.TopHiddenClass)) yield return CardTestInput.PastTheHero(Sheet);
            Assert.IsFalse(Sheet.Slots.Top.ClassListContains(CardChromeView.TopHiddenClass), "precondition: the strip shows (offset "
                + Scroll.scrollOffset.y + ", hero bottom " + Sheet.Stack.HeaderView?.HeroBottom() + ")");
            for (int step = 0; step < Nav.Model.Sections.Count && Pager.CurrentIndex != index; step++)
            {
                var arrow = Pager.CurrentIndex < index ? Pager.Next : Pager.Previous;
                yield return CardTestInput.Tap(arrow.panel, arrow.worldBound.center);
                for (int frame = 0; frame < 600 && Nav.IsJumping; frame++) yield return null;
                Assert.IsFalse(Nav.IsJumping, "the jump came to rest");
                yield return CardTestInput.Settle(0.3f);
            }
            Assert.AreEqual(index, Pager.CurrentIndex, "the pager reached section " + index);
        }

        protected IEnumerator PressEscape()
        {
            if (_keyboard == null)
            {
                _backgroundInput = new BackgroundSafeInput();
                _keyboard = BackgroundSafeInput.AddEnabled<Keyboard>();
            }
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.Escape));
            yield return null;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return CardTestInput.Settle(0.3f);
        }

        protected int SectionIndex(string family) => Nav.Model.Sections.ToList().FindIndex(s => s.Key == family);

        [UnityTest]
        public IEnumerator Accordion_EveryTargetIsAnEmptyRow_ARealTapOpensOne_OneAtATimeClosesTheOther_AndEscapeFoldsItBeforeTheSheetMoves()
        {
            yield return UseNavigation(nav => { nav.layout = CardOptions.LayoutAccordion; nav.accordion_one_open = true; });
            yield return OpenFull(Lamp);
            var targets = Nav.Model.Targets;
            Assert.Greater(targets.Count, 1, "precondition: The Lamp has targets enough to open one and then another (it has " + targets.Count + ")");
            foreach (string key in targets)
            {
                Assert.IsNotNull(Stack.CompactRowOf(key), key + ": a row");
                Assert.IsNull(Stack.ViewOfBlock(key), key + ": no view");
                Assert.AreEqual(0, Stack.HeldMediaOf(key), key + ": no file");
            }
            foreach (string whole in new[] { "block_15", "block_16" })
                Assert.IsNotNull(Stack.ViewOfBlock(whole), whole + ": the sources, no target, stay whole");

            yield return TapRow("block_40");
            Assert.IsTrue(Stack.IsExpanded("block_40"), "the real tap opened it");
            Assert.IsNotNull(Stack.ViewOfBlock("block_40"), "its view is bound");
            Assert.Greater(Stack.HeldMediaOf("block_40"), 0, "and its picture loaded");

            var textRow = Stack.CompactRowOf("block_2");
            yield return InViewAndStill(textRow.Toggle);
            float before = textRow.Toggle.worldBound.yMin;
            yield return CardTestInput.Tap(textRow.Toggle.panel, textRow.Toggle.worldBound.center);
            yield return CardTestInput.Settle(0.3f);
            Assert.IsTrue(Stack.IsExpanded("block_2"), "the second row opened");
            Assert.IsFalse(Stack.IsExpanded("block_40"), "and the first closed for it");
            CollectionAssert.AreEqual(new[] { "block_2" }, Stack.OpenRows, "exactly one row open");
            Assert.AreEqual(0, Stack.HeldMediaOf("block_40"), "the closed row's files given back");
            Assert.AreEqual(before, textRow.Toggle.worldBound.yMin, OnePixel, "the tapped row kept its place on the screen (no auto-scroll)");

            yield return PressEscape();
            Assert.IsFalse(Stack.IsExpanded("block_2"), "Escape folded the open row");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "and the card stayed at full");
            yield return PressEscape();
            Assert.AreEqual(SheetStopRule.Stop.Half, Sheet.Stop, "nothing open: the next Escape lowers the card");
        }

        [Ignore("redesign: the Family Pager as the top slot with the bar off; the kept navigation elements' rebuild after the pilot, M12a")]
        [UnityTest]
        public IEnumerator Tabs_WithTheBarOffAndNeitherBar_UsesTheFamilyPager_AndACardWithNothingToSwitchBetweenScrolls()
        {
            yield return UseNavigation(nav =>
            {
                nav.layout = CardOptions.LayoutTabs;
                nav.top = CardOptions.NavNone;
                nav.bottom = CardOptions.NavNone;
                nav.bar.enabled = false;
            });
            yield return OpenFull(Lamp);
            Assert.AreEqual(BuiltInNavElements.FamilyPager, Sheet.Slots.TopKey, "tabs with no bar: the top slot holds the Family Pager");
            Assert.AreEqual(CardOptions.LayoutTabs, Sheet.Layout.Effective);
            int stories = SectionIndex(BuiltInFamilies.Stories);
            Assert.Greater(stories, 0, "precondition: Stories is not the first section, so the pager has to move");
            yield return ShowSection(stories);
            Assert.AreEqual(stories, Sheet.Layout.ShownSection, "and its arrows switch sections");
            foreach (string key in Nav.Model.Sections[stories].Targets) Assert.IsFalse(Stack.IsParked(key), key + " of the shown section is drawn");
            foreach (string key in Nav.Model.Sections[0].Targets) Assert.IsTrue(Stack.IsParked(key), key + " of the first section is set aside");

            yield return OpenFull(LampMilitary);
            Assert.IsFalse(Nav.Model.ShowsNavigation, "precondition: Lamp - Military is under Show Navigation From");
            Assert.AreEqual(CardOptions.LayoutScroll, Sheet.Layout.Effective, "nothing to switch between: it scrolls");
            foreach (string key in Nav.Model.Targets) Assert.IsFalse(Stack.IsParked(key), key + " is not set aside");

            yield return OpenFull(Lamp);
            yield return UseNavigation(nav => nav.layout = CardOptions.LayoutScroll);
            foreach (string key in Nav.Model.Targets)
            {
                Assert.IsFalse(Stack.IsParked(key), key + " back");
                Assert.IsNotNull(Stack.ViewOfBlock(key), key + " drawn whole again");
            }
        }
    }
}
