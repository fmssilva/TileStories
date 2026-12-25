// The 3D helpers' rules and their parts (HelperArrowRule; TsMoveArrows, TsHelperFigure, TsHelperArrow).
// H6: an axis facing the camera snaps to the down-right diagonal, the others stay, front vivid and back ghost, x and y pushed past a control; H4: the run lies on the floor for every way;
// H3: the wide face turns to the camera, toward and away lean, never end-on; motion: Full runs, Calm runs once then holds, Reduced holds at once.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class HelpersRuleTests
    {
        private GameObject _world;

        [SetUp]
        public void SetUp()
        {
            Helpers.ResetStaticState();
            _world = new GameObject("helpers rule world");
        }

        [TearDown]
        public void TearDown()
        {
            Helpers.ResetStaticState();
            Object.DestroyImmediate(_world);
        }

        private HelperHandle Show(HelperKind kind, VisualElement look = null) =>
            Helpers.Show(kind, new HelperTarget { Host = look, World = _world.transform, Seat = (r, under) => { } }, this);

        private static readonly Vector3 Right = Vector3.right, Up = Vector3.up, Out = Vector3.back;

        [Test]
        public void Snap_AnAxisFacingTheCamera_TurnsTheSnapToTheDownRightDiagonal_TheOthersStay()
        {
            var toCam = Out;
            var z = HelperArrowRule.Snap(Out, toCam, Right, Up, 15f, out bool snapped);
            Assert.IsTrue(snapped, "head-on: snapped");
            Assert.AreEqual(15f, Vector3.Angle(z, toCam), 0.01f, "~15° off the view line");
            Assert.Greater(Vector3.Dot(z, Right), 0f, "toward the right");
            Assert.Less(Vector3.Dot(z, Up), 0f, "and down: the down-right diagonal");
            Assert.AreEqual(Vector3.Dot(z, Right), -Vector3.Dot(z, Up), 1e-4f, "on the diagonal");
            var back = HelperArrowRule.Snap(-Out, toCam, Right, Up, 15f, out bool backSnapped);
            Assert.IsTrue(backSnapped);
            Assert.AreEqual(15f, Vector3.Angle(back, -toCam), 0.01f, "into the wall: the same, the other way");
            var x = HelperArrowRule.Snap(Right, toCam, Right, Up, 15f, out bool xSnapped);
            Assert.IsFalse(xSnapped, "across the view: no snap");
            Assert.AreEqual(Right, x);
            var side = Quaternion.AngleAxis(35f, Up) * Out;
            HelperArrowRule.Snap(Out, side, Right, Up, 15f, out bool sideSnapped);
            Assert.IsFalse(sideSnapped, "seen from 35° to the side: the true axis");
            HelperArrowRule.Snap(Out, Quaternion.AngleAxis(10f, Up) * Out, Right, Up, 15f, out bool nearSnapped);
            Assert.IsTrue(nearSnapped, "10° off: still facing, snapped");
            Assert.AreEqual((1f, 0.35f), (HelperArrowRule.Ghost(true, 0.35f), HelperArrowRule.Ghost(false, 0.35f)), "front vivid, back ghost");
        }

        [Test]
        public void MoveArrows_HeadOn_TheZPairSnapped_FrontVividBackGhost_XAndYAgainstThePiece()
        {
            var h = Show(HelperKind.Move);
            var arrows = h.Body3D<TsMoveArrows>();
            h.Move(new HelperTarget
            {
                At = Vector3.zero, Right = Right, Up = Up, Out = Out, Eye = Out * 2f, Half = new Vector2(0.2f, 0.15f), Depth = true, PtPerM = 400f, Alpha = 1f,
            });
            Assert.IsTrue(arrows.Drawn && arrows.Snapped, "head-on: drawn, the z pair snapped");
            Assert.AreEqual(6, arrows.Arrows.Count, "three pairs");
            Assert.AreEqual(15f, Vector3.Angle(arrows.ZWay, Out), 0.5f, "z ~15° off toward the visitor");
            foreach (var a in arrows.Arrows)
            {
                if (a.Axis == TsMoveArrows.Z) { Assert.AreEqual(Vector3.zero, a.From, "z from the piece's centre"); continue; }
                float half = a.Axis == TsMoveArrows.X ? 0.2f : 0.15f;
                float from = Mathf.Abs(Vector3.Dot(a.From, a.Axis == TsMoveArrows.X ? Right : Up));
                Assert.That(from, Is.InRange(half, half + KitTheme.Number(TsMoveArrows.TubeToken) / 400f), a.Axis + ": from against the piece's edge");
                Assert.AreEqual(KitTheme.Number(TsMoveArrows.LengthToken) / 400f, (a.To - a.From).magnitude, 1e-4f, "26 pt long on screen");
            }
            Assert.AreEqual(1, arrows.Arrows.Count(a => a.Axis == TsMoveArrows.Z && !a.Front), "one ghost: the back");
            var z = arrows.Arrows.First(a => a.Axis == TsMoveArrows.Z && a.Front);
            Assert.GreaterOrEqual(Vector3.Cross(z.To - z.From, Out).magnitude, 0.8f * KitTheme.Number(TsMoveArrows.LengthToken) / 400f, "head-on, z still shows most of its 26 pt");
            int builds = arrows.Builds;
            h.Move(new HelperTarget { At = Vector3.zero, Right = Right, Up = Up, Out = Out, Eye = Out * 2f, Half = new Vector2(0.2f, 0.15f), Depth = true, PtPerM = 400f, Alpha = 1f });
            Assert.AreEqual(builds, arrows.Builds, "at rest: no rebuild");
            h.Move(new HelperTarget { At = Vector3.zero, Right = Right, Up = Up, Out = Out, Eye = Quaternion.AngleAxis(35f, Up) * Out * 2f, Half = new Vector2(0.2f, 0.15f), Depth = true, PtPerM = 400f, Alpha = 1f });
            Assert.IsFalse(arrows.Snapped, "from 35°: the true axis");
            Assert.AreEqual(0f, Vector3.Angle(arrows.ZWay, Out), 0.01f);
            System.Func<Vector3, Vector2> pt = p => new Vector2(Vector3.Dot(p, Right) * 400f, -Vector3.Dot(p, Up) * 400f);
            var controls = new[] { new Rect(0.2f * 400f - 22f, -30f, 44f, 132f) };
            h.Move(new HelperTarget { At = Vector3.zero, Right = Right, Up = Up, Out = Out, Eye = Out * 2f, Half = new Vector2(0.2f, 0.15f), Depth = true, PtPerM = 400f, Alpha = 1f, Avoid = controls, ToPt = pt });
            float wide = KitTheme.Number(TsMoveArrows.TubeToken) * TsMoveArrows.HeadWide / 2f;
            foreach (var a in arrows.Arrows.Where(a => a.Axis != TsMoveArrows.Z))
                Assert.IsFalse(HelperArrowRule.Hits(pt(a.From), pt(a.To), wide, controls), a.Axis + " from " + a.From + ": clear of the control column");
            var plus = arrows.Arrows.First(a => a.Axis == TsMoveArrows.X && Vector3.Dot(a.From, Right) > 0f);
            Assert.Greater(Vector3.Dot(plus.From, Right) * 400f, controls[0].xMax, "+x pushed out past the column");
            var minus = arrows.Arrows.First(a => a.Axis == TsMoveArrows.X && Vector3.Dot(a.From, Right) < 0f);
            Assert.That(-Vector3.Dot(minus.From, Right), Is.InRange(0.2f, 0.2f + KitTheme.Number(TsMoveArrows.TubeToken) / 400f), "-x, nothing in its way, stays against the edge");
            h.Move(new HelperTarget { At = Vector3.zero, Right = Right, Up = Up, Out = Out, Eye = Out * 2f, Half = Vector2.one * 0.1f, PtPerM = 400f, Alpha = 1f });
            Assert.AreEqual(4, arrows.Arrows.Count, "no depth: x and y only");
            h.Move(new HelperTarget { At = Vector3.zero, Right = Right, Up = Up, Out = Out, Eye = Out * 2f, PtPerM = 400f, Alpha = 0f });
            Assert.IsFalse(arrows.Drawn, "closed: hidden");
        }

        private static readonly Vector3[] Floor =
        {
            Vector3.left, Vector3.right, Vector3.forward, Vector3.back, new Vector3(1f, 0f, 1f), new Vector3(-1f, 0f, 1f), new Vector3(1f, 0f, -1f), new Vector3(-1f, 0f, -1f),
            new Vector3(0.3f, -0.8f, 1f),
        };

        [Test]
        public void Figure_TheRunLiesOnTheFloor_ForEveryWay_SizeHeldOnScreen()
        {
            var h = Show(HelperKind.Walk);
            var figure = h.Body3D<TsHelperFigure>();
            foreach (var way in Floor)
            {
                var d = HelperArrowRule.Floor(way, Up, Vector3.forward);
                Assert.AreEqual(0f, Vector3.Dot(d, Up), 1e-5f, way + ": the rule lays it on the floor");
                h.Move(new HelperTarget { At = Vector3.zero, Way = way, Eye = new Vector3(0f, 1.4f, -1.2f), Up = Up, PtPerM = 220f });
                Assert.IsTrue(figure.Drawn, way + ": drawn");
                Assert.AreEqual(Helpers.RunLength, figure.Run, "H1's run length");
                Assert.Less(Vector3.Angle(figure.Way, d), 0.01f, way + ": the figure's way is the floor way");
                float h0 = figure.HeightPt / 220f;
                for (int i = 0; i < figure.Run; i++)
                {
                    var span = figure.RunSpan(i, Up);
                    Assert.Less(span.y - span.x, h0 * TsHelperFigure.ChevronDepth * 1.01f, way + ": chevron " + i + " lies flat (only its thickness tall)");
                    Assert.Greater(span.x, -1e-4f, "on the floor, not under it");
                    var at = figure.RunAt(i);
                    Assert.Greater(Vector3.Dot(Vector3.ProjectOnPlane(at, Up).normalized, d), 0.99f, way + ": chevron " + i + " the way to go");
                }
            }
            Assert.AreEqual(KitTheme.Number(TsHelperFigure.SizeToken), figure.HeightPt, "M: --ts-cmp-standing-size (44 pt)");
            Assert.AreEqual((KitTheme.Number(TsHelperFigure.SmallToken), KitTheme.Number(TsHelperFigure.LargeToken)), (TsHelperFigure.SizePt("s"), TsHelperFigure.SizePt("l")), "S and L");
            h.Move(new HelperTarget { At = Vector3.zero, Eye = new Vector3(0f, 1.4f, -1.2f), Up = Up, PtPerM = 220f });
            Assert.IsFalse(figure.Drawn, "no way: hidden");
        }

        [Test]
        public void Figure_Arrival_GoldThenACheckRises_ThenAllGoes()
        {
            var h = Show(HelperKind.Walk);
            var figure = h.Body3D<TsHelperFigure>();
            var k = Helpers.Timing;
            HelperTarget At(float? arrived) => new() { At = Vector3.zero, Eye = new Vector3(0f, 1.4f, -1.2f), Up = Up, PtPerM = 220f, Arrived = arrived };
            h.Move(At(0.1f * (float)k.Pulse));
            Assert.IsTrue(figure.Drawn && figure.Arriving, "arrived: the figure shows, arriving");
            float early = figure.CheckLift;
            h.Move(At(0.45f * (float)k.Pulse));
            Assert.Greater(figure.CheckLift, early, "the check rises");
            Assert.AreEqual(0f, figure.Lit[0], "the run is out");
            h.Move(At((float)k.Pulse + 0.01f));
            Assert.IsFalse(figure.Drawn, "after the arrival: all gone");
        }

        [Test]
        public void Pointer_TheWideFaceToTheCamera_TowardAndAwayLean_NeverEndOn()
        {
            var h = Show(HelperKind.Pointer);
            var arrow = h.Body3D<TsHelperArrow>();
            var eye = Out * 1.5f;
            foreach (var way in new[] { Right, -Right, Up, -Up, (Right + Up).normalized, Out, -Out, (Out + Right - Up).normalized })
            {
                h.Move(new HelperTarget { At = Vector3.zero, Way = way, Eye = eye, Right = Right, Up = Up, Out = Out, Lift = 0.1f });
                Assert.IsTrue(arrow.Drawn, way + ": drawn");
                Assert.AreEqual(0f, Vector3.Dot(arrow.Facing, arrow.Pointing), 1e-4f, way + ": the face across the arrow");
                Assert.Greater(Vector3.Dot(arrow.Facing, eye.normalized), 0f, way + ": the face to the camera");
                float lean = KitTheme.Number(TsHelperArrow.LeanToken);
                Assert.GreaterOrEqual(HelperArrowRule.OffView(arrow.Pointing, eye.normalized), Mathf.Min(90f - lean, HelperArrowRule.OffView(way, eye.normalized)) - 0.01f,
                    way + ": at least the lean out of the screen plane, never end-on");
                Assert.AreEqual(KitTheme.Number(TsHelperArrow.EchoToken), arrow.Copies, "the 2 echo copies");
            }
            h.Move(new HelperTarget { At = Vector3.zero, Way = Out, Eye = eye, Right = Right, Up = Up, Out = Out, Lift = 0.1f });
            Assert.Less(Vector3.Dot(arrow.Pointing, Up), 0f, "toward you: leaned down");
            h.Move(new HelperTarget { At = Vector3.zero, Way = -Out, Eye = eye, Right = Right, Up = Up, Out = Out, Lift = 0.1f });
            Assert.Greater(Vector3.Dot(arrow.Pointing, Up), 0f, "into the wall: leaned up");
        }

        private static VisualElement Lane(string mark)
        {
            var app = new VisualElement();
            app.AddToClassList(ThemeController.AppClass);
            var host = new VisualElement();
            if (mark != null) host.AddToClassList(mark);
            app.Add(host);
            return host;
        }

        [Test]
        public void Motion_FullRunsTheEcho_CalmOnceThenStill_ReducedStill()
        {
            var k = Helpers.Timing;
            float[] Lit(string mark, double age)
            {
                var h = Show(HelperKind.Pointer, Lane(mark));
                h.Pinned = age;
                h.Move(new HelperTarget { At = Vector3.zero, Way = Right, Eye = Out * 1.5f, Right = Right, Up = Up, Out = Out, Lift = 0.1f });
                var lit = (float[])h.Body3D<TsHelperArrow>().Lit.Clone();
                h.Dispose();
                return lit;
            }
            var a = Lit(null, 0.05);
            var b = Lit(null, k.Step * 2.5);
            CollectionAssert.AreNotEqual(a, b, "Full: the echo runs");
            var still = new List<float>();
            for (int i = 0; i < a.Length; i++) still.Add(i == 0 ? 1f : (float)HelperLookRule.StillAlpha(a.Length - 1 - i, a.Length, k));
            CollectionAssert.AreEqual(still, Lit(UiMotion.ReducedClass, k.Step * 2.5), "Reduced: the still form at once");
            CollectionAssert.AreNotEqual(still, Lit(UiMotion.CalmClass, k.Step * 2.5), "Calm: the one run plays");
            CollectionAssert.AreEqual(still, Lit(UiMotion.CalmClass, k.Pulse * 1.5), "Calm: after one run, still");
        }
    }
}
