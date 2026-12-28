// App 1.2.7 Gestures: the ▶ that opens the Gestures page.
// The page tries each form of the gesture part by hand (ComponentGalleryGestures); the thresholds are the part's own, read only.
using UnityEditor;
using TileStories.DevTools;

namespace TileStories.Editor
{
    public static class GestureRows
    {
        public const string Node = "app.design-system.motion", Part = "ap:gestures", PageRow = "app.design-system.gestures.page";
        public const string OpenWords = "\u25b6 Open the Gestures page";

        internal static System.Action<ComponentGalleryHarness.Page> OpenForTest;

        [EditorRow(PageRow)]
        private static void DrawPage(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!EditorRowDrawers.Press(row, OpenWords)) return;
            if (OpenForTest != null)
            {
                OpenForTest(ComponentGalleryHarness.Page.Gestures);
                return;
            }
            EditorApplication.delayCall += () => SurfaceRows.Open(ComponentGalleryHarness.Page.Gestures);
        }
    }
}
