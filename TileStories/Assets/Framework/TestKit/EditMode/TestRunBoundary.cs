using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.TestTools;

// Marks both ends of every test run: unattended switch, Play Unfocused views, recorder, logs.
// The Test Framework runs one [assembly:] PrebuildSetup / PostBuildCleanup per assembly for every run, EditMode too.
[assembly: PrebuildSetup(typeof(TileStories.Editor.Tests.TestRunBoundary))]
[assembly: PostBuildCleanup(typeof(TileStories.Editor.Tests.TestRunBoundary))]

namespace TileStories.Editor.Tests
{
    public sealed class TestRunBoundary : IPrebuildSetup, IPostBuildCleanup
    {
        public const string StartLine = "[TestRun] started", EndLine = "[TestRun] ended";

        public void Setup()
        {
            EditorAutomation.ArmTestRun();
            UnityBehind.PlayModeViewsUnfocused();
            TestRunRecorderHooks.MarkRunStart();
            Debug.Log(Line(StartLine, InternalEditorUtility.isApplicationActive));
        }

        public void Cleanup()
        {
            int fonts = DiscardDynamicFontChanges();
            TestRunRecorderHooks.MarkRunEnd();
            EditorAutomation.DisarmTestRun();
            Debug.Log(Line(EndLine, InternalEditorUtility.isApplicationActive) + (fonts > 0 ? ", " + fonts + " dynamic font asset(s) left as on disk" : ""));
        }

        public static int DiscardDynamicFontChanges()
        {
            int discarded = 0;
            foreach (var font in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (font == null || font.atlasPopulationMode != AtlasPopulationMode.Dynamic || !AssetDatabase.Contains(font)) continue;
                string path = AssetDatabase.GetAssetPath(font);
                var parts = AssetDatabase.LoadAllAssetsAtPath(path);
                if (!parts.Any(EditorUtility.IsDirty)) continue;
                foreach (var part in parts)
                    if (!(part is GameObject) && !(part is Component)) Resources.UnloadAsset(part);
                discarded++;
            }
            return discarded;
        }

        public static string Line(string boundary, bool unityActive) => boundary + " (Unity " + (unityActive ? "in front" : "behind") + ")";
    }
}
