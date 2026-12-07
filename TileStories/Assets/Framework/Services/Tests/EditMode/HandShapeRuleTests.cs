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
                Shape = Str(s, "shape") switch { "pill" => HandShapeKind.Pill, "circle" => HandShapeKind.Circle, _ => HandShapeKind.Box },
                W = Num(s, "w"), H = Num(s, "h"), R = Num(s, "r"), Seed = (int)Num(s, "seed"), Lw = Num(s, "lw"), Lo = Num(s, "lo"), Hi = Num(s, "hi"),
                Breaks = Num(s, "breaks"), Amp = Num(s, "amp"), Lip = Num(s, "lip"), LipDx = Num(s, "lipDx"), RingGap = Num(s, "ringGap"),
                Face = Col(Str(s, "face")), Ink = Col(Str(s, "ink")), LipCol = Col(Str(s, "lipCol")), Shine = Col(Str(s, "shine")), Ring = Col(Str(s, "ring")),
                Volume = s.Get("volume") is JsonBool b && b.Value,
            };
            if (s.Get("tail") is JsonObject t)
                spec.Tail = new HandTail { Side = Str(t, "side")[0], Pos = Num(t, "pos"), Depth = Num(t, "depth"), Half = Num(t, "half"), Inside = t.Get("inside") is JsonBool i && i.Value };
            return spec;
        }

        [Test]
        public void TheLine_IsTheLabs_PointForPoint_ForAPillABoxWithATailAndARingedCircle()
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
    }
}
