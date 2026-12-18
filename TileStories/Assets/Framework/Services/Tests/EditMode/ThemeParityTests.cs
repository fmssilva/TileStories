using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab to Unity theme parity test (the port of test10g): the shipped ThemeAsset resolves every look as the Lab does and writes its sheet.
    // Lab-only tokens are not the asset's; Unity's named differences are ThemeTableImport.UnityKeeps, UnityAdds and UnityAhead (also per place).
    // theme.json holds the Lab's expected looks.
    [Category("Services")]
    public class ThemeParityTests
    {
        private const string AssetPath = ThemeTableImport.AssetPath;

        private static ThemeAsset Theme() => AssetDatabase.LoadAssetAtPath<ThemeAsset>(AssetPath);

        private static bool Named(string token, string mode, string value) =>
            ThemeTableImport.UnityKeeps.Concat(ThemeTableImport.UnityAdds).Any(k => k.token == token && (k.mode == "" || k.mode == "card" || k.mode == mode) &&
                string.Equals(k.value, value, System.StringComparison.OrdinalIgnoreCase));

        private static bool PickedByUnity(ThemeTable table, string token, string value) =>
            ThemeTableImport.UnityPicks.Any(p => table.Knobs.Any(o => o.Knob == p.knob && o.Option == p.option &&
                o.Shared.All.Any(d => d.Name == token && string.Equals(d.Value, value, System.StringComparison.OrdinalIgnoreCase))));

        private static ThemeTable LabWithoutLabOnly(bool unityNamed = false)
        {
            var lab = LabThemeJson.Load().Table;
            var t = new ThemeTable(lab.Key, lab.DefaultMode) { Type = lab.Type };
            void Copy(TokenSet from, TokenSet to, string mode = null)
            {
                foreach (var d in from.All)
                {
                    if (d.LabOnly && d.Kind != TokenKind.Shadows) continue;
                    var keep = ThemeTableImport.UnityKeeps.FirstOrDefault(k => unityNamed && k.token == d.Name && mode != null && k.mode == mode);
                    to.Add(keep.token != null ? new TokenDef(d.Name, d.Kind, keep.value, d.State) : d);
                }
                if (unityNamed && mode != null)
                    foreach (var add in ThemeTableImport.UnityAdds.Where(a => a.mode == mode)) to.Add(new TokenDef(add.token, ThemeTableImport.KindOf(add.value), add.value));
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
            }
            foreach (var st in lab.StyleDefs)
            {
                var c = new StyleDef(st.Option, st.Name, st.Base, st.Material, st.State) { Type = unityNamed && ThemeTableImport.UnityDisplayFaces.TryGetValue(st.Option, out var face) ? new ThemeTypeDef(face.font) : st.Type };
                t.StyleDefs.Add(c);
                Copy(st.Palette, c.Palette);
                Copy(st.Shared, c.Shared);
                foreach (var m in st.Modes) Copy(m.Tokens, c.ModeSet(m.Key));
                foreach (var kv in st.Own) c.Own[kv.Key] = kv.Value;
            }
            t.ThemeStyles.AddRange(lab.ThemeStyles);
            t.Materials.AddRange(lab.Materials);
            return t;
        }

        [Test, Category("Core")]
        public void EveryLook_TheAssetResolvesEveryTokenAsTheLab()
        {
            var table = Theme().ToTable();
            var lab = LabWithoutLabOnly();
            var differ = new List<string>();
            int labOnly = 0, kept = 0, matched = 0;
            foreach (var look in LabThemeJson.Load().Looks)
            {
                string text = look.Picks.TryGetValue("text", out var t) ? t : TextStepRule.Medium;
                var mine = ThemeTableRule.Resolve(table, look.Mode, look.Picks, text);
                var held = ThemeTableRule.Resolve(lab, look.Mode, look.Picks, text);
                var ahead = new HashSet<string>(look.Values.Select(kv => kv.Key).Where(n => UnityAhead.Contains(n) || AheadHere(look, n) || ThemeTableImport.Retired.Contains(n))); // AT-261: retired names are not Unity's
                foreach (var kv in look.Values)
                {
                    string name = kv.Key, want = kv.Value;
                    if (!string.Equals(held[name], want, System.StringComparison.OrdinalIgnoreCase)) { labOnly++; continue; }
                    string got = mine[name];
                    if (Named(name, look.Mode, got) || ahead.Contains(name) || FollowsUnityAhead(look.Values, ahead, mine, want, got) || PickedByUnity(table, name, got)) { kept++; continue; }
                    if (got != null && string.Equals(got, want, System.StringComparison.OrdinalIgnoreCase)) matched++;
                    else differ.Add(look.Name + " " + name + ": Lab " + want + ", Unity " + (got ?? "(missing)"));
                }
            }
            Assert.Greater(matched, 6 * 380, "precondition: six looks of 380+ tokens each were compared (AT-261: the retired names gone)");
            Assert.Less(labOnly, 6 * 15, "precondition: only the Lab-only values are left out");
            TestContext.WriteLine("[Parity] " + matched + " values match, " + differ.Count + " differ, " + kept + " Unity keeps, " + labOnly + " Lab-only (6 looks)");
            Assert.IsEmpty(differ, differ.Count + " differ (" + matched + " match):\n" + string.Join("\n", differ.Take(40)));
        }

        // Unity-ahead at the look's places: its style's mode and each knob option it picks (knob:accent/marigold/mode:light)
        private static bool AheadHere(LabThemeJson.Look look, string name) =>
            ThemeTableImport.AheadAt("style:" + look.Picks.GetValueOrDefault("style", "") + "/mode:" + look.Mode, name)
            || look.Picks.Any(p => p.Key != "style" && ThemeTableImport.AheadAt("knob:" + p.Key + "/" + p.Value + "/mode:" + look.Mode, name));

        private static bool FollowsUnityAhead(List<KeyValuePair<string, string>> lab, HashSet<string> ahead, ResolvedTheme mine, string want, string got) =>
            got != null && lab.Any(kv => ahead.Contains(kv.Key) && mine[kv.Key] != null
                && string.Equals(kv.Value, want, System.StringComparison.OrdinalIgnoreCase) && string.Equals(mine[kv.Key], got, System.StringComparison.OrdinalIgnoreCase));

        [Test]
        public void TheCatalogue_TheThemes_TheMaterials_AsTheLabHoldsThem()
        {
            var mine = Theme().ToTable();
            var lab = LabThemeJson.Load().Table;
            CollectionAssert.AreEqual(lab.Styles, mine.Styles, "the style catalogue");
            CollectionAssert.AreEqual(lab.ThemeStyles, mine.ThemeStyles, "each Theme's style");
            CollectionAssert.AreEqual(lab.Materials.Select(m => m.Key + ":" + string.Join(",", m.Options.Select(o => o.Key + "=" + o.Value))),
                mine.Materials.Select(m => m.Key + ":" + string.Join(",", m.Options.Select(o => o.Key + "=" + o.Value))), "the materials and their options");
            foreach (var s in lab.StyleDefs)
            {
                var m = mine.Style(s.Option);
                CollectionAssert.IsSubsetOf(ThemeTableImport.OwnPicks(s.Option, s.Own).ToList(), m.Own.ToList(), s.Option + ": its own picks, Unity's picks over them (data other domains declare may follow)");
                Assert.AreEqual(s.Material, m.Material, s.Option + ": its material");
            }
            CollectionAssert.IsEmpty(mine.Knobs.Where(o => o.Knob == "style" || o.Knob == "glass" || o.Knob == "cards").Select(o => o.Knob + "-" + o.Option),
                "no style knob option (the catalogue holds the styles), no Glass, no Block cards (V7a)");
        }

        [Test]
        public void TheCardLevelMetrics_LiveOnlyInTheTheme()
        {
            string uss = File.ReadAllText("Assets/Framework/Card/Runtime/Sheet/Screen/CardTokens.uss");
            var declared = new HashSet<string>(Regex.Matches(uss, @"(--ts-[a-z0-9-]+)\s*:").Cast<Match>().Select(m => m.Groups[1].Value));
            var card = Theme().ToTable().Card.All;
            Assert.Greater(card.Count, 20, "precondition: the theme holds the Lab's card metrics");
            var ownForCSharp = new[] { "--ts-navbar-height", "--ts-navbar-disc-raised" };
            Assert.IsEmpty(card.Where(t => declared.Contains(t.Name) && !ownForCSharp.Contains(t.Name)).Select(t => t.Name),
                "declared twice: the theme and CardTokens.uss");
        }

        private static readonly IReadOnlyCollection<string> UnityAhead = ThemeTableImport.UnityAhead;

        [Test]
        public void TheSheet_TheAssetWritesTheLabsRules()
        {
            List<(string sel, List<string> decls)> Uss(ThemeTable t) => GeneratedSheetSpec.Rules(t).Where(r => !r.Selector.Contains(GeneratedSheetSpec.FormatClassPrefix))
                .Select(r => (r.Selector, r.Declarations.Where(d => d.InUss && !UnityAhead.Contains(d.Name) && !ThemeTableImport.AheadIn(r.Selector, d.Name) && !ThemeTableImport.Retired.Contains(d.Name)).Select(d => d.Name + ":" + d.Uss.ToLowerInvariant()).ToList()))
                .Where(r => r.Item2.Count > 0).ToList();
            var want = Uss(LabWithoutLabOnly(unityNamed: true));
            var got = Uss(Theme().ToTable());
            Assert.Greater(want.Count, 40, "precondition: the Lab's sheet");
            CollectionAssert.AreEqual(want.Select(r => r.sel), got.Select(r => r.sel), "the rules, in the Lab's order");
            for (int i = 0; i < want.Count; i++) CollectionAssert.AreEqual(want[i].decls, got[i].decls, want[i].sel);
        }
    }
}
