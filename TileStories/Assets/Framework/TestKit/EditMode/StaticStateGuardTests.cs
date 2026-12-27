using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // StaticState's guard: every mutable runtime static is reset or allow-listed.
    // (_6.0 section 6, the red team's P6.)
    // The scan reads every runtime root (SourceRoots.Runtime: computed, so a new domain is scanned with no line to add) and every
    [Category("TestKit")]
    public class StaticStateGuardTests
    {
        private static readonly Dictionary<string, string> AllowList = new()
        {
            ["BlockRegistry._shared"] = "the shared registry of block kinds: composed at load (the built-ins, then the app's at BeforeSceneLoad); a reset would drop the app's kinds",
            ["ElementRegistry._shared"] = "the shared registry of element kinds: composed at load, as BlockRegistry's",
            ["NavElementRegistry._shared"] = "the shared registry of navigation elements: composed at load, as BlockRegistry's",
            ["WallSession.DemoStagesFactory"] = "the wall's dev hook: set once at load by TileStories.DevTools (DevHooks), the same for every wall; a reset would drop the dev demos",
            ["DeviceSecrets.LocalFile"] = "the Editor's hook: set once at load by LocalSecretsFile (TileStories.Editor: Play Mode outside test runs only); a reset would drop the live voice's key from Play Mode",
            ["AuthoringWallDataSource.DeveloperSwitchesOf"] = "the Editor's dev hook: set once at load by DevSwitchStore (Editor state, the same for every wall); a reset would drop the developer switches from Play Mode",
            ["WallDataFiles.DefaultTrees"] = "a cache of each data record's fresh JsonUtility tree by type (its initializers): the same for every wall",
            ["OnTapHost.Actions"] = "On tap's composition hook: set once at boot by AppActions.Boot (the app's one registry), as PoiCardHost.DemoFactory",
            ["PoiCardHost.Actions"] = "the card's composition hook (its Guide item and floating Guide button): set once at boot by AppActions.Boot, as OnTapHost.Actions",
            ["SearchUIHost.VoiceElsewhere"] = "the search's composition hook (its mic opens the guide's panel, DC-314): set once at boot by AppActions.Boot, as OnTapHost.Actions",
            ["AnimationOverlay.Painter"] = "Media's composition hook for the Wall Life renderer (U-MD9b sets it at boot); no visit state, nothing sets it per visit",
            ["PoiCardHost.DressGuideFace"] = "the card's composition hook: the Guide's MascotProfile.Dress, set once at boot by AppActions.Boot (the card never names the Guide)",
            ["GuideActions.Targets"] = "the guide's composition hook (the app's show-target registry): set once at boot by AppShowTargets.Boot, as PoiCardHost.Actions",
            ["GuideActions.ShownPath"] = "the guide's composition hook (the path of what the card shows): set once at boot by AppShowTargets.Boot (the guide never names the card)",
            ["PoiCardHost.DemoFactory"] = "the card's dev hook: set once at load by TileStories.DevTools (DevHooks), as WallSession.DemoStagesFactory",
            ["DeviceStateStore._current"] = "the visitor-state seam: each test assembly's SetUpFixture (IsolatedVisitorState) owns it for the run; a reset would point the run at the app's files",
            ["DeviceStateStore._app"] = "the app's store, composed at boot and at the Editor's load (AppSaveSlices.ComposeStore); a reset would leave the app with none",
            ["DeviceStateStore._root"] = "the device folder seam: a test run points it at a temp folder (IsolatedVisitorState); null is persistentDataPath",
            ["TsAvatarButton.DressFace"] = "the kit avatar's composition hook: the Guide's MascotProfile.Dress, set once at load (the kit never names the Guide), as PoiCardHost.DressGuideFace",
            ["TsLiveGround.Baked"] = "a cache of the Live ground's baked light pictures by look and size: the same for every wall, no visit state",
            ["ComponentGalleryLevels._components"] = "the level demo page being built (set at the start of Build, read while it builds): the dev gallery only, not visit state",
            ["ComponentGalleryV12Page._wall"] = "the V8 mock's cached wall picture (loaded once, read-only after): the dev gallery only, not visit state",
            ["ComponentGalleryV12Page.Pictures"] = "the V12 demo pages' cached pictures (each loaded once, read-only after): the dev gallery only, not visit state",
            ["ComponentGalleryV11Page.Seconds"] = "the V11 demo page's print knob (the light's pinned time, U-CL GUIDE): GuideV11GalleryTests sets it per print and its TearDown puts it back; the dev gallery only, not visit state",
            ["ComponentGalleryV11Page.CardMood"] = "the V11 demo page's print knob (the card panel's mood, U-CL GUIDE): GuideV11GalleryTests sets it for the thinking print and its TearDown puts it back; the dev gallery only, not visit state",
            ["DevLog.Enabled"] = "the developer's per-machine switch (TileStories > Detail Logs), not visit state",
            ["MarkerLeaderLine._dashTexture"] = "a cache of one generated 2 x 1 texture, the same for every wall",
            ["ThemeController.Loaded"] = "a cache of the theme assets by key, loaded from Resources: the same for every wall",
            ["TsMaskedImage._base"] = "a cache of the one masked-image material, loaded from Resources: the same for every wall",
            ["MosaicRule.Cache"] = "a cache of the Look Kit's mosaic texture by pixels per unit: the same for every wall",
            ["MarkerCircleSpriteFactory.s_ringCache"] = "a cache of generated ring sprites by size (the factory clears it at SubsystemRegistration)",
            ["MarkerCircleSpriteFactory.s_filledCache"] = "a cache of generated disc sprites by size (the factory clears it at SubsystemRegistration)",
            ["ScreenUIHit.Hits"] = "a scratch buffer, cleared before each use",
            ["FacetSelection.None"] = "an empty set returned for a group with no pick, never written",
            ["HelperShapes.Grown"] = "a scratch buffer of the Helpers' shapes, cleared before each use",
            ["HelperShapes.Poly"] = "a scratch buffer of the Helpers' shapes, cleared before each use",
            ["HelperShapes.PolyTris"] = "a scratch buffer of the Helpers' shapes, cleared before each use",
            ["HelperShapes._inWorld"] = "a cache of the one in-world helper material, made once: the same for every wall",
            ["HelperBody.Looks"] = "a cache of each app root's look for 3D helpers, read again when the frame, theme or mode changes (_looksAt): no visit state",
            ["HelperBody._looksAt"] = "the frame, theme and mode HelperBody.Looks was read at: the cache's key, no visit state",
            ["PictureQuadContent.NoTris"] = "an empty triangle list handed to a hidden submesh, never written",
            ["PictureQuadContent._shade"] = "a cache of the one world shadow material, made once: the same for every wall",
            ["PictureQuadContent._soft"] = "a cache of the one soft shadow texture, made once: the same for every wall",
            ["PieceFrameView.Shares"] = "a scratch buffer of the frame's light shares, cleared before each use",
            ["TsIcons.SymbolSet"] = "the symbol names' lookup, built once from TsIcons.Symbols, never written",
            ["TsIcons.Warned"] = "the names already warned about once (a log guard), no visit state",
            ["AzuWorldDemo.Place"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["AzuWorldDemo.Step"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["AzuWorldDemo._motionWas"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["AzuWorldDemo._time"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["CelebrateDemo.Piece"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["CelebrateDemo.Shown"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["ComponentGalleryHelpers.Pin"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["ComponentGalleryItemPage.Moment"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["ComponentGalleryItemPage.Shown"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["GalleryWorldDemo.Step"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["GalleryWorldDemo._choice"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["GalleryWorldDemo._own"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["GalleryWorldDemo._place"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["HelpersWorldDemo.Pin"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["HelpersWorldDemo.Shown"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["HelpersWorldDemo._driver"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["ItemPageWorldDemo.Step"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["ItemPageWorldDemo._own"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["ItemPageWorldDemo._place"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["ItemPageWorldDemo._set"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["Object3DWorldDemo.ErrorCm"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["Object3DWorldDemo.Step"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["Object3DWorldDemo._motionWas"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["Object3DWorldDemo._own"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["Object3DWorldDemo._place"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["Object3DWorldDemo._set"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["OnTapWorldDemo.Place"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["OnTapWorldDemo.Step"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["OnTapWorldDemo._lockWas"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["SeeThroughDemo.Open"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["SeeThroughDemo.Step"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["SeeThroughDemo._layer"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["SeeThroughDemo._own"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["SkinDemo.At"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["SkinDemo.Page"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["SkinDemo._place"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo.DemoDock"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo.DemoPage"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo.OffWallShown"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo.Placeholders"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo.Printing"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo.PushedBack"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo.Shaped"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo.Thumbnail"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo._facing"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo._moved"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo._ownFaces"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo._panned"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["WorldStatesDemo._undock"] = "dev demo stepper, never in a release build (TileStories.DevTools)",
            ["MockLocalizationProvider.OrbitTarget"] = "dev demo stepper, never in a release build: the Editor camera's orbit point, set by a dev demo (WorldStatesDemo), #if UNITY_EDITOR",
        };

        private static IEnumerable<string> RuntimeFolders() =>
            SourceRoots.Runtime().Concat(Directory.GetDirectories(FrameworkPaths.Apps)
                .Select(wall => Path.Combine(wall, "Scripts")).Where(Directory.Exists));

        private static List<string> Scan(IEnumerable<string> folders, out int filesScanned) => MutableStaticScan.Scan(folders, out filesScanned);

        private static List<string> Reset() =>
            StaticState.Entries.SelectMany(e => e.Members.Select(m => e.Owner.Name + "." + m)).ToList();

        [Test]
        public void TheRoots_AreComputed_TodaysTwelveAmongThem_AndANewDomainJoins()
        {
            var roots = SourceRoots.Runtime();
            Assert.GreaterOrEqual(roots.Count, 12, "precondition: every domain's runtime and dev folders were found");
            string f = FrameworkPaths.Framework;
            foreach (string known in new[] { f + "/Services/LookKit", f + "/Services/Runtime", f + "/Wall/Runtime", f + "/WallTime/Runtime",
                         f + "/Find/Runtime", f + "/Card/Runtime", f + "/Guide/Runtime", f + "/AppShell/Runtime", f + "/DevTools", f + "/Wall/Dev",
                         f + "/Find/Dev", f + "/Card/Dev" })
                CollectionAssert.Contains(roots, known);

            string root = Path.Combine(Path.GetTempPath(), "roots_" + System.Guid.NewGuid().ToString("N")).Replace('\\', '/');
            try
            {
                foreach (string folder in new[] { "Geo/Runtime/Rules", "Geo/Dev", "Geo/Editor", "Geo/Tests/EditMode", "Services/LookKit", "DevTools" })
                    Directory.CreateDirectory(root + "/" + folder);
                CollectionAssert.AreEqual(new[] { root + "/DevTools", root + "/Geo/Dev", root + "/Geo/Runtime", root + "/Services/LookKit" },
                    SourceRoots.RuntimeUnder(root), "a planted domain's Runtime/ and Dev/ are roots; Editor/ and Tests/ are not");
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }

        [Test]
        public void TheScan_ReadsTheRealRuntime_AndFindsItsKnownStatics()
        {
            var found = Scan(RuntimeFolders(), out int files);
            Assert.Greater(files, 300, "the scan read the runtime's sources (SourceRoots.Runtime and each wall's Scripts/)");
            CollectionAssert.Contains(found, "SelectionEventBus.CurrentPoiId", "an auto-property with a setter");
            CollectionAssert.Contains(found, "SelectionEventBus.OnMarkerSelected", "an event");
            CollectionAssert.Contains(found, "MarkerOverlapResolver._warnedOnce", "a field");
            CollectionAssert.Contains(found, "ThemeController.Marked", "a readonly collection created empty");
        }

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
