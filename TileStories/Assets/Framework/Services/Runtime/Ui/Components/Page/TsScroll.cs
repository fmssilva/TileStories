using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The page scroller: vertical (or a sideways strip), no bars, its content at least the page's height; it fades what it cuts.
    // The App tab's page scroller (U-CL K4): a ScrollView with its bars hidden (a finger scrolls it). FillPage: the content is
    // at least as tall as the view, so its words can sit centred while they fit and scroll when they do not (off on a panel as tall as
    // its content: the floor would only ever grow it). Centre: the content sits in the middle of the view (Page.uss).
    // Mask fade (U-CL A5, MEDIA-42; FadeEdgeRule Mask: over glass or the camera, where a painted band would show): the items of one
    // container fade where the view cuts them. Cut (MaskCut): an item the view's end cuts fades over its own length (a grid row under a
    // dock's foot); Edges (MaskEdges): along the scroll axis each item fades at the edges that hide more content, over the theme's
    // --ts-fade-strip (a sideways strip). The kit writes the alphas and gives each item its own back when it leaves.
    [UxmlElement]
    public partial class TsScroll : ScrollView
    {
        public const string Block = "ts-scroll";
        public const string CentreClass = Block + "--centre";
        public const string FadeStripToken = "--ts-fade-strip";
        public enum Mask { Off, Cut, Edges }

        private bool _fill;
        private Mask _mask;
        private VisualElement _items;
        private readonly HashSet<VisualElement> _faded = new();

        public TsScroll() : this(ScrollViewMode.Vertical) { }

        public TsScroll(ScrollViewMode mode) : base(mode)
        {
            AddToClassList(Block);
            verticalScrollerVisibility = ScrollerVisibility.Hidden;
            horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            contentViewport.RegisterCallback<GeometryChangedEvent>(e => { Floor(e.newRect.height); Fade(); });
            contentContainer.RegisterCallback<GeometryChangedEvent>(_ => Fade());
            verticalScroller.valueChanged += _ => Fade();
            horizontalScroller.valueChanged += _ => Fade();
        }

        [UxmlAttribute] public bool FillPage { get => _fill; set { _fill = value; Floor(contentViewport.layout.height); } }

        [UxmlAttribute] public bool Centre { get => ClassListContains(CentreClass); set => EnableInClassList(CentreClass, value); }

        // Fade `items`' children where the view cuts them (`mask` Off gives every item its own alpha back)
        public void MaskFade(VisualElement items, Mask mask)
        {
            if (_items != null && _items != items) _items.UnregisterCallback<GeometryChangedEvent>(Refade);
            _items = mask == Mask.Off ? null : items;
            _mask = mask;
            if (_items != null) _items.RegisterCallback<GeometryChangedEvent>(Refade);
            Fade();
        }

        public Mask MaskMode => _mask;

        private void Refade(GeometryChangedEvent e) => Fade();

        // Each item's alpha now (an item no longer in the container, or every item when the fade is off, gets its own back)
        public void Fade()
        {
            var kids = new List<VisualElement>();
            if (_items != null) kids.AddRange(_items.Children());
            foreach (var gone in new List<VisualElement>(_faded))
                if (!kids.Contains(gone)) Clear(gone);
            if (_items == null || _mask == Mask.Off) return;
            bool across = mode == ScrollViewMode.Horizontal;
            var view = contentViewport.worldBound;
            float length = across ? view.width : view.height;
            if (float.IsNaN(length) || length <= 0f) return;
            var edges = FadeEdges.End;
            float strip = 0f;
            if (_mask == Mask.Edges)
            {
                float content = across ? contentContainer.layout.width : contentContainer.layout.height;
                edges = FadeEdgeRule.Edges(across ? scrollOffset.x : scrollOffset.y, length, content);
                strip = FadeEdgeRule.Width(0f, KitTheme.Number(FadeStripToken));
            }
            foreach (var kid in kids)
            {
                var at = kid.worldBound;
                float start = across ? at.xMin - view.xMin : at.yMin - view.yMin, own = across ? at.width : at.height;
                if (float.IsNaN(own) || own <= 0f) continue;
                kid.style.opacity = FadeEdgeRule.AlphaAt(start, length, edges, _mask == Mask.Cut ? own : strip);
                if (_faded.Add(kid)) kid.RegisterCallback<DetachFromPanelEvent>(Left);
            }
        }

        private void Left(DetachFromPanelEvent e)
        {
            if (e.target is VisualElement kid) Clear(kid);
        }

        private void Clear(VisualElement kid)
        {
            kid.style.opacity = StyleKeyword.Null;
            kid.UnregisterCallback<DetachFromPanelEvent>(Left);
            _faded.Remove(kid);
        }

        private void Floor(float height)
        {
            if (!_fill) contentContainer.style.minHeight = StyleKeyword.Null;
            else if (!float.IsNaN(height)) contentContainer.style.minHeight = height;
        }
    }
}
