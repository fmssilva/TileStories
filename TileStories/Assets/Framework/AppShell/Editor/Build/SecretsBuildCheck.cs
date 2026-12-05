using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TileStories.Editor
{
    // The build check that no workspace key sits in Assets/ or StreamingAssets.
    // Before a build: no key of the workspace's `.secrets/keys.env` may sit in Assets/ (StreamingAssets included), so none reaches a build.
    // The keys stay on the device's keystore (pasted once in the developer settings) and in the Editor's Play Mode (LocalSecretsFile).
    // A hit fails the build naming the files, never the key. No keys file on this machine: nothing to look for.
    public class SecretsBuildCheck : IPreprocessBuildWithReport
    {
        // After the wall data bake and the dev switches (the baked index is checked too)
        public int callbackOrder => 2;

        // The text files a key could be pasted into
        public static readonly IReadOnlyCollection<string> TextExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".json", ".txt", ".asset", ".cs", ".prefab", ".unity", ".md", ".uss", ".uxml", ".csv", ".xml", ".js", ".yaml", ".env", ".ini", ".cfg",
        };

        public void OnPreprocessBuild(BuildReport report)
        {
            var found = Find(Application.dataPath);
            if (found.Count > 0)
                throw new BuildFailedException("[Secrets] a key from .secrets/keys.env is in " + string.Join(", ", found)
                    + ": remove it before building (keys are pasted on the device, never built in)");
        }

        // The files under `assets` that hold a key of the workspace's keys file (their paths relative to the project)
        public static List<string> Find(string assets)
        {
            string keysPath = Path.GetFullPath(Path.Combine(assets, "..", EditorPaths.LocalSecretsFile));
            if (!File.Exists(keysPath)) return new List<string>();
            var values = DevFeatureBuildGuard.SecretValues(LocalSecretsFile.Parse(File.ReadAllText(keysPath)));
            if (values.Count == 0) return new List<string>();
            var files = Directory.EnumerateFiles(assets, "*", SearchOption.AllDirectories)
                .Where(f => TextExtensions.Contains(Path.GetExtension(f)))
                .Select(f => ("Assets" + f.Substring(assets.Length).Replace('\\', '/'), Read(f)));
            return DevFeatureBuildGuard.FilesHoldingSecrets(files, values);
        }

        private static string Read(string path)
        {
            try { return File.ReadAllText(path); }
            catch (IOException) { return ""; }
            catch (UnauthorizedAccessException) { return ""; }
        }
    }
}
