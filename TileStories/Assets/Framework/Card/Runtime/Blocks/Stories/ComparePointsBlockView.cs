// The compare_points block: this point beside another, by their condition.
// Bound only when both have a status. rings: a centred two-column TsGrid, this point first: its TsRingMark
// (StatusBlockView.Paint), card title, condition.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ComparePointsBlockView : IBlockView
    {
        public sealed class Side
        {
            public VisualElement Box;
            public TsRingMark Ring;
            public Label UnknownMark;
            public Label Title;
            public Label Level;
            public CardStatusRule.Status Status;
            public string PoiId;
        }

        public VisualElement Root { get; }
        public IReadOnlyList<Side> Sides => _sides;

        private readonly List<Side> _sides = new();
        private string _variantClass;

        public ComparePointsBlockView()
        {
            Root = new VisualElement { name = "card-compare" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-compare");
            var row = new TsGrid(2) { Centred = true };
            for (int i = 0; i < 2; i++)
            {
                var side = new Side { Box = row.Put(new VisualElement()), Ring = new TsRingMark(RingMarkRule.Solid), UnknownMark = new TsText("", "heading"),
                    Title = new TsText("", "label") { Weight = "bold" }, Level = new TsText("", "caption") { Quiet = true } };
                side.Ring.Add(side.UnknownMark);
                side.Box.Add(side.Ring);
                side.Box.Add(side.Title);
                side.Box.Add(side.Level);
                _sides.Add(side);
            }
            Root.Add(row);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-compare--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var other = BuiltInBlocks.OtherPoi(instance, context.Taxonomy?.pois);
            BindSide(_sides[0], context.Poi, context);
            BindSide(_sides[1], other, context);
        }

        public void Unbind()
        {
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private static void BindSide(Side side, POIData poi, BlockBindContext context)
        {
            var status = CardStatusRule.Resolve(poi, context.MarkerLook, context.Taxonomy);
            side.Status = status;
            side.PoiId = poi?.id;
            side.Title.text = BlockStackBuilder.CardTitleOf(poi, context.At);
            side.Level.text = StatusBlockView.NameOf(status, context.Strings);
            side.UnknownMark.text = status.Unknown ? context.Strings?.Get(CardStrings.Keys.StatusUnknownMark) ?? "" : "";
            side.UnknownMark.style.display = status.Unknown ? DisplayStyle.Flex : DisplayStyle.None;
            StatusBlockView.Paint(side.Ring, status);
        }
    }
}
