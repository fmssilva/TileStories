using System.IO;
using UnityEditor;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor
{
    // The theme asset's Inspector (_3.3 R12.1): the framework default, read only, then whether the generated stylesheet still matches it
    // and the one button that rewrites it (ThemeUssGenerator). The values come only from the Lab (TileStories > Theme > Import the Lab's
    // theme); an author's change is a cell in the app's app/design.json (POI Editor, App > 1.1 / 1.2), never an edit of this asset.
    [CustomEditor(typeof(ThemeAsset))]
    public sealed class ThemeAssetEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox("The framework default, imported from the Lab (TileStories > Theme > Import the Lab's theme). " +
                "Change a look in the POI Editor (App > 1.1 Profiles, 1.2 Styles): it is saved in the app's design.json.", MessageType.Info);
            using (new EditorGUI.DisabledScope(true)) DrawDefaultInspector();
            var theme = (ThemeAsset)target;
            string path = ThemeUssGenerator.PathFor(theme);
            EditorGUILayout.Space();
            bool upToDate = IsUpToDate(theme, path);
            EditorGUILayout.HelpBox(upToDate
                    ? path + " matches these values."
                    : path + " does not match these values yet: screens still draw the old ones. Press Regenerate USS.",
                upToDate ? MessageType.Info : MessageType.Warning);
            if (GUILayout.Button(new GUIContent("Regenerate USS", "Write " + path + " from this asset (every UI Toolkit screen reads it)")))
                ThemeUssGenerator.Write(theme);
        }

        private static bool IsUpToDate(ThemeAsset theme, string path)
        {
            if (!File.Exists(path)) return false;
            try { return File.ReadAllText(path).Replace("\r\n", "\n") == ThemeUssGenerator.Generate(theme, AssetDatabase.GetAssetPath(theme)); }
            catch (System.ArgumentException) { return false; }
        }
    }
}
