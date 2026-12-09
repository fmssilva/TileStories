using System;
using System.Collections;
using System.Collections.Generic;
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
    // The Guide in the card (U-DC7; DC-97, DC-20, DC-44, DC-79) on the REAL scene with real taps:
    //   - Half: no bar, no Locate pin; once the guide's panel's head is out of view (U-DC8, DC-44), the Avatar button M floats at the sheet's
    //     bottom left; a tap runs the Guide action ("menu") for the place
    //   - Full: the bar's first item is the Guide, drawn with the Avatar S inside the lit item; a tap on it runs "menu"; no floating button,
    //     no Locate pin; the section items follow it
    // The app's action registry is the test's spy (PoiCardHost.Actions), so a tap is counted, never a real guide panel.
    [Category("Card")]
    public class PoiCardGuideButtonSceneTests : SearchSceneFixture
    {
        private const string Painting = "painting";

        private PoiCardSheetView Sheet => Card.Sheet;
        private NavBarView Bar => Sheet.Slots.Bar;
        private Func<ActionRegistry> _shippedActions;
        private readonly List<ActionContext> _runs = new();

        [UnitySetUp]
        public IEnumerator SpyOnTheGuideAction()
        {
            _shippedActions = PoiCardHost.Actions;
            _runs.Clear();
            var spy = new ActionRegistry();
            spy.Register(new ActionDef(CardNavBarSettings.GuideAction, "Guide", "guide", "main_bar_guide", c => { _runs.Add(c); return true; },
                scopes: new[] { ActionScope.App, ActionScope.Card }));
            PoiCardHost.Actions = () => spy;
            yield break;
        }

        [UnityTearDown]
        public IEnumerator PutTheAppsActionsBack()
        {
            PoiCardHost.Actions = _shippedActions;
            yield return CardTestInput.EffectsDone();
        }

        private IEnumerator Open(SheetStopRule.Stop stop)
        {
            // - the framework's bar (its defaults: the Guide item, no Locate) over the shipped wall
            var copy = ConfigCopy();
            copy.card_settings.navigation.bar = new CardNavBarSettings();
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.3f);
            if (!Sheet.IsOpen || Card.ShownPoiId != Painting) SelectionEventBus.Select(Painting);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Sheet.SetStop(stop);
            yield return CardTestInput.UntilSettled(Card.Sheet, 0.6f);
            yield return CardTestInput.UntilStill(Sheet);
            yield return CardTestInput.EffectsDone();
            Assert.IsTrue(Sheet.IsOpen && Sheet.Stop == stop, "precondition: The Painting's card at " + stop);
        }

        private static IEnumerator Tap(VisualElement e) => CardTestInput.Tap(e.panel, e.worldBound.center);

        [UnityTest]
        public IEnumerator AtHalf_NoBarNoPin_TheAvatarMFloatsBottomLeft_ATapRunsTheGuide()
        {
            yield return Open(SheetStopRule.Stop.Half);
            var guide = Sheet.Guide;
            // - DC-44 (U-DC8): while the guide's panel after the hero shows its head, no floating Guide; scrolled past it, the Guide floats
            if (Sheet.HeroPiece != null)
            {
                Assert.IsTrue(Sheet.HeroPieceHeadInView, "precondition: the guide's panel's head peeks at Half");
                Assert.IsFalse(guide.IsShown, "no floating Guide while the panel's head shows");
                Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Sheet.HeroPiece.layout.yMax + 200f);
                for (int i = 0; i < 6; i++) yield return null;
            }
            Assert.IsFalse(Sheet.Locate.IsShown, "no Locate pin (DC-79)");
            Assert.IsTrue(Bar == null || Bar.Root.resolvedStyle.display == DisplayStyle.None || Bar.Root.worldBound.height <= 0f
                || !Sheet.Root.worldBound.Overlaps(Bar.Root.worldBound), "no bar at Half");
            Assert.IsTrue(guide.IsShown, "the Guide floats at Half");
            Rect b = guide.Button.worldBound, screen = Sheet.Layer.panel.visualTree.worldBound;
            Assert.AreEqual(AvatarBadgeRule.M, guide.Button.Size, "the Avatar button M");
            Assert.Less(b.center.x, screen.width * 0.25f, "at the left: " + b + " on " + screen);
            Assert.Greater(b.center.y, screen.height * 0.75f, "at the bottom: " + b + " on " + screen);
            Assert.LessOrEqual(b.yMax, screen.yMax, "wholly on screen");
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(b.width, b.height), "a whole touch target: " + b);
            yield return CardGalleryChecks.Render("Card_udc7_half_guide");

            yield return Tap(guide.Button);
            Assert.AreEqual(1, _runs.Count, "a real tap ran the Guide action");
            Assert.AreEqual(Painting, _runs[0].Place, "for the card's place");
            Assert.AreEqual("card", _runs[0].Host);
        }

        [UnityTest]
        public IEnumerator AtFull_TheBarsFirstItemIsTheGuide_LitWithTheAvatarS_ATapRunsIt_NoFloatNoPin()
        {
            yield return Open(SheetStopRule.Stop.Full);
            Assert.IsNotNull(Bar, "precondition: the bar at Full");
            Assert.AreEqual(1, Bar.Actions.Count, "one action item");
            Assert.AreEqual(CardNavBarSettings.GuideAction, Bar.Actions[0].Action, "the Guide");
            Assert.AreEqual(Bar.Actions.Count + Bar.Entries.Count, Bar.Drawing.Items.Count, "then the sections");
            Assert.AreEqual(0, Bar.Drawing.HighlightIndex, "the Guide item is the lit one");
            Assert.AreSame(Bar.Drawing.Hi, Bar.Guide.parent, "the avatar sits in the lit item");
            Assert.AreEqual(AvatarBadgeRule.S, Bar.Guide.Size, "the Avatar button S");
            Assert.AreEqual(DisplayStyle.Flex, Bar.Guide.resolvedStyle.display);
            Assert.IsFalse(Sheet.Guide.IsShown, "no floating Guide while the bar holds it");
            Assert.IsFalse(Sheet.Locate.IsShown, "no Locate pin (DC-79)");
            yield return CardGalleryChecks.Render("Card_udc7_full_bar_guide");

            // - DC-43 (U-DC8): with the guide's panel in view the item only focuses its field (GuidePanelPlacesTests); out of view it runs
            if (Sheet.HeroPiece != null)
            {
                Sheet.Stack.Scroll.scrollOffset = new Vector2(0f, Sheet.HeroPiece.layout.yMax + 200f);
                for (int i = 0; i < 6; i++) yield return null;
                Assert.IsFalse(Sheet.HeroPieceHeadInView, "precondition: the panel scrolled away");
            }
            yield return Tap(Bar.Drawing.Items[0].Button);
            Assert.AreEqual(1, _runs.Count, "a real tap on the Guide item ran the Guide action");
            Assert.AreEqual(Painting, _runs[0].Place);
        }
    }
}
