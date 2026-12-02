using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TileStories.Editor
{
    // The one switch for unattended runs, and Preflight, the check before any run.
    // While it is on, no question, notice, popup or file panel waits for a person.
    // On when any source is: batch mode, a test run (armed and disarmed by the run's one hook, TestRunBoundary), a named session
    // (Begin("mcp"), the menu TileStories/Automation/Unattended) or the environment variable TILESTORIES_UNATTENDED=1. The test run
    // and the session live in SessionState: they survive a domain reload and end with the Editor. Under it EditorDecision answers each
    // question's safe default and logs it, EditorNotice and EditorPopup open nothing, EditorFilePicker picks nothing
    // (_5.1 "Dialogs and unattended runs"). Preflight() is the one check before a test run, Play or a build.
    [InitializeOnLoad]
    public static class EditorAutomation
    {
        public const string EnvironmentVariable = "TILESTORIES_UNATTENDED";
        public const string MenuPath = "TileStories/Automation/Unattended";
        internal const string BegunByKey = "TileStories.Automation.BegunBy";
        internal const string TestRunStartKey = "TileStories.Automation.TestRunStart";
        private const string StartCheckedKey = "TileStories.Automation.StartChecked";

        static EditorAutomation()
        {
            // - once per Editor session (not per domain reload), after the startup scene is open
            if (Application.isBatchMode || SessionState.GetBool(StartCheckedKey, false)) return;
            SessionState.SetBool(StartCheckedKey, true);
            EditorApplication.delayCall += WarnIfStartedOnUntitled;
        }

        // True while nobody is there to answer
        public static bool Unattended => IsUnattended(Application.isBatchMode, TestRunArmed, BegunBy, EnvironmentValue);

        // Pure: the switch from its four sources
        internal static bool IsUnattended(bool batchMode, bool testRunArmed, string begunBy, string environmentValue) =>
            batchMode || testRunArmed || !string.IsNullOrEmpty(begunBy) || environmentValue == "1";

        // Who began the named session ("mcp", "menu"), or "" when none
        public static string BegunBy => SessionState.GetString(BegunByKey, "");
        public static bool TestRunArmed => TestRunStartedUtc.HasValue;

        // When the run hook armed the current test run, or null
        internal static DateTime? TestRunStartedUtc =>
            long.TryParse(SessionState.GetString(TestRunStartKey, ""), out long ticks) ? new DateTime(ticks, DateTimeKind.Utc) : (DateTime?)null;

        private static string EnvironmentValue => Environment.GetEnvironmentVariable(EnvironmentVariable);

        // The sources on now, named for a log line or the chip
        public static IReadOnlyList<string> ActiveSources
        {
            get
            {
                var sources = new List<string>();
                if (Application.isBatchMode) sources.Add("batch mode");
                if (TestRunArmed) sources.Add("a test run");
                if (BegunBy != "") sources.Add("session: " + BegunBy);
                if (EnvironmentValue == "1") sources.Add(EnvironmentVariable + "=1");
                return sources;
            }
        }

        // The sources a person should be told about in the POI Editor: the session, the variable, batch mode (a test run alone never)
        internal static bool ShowsChip => Application.isBatchMode || BegunBy != "" || EnvironmentValue == "1";

        // Start a named unattended session (an MCP-driven agent's first call: Begin("mcp"))
        public static void Begin(string by)
        {
            Debug.Assert(!string.IsNullOrWhiteSpace(by), "[EditorAutomation] Begin needs a name (\"mcp\")");
            SessionState.SetString(BegunByKey, by);
            Debug.Log("[EditorAutomation] unattended on (" + by + "): questions answer Cancel");
        }

        // End the named session; the other sources stay as they are
        public static void End()
        {
            if (BegunBy == "") return;
            Debug.Log("[EditorAutomation] unattended off (" + BegunBy + ")");
            SessionState.EraseString(BegunByKey);
        }

        // The run hook's two calls (TestRunBoundary): before the run enters Play Mode, after it leaves
        internal static void ArmTestRun() => SessionState.SetString(TestRunStartKey, DateTime.UtcNow.Ticks.ToString());
        internal static void DisarmTestRun() => SessionState.EraseString(TestRunStartKey);

        [MenuItem(MenuPath)]
        private static void ToggleFromMenu()
        {
            if (BegunBy != "") End();
            else Begin("menu");
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleFromMenuValidate()
        {
            Menu.SetChecked(MenuPath, BegunBy != "");
            return true;
        }

        // ---------- Preflight ----------

        // Make the Editor ready for a test run, Play or a build, or say why not, in one line (also logged). Opens the wall's saved
        // scene when the active one is a clean Untitled scene or a test run's leftover; refuses a compile, a running test run, unsaved
        // changes (naming the scene: it never saves or discards them) and a rig holding stand-in markers (it never clears them);
        // deletes leftover Assets/InitTestScene*.unity and closes every EditorPopup.
        public static string Preflight()
        {
            var done = new List<string>();
            string refusal = null;
            for (int pass = 0; pass < 2 && refusal == null; pass++)
            {
                var state = CurrentState();
                if (PreflightRule.IsStaleTestRun(state))
                {
                    DisarmTestRun();
                    done.Add("cleared a stale test-run flag");
                    state = CurrentState();
                }
                var step = PreflightRule.Next(state, out string reason);
                if (step == PreflightStep.Ready) break;
                if (step == PreflightStep.Refuse || pass == 1) { refusal = reason; break; }
                EditorSceneManager.OpenScene(state.WallScenePath, OpenSceneMode.Single);
                done.Add("opened " + state.WallScenePath);
            }

            string line;
            if (refusal != null)
                line = "[Preflight] refused: " + refusal;
            else
            {
                int deleted = DeleteLeftoverInitTestScenes();
                if (deleted > 0) done.Add("deleted " + deleted + " leftover InitTestScene file(s)");
                int popups = Resources.FindObjectsOfTypeAll<EditorPopup>().Length;
                EditorPopup.CloseAll();
                if (popups > 0) done.Add("closed " + popups + " popup(s)");
                line = "[Preflight] ready" + (done.Count > 0 ? ": " + string.Join(", ", done) : "");
            }
            if (refusal != null) Debug.LogWarning(line);
            else Debug.Log(line);
            return line;
        }

        // The Editor's state as the rule reads it
        private static PreflightState CurrentState()
        {
            Scene active = SceneManager.GetActiveScene();
            return new PreflightState
            {
                ActiveScenePath = active.path,
                ActiveSceneDirty = active.isDirty,
                RigMarkers = POIEditorToolWindow.GetRigChildCountStatic(),
                Compiling = EditorApplication.isCompiling,
                TestRunStartedUtc = TestRunStartedUtc,
                NowUtc = DateTime.UtcNow,
                WallScenePath = EditorPaths.DefaultWallScene,
                WallSceneExists = File.Exists(EditorPaths.DefaultWallScene),
            };
        }

        // Delete the Test Framework's leftover scenes of an aborted run (never the active one)
        private static int DeleteLeftoverInitTestScenes()
        {
            int deleted = 0;
            string active = SceneManager.GetActiveScene().path;
            foreach (string file in Directory.GetFiles("Assets", "InitTestScene*.unity"))
            {
                string path = file.Replace('\\', '/');
                if (path != active && AssetDatabase.DeleteAsset(path)) deleted++;
            }
            return deleted;
        }

        // One warning when the Editor starts on an Untitled scene: an MCP test run waits, unstarted, on one
        private static void WarnIfStartedOnUntitled()
        {
            if (string.IsNullOrEmpty(SceneManager.GetActiveScene().path))
                Debug.LogWarning("[EditorAutomation] The Editor opened on an Untitled scene: a test run waits on it. Call EditorAutomation.Preflight() first (it opens "
                    + EditorPaths.DefaultWallScene + ").");
        }
    }
}
