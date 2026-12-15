using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;
using TileStories.Wall;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    // HandShapeRule against the Lab's own numbers (Data/hand_shape_lab.json; regenerate: node tools/hand_fixture.js <HEAD copy of lab_src/src> <that file>).
    [Category("Services")]
    public class HandShapeRuleTests
    {
        private const string FixturePath = FrameworkPaths.ServicesRoot + "/Tests/EditMode/Data/hand_shape_lab.json";
        private const double Tolerance = 0.002;

        private static IEnumerable<JsonObject> Samples() =>
            ((JsonArray)((JsonObject)JsonTree.Parse(File.ReadAllText(FixturePath))).Get("specs")).Items.Cast<JsonObject>();

        private static double Num(JsonObject o, string k) => o.Get(k) is JsonNumber n ? n.Value : 0;
        private static string Str(JsonObject o, string k) => o.Get(k) is JsonString s ? s.Value : "";

        private static Color Col(string css)
        {
            if (string.IsNullOrEmpty(css)) return Color.clear;
            if (css.StartsWith("rgba"))
            {
                var p = css.Substring(5, css.Length - 6).Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray();
                return new Color(p[0] / 255f, p[1] / 255f, p[2] / 255f, p[3]);
            }
            return ColorUtility.TryParseHtmlString(css, out var c) ? c : Color.clear;
        }

        private static HandSpec Spec(JsonObject s)
        {
            var spec = new HandSpec
            {
                Shape = Str(s, "shape") switch { "pill" => HandShapeKind.Pill, "circle" => HandShapeKind.Circle, "hill" => HandShapeKind.Hill, _ => HandShapeKind.Box },
                W = Num(s, "w"), H = Num(s, "h"), R = Num(s, "r"), Seed = (int)Num(s, "seed"), Lw = Num(s, "lw"), Lo = Num(s, "lo"), Hi = Num(s, "hi"),
                Breaks = Num(s, "breaks"), Amp = Num(s, "amp"), Lip = Num(s, "lip"), LipDx = Num(s, "lipDx"), RingGap = Num(s, "ringGap"),
                Face = Col(Str(s, "face")), Ink = Col(Str(s, "ink")), LipCol = Col(Str(s, "lipCol")), Shine = Col(Str(s, "shine")), Ring = Col(Str(s, "ring")),
                Volume = s.Get("volume") is JsonBool b && b.Value, Ground = Col(Str(s, "ground")),
                InkAlt = s.Get("inkAlt") is JsonArray alt ? alt.Items.Cast<JsonString>().Select(a => Col(a.Value)).ToArray() : new Color[0],
            };
            if (s.Get("tail") is JsonObject t)
                spec.Tail = new HandTail { Side = Str(t, "side")[0], Pos = Num(t, "pos"), Depth = Num(t, "depth"), Half = Num(t, "half"), Inside = t.Get("inside") is JsonBool i && i.Value };
            return spec;
        }

        [Test]
        public void TheLine_IsTheLabs_PointForPoint_ForAPillABoxWithATailARingedCircleAndAHill()
        {
            foreach (var sample in Samples())
            {
                var spec = Spec((JsonObject)sample.Get("spec"));
                var line = HandShapeRule.Centre(spec);
                var C = ((JsonArray)sample.Get("C")).Items.Cast<JsonArray>().ToList();
                var W = ((JsonArray)sample.Get("W")).Items.Cast<JsonNumber>().ToList();
                string what = spec.Shape.ToString();
                Assert.AreEqual(C.Count, line.C.Length, $"{what}: the outline's point count");
                for (int i = 0; i < C.Count; i++)
                {
                    Assert.AreEqual(((JsonNumber)C[i].Items[0]).Value, line.C[i][0], Tolerance, $"{what}: point {i} x");
                    Assert.AreEqual(((JsonNumber)C[i].Items[1]).Value, line.C[i][1], Tolerance, $"{what}: point {i} y");
                    Assert.AreEqual(W[i].Value, line.W[i], Tolerance, $"{what}: width {i}");
                }
                var gaps = ((JsonArray)sample.Get("gaps")).Items.Cast<JsonArray>().ToList();
                Assert.AreEqual(gaps.Count, line.Gaps.Count, $"{what}: the line's breaks");
                for (int g = 0; g < gaps.Count; g++)
                    Assert.AreEqual(((JsonNumber)gaps[g].Items[0]).Value, line.Gaps[g][0], Tolerance, $"{what}: break {g}");
                var o = ((JsonArray)sample.Get("o")).Items.Cast<JsonNumber>().Select(n => n.Value).ToArray();
                var geo = HandShapeRule.Build(spec);
                var reach = new double[] { geo.Top, geo.Right, geo.Bottom, geo.Left };
                for (int k = 0; k < 4; k++) Assert.AreEqual(o[k], reach[k], Tolerance, $"{what}: how far the drawing reaches past the box, side {k}");
            }
        }

        [Test]
        public void TheSameSeed_DrawsTheSameLine_AndPressingKeepsIt()
        {
            var spec = Spec((JsonObject)Samples().First().Get("spec"));
            var a = HandShapeRule.Build(spec);
            var b = HandShapeRule.Build(spec);
            Assert.AreEqual(a.Polys.Count, b.Polys.Count);
            for (int i = 0; i < a.Polys.Count; i++) CollectionAssert.AreEqual(a.Polys[i].Points, b.Polys[i].Points, "a redraw never changes the shape");
            var up = HandShapeRule.Centre(spec);
            spec.Lip = 0;
            var down = HandShapeRule.Centre(spec);
            CollectionAssert.AreEqual(up.C.Select(c => c[0]), down.C.Select(c => c[0]), "pressed (no lip): the same line, only the lip goes");
            spec.Seed++;
            Assert.AreNotEqual(up.C[5][1], HandShapeRule.Centre(spec).C[5][1], "another seed, another line");
        }

        [Test]
        public void TheInk_TakesTheAlternative_WhenUnder3To1OnTheFace()
        {
            var navy = new Color(0.1f, 0.12f, 0.23f);
            var cream = new Color(0.96f, 0.94f, 0.88f);
            var spec = new HandSpec { Face = navy, Ink = navy, InkAlt = new[] { cream } };
            Assert.AreEqual(cream, HandShapeRule.Ink(spec), "a navy line on a navy face turns cream");
            spec.Face = cream;
            Assert.AreEqual(navy, HandShapeRule.Ink(spec), "a line already readable on its face stays");
        }

        private static void SameColour(Color want, Color got, string what) =>
            Assert.That(new[] { got.r - want.r, got.g - want.g, got.b - want.b }, Has.All.InRange(-0.006f, 0.006f), what + ": " + want + " vs " + got);

        [Test]
        public void TheInkAndTheLip_AreTheLabs_OnALightFaceAndWhereTheGroundIsDark()
        {
            foreach (var sample in Samples())
            {
                var spec = Spec((JsonObject)sample.Get("spec"));
                SameColour(Col(Str(sample, "ink")), HandShapeRule.Ink(spec), spec.Shape + " ink");
                SameColour(Col(Str(sample, "lip")), HandShapeRule.Lip(spec), spec.Shape + " lip");
            }
        }

        [Test]
        public void OnADarkGround_TheLineIsMeasuredAgainstTheGround_AndTheLipIsTheFacesDeeperTone()
        {
            var cream = new Color(0.96f, 0.94f, 0.88f);
            var navy = new Color(0.1f, 0.12f, 0.23f);
            var ground = new Color(0.06f, 0.06f, 0.05f);
            var spec = new HandSpec { Face = cream, Ink = cream, InkAlt = new[] { navy }, Ground = ground, LipCol = Color.black };
            Assert.AreEqual(cream, HandShapeRule.Ink(spec), "a cream line stays on a cream face over a dark ground: it reads against the ground");
            SameColour(HandShapeRule.Deep(cream), HandShapeRule.Lip(spec), "a light face's lip is its deeper tone");
            Assert.Less(HandShapeRule.Deep(cream).grayscale, cream.grayscale * 0.7f, "deeper means darker");
            spec.Ground = Color.clear;
            Assert.AreEqual(navy, HandShapeRule.Ink(spec), "without a ground the light rule holds: against the face");
            spec.Ground = ground;
            spec.InkAlt = new Color[0];
            Assert.AreEqual(cream, HandShapeRule.Ink(spec), "a switch (no alternative) keeps its line");
        }

        private static bool InsideOrOn(Vector2 p, Vector2[] poly, float tolerance)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                Vector2 a = poly[i], b = poly[j];
                if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
                Vector2 ab = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                if (Vector2.Distance(p, a + ab * t) <= tolerance) return true;
            }
            return inside;
        }

        [Test]
        public void Volume_TheRaisedFace_KeepsTheTopAndLiftsOnlyTheFoot_InsideTheFace()
        {
            var face = new Color(0.98f, 0.95f, 0.88f);
            var spec = new HandSpec { Shape = HandShapeKind.Box, W = 300, H = 160, R = 28, Seed = 3, Lw = 2, Amp = 2.5, Face = face, Ink = Color.black, LipCol = Color.black, Volume = true };
            var geo = HandShapeRule.Build(spec);
            Color mix = (Color32)Color.Lerp(face, Color.black, 0.16f);
            mix.a = 1f;
            var shade = geo.Polys.Single(p => p.Fill == mix).Points;
            var raised = geo.Polys.Single(p => p.Fill == face).Points;
            float up = Mathf.Max(2f, (float)spec.Lw * 1.3f);
            Assert.AreEqual(shade.Min(v => v.y), raised.Min(v => v.y), 0.01f, "the raised face keeps the top edge");
            Assert.AreEqual(shade.Max(v => v.y) - up, raised.Max(v => v.y), 0.6f, "the raised face lifts the foot by the volume step");
            Assert.AreEqual(shade.Min(v => v.x), raised.Min(v => v.x), 0.6f, "the sides keep their reach: the shade shows only at the foot");
            Assert.AreEqual(shade.Max(v => v.x), raised.Max(v => v.x), 0.6f, "the sides keep their reach: the shade shows only at the foot");
            foreach (var v in raised) Assert.IsTrue(InsideOrOn(v, shade, 0.05f), $"every raised point lies on the face: {v}");
        }

        private static ThemeAsset BalloonTheme(string volume)
        {
            var theme = ScriptableObject.CreateInstance<ThemeAsset>();
            var balloon = new ThemeMaterial { key = "balloon" };
            balloon.options.Add(new ThemeMaterialOption { key = "volume", value = volume });
            theme.ReplaceValues(null, null, null, null, null, null, new List<ThemeMaterial> { balloon }, new List<ThemeHandLine>());
            return theme;
        }

        [Test]
        public void TheLine_IsOneClosedRibbon_NormalWeight_PlusMinus20Percent_NoBreaks()
        {
            var spec = new HandSpec { Shape = HandShapeKind.Pill, W = 220, H = 48, R = 24, Seed = 4, Amp = 0.75, Face = Color.white, Ink = Color.black };
            Assert.AreEqual(2.1, spec.Lw, 1e-9, "AT-64: the normal weight 2.1");
            Assert.AreEqual(0.8, spec.Lo, 1e-9, "AT-64: the line's thinnest, x 0.8");
            Assert.AreEqual(1.22, spec.Hi, 1e-9, "AT-64: the line's thickest, x 1.22");
            Assert.AreEqual(0, spec.Breaks, 1e-9, "AT-64: no breaks");
            var line = HandShapeRule.Centre(spec);
            Assert.IsEmpty(line.Gaps, "AT-64: one closed line, no gap");
            Assert.GreaterOrEqual(line.W.Min(), 2.1 * 0.8 - 1e-6, "AT-64: never under x 0.8");
            Assert.LessOrEqual(line.W.Max(), 2.1 * 1.22 + 1e-6, "AT-64: never over x 1.22");
        }

        [Test]
        public void Playful_WearsTheNeatWobble_ItsLineStaysWithinHalfAPointOfTheShape()
        {
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey);
            Assert.AreEqual("neat", ThemeController.OwnPicks(theme, "playful")["wobble"], "AT-113: Playful's own wobble is the neat one");
            float Amp(string option) => theme.Knobs.First(k => k.knob == "wobble" && k.option == option).shared.numbers.First(n => n.name == "--ts-wobble").value;
            double Drift(double amp)
            {
                var flat = HandShapeRule.Centre(new HandSpec { Shape = HandShapeKind.Pill, W = 220, H = 48, R = 24, Seed = 4 });
                var line = HandShapeRule.Centre(new HandSpec { Shape = HandShapeKind.Pill, W = 220, H = 48, R = 24, Seed = 4, Amp = amp });
                return flat.C.Zip(line.C, (a, b) => System.Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]))).Max();
            }
            Assert.LessOrEqual(Drift(Amp("neat")), 0.5 + 1e-6, "AT-113: the neat line keeps to the shape within half a point, one smooth line");
            Assert.Greater(Drift(Amp("sketchy")), 1.5, "precondition: the sketchy line wanders more, so the test can tell");
        }

        [Test]
        public void ALip_DrawsNoSecondLine()
        {
            var spec = new HandSpec { Shape = HandShapeKind.Pill, W = 220, H = 48, R = 24, Seed = 4, Face = Color.white, Ink = Color.black, LipCol = Color.black };
            int plain = HandShapeRule.Build(spec).Polys.Count;
            spec.Lip = 3;
            spec.LipDx = 2;
            Assert.AreEqual(plain, HandShapeRule.Build(spec).Polys.Count, "AT-64: a lip adds no second stroke and no offset face (AT2 rec. A)");
        }

        [Test]
        public void TheBalloonMaterial_GivesOnlyItsVolume_TheLineIsTheRules()
        {
            Assert.IsTrue(HandLine.For(ThemeController.Load(ThemeController.DefaultThemeKey)).volume, "the shipped asset: Volume On");
            var theme = BalloonTheme("off");
            try { Assert.IsFalse(HandLine.For(theme).volume, "Volume Off from the asset"); }
            finally { Object.DestroyImmediate(theme); }
        }
    }
}
