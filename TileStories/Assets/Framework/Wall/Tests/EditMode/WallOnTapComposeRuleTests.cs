// Tests for OnTapComposeRule against the Lab's composer digest
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // On tap's composer (src/world/on-tap-compose.js, rounds L2b, L3b-L3e): test15n [compose]'s resolver over every pickable combination on
    // every recipe (no declared need broken, the body never changed, never a silent change, the Lab's own answers by digest), [recipes]
    // (each round-trips), [fallback] (the named warnings), the greyed options (tapOptionWhy), the cascades (tapCascade) and the cells, on the
    // Lab's registries (LabComposeExpected, generated from the committed Lab)
    [Category("Wall")]
    public class WallOnTapComposeRuleTests
    {
        private static Dictionary<string, string> Over(string s) =>
            s == "" ? new Dictionary<string, string>() : s.Split(',').ToDictionary(x => x.Split('=')[0], x => x.Split('=')[1]);

        private static TapEnv Env(string width, string roles) => new TapEnv(double.Parse(width, CultureInfo.InvariantCulture), roles == "true");

        private static string PlanStr(TapPlan p) => string.Join(",", OnTapComposeRule.Order.Select(k => p[k]));

        [Test]
        public void TheRegistriesAndRecipes_AreTheLabs_12Parts58Options12Recipes()
        {
            CollectionAssert.AreEqual(LabComposeExpected.Order, OnTapComposeRule.Order);
            Assert.AreEqual(OnTapComposeRule.Body, OnTapComposeRule.Order[0], "Body resolves first: nothing before it can move it");
            CollectionAssert.AreEqual(OnTapComposeRule.Order, OnTapComposeRule.Parts.Select(p => p.Key), "the registries in the order they resolve");
            Assert.AreEqual(12, OnTapComposeRule.Parts.Count);
            Assert.AreEqual(58, OnTapComposeRule.Parts.Sum(p => p.Options.Count));
            var order = OnTapComposeRule.Order.ToList();
            foreach (var lp in LabComposeExpected.Parts())
            {
                var p = OnTapComposeRule.Registry.Part(lp.Key);
                Assert.AreEqual((lp.Name, lp.Help), (p.Name, p.Help), lp.Key);
                CollectionAssert.AreEqual(lp.Options.Select(o => o.Key), p.Options.Select(o => o.Key), lp.Key);
                foreach (var lo in lp.Options)
                {
                    var d = p.Def(lo.Key);
                    var what = lp.Key + "." + lo.Key;
                    Assert.AreEqual((lo.Name, lo.Unity, lo.Cost, lo.Unused), (d.Name, d.UnityPath, d.Cost, d.Unused), what);
                    CollectionAssert.AreEqual(lo.Needs, d.Needs.Select(x => x + "|" + x.Why), what);
                    if (lo.Uses == null) Assert.IsNull(d.Uses, what);
                    else CollectionAssert.AreEqual(lo.Uses, d.Uses, what);
                    Assert.IsTrue(EffectKinds.CostPoints.ContainsKey(d.Cost), what + ": a cost class of the effects");
                    if (lp.Key == OnTapComposeRule.Body) Assert.IsEmpty(d.Needs, what + ": the body never yields");
                    foreach (var n in d.Needs.SelectMany(x => x.Any ?? new[] { x }).Where(x => x.Env == null))
                        Assert.Less(order.IndexOf(n.Part), order.IndexOf(lp.Key), what + ": a need reads a part resolved before it");
                }
            }
            Assert.AreEqual(12, OnTapComposeRule.Recipes.Count);
            CollectionAssert.AreEqual(LabComposeExpected.Recipes.Select(r => string.Join("|", r)),
                OnTapComposeRule.Recipes.Select(r => r.Key + "|" + r.Name + "|" + r.Focus + "|" + string.Join(",", OnTapComposeRule.Order.Select(k => r.Parts[k]))));

            var num = new Dictionary<string, double>
            {
                ["halo_pt"] = OnTapDecl.HaloPt, ["ring_pt"] = OnTapDecl.RingPt, ["balloon_band"] = OnTapDecl.BalloonBand,
                ["idle_max_pt"] = OnTapDecl.IdleMaxPt, ["idle_max_deg"] = OnTapDecl.IdleMaxDeg, ["idle_hold_s"] = OnTapDecl.IdleHoldS,
                ["lift_cm"] = OnTapDecl.LiftCm, ["lift_max_cm"] = OnTapDecl.LiftMaxCm, ["land_pt"] = OnTapDecl.LandPt,
                ["layer_k.pic"] = OnTapDecl.LayerK.Pic, ["layer_k.words"] = OnTapDecl.LayerK.Words, ["layer_k.btns"] = OnTapDecl.LayerK.Btns,
                ["scrim.min"] = OnTapDecl.Scrim.Min, ["scrim.max"] = OnTapDecl.Scrim.Max, ["scrim.step"] = OnTapDecl.Scrim.Step, ["scrim.target"] = OnTapDecl.Scrim.Target,
                ["ramp.paper_lum"] = OnTapDecl.Ramp.PaperLum, ["ramp.deep_lum"] = OnTapDecl.Ramp.DeepLum, ["ramp.start"] = OnTapDecl.Ramp.Start, ["ramp.foot"] = OnTapDecl.Ramp.Foot,
                ["ramp.steps"] = OnTapDecl.Ramp.Steps, ["ramp.min_clear_pt"] = OnTapDecl.Ramp.MinClearPt,
            };
            foreach (var kv in OnTapDecl.LinePt) num["line_pt." + kv.Key] = kv.Value;
            var B = OnTapDecl.Bunch;
            void Arr(string k, double[] a) { for (int i = 0; i < a.Length; i++) num[k + "[" + i + "]"] = a[i]; }
            num["bunch.gap_pt"] = B.GapPt; Arr("bunch.sizes", B.Sizes); Arr("bunch.tie_pt", B.TiePt); num["bunch.tie_h"] = B.TieH; num["bunch.hand_pt"] = B.HandPt;
            Arr("bunch.pic_at", B.PicAt); num["bunch.slot_ref_pt"] = B.SlotRefPt;
            for (int i = 0; i < B.Slots.Length; i++) { num["bunch.slots[" + i + "].x"] = B.Slots[i][0]; num["bunch.slots[" + i + "].y"] = B.Slots[i][1]; }
            num["bunch.pic_slot.x"] = B.PicSlot[0]; num["bunch.pic_slot.y"] = B.PicSlot[1]; num["bunch.knot_pt"] = B.KnotPt; num["bunch.rib_pt"] = B.RibPt; num["bunch.turn_deg"] = B.TurnDeg;
            num["row.compact_pt"] = OnTapDecl.Row.CompactPt; num["row.pill_pt"] = OnTapDecl.Row.PillPt; num["row.pad_pt"] = OnTapDecl.Row.PadPt;
            num["bunch.kinds.r_pt"] = B.KindsRPt; num["bunch.kinds.from_deg"] = B.KindsFromDeg; num["bunch.kinds.to_deg"] = B.KindsToDeg;
            num["bunch.land_k"] = B.LandK; num["bunch.land_r_k"] = B.LandRK; num["bunch.land_from_deg"] = B.LandFromDeg; num["bunch.land_to_deg"] = B.LandToDeg;
            num["bunch.big_from_deg"] = B.BigFromDeg; num["bunch.big_to_deg"] = B.BigToDeg;
            CollectionAssert.AreEquivalent(LabComposeExpected.DeclNum, num, "TAP_DECL, every number (the passive rows)");
            CollectionAssert.AreEquivalent(LabComposeExpected.DeclStr, new Dictionary<string, string> { ["ramp.light"] = OnTapDecl.Ramp.Light, ["ramp.dark"] = OnTapDecl.Ramp.Dark });
            Assert.IsTrue(OnTapDecl.Landscape(329) && !OnTapDecl.Landscape(330), "a band shorter than land_pt is landscape");
        }

        [Test]
        public void EveryPickableCombination_OnEveryRecipe_KeepsTheBody_BreaksNoNeed_NamesEveryChange_AndAnswersAsTheLab()
        {
            var reg = OnTapComposeRule.Registry;
            string[] Keys(string part) => reg.Part(part).Options.Select(o => o.Key).ToArray();
            string[] bodies = Keys("body"), layers = Keys("layers"), pictures = Keys("picture"), places = Keys("place"), lines = Keys("line"), subs = Keys("sub"), lifts = Keys("lift");
            uint h = 2166136261;
            int count = 0;
            var bad = new List<string>();
            var warnCount = new Dictionary<string, int>();
            var unusedCount = new Dictionary<string, int>();
            var over = new Dictionary<string, string>();
            foreach (var r in OnTapComposeRule.Recipes)
            foreach (var width in new[] { 390, 844 })
            foreach (var roles in new[] { true, false })
            {
                var env = new TapEnv(width, roles);
                string widthText = width.ToString(CultureInfo.InvariantCulture), rolesText = roles ? "true" : "false";
                foreach (var body in bodies)
                foreach (var ly in layers)
                foreach (var pic in pictures)
                foreach (var place in places)
                foreach (var line in lines)
                foreach (var sub in subs)
                foreach (var lift in lifts)
                {
                    over["body"] = body; over["layers"] = ly; over["picture"] = pic; over["place"] = place; over["line"] = line; over["sub"] = sub; over["lift"] = lift;
                    var p = OnTapComposeRule.Resolve(r.Key, over, env);
                    if (bad.Count < 12)
                    {
                        if (p[OnTapComposeRule.Body] != body) bad.Add(r.Key + " " + width + ": the body " + body + " became " + p[OnTapComposeRule.Body]);
                        foreach (var part in reg.Parts)
                        {
                            string v = p[part.Key], want = over.TryGetValue(part.Key, out var o) ? o : r.Parts[part.Key];
                            int named = 0;
                            TapComposeWarning w0 = null;
                            foreach (var w in p.Warnings)
                                if (w.Part == part.Key) { named++; w0 = w; }
                            if (p.IsUnused(part.Key))
                            {
                                if (named != 0) bad.Add(r.Key + ": unused " + part.Key + " warned");
                                continue;
                            }
                            if (OnTapComposeRule.NeedFail(part.Def(v), p.Parts, env) is TapNeed f) bad.Add(r.Key + " " + body + ": " + part.Key + " " + v + " breaks " + f.Why);
                            if (v == want && named != 0) bad.Add(r.Key + ": " + part.Key + " kept but warned");
                            if (v != want && (named != 1 || w0.Got != v || !w0.Text.EndsWith(": using " + part.Def(v).Name)))
                                bad.Add(r.Key + " " + body + ": " + part.Key + " " + want + " -> " + v + " not named once");
                        }
                    }
                    foreach (var w in p.Warnings) warnCount[w.Text] = (warnCount.TryGetValue(w.Text, out var c) ? c : 0) + 1;
                    foreach (var u in p.Unused) unusedCount[u] = (unusedCount.TryGetValue(u, out var c) ? c : 0) + 1;
                    // - the plan's line hashed as it is read (the Lab's FNV-1a over "recipe|width|roles|parts|warnings|unused\n"), no string built
                    h = Fnv(Fnv(Fnv(Fnv(Fnv(Fnv(h, r.Key), '|'), widthText), '|'), rolesText), '|');
                    for (int i = 0; i < OnTapComposeRule.Order.Count; i++)
                    {
                        if (i > 0) h = Fnv(h, ',');
                        h = Fnv(h, p[OnTapComposeRule.Order[i]]);
                    }
                    h = Fnv(h, '|');
                    for (int i = 0; i < p.Warnings.Count; i++)
                    {
                        if (i > 0) h = Fnv(h, ';');
                        h = Fnv(h, p.Warnings[i].Text);
                    }
                    h = Fnv(h, '|');
                    for (int i = 0; i < p.Unused.Count; i++)
                    {
                        if (i > 0) h = Fnv(h, ',');
                        h = Fnv(h, p.Unused[i]);
                    }
                    h = Fnv(h, '\n');
                    count++;
                }
            }
            Assert.IsEmpty(bad, "every plan keeps its body, meets every declared need of a used part and names every change");
            Assert.AreEqual(12 * 2 * 2 * 10 * 3 * 6 * 4 * 7 * 3 * 3, count);
            Assert.AreEqual(LabComposeExpected.ComboCount, count);
            CollectionAssert.AreEquivalent(LabComposeExpected.ComboUnused, unusedCount, "the parts left unused");
            CollectionAssert.AreEquivalent(LabComposeExpected.ComboWarnings, warnCount, "test15n's COMPOSE line: the warnings hit");
            Assert.AreEqual(LabComposeExpected.ComboDigest, h, "every plan, warning and unused part as the Lab's own tapComposeResolve");
        }

        // FNV-1a over UTF-16 code units, as the Lab's digest
        private static uint Fnv(uint h, char ch) => unchecked((h ^ ch) * 16777619);

        private static uint Fnv(uint h, string s)
        {
            for (int i = 0; i < s.Length; i++) h = unchecked((h ^ s[i]) * 16777619);
            return h;
        }

        [Test]
        public void NoPick_EverChangesTheBody_EveryOptionOfEveryPartOverEveryBody()
        {
            int n = 0;
            foreach (var r in OnTapComposeRule.Recipes)
            foreach (var body in OnTapComposeRule.Registry.Part("body").Options)
            foreach (var part in OnTapComposeRule.Parts.Where(p => p.Key != OnTapComposeRule.Body))
            foreach (var o in part.Options)
            foreach (var env in new[] { new TapEnv(390, true), new TapEnv(844, false) })
            {
                var p = OnTapComposeRule.Resolve(r.Key, new Dictionary<string, string> { ["body"] = body.Key, [part.Key] = o.Key }, env);
                Assert.AreEqual(body.Key, p[OnTapComposeRule.Body], r.Key + " " + part.Key + "=" + o.Key);
                Assert.IsFalse(p.Warnings.Any(w => w.Part == OnTapComposeRule.Body), "the body is never named as changed");
                n++;
            }
            Assert.AreEqual(12 * 10 * 48 * 2, n);
        }

        [Test]
        public void TheTwelveRecipes_RoundTrip_OnATablet_AndOnAPhoneAllButConstellation()
        {
            foreach (var r in OnTapComposeRule.Recipes)
            foreach (var roles in new[] { true, false })
            {
                var tablet = OnTapComposeRule.Resolve(r.Key, null, new TapEnv(844, roles));
                Assert.AreEqual(r.Key, tablet.Recipe);
                CollectionAssert.AreEqual(OnTapComposeRule.Order.Select(k => r.Parts[k]), OnTapComposeRule.Order.Select(k => tablet[k]), r.Key);
                Assert.IsEmpty(tablet.Warnings, r.Key);
                Assert.AreEqual(r.Key == "sheet" || r.Key == "cardonly" ? 11 : 0, tablet.Unused.Count, r.Key + ": Sheet and Card only draw no part of the float");
                var phone = OnTapComposeRule.Resolve(r.Key, new Dictionary<string, string>(), new TapEnv(390, roles));
                Assert.AreEqual(r.Key == "constellation" ? 1 : 0, phone.Warnings.Count, r.Key);
            }
            Assert.AreEqual("balloon", OnTapComposeRule.Resolve("plaque", OnTapComposeRule.Recipe("balloon").Parts.ToDictionary(x => x.Key, x => x.Value), new TapEnv(390))[OnTapComposeRule.Body],
                "every part overridden reads as that recipe");
        }

        [Test]
        public void TheNamedWarnings_AsTheLab_StringsWithoutALine_HideWithTheArc_ConstellationOnAPhone_TheRolesAlike_ButtonsAlone()
        {
            foreach (var n in LabComposeExpected.Named)
            {
                var p = OnTapComposeRule.Resolve(n[0], Over(n[1]), Env(n[2], n[3]));
                string what = n[0] + " " + n[1] + " " + n[2] + " " + n[3];
                Assert.AreEqual(n[4], p.Recipe, what);
                Assert.AreEqual(n[5], PlanStr(p), what);
                Assert.AreEqual(n[6], string.Join(";", p.Warnings.Select(w => w.Text)), what);
                Assert.AreEqual(n[7], string.Join(",", p.Unused), what);
            }
            string W(string recipe, Dictionary<string, string> over, double width = 390, bool roles = true) =>
                string.Join(";", OnTapComposeRule.Resolve(recipe, over, new TapEnv(width, roles)).Warnings.Select(w => w.Text));
            Assert.AreEqual("None (the buttons on strings tie onto the line): using String", W("balloon", new Dictionary<string, string> { ["line"] = "none" }),
                "test15n's MUTATE: drop the need and this goes");
            Assert.AreEqual("Hide (the arc stands round the marker): using Show", W("plaque", new Dictionary<string, string> { ["place"] = "arc", ["marker"] = "hide" }),
                "a value from outside a pick yields to the recipe's");
            Assert.AreEqual("Constellation (needs a tablet or a turned phone, 600 pt wide): using Single", W("constellation", null));
            Assert.AreEqual("", W("constellation", null, 820), "a tablet: none");
            Assert.AreEqual("Story (sky) (the look draws every role alike (Button colours: Accent)): using The look's",
                W("fan", new Dictionary<string, string> { ["tint"] = "story" }, 390, false));
            Assert.AreEqual("", W("fan", new Dictionary<string, string> { ["tint"] = "story" }, 390, true), "the look tells the roles apart: Story's colour holds");
            Assert.AreEqual("", OnTapComposeRule.Resolve("fan", new Dictionary<string, string> { ["tint"] = "story" }, new TapEnv(390, null)).Warnings.Count == 0 ? "" : "x",
                "an unknown roles flag passes, as the Lab's absent value");
            Assert.AreEqual("Layers: no option pyramid: using the recipe's Single", W("plaque", new Dictionary<string, string> { ["layers"] = "pyramid" }),
                "an unknown key: named, the recipe's taken");
            var none = OnTapComposeRule.Resolve("plaque", new Dictionary<string, string> { ["body"] = "none" }, new TapEnv(390, true));
            Assert.IsTrue(none.IsUnused(OnTapComposeRule.Picture) && !none.IsUnused(OnTapComposeRule.Place), "buttons alone: the picture is not drawn, the buttons are");
        }

        [Test]
        public void TheGreyedOptions_AsTheLab_TheWidthIgnored()
        {
            int n = 0;
            foreach (var s in LabComposeExpected.OptionWhy)
            {
                var env = Env(s[2], s[3]);
                var p = OnTapComposeRule.Resolve(s[0], Over(s[1]), env);
                var got = string.Join(";", OnTapComposeRule.Parts.SelectMany(part => part.Options.Select(o => part.Key + "." + o.Key + "=" + OnTapComposeRule.OptionWhy(part.Key, o.Key, p.Parts, env))));
                Assert.AreEqual(s[4], got, s[0] + " " + s[1] + " " + s[2] + " " + s[3]);
                n += 58;
            }
            Assert.GreaterOrEqual(n, 12 * 30, "every option on seven plans");
            var phone = OnTapComposeRule.Resolve("plaque", null, new TapEnv(390, true));
            Assert.AreEqual("", OnTapComposeRule.OptionWhy("layers", "constellation", new Dictionary<string, string> { ["body"] = "card" }, new TapEnv(390, true)),
                "the width is not a pick's reason: it yields on its own");
            Assert.AreEqual("the look draws every role alike (Button colours: Accent)", OnTapComposeRule.OptionWhy("tint", "story", new Dictionary<string, string> { ["body"] = "card" }, new TapEnv(390, false)),
                "the roles alike grey the role colours");
            Assert.AreEqual("", OnTapComposeRule.OptionWhy("tint", "nosuch", phone.Parts, new TapEnv(390, true)), "an unknown option has no need");
        }

        [Test]
        public void TheCascades_AsTheLab_EveryMoveNamed_AndTheirOverridesResolveWithoutAWarning()
        {
            foreach (var s in LabComposeExpected.Cascades)
            {
                var env = Env(s[2], s[3]);
                var c = OnTapComposeRule.Cascade(s[0], Over(s[1]), env);
                string what = s[0] + " " + s[1] + " " + s[2] + " " + s[3];
                CollectionAssert.AreEquivalent(Over(s[4]), c.Over, what + ": the overrides kept");
                Assert.AreEqual(s[5], string.Join(",", c.Changes.Select(x => x.ToString())), what + ": the changes named");
                Assert.AreEqual(c.Changes.Count, c.Changes.Select(x => x.Part).Distinct().Count(), what + ": each part named once");
                var p = OnTapComposeRule.Resolve(s[0], c.Over, new TapEnv(844, env.Roles));
                Assert.IsEmpty(p.Warnings.Select(w => w.Text), what + ": after the cascade nothing yields on a tablet");
            }
            Assert.GreaterOrEqual(LabComposeExpected.Cascades.Length, 12 * 2 * 10 + 12);
            var b = OnTapComposeRule.Cascade("plaque", new Dictionary<string, string> { ["body"] = "balloon", ["picture"] = "arch" }, new TapEnv(390, true));
            Assert.AreEqual("picture:arch>piece", string.Join(",", b.Changes.Select(x => x.ToString())),
                "a Body pick moves the cells that no longer work and names each (Picture piece: the first that works, the recipe's arch fails)");
            Assert.AreEqual("piece", b.Over["picture"], "the recipe's fails, so the move is kept as an override");
            Assert.IsFalse(OnTapComposeRule.Cascade("plaque", new Dictionary<string, string> { ["picture"] = "nosuch" }, new TapEnv(390, true)).Over.ContainsKey("picture"),
                "an unknown override is dropped");
        }

        [Test]
        public void NoOptionWorks_ThePartIsUnused_AndAnUnknownEnvValueFailsItsNeed()
        {
            var a = new TapPart("a", "A", "", new TapPartDef("x", "X", "", "light", TapNeed.EnvMin("width", 1000, "X needs 1000")),
                new TapPartDef("y", "Y", "", "light", TapNeed.EnvMin("width", 2000, "Y needs 2000")));
            var reg = new TapComposeRegistry(new[] { a }, new[] { new TapRecipe("r", "R", new Dictionary<string, string> { ["a"] = "y" }) });
            var p = OnTapComposeRule.Resolve("r", null, new TapEnv(390), reg);
            Assert.AreEqual("y", p["a"], "nothing works: the wanted value is kept");
            CollectionAssert.AreEqual(new[] { "a" }, p.Unused, "and the part is unused");
            Assert.IsEmpty(p.Warnings);
            var mid = OnTapComposeRule.Resolve("r", null, new TapEnv(1200), reg);
            Assert.AreEqual(("x", "Y (Y needs 2000): using X"), (mid["a"], mid.Warnings.Single().Text), "the recipe's fails: the first that works, named");
            Assert.AreEqual(double.NaN, new TapEnv(390).Get("height"), "an env value the phone lacks fails its need");
            Assert.IsNull(new TapEnv(390, true).Flag("height"), "an env flag the phone lacks passes its need");
            Assert.AreEqual("any(layers!single|picture=piece)", TapNeed.AnyOf("w", TapNeed.PartNot("layers", null, "single"), TapNeed.PartIn("picture", null, "piece")).ToString());
        }

        // Each style's default recipe is data on the shipped theme's style option (round L3b: Premium opens Fan-out), as the Lab decided
        [Test]
        public void EachStylesRecipe_IsDataOnTheThemesStyleOption_AsTheLabDecided()
        {
            var theme = UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(FrameworkPaths.FrameworkResources + "/Themes/Theme.default.asset");
            Assert.IsNotNull(theme, "precondition: the shipped theme");
            var recipes = OnTapComposeRule.StyleRecipeOf(theme.ToTable());
            CollectionAssert.AreEquivalent(LabComposeExpected.StyleRecipe, recipes);
            Assert.AreEqual("fan", recipes["premium"], "round L3b: Premium opens Fan-out");
            foreach (var r in recipes) Assert.IsNotNull(OnTapComposeRule.Recipe(r.Value), r.Key + "'s recipe is a real recipe");
        }

        [Test]
        public void TheCells_TheRecipePerStyle_ThePlacesOverItsLevels_EachPartsOverride_ThePlacesMarkerWins()
        {
            var s = new OnTapSettings();
            var styles = LabComposeExpected.StyleRecipe;
            Assert.AreEqual("fan", OnTapComposeRule.RecipeOf(s, styles, "premium", "light"), "an empty cell: Premium's Fan-out (round L3b)");
            Assert.AreEqual("balloon", OnTapComposeRule.RecipeOf(s, styles, "playful", "dark"), "Playful's Balloon bunch");
            Assert.AreEqual("note", OnTapComposeRule.RecipeOf(s, styles, "premium", "light", "note", "signpost"), "a place's own pick wins over its level's");
            Assert.AreEqual("signpost", OnTapComposeRule.RecipeOf(s, styles, "premium", "light", "", "signpost"), "\"\" = its level's");
            Assert.AreEqual("fan", OnTapComposeRule.RecipeOf(s, styles, "premium", "light", "nosuch", ""), "an unknown pick is passed over");
            s.recipe.Add(new ScopeCell("theme:premium|mode:light", "signpost"));
            var plan = OnTapComposeRule.PlanFor(s, styles, "premium", "light", "", new TapEnv(390, true));
            Assert.AreEqual(("signpost", "signpost", "post"), (plan.Recipe, plan[OnTapComposeRule.Body], plan[OnTapComposeRule.Line]), "test15n [recipes]: one pick sets every part");
            Assert.AreEqual("fan", OnTapComposeRule.RecipeOf(s, styles, "premium", "dark"), "a cell per Style x Mode");
            Assert.AreEqual("bubble", OnTapComposeRule.PlanFor(s, styles, "premium", "light", "", new TapEnv(390, true), "bubble").Recipe, "PlanFor takes the place's pick");

            s.compose.Add(new TapComposeCells { part = "place", cells = { new ScopeCell("theme:premium|mode:dark", "arc") } });
            s.compose.Add(new TapComposeCells { part = "marker", cells = { new ScopeCell("theme:premium|mode:dark", "hide") } });
            var over = OnTapComposeRule.OverridesOf(s, styles, "premium", "dark");
            CollectionAssert.AreEquivalent(new Dictionary<string, string> { ["place"] = "arc", ["marker"] = "hide" }, over, "the overridden rows (their dots)");
            var hd = OnTapComposeRule.PlanFor(s, styles, "premium", "dark", "", new TapEnv(390, true), "plaque");
            Assert.AreEqual("show", hd[OnTapComposeRule.Marker]);
            Assert.AreEqual("Hide (the arc stands round the marker): using Show", hd.Warnings.Single().Text, "test15n [fallback] by the Editor's picks");
            Assert.AreEqual("dot", OnTapComposeRule.PlanFor(s, styles, "premium", "dark", "dot", new TapEnv(390, true), "plaque")[OnTapComposeRule.Marker], "the place's own marker pick wins");
            Assert.IsEmpty(OnTapComposeRule.OverridesOf(s, styles, "premium", "light"), "the other cells: the recipe's");

            s.compose[1].cells[0].value = OnTapComposeRule.FromRecipe;
            Assert.IsFalse(OnTapComposeRule.OverridesOf(s, styles, "premium", "dark").ContainsKey("marker"), "Back to the recipe clears it");
            s.compose.Add(new TapComposeCells { part = "look", cells = { new ScopeCell("theme:premium|mode:dark", "glass") } });
            Assert.AreEqual("Button look: no option glass: using the recipe's Pill + glass discs",
                OnTapComposeRule.PlanFor(s, styles, "premium", "dark", "", new TapEnv(390, true), "plaque").Warnings.First().Text, "an unknown cell is named, never silent");

            CollectionAssert.AreEqual(new[] { "recipe", "show", "dot", "hide" }, OnTapComposeRule.ComposeDef("marker", styles).Options);
            Assert.AreEqual("app.onTap.compose.lift", OnTapComposeRule.ComposeDef("lift", styles).Path);
            CollectionAssert.AreEqual(OnTapComposeRule.Recipes.Select(r => r.Key), OnTapComposeRule.RecipeDef(styles).Options);
        }

        [Test]
        public void TheMarkerTheEntranceAndTheArcLook_ByThePlan()
        {
            var plan = OnTapComposeRule.Resolve("plaque", new Dictionary<string, string> { ["marker"] = "hide" }, new TapEnv(390));
            Assert.AreEqual("hide", OnTapComposeRule.MarkerOf(plan, true, false, true));
            Assert.AreEqual("show", OnTapComposeRule.MarkerOf(plan, true, false, false), "a place with no model and no region: as it is");
            Assert.AreEqual("show", OnTapComposeRule.MarkerOf(plan, true, true, true), "docked: as it is");
            Assert.AreEqual("show", OnTapComposeRule.MarkerOf(plan, false, false, true), "closed: as it is");
            Assert.AreEqual("inflate", OnTapComposeRule.EntranceOf("inflate", EffectForm.Full));
            Assert.AreEqual("inflate", OnTapComposeRule.EntranceOf("inflate", EffectForm.Calm), "Calm keeps the entrance (only the line is still)");
            Assert.AreEqual("fade", OnTapComposeRule.EntranceOf("inflate", EffectForm.Reduced), "Reduce Motion: a fade");
            Assert.AreEqual("", OnTapComposeRule.EntranceOf("inflate", EffectForm.Still));
            Assert.IsTrue(OnTapComposeRule.EntranceAfterLine("grow"));
            Assert.IsFalse(OnTapComposeRule.EntranceAfterLine("fly"), "Fly leaves from the marker at once");
            Assert.AreEqual("roles", OnTapComposeRule.ArcLook("chips"));
            Assert.AreEqual("minis", OnTapComposeRule.ArcLook("minis"));
            Assert.AreEqual("pill", OnTapComposeRule.ArcLook("pill"));
        }
    }
}
