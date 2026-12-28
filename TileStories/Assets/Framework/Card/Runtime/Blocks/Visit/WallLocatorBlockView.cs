// The wall_locator block: where this POI stands along its wall (WallAxisRule).
// strip: a TsAxis with an event dot per other POI, this one the marked «now» dot, the visitor's ring following WorldLayer.Standing
// (IBlockHost.ViewerMoved), named in a legend; neighbours: the nearest POI each side as TsChips, a tap selects it.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class WallLocatorBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public VisualElement Strip { get; }
        public TsAxis Track { get; }
        public TsStatusDot Self { get; }
        public TsText SelfTitle { get; }
        public TsStatusDot You { get; }
        public VisualElement YouLegend { get; }
        public TsText YouLabel { get; }
        public IReadOnlyList<VisualElement> Dots => _dots;
        public TsGrid NeighbourRow { get; }
        public TsChip Left { get; }
        public Label LeftTitle { get; }
        public TsChip Right { get; }
        public Label RightTitle { get; }
        public string LeftPoiId { get; private set; }
        public string RightPoiId { get; private set; }
        public float SelfShare { get; private set; } = -1f;
        public float YouShare { get; private set; } = -1f;

        private readonly List<VisualElement> _dots = new();
        private readonly List<VisualElement> _dotPool = new();
        private WallPlaces _places;
        private float _min, _max;
        private IBlockHost _host;
        private string _variantClass;
        private IBlockHost _following;

        public WallLocatorBlockView()
        {
            Root = new VisualElement { name = "card-locator" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-locator");

            Strip = new VisualElement();
            Track = new TsAxis();
            You = Track.Place(YouMark(), 0f);
            Self = Track.Place(SelfMark(), 0f);
            SelfTitle = new TsText("", "caption") { Quiet = true, pickingMode = PickingMode.Ignore };
            YouLabel = new TsText("", "caption") { Quiet = true, pickingMode = PickingMode.Ignore };
            var legend = new TsGrid(2);
            legend.Put(new TsBeside(SelfMark(), centred: true)).Add(SelfTitle);
            YouLegend = legend.Put(new TsBeside(YouMark(), centred: true));
            YouLegend.Add(YouLabel);
            Strip.Add(Track);
            Strip.Add(legend);

            NeighbourRow = new TsGrid(2);
            (Left, LeftTitle) = NeighbourButton(TsIcons.Back, false, () => Pick(LeftPoiId));
            (Right, RightTitle) = NeighbourButton(TsIcons.Forward, true, () => Pick(RightPoiId));
            NeighbourRow.Put(new VisualElement()).Add(Left);
            NeighbourRow.Put(new VisualElement()).Add(Right);

            Root.Add(Strip);
            Root.Add(NeighbourRow);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _host = context.Host;
            _variantClass = "card-locator--" + context.Variant;
            Root.AddToClassList(_variantClass);
            _places = WallAxisRule.Places(context.Taxonomy?.pois);
            string selfId = context.Poi?.id;
            bool neighbours = context.Variant == BuiltInBlocks.WallLocatorNeighbours;
            Strip.style.display = neighbours ? DisplayStyle.None : DisplayStyle.Flex;
            NeighbourRow.style.display = neighbours ? DisplayStyle.Flex : DisplayStyle.None;
            if (neighbours) BindNeighbours(selfId, context);
            else BindStrip(selfId, context);
        }

        public void Unbind()
        {
            if (_following != null) _following.ViewerMoved -= PlaceViewer;
            _following = null;
            foreach (var dot in _dots)
            {
                dot.RemoveFromHierarchy();
                _dotPool.Add(dot);
            }
            _dots.Clear();
            _places = null;
            _host = null;
            LeftPoiId = RightPoiId = null;
            SelfShare = YouShare = -1f;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        private void BindStrip(string selfId, BlockBindContext context)
        {
            _min = float.MaxValue;
            _max = float.MinValue;
            foreach (float a in _places.Along)
            {
                _min = Mathf.Min(_min, a);
                _max = Mathf.Max(_max, a);
            }
            for (int i = 0; i < _places.Pois.Count; i++)
            {
                if (_places.Ids[i] == selfId) continue;
                var dot = _dotPool.Count > 0 ? _dotPool[_dotPool.Count - 1] : NewDot();
                if (_dotPool.Count > 0) _dotPool.RemoveAt(_dotPool.Count - 1);
                Track.Place(dot, ShareOf(_places.Along[i]));
                dot.SendToBack();
                Track.Line.SendToBack();
                _dots.Add(dot);
            }
            int self = _places.IndexOf(selfId);
            SelfShare = self >= 0 ? ShareOf(_places.Along[self]) : -1f;
            Self.style.display = self >= 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Track.Place(Self, Mathf.Max(0f, SelfShare));
            SelfTitle.Words = BlockStackBuilder.CardTitleOf(context.Poi, context.At);
            YouLabel.Words = context.Strings?.Get(CardStrings.Keys.WallLocatorYou) ?? "";
            PlaceViewer();
            _following = _host;
            if (_following != null) _following.ViewerMoved += PlaceViewer;
        }

        private void PlaceViewer()
        {
            if (_places == null || _host == null || !_host.TryGetViewer(out var viewer))
            {
                YouShare = -1f;
                You.style.display = DisplayStyle.None;
                YouLegend.style.display = DisplayStyle.None;
                return;
            }
            YouShare = Mathf.Clamp01(ShareOf(_places.Axis.Along(viewer)));
            You.style.display = DisplayStyle.Flex;
            YouLegend.style.display = DisplayStyle.Flex;
            Track.Place(You, YouShare);
        }

        private float ShareOf(float along) => _max - _min > 1e-4f ? (along - _min) / (_max - _min) : 0.5f;

        private void BindNeighbours(string selfId, BlockBindContext context)
        {
            var (left, right) = _places.NeighboursOf(selfId);
            LeftPoiId = left?.id;
            RightPoiId = right?.id;
            Left.Words = BlockStackBuilder.CardTitleOf(left, context.At);
            Right.Words = BlockStackBuilder.CardTitleOf(right, context.At);
            Left.style.visibility = left != null ? Visibility.Visible : Visibility.Hidden;
            Right.style.visibility = right != null ? Visibility.Visible : Visibility.Hidden;
            Left.tooltip = LeftTitle.text;
            Right.tooltip = RightTitle.text;
        }

        private void Pick(string poiId)
        {
            if (!string.IsNullOrEmpty(poiId)) _host?.SelectPoi(poiId);
        }

        private static TsStatusDot SelfMark() => new("event") { On = true, Marked = true, pickingMode = PickingMode.Ignore };

        private static TsStatusDot YouMark() => new("status") { Status = "off", pickingMode = PickingMode.Ignore };

        private static TsStatusDot NewDot() => new("event") { pickingMode = PickingMode.Ignore };

        private static (TsChip, Label) NeighbourButton(string chevron, bool atEnd, System.Action clicked)
        {
            var chip = new TsChip("", "suggestion", clicked: clicked) { Icon = chevron, IconAtEnd = atEnd };
            return (chip, chip.Q<Label>("words"));
        }
    }
}
