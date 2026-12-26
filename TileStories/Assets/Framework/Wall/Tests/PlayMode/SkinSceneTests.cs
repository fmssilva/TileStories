// The skin's animated parts keep a still form under Reduce motion.
// On the Panorama wall (U-WC2-7): the light round a piece's frame runs when motion plays and stands still under Reduced; the edge light's helper is Still and its glow steady;
// a laid piece under Reduced appears in place, so its flight trail draws nothing. Each frame: photos framed, the chosen one in gold, a model never.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class SkinSceneTests : PanoramaWorldFixture
    {
        private (MotionLevel Level, bool Cut) _motion;

        [UnitySetUp]
        public IEnumerator KeepMotion()
        {
            _motion = (ThemeController.Motion, ThemeController.ReduceCut);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator PutBackMotion()
        {
            ThemeController.SetMotion(_motion.Level, _motion.Cut);
            if (WorldStatesDemo.TurnedAway) WorldStatesDemo.TurnAway(_session, false);
            Layer?.Chosen.Clear();
            yield return null;
        }

        private IEnumerator Frames()
        {
            yield return Reset();
            SkinDemo.Show(_session, SkinDemo.Part.Frame);
            yield return Until(() => WorldStatesDemo.AtOncePieces.Count == 3 && WorldStatesDemo.AtOncePieces.All(p => p != null && !p.Flying && !p.Settling));
            yield return Wait(0.3f);
        }

        [UnityTest]
        public IEnumerator FrameLight_RunsWithMotion_StandsStillUnderReduced()
        {
            ThemeController.SetMotion(MotionLevel.Follow, false);
            yield return Frames();
            var pieces = WorldStatesDemo.AtOncePieces.Where(p => p != null).ToList();
            Assert.IsTrue(pieces.All(p => p.Body.FrameVertices > 0), "every laid photo wears its frame: " + string.Join(", ", pieces.Select(p => p.Body.FrameVertices)));
            var heads = pieces.Select(p => p.Body.FrameHead).ToList();
            Assert.AreEqual(heads.Count, heads.Distinct().Count(), "each piece's light at its own place on the lap");
            yield return Wait(0.6f);
            Assert.IsTrue(pieces.Zip(heads, (p, h) => !Mathf.Approximately(p.Body.FrameHead, h)).All(m => m), "the light runs when motion plays");

            ThemeController.SetMotion(MotionLevel.Reduced, false);
            yield return null;
            yield return null;
            heads = pieces.Select(p => p.Body.FrameHead).ToList();
            yield return Wait(0.6f);
            Assert.IsTrue(pieces.Zip(heads, (p, h) => Mathf.Approximately(p.Body.FrameHead, h)).All(m => m), "Reduced: the light stands where it is");
            Assert.IsTrue(pieces.All(p => p.Body.FrameVertices > 0), "Reduced keeps the frame, only the run stops");
        }

        [UnityTest]
        public IEnumerator FrameOfTheChosenPiece_IsTheGoldOne_AndAModelHasNone()
        {
            yield return Frames();
            var chosen = Layer.Active;
            Assert.IsNotNull(chosen, "precondition: the last laid piece is the chosen one");
            var other = WorldStatesDemo.AtOncePieces.First(p => p != null && p != chosen);
            Assert.Greater(chosen.Body.FrameVertices, 0, "the chosen piece framed");
            Assert.Greater(other.Body.FrameVertices, 0, "the others framed");
            var gold = ShowFrameRule.Piece(true);
            var glass = ShowFrameRule.Piece(false);
            Assert.AreNotEqual(gold.LineTop, glass.LineTop, "the chosen frame's outline is the CTA one");
            Assert.Greater(gold.Glow.a, 0f, "the chosen frame glows gold");
            Assert.AreEqual(0f, glass.Glow.a, "a plain frame has no glow");
            Assert.IsTrue(WorldMediaRule.Framed(new Data.MediaWorld(), false), "a photo or video: framed by default");
            Assert.IsFalse(WorldMediaRule.Framed(new Data.MediaWorld(), true), "a 3D model: no frame by default (§20i)");
        }

        [UnityTest]
        public IEnumerator EdgeLight_IsStillUnderReduced()
        {
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            yield return Reset();
            SkinDemo.Show(_session, SkinDemo.Part.Edge);
            HelperHandle turn = null;
            yield return Until(() => (turn = Helpers.Live.FirstOrDefault(h => !h.Disposed && h.Part<EdgeIndicatorView>() is { Side: not EdgeSide.None })) != null, 6f);
            Assert.IsNotNull(turn, "precondition: the panel's chevron at the edge shown");
            Assert.AreEqual(HelperPace.Still, turn.Pace, "Reduced: the run and its edge light are the still form");
            var edge = turn.Part<EdgeIndicatorView>();
            float glow = edge.GlowAlpha;
            yield return Wait((float)Helpers.Timing.Pulse * 0.5f);
            Assert.AreEqual(glow, edge.GlowAlpha, 1e-3f, "Reduced: the edge light does not pulse");
        }

        [UnityTest]
        public IEnumerator Trail_DrawsNothingUnderReduced_ThePieceAppearsInPlace()
        {
            ThemeController.SetMotion(MotionLevel.Reduced, false);
            yield return Reset();
            var piece = SkinDemo.Show(_session, SkinDemo.Part.Trail).FirstOrDefault();
            Assert.IsNotNull(piece, "precondition: a piece laid");
            for (int i = 0; i < 4; i++) yield return null;
            Assert.IsFalse(piece.Flying, "Reduced: no flight");
            var trail = piece.View.Trail;
            Assert.IsTrue(trail == null || trail.Path.Count == 0 || trail.Drawn <= 0f, "Reduced: no trail drawn");
        }
    }
}
