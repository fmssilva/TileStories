// The theme asset's values equal valores.md, cell by cell.
// Level-1 and level-2 values (with the light line, U-KIT-TOPBAR), level-3 picks, group colours and disc measures (U-CL KIT-U1..U3);
// «—» = the look has none; a changed cell turns it red.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Editor;
using TileStories.Services;

namespace TileStories.Tests
{
    [Category("Services")]
    public class ThemeValuesMatchTests
    {
        private static ThemeAsset Shipped() =>
            AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath) ?? throw new AssertionException("precondition: the theme asset at " + ThemeTableImport.AssetPath);

        private static string ValueOf(ThemeAsset asset, SurfaceValues.Cell c)
        {
            var set = SurfaceTokenImport.SetOf(asset, c.Style, c.Mode);
            if (set == null) return "no set";
            if (c.Pick) return Find(set.picks, c.Token, v => v);
            return c.Kind switch
            {
                TokenKind.Colours => Find(set.colours, c.Token, v => ColorUtility.ToHtmlStringRGBA(v)),
                TokenKind.Lengths => Find(set.lengths, c.Token, v => v.value.ToString("0.###", CultureInfo.InvariantCulture) + v.unit),
                TokenKind.Numbers => Find(set.numbers, c.Token, v => v.ToString("0.###", CultureInfo.InvariantCulture)),
                TokenKind.Shadows => Find(set.shadows, c.Token, ThemeShadowText.Write),
                TokenKind.Gradients => Find(set.fadeStops, c.Token, ThemeShadowText.WriteStops),
                _ => "no slot for " + c.Kind,
            };
        }

        private static string Find<T>(List<ThemeToken<T>> list, string name, System.Func<T, string> text)
        {
            int i = list.FindIndex(t => t.name == name);
            return i < 0 ? "missing" : text(list[i].value);
        }

        public static List<string> Differences(ThemeAsset asset, List<SurfaceValues.Cell> cells)
        {
            var wanted = Object.Instantiate(asset);
            try
            {
                SurfaceTokenImport.Apply(wanted, cells);
                return cells.Select(c => (c, has: ValueOf(asset, c), want: ValueOf(wanted, c))).Where(d => d.has != d.want)
                    .Select(d => d.c.Style + "/" + d.c.Mode + " " + d.c.Token + ": theme " + d.has + ", valores " + d.want).ToList();
            }
            finally
            {
                Object.DestroyImmediate(wanted);
            }
        }

        private static List<SurfaceValues.Cell> Level(string[] tokens) =>
            SurfaceValues.Read(SurfaceValues.Text()).Where(c => tokens.Contains(c.Token)).ToList();

        [Test]
        public void TheThemesLevel1Values_EqualValoresMd_InTheFourLooks()
        {
            var cells = Level(SurfaceRule.Tokens);
            Assert.AreEqual(SurfaceRule.Tokens.Length * SurfaceValues.Looks.Length, cells.Count, "precondition: every level-1 token is read in every look");
            var differences = Differences(Shipped(), cells);
            Assert.IsEmpty(differences, "the theme differs from valores.md (TileStories/Theme/Import the App tab's surfaces and lines):\n" + string.Join("\n", differences));
        }

        [Test]
        public void TheThemesLevel2Values_EqualValoresMd_InTheFourLooks()
        {
            var all = SurfaceValues.Read(SurfaceValues.Text());
            CollectionAssert.AreEquivalent(SurfaceRule.Tokens.Concat(LineRule.Tokens).Concat(TsDivider.Tokens).Concat(ButtonStateRule.Tokens).Concat(ComponentPicks.Tokens).Concat(ComponentPicks.Measures).Concat(IconColourRule.Tokens), all.Select(c => c.Token).Distinct(),
                "precondition: valores.md names exactly the level-1, level-2, level-3 and level-4 (KIT-U4A) rules' tokens");
            var cells = Level(LineRule.Tokens.Concat(TsDivider.Tokens).ToArray());
            Assert.That(cells.Count, Is.GreaterThan(LineRule.Tokens.Length * 2), "precondition: the level-2 rows are read");
            foreach (string playfulOnly in new[] { LineRule.HandInk, LineRule.HandTaper })
                Assert.IsFalse(cells.Any(c => c.Token == playfulOnly && c.Style == "glass"), "precondition: «—» leaves Premium without " + playfulOnly);
            var differences = Differences(Shipped(), cells);
            Assert.IsEmpty(differences, "the theme differs from valores.md (TileStories/Theme/Import the App tab's surfaces and lines):\n" + string.Join("\n", differences));
        }

        [Test]
        public void TheThemesLevel3PicksColoursAndMeasures_EqualValoresMd_InTheFourLooks()
        {
            var cells = Level(ButtonStateRule.Tokens);
            Assert.AreEqual(ButtonStateRule.Tokens.Length * SurfaceValues.Looks.Length, cells.Count, "precondition: every level-3 token is read in every look");
            foreach (var c in cells.Where(c => c.Pick)) Assert.DoesNotThrow(() => ElementPick.Parse(c.Text), c.Token + ": a pick of known words");
            var differences = Differences(Shipped(), cells);
            Assert.IsEmpty(differences, "the theme differs from valores.md (TileStories/Theme/Import the App tab's surfaces and lines):\n" + string.Join("\n", differences));
        }

        [TestCase(SurfaceRule.N1Face, "rgba(1,2,3,.5)")]
        [TestCase("--ts-el-disc-cta", "raised n3 +cta")]
        [TestCase("--ts-family-media", "#010203")]
        [TestCase(LineRule.GlintWidth, "3px")]
        [TestCase(LineRule.HaloState, "#010203")]
        public void OneChangedCell_IsADifference(string token, string planted)
        {
            var cells = SurfaceValues.Read(SurfaceValues.Text());
            var cell = cells.First(c => c.Token == token && c.Mode == "light");
            string was = cell.Text;
            cell.Text = planted;
            var differences = Differences(Shipped(), cells);
            cell.Text = was;
            Assert.AreEqual(1, differences.Count, string.Join("\n", differences));
            StringAssert.Contains(token, differences[0]);
        }
    }
}
