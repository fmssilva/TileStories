using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // MediaTileMotionRule (MD-156): what moves in a Best of tile, the ring's path and fade.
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

        [Test]
        public void TheSubject_FollowsTheRing_ThroughItsOwnDragMaths()
        {
            float dragged = MediaTileMotionRule.Dragged(MediaRecordKinds.Model, Tile, 3f);
            Assert.AreEqual((0.68f - 0.25f) * 150f, dragged, 1e-3f);
            var turned = MediaTileMotionRule.Turn(TurntableState.Start, dragged);
            Assert.AreEqual(TurntableRule.Drag(TurntableState.Start, new Vector2(dragged, 0f), TurntableRule.DegreesPerPoint).Yaw, turned.Yaw, 1e-4f);
            Assert.AreEqual(dragged * 0.3f, turned.Yaw, 1e-3f);
            float panned = MediaTileMotionRule.Dragged(MediaRecordKinds.Panorama, Tile, 3f);
            Assert.Less(panned, 0f);
            var view = MediaTileMotionRule.Pan(PanoramaViewState.Start, panned, 100f);
            Assert.AreEqual(Mathf.Repeat(-panned * PanoramaViewState.DefaultFov / 100f, 360f), view.Yaw, 1e-3f, "the scene follows the ring");
        }
    }
}
