using UnityEditor;
using TileStories.AppShell;

namespace TileStories.Editor
{
    // Composes the visitor's store and the study's session when the Editor loads its scripts.
    // The POI Editor reads and clears visitor state outside Play Mode (Detail Card > Test), so the store must exist before the app
    // boots; a domain reload drops it and this composes it again.
    internal static class AppStateEditorBoot
    {
        [InitializeOnLoadMethod]
        private static void Compose()
        {
            AppSaveSlices.ComposeStore();
            AppStudy.Compose();
            AppProfileHost.Compose();
            AppWordsHost.Compose();
        }
    }
}
