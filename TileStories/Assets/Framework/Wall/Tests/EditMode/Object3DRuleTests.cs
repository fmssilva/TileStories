// Object3DRule: size, face, class limits, view turn and idle spin.
// U-MD-3D-WORLD: real size (largest side), height, marker multiple; the back face on the wall; 20-60 % of the short side; cap 30 to the eye; one lap a token.
// Pure.
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class Object3DRuleTests
    {
        private static readonly Bounds Arch = new(new Vector3(0.05f, 0.3f, -0.02f), new Vector3(0.4f, 0.6f, 0.1f));

        [Test]
        public void Scale_RealSizeHeightAndMarkers_GiveTheSizesTheyPromise()
        {
            Assert.AreEqual(1f, Object3DRule.Scale(ModelSize.Largest(0f), Arch), 1e-5f, "size_m 0: the model's units are metres");
            Assert.AreEqual(1.2f, 0.6f * Object3DRule.Scale(ModelSize.Largest(1.2f), Arch), 1e-5f, "size_m 1.2: the largest side 1.2 m");
            Assert.AreEqual(0.3f, 0.6f * Object3DRule.Scale(ModelSize.Height(0.3f), Arch), 1e-5f, "30 cm tall");
            Assert.AreEqual(0.36f, 0.6f * Object3DRule.Scale(ModelSize.Markers(3f), Arch, 0.12f), 1e-5f, "3 x a 12 cm marker");
            Assert.AreEqual(1f, Object3DRule.Scale(ModelSize.Markers(3f), Arch, 0f), 1e-5f, "no marker size: its own metres");
            float flat = Object3DRule.Scale(ModelSize.Height(0.3f), new Bounds(Vector3.zero, new Vector3(1f, 0f, 1f)));
            Assert.IsFalse(float.IsInfinity(flat) || float.IsNaN(flat), "a flat model never divides by zero");
        }

        [Test]
        public void Face_IsTheBoxFrontOnTheWall_ItsBackFaceCentre()
        {
            Assert.AreEqual(new Vector2(0.8f, 1.2f), Object3DRule.Face(Arch, 2f));
            var c = Object3DRule.FaceCentre(Arch);
            Assert.AreEqual(Arch.center.x, c.x, 1e-6f);
            Assert.AreEqual(Arch.center.y, c.y, 1e-6f);
            Assert.AreEqual(Arch.max.z, c.z, 1e-6f, "+z goes into the wall: the box's max z is the face on it");
        }

        [Test]
        public void ClassScale_Keeps3DBetween20And60PercentOfTheShortSide()
        {
            var cls = WorldClasses.Of(WorldClasses.Object3D);
            Assert.AreEqual(30, cls.TurnCap, "the view's turn cap");
            Assert.AreEqual(1, Object3DRule.ClassScale(200, 400, cls), 1e-9, "50 %: kept");
            Assert.AreEqual(240.0 / 300, Object3DRule.ClassScale(300, 400, cls), 1e-9, "75 % comes down to 60 %");
            Assert.AreEqual(80.0 / 40, Object3DRule.ClassScale(40, 400, cls), 1e-9, "10 % goes up to 20 %");
            Assert.AreEqual(1, Object3DRule.ClassScale(300, 400, null), "no class: as it is");
        }

        [Test]
        public void ViewYaw_TurnsTheFaceToTheEye_WithinTheCap()
        {
            Assert.AreEqual(0f, Object3DRule.ViewYaw(new Vector3(0f, 0f, -2f), 30), 1e-4f, "straight in front: no turn");
            float right = Object3DRule.ViewYaw(new Vector3(1f, 0f, -2f), 30);
            Assert.AreEqual(-Mathf.Atan2(1f, 2f) * Mathf.Rad2Deg, right, 1e-3f, "an eye to the right: its angle");
            Assert.AreEqual(-right, Object3DRule.ViewYaw(new Vector3(-1f, 0f, -2f), 30), 1e-3f, "to the left: the other way");
            Assert.AreEqual(-30f, Object3DRule.ViewYaw(new Vector3(5f, 0f, -1f), 30), 1e-4f, "far to the side: the cap");
            Assert.AreEqual(0f, Object3DRule.ViewYaw(new Vector3(0f, 3f, 0f), 30), "right above: no turn");
            Assert.AreEqual(0f, Object3DRule.ViewYaw(new Vector3(1f, 0f, -2f), double.NaN), "no cap: no turn");
        }

        [Test]
        public void FrontOf_AnItemsOwnDepth_ElseTheFirstFloatingLayer_KeptInFrontAndWithinTheMax()
        {
            Assert.AreEqual(WorldDepth.FrontCm, WorldDepth.FrontOf(-1f), "-1: the framework's first floating layer");
            Assert.AreEqual(25f, WorldDepth.FrontOf(25f));
            Assert.AreEqual(0.24f, WorldDepth.FloatM(0, WorldDepth.FrontOf(25f)), 1e-5f, "the body 25 cm out less its lift");
            Assert.AreEqual(0f, WorldDepth.FloatM(0, WorldDepth.FrontOf(0f)), 1e-5f, "0: its back against the wall, never behind it");
            Assert.AreEqual(WorldDepth.MaxCm, WorldDepth.FrontOf(900f));
        }

        [Test]
        public void Spin_OneLapInTheToken_OnlyFloatingUntouchedWithMotion()
        {
            Assert.AreEqual(90f, Object3DRule.SpinDeg(7.5, 30), 1e-4f, "a quarter lap in a quarter of 30 s");
            Assert.AreEqual(0f, Object3DRule.SpinDeg(30, 30), 1e-4f, "one lap: back where it began");
            Assert.AreEqual(0f, Object3DRule.SpinDeg(5, 0), "no lap: still");
            Assert.AreEqual(30.0, KitTheme.Number(Object3DRule.LapToken), 1e-6, "the token: one lap in 30 s");
            Assert.IsTrue(Object3DRule.Spins(true, false, true));
            Assert.IsFalse(Object3DRule.Spins(false, false, true), "snapped: still");
            Assert.IsFalse(Object3DRule.Spins(true, true, true), "handled: the visitor's turn stays");
            Assert.IsFalse(Object3DRule.Spins(true, false, false), "Reduce motion: no idle spin");
        }
    }
}
