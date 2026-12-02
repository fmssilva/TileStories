using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // Before a build, after the wall data bake: reads every wall's baked copy (StreamingAssets/<Wall>/index.json, what the app will
    // ship with) and, if a developer-only switch is ON and would take effect in this build, asks the developer to confirm. The bake
    // leaves the switches out (they are Editor state), so this is the last line of defence, not the first. Cancel (or Esc / closing
    // the dialog, or an unattended run: EditorAutomation) fails the build naming the switch; nothing is changed in any file.
    // -allowDevSwitches on Unity's command line keeps the build going with a warning (BuildGateRule).
    public class DevFeatureBuildCheck : IPreprocessBuildWithReport
    {
        public int callbackOrder => 1;

        [EditorQuestion] internal const string DevSwitchBuildQuestion = "dev-switch-build";

        // Did Unity's command line allow developer-only switches in this build?
        private static bool AllowDevSwitches => Environment.GetCommandLineArgs().Contains(BuildGateRule.AllowDevSwitchesArgument);

        // Check each wall config and confirm with the developer when a dev-only switch is ON
        public void OnPreprocessBuild(BuildReport report)
        {
            bool development = (report.summary.options & BuildOptions.Development) != 0;
            var findings = new List<string>();

            string streaming = Application.dataPath + "/StreamingAssets";
            if (!Directory.Exists(streaming)) { ConfirmOrStopBuild(findings, AllowDevSwitches); return; }
            foreach (var configPath in Directory.GetFiles(streaming, BakedWallDataSource.IndexFile, SearchOption.AllDirectories))
            {
                var config = JsonUtility.FromJson<WallConfigData>(File.ReadAllText(configPath));
                foreach (var message in DevFeatureBuildGuard.ActiveMessages(config, development))
                    findings.Add(Path.GetFileName(Path.GetDirectoryName(configPath)) + ": " + message);
            }
            ConfirmOrStopBuild(findings, AllowDevSwitches);
        }

        // No findings: nothing asked. -allowDevSwitches: a warning, the build goes on. Else "Build anyway" lets it go on; Cancel (Esc,
        // the X, an unattended run) stops it with a BuildFailedException naming the switch.
        internal static void ConfirmOrStopBuild(IReadOnlyList<string> findings, bool allowDevSwitches)
        {
            var step = BuildGateRule.DevSwitches(findings?.Count ?? 0, allowDevSwitches);
            if (step == BuildGateStep.Pass) return;

            string text = string.Join("\n\n", findings);
            if (step == BuildGateStep.Warn)
            {
                Debug.LogWarning("[DevFeatureBuildCheck] built with " + BuildGateRule.AllowDevSwitchesArgument + ": " + text.Replace("\n\n", " | "));
                return;
            }

            bool buildAnyway = EditorDecision.Ask(DevSwitchBuildQuestion,
                "Developer-only switch is ON",
                text + "\n\nBuild anyway, or Cancel and switch it off first?",
                "Build anyway") == DecisionAnswer.Confirm;
            if (!buildAnyway)
                throw new BuildFailedException(BuildGateRule.DevSwitchFailure(findings));
        }
    }
}
