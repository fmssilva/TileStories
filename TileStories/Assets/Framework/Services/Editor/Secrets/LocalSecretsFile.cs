using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    // The Editor's Play Mode reads the live voice's key from the workspace's git-ignored `.secrets/keys.env` (EditorPaths.LocalSecretsFile).
    // It fills DeviceSecrets.LocalFile, so the Editor's memory store answers the Azure names in Play Mode as a tablet's keystore does
    // after the key was pasted once in the developer settings. Never during a test run (no test reaches the network), never in a build
    // (this is TileStories.Editor), never written anywhere, never logged. The file is read once per Play Mode session.
    [InitializeOnLoad]
    public static class LocalSecretsFile
    {
        // The app's secret names and the file's lines that hold them (the file's other keys are not the app's)
        public static readonly IReadOnlyDictionary<string, string> FileNameOf = new Dictionary<string, string>
        {
            [SecretNames.AzureSpeechKey] = "AZURE_SPEECH_KEY",
            [SecretNames.AzureSpeechRegion] = "AZURE_SPEECH_REGION",
        };

        private static Dictionary<string, string> _read;

        static LocalSecretsFile()
        {
            DeviceSecrets.LocalFile = Get;
            EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.ExitingPlayMode || s == PlayModeStateChange.EnteredEditMode) _read = null; };
        }

        // A name's value while the Editor plays outside a test run; null otherwise
        public static string Get(string name)
        {
            if (!EditorApplication.isPlaying || EditorAutomation.TestRunArmed) return null;
            if (!FileNameOf.TryGetValue(name ?? "", out string line)) return null;
            _read ??= Parse(ReadFile());
            return _read.TryGetValue(line, out string v) && v.Length > 0 ? v : null;
        }

        private static string ReadFile()
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", EditorPaths.LocalSecretsFile));
            try { return File.Exists(path) ? File.ReadAllText(path) : ""; }
            catch (IOException) { return ""; }
            catch (UnauthorizedAccessException) { return ""; }
        }

        // NAME=value lines (quotes trimmed; # comments and blank lines skipped)
        public static Dictionary<string, string> Parse(string text)
        {
            var o = new Dictionary<string, string>();
            foreach (string raw in (text ?? "").Split('\n'))
            {
                string l = raw.Trim();
                if (l.Length == 0 || l[0] == '#') continue;
                int eq = l.IndexOf('=');
                if (eq <= 0) continue;
                o[l.Substring(0, eq).Trim()] = l.Substring(eq + 1).Trim().Trim('"', '\'');
            }
            return o;
        }
    }
}
