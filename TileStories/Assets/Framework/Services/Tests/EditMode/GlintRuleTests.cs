// The V8 glints sit where the decided page puts them (AT-236/238/239).
// v8_mock/mock.html r=3; a look whose tokens are 0 draws none.
// U-CL KIT-U2 (AT-274): the level-2 light line fades along its stops 0/22/78/100 %, a disc wears the 10 o'clock arc, a state its halo.
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class GlintRuleTests
    {
        private static GlintSpec PlayfulLight => new() { Line = 1f, LineInset = 0.14f, LineY = 3.5f, Points = 1.7f, Streak = 4f, Star = 15f, Buttons = true, LowOnTop = true, Glint = Color.white };
        private static GlintSpec PremiumLight => new() { Line = 1f, LineInset = 0.07f, LineY = 3.5f, Points = 0f, Streak = 3f, Star = 12f, Glint = Color.white };
        private static GlintSpec PlayfulDark => new() { Points = 1.3f, Streak = 3f, Star = 12f, Buttons = true, Glint = Color.white, Stroke = new Color(214 / 255f, 226 / 255f, 1f, 0.85f) };

        [Test]
        public void APanel_HasTheTopLine_TheStreak_TheCornerStar_AndATallOneTheLowStreak()
        {
            var shape = GlintRule.Place(GlintForm.Panel, 358f, 296f, 24f, PlayfulLight);
            Assert.AreEqual(1, shape.Lines.Count);
            Assert.AreEqual(358f * 0.14f, shape.Lines[0].X0, 1e-3f, "from 14 % of the width");
            Assert.AreEqual(358f * 0.86f, shape.Lines[0].X1, 1e-3f, "to 86 %");
            Assert.AreEqual(3.5f, shape.Lines[0].Y, 1e-4f, "one pt under the 2.5 pt rim");
            Assert.AreEqual(6, shape.Blobs.Count, "streak + star, corner diagonal + star, low streak + star");
            Assert.AreEqual(24f * 0.9f + 358f * 0.06f + 32f, shape.Blobs[0].Centre.x, 1e-3f, "the streak starts at r·0.9 + w·0.06, 64 pt long");
            Assert.AreEqual(0f, shape.Blobs[0].Centre.y, 1e-3f, "on the top edge");
            Assert.AreEqual(358f - (24f * 0.29f - 4f) - 6f, shape.Blobs[2].Centre.x, 1e-3f, "the corner star by the top-right corner");
            Assert.AreEqual(45f, shape.Blobs[2].Angle);
            Assert.AreEqual(0.55f, shape.Blobs[4].Alpha, 1e-4f, "the third streak is fainter");
            Assert.AreEqual(0, shape.Strokes.Count, "Playful light has no shine strokes");
        }

        [Test]
        public void PremiumLight_DrawsTheLineOnly_NoPointGlints()
        {
            var shape = GlintRule.Place(GlintForm.Panel, 358f, 296f, 24f, PremiumLight);
            Assert.AreEqual((1, 0, 0), (shape.Lines.Count, shape.Blobs.Count, shape.Strokes.Count), "AT-239: «sem estrelas», the shine runs along the border");
            Assert.AreEqual(0, GlintRule.Place(GlintForm.Disc, 48f, 48f, 24f, PremiumLight).Lines.Count, "a disc has no top line");
            Assert.AreEqual(0, GlintRule.Place(GlintForm.None, 358f, 296f, 24f, PlayfulLight).Blobs.Count);
        }

        [Test]
        public void ADisc_HasOneStarAtTenOClock_AndPlayfulDarkItsShineStrokes()
        {
            var shape = GlintRule.Place(GlintForm.Disc, 48f, 48f, 24f, PlayfulDark);
            Assert.AreEqual(2, shape.Blobs.Count, "the diagonal and its star");
            Assert.AreEqual(48f * 0.12f + 6f, shape.Blobs[0].Centre.x, 1e-3f);
            Assert.AreEqual(-45f, shape.Blobs[0].Angle, "turned a quarter");
            Assert.AreEqual(1, shape.Strokes.Count);
            Assert.AreEqual(Mathf.Max(0.45f, 48f / 90f), shape.Strokes[0].Scale, 1e-4f);
            Assert.AreEqual(0, GlintRule.Place(GlintForm.Disc, 40f, 40f, 20f, PlayfulDark).Strokes.Count, "no strokes on a disc under 44 pt");
            Assert.AreEqual(1, GlintRule.Place(GlintForm.Button, 140f, 48f, 24f, PlayfulDark).Strokes.Count, "AT-261 (v12 mock): a Playful text button wears the arc too");
            Assert.AreEqual(0, GlintRule.Place(GlintForm.Button, 140f, 48f, 24f, new GlintSpec { Stroke = Color.white }).Strokes.Count, "never on a text button of a look without button glints");
            Assert.AreEqual(4, GlintRule.Place(GlintForm.Button, 140f, 48f, 24f, PlayfulDark).Blobs.Count, "but its glints, on buttons too");
            Assert.AreEqual(0, GlintRule.Place(GlintForm.Panel, 120f, 28f, 14f, PlayfulDark).Strokes.Count, "U-KIT-FIX-C: no stroke on a pill under 44 pt (the dots pill)");
            Assert.AreEqual(1, GlintRule.Place(GlintForm.Panel, 120f, 28f, 8f, PlayfulDark).Strokes.Count, "a low panel with corners keeps it");
        }

        [Test]
        public void TheGlowFalls_AsThePageGradients()
        {
            var b = new GlintBlob { Alpha = 1f, Stops = GlintRule.StreakStops };
            Assert.AreEqual(1f, GlintRule.AlphaAt(b, 0f), 1e-4f);
            Assert.AreEqual(0.75f, GlintRule.AlphaAt(b, 0.22f), 1e-4f);
            Assert.AreEqual(0f, GlintRule.AlphaAt(b, 0.7f), 1e-4f);
            Assert.IsTrue(new[] { GlintRule.StarStops, GlintRule.DiagonalStops }.All(s => s[s.Length - 1] == 0f), "every glint fades to nothing");
        }

        private static readonly Vector2[] Level2Fade = { new(0f, 0f), new(0.22f, 1f), new(0.78f, 1f), new(1f, 0f) };

        private static GlintSpec Level2 => new()
        {
            Line = 1f, LineInset = 0.09f, LineY = 2.5f, LineWidth = 1.5f, Fade = Level2Fade, Glint = Color.white,
            ArcWidth = 1.6f, ArcX = 0.18f, ArcY = 0.12f, ArcW = 0.34f, ArcH = 0.30f, ArcTurn = -12f, ArcAlpha = 0.9f,
            StateLine = 2f, StateInset = 0.14f, StateGlow = 10f, StatePool = 26f, StatePoolDrop = 16f, StatePoolInset = 0.08f, StatePoolAlpha = 0.55f,
        };

        [Test]
        public void TheLightLine_Fades_0_22_78_100()
        {
            var shape = GlintRule.Place(GlintForm.Panel, 300f, 120f, 22f, Level2);
            Assert.AreEqual(1, shape.Lines.Count);
            var line = shape.Lines[0];
            Assert.AreEqual(300f * 0.09f, line.X0, 1e-3f, "9 % in from the left");
            Assert.AreEqual(300f * 0.91f, line.X1, 1e-3f, "and from the right");
            Assert.AreEqual((2.5f, 1.5f), (line.Y, line.Width), "1.5 px at 2.5 px from the top");
            float Along(float t) => GlintRule.LineAlphaAt(line, Mathf.Lerp(line.X0, line.X1, t));
            Assert.AreEqual(0f, Along(0f), 1e-4f, "nothing at its start");
            Assert.AreEqual(0.5f, Along(0.11f), 1e-3f, "half way up at 11 %");
            Assert.AreEqual(1f, Along(0.22f), 1e-4f, "full at 22 %");
            Assert.AreEqual(1f, Along(0.5f), 1e-4f, "full across the middle");
            Assert.AreEqual(1f, Along(0.78f), 1e-4f, "full until 78 %");
            Assert.AreEqual(0.5f, Along(0.89f), 1e-3f, "half way down at 89 %");
            Assert.AreEqual(0f, Along(1f), 1e-4f, "nothing at its end");
            Assert.AreEqual(0f, GlintRule.LineAlphaAt(line, line.X1 + 1f), "and nothing past it");
        }

        [Test]
        public void ADisc_WearsTheTenOClockArc_NotTheLine()
        {
            var shape = GlintRule.Place(GlintForm.Disc, 44f, 44f, 22f, Level2);
            Assert.AreEqual(0, shape.Lines.Count, "a disc has no top line");
            Assert.AreEqual(1, shape.Arcs.Count);
            var arc = shape.Arcs[0];
            Assert.AreEqual(new Rect(44f * 0.18f, 44f * 0.12f, 44f * 0.34f, 44f * 0.30f), arc.Box, "the mock's box: 18 % / 12 %, 34 x 30 %");
            Assert.AreEqual((-12f, 0.9f, 1.6f), (arc.Turn, arc.Alpha, arc.Width));
            Assert.AreEqual(0, GlintRule.Place(GlintForm.Panel, 200f, 44f, 22f, Level2).Arcs.Count, "a bar has no arc");
        }

        [Test]
        public void AState_HasItsLitLine_UnderItsFace_AndAPoolBelow()
        {
            var state = GlintRule.State(370f, 62f, Level2);
            Assert.IsTrue(state.HasValue);
            var s = state.Value;
            Assert.AreEqual(370f * 0.14f, s.Line.X0, 1e-3f);
            Assert.AreEqual(62f - 1f, s.Line.Y, 1e-3f, "the 2 px line sits on the bottom edge");
            Assert.AreEqual(10f, s.Glow);
            Assert.AreEqual(62f + 16f - 13f, s.Pool.Centre.y, 1e-3f, "the 26 px pool reaches 16 px under the face");
            Assert.AreEqual(370f * 0.84f / 2f, s.Pool.Rx, 1e-3f);
            Assert.IsNull(GlintRule.State(370f, 62f, new GlintSpec()), "a look without the state tokens draws none");
        }
    }
}
