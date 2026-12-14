using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab to Unity theme parity test: every look's tokens and the sheet, against theme.json.
    // The Lab -> Unity parity test (the port of test10g): the shipped ThemeAsset, read as a table, resolves every look exactly as the Lab
    // does (theme.json's expected looks, written by the Lab itself) and writes the Lab's sheet. Lab-only tokens (a shadow's geometry,
    // the layers) are not the asset's; Unity's named differences are ThemeTableImport.UnityKeeps (a value) and UnityAdds (a token the Lab
    // retired that a Unity reader still draws with).
    [Category("Services")]
    public class ThemeParityTests
    {
        private const string AssetPath = ThemeTableImport.AssetPath;

        private static ThemeAsset Theme() => AssetDatabase.LoadAssetAtPath<ThemeAsset>(AssetPath);

        private static bool Named(string token, string mode, string value) =>
            ThemeTableImport.UnityKeeps.Concat(ThemeTableImport.UnityAdds).Any(k => k.token == token && (k.mode == "" || k.mode == "card" || k.mode == mode) &&
                string.Equals(k.value, value, System.StringComparison.OrdinalIgnoreCase));

        // The Lab's table without its Lab-only tokens, with Unity's named differences when asked (what the asset holds)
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
                var c = new StyleDef(st.Option, st.Name, st.Base, st.Material, st.State) { Type = st.Type };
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

        // Every look the Lab resolved: every name and value the same (colours by hex, any case); the lists name what differs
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
                foreach (var kv in look.Values)
                {
                    string name = kv.Key, want = kv.Value;
                    // - a value only a Lab-only token gives (a shadow's geometry, a layer) is not the asset's to hold
                    if (!string.Equals(held[name], want, System.StringComparison.OrdinalIgnoreCase)) { labOnly++; continue; }
                    string got = mine[name];
                    if (Named(name, look.Mode, got) || UnityAhead.Contains(name) || FollowsUnityAhead(look.Values, mine, want, got)) { kept++; continue; }
                    if (got != null && string.Equals(got, want, System.StringComparison.OrdinalIgnoreCase)) matched++;
                    else differ.Add(look.Name + " " + name + ": Lab " + want + ", Unity " + (got ?? "(missing)"));
                }
            }
            Assert.Greater(matched, 6 * 400, "precondition: six looks of 400+ tokens each were compared");
            Assert.Less(labOnly, 6 * 15, "precondition: only the Lab-only values are left out");
            TestContext.WriteLine("[Parity] " + matched + " values match, " + differ.Count + " differ, " + kept + " Unity keeps, " + labOnly + " Lab-only (6 looks)");
            Assert.IsEmpty(differ, differ.Count + " differ (" + matched + " match):\n" + string.Join("\n", differ.Take(40)));
        }

        // A token that reads a Unity-ahead token in this look (the bars' glass is --ts-glass-over): the Lab's value is the Lab's of that
        // token and Unity's is Unity's
        private static bool FollowsUnityAhead(List<KeyValuePair<string, string>> lab, ResolvedTheme mine, string want, string got) =>
            got != null && lab.Any(kv => UnityAhead.Contains(kv.Key) && mine[kv.Key] != null
                && string.Equals(kv.Value, want, System.StringComparison.OrdinalIgnoreCase) && string.Equals(mine[kv.Key], got, System.StringComparison.OrdinalIgnoreCase));

        // The asset holds the Lab's catalogue, Themes and materials as the Lab does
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
                CollectionAssert.IsSubsetOf(s.Own.ToList(), m.Own.ToList(), s.Option + ": its own picks (data other domains declare may follow)");
                Assert.AreEqual(s.Material, m.Material, s.Option + ": its material");
            }
            CollectionAssert.IsEmpty(mine.Knobs.Where(o => o.Knob == "style" || o.Knob == "glass" || o.Knob == "cards").Select(o => o.Knob + "-" + o.Option),
                "no style knob option (the catalogue holds the styles), no Glass, no Block cards (V7a)");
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
            //   it, R8 S1): NavBarView keeps the card's 62 / 40 until the M2 card restyle takes the Lab's 64 / 48
            var ownForCSharp = new[] { "--ts-navbar-height", "--ts-navbar-disc-raised" };
            Assert.IsEmpty(card.Where(t => declared.Contains(t.Name) && !ownForCSharp.Contains(t.Name)).Select(t => t.Name),
                "declared twice: the theme and CardTokens.uss");
        }

        // The generated rules: the asset's sheet is the Lab's (its rules, order and USS values), Lab-only tokens aside -- what
        // GeneratedSheetSpecTests proves of the Lab's own table against the sheet the Lab writes
        // Tokens a round decided in Unity ahead of the Lab (NB-58: Premium light's darker CTA gold; NB-57: Premium glass volume + drop raised to read on the AR screen; UAR1 #10b: Playful dark Guide Normal a mid amber + dark ink; OT-110: the Balloon material's main lip; U-GL1/ST-82: the glass roles bar, panel and sheet, Premium light and dark panels and sheets a touch see-through; ST-85: Premium light bars' glass 62 %, so the glass it derives; ST-88: the stacked sheet's glass; MD-02/252/312/385: the media, stage and button-tab glass roles; OT-131: the Saved role; DC-95/101: Gold ink; DC-78/99: the recorder's veil; DC-100 a: the raised field; DC-152/155, LY2-34: the Live lights and comet, the veil's glass, the raised volume; MD-623: the Animate family); delete each once the Lab writes it (list: design_review/unity_ahead_tokens.md)
        private static readonly HashSet<string> UnityAhead = new() { "--ts-navbar-cta-ink", "--ts-gold-ink", "--ts-veil", "--ts-field-raised", "--ts-glass-volume", "--ts-glass-drop", "--ts-role-guide", "--ts-role-guide-lip", "--ts-role-guide-ink", "--ts-mat-balloon-lip", "--ts-role-saved", "--ts-role-saved-lip", "--ts-role-saved-ink", "--ts-glass-bar", "--ts-glass-panel", "--ts-glass-sheet", "--ts-glass-opacity", "--ts-glass-over", "--ts-glass-read", "--ts-glass-stack", "--ts-glass-media", "--ts-glass-stage", "--ts-glass-tab", "--ts-duration-page-open", "--ts-frame-under", "--ts-frame-close", "--ts-read-head", "--ts-read-tail", "--ts-live-light-1", "--ts-live-light-2", "--ts-live-light-3", "--ts-live-comet-width", "--ts-veil-glass", "--ts-raised-volume", "--ts-raised-drop", "--ts-family-animate", "--ts-family-animate-ink", "--ts-family-animate-text", "--ts-family-animate-light", "--ts-family-animate-light-2", "--ts-family-animate-sweep", "--ts-family-animate-glass" };

        [Test]
        public void TheSheet_TheAssetWritesTheLabsRules()
        {
            // - the formats' rules are Unity's precomputed calc() (GeneratedSheetSpec.FormatRules): the Lab's sheet has none
            List<(string sel, List<string> decls)> Uss(ThemeTable t) => GeneratedSheetSpec.Rules(t).Where(r => !r.Selector.Contains(GeneratedSheetSpec.FormatClassPrefix))
                .Select(r => (r.Selector, r.Declarations.Where(d => d.InUss && !UnityAhead.Contains(d.Name)).Select(d => d.Name + ":" + d.Uss.ToLowerInvariant()).ToList()))
                .Where(r => r.Item2.Count > 0).ToList();
            var want = Uss(LabWithoutLabOnly(unityNamed: true));
            var got = Uss(Theme().ToTable());
            Assert.Greater(want.Count, 40, "precondition: the Lab's sheet");
            CollectionAssert.AreEqual(want.Select(r => r.sel), got.Select(r => r.sel), "the rules, in the Lab's order");
            for (int i = 0; i < want.Count; i++) CollectionAssert.AreEqual(want[i].decls, got[i].decls, want[i].sel);
        }
    }
}
