// The world container's guard: no world panel made outside it.
// The world container's guard: no world-space panel and no wall panel made outside the container (U-WC2-1). kit_lint §14 keeps the hand-placing calls (UIDocument, positions, projections); this keeps the panel doors; both name the same owners.
// Clients still opening their own panel are a shrink-only allowance; See through is the container's, the full background the skeleton's (U-WC2-6b).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldOwnerGuardTests
    {
        public static readonly string[] Owners =
        {
            "Assets/Framework/Wall/Runtime/Panel/World/", "Assets/Framework/Wall/Runtime/Rules/World/", "Assets/Framework/Wall/Runtime/Lines/World/",
            "Assets/Framework/AppShell/Runtime/Router/AppScreensHost.cs",
        };

        public static readonly Dictionary<string, (int count, string owner)> Allowed = new()
        {
            ["Assets/Framework/Card/Runtime/OnWall/World/CardOnWallView.cs"] = (1, "the card on the wall onto group.Open (its client round, after U-WC2-6)"),
            ["Assets/Framework/Wall/Runtime/OnTap/World/OnTapHost.cs"] = (1, "On tap onto group.Open (its client round, after U-WC2-6)"),
        };

        private static readonly Regex Door = new(@"\bPanelRenderMode\s*\.\s*WorldSpace\b|\bWallPanelView\s*\.\s*(?:Make|Spawn)\s*\(|AddComponent\s*<\s*WallPanelView\s*>|\bnew\s+PlaceWorldGroup\s*\(");
        private static readonly Regex Sight = new(@"\bnew\s+SeeThroughView\s*\(|\bnew\s+PictureQuadContent\s*\(|\bWallSurfaceStep\s*\.\s*SeeThrough\b");
        private static readonly Regex Ground = new(@"\b(?:Blurry|Covers)\s*=(?!=)|\.\s*Ground\s*\.\s*Show\s*\(");
        public const string Kit = "Assets/Framework/Services/Runtime/Ui/";
        private static readonly Regex Comment = new(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline);
        private static readonly Regex Text = new(@"@?""(?:[^""\\\n]|\\.)*""");

        public static bool Owns(string path) => Owners.Any(o => o.EndsWith("/") ? path.StartsWith(o) : path == o);

        public static int Doors(string path, string code)
        {
            if (Owns(path)) return 0;
            return Door.Matches(Text.Replace(Comment.Replace(code, ""), "\"\"")).Count;
        }

        public static int Sights(string path, string code)
        {
            string bare = Text.Replace(Comment.Replace(code, ""), "\"\"");
            return (Owns(path) ? 0 : Sight.Matches(bare).Count) + (path.StartsWith(Kit) ? 0 : Ground.Matches(bare).Count);
        }

        private static Dictionary<string, int> Scan()
        {
            var found = new Dictionary<string, int>();
            foreach (string root in SourceRoots.Runtime())
                foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    int n = Doors(p, File.ReadAllText(p));
                    if (n > 0) found[p] = n;
                }
            return found;
        }

        [Test]
        public void NoClient_OpensAWorldPanelItself_BeyondItsAllowance()
        {
            var found = Scan();
            var errors = new List<string>();
            foreach (var (p, n) in found)
            {
                if (!Allowed.TryGetValue(p, out var a)) errors.Add(p + ": " + n + " world panel door(s) outside the container: open it through WorldLayer.Place(id).Open (PlaceWorldGroup)");
                else if (n > a.count) errors.Add(p + ": " + n + " > its allowance " + a.count + " (" + a.owner + ")");
            }
            foreach (var (p, a) in Allowed)
            {
                found.TryGetValue(p, out int n);
                if (n < a.count) errors.Add(p + ": " + n + " < its allowance " + a.count + ": shrink it (" + a.owner + ")");
            }
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void APlantedWorldSpacePanel_InMedia_IsRed_TheSameInTheContainerIsNot()
        {
            const string planted = "var doc = go.AddComponent<UIDocument>(); doc.panelSettings.renderMode = PanelRenderMode.WorldSpace;" + " // PanelRenderMode.WorldSpace\n" +
                                   "var p = WallPanelView.Make(session, id, \"panel\", null, content); var s = \"WallPanelView.Make(\";";
            Assert.AreEqual(2, Doors("Assets/Framework/Media/Runtime/Page/PlantedWorldPage.cs", planted), "a world-space panel and a panel door in Media: red (comments and strings do not count)");
            Assert.AreEqual(0, Doors("Assets/Framework/Wall/Runtime/Panel/World/PlaceWorldGroup.cs", planted), "the container itself may");
            Assert.AreEqual(1, Doors("Assets/Framework/Card/Runtime/OnWall/World/CardOnWallView.cs", "new PlaceWorldGroup(layer, id);"), "a group made by hand: red");
        }

        [Test]
        public void NoClient_DrawsSeeThroughItself_ItAsksTheWorldStage()
        {
            var errors = new List<string>();
            foreach (string root in SourceRoots.Runtime())
                foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                {
                    string p = file.Replace('\\', '/');
                    if (Sights(p, File.ReadAllText(p)) > 0) errors.Add(p + ": draws See through or the full background itself: TsItemPage asks WorldStage.Current (SeeThrough, Ground)");
                }
            Assert.IsEmpty(errors, string.Join("\n", errors));
            const string planted = "var v = new SeeThroughView(layer, item, spot, face, 0.5f); WorldLayers.Seat(r, WorldLayerId.Surface, (int)WallSurfaceStep.SeeThrough);";
            Assert.AreEqual(2, Sights("Assets/Framework/Media/Runtime/Page/PlantedSeeThrough.cs", planted), "a sight drawn in Media: red");
            Assert.AreEqual(0, Sights("Assets/Framework/Wall/Runtime/Panel/World/WorldLayer.cs", planted), "the container itself may");
            Assert.AreEqual(0, Sights("Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs", "_sight = WorldStage.Current?.SeeThrough(ItemId, Picture, value);"), "the door is no draw");
            const string ground = "var g = new TsGlassSource { Blurry = true }; item.Ground.Show(picture, place, grade); bool b = g.Covers == true;";
            Assert.AreEqual(2, Sights("Assets/Framework/Media/Runtime/Page/PlantedGround.cs", ground), "a full background set in Media: red");
            Assert.AreEqual(0, Sights("Assets/Framework/Services/Runtime/Ui/Components/Page/TsItemPage.cs", ground), "the skeleton sets it");
        }

        [Test]
        public void TheGuard_AndKitLintSection14_NameTheSameContainer()
        {
            string lint = File.ReadAllText(Path.Combine(Path.GetDirectoryName(UnityEngine.Application.dataPath) ?? "", "..", "tools", "kit_lint.py"));
            int at = lint.IndexOf("OwnerRule(\"14 world by hand\"");
            Assert.GreaterOrEqual(at, 0, "kit_lint keeps its section 14");
            int end = lint.IndexOf("what goes on the wall", at);
            Assert.Greater(end, at, "kit_lint's section 14 keeps its hint after its owners");
            var owners = Regex.Matches(lint.Substring(at, end - at), "\"(Assets/Framework/[^\"]+)\"").Select(m => m.Groups[1].Value).ToList();
            Assert.IsNotEmpty(owners, "section 14 names its owners");
            var outside = owners.Where(o => !Owns(o)).ToList();
            Assert.IsEmpty(outside, "kit_lint §14 exempts a file this guard does not count as the world container: " + string.Join(", ", outside));
        }
    }
}
