using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.LookKit;

namespace TileStories.Services
{
    // The Chip row: one scrolling line fading at its far edge, or wrapped.
    // The Chip row (the Lab's components/chips.js "chipRow"): its chips in a horizontal ScrollView, or wrapped (F7: questions read whole).
    // Only a row that overflows fades at its far edge into its ground (--ts-chiprow-fade, the screen's by default: a host on another
    // ground sets its own), with room at its end so the last chip scrolls clear; scrolled to its end, the fade goes (call 25 G14-G15;
    // Edge fade: On / Off). The fade is LookKit's FadePainter across.
    [UxmlElement]
    public partial class TsChipRow : VisualElement
    {
        public const string Block = "ts-chiprow";
        private static readonly CustomStyleProperty<Color> FadeColour = new("--ts-chiprow-fade");

        private readonly ScrollView _scroll = new(ScrollViewMode.Horizontal) { name = "scroll" };
        private readonly VisualElement _wrap = new() { name = "wrap" };
        private readonly VisualElement _fade = new() { name = "fade", pickingMode = PickingMode.Ignore };
        private readonly FadePainter _painter = new(new FadeOptions(null, true));
        private Color _colour;

        public TsChipRow() : this(false) { }

        public TsChipRow(bool wrap)
        {
            AddToClassList(Block);
            _scroll.AddToClassList(Block + "__scroll");
            _scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            _scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            _scroll.horizontalScroller.valueChanged += _ => Fit();
            _wrap.AddToClassList(Block + "__wrap");
            _fade.AddToClassList(Block + "__fade");
            _fade.AddManipulator(_painter);
            hierarchy.Add(_scroll);
            hierarchy.Add(_wrap);
            hierarchy.Add(_fade);
            Wrap = wrap;
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _colour = e.customStyle.TryGetValue(FadeColour, out var c) ? c : default;
                Paint();
            });
            RegisterCallback<GeometryChangedEvent>(_ => Fit());
            _scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            _fade.RegisterCallback<GeometryChangedEvent>(_ => Paint());
        }

        public override VisualElement contentContainer => Wrap ? _wrap : _scroll.contentContainer;
        public ScrollView Scroll => _scroll;

        // Wrapped rows (F7) instead of one scrolling line; set before adding chips
        [UxmlAttribute] public bool Wrap { get => ClassListContains(Block + "--wrap"); set => EnableInClassList(Block + "--wrap", value); }

        // No edge fade (Edge fade: Off)
        [UxmlAttribute] public bool FadeOff { get => ClassListContains(Block + "--fade-off"); set => EnableInClassList(Block + "--fade-off", value); }

        // Whether the line overflows (it fades) and whether it is scrolled to its end (the fade goes)
        public bool Over => ClassListContains(Block + "--over");
        public bool AtEnd => ClassListContains(Block + "--end");

        // Measure the line: over when its chips are wider than the row; at its end when scrolled there (on the panel only)
        private void Fit()
        {
            if (panel == null || Wrap) return;
            float content = _scroll.contentContainer.layout.width, view = _scroll.contentViewport.layout.width;
            if (float.IsNaN(content) || float.IsNaN(view) || view <= 0f) return;
            bool over = content > view + 1f;
            EnableInClassList(Block + "--over", over);
            EnableInClassList(Block + "--end", over && _scroll.scrollOffset.x + view >= content - 1f);
        }

        // The fade: clear at its start, the ground at the row's far edge
        private void Paint()
        {
            float w = _fade.layout.width;
            if (float.IsNaN(w) || w <= 0f) return;
            var clear = _colour;
            clear.a = 0f;
            _painter.Options = new FadeOptions(new List<FadeStop> { new(0f, clear), new(w, _colour) }, true);
        }
    }
}
