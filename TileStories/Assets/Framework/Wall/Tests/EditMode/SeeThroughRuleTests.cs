// SeeThroughRule: who offers See through, where a point of the piece lands.
// U-WC2-6b: a picture, then and now (a picture) or an animation with a spot (w:) and Encaixar; video, audio, 3D, 360, Flutuar, no spot: none;
// At is the bilinear on the spot's corners (the 3-point fit's 4th pair lands where its wall point is).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class SeeThroughRuleTests
    {
        private static MediaRecord Record(string kind, string w = "w:painting", string verb = "") =>
            new MediaRecord { id = "m", kind = kind, world = new MediaWorld { w = w, verb = verb } };

        [Test]
        public void ItIsOffered_ByTheKindsThatFitTheirPlace_WithASpot_AndSnapped()
        {
            foreach (string kind in new[] { "", MediaRecordKinds.Picture, MediaRecordKinds.Animation })
                Assert.IsTrue(SeeThroughRule.Offers(Record(kind)), "offered: '" + kind + "'");
            foreach (string kind in new[] { MediaRecordKinds.Video, MediaRecordKinds.Audio, MediaRecordKinds.Model, MediaRecordKinds.Panorama })
                Assert.IsFalse(SeeThroughRule.Offers(Record(kind)), "never: " + kind);
            Assert.IsFalse(SeeThroughRule.Offers(Record(MediaRecordKinds.Picture, "")), "no spot: no key");
            Assert.IsFalse(SeeThroughRule.Offers(Record(MediaRecordKinds.Picture, "w:painting", MediaWorldVerbs.Float)), "Flutuar: no key");
            Assert.IsFalse(SeeThroughRule.Offers(null), "no record");
        }

        [Test]
        public void APoint_LandsOnTheBilinearOfTheCorners_The4thPairWhereItsWallPointIs()
        {
            var corners = new[] { new Vector3(0, 1, 0), new Vector3(2, 1, 0), new Vector3(2, 0, 0), new Vector3(0, 0, 0) };
            Assert.AreEqual(new Vector3(1f, 0.5f, 0f), SeeThroughRule.At(corners, 0.5f, 0.5f), "the centre");
            Assert.AreEqual(corners[2], SeeThroughRule.At(corners, 1f, 1f), "bottom right");
            Assert.AreEqual(Vector3.zero, SeeThroughRule.At(new Vector3[0], 0.5f, 0.5f), "no corners");

            const double aspect = 0.75;
            var match = new List<MediaMatch>
            {
                new() { item = new[] { 0f, 0f }, wall = new[] { 1f, 2f } },
                new() { item = new[] { 1f, 0f }, wall = new[] { 1.8f, 2f } },
                new() { item = new[] { 0f, 1f }, wall = new[] { 1f, 1.4f } },
                new() { item = new[] { 0.25f, 0.5f }, wall = new[] { 1.2f, 1.7f } },
            };
            var fit = WorldMatchRule.Solve(match, aspect);
            Assert.IsTrue(fit.HasValue, "solved");
            var at = SeeThroughRule.At(WorldMatchRule.Corners(fit.Value, aspect), 0.25f, 0.5f);
            double error = Vector3.Distance(at, WorldMatchRule.Wall(match[3].wall)) * 100.0;
            Assert.LessOrEqual(error, WorldMatchRule.ErrorCm(match, aspect).Value + 0.01, "the cut: no further than the fit's own 4th-pair error");
            Assert.Less(error, 0.5, "an exact fit lands within half a centimetre");
        }
    }
}
