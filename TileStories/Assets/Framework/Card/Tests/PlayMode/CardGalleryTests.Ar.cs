// The ar family in the card gallery: show_on_wall and place_in_ar.
// show_on_wall: a real tap lowers the card to its peek; its neighbours are the nearest points, a tap selects one.
// place_in_ar (Q9 of U-MD-3D-WORLD): the button and its notes; no world here, so a tap lays nothing (the piece: PoiCardPlaceInArSceneTests).
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Services;
using TileStories.Wall;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    public partial class CardGalleryTests
    {
        [UnityTest]
        public IEnumerator ShowOnWall_ARealTapLowersTheCardToPeek_TheNeighboursAreTheNearestPoints_AndATapOnOneSelectsIt()
        {
            SelectionEventBus.ResetState();
            ShowOnWallBlockView view = null;
            yield return ShowBlock("show_on_wall_button_short", v => view = (ShowOnWallBlockView)v);
            Assert.AreEqual("Show me where it is", view.ButtonLabel.text, "the card strings' words");
            Assert.AreEqual(0, view.Neighbours.Count, "the button look names no neighbours");
            Assert.IsFalse(CardTestInput.IsShown(view.NeighboursRow, view.Root));
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(view.Button.worldBound.width, view.Button.worldBound.height), "the button is a tap target >= 44 px");
            Assert.AreEqual(SheetStopRule.Stop.Full, _harness.Sheet.Stop, "the entry opens at full");
            yield return ScrollAndTap(view.Button);
            yield return CardTestInput.Settle();
            Assert.AreEqual(SheetStopRule.Stop.Peek, _harness.Sheet.Stop, "the card dropped to its peek so the wall shows");
            Assert.IsTrue(_harness.Sheet.IsOpen, "...and stays open");

            yield return ShowBlock("show_on_wall_with_neighbours_short", v => view = (ShowOnWallBlockView)v);
            CollectionAssert.AreEqual(new[] { "near_a", "near_b", "near_c" }, view.Neighbours.Select(n => n.PoiId).ToList(), "nearest first, three at most");
            Assert.AreEqual("The chapel of Saint George with its bell tower and the old cemetery", view.Neighbours[2].Title.text);
            Assert.AreEqual("Also nearby", view.Caption.text);
            foreach (var n in view.Neighbours)
            {
                var touch = n.Button is TsPressable p ? p.TouchBound : n.Button.worldBound;
                Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(touch.width, touch.height), "a neighbour is a tap target >= 44 px (its pill + its hit strips): " + touch.size);
            }
            yield return ScrollAndTap(view.Neighbours[1].Button);
            Assert.AreEqual("near_b", SelectionEventBus.CurrentPoiId, "a real tap on a neighbour selected it through the selection bus");
            SelectionEventBus.ResetState();
        }

        [UnityTest]
        public IEnumerator PlaceInAr_TheButtonFollowsTheWall_ATapWithNoWorldLaysNothing_AndNotLocalisedTheButtonIsDisabledWithWhy()
        {
            var placement = _harness.ArPlacementService;
            var wall = _harness.ArWall;
            wall.IsLocalised = true;
            PlaceInArBlockView view = null;
            yield return ShowBlock("place_in_ar_button_short", v => view = (PlaceInArBlockView)v);
            Assert.AreEqual("See it here in 3D", view.ButtonLabel.text, "the card strings' words");
            Assert.IsTrue(view.Button.enabledInHierarchy, "localised: the button works");
            Assert.IsFalse(CardTestInput.IsShown(view.Note, view.Root), "localised: no line why not");
            Assert.IsFalse(view.IsPlaced, "nothing placed: the button places");
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(view.Button.worldBound.width, view.Button.worldBound.height), "the button is a tap target >= 44 px");
            yield return Render("Card_place_in_ar_localised");

            yield return ScrollAndTap(view.Button);
            yield return CardTestInput.Settle();
            Assert.IsNull(placement.Placed, "no world in the gallery: nothing laid");
            Assert.IsFalse(view.IsPlaced);
            Assert.AreEqual(SheetStopRule.Stop.Full, _harness.Sheet.Stop, "...and the card stays where it is");

            wall.IsLocalised = false;
            yield return CardTestInput.Settle();
            Assert.IsFalse(view.Button.enabledInHierarchy, "not localised: the button is disabled");
            Assert.IsTrue(CardTestInput.IsShown(view.Note, view.Root), "...and a line says why");
            Assert.AreEqual("Point the camera at the wall first, then place it.", view.Note.text);
            Assert.GreaterOrEqual(CardTestInput.Contrast(view.Note.resolvedStyle.color, CardTestInput.EffectiveBackground(view.Note)),
                UIAccessibility.MinRatioNormalText, "the line why reads");
            Assert.GreaterOrEqual(CardTestInput.Contrast(view.ButtonLabel.resolvedStyle.color, CardTestInput.EffectiveBackground(view.ButtonLabel)),
                UIAccessibility.MinRatioNormalText, "the disabled button's words still read");
            yield return Render("Card_place_in_ar_not_localised");
            yield return ScrollAndTap(view.Button);
            yield return CardTestInput.Settle();
            Assert.IsNull(placement.Placed, "a tap on the disabled button places nothing");
            wall.IsLocalised = true;
            yield return CardTestInput.Settle();
            Assert.IsTrue(view.Button.enabledInHierarchy, "the wall found again: the button works again");

            yield return ShowBlock("place_in_ar_button_long", v => view = (PlaceInArBlockView)v);
            Assert.AreEqual("Stand the tiled arch here in front of you, life size, and walk around it", view.ButtonLabel.text, "the authored Button Label wins");
            var card = _harness.Sheet.Root.worldBound;
            Assert.LessOrEqual(view.Button.worldBound.xMax, card.xMax + 0.5f, "the button stays inside the card");
            Assert.GreaterOrEqual(view.ButtonLabel.worldBound.xMin, view.Button.worldBound.xMin - 0.5f, "the words start inside the button");
            Assert.LessOrEqual(view.ButtonLabel.worldBound.xMax, view.Button.worldBound.xMax + 0.5f, "the words end inside the button");
            var oneLine = view.ButtonLabel.MeasureTextSize(view.ButtonLabel.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
            Assert.Greater(oneLine.x, view.ButtonLabel.contentRect.width, "precondition: the words are wider than the button");
            Assert.GreaterOrEqual(view.ButtonLabel.contentRect.height, oneLine.y * 1.8f, "so they wrap onto more lines");
        }
    }
}
