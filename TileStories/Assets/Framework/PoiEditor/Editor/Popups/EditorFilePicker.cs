using System;
using UnityEditor;
using UnityEngine;

namespace TileStories.Editor
{
    // The one caller of the OS file and folder panels.
    // They are modal (they wait for a person); NoRawModalTests holds that nothing else calls them.
    // Unattended: nothing is picked (null) and one line is logged, so the caller leaves its field as it was.
    internal static class EditorFilePicker
    {
        // Pick a folder, or null
        public static string PickFolder(string title, string startFolder) =>
            Pick(title, () => EditorUtility.OpenFolderPanel(title, startFolder, ""));

        // Pick a file with this extension, or null
        public static string PickFile(string title, string startFolder, string extension) =>
            Pick(title, () => EditorUtility.OpenFilePanel(title, startFolder, extension));

        private static string Pick(string title, Func<string> panel)
        {
            if (EditorAutomation.Unattended)
            {
                Debug.Log("[EditorFilePicker] unattended: \"" + title + "\" -> nothing picked");
                return null;
            }
            string picked = panel();
            return string.IsNullOrWhiteSpace(picked) ? null : picked;
        }
    }
}
