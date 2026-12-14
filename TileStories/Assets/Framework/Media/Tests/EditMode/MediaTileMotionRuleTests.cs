using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // MediaTileMotionRule (MD-156, 676): what moves in a Best of tile, the ring's path and fade, the subject's whole sweep.
    [Category("Media")]
    public class MediaTileMotionRuleTests
    {
        private static readonly Vector2 Tile = new(150f, 100f);

        [Test]
        public void AVideoLoops_A3DAnd360GetTheRing_APictureStaysStill_ByDefault()
        {
            Assert.AreEqual(MediaTileMotionRule.Motion.Loop, MediaTileMotionRule.Of(MediaRecordKinds.Video, null, false, false));
            Assert.AreEqual(MediaTileMotionRule.Motion.Ring, MediaTileMotionRule.Of(MediaRecordKinds.Model, null, false, false));
            Assert.AreEqual(MediaTileMotionRule.Motion.Ring, MediaTileMotionRule.Of(MediaRecordKinds.Panorama, null, false, false));
            Assert.AreEqual(MediaTileMotionRule.Motion.Still, MediaTileMotionRule.Of(MediaRecordKinds.Picture, null, false, false));
            Assert.AreEqual(MediaTileMotionRule.Motion.Still, MediaTileMotionRule.Of(MediaRecordKinds.Animation, null, false, false), "no painter yet (U-MD9b): still");
            Assert.AreEqual(MediaTileMotionRule.Motion.Loop, MediaTileMotionRule.Of(MediaRecordKinds.Animation, null, false, true));
        }

        [Test]
        public void ReduceMotion_OrTheKitsRowsOff_KeepEveryTileStill()
        {
            foreach (string kind in new[] { MediaRecordKinds.Video, MediaRecordKinds.Model, MediaRecordKinds.Panorama })
                Assert.AreEqual(MediaTileMotionRule.Motion.Still, MediaTileMotionRule.Of(kind, null, true, true), kind);
            var off = MediaKitRule.Resolve(new AppMediaDocument { gallery = { autoplay = "off", hand_demo = "off" } }, null);
            Assert.AreEqual(MediaTileMotionRule.Motion.Still, MediaTileMotionRule.Of(MediaRecordKinds.Video, off, false, true), "Autoplay Off");
            Assert.AreEqual(MediaTileMotionRule.Motion.Still, MediaTileMotionRule.Of(MediaRecordKinds.Model, off, false, true), "Hand demo Off");
        }

        [Test]
        public void TheRing_On3D_GoesLeftToRight_On360_RightToLeft_AtSixTenthsHigh_ThenFadesAndRests()
        {
            var start = MediaTileMotionRule.RingAt(MediaRecordKinds.Model, Tile, 0f);
            var mid = MediaTileMotionRule.RingAt(MediaRecordKinds.Model, Tile, 1.5f);
            var end = MediaTileMotionRule.RingAt(MediaRecordKinds.Model, Tile, 3f);
            Assert.AreEqual(0.25f * 150f, start.Position.x, 1e-3f);
            Assert.AreEqual(60f, start.Position.y, 1e-3f, "at six tenths of the height");
            Assert.AreEqual(0.465f * 150f, mid.Position.x, 1e-3f, "half way at 1.5 s (in-out ease)");
            Assert.AreEqual(0.68f * 150f, end.Position.x, 1e-3f);
            Assert.AreEqual((1f, 1f, 1f), (start.Opacity, mid.Opacity, end.Opacity), "whole while it drags");
            Assert.IsFalse(end.Done);
            var fading = MediaTileMotionRule.RingAt(MediaRecordKinds.Model, Tile, 3f + DemoHandRule.LiftS / 2f);
            Assert.AreEqual(0.5f, fading.Opacity, 1e-3f, "fades in the lift's time");
            var rest = MediaTileMotionRule.RingAt(MediaRecordKinds.Model, Tile, 4f);
            Assert.IsTrue(rest.Done);
            Assert.AreEqual(0f, rest.Opacity);
            Assert.AreEqual(end.Position.x, rest.Position.x, 1e-3f, "rests where it stopped: no snap back");
            var pan = MediaTileMotionRule.RingAt(MediaRecordKinds.Panorama, Tile, 3f);
            Assert.Less(pan.Position.x, MediaTileMotionRule.RingAt(MediaRecordKinds.Panorama, Tile, 0f).Position.x, "the 360's ring goes left");
        }

        // MD-676: the ring's path stays as built; the 3D sweeps DemoSweepDegrees from 0.0 s to 3.0 s centred on its entry view (m10_b_motion:
        // one flank, near front at 1.5 s, the other flank; the drag is sweep / sensitivity long, the visitor's sensitivity unchanged); the
        // 360 pans DemoPanDegrees and ends on its entry view, the scene following a leftward drag
        [Test]
        public void TheSubject_SweepsTheMockupsTurn_ThroughItsOwnDragMaths_TheRingPathUnchanged()
        {
            Assert.AreEqual((0.25f, 0.68f, 0.72f, 0.33f), (MediaTileMotionRule.ModelFrom.x, MediaTileMotionRule.ModelTo.x,
                MediaTileMotionRule.PanoramaFrom.x, MediaTileMotionRule.PanoramaTo.x), "the ring's path as built");
            Assert.AreEqual(0f, MediaTileMotionRule.Progress(MediaRecordKinds.Model, Tile, 0f), 1e-4f);
            Assert.AreEqual(0.5f, MediaTileMotionRule.Progress(MediaRecordKinds.Model, Tile, 1.5f), 1e-3f, "half way at 1.5 s (in-out ease)");
            float done = MediaTileMotionRule.Progress(MediaRecordKinds.Model, Tile, 3f);
            Assert.AreEqual(1f, done, 1e-4f);
            var turned = MediaTileMotionRule.Turn(TurntableState.Start, done);
            var first = MediaTileMotionRule.Turn(TurntableState.Start, 0f);
            Assert.AreEqual(MediaTileMotionRule.DemoSweepDegrees, Mathf.DeltaAngle(first.Yaw, turned.Yaw), 0.5f, "45 degrees from 0.0 s to 3.0 s");
            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, MediaTileMotionRule.Turn(TurntableState.Start, 0.5f).Yaw), 1e-3f, "the entry view at 1.5 s");
            Assert.AreEqual(0.3f, TurntableRule.DegreesPerPoint, 1e-6f, "the visitor's sensitivity is untouched");
            Assert.AreEqual(TurntableRule.Drag(first, new Vector2(MediaTileMotionRule.DemoSweepDegrees / TurntableRule.DegreesPerPoint, 0f),
                TurntableRule.DegreesPerPoint).Yaw, turned.Yaw, 1e-4f, "the real drag maths: a 150 pt drag");
            Assert.AreEqual(1f, MediaTileMotionRule.Progress(MediaRecordKinds.Panorama, Tile, 3f), 1e-4f, "the 360's progress grows as its ring goes left");
            var from = MediaTileMotionRule.Pan(PanoramaViewState.Start, 0f, 100f);
            Assert.AreEqual(-MediaTileMotionRule.DemoPanDegrees, Mathf.DeltaAngle(0f, from.Yaw), 1e-3f, "the door at the right third at 0.0 s");
            Assert.AreEqual(0f, Mathf.DeltaAngle(0f, MediaTileMotionRule.Pan(PanoramaViewState.Start, 1f, 100f).Yaw), 1e-3f,
                "a leftward drag turns the view right, ending on the entry view (the door in the middle)");
        }

        // The gallery (U-MD4b p1b step 5): a video or painted animation loops, a 3D or 360 turns and keeps turning, Reduce Motion = still
        [Test]
        public void InGallery_VideoLoops_ModelAndPanoramaTurn_ReduceMotionStill()
        {
            Assert.AreEqual(MediaTileMotionRule.Motion.Loop, MediaTileMotionRule.InGallery(MediaRecordKinds.Video, false, false));
            Assert.AreEqual(MediaTileMotionRule.Motion.Turn, MediaTileMotionRule.InGallery(MediaRecordKinds.Model, false, false));
            Assert.AreEqual(MediaTileMotionRule.Motion.Turn, MediaTileMotionRule.InGallery(MediaRecordKinds.Panorama, false, false));
            Assert.AreEqual(MediaTileMotionRule.Motion.Still, MediaTileMotionRule.InGallery(MediaRecordKinds.Animation, false, false), "no painter yet");
            Assert.AreEqual(MediaTileMotionRule.Motion.Loop, MediaTileMotionRule.InGallery(MediaRecordKinds.Animation, false, true));
            Assert.AreEqual(MediaTileMotionRule.Motion.Still, MediaTileMotionRule.InGallery(MediaRecordKinds.Picture, false, true));
            foreach (string kind in new[] { MediaRecordKinds.Video, MediaRecordKinds.Model, MediaRecordKinds.Panorama })
                Assert.AreEqual(MediaTileMotionRule.Motion.Still, MediaTileMotionRule.InGallery(kind, true, true), kind + ": Reduce Motion");
        }

        [Test]
        public void Turning_GoesOnAtTurnDegreesPerSecond()
        {
            var start = TurntableState.Start;
            float one = MediaTileMotionRule.Turning(start, 1f).Yaw - start.Yaw;
            float two = MediaTileMotionRule.Turning(start, 2f).Yaw - start.Yaw;
            Assert.AreEqual(MediaTileMotionRule.TurnDegreesPerSecond, Mathf.Abs(one), 0.01f, "one second turns TurnDegreesPerSecond");
            Assert.AreEqual(2f * one, two, 0.01f, "and keeps turning");
        }
    }
}
