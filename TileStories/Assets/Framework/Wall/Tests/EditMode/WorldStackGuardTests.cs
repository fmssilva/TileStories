// The world's draw order has one door; screen documents read ScreenStack.
// Every sortingOrder (or Sorting/Halo/Core Order) a runtime or Dev file of the framework writes is written by WorldStackRule, WorldLayers or ScreenStack (the owners); elsewhere only a const alias that is exactly a band or one balanced call of theirs; the only exceptions are kit_lint.baseline §18's lines (U-WORLD-LAYERS-1).
// A planted number, sum or write outside the owners is red, even of a band; the owners, an exact alias, a comparison and a baseline line in its own file are not.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldStackGuardTests
    {
        private const string Root = "Assets/Framework";
        private const string Baseline = "../tools/kit_lint.baseline", BaselineHead = "## 18 world order by hand";
        private static readonly string[] Owners =
        {
            Root + "/Wall/Runtime/Rules/World/WorldStackRule.cs", Root + "/Wall/Runtime/Panel/World/WorldLayers.cs", Root + "/Services/Runtime/Ui/Screens/ScreenStack.cs",
        };
        private static readonly Regex Write = new(@"(?<decl>\bconst\s+int\s+)?(?<lhs>[\w\.]*\b(?:sortingOrder|SortingOrder|HaloOrder|CoreOrder))\s*(?<op>[+\-*/]?=)(?![=>])\s*(?<rhs>[^;]+);");
        private static readonly Regex RuleHead = new(@"^(?:WorldStackRule|ScreenStack)\.\w+");
        private static readonly Regex Comment = new(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline);
        private static readonly Regex BaselineLine = new(@"^(?<path>[^:]+\.cs): (?<line>.+) x\d+ \(world order by hand\)");

        public static bool ThroughTheRule(string rhs)
        {
            var m = RuleHead.Match(rhs);
            if (!m.Success) return false;
            string rest = rhs.Substring(m.Length).Trim();
            if (rest.Length == 0) return true;
            if (rest[0] != '(') return false;
            int depth = 0;
            for (int i = 0; i < rest.Length; i++)
            {
                if (rest[i] == '(') depth++;
                else if (rest[i] == ')' && --depth == 0) return i == rest.Length - 1;
            }
            return false;
        }

        public static Dictionary<string, List<string>> BaselineLines(string text)
        {
            var o = new Dictionary<string, List<string>>();
            bool inside = false;
            foreach (string raw in text.Split('\n'))
            {
                string line = raw.TrimEnd('\r');
                if (line.StartsWith("## ")) inside = line.StartsWith(BaselineHead);
                else if (inside && BaselineLine.Match(line) is { Success: true } m)
                {
                    if (!o.TryGetValue(m.Groups["path"].Value, out var list)) o[m.Groups["path"].Value] = list = new List<string>();
                    list.Add(m.Groups["line"].Value);
                }
            }
            return o;
        }

        public static List<string> Strays(string path, string code, Dictionary<string, List<string>> baseline = null)
        {
            var o = new List<string>();
            if (Owners.Contains(path)) return o;
            List<string> ok = null;
            baseline?.TryGetValue(path, out ok);
            foreach (Match m in Write.Matches(Comment.Replace(code, "")))
            {
                string line = Regex.Replace(m.Groups["lhs"].Value + " = " + m.Groups["rhs"].Value.Trim(), @"\s+", " ");
                if (m.Groups["decl"].Success && m.Groups["op"].Value == "=" && ThroughTheRule(m.Groups["rhs"].Value.Trim())) continue;
                if (ok != null && ok.Contains(line)) continue;
                o.Add(line);
            }
            return o;
        }

        [Test]
        public void EveryRuntimeOrder_GoesThroughTheDoor_OrIsABaselineLine()
        {
            var baseline = BaselineLines(File.ReadAllText(Baseline));
            var errors = new List<string>();
            foreach (string root in SourceRoots.Runtime())
                foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    if (p.Contains("/Tests/") || p.Contains("/Editor/")) continue;
                    foreach (var s in Strays(p, File.ReadAllText(p), baseline)) errors.Add(p + ": " + s + ": seat it (WorldLayers.Seat) or read ScreenStack");
                }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void APlantedNumberOrExpression_IsRed_TheOwnersAReadThroughThemAndABaselineLine_AreNot()
        {
            string planted = Root + "/Wall/Runtime/Markers/World/Planted.cs";
            Assert.AreEqual(2, Strays(planted, "r.sortingOrder = 7; public const int SortingOrder = 50;").Count, "two numbers of its own: red");
            Assert.AreEqual(3, Strays(planted, "r.sortingOrder = other.sortingOrder + 1; r.sortingOrder += 2; c.sortingOrder = Compute(x);").Count, "a sum, a step and a call: red");
            Assert.AreEqual(2, Strays(planted, "r.sortingOrder = WorldStackRule.Panel; d.sortingOrder = ScreenStack.Pages;").Count, "a write outside the owners, even of a band or a screen row: red");
            Assert.AreEqual(3, Strays(planted, "const int SortingOrder = WorldStackRule.Marks + 5; const int HaloOrder = WorldStackRule.Order(x) + Other(y); const int CoreOrder = WorldStackRule.Order(x)(y);").Count, "a sum, a call followed by more: red (balanced parentheses only)");
            Assert.AreEqual(0, Strays(planted, "public const int SortingOrder = WorldStackRule.Panel; const int CoreOrder = WorldStackRule.Order(WorldLayerId.Markers, Cm(a, b), 1); if (r.sortingOrder == 3 || r.sortingOrder != 4) return;").Count, "an exact alias of a band or one balanced call, and a comparison: green");
            Assert.IsTrue(ThroughTheRule("WorldStackRule.Order(Id(a), 1)") && !ThroughTheRule("WorldStackRule.Order(a) + WorldStackRule.Order(b)") && !ThroughTheRule("WorldStackRule.Order(a"), "the balanced reader");
            Assert.AreEqual(1, Strays(planted, "lr.sortingOrder = order;").Count, "a value of its own anywhere: red");
            Assert.AreEqual(0, Strays(Owners[1], "r.sortingOrder = order;").Count, "the door writes the number");
            var baseline = BaselineLines(BaselineHead + " · x\nAssets/Framework/Card/X.cs: r.sortingOrder = OnTapHost.SortingOrder x1 (world order by hand) | why: its round\n## 19 other\nAssets/Framework/Card/X.cs: r.sortingOrder = 9 x1 (world order by hand) | why: no");
            Assert.AreEqual(0, Strays("Assets/Framework/Card/X.cs", "r.sortingOrder = OnTapHost.SortingOrder;", baseline).Count, "a §18 baseline line in its own file");
            Assert.AreEqual(1, Strays("Assets/Framework/Card/X.cs", "r.sortingOrder = 9;", baseline).Count, "a line under another head is no exception");
            Assert.AreEqual(1, Strays(planted, "r.sortingOrder = OnTapHost.SortingOrder;", baseline).Count, "nor in another file");
        }
    }
}
