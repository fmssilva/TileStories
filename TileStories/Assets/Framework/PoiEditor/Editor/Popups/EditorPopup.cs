using System;
using UnityEditor;
using UnityEngine;

namespace TileStories.Editor
{
    // The POI Editor's one non-blocking popup window and the content kinds it shows.
    // Help, notes, pickers, label styles and notices all drag, close and behave the same way (_5.1 "Popups: the two kinds").
    internal abstract class EditorPopupContent
    {
        public abstract string Kind { get; }
        public abstract string Title { get; }
        public virtual Vector2 InitialSize => new Vector2(320f, 180f);

        public virtual bool IsAlive => true;

        public abstract bool Draw();

        public virtual void OnClosed() { }
    }

    internal sealed class EditorPopup : EditorWindow
    {
        private const float AnchorGap = 4f;

        [NonSerialized] private EditorPopupContent _content;

        internal static bool ShowWhileUnattended;

        internal static bool CanOpen => !EditorAutomation.Unattended || ShowWhileUnattended;

        internal EditorPopupContent Content => _content;

        internal static EditorPopup ShowAt(EditorPopupContent content, Rect anchorGuiRect)
        {
            return Show(content, GUIUtility.GUIToScreenRect(anchorGuiRect));
        }

        internal static EditorPopup Show(EditorPopupContent content, Rect? anchorScreenRect = null)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            if (!CanOpen) return null;

            EditorPopup window = FindOpen(content.Kind);
            bool reused = window != null;
            if (!reused)
                window = CreateInstance<EditorPopup>();

            if (reused && !ReferenceEquals(window._content, content))
                window._content.OnClosed();
            window._content = content;
            window.titleContent = new GUIContent(content.Title);
            window.minSize = new Vector2(200f, 80f);

            if (!reused)
            {
                UnityBehind.ShowUtility(window);
                window.position = InitialPosition(content.InitialSize, anchorScreenRect);
            }
            UnityBehind.Focus(window);
            window.Repaint();
            return window;
        }

        internal static EditorPopup FindOpen(string kind)
        {
            foreach (var window in Resources.FindObjectsOfTypeAll<EditorPopup>())
                if (window != null && window._content != null && window._content.Kind == kind)
                    return window;
            return null;
        }

        internal static void CloseAll()
        {
            foreach (var window in Resources.FindObjectsOfTypeAll<EditorPopup>())
                if (window != null)
                    window.Close();
        }

        private static Rect InitialPosition(Vector2 size, Rect? anchor)
        {
            if (anchor.HasValue)
                return new Rect(anchor.Value.x, anchor.Value.yMax + AnchorGap, size.x, size.y);

            Rect main = EditorGUIUtility.GetMainWindowPosition();
            return new Rect(main.center.x - size.x * 0.5f, main.center.y - size.y * 0.5f, size.x, size.y);
        }

        private void OnGUI()
        {
            if (_content == null || !_content.IsAlive)
            {
                Close();
                return;
            }

            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                Event.current.Use();
                Close();
                return;
            }

            if (!_content.Draw())
                Close();
        }

        private void OnInspectorUpdate() => Repaint();

        private void OnDestroy()
        {
            var content = _content;
            _content = null;
            content?.OnClosed();
        }
    }
}
