using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace TileStories.Editor
{
    // The development build profile for the developer's Android device, and the one way to make it (menu or batch):
    //   - Android, a development build, signed with Unity's debug keystore, IL2CPP ARM64 as the project sets;
    //   - the app's identity pinned (name "TileStories", bundle id pt.tilestories.app);
    //   - the scenes ticked in Build Settings (the LivingRoom app);
    //   - crash reports on unless -noCrashReports (the TILESTORIES_NO_CRASH_REPORTS define, AppDiagnosticsBoot);
    //   - writes Builds/Android/TileStories-dev.apk, its build log (.build.log) and its size report (.size.txt).
    // Batch: Unity.exe -batchmode -quit -projectPath <project> -executeMethod TileStories.Editor.DeviceBuild.BuildFromCommandLine
    // (the project must not be open in another Editor). Install: adb install -r Builds/Android/TileStories-dev.apk
    public static class DeviceBuild
    {
        public const string ProductName = "TileStories";
        public const string BundleId = "pt.tilestories.app";
        public const string PackageName = "TileStories-dev";
        public const string NoCrashReportsDefine = "TILESTORIES_NO_CRASH_REPORTS";

        // The package's path from the project folder
        public static string PackagePath => EditorPaths.AndroidBuilds + "/" + PackageName + ".apk";

        // Gradle's own copy of the last package (Unity's Android build folder). Its incremental packager rewrites that .apk in place, so
        // removed assets leave dead space: the first build without the room scan stayed 258 MB with 97 MB of entries. Both copies are
        // deleted before each build, so every package is written fresh
        public const string GradlePackageFolder = "Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/outputs/apk";

        [MenuItem("TileStories/Build/Android Development Build")]
        private static void BuildFromMenu() => BuildAndroidDevelopment(crashReports: true);

        // Batch entry: exits 0 on success, 1 on failure
        public static void BuildFromCommandLine()
        {
            bool crashReports = !Environment.GetCommandLineArgs().Contains("-noCrashReports");
            var result = BuildAndroidDevelopment(crashReports);
            if (Application.isBatchMode) EditorApplication.Exit(result == BuildResult.Succeeded ? 0 : 1);
        }

        // Make the development build, then write its log and size report next to it
        public static BuildResult BuildAndroidDevelopment(bool crashReports)
        {
            // - the build number (every event of the study names it): set for this build only, then the stored one is put back, so
            //   ProjectSettings.asset stays as it is in git
            int stored = PlayerSettings.Android.bundleVersionCode;
            PlayerSettings.Android.bundleVersionCode = BuildNumberRule.Choose(GitCommitCount(), stored);
            try { return BuildWithItsNumber(crashReports); }
            finally { PlayerSettings.Android.bundleVersionCode = stored; }
        }

        // `git rev-list --count HEAD` as git prints it; null when git is not there or fails
        private static string GitCommitCount()
        {
            try
            {
                var info = new ProcessStartInfo("git", "rev-list --count HEAD")
                {
                    WorkingDirectory = Directory.GetCurrentDirectory(), RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true,
                };
                using (var git = Process.Start(info))
                {
                    string output = git.StandardOutput.ReadToEnd();
                    git.WaitForExit(5000);
                    return git.ExitCode == 0 ? output : null;
                }
            }
            catch (Exception e) when (e is System.ComponentModel.Win32Exception || e is InvalidOperationException)
            {
                return null;
            }
        }

        private static BuildResult BuildWithItsNumber(bool crashReports)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PinIdentity();
            PlayerSettings.Android.useCustomKeystore = false;   // Unity's debug keystore: the developer's own device only
            EditorUserBuildSettings.buildAppBundle = false;

            // - the voice packs are git-ignored: made again from the Lab's rendered lines before every build (Addressables then
            //   builds them with the player)
            Debug.Log(VoicePackImporter.ImportAll().ToString());

            Directory.CreateDirectory(EditorPaths.AndroidBuilds);
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = PackagePath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.Development,
                extraScriptingDefines = crashReports ? Array.Empty<string>() : new[] { NoCrashReportsDefine },
            };
            Debug.Assert(options.scenes.Length > 0, "[DeviceBuild] no scene is ticked in Build Settings");

            DeleteStalePackages(PackagePath, GradlePackageFolder);
            var clock = Stopwatch.StartNew();
            BuildReport report = BuildPipeline.BuildPlayer(options);
            clock.Stop();

            ulong packageBytes = File.Exists(PackagePath) ? (ulong)new FileInfo(PackagePath).Length : 0UL;
            File.WriteAllText(Path.ChangeExtension(PackagePath, ".size.txt"), BuildSizeReport.Text(PackagePath, packageBytes, PackedEntries(report)));
            File.WriteAllText(Path.ChangeExtension(PackagePath, ".build.log"), LogText(report, options, crashReports, clock.Elapsed, packageBytes));
            Debug.Log("[DeviceBuild] " + report.summary.result + " in " + clock.Elapsed.TotalMinutes.ToString("0.0") + " min, "
                + BuildSizeReport.Mb(packageBytes) + " -> " + PackagePath);
            return report.summary.result;
        }

        // Delete each given package file or folder that exists (the last build's outputs); returns how many were there
        public static int DeleteStalePackages(params string[] paths)
        {
            int deleted = 0;
            foreach (string path in paths)
            {
                if (File.Exists(path)) { File.Delete(path); deleted++; }
                else if (Directory.Exists(path)) { Directory.Delete(path, recursive: true); deleted++; }
            }
            return deleted;
        }

        // The app's name and bundle id, set once in Player Settings if they differ
        private static void PinIdentity()
        {
            if (PlayerSettings.productName != ProductName) PlayerSettings.productName = ProductName;
            if (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != BundleId)
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleId);
        }

        // Every packed asset of the report
        private static List<PackedEntry> PackedEntries(BuildReport report) =>
            report.packedAssets.SelectMany(file => file.contents)
                .Select(info => new PackedEntry(info.sourceAssetPath, info.packedSize))
                .ToList();

        // The build log: the result, the time, the size, the options, then every error and warning the build reported
        private static string LogText(BuildReport report, BuildPlayerOptions options, bool crashReports, TimeSpan elapsed, ulong packageBytes)
        {
            var messages = report.steps.SelectMany(step => step.messages).ToList();
            var errors = messages.Where(m => m.type == LogType.Error || m.type == LogType.Exception || m.type == LogType.Assert).ToList();
            var warnings = messages.Where(m => m.type == LogType.Warning).ToList();

            var sb = new StringBuilder();
            sb.AppendLine("Device build log");
            sb.AppendLine("Started: " + report.summary.buildStartedAt.ToString("yyyy-MM-dd HH:mm:ss") + " (Unity " + Application.unityVersion + ")");
            sb.AppendLine("Result: " + report.summary.result);
            sb.AppendLine("Build time: " + elapsed.TotalMinutes.ToString("0.0") + " min");
            sb.AppendLine("Package: " + options.locationPathName + ", " + BuildSizeReport.Mb(packageBytes));
            sb.AppendLine("Identity: " + PlayerSettings.productName + " / " + PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)
                + " " + PlayerSettings.bundleVersion + " (" + PlayerSettings.Android.bundleVersionCode + ")");
            sb.AppendLine("Profile: Android development build, debug keystore, "
                + PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) + " " + PlayerSettings.Android.targetArchitectures
                + ", crash reports " + (crashReports ? "on" : "off"));
            sb.AppendLine("Scenes: " + string.Join(", ", options.scenes));
            sb.AppendLine("Errors: " + errors.Count + ", warnings: " + warnings.Count);
            foreach (var m in errors) sb.AppendLine("  [error] " + m.content.Split('\n')[0]);
            foreach (var m in warnings.Take(50)) sb.AppendLine("  [warning] " + m.content.Split('\n')[0]);
            sb.AppendLine();
            sb.AppendLine("Steps:");
            foreach (var step in report.steps)
                sb.AppendLine("  " + step.duration.TotalSeconds.ToString("0.0").PadLeft(7) + " s  " + new string(' ', step.depth * 2) + step.name);
            return sb.ToString();
        }
    }
}
