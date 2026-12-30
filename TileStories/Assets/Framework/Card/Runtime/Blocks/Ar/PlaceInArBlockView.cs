// The place_in_ar block (_3.1 Tier 5): one TsButton places the model.
// It also removes it. Placing asks ICardArPlacement, then shows the header at its peek; while placed the button (tonal) removes it and a TsText
// line says so; while the wall is not localised the button is disabled and the line says why. It redraws from the owner.
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PlaceInArBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public TsButton Button { get; }
        public Label ButtonLabel => Button.Q<Label>(className: TsButton.Block + "__words");
        public TsText Note { get; }

        private IBlockHost _host;
        private ICardArPlacement _placement;
        private ArPlacementRequest _request;
        private string _placeWords = "";
        private string _removeWords = "";
        private string _placedNote = "";
        private string _notLocalisedNote = "";

        public PlaceInArBlockView()
        {
            Root = new VisualElement { name = "card-place-in-ar" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-place-in-ar");
            Button = new TsButton("", clicked: Press) { name = "card-place-in-ar-button", Hug = true };
            Note = new TsText("", "caption") { Below = true };
            Root.Add(Button);
            Root.Add(Note);
        }

        public bool CanPlace => _placement != null && _placement.CanPlace;
        public bool IsPlaced => _placement != null && _request != null && _placement.IsPlaced(_request.Poi?.id, _request.BlockKey);
        public string BlockKey => _request?.BlockKey;

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _host = context.Host;
            _placement = context.ArPlacement;
            var definition = BuiltInBlocks.PlaceInAr;
            var read = new BlockFieldReader(instance, context.At);
            var settings = context.Settings;
            _request = new ArPlacementRequest
            {
                Poi = context.Poi,
                BlockKey = instance.key,
                ModelPath = read.ValidAsset(BuiltInBlocks.PlaceInArModelField, MediaKind.Model),
                Anchor = BlockLibraryRule.Choice(settings, definition, definition.Field(BuiltInBlocks.PlaceInArAnchorField), read),
                OffsetCm = read.Number(definition.Field(BuiltInBlocks.PlaceInArOffsetField)),
                ScaleMode = BlockLibraryRule.Choice(settings, definition, definition.Field(BuiltInBlocks.PlaceInArScaleField), read),
                HeightCm = read.Number(definition.Field(BuiltInBlocks.PlaceInArHeightField)),
                MarkerMultiple = read.Number(definition.Field(BuiltInBlocks.PlaceInArMultipleField)),
                KeepOnSwitch = BlockLibraryRule.Flag(settings, definition, definition.Field(BuiltInBlocks.PlaceInArKeepOnSwitchField), read),
            };
            string authored = read.Text(BuiltInBlocks.PlaceInArLabelField);
            _placeWords = !string.IsNullOrWhiteSpace(authored) ? authored.Trim() : context.Strings?.Get(CardStrings.Keys.PlaceInArButton) ?? "";
            _removeWords = context.Strings?.Get(CardStrings.Keys.PlaceInArRemove) ?? "";
            _placedNote = context.Strings?.Get(CardStrings.Keys.PlaceInArPlaced) ?? "";
            _notLocalisedNote = context.Strings?.Get(CardStrings.Keys.PlaceInArNotLocalised) ?? "";
            if (_placement != null) _placement.Changed += Refresh;
            Refresh();
        }

        public void Unbind()
        {
            if (_placement != null) _placement.Changed -= Refresh;
            _placement = null;
            _host = null;
            _request = null;
        }

        private void Refresh()
        {
            bool placed = IsPlaced;
            bool can = CanPlace;
            Button.Words = placed ? _removeWords : _placeWords;
            Button.Act = placed ? TsButton.SecondaryAct : TsButton.MainAct;
            Button.tooltip = Button.Words;
            Button.SetEnabled(placed || can);
            Note.Words = placed ? _placedNote : _notLocalisedNote;
            Note.style.display = placed || !can ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList("card-place-in-ar--placed", placed);
        }

        private void Press()
        {
            if (_placement == null || _request == null) return;
            if (IsPlaced) _placement.Remove();
            else if (_placement.CanPlace && _placement.Place(_request)) _host?.ShowHeaderAtPeek();
        }
    }
}
