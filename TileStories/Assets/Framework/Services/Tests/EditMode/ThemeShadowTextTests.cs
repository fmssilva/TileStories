// D-26 (U-CL K9b): the theme's shadow and fade-stop lists are typed; the Lab's text goes in and comes back byte for byte.
// K9bShadowText.json = the 46 shadow-kind rows of the shipped asset as text before K9b (place, name, text): the asset written back to the
// Lab's table, and that table imported again, give every one of them unchanged.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class ThemeShadowTextTests
    {
        private const string Frozen = "Assets/Framework/Services/Tests/EditMode/K9bShadowText.json";

        private static List<(string place, string name, string text)> FrozenRows()
        {
            var rows = new List<(string, string, string)>();
            foreach (Match m in Regex.Matches(File.ReadAllText(Frozen), @"\{""place"": ""([^""]*)"", ""name"": ""([^""]*)"".*?""text"": ""((?:[^""\\]|\\.)*)""\}"))
                rows.Add((m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value.Replace("\\\"", "\"")));
            return rows;
        }

        private static IEnumerable<(string place, string name, string text)> AssetRows(ThemeAsset asset)
        {
            foreach (var (place, s) in ThemeTableImport.SetsOf(asset))
            {
                if (s == null) continue;
                foreach (var t in s.shadows) yield return (place, t.name, ThemeShadowText.Write(t.value));
                foreach (var t in s.fadeStops) yield return (place, t.name, ThemeShadowText.WriteStops(t.value));
            }
        }

        [Test]
        public void EveryFrozenRow_ParsesAndWritesBack_ByteForByte()
        {
            var rows = FrozenRows();
            Assert.AreEqual(46, rows.Count, "precondition: the 46 rows were read");
            foreach (var (place, name, text) in rows.Where(r => r.name != "--ts-chosen-blur"))
            {
                string back = ThemeShadowText.IsStops(text) ? ThemeShadowText.WriteStops(ThemeShadowText.ParseStops(text)) : ThemeShadowText.Write(ThemeShadowText.Parse(text));
                Assert.AreEqual(text, back, place + " " + name);
            }
        }

        [Test]
        public void TheAsset_WrittenToTheLabsText_AndImportedAgain_GivesEveryFrozenRowUnchanged()
        {
            var shipped = AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath);
            var expected = FrozenRows().Where(r => r.name != "--ts-chosen-blur" && !ThemeTableImport.AheadAt(r.place, r.name)).Select(r => r.place + " " + r.name + " = " + r.text).OrderBy(r => r).ToList();
            Assert.AreEqual(44, FrozenRows().Count(r => r.name != "--ts-chosen-blur"), "precondition: 46 rows less the two chosen-blur texts");
            var frozen = new HashSet<string>(FrozenRows().Select(r => r.name));
            bool Later(string place, string name) => (!frozen.Contains(name) && ThemeTableImport.UnityAhead.Contains(name)) || ThemeTableImport.AheadAt(place, name);
            var now = AssetRows(shipped).Where(r => !Later(r.place, r.name)).Select(r => r.place + " " + r.name + " = " + r.text).OrderBy(r => r).ToList();
            CollectionAssert.AreEqual(expected, now, "the shipped asset written as the Lab's text");

            var copy = UnityEngine.Object.Instantiate(shipped);
            try
            {
                foreach (var add in ThemeTableImport.UnityAdds)
                    foreach (var (place, set) in ThemeTableImport.SetsOf(copy))
                        if (set != null && place == (add.mode == "" ? "shared" : "mode:" + add.mode))
                        { set.colours.RemoveAll(t => t.name == add.token); set.lengths.RemoveAll(t => t.name == add.token); }
                ThemeTableImport.Apply(copy, copy.ToTable());
                var again = AssetRows(copy).Where(r => !Later(r.place, r.name)).Select(r => r.place + " " + r.name + " = " + r.text).OrderBy(r => r).ToList();
                CollectionAssert.AreEqual(expected, again, "imported again from that text");
            }
            finally { UnityEngine.Object.DestroyImmediate(copy); }
        }

        [Test]
        public void ALayer_IsTyped_AndOnlyLiteralSeenLayersAreDrawn()
        {
            var s = ThemeShadowText.Parse("inset 0 -16px 20px -10px rgba(20,17,13,.16), 0 0 0 var(--ts-line-mark-width) var(--ts-on-scrim), 0 0 0 0 transparent");
            Assert.AreEqual(3, s.layers.Count);
            var a = s.layers[0];
            Assert.AreEqual((true, 0f, -16f, 20f, -10f, 4), (a.inset, a.x, a.y, a.blur, a.spread, a.lengths));
            Assert.AreEqual(0.16f, a.colour.a, 1e-4f);
            Assert.AreEqual(("--ts-line-mark-width", "--ts-on-scrim"), (s.layers[1].spreadRole, s.layers[1].colourRole));
            Assert.AreEqual(1, ThemeShadowText.Layers(s).Count, "a role colour and a clear one are not drawn (as VolumeRule.Parse)");
            Assert.AreEqual(0, ThemeShadowText.Parse("none").layers.Count);
            Assert.AreEqual("none", ThemeShadowText.Write(ThemeShadowText.Parse("none")));
            const string graded = "inset 0 0 0 1.5px linear-gradient(#FFFFFF, rgba(255,255,255,.30)), 0 0 0 1px rgba(20,17,13,.30)";
            Assert.AreEqual(graded, ThemeShadowText.Write(ThemeShadowText.Parse(graded)), "a graded colour comes back byte for byte");
            var g = ThemeShadowText.Layers(ThemeShadowText.Parse(graded));
            Assert.AreEqual((2, true, false), (g.Count, g[0].Graded, g[1].Graded));
            Assert.AreEqual(0.3f, g[0].Bottom.a, 1e-4f);
            const string three = "inset 0 0 0 2.5px linear-gradient(rgba(255,255,255,1), rgba(255,255,255,.72) 38%, rgba(20,17,13,.40))";
            Assert.AreEqual(three, ThemeShadowText.Write(ThemeShadowText.Parse(three)), "a mid stop comes back byte for byte");
            var t = ThemeShadowText.Layers(ThemeShadowText.Parse(three));
            Assert.AreEqual((1, 0.38f, 0.72f), (t.Count, t[0].MidAt, UnityEngine.Mathf.Round(t[0].Mid.a * 100f) / 100f));
            Assert.IsTrue(ThemeShadowText.IsStops("0.002 0.055, 0.998 0.835"));
            Assert.IsFalse(ThemeShadowText.IsStops("0 0 0 0 transparent"));
        }
    }
}
