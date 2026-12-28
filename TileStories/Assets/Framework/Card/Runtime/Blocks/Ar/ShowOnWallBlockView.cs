// The show_on_wall block: a kit button showing the card's marker.
// The button lowers the card to its peek (IBlockHost.ShowOnWall). with_neighbours: the nearest points on the wall (RelatedPoisRule's nearest) as kit chips by their card titles, a tap selects one (IBlockHost.SelectPoi);
// the point stays selected; the button and the chips are the kit's (TsButton, TsChip; C33, U-CL-CARD-WORLD), Ar.uss only lays them out.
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
        public Label Caption { get; }
        public VisualElement NeighboursRow { get; }
        public IReadOnlyList<Neighbour> Neighbours => _neighbours.Shown;

        private readonly ElementPool<Neighbour> _neighbours;
        private IBlockHost _host;
        private string _variantClass;

        public ShowOnWallBlockView()
        {
            Root = new VisualElement { name = "card-show-on-wall" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-show-on-wall");
            Button = new TsButton("", "tonal", clicked: () => _host?.ShowOnWall()) { name = "card-show-on-wall-button", Icon = TsIcons.OnTheWall };
            Button.AddToClassList("card-show-on-wall__button");
            ButtonLabel = Button.Q<Label>("words");
            Root.Add(Button);
            Caption = new Label();
            Caption.AddToClassList("card-show-on-wall__caption");
            NeighboursRow = new VisualElement();
            NeighboursRow.AddToClassList("card-show-on-wall__neighbours");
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
            Caption.text = context.Strings?.Get(CardStrings.Keys.ShowOnWallNearby) ?? "";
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
            neighbour.Button.AddToClassList("card-show-on-wall__neighbour");
            neighbour.Title = neighbour.Button.Q<Label>("words");
            return neighbour;
        }
    }
}
