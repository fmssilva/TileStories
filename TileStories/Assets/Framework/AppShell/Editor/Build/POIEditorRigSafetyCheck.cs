using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TileStories.Editor
{
    // Intercepts Play Mode entry and scene saving when POIEditorRig still
    // has child objects. For Play Mode, delegates to
    // POIEditorToolWindow.PromptBeforePlayOrBuild which shows an interactive
    // dialog that can save positions, clear the rig, and either proceed or cancel.
    // For scene saving, logs a non-blocking warning (the developer may be
    // mid-placement and should not be blocked from saving).
    // Build-time checks live in POIEditorRigBuildCheck.
    [InitializeOnLoad]
    public static class POIEditorRigSafetyCheck
    {
        static POIEditorRigSafetyCheck()
        {
            EditorSceneManager.sceneSaving += OnSceneSaving;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnSceneSaving(Scene scene, string path)
        {
            var rig = GameObject.Find("POIEditorRig");
            if (rig != null && rig.transform.childCount > 0)
            {
                Debug.LogWarning(
                    $"[POIEditorRigSafetyCheck] POIEditorRig still has " +
                    $"{rig.transform.childCount} object(s) while saving the scene. " +
                    "Clear the rig after capturing positions to JSON.");
            }
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode)
                return;

            // Delegate to the tool window's dialog. If the user cancels (or an unattended run answers Cancel),
            // abort the Play Mode transition.
            int count = POIEditorToolWindow.GetRigChildCountStatic();
            if (!POIEditorToolWindow.PromptBeforePlayOrBuild(isBuild: false))
            {
                EditorApplication.isPlaying = false;
                if (EditorAutomation.Unattended)
                    Debug.LogError(BuildGateRule.PlayStopped(count));
            }
        }
    }
}
