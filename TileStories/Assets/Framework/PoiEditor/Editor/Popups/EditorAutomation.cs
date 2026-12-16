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
            if (Application.isBatchMode || SessionState.GetBool(StartCheckedKey, false)) return;
            SessionState.SetBool(StartCheckedKey, true);
            EditorApplication.delayCall += WarnIfStartedOnUntitled;
        }

        public static bool Unattended => IsUnattended(Application.isBatchMode, TestRunArmed, BegunBy, EnvironmentValue);

        internal static bool IsUnattended(bool batchMode, bool testRunArmed, string begunBy, string environmentValue) =>
            batchMode || testRunArmed || !string.IsNullOrEmpty(begunBy) || environmentValue == "1";

        public static string BegunBy => SessionState.GetString(BegunByKey, "");
        public static bool TestRunArmed => TestRunStartedUtc.HasValue;

        internal static DateTime? TestRunStartedUtc =>
            long.TryParse(SessionState.GetString(TestRunStartKey, ""), out long ticks) ? new DateTime(ticks, DateTimeKind.Utc) : (DateTime?)null;

        private static string EnvironmentValue => Environment.GetEnvironmentVariable(EnvironmentVariable);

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

        internal static bool ShowsChip => Application.isBatchMode || BegunBy != "" || EnvironmentValue == "1";

        public static void Begin(string by)
        {
            Debug.Assert(!string.IsNullOrWhiteSpace(by), "[EditorAutomation] Begin needs a name (\"mcp\")");
            SessionState.SetString(BegunByKey, by);
            Debug.Log("[EditorAutomation] unattended on (" + by + "): questions answer Cancel");
        }

        public static void End()
        {
            if (BegunBy == "") return;
            Debug.Log("[EditorAutomation] unattended off (" + BegunBy + ")");
            SessionState.EraseString(BegunByKey);
        }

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

        // EXTERNAL: PlayModeView.enterPlayModeBehavior is internal; a Play Focused Game view raises Unity whenever a test enters Play Mode.
        static bool KeepGameViewUnfocused()
        {
            var view = typeof(EditorWindow).Assembly.GetType("UnityEditor.PlayModeView");
            var behaviour = view?.GetProperty("enterPlayModeBehavior", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            if (behaviour == null) return false;
            var unfocused = System.Enum.Parse(behaviour.PropertyType, "PlayUnfocused");
            bool changed = false;
            foreach (var window in Resources.FindObjectsOfTypeAll(view))
            {
                if (Equals(behaviour.GetValue(window), unfocused)) continue;
                behaviour.SetValue(window, unfocused);
                changed = true;
            }
            return changed;
        }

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
                if (KeepGameViewUnfocused()) done.Add("set the Game view to Play Unfocused");
                line = "[Preflight] ready" + (done.Count > 0 ? ": " + string.Join(", ", done) : "");
            }
            if (refusal != null) Debug.LogWarning(line);
            else Debug.Log(line);
            return line;
        }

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

        private static void WarnIfStartedOnUntitled()
        {
            if (string.IsNullOrEmpty(SceneManager.GetActiveScene().path))
                Debug.LogWarning("[EditorAutomation] The Editor opened on an Untitled scene: a test run waits on it. Call EditorAutomation.Preflight() first (it opens "
                    + EditorPaths.DefaultWallScene + ").");
        }
    }
}
