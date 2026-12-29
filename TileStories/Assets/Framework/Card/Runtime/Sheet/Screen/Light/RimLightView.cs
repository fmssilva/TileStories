// The card's reading light: which framed block is read now, lit by the kit's TsReadingLight.
// LitBlockRule picks the shown framed block nearest 45 % down the view; TsReadingLight lights its rim band in its family's sweep colour,
// behind the heading and content, fading between blocks. Plain C#, owned by BlockStackView.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class RimLightView
    {
        public const string LayerClass = TsReadingLight.Block;

        private readonly BlockStackView _stack;
        private readonly TsReadingLight _reading;
        private readonly List<LitBlockRule.Block> _blocks = new();
        private readonly List<VisualElement> _candidates = new();

        public RimLightView(BlockStackView stack, TsLight light)
        {
            _stack = stack;
            _reading = new TsReadingLight(light);
            var scroll = stack.Scroll;
            scroll.verticalScroller.valueChanged += _ => Update();
            scroll.contentContainer.RegisterCallback<GeometryChangedEvent>(_ => Update());
            scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(_ => Update());
        }

        public VisualElement Layer => _reading.Layer;

        public VisualElement LitSlot => _reading.Target;

        public void Update()
        {
            var scroll = _stack.Scroll;
            _stack.Sheets.OnScrolled(scroll.scrollOffset.y, scroll.contentViewport.layout.height, _stack.FootInset?.Invoke() ?? 0f, _stack.LaidOut);
            _blocks.Clear();
            _candidates.Clear();
            foreach (var sheet in _stack.Sheets.All)
            {
                if (sheet.Root.resolvedStyle.display == DisplayStyle.None) continue;
                foreach (var slot in sheet.Slots)
                {
                    if (!slot.ClassListContains(BlockFrame.FramedClass) || slot.resolvedStyle.display == DisplayStyle.None) continue;
                    if (float.IsNaN(slot.layout.height) || slot.layout.height <= 0f) continue;
                    float top = _stack.TopInScroll(slot);
                    _blocks.Add(new LitBlockRule.Block(top, top + slot.layout.height));
                    _candidates.Add(slot);
                }
            }
            int lit = LitBlockRule.Pick(_blocks, scroll.scrollOffset.y, scroll.contentViewport.layout.height);
            var slotNow = lit >= 0 ? _candidates[lit] : null;
            if (slotNow == null) _reading.Off();
            else _reading.Light(slotNow, BlockFrame.PartCount, _stack.Sheets.SheetOf(slotNow)?.Family?.Key, DrawnBand);
        }

        public void Clear() => _reading.Off();

        private static float DrawnBand(VisualElement slot) => slot?.Q(className: BlockFrame.RimClass)?.resolvedStyle.borderTopWidth ?? 0f;
    }
}
