// The show_on_wall block: a kit button that shows the card's marker.
// The TsButton lowers the card to its peek (IBlockHost.ShowOnWall). with_neighbours: the nearest points (RelatedPoisRule)
// as TsChips in a wrapped TsChipRow under a TsText caption; a tap selects one (IBlockHost.SelectPoi).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ShowOnWallBlockView : IBlockView
    {
        public sealed class Neighbour
        {
            public TsChip Button;
            public Label Title;
            public string PoiId;
        }

        public VisualElement Root { get; }
        public TsButton Button { get; }
        public Label ButtonLabel { get; }
        public TsText Caption { get; }
        public TsChipRow NeighboursRow { get; }
        public IReadOnlyList<Neighbour> Neighbours => _neighbours.Shown;

        private readonly ElementPool<Neighbour> _neighbours;
        private IBlockHost _host;
        private string _variantClass;

        public ShowOnWallBlockView()
        {
            Root = new VisualElement { name = "card-show-on-wall" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-show-on-wall");
            Button = new TsButton("", clicked: () => _host?.ShowOnWall()) { Act = TsButton.SecondaryAct, name = "card-show-on-wall-button", Icon = TsIcons.OnTheWall, Hug = true };
            ButtonLabel = Button.Q<Label>("words");
            Root.Add(Button);
            Caption = new TsText("", "caption") { Below = true };
            NeighboursRow = new TsChipRow(true);
            Root.Add(Caption);
            Root.Add(NeighboursRow);
            _neighbours = new ElementPool<Neighbour>(_ => NewNeighbour(), neighbour => neighbour.Button.RemoveFromHierarchy());
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _host = context.Host;
            _variantClass = "card-show-on-wall--" + context.Variant;
            Root.AddToClassList(_variantClass);
            Button.Words = context.Strings?.Get(CardStrings.Keys.ShowOnWallButton) ?? "";
            Button.tooltip = Button.Words;
            bool withNeighbours = context.Variant == BuiltInBlocks.ShowOnWallWithNeighbours;
            var picked = withNeighbours ? RelatedPoisRule.Pick(context.Poi, RelatedPoisRule.SourceNearest, null, context.Taxonomy?.pois) : new List<POIData>();
            for (int i = 0; i < picked.Count && i < BuiltInBlocks.ShowOnWallNeighbourCount; i++)
            {
                var neighbour = _neighbours.Take();
                neighbour.PoiId = picked[i].id;
                neighbour.Button.Words = BlockStackBuilder.CardTitleOf(picked[i], context.At);
                neighbour.Button.tooltip = neighbour.Button.Words;
                NeighboursRow.Add(neighbour.Button);
            }
            Caption.Words = context.Strings?.Get(CardStrings.Keys.ShowOnWallNearby) ?? "";
            bool any = _neighbours.Shown.Count > 0;
            Caption.style.display = any ? DisplayStyle.Flex : DisplayStyle.None;
            NeighboursRow.style.display = any ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Unbind()
        {
            _neighbours.ReleaseAll();
            _host = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private Neighbour NewNeighbour()
        {
            var neighbour = new Neighbour();
            neighbour.Button = new TsChip("", "suggestion", clicked: () =>
            {
                if (!string.IsNullOrEmpty(neighbour.PoiId)) _host?.SelectPoi(neighbour.PoiId);
            });
            neighbour.Title = neighbour.Button.Q<Label>("words");
            return neighbour;
        }
    }
}
