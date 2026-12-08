using UnityEditor;

namespace TileStories.Editor
{
    // The outline's folds (0.6): Open to level, node folds, One section open.
    //   - Depths: 1 every node (sub-nodes too), 2 a node's parts, 3 a part's inner foldouts. Closed (0) is the default.
    //   - A fold the developer opened or closed keeps it (SessionState) until a level pick forgets the tab's folds.
    public static class OutlineFolds
    {
        public const string ProbePrefix = "node:";
        public const int NodeDepth = 1, PartDepth = 2, InnerDepth = 3;
        private const string LevelKey = "TileStories.Outline.Level", NodePrefix = "TileStories.Outline.Node.", OneOpenKey = "TileStories.Outline.OneOpen";

        public static int Level
        {
            get => SessionState.GetInt(LevelKey, 0);
            set
            {
                if (value <= 0) SessionState.EraseInt(LevelKey);
                else SessionState.SetInt(LevelKey, value);
            }
        }

        public static bool OneOpen
        {
            get => EditorPrefs.GetBool(OneOpenKey, false);
            set
            {
                if (value) EditorPrefs.SetBool(OneOpenKey, true);
                else EditorPrefs.DeleteKey(OneOpenKey);
            }
        }

        public static bool ByLevel(int depth) => depth <= Level;

        public static bool IsNodeOpen(string nodeId)
        {
            int state = SessionState.GetInt(NodePrefix + nodeId, -1);
            return state < 0 ? ByLevel(NodeDepth) : state == 1;
        }

        public static void SetNodeOpen(string nodeId, bool open) => SessionState.SetInt(NodePrefix + nodeId, open ? 1 : 0);

        public static void ForgetNode(string nodeId) => SessionState.EraseInt(NodePrefix + nodeId);

        // A node's kept fold: true open, false closed, null none kept (it follows the level)
        public static bool? KeptFold(string nodeId)
        {
            int state = SessionState.GetInt(NodePrefix + nodeId, -1);
            return state < 0 ? null : state == 1;
        }

        public static void OpenToLevel(EditorIndex.Tab tab, int level)
        {
            Level = level;
            foreach (var node in tab.Nodes) Forget(node);
        }

        private static void Forget(EditorIndex.Node node)
        {
            ForgetNode(node.Id);
            foreach (var part in node.Parts) EditorPartContext.Forget(part.Id);
            if (!string.IsNullOrEmpty(node.ListItems)) EditorPartContext.Forget(node.ListItems);
            foreach (var sub in node.Nodes) Forget(sub);
        }
    }
}
