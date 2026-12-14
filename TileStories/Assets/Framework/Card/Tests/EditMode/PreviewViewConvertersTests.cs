using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // The Card's one converter per owner from a record's MediaView (MD-467) and Card's EquirectRule on Media's one equirect maths (MD-458,
    // 473): the numbers stay what they were before the rule delegated (the old formulas, inline, are the reference)
    [Category("Card")]
    public class PreviewViewConvertersTests
    {
        [Test]
        public void TurntableFrom_TakesYawPitchAndTheZoomFactor_InsideTheLimits()
        {
            var s = TurntableRule.From(new MediaView { has_view = true, yaw = 30f, pitch = 10f, zoom = 1.5f });
            Assert.AreEqual((30f, 10f, 1.5f, 0f), (s.Yaw, s.Pitch, s.Zoom, s.IdleSeconds));
            Assert.AreEqual(1f, TurntableRule.From(new MediaView { has_view = true }).Zoom, "zoom 0 = 1");
            Assert.AreEqual(3f, TurntableRule.From(new MediaView { zoom = 9f }).Zoom, "clamped to the turntable's 3");
            Assert.AreEqual(80f, TurntableRule.From(new MediaView { pitch = 89f }).Pitch, "pitch stops short of the pole");
            Assert.AreEqual(TurntableState.Start.Zoom, TurntableRule.From(null).Zoom, "no view: the framework's start");
            Assert.AreEqual(10f, TurntableRule.From(new MediaView { yaw = 370f }).Yaw, 1e-4f, "yaw wraps");
        }

        [Test]
        public void PanoramaFrom_TakesYawPitch_AndTheFieldOfViewNarrowsByTheZoom()
        {
            var s = PanoramaViewRule.From(new MediaView { has_view = true, yaw = 40f, pitch = -5f });
            Assert.AreEqual((40f, -5f, PanoramaViewState.DefaultFov), (s.Yaw, s.Pitch, s.Fov), "zoom 0 = 1: the default field");
            Assert.AreEqual(PanoramaViewState.DefaultFov / 1.4f, PanoramaViewRule.From(new MediaView { zoom = 1.4f }).Fov, 1e-4f);
            Assert.AreEqual(PanoramaViewRule.MinFov, PanoramaViewRule.From(new MediaView { zoom = 4f }).Fov, "clamped to 40");
            Assert.AreEqual(PanoramaViewRule.MaxFov, PanoramaViewRule.From(new MediaView { zoom = 0.5f }).Fov, "clamped to 100");
            Assert.AreEqual(PanoramaViewState.DefaultFov, PanoramaViewRule.From(null).Fov);
        }

        // The rule as it was before it read Media's angles
        private static Vector3 OldDirectionOf(float u, float v)
        {
            float yaw = (u - 0.5f) * 2f * Mathf.PI, pitch = (v - 0.5f) * Mathf.PI, c = Mathf.Cos(pitch);
            return new Vector3(Mathf.Sin(yaw) * c, Mathf.Sin(pitch), Mathf.Cos(yaw) * c);
        }

        private static Vector2 OldUvOf(Vector3 direction)
        {
            var d = direction.normalized;
            return new Vector2(0.5f + Mathf.Atan2(d.x, d.z) / (2f * Mathf.PI), 0.5f + Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f)) / Mathf.PI);
        }

        [Test]
        public void EquirectRule_KeepsItsNumbers_AcrossThePicture()
        {
            for (float u = 0f; u <= 1.0001f; u += 0.05f)
                for (float v = 0f; v <= 1.0001f; v += 0.05f)
                {
                    var now = EquirectRule.DirectionOf(u, v);
                    Assert.AreEqual(0f, (now - OldDirectionOf(u, v)).magnitude, 2e-5f, "direction at u " + u + " v " + v);
                }
            for (float u = 0.02f; u < 1f; u += 0.05f)
                for (float v = 0.02f; v < 1f; v += 0.05f)
                {
                    var d = OldDirectionOf(u, v);
                    var now = EquirectRule.UvOf(d);
                    Assert.AreEqual(OldUvOf(d).x, now.x, 2e-5f, "u at " + u + ", " + v);
                    Assert.AreEqual(OldUvOf(d).y, now.y, 2e-5f, "v at " + u + ", " + v);
                }
        }
    }
}
