using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The rules layer stays pure and stateless, held by a scan of every domain's runtime.
    // (_6.0 section 1, verdict_structure section 3.)
    // A rule file is every file under a Rules/ or Records/ folder (records are plain values the rules read), and any `*Rule`, `*Rules`,
    // `*Resolver` or `*Plan` file elsewhere (its name promises a rule). It decides with plain values and touches no scene object -- no MonoBehaviour, no GameObject, no UIElements --
    // and keeps no mutable static (MutableStaticScan, the detector StaticStateGuardTests uses), so it is tested in EditMode without a
    // scene and the Lab's `*-plan.js` port to it case for case. Unity maths types (Vector3, Color, Mathf) are allowed. A file that
    // breaks this is either fixed or in an allow-list below with why; a line the scan no longer needs fails, so the lists only shrink.
    [Category("TestKit")]
    public class RulePurityTests
    {
        // - "path relative to Framework/ | word": the rule files that touch a scene type today, each with why
        private static readonly Dictionary<string, string> AllowList = new()
        {
            ["Services/Runtime/Media/MediaPathRule.cs | GameObject"] =
                "classifies a loaded media asset by its Unity type (a glTF model imports as a prefab, a GameObject): it reads the type, never a scene object",
        };

        // - "Type.member": the rule files' mutable statics today, each with why (the wall's statics are reset by StaticState)
        private static readonly Dictionary<string, string> StaticAllowList = new()
        {
            ["CategoryPalette._colorOverrides"] = "the wall's category colours, configured at load (B W1): moves to a per-session object with M3's markers",
            ["CategoryPalette._iconOverrides"] = "the wall's category icons, configured at load (B W1): as _colorOverrides",
            ["CategoryPalette._declaredCategories"] = "the wall's declared categories, configured at load (B W1): as _colorOverrides",
            ["BadgeCategoryPalette._definitions"] = "the wall's badge categories, configured at load (B W1): as CategoryPalette",
            ["MarkerHierarchyResolver._stylesByKey"] = "the wall's level styles, configured at load (B W1): as CategoryPalette",
            ["MarkerHierarchyResolver._levelIndexByKey"] = "the wall's level order, configured at load (B W1): as CategoryPalette",
            ["MarkerHierarchyResolver._priorityByKey"] = "the wall's level priorities, configured at load (B W1): as CategoryPalette",
            ["MarkerHierarchyResolver._facingModeOverrideByKey"] = "the wall's level facing modes, configured at load (B W1): as CategoryPalette",
            ["StatusRamp._activeLevels"] = "the wall's status levels, configured at load (B W1): as CategoryPalette",
            ["StatusRamp._activeLevelsByKey"] = "the wall's status levels by key, configured at load (B W1): as CategoryPalette",
            ["MarkerOverlapResolver._warnedOnce"] = "a warn-once flag (B W1), reset by StaticState",
            ["FacetSelection.None"] = "an empty set returned for a group with no pick, never written",
        };

        private static readonly Regex SceneType = new(@"\b(MonoBehaviour|GameObject|UIElements)\b");

        private static readonly Regex RuleName = new(@"(Rule|Rules|Resolver|Plan)\.cs$");

        // A rule file: under a Rules/ or Records/ folder, or named as a rule
        private static bool IsRuleFile(string path) => path.Contains("/Rules/") || path.Contains("/Records/") || RuleName.IsMatch(path);

        // What a scan found: scene types as "path | word", mutable statics as "Type.member", and the rule files read
        private sealed class Findings
        {
            public List<string> SceneTypes;
            public List<string> Statics;
            public int Rules;
        }

        // Every rule file under the folders (a folder's own path never counts: only what is below it)
        private static Findings Scan(string root, IEnumerable<string> folders)
        {
            var scene = new List<string>();
            var statics = new List<string>();
            int rules = 0;
            foreach (string folder in folders.Where(Directory.Exists).Select(f => f.Replace('\\', '/')))
                foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')))
                {
                    if (!IsRuleFile(file.Substring(folder.Length))) continue;
                    rules++;
                    string code = MutableStaticScan.Blank(File.ReadAllText(file));
                    string rel = file.Substring(root.Length).TrimStart('/');
                    foreach (Match m in SceneType.Matches(code)) scene.Add(rel + " | " + m.Groups[1].Value);
                    statics.AddRange(MutableStaticScan.MutableStatics(code));
                }
            return new Findings
            {
                SceneTypes = scene.Distinct().OrderBy(s => s, System.StringComparer.Ordinal).ToList(),
                Statics = statics.Distinct().OrderBy(s => s, System.StringComparer.Ordinal).ToList(),
                Rules = rules,
            };
        }

        // The runtime of every domain (the dev folders hold galleries, not rules)
        private static IEnumerable<string> RuntimeFolders() =>
            Directory.GetDirectories(FrameworkPaths.Framework).Select(d => d.Replace('\\', '/') + "/Runtime")
                .Append(FrameworkPaths.LookKit).Where(Directory.Exists);

        // The scan reads the real rules: not vacuous (the domains' rule folders and the rule-named files elsewhere are read)
        [Test]
        public void TheScan_ReadsTheRealRuleFiles()
        {
            var found = Scan(FrameworkPaths.Framework, RuntimeFolders());
            Assert.Greater(found.Rules, 140, "the scan read every file of the Rules/ folders and the rule-named files elsewhere");
            foreach (string example in new[] { "Card/Runtime/Rules/Sheet/SheetStopRule.cs", "Wall/Runtime/Rules/MarkerOverlapResolver.cs",
                         "Guide/Runtime/Tour/TourLineRule.cs",
                         // - the Wall kit's rules not named *Rule (WallUnits, WallLifeDirector; OnTapDecl lives in OnTapComposeRule) and its records
                         "Wall/Runtime/Rules/Units/WallUnits.cs", "Wall/Runtime/Rules/WallLife/WallLifeDirector.cs",
                         "Wall/Runtime/Rules/OnTap/OnTapComposeRule.cs", "Wall/Runtime/Records/OnTapComposeRecords.cs" })
                Assert.IsTrue(File.Exists(FrameworkPaths.Framework + "/" + example), "the scan reaches " + example);
            CollectionAssert.Contains(found.Statics, "CategoryPalette._colorOverrides", "the detector finds a known rule static");
        }

        // Every rule file is pure, or allow-listed with a reason, and no allow-list line is stale
        [Test]
        public void EveryRuleFile_TouchesNoSceneType_OrIsAllowListed_AndNoLineIsStale()
        {
            var found = Scan(FrameworkPaths.Framework, RuntimeFolders()).SceneTypes;
            var unlisted = found.Where(f => !AllowList.ContainsKey(f)).ToList();
            Assert.IsEmpty(unlisted, "these rule files touch a scene type -- keep the decision in the rule with plain values and the scene work in its "
                + "runner or view, or list them with a reason:\n  " + string.Join("\n  ", unlisted));
            var stale = AllowList.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(stale, "these allow-list lines are no longer needed -- delete them:\n  " + string.Join("\n  ", stale));
            Assert.IsTrue(AllowList.Values.All(reason => !string.IsNullOrWhiteSpace(reason)), "every allow-list line says why");
        }

        // Every rule file keeps no mutable static, or the static is allow-listed with a reason, and no line is stale
        [Test]
        public void EveryRuleFile_KeepsNoMutableStatic_OrIsAllowListed_AndNoLineIsStale()
        {
            var found = Scan(FrameworkPaths.Framework, RuntimeFolders()).Statics;
            var unlisted = found.Where(f => !StaticAllowList.ContainsKey(f)).ToList();
            Assert.IsEmpty(unlisted, "these rule files keep a mutable static -- pass the state in (a per-session object), or list it with a "
                + "reason:\n  " + string.Join("\n  ", unlisted));
            var stale = StaticAllowList.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(stale, "these allow-list lines are no longer needed -- delete them:\n  " + string.Join("\n  ", stale));
            Assert.IsTrue(StaticAllowList.Values.All(reason => !string.IsNullOrWhiteSpace(reason)), "every allow-list line says why");
        }

        // The scan catches what it is for, on planted files: each scene type and each static in a rule file is red (a file of a Rules/
        // folder whatever its name, a rule-named file anywhere); a runner, and the words in a comment or a string, are not
        [Test]
        public void ThePlantedSceneTypesAndStatics_AreFound_InRuleFilesOnly()
        {
            string root = Path.Combine(Path.GetTempPath(), "rule_purity_" + System.Guid.NewGuid().ToString("N")).Replace('\\', '/');
            try
            {
                void Plant(string rel, string source)
                {
                    string path = Path.Combine(root, rel);
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, source);
                }
                Plant("D/Runtime/Rules/AimRule.cs", "class A { UnityEngine.GameObject g; }");
                Plant("D/Runtime/Rules/HostRules.cs", "class B : UnityEngine.MonoBehaviour { }");
                Plant("D/Runtime/Rules/PanelResolver.cs", "using UnityEngine.UIElements;\nclass C { }");
                Plant("D/Runtime/Rules/TourPlan.cs", "class D { // GameObject\n string s = \"MonoBehaviour UIElements\"; UnityEngine.Vector3 v; }");
                Plant("D/Runtime/Rules/Aim/Table.cs", "class F { static int _hits; UnityEngine.GameObject g; }");
                Plant("D/Runtime/Tour/StepRule.cs", "class G { static readonly List<int> Seen = new(); }");
                Plant("D/Runtime/Tour/TourRunner.cs", "class E : UnityEngine.MonoBehaviour { UnityEngine.GameObject g; static int _n; }");

                var found = Scan(root, new[] { root + "/D/Runtime" });
                CollectionAssert.AreEqual(new[]
                {
                    "D/Runtime/Rules/Aim/Table.cs | GameObject",
                    "D/Runtime/Rules/AimRule.cs | GameObject",
                    "D/Runtime/Rules/HostRules.cs | MonoBehaviour",
                    "D/Runtime/Rules/PanelResolver.cs | UIElements",
                }, found.SceneTypes);
                CollectionAssert.AreEqual(new[] { "F._hits", "G.Seen" }, found.Statics);
                Assert.AreEqual(6, found.Rules, "the five files of Rules/ and the rule-named file were read, the runner was not");
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
