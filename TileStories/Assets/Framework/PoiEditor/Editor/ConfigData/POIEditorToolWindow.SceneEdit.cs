// The Scene view's handles write through the window's one-step edit path
// U-WC2-6: a Scene drag or click (WorldSpotScene) is one history step with the unsaved flag, the rig refresh and the live Play push (ApplyPopupEdit); no open window = the edit alone; SceneOwner and SceneDocuments give the Scene part the window and its records (found again after an Undo).
using System;

namespace TileStories.Editor
{
    public partial class POIEditorToolWindow
    {
        internal static bool EditFromScene(Action edit)
        {
            var window = FindOpenEditorWithConfig();
            if (window == null)
            {
                edit?.Invoke();
                return false;
            }
            window.ApplyPopupEdit(edit);
            return true;
        }

        internal static UnityEngine.Object SceneOwner() => FindOpenEditorWithConfig();

        internal static WallDocumentSet SceneDocuments() => FindOpenEditorWithConfig()?.Documents;
    }
}
