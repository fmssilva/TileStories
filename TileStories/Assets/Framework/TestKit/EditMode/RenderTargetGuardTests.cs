using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Tests
{
    // The render-target rule (_3.3 R15.2), held by a scan of every domain.
    // Runtime/**/World/ is uGUI, Runtime/**/Screen/ UI Toolkit on the screen, Blocks/ and Elements/ UI Toolkit on any panel: they never name a sheet or host type, the screen PanelSettings or Screen.width/height; no UnityEngine.UI or TMPro in a UI Toolkit folder, no UnityEngine.UIElements in World/.
    // Today's breaks are in ONE allow-list, a reason per line (the world panels' UI Toolkit is decided, UP-10); a stale line fails, so it only shrinks. Comments and strings are not scanned.
    [Category("TestKit")]
    public class RenderTargetGuardTests
    {
        private const string SheetType = "sheet-type";
        private const string ScreenSize = "screen-size";
        private const string ScreenPanel = "screen-panel-settings";
        private const string UguiInUitk = "ugui-in-uitk";
        private const string UitkInWorld = "uitk-in-world";

        private static readonly Regex Sheet = new(@"\b(PoiCardSheetView|PoiCardHost|NavController|TakeoverView|BlockStackView|CardChromeView)\b");
        private static readonly Regex Size = new(@"\bScreen\s*\.\s*(width|height)\b");
        private static readonly Regex Panel = new(@"\bPanelSettings\b");
        private static readonly Regex Ugui = new(@"\bUnityEngine\.UI(?![A-Za-z0-9_])|\bTMPro\b");
        private static readonly Regex Uitk = new(@"\bUnityEngine\.UIElements\b");

        private static readonly Regex NotCode = new(
            @"//[^\n]*|/\*.*?\*/|@""(?:[^""]|"""")*""|""(?:[^""\\\n]|\\.)*""|'(?:[^'\\\n]|\\.)'", RegexOptions.Singleline);

        private static readonly Dictionary<string, string> AllowList = new()
        {
            ["Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs | " + SheetType] =
                "holds the sheet's NavController (_nav) for the model and the jump: S2 reads both through BlockBindContext",
            ["Wall/Runtime/Panel/World/WallPanelView.cs | " + UitkInWorld] = "owns the panel's World Space UIDocument (UP-10)",
            ["Wall/Runtime/Panel/World/UiDocumentContent.cs | " + UitkInWorld] = "a UI Toolkit element as a panel's content (WP-69)",
            ["Wall/Runtime/Panel/World/WorldLayer.cs | " + UitkInWorld] = "reads the screen rows' UI Toolkit bounds to bound the world's band",
            ["Wall/Runtime/OnTap/World/OnTapView.cs | " + UitkInWorld] = "On tap fills its panel's UI document (OT-31, WP-69)",
            ["Card/Runtime/OnWall/World/CardOnWallView.cs | " + UitkInWorld] = "the card on the wall fills its panel's UI document (WP-110, WP-106)",
            ["Wall/Runtime/OnTap/World/OnTapHost.cs | " + UitkInWorld] = "holds On tap's element hidden until its entrance (style.opacity; OT-31, WP-69)",
            ["Wall/Runtime/Panel/World/ChosenPlaceGuide.cs | " + UitkInWorld] = "the chosen place's Show frame and edge guide, drawn on the WorldLayer's UI Toolkit host (DC-88, UP-10)",
            ["Wall/Runtime/Panel/World/AzuWorldView.cs | " + UitkInWorld] = "Azu's figure on the wall, drawn on the WorldLayer's UI Toolkit host (DC-178, UP-10)",
            ["Wall/Runtime/Panel/World/PageItemLaid.cs | " + UitkInWorld] = "an item page's item laid in the world: the page's head and dock as UI Toolkit screen rows (U-MD10, UP-10)",
            ["Wall/Runtime/Panel/World/PieceControlsView.cs | " + UitkInWorld] = "a laid piece's kit controls in the world's own UI Toolkit document (WorldLayer.WorldRoot, UP-10)",
            ["Wall/Runtime/Panel/World/PieceGestures.cs | " + UitkInWorld] = "the laid pieces' touches: a finger on screen UI or a piece's controls is theirs (ScreenUIHit, UP-10)",
            ["Wall/Runtime/Panel/World/PieceGizmoView.cs | " + UitkInWorld] = "the move arrows (TsMoveArrows) seated in the piece controls row's UI Toolkit host (UP-10)",
            ["Wall/Runtime/Panel/World/PlacingAidsView.cs | " + UitkInWorld] = "a laid piece's screen aids (Helpers.Show) drawn on the world's UI Toolkit screen layer (UP-10)",
            ["Wall/Runtime/Panel/World/WallPlanFlow.cs | " + UitkInWorld] = "the wall plan's kit TsMiniPlan on the world's UI Toolkit screen layer (UP-10)",
            ["Wall/Runtime/Panel/World/WorldLayers.cs | " + UitkInWorld] = "the depth and draw-order door: gives the screen rows their UI Toolkit host (WorldRoot, UP-10)",
            ["Wall/Runtime/Panel/World/WorldPanel.cs | " + UitkInWorld] = "an asked wall panel's coming, rest and going: its parts are the panel's UI Toolkit elements (UP-10)",
            ["Wall/Runtime/Panel/World/WorldPanelAsk.cs | " + UitkInWorld] = "what a client hands its place to open a panel: its UI Toolkit content and parts (UP-10)",
        };

        private sealed class Targets
        {
            public string Root;
            public IEnumerable<string> AnyPanel, Screen, World;
        }

        private static Targets Real() => new()
        {
            Root = FrameworkPaths.Framework,
            AnyPanel = RuntimeFoldersNamed("Blocks").Concat(RuntimeFoldersNamed("Elements"))
                .Where(d => Regex.IsMatch(d.Substring(FrameworkPaths.Framework.Length), @"^/[^/]+/Runtime/(Blocks|Elements)$")).ToList(),
            Screen = RuntimeFoldersNamed("Screen"),
            World = RuntimeFoldersNamed("World"),
        };

        private static List<string> RuntimeFoldersNamed(string name) =>
            Directory.GetDirectories(FrameworkPaths.Framework, name, SearchOption.AllDirectories)
                .Select(d => d.Replace('\\', '/'))
                .Where(d => Regex.IsMatch(d.Substring(FrameworkPaths.Framework.Length), @"^/[^/]+/Runtime/"))
                .OrderBy(d => d, System.StringComparer.Ordinal).ToList();

        private static List<string> Files(IEnumerable<string> folders) =>
            folders.Where(Directory.Exists).SelectMany(d => Directory.GetFiles(d, "*.cs", SearchOption.AllDirectories))
                .Select(p => p.Replace('\\', '/')).Distinct().ToList();

        private static List<string> Scan(Targets targets)
        {
            var found = new List<string>();
            void Check(IEnumerable<string> folders, bool anyPanel, bool uitk, bool world)
            {
                foreach (string file in Files(folders))
                {
                    string code = NotCode.Replace(File.ReadAllText(file), " ");
                    string rel = file.Substring(targets.Root.Length).TrimStart('/');
                    if (anyPanel && Sheet.IsMatch(code)) found.Add(rel + " | " + SheetType);
                    if (anyPanel && Size.IsMatch(code)) found.Add(rel + " | " + ScreenSize);
                    if (anyPanel && Panel.IsMatch(code)) found.Add(rel + " | " + ScreenPanel);
                    if (uitk && Ugui.IsMatch(code)) found.Add(rel + " | " + UguiInUitk);
                    if (world && Uitk.IsMatch(code)) found.Add(rel + " | " + UitkInWorld);
                }
            }
            Check(targets.AnyPanel, anyPanel: true, uitk: true, world: false);
            Check(targets.Screen, anyPanel: false, uitk: true, world: false);
            Check(targets.World, anyPanel: false, uitk: false, world: true);
            return found.Distinct().OrderBy(s => s, System.StringComparer.Ordinal).ToList();
        }

        [Test]
        public void TheScan_ReadsTheRealFolders()
        {
            var real = Real();
            foreach (var (target, folders, atLeast, example) in new (string, IEnumerable<string>, int, string)[]
            {
                ("any-panel", real.AnyPanel, 60, "Card/Runtime/Blocks/About/HeaderBlockView.cs"),
                ("screen", real.Screen, 60, "Card/Runtime/Sheet/Screen/PoiCardSheetView.cs"),
                ("world", real.World, 15, "Wall/Runtime/Markers/World/MarkerView.cs"),
            })
            {
                var files = Files(folders);
                Assert.GreaterOrEqual(files.Count, atLeast, "the " + target + " folders hold the code the rule is about");
                CollectionAssert.Contains(files, FrameworkPaths.Framework + "/" + example, "the scan reaches " + example);
            }
            Assert.IsTrue(Directory.Exists(FrameworkPaths.UiComponents), "the card's Elements/ (the components) exists");
            CollectionAssert.AreEquivalent(new[] { FrameworkPaths.UiBlocks, FrameworkPaths.UiComponents }, real.AnyPanel,
                "today the any-panel folders of every domain are the card's Blocks/ and Elements/");
        }

        [Test]
        public void EveryViolation_IsAllowListedWithAReason_AndNoAllowListLineIsStale()
        {
            var found = Scan(Real());
            var unlisted = found.Where(f => !AllowList.ContainsKey(f)).ToList();
            Assert.IsEmpty(unlisted, "these break the render-target rule (_3.3 R15.2) -- fix them, or list them with a reason:\n  " + string.Join("\n  ", unlisted));
            var stale = AllowList.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(stale, "these allow-list lines no longer break the rule -- delete them:\n  " + string.Join("\n  ", stale));
            Assert.IsTrue(AllowList.Values.All(reason => !string.IsNullOrWhiteSpace(reason)), "every allow-list line says why");
        }

        [Test]
        public void ThePlantedViolations_AreFound_ByFileAndRule_AndCommentsAreNot()
        {
            string root = Path.Combine(Path.GetTempPath(), "ui_guard_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                void Plant(string rel, string source)
                {
                    string path = Path.Combine(root, rel);
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, source);
                }
                Plant("Blocks/X/PlantedSheet.cs", "class A { private NavController _nav; }");
                Plant("Components/PlantedHost.cs", "class B { void M() { var h = new PoiCardHost(); } }");
                Plant("Blocks/X/PlantedSize.cs", "class C { float W => Screen.width; }");
                Plant("Components/PlantedPanel.cs", "class D { PanelSettings p; }");
                Plant("Screen/Y/PlantedUgui.cs", "using UnityEngine.UI;\nclass E { }");
                Plant("Blocks/X/PlantedTmp.cs", "class F { TMPro.TMP_Text t; }");
                Plant("World/Z/PlantedUitk.cs", "using UnityEngine.UIElements;\nclass G { }");
                Plant("Blocks/X/Clean.cs", "using UnityEngine.UIElements;\n// NavController PoiCardHost Screen.width UnityEngine.UI\nclass H { string s = \"TakeoverView // PanelSettings\"; /* BlockStackView */ }");
                Plant("Screen/Y/CleanUitk.cs", "using UnityEngine.UIElements;\nclass I { }");
                Plant("World/Z/CleanUgui.cs", "using UnityEngine.UI;\nclass J { }");

                CollectionAssert.AreEqual(new[]
                {
                    "Blocks/X/PlantedSheet.cs | " + SheetType,
                    "Blocks/X/PlantedSize.cs | " + ScreenSize,
                    "Blocks/X/PlantedTmp.cs | " + UguiInUitk,
                    "Components/PlantedHost.cs | " + SheetType,
                    "Components/PlantedPanel.cs | " + ScreenPanel,
                    "Screen/Y/PlantedUgui.cs | " + UguiInUitk,
                    "World/Z/PlantedUitk.cs | " + UitkInWorld,
                }, Scan(new Targets
                {
                    Root = root.Replace('\\', '/'),
                    AnyPanel = new[] { Path.Combine(root, "Blocks"), Path.Combine(root, "Components") },
                    Screen = new[] { Path.Combine(root, "Screen") },
                    World = new[] { Path.Combine(root, "World") },
                }));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
