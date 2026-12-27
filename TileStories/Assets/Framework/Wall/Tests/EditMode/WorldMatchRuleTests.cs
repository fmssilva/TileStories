// WorldMatchRule: 3 point pairs, the 4th's error, the place's box, the data
// U-WC2-6: 3 pairs give back a picture's and a model's pose, a 4th pair's error in cm, too few or collinear = none; the w: box = the place's outline round the item at its aspect; a model's spot and size by its bounds (20 cm at scale 1 = 20 cm, centred); MediaWorld.match through the record writer (empty stays empty).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldMatchRuleTests
    {
        private static void Same(WorldMatch want, WorldMatch? got)
        {
            Assert.IsTrue(got.HasValue, "solved");
            Assert.Less(Vector3.Distance(want.Position, got.Value.Position), 1e-4f, "position");
            Assert.Less(Quaternion.Angle(want.Rotation, got.Value.Rotation), 0.01f, "turn");
            Assert.AreEqual(want.Scale, got.Value.Scale, 1e-4f, "scale");
        }

        [TestCase(0f, 0.6)]
        [TestCase(17f, 0.6)]
        [TestCase(-140f, 1.5)]
        public void Picture_PoseToPairsAndBack(float twistDeg, double aspect)
        {
            var pose = new WorldMatch(new Vector3(2.1f, -0.5f, 0f), Quaternion.AngleAxis(twistDeg, Vector3.forward), 0.35f);
            var pairs = WorldMatchRule.PicturePairs(pose, aspect);
            Assert.AreEqual(3, pairs.Count);
            CollectionAssert.AreEqual(new[] { 0f, 0f }, pairs[0].item, "top-left first");
            Same(pose, WorldMatchRule.Solve(pairs, aspect));
            var corners = WorldMatchRule.Corners(pose, aspect);
            Assert.AreEqual(0.35f, Vector3.Distance(corners[0], corners[1]), 1e-4f, "width");
            Assert.AreEqual((float)(0.35 * aspect), Vector3.Distance(corners[1], corners[2]), 1e-4f, "height at the picture's aspect");
        }

        [Test]
        public void Model_PoseToPairsAndBack()
        {
            var pose = new WorldMatch(new Vector3(-1.2f, 0.4f, 0.3f), Quaternion.Euler(10f, 40f, -25f), 1.7f);
            var box = new Bounds(new Vector3(0f, 0.25f, 0f), new Vector3(0.6f, 0.5f, 0.4f));
            var pairs = WorldMatchRule.ModelPairs(pose, box);
            Assert.AreEqual(3, pairs[0].item.Length, "a model's points are model-local metres");
            Same(pose, WorldMatchRule.Solve(pairs, 1.0));
        }

        [Test]
        public void FourthPair_OnlyMeasures_ItsErrorInCm()
        {
            const double aspect = 0.75;
            var pose = new WorldMatch(new Vector3(1f, -0.3f, 0f), Quaternion.AngleAxis(8f, Vector3.forward), 0.5f);
            var pairs = WorldMatchRule.PicturePairs(pose, aspect);
            Assert.IsNull(WorldMatchRule.ErrorCm(pairs, aspect), "3 pairs: no error to show");
            var far = pose.Apply(WorldMatchRule.Item(new[] { 1f, 1f }, aspect)) + new Vector3(0.01f, 0f, 0f);
            pairs.Add(new MediaMatch { item = new[] { 1f, 1f }, wall = new[] { far.x, far.y, far.z } });
            Assert.AreEqual(1.0, WorldMatchRule.ErrorCm(pairs, aspect).Value, 1e-3, "the 4th point 1 cm off");
            Same(pose, WorldMatchRule.Solve(pairs, aspect));
        }

        [Test]
        public void TooFewOrCollinear_NoMatch()
        {
            Assert.IsNull(WorldMatchRule.Solve(new List<MediaMatch>(), 1.0), "empty");
            var two = new List<MediaMatch>
            {
                new() { item = new[] { 0f, 0f }, wall = new[] { 0f, 0f, 0f } },
                new() { item = new[] { 1f, 0f }, wall = new[] { 1f, 0f, 0f } },
            };
            Assert.IsNull(WorldMatchRule.Solve(two, 1.0), "two pairs");
            two.Add(new MediaMatch { item = new[] { 0.5f, 0f }, wall = new[] { 0.5f, 0f, 0f } });
            Assert.IsNull(WorldMatchRule.Solve(two, 1.0), "three on one line");
            two.Add(new MediaMatch { item = new[] { 0f }, wall = new[] { 1f, 1f } });
            Assert.AreEqual(3, WorldMatchRule.Count(two), "a half-made pair does not count");
        }

        [TestCase(0.5, 0.30, 0.15)]
        [TestCase(2.0, 0.075, 0.15)]
        public void NoPoints_TheRealBox_ThePlacesOutlineRoundTheItem(double aspect, double wantW, double wantH)
        {
            var place = new POIData { id = "p" };
            place.regions = new List<WallShape>
            {
                new() { role = "outline", knots = new List<WallKnot> { new() { x = 100f, y = 20f }, new() { x = 140f, y = 20f }, new() { x = 140f, y = 35f }, new() { x = 100f, y = 35f } } },
                new() { role = "tile", knots = new List<WallKnot> { new() { x = 0f, y = 0f }, new() { x = 900f, y = 90f } } },
            };
            var box = WorldMatchRule.Box(place, new WallPlaneData { cm_per_unit = 1f }, aspect);
            Assert.IsTrue(box.HasValue);
            var c = WorldMatchRule.Corners(box.Value, aspect);
            Assert.AreEqual(wantW, Vector3.Distance(c[0], c[1]), 1e-4, "width: contained in the 40 x 15 cm outline");
            Assert.AreEqual(wantH, Vector3.Distance(c[1], c[2]), 1e-4, "height");
            var centre = (c[0] + c[2]) / 2f;
            Assert.AreEqual(1.2f, centre.x, 1e-4f, "centred along the wall (m)");
            Assert.AreEqual(-0.275f, centre.y, 1e-4f, "centred on the outline, y up");
            Assert.IsNull(WorldMatchRule.Box(new POIData { id = "q" }, null, aspect), "a place with no outline: no box (the marker's spot)");
        }

        [Test]
        public void AModel_ItsBoundsGiveItsSpotAndSize_20cmAtScale1_Is20cm_Centred()
        {
            var box = new Bounds(new Vector3(0f, 0.1f, 0f), new Vector3(0.2f, 0.2f, 0.2f));
            var pose = new WorldMatch(new Vector3(1f, -0.5f, 0f), Quaternion.identity, 1f);
            var m = WorldMatchRule.Solve(WorldMatchRule.ModelPairs(pose, box), 1.0);
            Assert.IsTrue(m.HasValue, "its 3 points solve");
            var size = WorldMatchRule.SizeM(m.Value, 1.0, box);
            Assert.AreEqual(0.2f, size.x, 1e-4f, "20 cm wide, not a unit square");
            Assert.AreEqual(0.2f, size.y, 1e-4f, "20 cm tall");
            var c = WorldMatchRule.Corners(m.Value, 1.0, box);
            Assert.AreEqual(0.2f, Vector3.Distance(c[0], c[1]), 1e-4f, "the front face's top edge");
            var centre = WorldMatchRule.Centre(m.Value, 1.0, box);
            Assert.AreEqual(1f, centre.x, 1e-4f, "centred on its bounds along the wall");
            Assert.AreEqual(-0.4f, centre.y, 1e-4f, "and up the wall");
            var item = new WorldItem { Kind = MediaKind.Model, Box = box, Fit = m };
            Assert.AreEqual(0.2f, item.SizeM.x, 1e-4f, "the laid piece takes the same size");
            var place = new POIData { id = "p", regions = new List<WallShape> { new() { role = "outline", knots = new List<WallKnot> { new() { x = 100f, y = 20f }, new() { x = 140f, y = 20f }, new() { x = 140f, y = 35f }, new() { x = 100f, y = 35f } } } } };
            var fit = WorldMatchRule.Box(place, new WallPlaneData { cm_per_unit = 1f }, 1.0, box);
            Assert.IsTrue(fit.HasValue);
            Assert.AreEqual(0.15f, WorldMatchRule.SizeM(fit.Value, 1.0, box).y, 1e-4f, "no points: the place's box holds its front face");
            var boxed = WorldMatchRule.Centre(fit.Value, 1.0, box);
            Assert.AreEqual(1.2f, boxed.x, 1e-4f);
            Assert.AreEqual(-0.275f, boxed.y, 1e-4f, "centred on the outline");
        }

        [Test]
        public void Data_MatchRoundTrips_PictureAndModel_EmptyStaysEmpty()
        {
            var picture = new MediaRecord { id = "m_a", kind = MediaRecordKinds.Picture, file = "images/a.jpg" };
            picture.world.w = "w:p";
            picture.world.match = WorldMatchRule.PicturePairs(new WorldMatch(new Vector3(1f, -0.2f, 0f), Quaternion.identity, 0.4f), 0.75);
            var model = new MediaRecord { id = "m_b", kind = MediaRecordKinds.Model, file = "models/b" };
            model.world.match = WorldMatchRule.ModelPairs(new WorldMatch(Vector3.one, Quaternion.Euler(0f, 30f, 0f), 1f), new Bounds(Vector3.zero, Vector3.one));
            foreach (var r in new[] { picture, model })
            {
                var back = JsonUtility.FromJson<MediaRecord>(CanonicalJsonWriter.RecordText(r, WallRegistrations.Media));
                Assert.AreEqual(JsonUtility.ToJson(r.world), JsonUtility.ToJson(back.world), r.kind + " round trip");
                Assert.AreEqual(3, back.world.match.Count);
            }
            var empty = new MediaRecord { id = "m_c", file = "images/c.jpg" };
            string text = CanonicalJsonWriter.RecordText(empty, WallRegistrations.Media);
            StringAssert.DoesNotContain("match", text, "an empty match is never written");
            Assert.AreEqual(0, JsonUtility.FromJson<MediaRecord>(text).world.match.Count, "empty stays empty");
        }
    }
}
