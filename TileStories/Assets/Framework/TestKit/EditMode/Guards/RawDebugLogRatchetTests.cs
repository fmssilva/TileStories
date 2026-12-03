using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // No new raw Debug.Log( (_6.0 section 4.6; 20-code-quality 2.1): every TileStories line goes through TsLog (one tag, the device's
    // logcat filter). A ratchet, shrink-only: each file's raw count today is frozen below (measured 2026-12-03, M2a4: 27 files, 50
    // lines, Tests/ folders and TsLog.cs left out); a file over its count or a new file with one fails, and a file whose count fell
    // must lower its line (a file at 0 loses it). Code only: a line's // comment is not counted.
    [Category("TestKit")]
    public class RawDebugLogRatchetTests
    {
        private const string Raw = "Debug.Log(";

        // - project-relative path -> the raw lines it may hold
        private static readonly Dictionary<string, int> Allowed = new()
        {
            ["Assets/Framework/AppShell/Editor/Build/DeviceBuild.cs"] = 2,
            ["Assets/Framework/AppShell/Runtime/AppDiagnosticsBoot.cs"] = 1,
            ["Assets/Framework/Guide/Editor/VoicePackImporter.cs"] = 1,
            ["Assets/Framework/PoiEditor/Editor/ConfigData/POIEditorToolWindow.ConfigFileIO.cs"] = 5,
            ["Assets/Framework/PoiEditor/Editor/LivePlayModeConfig/LivePlayModeConfigPush.cs"] = 1,
            ["Assets/Framework/PoiEditor/Editor/POIEditorToolWindow.cs"] = 1,
            ["Assets/Framework/PoiEditor/Editor/Popups/EditorAutomation.cs"] = 3,
            ["Assets/Framework/PoiEditor/Editor/Popups/EditorDecision.cs"] = 1,
            ["Assets/Framework/PoiEditor/Editor/Popups/EditorFilePicker.cs"] = 1,
            ["Assets/Framework/PoiEditor/Editor/Popups/EditorNotice.cs"] = 1,
            ["Assets/Framework/PoiEditor/Editor/RigLifecycle/POIEditorToolWindow.RigLifecycle.cs"] = 3,
            ["Assets/Framework/Services/Editor/Fonts/FontAtlasBuilder.cs"] = 1,
            ["Assets/Framework/Services/Editor/Media/CardMediaLibraryGenerator.cs"] = 1,
            ["Assets/Framework/Services/Editor/Theme/ThemeUssGenerator.cs"] = 1,
            ["Assets/Framework/TestKit/EditMode/TestRunBoundary.cs"] = 2,
            ["Assets/Framework/TestKit/EditMode/TestRunRecorderHooks.cs"] = 2,
            ["Assets/Framework/TestKit/PlayMode/CardTestInput.cs"] = 2,
            ["Assets/Framework/Wall/Dev/ClusterGalleryHarness.cs"] = 1,
            ["Assets/Framework/Wall/Dev/EffectsPreviewSpawner.cs"] = 1,
            ["Assets/Framework/Wall/Dev/MarkerGalleryHarness.cs"] = 7,
            ["Assets/Framework/Wall/Dev/OrientationGalleryHarness.cs"] = 1,
            ["Assets/Framework/Wall/Dev/OutlinePreviewSpawner.cs"] = 1,
            ["Assets/Framework/Wall/Editor/ClusterPrefabWiring.cs"] = 2,
            ["Assets/Framework/Wall/Runtime/Rules/MarkerHierarchyResolver.cs"] = 2,
            ["Assets/Framework/Wall/Runtime/Session/WallSession.cs"] = 4,
            ["Assets/Framework/Wall/Runtime/Tracking/ImmersalWallTracker.cs"] = 1,
            ["Assets/Framework/WallTime/Runtime/State/WallTimeHost.cs"] = 1,
        };

        // The raw count of one source text: code only (a line's // comment left out)
        public static int Count(string text)
        {
            int n = 0;
            foreach (string line in text.Split('\n'))
            {
                int comment = line.IndexOf("//", StringComparison.Ordinal);
                string code = comment >= 0 ? line.Substring(0, comment) : line;
                for (int at = code.IndexOf(Raw, StringComparison.Ordinal); at >= 0; at = code.IndexOf(Raw, at + Raw.Length, StringComparison.Ordinal)) n++;
            }
            return n;
        }

        // Each scanned file with raw lines -> its count; (path, text) handed in
        public static Dictionary<string, int> Counts(IEnumerable<(string Path, string Text)> files) =>
            files.Select(f => (f.Path, N: Count(f.Text))).Where(f => f.N > 0).ToDictionary(f => f.Path, f => f.N);

        // "path: n > allowed" for a file over its line or with none; "path: n < allowed (lower it)" for a line that must shrink
        public static (List<string> Over, List<string> Lower) Compare(IReadOnlyDictionary<string, int> found, IReadOnlyDictionary<string, int> allowed)
        {
            var over = found.Where(f => !allowed.TryGetValue(f.Key, out int a) || f.Value > a)
                .Select(f => f.Key + ": " + f.Value + " > " + (allowed.TryGetValue(f.Key, out int a2) ? a2 : 0)).OrderBy(s => s, StringComparer.Ordinal).ToList();
            var lower = allowed.Where(a => (found.TryGetValue(a.Key, out int n) ? n : 0) < a.Value)
                .Select(a => a.Key + ": " + (found.TryGetValue(a.Key, out int n2) ? n2 : 0) + " < " + a.Value + " (lower it)").OrderBy(s => s, StringComparer.Ordinal).ToList();
            return (over, lower);
        }

        // The real tree's sources: Framework and the walls, minus Tests/ folders, TsLog.cs and this file (its planted samples)
        private static IEnumerable<(string Path, string Text)> Sources() =>
            new[] { FrameworkPaths.Framework, FrameworkPaths.Apps }
                .SelectMany(root => Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                .Select(p => p.Replace('\\', '/'))
                .Where(p => !p.Contains("/Tests/") && Path.GetFileName(p) != nameof(TsLog) + ".cs" && Path.GetFileName(p) != nameof(RawDebugLogRatchetTests) + ".cs")
                .Select(p => (p, File.ReadAllText(p)));

        [Test]
        public void NoFile_HoldsMoreRawDebugLogThanItsFrozenCount_AndAFallenCountIsLowered()
        {
            var files = Sources().ToList();
            Assert.Greater(files.Count, 500, "precondition: the scan read the tree");
            var (over, lower) = Compare(Counts(files), Allowed);
            CollectionAssert.IsEmpty(over, "a raw Debug.Log( was added: write it through TsLog (Info, Warn, Error, Detail)");
            CollectionAssert.IsEmpty(lower, "a file's raw count fell: lower its line in Allowed (shrink-only)");
        }

        // The check catches what it is for, on handed-in files: a new file and a grown one fail, a shrunk one asks for its line
        // lowered, a comment is not counted
        [Test]
        public void APlantedRawLog_IsCaught_AndACommentIsNot()
        {
            var planted = new[]
            {
                ("Geo/Runtime/GeoHost.cs", "void A() { Debug.Log(\"x\"); }\n// Debug.Log(\"in a comment\")"),
                ("Wall/Old.cs", "void B() { Debug.Log(\"a\"); Debug.Log(\"b\"); Debug.Log(\"c\"); }"),
                ("Card/Less.cs", "void C() { Debug.LogWarning(\"not raw\"); }"),
            };
            var allowed = new Dictionary<string, int> { ["Wall/Old.cs"] = 2, ["Card/Less.cs"] = 1 };
            var counts = Counts(planted);
            Assert.AreEqual(1, counts["Geo/Runtime/GeoHost.cs"], "a comment's mention is not counted");
            var (over, lower) = Compare(counts, allowed);
            CollectionAssert.AreEqual(new[] { "Geo/Runtime/GeoHost.cs: 1 > 0", "Wall/Old.cs: 3 > 2" }, over);
            CollectionAssert.AreEqual(new[] { "Card/Less.cs: 0 < 1 (lower it)" }, lower);
        }
    }
}
