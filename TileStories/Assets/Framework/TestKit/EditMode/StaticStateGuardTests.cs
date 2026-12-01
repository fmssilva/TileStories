using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // StaticState's guard (_6.0 section 6, the red team's P6), held by a scan of the runtime's source: the Framework's Runtime/ and every
    // wall's Scripts/. A MUTABLE STATIC is a static field that is neither const nor readonly, a static auto-property with a setter, a
    // static event, or a static readonly collection created empty (filled later, so it is state). Each one the scan finds is either reset
    // by StaticState (an Entry names it) or in the allow-list below with why it is not visit state. A new mutable static without either
    // fails here; an allow-list line the scan no longer needs fails too, so the list can only shrink. Comments and string literals are
    // not code and are not scanned (the same blanking as RenderTargetGuardTests).
    public class StaticStateGuardTests
    {
        // - "Type.member": the statics that are not visit or session state, each with its reason
        private static readonly Dictionary<string, string> AllowList = new()
        {
            ["BlockRegistry._shared"] = "the shared registry of block kinds: composed at load (the built-ins, then the app's at BeforeSceneLoad); a reset would drop the app's kinds",
            ["ElementRegistry._shared"] = "the shared registry of element kinds: composed at load, as BlockRegistry's",
            ["NavElementRegistry._shared"] = "the shared registry of navigation elements: composed at load, as BlockRegistry's",
            ["WallSession.DemoStagesFactory"] = "the wall's dev hook: set once at load by TileStories.DevTools (DevHooks), the same for every wall; a reset would drop the dev demos",
            ["AuthoringWallDataSource.DeveloperSwitchesOf"] = "the Editor's dev hook: set once at load by DevSwitchStore (Editor state, the same for every wall); a reset would drop the developer switches from Play Mode",
            ["WallDataFiles.DefaultTrees"] = "a cache of each data record's fresh JsonUtility tree by type (its initializers): the same for every wall",
            ["PoiCardHost.DemoFactory"] = "the card's dev hook: set once at load by TileStories.DevTools (DevHooks), as WallSession.DemoStagesFactory",
            ["DeviceStateStore._current"] = "the visitor-state seam: each test assembly's SetUpFixture (IsolatedVisitorState) owns it for the run; a reset would point the run at PlayerPrefs",
            ["DevLog.Enabled"] = "the developer's per-machine switch (TileStories > Detail Logs), not visit state",
            ["MarkerLeaderLine._dashTexture"] = "a cache of one generated 2 x 1 texture, the same for every wall",
            ["ThemeController.Loaded"] = "a cache of the theme assets by key, loaded from Resources: the same for every wall",
            ["TsMaskedImage._base"] = "a cache of the one masked-image material, loaded from Resources: the same for every wall",
            ["MosaicRule.Cache"] = "a cache of the Look Kit's mosaic texture by pixels per unit: the same for every wall",
            ["MarkerCircleSpriteFactory.s_ringCache"] = "a cache of generated ring sprites by size (the factory clears it at SubsystemRegistration)",
            ["MarkerCircleSpriteFactory.s_filledCache"] = "a cache of generated disc sprites by size (the factory clears it at SubsystemRegistration)",
            ["ScreenUIHit.Hits"] = "a scratch buffer, cleared before each use",
            ["FacetSelection.None"] = "an empty set returned for a group with no pick, never written",
        };

        // Comments, then string / char literals, blanked in ONE left-to-right pass (a "//" inside a string is not a comment)
        private static readonly Regex NotCode = new(
            @"//[^\n]*|/\*.*?\*/|@""(?:[^""]|"""")*""|""(?:[^""\\\n]|\\.)*""|'(?:[^'\\\n]|\\.)'", RegexOptions.Singleline);

        private static readonly Regex TypeHeader = new(@"\b(?:class|struct|record|interface|enum)\s+(?<name>[A-Za-z_]\w*)");

        // A static member's declaration up to what follows its name: "=>" a computed property, "=" or ";" a field or event, "{" a property
        private static readonly Regex Declaration = new(
            @"(?<![\w.])static\s+(?:(?:public|private|internal|protected|new|volatile|unsafe)\s+)*(?<event>event\s+)?(?<readonly>readonly\s+)?"
            + @"(?<type>(?:[\w<>\[\],.?]|\s|(?<=[<,\s])\([^()]*\))+?)\s+(?<name>[A-Za-z_]\w*)\s*(?<tail>=>|=|;|\{)");

        private static readonly Regex AutoSetter = new(
            @"^\{\s*(?:(?:public|private|internal|protected)\s+)?get\s*;\s*(?:(?:public|private|internal|protected)\s+)?set\s*;");

        private static readonly Regex MutableCollection = new(@"^(?:Dictionary|List|HashSet|Queue|Stack|SortedDictionary|SortedSet|LinkedList)\s*<");

        private static readonly Regex EmptyNew = new(@"^\s*new\s*(?:[\w<>,.\s\[\]()]*?)?\(\s*[^)]*\)\s*;");

        private static readonly HashSet<string> NotAType = new() { "class", "struct", "record", "interface", "enum", "void" };

        // The runtime's source folders: the Framework's runtime roots (one or more per domain) and each wall's Scripts/
        private static IEnumerable<string> RuntimeFolders() =>
            FrameworkPaths.RuntimeRoots.Concat(Directory.GetDirectories(FrameworkPaths.Apps)
                .Select(wall => Path.Combine(wall, "Scripts")).Where(Directory.Exists));

        // The mutable statics of every .cs under the folders, as "Type.member"
        private static List<string> Scan(IEnumerable<string> folders, out int filesScanned)
        {
            var found = new List<string>();
            filesScanned = 0;
            foreach (string folder in folders)
                foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
                {
                    filesScanned++;
                    found.AddRange(MutableStatics(NotCode.Replace(File.ReadAllText(file), m => new string(' ', m.Length))));
                }
            return found.Distinct().OrderBy(s => s, System.StringComparer.Ordinal).ToList();
        }

        // The mutable statics one source declares, each named by its innermost enclosing type
        private static IEnumerable<string> MutableStatics(string code)
        {
            // - each type's body: from its header's "{" to the matching "}"
            var bodies = new List<(int Start, int End, string Name)>();
            foreach (Match header in TypeHeader.Matches(code))
            {
                int open = code.IndexOf('{', header.Index), semicolon = code.IndexOf(';', header.Index);
                if (open < 0 || (semicolon >= 0 && semicolon < open)) continue;
                int depth = 0, close = open;
                for (; close < code.Length; close++)
                {
                    if (code[close] == '{') depth++;
                    else if (code[close] == '}' && --depth == 0) break;
                }
                bodies.Add((open, close, header.Groups["name"].Value));
            }
            foreach (Match d in Declaration.Matches(code))
            {
                string type = d.Groups["type"].Value.Trim(), name = d.Groups["name"].Value, tail = d.Groups["tail"].Value;
                if (NotAType.Contains(type) || name == "operator" || type.EndsWith("operator") || tail == "=>") continue;
                bool mutable;
                if (d.Groups["event"].Success) mutable = tail != "{";   // an event with its own add / remove keeps a field the scan sees
                else if (tail == "{") mutable = AutoSetter.IsMatch(code.Substring(d.Index + d.Length - 1));
                else if (d.Groups["readonly"].Success)
                    mutable = MutableCollection.IsMatch(type) && tail == "=" && EmptyNew.IsMatch(code.Substring(d.Index + d.Length));
                else mutable = true;
                if (!mutable) continue;
                string owner = bodies.Where(b => b.Start < d.Index && d.Index < b.End).OrderByDescending(b => b.Start)
                    .Select(b => b.Name).FirstOrDefault() ?? "?";
                yield return owner + "." + name;
            }
        }

        // What StaticState resets, as "Type.member"
        private static List<string> Reset() =>
            StaticState.Entries.SelectMany(e => e.Members.Select(m => e.Owner.Name + "." + m)).ToList();

        // The scan reads the real runtime: not vacuous (the folders hold the code, and a known static is found)
        [Test]
        public void TheScan_ReadsTheRealRuntime_AndFindsItsKnownStatics()
        {
            var found = Scan(RuntimeFolders(), out int files);
            Assert.Greater(files, 300, "the scan read the runtime's sources (FrameworkPaths.RuntimeRoots and each wall's Scripts/)");
            CollectionAssert.Contains(found, "SelectionEventBus.CurrentPoiId", "an auto-property with a setter");
            CollectionAssert.Contains(found, "SelectionEventBus.OnMarkerSelected", "an event");
            CollectionAssert.Contains(found, "CategoryPalette._colorOverrides", "a field");
            CollectionAssert.Contains(found, "ThemeController.Marked", "a readonly collection created empty");
        }

        // Every mutable static is reset by StaticState or allow-listed with a reason, and neither list names one that is gone
        [Test]
        public void EveryMutableStatic_IsResetOrAllowListed_AndNoLineIsStale()
        {
            var found = Scan(RuntimeFolders(), out _);
            var reset = Reset();
            var unlisted = found.Where(f => !reset.Contains(f) && !AllowList.ContainsKey(f)).ToList();
            Assert.IsEmpty(unlisted, "a mutable static with no reset: add its owner's reset to StaticState.Entries (or, if it is not visit "
                + "state, allow-list it here with why):\n  " + string.Join("\n  ", unlisted));
            var staleReset = reset.Where(r => !found.Contains(r)).ToList();
            Assert.IsEmpty(staleReset, "StaticState.Entries names a static the source no longer declares:\n  " + string.Join("\n  ", staleReset));
            var staleAllow = AllowList.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(staleAllow, "these allow-list lines are no longer needed -- delete them:\n  " + string.Join("\n  ", staleAllow));
            Assert.IsEmpty(reset.Intersect(AllowList.Keys).ToList(), "a static is either reset or allow-listed, never both");
            Assert.IsTrue(AllowList.Values.All(reason => !string.IsNullOrWhiteSpace(reason)), "every allow-list line says why");
        }

        // The scan catches what it is for, on planted sources: each kind of mutable static by its type, nothing else
        [Test]
        public void ThePlantedStatics_AreFound_AndConstantsTablesAndCommentsAreNot()
        {
            string root = Path.Combine(Path.GetTempPath(), "static_guard_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(root);
                File.WriteAllText(Path.Combine(root, "Planted.cs"), string.Join("\n",
                    "public class A",
                    "{",
                    "    private static int _counter;",
                    "    public static string Name { get; private set; } = \"\";",
                    "    public static event System.Action Changed;",
                    "    private static readonly List<int> Seen = new();",
                    "    private static readonly Dictionary<(int, int), string> ByPair = new Dictionary<(int, int), string>();",
                    "    private static readonly Dictionary<int, int> Table = new() { [1] = 2 };",
                    "    private static readonly int[] Fixed = { 1, 2 };",
                    "    private const int K = 1;",
                    "    public static int Computed => K;",
                    "    public static int WithBody { get { return K; } }",
                    "    public static int Method(int x = 0) => x;",
                    "    public static bool operator ==(A a, A b) => true;",
                    "    public static bool operator !=(A a, A b) => false;",
                    "    // private static int InAComment;",
                    "    private string _s = \"static int InAString;\";",
                    "    private class B { private static float _inner = 1f; }",
                    "}",
                    "public static class C { public static void M() { } }"));
                CollectionAssert.AreEqual(new[] { "A.ByPair", "A.Changed", "A.Name", "A.Seen", "A._counter", "B._inner" },
                    Scan(new[] { root }, out int files));
                Assert.AreEqual(1, files);
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
