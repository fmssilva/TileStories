using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Wall
{
    // A UI Toolkit element as a wall panel's content (WP-69): laid out at its design size in the panel's World Space document.
    // The element keeps its own layout at the design size (px) and is scaled as a whole by the panel; Resize changes that size (the
    // document follows at once, the panel keeps its side, D4); Body (design px) is where the panel's line ends, the whole element when
    // unset. Show hides the document's root (the anchor and the screen's guide stay the panel's).
    public sealed class UiDocumentContent : IWallPanelContent
    {
        private WallPanelView _panel;
        private Rect? _body;

        public UiDocumentContent(VisualElement element, Vector2 designSize)
        {
            Element = element ?? throw new ArgumentNullException(nameof(element));
            DesignSize = designSize;
        }

        public VisualElement Element { get; }
        public Vector2 DesignSize { get; private set; }
        public Rect Body => _body ?? new Rect(Vector2.zero, DesignSize);

        // A new design size (px), and the body inside it (null: the whole element)
        public void Resize(Vector2 designSize, Rect? body = null)
        {
            DesignSize = designSize;
            _body = body;
            Fit();
        }

        // Only the body the line runs to (design px; null: the whole element)
        public void SetBody(Rect? body) => _body = body;

        public void Mount(WallPanelView panel)
        {
            _panel = panel;
            var root = panel.Document.rootVisualElement;
            if (Element.parent != root) root.Add(Element);
            Fit();
        }

        public void Unmount()
        {
            Element.RemoveFromHierarchy();
            _panel = null;
        }

        public void Show(bool shown)
        {
            if (_panel == null) return;
            _panel.Document.rootVisualElement.style.visibility = shown ? Visibility.Visible : Visibility.Hidden;
        }

        private void Fit()
        {
            Element.style.width = DesignSize.x;
            Element.style.height = DesignSize.y;
            if (_panel != null) _panel.Document.worldSpaceSize = DesignSize;
        }
    }
}
