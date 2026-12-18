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
        public void TheMediaAndStageGlass_AreTheDecidedValues_PerStyleAndMode_AndTabIsReadOnly()
        {
            Assert.AreEqual(0.40f, GlassRows.Own(_copy, "glass", "light", "--ts-glass-media").Value, 1e-4f);
            Assert.AreEqual(0.48f, GlassRows.Own(_copy, "glass", "dark", "--ts-glass-media").Value, 1e-4f);
            foreach (string style in new[] { "glass", "balloons" })
                foreach (string mode in new[] { "light", "dark" })
                    Assert.AreEqual(0.30f, GlassRows.Own(_copy, style, mode, "--ts-glass-stage").Value, 1e-4f, "stage " + style + " " + mode);
            Assert.IsNull(GlassRows.Own(_copy, "balloons", "light", "--ts-glass-media"), "Playful: the row reads Solid");
            Assert.IsFalse(GlassRows.TokenOf.ContainsKey(GlassRows.TabRow), "Tab glass is derived, never edited");
            var table = _copy.ToTable();
            foreach (string mode in new[] { "light", "dark" })
                Assert.AreEqual(0.70f, _copy.ResolverFor(mode, new[] { "style-glass", "sun-bright" }).TryColour("--ts-glass-media", out var c) ? c.a : -1f, 1e-4f, "Bright light " + mode);
            Assert.IsTrue(_copy.ResolverFor("light", new[] { "style-balloons", "sun-bright" }).TryColour("--ts-glass-media", out var solid) && solid.a == 1f,
                "Playful under Bright light stays its solid face");
            Assert.IsNotNull(table);
        }

        [Test]
        public void TheGlassRows_StandOnTokens_NextToGlassOpacity_EachBound()
        {
            var node = EditorIndex.Shared.Find("app.design-system.looks").Node;
            var ids = node.RowsOf("ap:look").Select(r => r.Id).ToList();
            int at = ids.IndexOf(GlassRows.OpacityRow);
            Assert.GreaterOrEqual(at, 0, "Glass opacity on 1.2.1");
            CollectionAssert.AreEqual(new[] { GlassRows.OpacityRow, GlassRows.SheetRow, GlassRows.StackRow, GlassRows.MediaRow,
                    GlassRows.StageRow, GlassRows.TabRow }, ids.Skip(at).Take(6), "the glass rows side by side, in this order (Media, Stage, Tab after Stacked)");
            var surfaces = EditorIndex.Shared.Find(SurfaceRows.Node).Node;
            CollectionAssert.DoesNotContain(ids, GlassRows.PanelRow, "Panel glass edits a level-1 face: it moved to 1.2.2 (U-CL KIT-U1)");
            foreach (var id in GlassRows.TokenOf.Keys)
            {
                var row = (id == GlassRows.PanelRow ? surfaces.RowsOf(SurfaceRows.Part) : node.RowsOf("ap:look")).First(r => r.Id == id);
                Assert.AreEqual(EditorIndex.CellThemeMode, row.Cell, id + ": one design cell per Theme x Mode");
                Assert.IsNotNull(row.Range, id + ": a slider");
                Assert.IsTrue(EditorRowDispatch.IsBound(row, r => GlassRows.TokenOf.ContainsKey(r)), id + ": drawn live");
            }
        }

        [TestCase("app.design-system.looks.panel-glass", "--ts-glass-panel", "rgba(251, 250, 247, 0.6)")]
        [TestCase("app.design-system.looks.sheet-glass", "--ts-glass-sheet", "rgba(251, 250, 247, 0.6)")]
        [TestCase("app.design-system.looks.stacked-sheet-glass", "--ts-glass-stack", "rgba(251, 250, 247, 0.6)")]
        [TestCase("app.design-system.looks.media-glass", "--ts-glass-media", "rgba(251, 250, 247, 0.6)")]
        [TestCase("app.design-system.looks.stage-glass", "--ts-glass-stage", "rgba(251, 250, 247, 0.6)")]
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
        public void Playful_SetsItsPanelAndStageGlass_AndTheOtherRowsStaySolid()
        {
            foreach (string mode in new[] { "light", "dark" })
            {
                Assert.AreEqual(0.3f, GlassRows.Own(_copy, "balloons", mode, "--ts-glass-stage").Value, 0.001f, "MD-252 stage " + mode);
                Assert.AreEqual(mode == "light" ? 0.895f : 0.985f, GlassRows.Own(_copy, "balloons", mode, "--ts-glass-panel").Value, 0.001f, "AT-247 (V11) panel " + mode);
            }
            Assert.IsTrue(GlassRows.Set(_copy, "balloons", "light", "--ts-glass-panel", 0.66f), "Playful's own panel glass takes an edit");
            Assert.AreEqual(0.66f, GlassRows.Own(_copy, "balloons", "light", "--ts-glass-panel").Value, 1e-4f);
            foreach (var token in GlassRows.TokenOf.Values.Where(t => t != "--ts-glass-stage" && t != "--ts-glass-panel"))
            {
                Assert.IsNull(GlassRows.Own(_copy, "balloons", "light", token), token + ": Playful draws its own ground");
                Assert.IsFalse(GlassRows.Set(_copy, "balloons", "light", token, 0.7f), token);
            }
        }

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
