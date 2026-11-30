using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The rules layer stays pure (_6.0 section 1, verdict_structure section 3): a `*Rule`, `*Rules`, `*Resolver` or `*Plan` file of any domain's
    // runtime decides with plain values and touches no scene object -- no MonoBehaviour, no GameObject, no UIElements -- so it is tested in
    // EditMode without a scene, and the Lab's `*-plan.js` port to it case for case. Unity maths types (Vector3, Color, Mathf) are allowed. A
    // file that breaks this is either fixed or in the allow-list below with why; a line the scan no longer needs fails, so the list can only
    // shrink. Comments and string literals are not code and are not scanned (the same blanking as RenderTargetGuardTests).
    public class RulePurityTests
    {
        // - "path relative to Framework/ | word": the rule files that touch a scene type today, each with why
        private static readonly Dictionary<string, string> AllowList = new()
        {
            ["Services/Runtime/Media/MediaPathRule.cs | GameObject"] =
                "classifies a loaded media asset by its Unity type (a glTF model imports as a prefab, a GameObject): it reads the type, never a scene object",
        };

        private static readonly Regex SceneType = new(@"\b(MonoBehaviour|GameObject|UIElements)\b");

        private static readonly Regex RuleFile = new(@"(Rule|Rules|Resolver|Plan)\.cs$");

        // Comments, then string / char literals, blanked in ONE left-to-right pass (a "//" inside a string is not a comment)
        private static readonly Regex NotCode = new(
            @"//[^\n]*|/\*.*?\*/|@""(?:[^""]|"""")*""|""(?:[^""\\\n]|\\.)*""|'(?:[^'\\\n]|\\.)'", RegexOptions.Singleline);

        // Every rule file under the folders, as "path relative to the root | word" per scene type it names
        private static List<string> Scan(string root, IEnumerable<string> folders, out int rulesScanned)
        {
            var found = new List<string>();
            rulesScanned = 0;
            foreach (string folder in folders.Where(Directory.Exists))
                foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')))
                {
                    if (!RuleFile.IsMatch(file)) continue;
                    rulesScanned++;
                    string code = NotCode.Replace(File.ReadAllText(file), " ");
                    string rel = file.Substring(root.Length).TrimStart('/');
                    foreach (Match m in SceneType.Matches(code)) found.Add(rel + " | " + m.Groups[1].Value);
                }
            return found.Distinct().OrderBy(s => s, System.StringComparer.Ordinal).ToList();
        }

        // The runtime of every domain (the dev folders hold galleries, not rules)
        private static IEnumerable<string> RuntimeFolders() =>
            Directory.GetDirectories(FrameworkPaths.Framework).Select(d => Path.Combine(d, "Runtime"))
                .Append(FrameworkPaths.LookKit).Where(Directory.Exists);

        // The scan reads the real rules: not vacuous (the domains' rule files are read, the card's and the wall's among them)
        [Test]
        public void TheScan_ReadsTheRealRuleFiles()
        {
            Scan(FrameworkPaths.Framework, RuntimeFolders(), out int rules);
            Assert.Greater(rules, 80, "the scan read the domains' rule files");
            foreach (string example in new[] { "Card/Runtime/Rules/Sheet/SheetStopRule.cs", "Wall/Runtime/Rules/MarkerOverlapResolver.cs" })
                Assert.IsTrue(File.Exists(FrameworkPaths.Framework + "/" + example), "the scan reaches " + example);
        }

        // Every rule file is pure, or allow-listed with a reason, and no allow-list line is stale
        [Test]
        public void EveryRuleFile_TouchesNoSceneType_OrIsAllowListed_AndNoLineIsStale()
        {
            var found = Scan(FrameworkPaths.Framework, RuntimeFolders(), out _);
            var unlisted = found.Where(f => !AllowList.ContainsKey(f)).ToList();
            Assert.IsEmpty(unlisted, "these rule files touch a scene type -- keep the decision in the rule with plain values and the scene work in its "
                + "runner or view, or list them with a reason:\n  " + string.Join("\n  ", unlisted));
            var stale = AllowList.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(stale, "these allow-list lines are no longer needed -- delete them:\n  " + string.Join("\n  ", stale));
            Assert.IsTrue(AllowList.Values.All(reason => !string.IsNullOrWhiteSpace(reason)), "every allow-list line says why");
        }

        // The scan catches what it is for, on planted files: each scene type in a rule file is red, a non-rule file and the words in a
        // comment or a string are not
        [Test]
        public void ThePlantedSceneTypes_AreFound_InRuleFilesOnly()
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
                Plant("D/Runtime/Tour/TourRunner.cs", "class E : UnityEngine.MonoBehaviour { UnityEngine.GameObject g; }");

                CollectionAssert.AreEqual(new[]
                {
                    "D/Runtime/Rules/AimRule.cs | GameObject",
                    "D/Runtime/Rules/HostRules.cs | MonoBehaviour",
                    "D/Runtime/Rules/PanelResolver.cs | UIElements",
                }, Scan(root, new[] { root + "/D/Runtime" }, out int rules));
                Assert.AreEqual(4, rules, "the four rule files were read, the runner was not");
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
