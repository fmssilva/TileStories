// The world's draw order has one owner: WorldStackRule.
// Every sortingOrder (or Sorting/Halo/Core Order) a runtime file of the wall writes is one of WorldStackRule's bands or calls, or is on the short Allowed list with its reason (U-WC2-MARK): a literal, a sum or any other value of its own is red.
// A planted number or expression is red; the rule itself, a read through the rule and an allowed line are not.
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldStackGuardTests
    {
        private const string Root = "Assets/Framework/Wall/Runtime";
        private const string Owner = "Assets/Framework/Wall/Runtime/Rules/World/WorldStackRule.cs";
        private static readonly Regex Write = new(@"(?<lhs>[\w\.]*\b(?:sortingOrder|SortingOrder|HaloOrder|CoreOrder))\s*(?<op>[+\-*/]?=)(?!=)\s*(?<rhs>[^;]+);");
        private static readonly Regex ThroughTheRule = new(@"^WorldStackRule\.\w+(?:\([^;]*\))?$");
        private static readonly Regex Comment = new(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline);

        private static readonly Dictionary<string, string[]> Allowed = new()
        {
            [Root + "/Lines/World/WorldLineView.cs"] = new[] { "lr.sortingOrder = order" },
            [Root + "/Panel/World/PictureQuadContent.cs"] = new[] { "Renderer.sortingOrder = body", "_shadowRenderer.sortingOrder = body - 1" },
            [Root + "/Panel/World/WorldLayer.cs"] = new[] { "_worldDoc.sortingOrder = low.sortingOrder - 1" },
        };

        public static List<string> Strays(string path, string code)
        {
            var o = new List<string>();
            if (path == Owner) return o;
            Allowed.TryGetValue(path, out var ok);
            foreach (Match m in Write.Matches(Comment.Replace(code, "")))
            {
                string line = Regex.Replace(m.Groups["lhs"].Value + " = " + m.Groups["rhs"].Value.Trim(), @"\s+", " ");
                if (m.Groups["op"].Value == "=" && ThroughTheRule.IsMatch(m.Groups["rhs"].Value.Trim())) continue;
                if (ok != null && System.Array.IndexOf(ok, line) >= 0) continue;
                o.Add(line);
            }
            return o;
        }

        [Test]
        public void EveryWallRuntimeOrder_ReadsTheRule_OrIsAllowedWithItsReason()
        {
            var errors = new List<string>();
            foreach (string file in Directory.GetFiles(Root, "*.cs", SearchOption.AllDirectories))
            {
                string p = file.Replace('\\', '/');
                foreach (var s in Strays(p, File.ReadAllText(p))) errors.Add(p + ": " + s + ": read the band from WorldStackRule");
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void APlantedNumberOrExpression_IsRed_TheRuleAReadThroughItAndAnAllowedLine_AreNot()
        {
            string planted = Root + "/Markers/World/Planted.cs";
            Assert.AreEqual(2, Strays(planted, "r.sortingOrder = 7; public const int SortingOrder = 50;").Count, "two numbers of its own: red");
            Assert.AreEqual(3, Strays(planted, "r.sortingOrder = other.sortingOrder + 1; r.sortingOrder += 2; c.sortingOrder = Compute(x);").Count, "a sum, a step and a call: red");
            Assert.AreEqual(2, Strays(planted, "r.sortingOrder = WorldStackRule.Marks + 5; r.sortingOrder += WorldStackRule.Laid;").Count, "a sum or a step on the rule's band is a value of its own");
            Assert.AreEqual(0, Strays(planted, "r.sortingOrder = WorldStackRule.Marks; x.sortingOrder = WorldStackRule.Body(true, rank); if (r.sortingOrder == 3 || r.sortingOrder != 4) return;").Count, "a band or a call of the rule, and a comparison: green");
            Assert.AreEqual(1, Strays(planted, "lr.sortingOrder = order;").Count, "an allowed line is allowed only in its own file");
            Assert.AreEqual(0, Strays(Root + "/Lines/World/WorldLineView.cs", "lr.sortingOrder = order;").Count, "the line's two renderers take HaloOrder / CoreOrder, the rule's");
            Assert.AreEqual(0, Strays(Owner, "public const int Marks = 0; r.sortingOrder = 3;").Count, "the rule itself owns the numbers");
        }
    }
}
