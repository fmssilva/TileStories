// AT-236/238/239: the V8 glints sit where the decided page (v8_mock/mock.html r=3) puts them, and a look whose tokens are 0 draws none.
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
        }

        [Test]
        public void TheGlowFalls_AsThePageGradients()
        {
            var b = new GlintBlob { Alpha = 1f, Stops = GlintRule.StreakStops };
            Assert.AreEqual(1f, GlintRule.AlphaAt(b, 0f), 1e-4f);
            Assert.AreEqual(0.75f, GlintRule.AlphaAt(b, 0.22f), 1e-4f);
            Assert.AreEqual(0f, GlintRule.AlphaAt(b, 0.7f), 1e-4f);
            var line = new GlintLine { X0 = 0f, X1 = 100f, Alpha = 1f };
            float[] want = { 0f, 0.5f, 1f, 1f, 0f }, at = { 0f, 15f, 30f, 50f, 100f };
            for (int i = 0; i < at.Length; i++) Assert.AreEqual(want[i], GlintRule.LineAlphaAt(line, at[i]), 1e-3f, "the line fades in over its first 30 % and out over its last");
            Assert.IsTrue(new[] { GlintRule.StarStops, GlintRule.DiagonalStops }.All(s => s[s.Length - 1] == 0f), "every glint fades to nothing");
        }
    }
}
