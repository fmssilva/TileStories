// The placed-model chip: a kit chip above the card.
// Shown at every stop while a model placed with place_in_ar stands in the room. It draws what the one AR placement owner (ICardArPlacement) says (PlacedModelChipRule): on the placing card its words and Remove (a kit icon button, the word as its tooltip),
// on another card «<that point> is placed by the wall», a tap opening that card; kit parts only, in a kit chip row (TsChipRow wrapped: TsChip then TsIconButton; C33, U-CL-CARD-WORLD).
using System;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class PlacedModelChipView
    {
        public VisualElement Root { get; }
        public TsChip Words { get; }
        public Label Text { get; }
        public TsIconButton RemoveButton { get; }
        public PlacedModelChipRule.State State { get; private set; } = PlacedModelChipRule.State.Hidden;

        public bool IsShown => State != PlacedModelChipRule.State.Hidden;

        public event Action Redrawn;

        private ICardArPlacement _placement;
        private string _control;
        private string _cardPoiId;
        private CardStrings _strings;
        private IBlockHost _host;

        public PlacedModelChipView()
        {
            Root = new TsChipRow(true) { name = "poi-card-chip", FadeOff = true };
            Words = new TsChip("", "suggestion", clicked: OpenThePlacingCard) { name = "poi-card-chip-words" };
            Text = Words.Q<Label>("words");
            RemoveButton = new TsIconButton(TsIcons.Trash, "glass", "s", Remove) { name = "poi-card-chip-remove" };
            Root.Add(Words);
            Root.Add(RemoveButton);
            Root.style.display = DisplayStyle.None;
        }

        public void Bind(BlockBindContext context)
        {
            Unbind();
            _placement = context?.ArPlacement;
            _control = context?.Settings?.navigation?.placed_model_control;
            _cardPoiId = context?.Poi?.id;
            _strings = context?.Strings;
            _host = context?.Host;
            if (_placement != null) _placement.Changed += Refresh;
            Refresh();
        }

        public void Unbind()
        {
            if (_placement != null) _placement.Changed -= Refresh;
            _placement = null;
            _cardPoiId = null;
            _host = null;
            Refresh();
        }

        public void Refresh()
        {
            var placed = _placement?.PlacedPoi;
            State = PlacedModelChipRule.Of(_control, _placement != null, placed?.id, _cardPoiId);
            Root.style.display = IsShown ? DisplayStyle.Flex : DisplayStyle.None;
            if (IsShown)
            {
                bool here = State == PlacedModelChipRule.State.ThisCard;
                Words.Words = here
                    ? _strings?.Get(CardStrings.Keys.PlaceInArPlaced) ?? ""
                    : string.Format(_strings?.Get(CardStrings.Keys.PlacedModelOther) ?? "{0}", NameOf(placed));
                Words.tooltip = Words.Words;
                Words.pickingMode = here ? PickingMode.Ignore : PickingMode.Position;
                RemoveButton.style.display = here ? DisplayStyle.Flex : DisplayStyle.None;
                RemoveButton.tooltip = _strings?.Get(CardStrings.Keys.PlacedModelRemove) ?? "";
            }
            Redrawn?.Invoke();
        }

        public void Remove()
        {
            if (State == PlacedModelChipRule.State.ThisCard) _placement?.Remove();
        }

        public void OpenThePlacingCard()
        {
            var placed = _placement?.PlacedPoi;
            if (State == PlacedModelChipRule.State.OtherCard && placed != null) _host?.SelectPoi(placed.id);
        }

        private static string NameOf(POIData poi) => poi == null ? "" : string.IsNullOrWhiteSpace(PlaceText.Name(poi)) ? poi.id : PlaceText.Name(poi);
    }
}
