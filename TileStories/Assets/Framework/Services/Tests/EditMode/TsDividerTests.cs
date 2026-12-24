// TsDivider, the one separator: five forms, their motions, Reduce Motion, one owner.
// Forms and old names; Drift only on a mosaic or a picture; under Reduce Motion the tile line and the flourish stand whole and still;
// no separator drawn outside the kit (mirrors kit_lint section 17).
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class TsDividerTests
    {
        private static VisualElement Under(params string[] classes)
        {
            var app = new VisualElement();
            app.AddToClassList(ThemeController.AppClass);
            var e = new VisualElement();
            foreach (string c in classes) e.AddToClassList(c);
            app.Add(e);
            return e;
        }

        [Test]
        public void FiveForms_ByName_OldAndUnknownNamesReadAsTheBaseLine()
        {
            CollectionAssert.AreEqual(new[] { "track", "light", "symbol", "tiles", "flourish" }, TsDivider.Forms);
            CollectionAssert.AreEqual(new[] { "Base line", "Light line", "Line with symbol", "Tile line", "Important line" }, TsDivider.FormNames);
            Assert.AreEqual(TsDivider.Track, TsDivider.Of("rail"), "the old rail is the base line");
            Assert.AreEqual(TsDivider.Track, TsDivider.Of("unknown"));
            Assert.AreEqual(TsDivider.Track, TsDivider.Of(null));
            foreach (string form in TsDivider.Forms)
            {
                var d = new TsDivider(form);
                Assert.AreEqual(form, d.Form);
                Assert.AreEqual(new[] { "ts-divider--" + form }, d.GetClasses().Where(c => TsDivider.Forms.Any(f => c == "ts-divider--" + f)).ToArray(), form + ": one form class");
                Assert.AreEqual(PickingMode.Ignore, d.pickingMode, form + ": a line takes no tap");
            }
            Assert.IsNotNull(new TsDivider(TsDivider.Symbol).SymbolIcon, "the symbol line holds its icon");
            Assert.AreEqual(TsDivider.DefaultSymbol, new TsDivider(TsDivider.Symbol).SymbolNow, "azulejo by default");
            Assert.AreEqual("star", new TsDivider(TsDivider.Symbol) { SymbolName = "star" }.SymbolNow, "a client may name any symbol");
        }

        [Test]
        public void Motion_DriftOnlyOnAMosaicOrAPicture_TheFlourishDraws_TheLinesStandStill()
        {
            Assert.AreEqual(TsDivider.Reveal, new TsDivider(TsDivider.Tiles).MotionNow, "the tile line reveals by default");
            Assert.AreEqual(TsDivider.Reveal, new TsDivider(TsDivider.Tiles) { Motion = TsDivider.Drift }.MotionNow, "a tile row never drifts: it reveals");
            Assert.AreEqual(TsDivider.Drift, new TsDivider(TsDivider.Tiles) { Motion = TsDivider.Drift, Pattern = TsDivider.Mosaic }.MotionNow, "a mosaic drifts");
            var picture = new TsDivider(TsDivider.Tiles) { Motion = TsDivider.Drift, Picture = Texture2D.whiteTexture };
            Assert.AreEqual("picture", picture.PatternNow);
            Assert.AreEqual(TsDivider.Drift, picture.MotionNow, "a picture drifts");
            Assert.AreEqual(TsDivider.Still, new TsDivider(TsDivider.Tiles) { Motion = TsDivider.Still }.MotionNow);
            Assert.AreEqual(TsDivider.Draw, new TsDivider(TsDivider.Flourish).MotionNow, "the important line draws itself in");
            Assert.AreEqual(TsDivider.Still, new TsDivider(TsDivider.Flourish) { Motion = TsDivider.Still }.MotionNow);
            foreach (string form in new[] { TsDivider.Track, TsDivider.Light, TsDivider.Symbol })
                Assert.AreEqual(TsDivider.Still, new TsDivider(form) { Motion = TsDivider.Drift }.MotionNow, form + ": no motion");
        }

        [Test]
        public void ReduceMotion_TheTileLineAndTheFlourishStandWholeAndStill([Values("tiles", "flourish")] string form)
        {
            var follow = new TsDivider(form);
            Under().Add(follow);
            follow.Progress = 0.3f;
            Assert.AreEqual(0.3f, follow.Progress, 1e-4f, form + ": precondition: it moves with the scroll when motion plays");

            var reduced = new TsDivider(form) { Motion = form == TsDivider.Tiles ? TsDivider.Drift : TsDivider.Auto, Pattern = TsDivider.Mosaic };
            Under(UiMotion.ReducedClass).Add(reduced);
            reduced.Progress = 0f;
            Assert.AreEqual(1f, reduced.Progress, form + ": Reduce Motion: whole from the start");
            reduced.Progress = 0.5f;
            Assert.AreEqual(1f, reduced.Progress, form + ": and stays whole");
            Assert.IsFalse(reduced.Drifting, form + ": no drift");
            Assert.AreEqual(0f, reduced.DriftOffset, form + ": still");
            Assert.IsFalse(reduced.Playing, form + ": nothing draws in");
        }

        private static readonly Regex SeparatorCs = new(@"\bclass\s+\w*(?:Divider|Separator)\w*\s*:\s*VisualElement\b"
                                                        + @"|\b\w*(?:Divider|Separator)\w*\s*\.\s*style\s*\.\s*(?:height|backgroundColor|border\w*(?:Width|Color))\s*=(?!=)");
        private static readonly Regex SeparatorRule = new(@"([^{}]+)\{([^}]*)\}");
        private static readonly Regex SeparatorSelector = new("divider|separator");
        private static readonly Regex SeparatorLook = new(@"(?:^|;|\s)(?:background-color|border-[a-z-]*(?:width|color)|height)\s*:");
        private const string Owner = "Assets/Framework/Services/Runtime/Ui/Components/Lists/";

        [Test]
        public void NoSeparatorIsDrawnOutsideTheKit()
        {
            string root = Path.GetDirectoryName(Application.dataPath).Replace('\\', '/') + "/";
            var found = new System.Collections.Generic.List<string>();
            int read = 0;
            foreach (string full in Directory.EnumerateFiles(Application.dataPath, "*.*", SearchOption.AllDirectories))
            {
                string p = full.Replace('\\', '/').Substring(root.Length);
                bool cs = p.EndsWith(".cs"), uss = p.EndsWith(".uss");
                if (!(cs || uss) || p.StartsWith(Owner) || !p.Contains("/Runtime/") || p.Contains("/Tests/") || p.Contains("/Editor/") || p.Contains("/Generated/"))
                    continue;
                read++;
                string text = File.ReadAllText(full);
                if (cs)
                {
                    string code = Regex.Replace(Regex.Replace(text, @"//[^\n]*", ""), "\"(?:[^\"\\\\\\n]|\\\\.)*\"", "\"\"");
                    found.AddRange(SeparatorCs.Matches(code).Cast<Match>().Select(m => p + ": " + m.Value));
                }
                else
                {
                    string sheet = Regex.Replace(text, @"/\*.*?\*/", "", RegexOptions.Singleline);
                    found.AddRange(SeparatorRule.Matches(sheet).Cast<Match>()
                        .Where(m => SeparatorSelector.IsMatch(m.Groups[1].Value) && SeparatorLook.IsMatch(m.Groups[2].Value))
                        .Select(m => p + ": " + m.Groups[1].Value.Trim()));
                }
            }
            Assert.Greater(read, 300, "precondition: the runtime code and sheets were read");
            CollectionAssert.IsEmpty(found, "every separator is TsDivider (kit.md «Lists»): a client keeps only its place, never draws the line");
        }
    }
}
