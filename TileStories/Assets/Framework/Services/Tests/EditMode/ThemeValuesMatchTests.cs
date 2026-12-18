// U-CL KIT-U1 (AT-263): the theme asset's level-1 values equal valores.md in the 4 looks, cell by cell; a changed cell turns it red.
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

        [Test]
        public void TheThemesLevel1Values_EqualValoresMd_InTheFourLooks()
        {
            var cells = SurfaceValues.Read(SurfaceValues.Text());
            Assert.AreEqual(SurfaceRule.Tokens.Length * SurfaceValues.Looks.Length, cells.Count, "precondition: every level-1 token is read in every look");
            CollectionAssert.AreEquivalent(SurfaceRule.Tokens, cells.Select(c => c.Token).Distinct(), "precondition: valores.md names exactly the rule's tokens");
            var differences = Differences(Shipped(), cells);
            Assert.IsEmpty(differences, "the theme differs from valores.md (TileStories/Theme/Import the App tab's surfaces):\n" + string.Join("\n", differences));
        }

        [Test]
        public void OneChangedCell_IsADifference()
        {
            var cells = SurfaceValues.Read(SurfaceValues.Text());
            var planted = cells.First(c => c.Token == SurfaceRule.N1Face && c.Style == "glass" && c.Mode == "light");
            string was = planted.Text;
            planted.Text = "rgba(1,2,3,.5)";
            var differences = Differences(Shipped(), cells);
            planted.Text = was;
            Assert.AreEqual(1, differences.Count, string.Join("\n", differences));
            StringAssert.Contains(SurfaceRule.N1Face, differences[0]);
        }
    }
}
