using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab to Unity theme parity test: every look's tokens and the sheet.
    // The Lab -> Unity parity test (M2 step 0 #1, the port of test10g): the shipped ThemeAsset, read as a table, resolves every look
    // exactly as the Lab does (LabThemeExpected, written by the Lab itself), and writes the Lab's sheet. Lab-only tokens (a shadow's
    // geometry, the layers) are not the asset's.
    [Category("Services")]
    public class ThemeParityTests
    {
        private const string AssetPath = "Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset";

        private static ThemeAsset Theme() => AssetDatabase.LoadAssetAtPath<ThemeAsset>(AssetPath);

        // The Lab's table without its Lab-only tokens (with Unity's kept values: what the asset holds)
        private static ThemeTable LabWithoutLabOnly(bool unityKeeps = false)
        {
            var lab = LabThemeFixture.Table();
            var t = new ThemeTable(lab.Key, lab.DefaultMode) { Type = lab.Type };
            void Copy(TokenSet from, TokenSet to, string mode = null)
            {
                foreach (var d in from.All)
                {
                    if (d.LabOnly) continue;
                    var keep = ThemeTableImport.UnityKeeps.FirstOrDefault(k => unityKeeps && k.token == d.Name && mode != null && k.mode == mode);
                    to.Add(keep.token != null ? new TokenDef(d.Name, d.Kind, keep.value, d.State) : d);
                }
            }
            Copy(lab.Shared, t.Shared, "");
            Copy(lab.Card, t.Card, "card");
            foreach (var m in lab.Modes) Copy(m.Tokens, t.AddMode(m.Key), m.Key);
            foreach (var o in lab.Knobs)
            {
                var c = new KnobOptionDef(o.Knob, o.Option, o.State, o.Style) { Type = o.Type };
                t.Knobs.Add(c);
                Copy(o.Shared, c.Shared);
                foreach (var m in o.Modes) Copy(m.Tokens, c.ModeSet(m.Key));
                if (o.Cut != null) Copy(o.Cut, c.Cut = new TokenSet());
                foreach (var kv in o.Own) c.Own[kv.Key] = kv.Value;
            }
            return t;
        }

        // Every look the Lab resolved: every name and value the same (colours by hex, any case); the lists name what differs
        [Test, Category("Core")]
        public void EveryLook_TheAssetResolvesEveryTokenAsTheLab()
        {
            var table = Theme().ToTable();
            var lab = LabWithoutLabOnly();
            var differ = new List<string>();
            int labOnly = 0, kept = 0;
            int matched = 0;
            foreach (var look in LabThemeExpected.Looks)
            {
                var picks = ThemeTableRuleTests.Picks(look[2]);
                string text = picks.TryGetValue("text", out var t) ? t : TextStepRule.Medium;
                var mine = ThemeTableRule.Resolve(table, look[1], picks, text);
                var held = ThemeTableRule.Resolve(lab, look[1], picks, text);
                foreach (var line in look.Skip(3))
                {
                    int eq = line.IndexOf('=');
                    string name = line.Substring(0, eq), want = line.Substring(eq + 1);
                    // - a value only a Lab-only token gives (a shadow's geometry, a layer) is not the asset's to hold
                    if (!string.Equals(held[name], want, System.StringComparison.OrdinalIgnoreCase)) { labOnly++; continue; }
                    string got = mine[name];
                    if (ThemeTableImport.UnityKeeps.Any(k => k.token == name && (k.mode == "" || k.mode == "card" || k.mode == look[1]) &&
                        string.Equals(k.value, got, System.StringComparison.OrdinalIgnoreCase))) { kept++; continue; }
                    if (got != null && string.Equals(got, want, System.StringComparison.OrdinalIgnoreCase)) matched++;
                    else differ.Add(look[0] + " " + name + ": Lab " + want + ", Unity " + (got ?? "(missing)"));
                }
            }
            Assert.Greater(matched, 6 * 300, "precondition: six looks of 300+ tokens each were compared");
            Assert.Less(labOnly, 6 * 15, "precondition: only the Lab-only values are left out");
            TestContext.WriteLine("[Parity] " + matched + " values match, " + differ.Count + " differ, " + kept + " Unity keeps, " + labOnly + " Lab-only (6 looks)");
            Assert.IsEmpty(differ, differ.Count + " differ (" + matched + " match):\n" + string.Join("\n", differ.Take(40)));
        }

        // The card-level metrics have one home, the theme: CardTokens.uss no longer declares any of them
        [Test]
        public void TheCardLevelMetrics_LiveOnlyInTheTheme()
        {
            string uss = File.ReadAllText("Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss");
            var declared = new HashSet<string>(Regex.Matches(uss, @"(--ts-[a-z0-9-]+)\s*:").Cast<Match>().Select(m => m.Groups[1].Value));
            var card = Theme().ToTable().Card.All;
            Assert.Greater(card.Count, 20, "precondition: the theme holds the Lab's card metrics");
            // - the two the card's C# reads from its own root (a custom property is only in the customStyle of the element that declares
            //   it, R8 S1): NavBarView and LocateFabView keep the card's 62 / 40 until the M2 card restyle takes the Lab's 64 / 48
            var ownForCSharp = new[] { "--ts-navbar-height", "--ts-navbar-disc-raised" };
            Assert.IsEmpty(card.Where(t => declared.Contains(t.Name) && !ownForCSharp.Contains(t.Name)).Select(t => t.Name),
                "declared twice: the theme and CardTokens.uss");
        }

        // The generated rules: the asset's sheet is the Lab's (its rules, order and USS values), Lab-only tokens aside -- what
        // GeneratedSheetSpecTests proves of the Lab's own table against the sheet the Lab writes
        [Test]
        public void TheSheet_TheAssetWritesTheLabsRules()
        {
            // - the formats' rules are Unity's precomputed calc() (GeneratedSheetSpec.FormatRules): the Lab's sheet has none
            List<(string sel, List<string> decls)> Uss(ThemeTable t) => GeneratedSheetSpec.Rules(t).Where(r => !r.Selector.Contains(GeneratedSheetSpec.FormatClassPrefix))
                .Select(r => (r.Selector, r.Declarations.Where(d => d.InUss).Select(d => d.Name + ":" + d.Uss.ToLowerInvariant()).ToList()))
                .Where(r => r.Item2.Count > 0).ToList();
            var want = Uss(LabWithoutLabOnly(unityKeeps: true));
            var got = Uss(Theme().ToTable());
            Assert.Greater(want.Count, 40, "precondition: the Lab's sheet");
            CollectionAssert.AreEqual(want.Select(r => r.sel), got.Select(r => r.sel), "the rules, in the Lab's order");
            for (int i = 0; i < want.Count; i++) CollectionAssert.AreEqual(want[i].decls, got[i].decls, want[i].sel);
        }
    }
}
