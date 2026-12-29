// The card's floating slot: the placed-model chip above the sheet's seen top.
// An absolute row in the card layer, before the menu layer; FloatingSlotRule.Bottom places it from the sheet's seen top on every move
// (a kit spacing gap above the sheet, on the screen, never over the kit head's row: ButtonsFoot).
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Card
{
    public sealed class FloatingSlot
    {
        public VisualElement Root { get; }
        public PlacedModelChipView Chip { get; }

        public bool IsShown => Root.style.display == DisplayStyle.Flex;

        private static readonly CustomStyleProperty<float> GapProperty = new("--ts-space-2");
        private readonly PoiCardSheetView _sheet;
        private float _gap;

        public FloatingSlot(PoiCardSheetView sheet)
        {
            _sheet = sheet;
            Root = new VisualElement { name = "poi-card-floating", pickingMode = PickingMode.Ignore };
            Root.AddToClassList("ts-card");
            Root.AddToClassList("ts-theme-default");
            Root.StretchToParentSize();
            Root.style.top = StyleKeyword.Auto;
            Root.style.flexDirection = FlexDirection.Row;
            Root.style.justifyContent = Justify.FlexEnd;
            Chip = new PlacedModelChipView();
            Chip.Redrawn += Refresh;
            Root.Add(Chip.Root);
            Root.style.display = DisplayStyle.None;

            sheet.Root.RegisterCallback<GeometryChangedEvent>(_ => Place());
            sheet.Layer.RegisterCallback<GeometryChangedEvent>(_ => Place());
            sheet.Sheet.HeightChanged += _ => Place();
            Root.RegisterCallback<GeometryChangedEvent>(_ => Place());
            Root.RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyle);
        }

        public void InsertUnder(CardMenuOverlay overlay) => _sheet.Layer.Insert(_sheet.Layer.IndexOf(overlay.Root), Root);

        public void Bind(BlockBindContext context)
        {
            Chip.Bind(context);
            Refresh();
        }

        public void Unbind()
        {
            Chip.Unbind();
            Refresh();
        }

        public void Refresh()
        {
            Root.style.display = FloatingSlotRule.Shown(_sheet.IsOpen, Chip.IsShown) ? DisplayStyle.Flex : DisplayStyle.None;
            Place();
        }

        public void Place()
        {
            Rect layer = _sheet.Layer.worldBound, seen = _sheet.Root.worldBound;
            float slot = Root.layout.height;
            if (float.IsNaN(layer.height) || float.IsNaN(seen.yMin) || layer.height <= 0f) return;
            float chrome = _sheet.ButtonsFoot();
            float bottom = FloatingSlotRule.Bottom(layer.yMax - seen.yMin, layer.height, float.IsNaN(slot) ? 0f : slot, _gap, float.IsNaN(chrome) ? 0f : chrome);
            if (Root.style.bottom.keyword != StyleKeyword.Undefined || Mathf.Abs(Root.style.bottom.value.value - bottom) > 0.01f)
                Root.style.bottom = bottom;
        }

        private void OnCustomStyle(CustomStyleResolvedEvent evt)
        {
            if (evt.customStyle.TryGetValue(GapProperty, out float gap) && !Mathf.Approximately(gap, _gap))
            {
                _gap = gap;
                Place();
            }
        }
    }
}
