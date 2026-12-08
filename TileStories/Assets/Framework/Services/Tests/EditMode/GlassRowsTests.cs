using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // U-AT1: the App tab's glass rows (Glass opacity, Panel glass, Sheet glass, Stacked sheet glass) edit the theme asset's own value
    // per style x mode, and the one generated sheet carries the edit to every screen. Run on a copy of the shipped asset (never saved).
    [Category("Services")]
    public class GlassRowsTests
    {
        private ThemeAsset _copy;

        [SetUp]
        public void CopyTheShippedTheme() =>
            _copy = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath));

        [TearDown]
        public void DropTheCopy() => Object.DestroyImmediate(_copy);

        [Test]
        public void TheGlassRows_StandOnTokens_NextToGlassOpacity_EachBound()
        {
            var node = EditorIndex.Shared.Find("1.2.1").Node;
            var ids = node.RowsOf("ap:look").Select(r => r.Id).ToList();
            int at = ids.IndexOf(GlassRows.OpacityRow);
            Assert.GreaterOrEqual(at, 0, "Glass opacity on 1.2.1");
            CollectionAssert.AreEqual(new[] { GlassRows.OpacityRow, GlassRows.PanelRow, GlassRows.SheetRow, GlassRows.StackRow },
                ids.Skip(at).Take(4), "the glass rows side by side, in this order");
            foreach (var id in GlassRows.TokenOf.Keys)
            {
                var row = node.RowsOf("ap:look").First(r => r.Id == id);
                Assert.AreEqual(EditorIndex.CellThemeMode, row.Cell, id + ": one design cell per Theme x Mode");
                Assert.IsNotNull(row.Range, id + ": a slider");
                Assert.IsTrue(EditorRowDispatch.IsBound(row, r => GlassRows.TokenOf.ContainsKey(r)), id + ": drawn live");
            }
        }

        [TestCase("app.design-system.looks.panel-glass", "--ts-glass-panel", "rgba(251, 250, 247, 0.6)")]
        [TestCase("app.design-system.looks.sheet-glass", "--ts-glass-sheet", "rgba(251, 250, 247, 0.6)")]
        [TestCase("app.design-system.looks.stacked-sheet-glass", "--ts-glass-stack", "rgba(251, 250, 247, 0.6)")]
        [TestCase("app.design-system.looks.glass-opacity", GlassRule.Opacity, "0.6")]
        public void AnEdit_WritesTheStylesOwnValue_AndTheGeneratedSheet(string row, string token, string written)
        {
            Assert.AreEqual(token, GlassRows.TokenOf[row]);
            Assert.IsNotNull(GlassRows.Own(_copy, "glass", "light", token), "precondition: Premium sets its own");
            float dark = GlassRows.Own(_copy, "glass", "dark", token).Value;
            Assert.IsTrue(GlassRows.Set(_copy, "glass", "light", token, 0.6f));
            Assert.AreEqual(0.6f, GlassRows.Own(_copy, "glass", "light", token).Value, 1e-4f, "the cell holds the edit");
            Assert.AreEqual(dark, GlassRows.Own(_copy, "glass", "dark", token).Value, 1e-4f, "the other mode's cell is untouched");
            string sheet = ThemeUssGenerator.Generate(_copy, ThemeTableImport.AssetPath);
            StringAssert.Contains(".ts-style-glass.ts-mode-light {", sheet);
            int rule = sheet.IndexOf(".ts-style-glass.ts-mode-light {");
            string body = sheet.Substring(rule, sheet.IndexOf('}', rule) - rule);
            StringAssert.Contains(token + ": " + written + ";", body, "every screen reads it from the one sheet");
        }

        [Test]
        public void Playful_SetsNoGlassOfItsOwn_SoItsCellIsSolid_AndRefusesAnEdit()
        {
            foreach (var token in GlassRows.TokenOf.Values)
            {
                Assert.IsNull(GlassRows.Own(_copy, "balloons", "light", token), token + ": Playful draws its own ground");
                Assert.IsFalse(GlassRows.Set(_copy, "balloons", "light", token, 0.7f), token);
            }
        }

        // ST-88: a sheet over another is near solid in Premium, so the card's title never ghosts through the options
        [Test]
        public void TheStackedGlass_IsNearSolid_AndMoreSolidThanTheSheet()
        {
            foreach (var mode in new[] { "light", "dark" })
            {
                float stack = GlassRows.Own(_copy, "glass", mode, "--ts-glass-stack").Value;
                Assert.GreaterOrEqual(stack, 0.95f, mode);
                Assert.Greater(stack, GlassRows.Own(_copy, "glass", mode, "--ts-glass-sheet").Value, mode);
            }
        }
    }
}
