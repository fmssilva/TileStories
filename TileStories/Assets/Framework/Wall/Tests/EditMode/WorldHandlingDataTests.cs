// app/world.json › handling: defaults, wall over app, round trip.
// The visitor's pose is session only: WorldDocument never carries it. Empty = the framework's values (HandlingLimits.Default).
using NUnit.Framework;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldHandlingDataTests
    {
        [Test]
        public void Empty_IsTheFrameworksDefaults()
        {
            var l = WorldClassResolver.HandlingOf(new WorldDocument(), new AppWorldDocument());
            var d = HandlingLimits.Default;
            Assert.AreEqual(0.25, l.SizeMin, 1e-6);
            Assert.AreEqual(4, l.SizeMax, 1e-6);
            Assert.AreEqual(15, l.DegPerCm, 1e-6);
            Assert.AreEqual(0.3, l.InertiaS, 1e-6);
            Assert.AreEqual(75, l.TiltMax, 1e-6);
            Assert.AreEqual(10, l.MagnetCm, 1e-6);
            Assert.AreEqual(10, l.MagnetTwist, 1e-6);
            Assert.AreEqual(3, l.MagnetTilt, 1e-6);
            Assert.AreEqual(0.1, l.MagnetScale, 1e-6);
            Assert.AreEqual(2, l.HideS, 1e-6);
            Assert.AreEqual(-0.5, l.DepthMin, 1e-6, "0.5 m behind the wall");
            Assert.AreEqual(2, l.DepthMax, 1e-6, "2 m in front");
            Assert.AreEqual(0.3, l.NearM, 1e-6, "never nearer the camera than 0.3 m");
            Assert.AreEqual(6, l.GizmoHideS, 1e-6, "the move arrows hide after 6 s");
            Assert.AreEqual(d.SizeMax, WorldClassResolver.HandlingOf(null).SizeMax, 1e-9, "no documents at all: the same");
            Assert.IsTrue(new WorldDocument().IsEmpty, "a new document stays empty with its handling block");
        }

        [Test]
        public void TheWall_OverTheApp_CellByCell()
        {
            var app = new AppWorldDocument();
            app.handling.size_max = 3f;
            app.handling.magnet.rot_deg = 5f;
            var wall = new WorldDocument();
            wall.handling.size_max = 2f;
            app.handling.depth_max_m = 1.5f;
            wall.handling.near_m = 0.5f;
            var l = WorldClassResolver.HandlingOf(wall, app);
            Assert.AreEqual(2, l.SizeMax, 1e-6, "the wall wins");
            Assert.AreEqual(1.5, l.DepthMax, 1e-6, "depth: the app's where the wall is empty");
            Assert.AreEqual(0.5, l.NearM, 1e-6, "near: the wall wins");
            Assert.AreEqual(HandlingLimits.DepthMinDefault, l.DepthMin, 1e-6, "depth: the framework's where both are");
            Assert.AreEqual(5, l.MagnetTwist, 1e-6, "the app's where the wall is empty");
            Assert.AreEqual(HandlingLimits.TiltMaxDefault, l.TiltMax, 1e-6, "the framework's where both are");
            Assert.IsFalse(app.IsEmpty);
        }

        [Test]
        public void RoundTrip_AndThePoseIsNeverStored()
        {
            var app = new AppWorldDocument();
            app.handling.turn_deg_cm = 20f;
            app.handling.magnet.scale = 0.05f;
            app.handling.controls_hide_s = 3f;
            app.handling.depth_behind_m = 0.2f;
            app.handling.gizmo_hide_s = 4f;
            string json = JsonUtility.ToJson(app);
            StringAssert.Contains("\"handling\":{", json);
            StringAssert.Contains("\"turn_deg_cm\":20", json);
            var back = JsonUtility.FromJson<AppWorldDocument>(json);
            Assert.AreEqual(20f, back.handling.turn_deg_cm, 1e-6);
            Assert.AreEqual(0.05f, back.handling.magnet.scale, 1e-6);
            Assert.AreEqual(3f, back.handling.controls_hide_s, 1e-6);
            Assert.AreEqual(0.2f, back.handling.depth_behind_m, 1e-6);
            Assert.AreEqual(-0.2, WorldClassResolver.HandlingOf(null, back).DepthMin, 1e-6, "stored as a distance behind, read as a depth");
            Assert.AreEqual(4f, back.handling.gizmo_hide_s, 1e-6);
            Assert.IsFalse(WorldCell.IsSet(back.handling.near_m), "unset keys stay empty");
            var old = JsonUtility.FromJson<AppWorldDocument>("{\"format\":\"app.world\",\"version\":1}");
            Assert.AreEqual(HandlingLimits.SizeMinDefault, WorldClassResolver.HandlingOf(null, old).SizeMin, 1e-9, "a file from before: the defaults");
            foreach (var f in typeof(WorldHandling).GetFields())
                StringAssert.DoesNotContain("pose", f.Name, "no visitor pose in the stored shape");
            StringAssert.DoesNotContain("twist", json);
            StringAssert.DoesNotContain("\"depth\":", json, "the visitor's depth is never stored");
        }
    }
}
