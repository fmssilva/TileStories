// The lost wall's guard: no client fades or tells the loss.
// Outside its owners (WallViewRule decides, OffWallFlow applies, the session host fades the markers, the AR pop tells it) no code sets the fade gate, hides the
// markers' content, puts a place in Lost or names the loss's words (U-WC2-8d). Comments do not count; a planted client is red.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class OffWallOwnerTests
    {
        public static readonly string[] Owners =
        {
            "Assets/Framework/Wall/Runtime/Panel/World/OffWallFlow.cs", "Assets/Framework/Wall/Runtime/Panel/World/PlaceWorldGroup.cs",
            "Assets/Framework/Wall/Runtime/Rules/Session/WallViewRule.cs", "Assets/Framework/Wall/Runtime/Rules/Session/ArStatusRule.cs",
            "Assets/Framework/Wall/Runtime/Rules/World/PlaceGroupRule.cs", "Assets/Framework/Wall/Runtime/Session/WallArSessionHost.cs",
            "Assets/Framework/Wall/Runtime/Session/Screen/ArStatusPanelView.cs", "Assets/Framework/Wall/Runtime/Markers/World/MarkerView.cs",
            "Assets/Framework/AppShell/Runtime/Main/ArPopHost.cs",
        };

        public static readonly Dictionary<string, (int count, string why)> Allowed = new()
        {
            ["Assets/Framework/Services/Runtime/Ui/Components/Icons/TsIcons.cs"] = (1, "the AR found glyph's icon id, not the notice's words"),
        };

        private static readonly Regex Door = new(@"\bSetContentShown\s*\(|\.\s*Faded\s*=(?!=)|\bEnter\s*\(\s*PlaceState\s*\.\s*Lost\b|""(?:off_wall_\w+|ar_found(?:_ok)?)""");
        private static readonly Regex Comment = new(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline);

        public static int Doors(string path, string code) => Owners.Contains(path) ? 0 : Door.Matches(Comment.Replace(code, "")).Count;

        private static Dictionary<string, int> Scan()
        {
            var found = new Dictionary<string, int>();
            foreach (string root in SourceRoots.Runtime())
                foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    int at = p.IndexOf("Assets/");
                    if (at > 0) p = p.Substring(at);
                    int n = Doors(p, File.ReadAllText(file));
                    if (n > 0) found[p] = n;
                }
            return found;
        }

        [Test]
        public void NoClient_FadesTheWall_OrTellsTheLossItself()
        {
            var found = Scan();
            var errors = new List<string>();
            foreach (var (p, n) in found)
            {
                if (!Allowed.TryGetValue(p, out var a)) errors.Add(p + ": " + n + " lost-wall door(s) outside its owners: ask OffWallFlow (fade, Lost) or ArStatusRule (its words)");
                else if (n > a.count) errors.Add(p + ": " + n + " > its allowance " + a.count + " (" + a.why + ")");
            }
            foreach (var (p, a) in Allowed)
            {
                found.TryGetValue(p, out int n);
                if (n < a.count) errors.Add(p + ": " + n + " < its allowance " + a.count + ": shrink it (" + a.why + ")");
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.Greater(SourceRoots.Runtime().Count, 5, "the scan reads the framework's runtime folders");
        }

        [Test]
        public void APlantedClient_InMedia_IsRed_TheSameInTheFlowIsNot()
        {
            const string planted = "foreach (var m in s.SpawnedMarkers) m.SetContentShown(false, 0.3f); // SetContentShown(\n" +
                                   "ar.Faded = true; group.Enter(PlaceState.Lost); notice.Words = AppWords.Get(\"off_wall_title\"); var w = AppWords.Get(\"ar_found\");";
            Assert.AreEqual(5, Doors("Assets/Framework/Media/Runtime/Page/PlantedLossPage.cs", planted), "a client fading the markers, the gate, a Lost place, the loss's words: red (comments do not count)");
            Assert.AreEqual(0, Doors("Assets/Framework/Wall/Runtime/Panel/World/OffWallFlow.cs", planted), "the flow itself may");
            Assert.AreEqual(0, Doors("Assets/Framework/Media/Runtime/Page/Fine.cs", "if (ar.Faded == true) return;"), "reading the gate is fine");
        }
    }
}
