// The Chip row: one scrolling line (the kit's TsScroll) whose chips fade by alpha at its edges (TsScroll.MaskFade, FadeEdgeRule; MD-170: on glass
// content fades, no painted piece), or wrapped.
// Reveal(chip, glide): the line brings the chip into view (a glide, or at once), again as it lays out (words change a chip's width).
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsChipRow : VisualElement
    {
        public const string Block = "ts-chiprow";
        private readonly TsScroll _scroll = new(ScrollViewMode.Horizontal) { name = "scroll" };
        private readonly VisualElement _wrap = new() { name = "wrap" };
        // redundant (W4): the old painted fade's element, kept empty and hidden for the tests that name it (ComponentKitViewTests, GlassSeenSceneTests)
        private readonly VisualElement _fade = new() { name = "fade", pickingMode = PickingMode.Ignore };

        public TsChipRow() : this(false) { }

        public TsChipRow(bool wrap)
        {
            AddToClassList(Block);
            _scroll.AddToClassList(Block + "__scroll");
            _scroll.horizontalScroller.valueChanged += _ => Fit();
            _wrap.AddToClassList(Block + "__wrap");
            _fade.AddToClassList(Block + "__fade");
            hierarchy.Add(_scroll);
            hierarchy.Add(_wrap);
            hierarchy.Add(_fade);
            Wrap = wrap;
            Mask();
            RegisterCallback<GeometryChangedEvent>(_ => Fit());
            _scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => Fit());
        }

        public override VisualElement contentContainer => Wrap ? _wrap : _scroll.contentContainer;
        public ScrollView Scroll => _scroll;

        [UxmlAttribute] public bool Wrap { get => ClassListContains(Block + "--wrap"); set => EnableInClassList(Block + "--wrap", value); }

        [UxmlAttribute] public bool FadeOff { get => ClassListContains(Block + "--fade-off"); set { EnableInClassList(Block + "--fade-off", value); Mask(); } }

        private void Mask() => _scroll.MaskFade(_scroll.contentContainer, FadeOff ? TsScroll.Mask.Off : TsScroll.Mask.Edges);

        private VisualElement _reveal;

        public void Reveal(VisualElement chip, bool glide = true)
        {
            if (chip == null || Wrap) return;
            _reveal = chip;
            _glide = glide;
            if (glide) TsScroll.RevealAcross(_scroll, chip);
            else TsScroll.ShowAcross(_scroll, chip);
            foreach (var part in new[] { _scroll.contentContainer, _scroll.contentViewport, chip })
            {
                part.UnregisterCallback<GeometryChangedEvent>(RevealLaidOut);
                part.RegisterCallback<GeometryChangedEvent>(RevealLaidOut);
            }
        }

        private bool _glide;

        private void RevealLaidOut(GeometryChangedEvent e) => Bring();

        private void Bring()
        {
            if (_reveal == null || !_scroll.contentContainer.Contains(_reveal)) return;
            if (_scroll.contentViewport.layout.width <= 0f || _reveal.layout.width <= 0f) return;
            if (_glide) TsScroll.RevealAcross(_scroll, _reveal);
            else TsScroll.ShowAcross(_scroll, _reveal);
        }

        public bool Over => ClassListContains(Block + "--over");
        public bool AtEnd => ClassListContains(Block + "--end");

        private void Fit()
        {
            if (panel == null || Wrap) return;
            float content = _scroll.contentContainer.layout.width, view = _scroll.contentViewport.layout.width;
            if (float.IsNaN(content) || float.IsNaN(view) || view <= 0f) return;
            bool over = content > view + 1f;
            EnableInClassList(Block + "--over", over);
            EnableInClassList(Block + "--end", over && _scroll.scrollOffset.x + view >= content - 1f);
        }
    }
}
