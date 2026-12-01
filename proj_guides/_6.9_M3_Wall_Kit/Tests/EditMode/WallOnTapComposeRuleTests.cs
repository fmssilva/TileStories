using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // On tap's composer (src/world/on-tap-compose.js, round L2b): test15n [compose]'s resolver over every Body x Buttons place x Line x
    // Sub-buttons x Layers (no declared need broken, never a silent change, the Lab's own answers by digest), [recipes] (each round-trips),
    // [fallback] (the named warnings; the place's marker over the wall's cell) on the Lab's registries (LabComposeExpected, generated)
    public class WallOnTapComposeRuleTests
    {
        private static readonly string[] Widths = { "390", "844" };

        [Test]
        public void TheRegistriesAndRecipes_AreTheLabs_12Parts51Options9Recipes()
        {
            CollectionAssert.AreEqual(LabComposeExpected.Order, OnTapComposeRule.Order);
            CollectionAssert.AreEqual(OnTapComposeRule.Order, OnTapComposeRule.Parts.Select(p => p.Key), "the registries in the order they resolve");
            var lab = LabComposeExpected.Parts();
            Assert.AreEqual(12, OnTapComposeRule.Parts.Count);
            Assert.AreEqual(51, OnTapComposeRule.Parts.Sum(p => p.Options.Count));
            foreach (var lp in lab)
            {
                var p = OnTapComposeRule.Registry.Part(lp.Key);
                Assert.AreEqual((lp.Name, lp.Help), (p.Name, p.Help), lp.Key);
                CollectionAssert.AreEqual(lp.Options.Select(o => o.Key), p.Options.Select(o => o.Key), lp.Key);
                foreach (var lo in lp.Options)
                {
                    var d = p.Def(lo.Key);
                    var what = lp.Key + "." + lo.Key;
                    Assert.AreEqual((lo.Name, lo.Unity, lo.Cost, lo.Fallback), (d.Name, d.UnityPath, d.Cost, d.Fallback), what);
                    CollectionAssert.AreEqual(lo.Needs, d.Needs.Select(x => x + "|" + x.Why), what);
                    Assert.IsTrue(EffectKinds.CostPoints.ContainsKey(d.Cost), what + ": a cost class of the effects");
                    if (d.Fallback != "") Assert.IsNotNull(p.Def(d.Fallback), what + ": its fallback is an option of its part");
                    foreach (var n in d.Needs.Where(x => x.Env == null))
                        Assert.Less(OnTapComposeRule.Order.ToList().IndexOf(n.Part), OnTapComposeRule.Order.ToList().IndexOf(lp.Key), what + ": a need reads a part resolved before it");
                }
            }
            Assert.AreEqual(9, OnTapComposeRule.Recipes.Count);
            CollectionAssert.AreEqual(LabComposeExpected.Recipes.Select(r => r[0] + "|" + r[1] + "|" + r[2]),
                OnTapComposeRule.Recipes.Select(r => r.Key + "|" + r.Name + "|" + string.Join(",", OnTapComposeRule.Order.Select(k => r.Parts[k]))));
            CollectionAssert.AreEquivalent(LabComposeExpected.StyleRecipe, OnTapComposeRule.StyleRecipe);
            CollectionAssert.AreEquivalent(LabComposeExpected.LinePt, OnTapDecl.LinePt);
            var decl = new Dictionary<string, double>
            {
                ["hinge_deg"] = OnTapDecl.HingeDeg, ["halo_pt"] = OnTapDecl.HaloPt, ["ring_pt"] = OnTapDecl.RingPt, ["ring_show_pt"] = OnTapDecl.RingShowPt,
                ["ring_dot_pt"] = OnTapDecl.RingDotPt, ["joint_pt"] = OnTapDecl.JointPt, ["xray_dash_pt"] = OnTapDecl.XrayDashPt, ["xray_alpha"] = OnTapDecl.XrayAlpha,
                ["elbow_pt"] = OnTapDecl.ElbowPt, ["idle_max_pt"] = OnTapDecl.IdleMaxPt, ["idle_max_deg"] = OnTapDecl.IdleMaxDeg, ["idle_hold_s"] = OnTapDecl.IdleHoldS,
            };
            CollectionAssert.AreEquivalent(LabComposeExpected.Decl, decl, "TAP_DECL, the passive rows");
        }

        [Test]
        public void EveryCombination_AtAPhoneAndATablet_BreaksNoNeed_NamesEveryChange_AndAnswersAsTheLab()
        {
            var parts = OnTapComposeRule.Registry;
            string[] Keys(string part) => parts.Part(part).Options.Select(o => o.Key).ToArray();
            uint h = 2166136261;
            void Feed(string s)
            {
                foreach (char c in s)
                {
                    h ^= c;
                    h = unchecked(h * 16777619);
                }
            }
            int count = 0;
            var bad = new List<string>();
            var warnCount = new Dictionary<string, int>();
            foreach (var recipe in new[] { "plaque", "balloon" })
            foreach (var width in Widths)
            foreach (var body in Keys("body"))
            foreach (var place in Keys("place"))
            foreach (var line in Keys("line"))
            foreach (var sub in Keys("sub"))
            foreach (var layers in Keys("layers"))
            {
                var over = new Dictionary<string, string> { ["body"] = body, ["place"] = place, ["line"] = line, ["sub"] = sub, ["layers"] = layers };
                var env = new TapEnv(double.Parse(width));
                var p = OnTapComposeRule.Resolve(recipe, over, env);
                var r = OnTapComposeRule.Recipe(recipe);
                string combo = recipe + " " + width + " " + string.Join(",", over.Values);
                foreach (var part in parts.Parts)
                {
                    var d = part.Def(p[part.Key]);
                    if (d == null) bad.Add(combo + ": " + part.Key + " has no option " + p[part.Key]);
                    else if (OnTapComposeRule.NeedFail(d, p.Parts, env) is TapNeed f) bad.Add(combo + ": " + part.Key + " " + d.Key + " breaks " + f.Why);
                    string want = over.TryGetValue(part.Key, out var o) ? o : r.Parts[part.Key];
                    var named = p.Warnings.Where(w => w.Part == part.Key).ToList();
                    if (p[part.Key] == want && named.Count != 0) bad.Add(combo + ": " + part.Key + " kept but warned");
                    if (p[part.Key] != want && (named.Count != 1 || named[0].Got != p[part.Key] || !named[0].Text.EndsWith(": using " + d?.Name)))
                        bad.Add(combo + ": " + part.Key + " " + want + " -> " + p[part.Key] + " not named once");
                }
                foreach (var w in p.Warnings) warnCount[w.Text] = (warnCount.TryGetValue(w.Text, out var c) ? c : 0) + 1;
                Feed(recipe + "|" + width + "|" + string.Join(",", OnTapComposeRule.Order.Select(k => p[k])) + "|" + string.Join(";", p.Warnings.Select(w => w.Text)) + "\n");
                count++;
            }
            Assert.IsEmpty(bad.Take(12), "every plan meets every declared need and names every change");
            Assert.AreEqual(8 * 4 * 7 * 4 * 3 * 2 * 2, count);
            Assert.AreEqual(LabComposeExpected.ComboCount, count);
            CollectionAssert.AreEquivalent(LabComposeExpected.ComboWarnings, warnCount, "test15n's COMPOSE line: the warnings hit");
            Assert.AreEqual(LabComposeExpected.ComboDigest, h, "every plan and every warning as the Lab's own tapComposeResolve");
        }

        [Test]
        public void TheNineRecipes_RoundTrip_OnATablet_AndOnAPhoneAllButConstellation()
        {
            foreach (var r in OnTapComposeRule.Recipes)
            {
                var tablet = OnTapComposeRule.Resolve(r.Key, null, new TapEnv(844));
                Assert.AreEqual(r.Key, tablet.Recipe);
                CollectionAssert.AreEqual(OnTapComposeRule.Order.Select(k => r.Parts[k]), OnTapComposeRule.Order.Select(k => tablet[k]), r.Key);
                Assert.IsEmpty(tablet.Warnings, r.Key);
                var phone = OnTapComposeRule.Resolve(r.Key, new Dictionary<string, string>(), new TapEnv(390));
                Assert.AreEqual(r.Key == "constellation" ? 1 : 0, phone.Warnings.Count, r.Key);
            }
            Assert.AreEqual("balloon", OnTapComposeRule.Resolve("plaque", OnTapComposeRule.Recipe("balloon").Parts.ToDictionary(x => x.Key, x => x.Value), new TapEnv(390))[OnTapComposeRule.Body],
                "every part overridden reads as that recipe");
        }

        [Test]
        public void TheNamedWarnings_AsTheLab_StringsWithoutALine_HideWithTheArc_ConstellationOnAPhone_ButtonsAlone()
        {
            foreach (var n in LabComposeExpected.Named)
            {
                var over = n[1] == "" ? new Dictionary<string, string>() : n[1].Split(',').ToDictionary(x => x.Split('=')[0], x => x.Split('=')[1]);
                var p = OnTapComposeRule.Resolve(n[0], over, new TapEnv(double.Parse(n[2])));
                string what = n[0] + " " + n[1] + " " + n[2];
                Assert.AreEqual(n[3], p.Recipe, what);
                Assert.AreEqual(n[4], string.Join(",", OnTapComposeRule.Order.Select(k => p[k])), what);
                Assert.AreEqual(n[5], string.Join(";", p.Warnings.Select(w => w.Text)), what);
            }
            string W(string recipe, Dictionary<string, string> over, double width = 390) =>
                string.Join(";", OnTapComposeRule.Resolve(recipe, over, new TapEnv(width)).Warnings.Select(w => w.Text));
            Assert.AreEqual("On strings needs a line: using String", W("balloon", new Dictionary<string, string> { ["line"] = "none" }), "test15n's MUTATE: drop the need and this goes");
            Assert.AreEqual("Arc round the marker needs a marker: using Small dot", W("plaque", new Dictionary<string, string> { ["place"] = "arc", ["marker"] = "hide" }));
            Assert.AreEqual("Constellation needs a tablet or a turned phone (600 pt wide): using Single", W("constellation", null));
            Assert.AreEqual("", W("constellation", null, 820), "a tablet: none");
            Assert.AreEqual("Buttons alone show no picture: using None;Buttons alone have no body to sit in: using Arc round the marker;" +
                "Inline swap needs a body: using Ring turn", W("plaque", new Dictionary<string, string> { ["body"] = "none" }));
            Assert.AreEqual("Layers: no option pyramid: using the recipe's Single", W("plaque", new Dictionary<string, string> { ["layers"] = "pyramid" }),
                "an unknown key: named, the recipe's taken");
        }

        [Test]
        public void TheFallbackChain_AlwaysEnds_EvenWhenNoOptionPasses()
        {
            var part = new TapPart("a", "A", "",
                new TapPartDef("x", "X", "", "light", "y", TapNeed.EnvMin("width", 1000, "X needs 1000")),
                new TapPartDef("y", "Y", "", "light", "x", TapNeed.EnvMin("width", 2000, "Y needs 2000")));
            var reg = new TapComposeRegistry(new[] { part }, new[] { new TapRecipe("r", "R", new Dictionary<string, string> { ["a"] = "x" }) });
            var p = OnTapComposeRule.Resolve("r", null, new TapEnv(390), reg);
            Assert.AreEqual("y", p["a"], "x, then its fallback y, whose fallback x was tried: the chain stops");
            Assert.AreEqual("X needs 1000: using Y", p.Warnings.Single().Text, "the first failed need is named");
            Assert.AreEqual("x", OnTapComposeRule.Resolve("r", null, new TapEnv(1200), reg)["a"]);
            Assert.AreEqual(double.NaN, new TapEnv(390).Get("height"), "an env value the phone lacks fails its need");
        }

        [Test]
        public void TheCells_TheRecipePerStyle_EachPartsOverride_ThePlacesMarkerWins()
        {
            var s = new OnTapSettings();
            Assert.AreEqual("plaque", OnTapComposeRule.RecipeOf(s, "premium", "light"), "an empty cell: Premium's Plaque");
            Assert.AreEqual("balloon", OnTapComposeRule.RecipeOf(s, "playful", "dark"), "Playful's Balloon bunch");
            s.recipe.Add(new ScopeCell("style:premium|mode:light", "signpost"));
            var plan = OnTapComposeRule.PlanFor(s, "premium", "light", "", new TapEnv(390));
            Assert.AreEqual(("signpost", "signpost", "post"), (plan.Recipe, plan[OnTapComposeRule.Body], plan[OnTapComposeRule.Line]), "test15n [recipes]: one pick sets every part");
            Assert.AreEqual("plaque", OnTapComposeRule.RecipeOf(s, "premium", "dark"), "a cell per Style x Mode");

            s.compose.Add(new TapComposeCells { part = "place", cells = { new ScopeCell("style:premium|mode:dark", "arc") } });
            s.compose.Add(new TapComposeCells { part = "marker", cells = { new ScopeCell("style:premium|mode:dark", "hide") } });
            var over = OnTapComposeRule.OverridesOf(s, "premium", "dark");
            CollectionAssert.AreEquivalent(new Dictionary<string, string> { ["place"] = "arc", ["marker"] = "hide" }, over, "the overridden rows (their dots)");
            var hd = OnTapComposeRule.PlanFor(s, "premium", "dark", "", new TapEnv(390));
            Assert.AreEqual("dot", hd[OnTapComposeRule.Marker]);
            Assert.AreEqual("Arc round the marker needs a marker: using Small dot", hd.Warnings.Single().Text, "test15n [fallback] by the Editor's picks");
            Assert.AreEqual("show", OnTapComposeRule.PlanFor(s, "premium", "dark", "show", new TapEnv(390))[OnTapComposeRule.Marker], "the place's own marker pick wins");
            Assert.IsEmpty(OnTapComposeRule.OverridesOf(s, "premium", "light"), "the other cells: the recipe's");

            s.compose[1].cells[0].value = OnTapComposeRule.FromRecipe;
            Assert.IsFalse(OnTapComposeRule.OverridesOf(s, "premium", "dark").ContainsKey("marker"), "Back to the recipe clears it");
            s.compose.Add(new TapComposeCells { part = "look", cells = { new ScopeCell("style:premium|mode:dark", "glass") } });
            Assert.AreEqual("Button look: no option glass: using the recipe's Pill + glass discs",
                OnTapComposeRule.PlanFor(s, "premium", "dark", "", new TapEnv(390)).Warnings.Last().Text, "an unknown cell is named, never silent");

            CollectionAssert.AreEqual(new[] { "recipe", "show", "dot", "hide" }, OnTapComposeRule.ComposeDef("marker").Options);
            Assert.AreEqual("app.onTap.compose.marker", OnTapComposeRule.ComposeDef("marker").Path);
            CollectionAssert.AreEqual(OnTapComposeRule.Recipes.Select(r => r.Key), OnTapComposeRule.RecipeDef.Options);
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
