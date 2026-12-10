// AzuPlacement (DC-194, DC-195, DC-157, DC-172, LY2-06): sits on the picture's top edge nearest the detail, never over the corners or
// words, turned inward at the picture's corner; no sit_on or no free edge: stands at the screen edge on the thing's side; no room: stays;
// Premium and Reduce Motion stay (look).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Guide")]
    public class AzuPlacementTests
    {
        // A phone 390 wide; the card's top row ends at 120, its foot starts at 700; a picture 350 x 200 at y 300
        private static AzuScene Scene(Rect corners, List<Rect> words = null, List<Rect> obstacles = null, float top = 120f, float bottom = 700f) => new AzuScene
        {
            Picture = new Rect(20f, 300f, 350f, 200f), Corners = corners, Words = words ?? new List<Rect>(), Obstacles = obstacles ?? new List<Rect>(),
            Top = top, Bottom = bottom, Left = 0f, Right = 390f,
        };

        private static Rect Grow(Rect r, float by) => new Rect(r.x - by, r.y - by, r.width + 2f * by, r.height + 2f * by);

        [Test]
        public void Sits_OnTheTopEdgeNearestTheDetail_OnlyTheLegsOverThePicture()
        {
            var corners = new Rect(200f, 380f, 40f, 40f);
            var spot = AzuPlacement.Place(Scene(corners), true);
            Assert.AreEqual(AzuSpotKind.Sit, spot.Kind);
            Assert.AreEqual(MascotContract.SitOn, spot.Pose);
            Assert.AreEqual(corners.center.x, spot.Box.center.x, 0.01f, "right above the detail");
            float feet = spot.Box.yMin + AzuPlacement.FeetAt * spot.Box.height;
            Assert.AreEqual(300f + AzuPlacement.LegsPt, feet, 0.01f, "the hips on the edge: 22 pt of legs over the picture");
            Assert.LessOrEqual(AzuPlacement.OverPicture(spot, new Rect(20f, 300f, 350f, 200f)), 440f + 0.5f, "DC-194: ~440 pt² over the picture");
        }

        [Test]
        public void NeverOverTheCornersOrWords_SlidesAlongTheEdge()
        {
            // - the detail high on the picture: straight above it the legs would cover its corners
            var corners = new Rect(200f, 306f, 40f, 30f);
            var spot = AzuPlacement.Place(Scene(corners), true);
            Assert.AreEqual(AzuSpotKind.Sit, spot.Kind);
            Assert.IsFalse(AzuPlacement.Body(spot.Box).Overlaps(Grow(corners, AzuPlacement.Gap)), "never over the corners");
            // - a heading's words right above the edge where he would sit
            var words = new List<Rect> { new Rect(150f, 250f, 120f, 22f) };
            spot = AzuPlacement.Place(Scene(new Rect(200f, 380f, 40f, 40f), words), true);
            Assert.AreEqual(AzuSpotKind.Sit, spot.Kind);
            Assert.IsFalse(AzuPlacement.Body(spot.Box).Overlaps(Grow(words[0], AzuPlacement.Gap)), "0 lines covered");
            Assert.That(spot.Box.xMin >= 276f - 0.01f || spot.Box.xMax <= 144f + 0.01f, "the nearest free point past the words: " + spot.Box);
        }

        [Test]
        public void NearThePicturesCorner_HeTurnsInward()
        {
            var right = AzuPlacement.Place(Scene(new Rect(330f, 380f, 30f, 30f)), true);
            Assert.AreEqual(AzuSpotKind.Sit, right.Kind);
            Assert.IsTrue(right.Mirror, "at the right corner he faces left, into the picture (the stills face right)");
            var left = AzuPlacement.Place(Scene(new Rect(30f, 380f, 30f, 30f)), true);
            Assert.IsFalse(left.Mirror, "at the left corner he faces right");
        }

        [Test]
        public void NoSitOn_StandsAtTheScreenEdgeOnTheThingsSide_LookingAndPointing()
        {
            var corners = new Rect(280f, 380f, 40f, 40f);
            var spot = AzuPlacement.Place(Scene(corners), false);
            Assert.AreEqual(AzuSpotKind.Stand, spot.Kind);
            Assert.AreEqual(MascotContract.Point, spot.Pose);
            Assert.Greater(spot.Box.xMax, 390f, "a share of him past the right edge");
            Assert.AreEqual(390f + AzuPlacement.Width * AzuPlacement.StandOut, spot.Box.xMax, 0.01f);
            Assert.IsTrue(spot.Mirror, "on the right he turns back toward the thing");
            Assert.AreEqual(corners.center.y, spot.Box.center.y, 0.01f, "at the thing's height");
            var left = AzuPlacement.Place(Scene(new Rect(60f, 380f, 40f, 40f)), false);
            Assert.Less(left.Box.xMin, 0f, "the thing on the left: the left edge");
            Assert.IsFalse(left.Mirror);
        }

        [Test]
        public void TheTopRowAndTheFootAreObstacles_NoFreeEdge_Stands_NoRoom_Stays()
        {
            // - LY2-06: the edge under the card's top row (phone landscape): no sit, he stands beside the picture
            var corners = new Rect(200f, 380f, 40f, 40f);
            var spot = AzuPlacement.Place(Scene(corners, top: 290f), true);
            Assert.AreEqual(AzuSpotKind.Stand, spot.Kind, "the top row covers the edge's free height");
            Assert.GreaterOrEqual(AzuPlacement.Body(spot.Box).yMin, 290f, "never over the top row");
            // - the foot's pieces are obstacles too
            var foot = new List<Rect> { new Rect(0f, 360f, 390f, 340f) };
            spot = AzuPlacement.Place(Scene(corners, obstacles: foot), false);
            Assert.AreEqual(AzuSpotKind.Stand, spot.Kind);
            Assert.IsFalse(AzuPlacement.Body(spot.Box).Overlaps(foot[0]), "never over the foot");
            // - words down the whole band at both edges: no room, he stays in his button
            var wall = new List<Rect> { new Rect(0f, 120f, 390f, 580f) };
            Assert.AreEqual(AzuSpotKind.Stay, AzuPlacement.Place(Scene(corners, wall), true).Kind);
        }

        [Test]
        public void PremiumAndReduceMotion_Stay_TheCellByStyle()
        {
            Assert.AreEqual(AzuPlacement.Walk, AzuPlacement.OnCard(null, "playful"), "Playful walks by default");
            Assert.AreEqual(AzuPlacement.Look, AzuPlacement.OnCard(null, "premium"), "Premium looks by default");
            var cells = new List<ScopeCell> { new ScopeCell("theme:premium", "walk"), new ScopeCell("theme:playful", "look") };
            Assert.AreEqual(AzuPlacement.Walk, AzuPlacement.OnCard(cells, "premium"), "the author's cell wins");
            Assert.AreEqual(AzuPlacement.Look, AzuPlacement.OnCard(cells, "playful"));
            Assert.IsTrue(AzuPlacement.Walks(AzuPlacement.Walk, false));
            Assert.IsFalse(AzuPlacement.Walks(AzuPlacement.Look, false), "Premium: the Mini looks");
            Assert.IsFalse(AzuPlacement.Walks(AzuPlacement.Walk, true), "Reduce Motion: no walk");
        }

        [Test]
        public void ADropOverWords_SlidesToTheNearestFreeSpot()
        {
            var words = new List<Rect> { new Rect(20f, 520f, 350f, 60f) };
            var drop = new Rect(150f, 530f, AzuPlacement.Width, AzuPlacement.Height);
            var free = AzuPlacement.Free(drop, Scene(new Rect(200f, 380f, 40f, 40f), words));
            Assert.IsTrue(free.Out);
            Assert.IsFalse(AzuPlacement.Body(free.Box).Overlaps(Grow(words[0], AzuPlacement.Gap)), "off the words");
            Assert.Less(Vector2.Distance(free.Box.position, drop.position), 120f, "the nearest free spot, not a far one");
            var clear = new Rect(150f, 610f, AzuPlacement.Width, AzuPlacement.Height);
            Assert.AreEqual(clear, AzuPlacement.Free(clear, Scene(new Rect(200f, 380f, 40f, 40f), words)).Box, "a free drop stays where it is");
        }

        [Test]
        public void TheButtonLooksTowardTheThing_TheCometsStopOnItsSide()
        {
            var button = new Rect(20f, 760f, 44f, 44f);
            Assert.IsFalse(AzuPlacement.LooksLeft(button, new Vector2(300f, 400f)), "the thing to the right: no mirror");
            Assert.IsTrue(AzuPlacement.LooksLeft(new Rect(300f, 760f, 44f, 44f), new Vector2(100f, 400f)));
            Assert.AreEqual(0f, AzuPlacement.ShowAt(button, button.center + Vector2.down * 100f), 1e-4f, "straight up: the top");
            Assert.AreEqual(0.25f, AzuPlacement.ShowAt(button, button.center + Vector2.right * 100f), 1e-4f, "right: a quarter turn");
            Assert.AreEqual(0.75f, AzuPlacement.ShowAt(button, button.center + Vector2.left * 100f), 1e-4f, "left: three quarters");
        }
    }
}
