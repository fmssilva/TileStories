// The hotspot image block: spots on one picture, each opening its text.
// The picture sits whole (ZoomPanRule.Whole) with half a mark of room; numbered = circles, loupes = rings + round close-ups (TsMediaFrame.Crop).
// A spot with an Opens Block jumps there instead (HotspotPinRule) and wears the arrow badge; which spot is open is view state.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class HotspotImageBlockView : IBlockView
    {
        public sealed class Spot
        {
            public Vector2 At;
            public string Title;
            public string Index;
            public VisualElement Pin;
            public Label Number;
            public VisualElement Loupe;
            public CardImage LoupeImage;
            public VisualElement LoupeRing;
            public string Jump = "";
        }

        public const string PinJumpsClass = "card-hotspot__pin--jumps";
        public const string LoupeJumpsClass = "card-hotspot__loupe--jumps";

        public const float LoupeZoom = 3f;

        public VisualElement Root { get; }
        public VisualElement Frame { get; }
        public CardImage Image { get; }
        public VisualElement Loupes { get; }
        public Label Hint { get; }
        public VisualElement Detail { get; }
        public Label DetailNumber { get; }
        public Label DetailTitle { get; }
        public CardTextView DetailText { get; }
        public IReadOnlyList<Spot> Spots => _spots.Shown;
        public int OpenIndex { get; private set; } = -1;

        private readonly ElementPool<Spot> _spots;
        private readonly List<IReadOnlyList<string>> _texts = new();
        private string _variantClass;
        private bool _loupes;
        private BlockBindContext _context;
        private IBlockHost _host;

        public HotspotImageBlockView()
        {
            Root = new VisualElement { name = "card-hotspot" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-hotspot");
            _spots = new ElementPool<Spot>(NewSpot, ReleaseSpot);
            Frame = new VisualElement { name = "card-hotspot-frame" };
            Frame.AddToClassList("card-hotspot__frame");
            BlockFrame.BleedOnColumn(Frame);
            Image = new CardImage("card-hotspot__picture", "stretch");
            Image.Root.pickingMode = PickingMode.Ignore;
            Frame.Add(Image.Root);
            Loupes = new VisualElement();
            Loupes.AddToClassList("card-hotspot__loupes");
            Hint = new Label();
            Hint.AddToClassList("card-hotspot__hint");
            Detail = new VisualElement { name = "card-hotspot-detail" };
            Detail.AddToClassList("card-hotspot__detail");
            var heading = new VisualElement();
            heading.AddToClassList("card-hotspot__detail-heading");
            DetailNumber = new Label();
            DetailNumber.AddToClassList("card-hotspot__number");
            DetailTitle = new Label();
            DetailTitle.AddToClassList("card-hotspot__detail-title");
            DetailText = new CardTextView("card-hotspot__paragraph");
            heading.Add(DetailNumber);
            heading.Add(DetailTitle);
            Detail.Add(heading);
            Detail.Add(DetailText.Root);
            Root.Add(Frame);
            Root.Add(Loupes);
            Root.Add(Hint);
            Root.Add(Detail);
            Frame.RegisterCallback<GeometryChangedEvent>(_ => Place());
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _context = context;
            _host = context.Host;
            _loupes = context.Variant == BuiltInBlocks.HotspotLoupes;
            _variantClass = "card-hotspot--" + context.Variant;
            Root.AddToClassList(_variantClass);
            var read = new BlockFieldReader(instance, context.At);
            string picture = read.ValidAsset(BuiltInBlocks.HotspotImageField, MediaKind.Image);
            Image.Show(context.Media, picture, context.Strings);

            var rowFields = BuiltInBlocks.HotspotImage.Field(BuiltInBlocks.HotspotItemsField).ItemFields;
            BlockFieldDefinition xField = null, yField = null;
            foreach (var sub in rowFields)
            {
                if (sub.Key == BuiltInBlocks.HotspotXField) xField = sub;
                if (sub.Key == BuiltInBlocks.HotspotYField) yField = sub;
            }
            foreach (var item in read.Items(BuiltInBlocks.HotspotItemsField))
            {
                if (!BlockFieldReader.ItemIsComplete(item, rowFields)) continue;
                var spot = _spots.Take();
                spot.At = new Vector2(BlockFieldReader.ItemNumber(item, xField), BlockFieldReader.ItemNumber(item, yField));
                spot.Title = read.ItemText(item, BuiltInBlocks.HotspotTitleField);
                spot.Index = _spots.Shown.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
                spot.Number.text = _loupes ? "" : spot.Index;
                spot.Pin.tooltip = spot.Title;
                spot.Jump = HotspotPinRule.JumpTarget(read.ItemValue(item, BuiltInBlocks.HotspotOpensBlockField), context.JumpTargets);
                spot.Pin.EnableInClassList(PinJumpsClass, spot.Jump.Length > 0);
                spot.Loupe.EnableInClassList(LoupeJumpsClass, spot.Jump.Length > 0);
                spot.Pin.EnableInClassList("card-tap", !_loupes);
                spot.Pin.pickingMode = _loupes ? PickingMode.Ignore : PickingMode.Position;
                Frame.Add(spot.Pin);
                if (_loupes)
                {
                    spot.Loupe.tooltip = spot.Title;
                    spot.LoupeImage.Show(context.Media, picture, context.Strings);
                    Loupes.Add(spot.Loupe);
                }
                _texts.Add(GlossaryMarkup.Paragraphs(read.ItemText(item, BuiltInBlocks.HotspotTextField)));
            }
            Loupes.style.display = _loupes && _spots.Shown.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Hint.text = context.Strings?.Get(CardStrings.Keys.HotspotHint) ?? "";
            Open(-1);
            Place();
        }

        public void Unbind()
        {
            _spots.ReleaseAll();
            _texts.Clear();
            Image.Clear(null);
            DetailText.Clear();
            OpenIndex = -1;
            _context = null;
            _host = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void Tap(int index)
        {
            if (index >= 0 && index < _spots.Shown.Count && _spots.Shown[index].Jump.Length > 0)
            {
                _host?.ScrollToBlock(_spots.Shown[index].Jump, BuiltInBlocks.HotspotImageKind);
                return;
            }
            Open(index == OpenIndex ? -1 : index);
        }

        private void Open(int index)
        {
            OpenIndex = index >= 0 && index < _spots.Shown.Count ? index : -1;
            for (int i = 0; i < _spots.Shown.Count; i++)
            {
                _spots.Shown[i].Pin.EnableInClassList("card-hotspot__pin--open", i == OpenIndex);
                _spots.Shown[i].Loupe.EnableInClassList("card-hotspot__loupe--open", i == OpenIndex);
            }
            Detail.EnableInClassList("card-hotspot__detail--open", OpenIndex >= 0);
            if (OpenIndex < 0)
            {
                DetailNumber.text = "";
                DetailTitle.text = "";
                DetailText.Clear();
                return;
            }
            DetailNumber.text = _spots.Shown[OpenIndex].Index;
            DetailTitle.text = _spots.Shown[OpenIndex].Title;
            DetailText.Bind(_texts[OpenIndex], _context?.Glossary);
        }

        private void Place()
        {
            float mark = _spots.Shown.Count > 0 ? _spots.Shown[0].Number.resolvedStyle.width : 0f;
            float inset = float.IsNaN(mark) ? 0f : mark / 2f;
            var room = new Vector2(Frame.layout.width, Frame.layout.height) - 2f * inset * Vector2.one;
            if (float.IsNaN(room.x) || room.x <= 0f || room.y <= 0f) return;
            var fitted = ZoomPanRule.Whole(room, Image.Aspect);
            var size = ZoomPanRule.SizeOf(fitted, room, Image.Aspect);
            var whole = new ZoomPan(1f, fitted.Offset + inset * Vector2.one);
            Image.Root.style.left = whole.Offset.x;
            Image.Root.style.top = whole.Offset.y;
            Image.Root.style.width = size.x;
            Image.Root.style.height = size.y;
            foreach (var spot in _spots.Shown)
            {
                spot.Pin.style.left = whole.Offset.x + spot.At.x * size.x;
                spot.Pin.style.top = whole.Offset.y + spot.At.y * size.y;
                if (!_loupes) continue;
                if (spot.LoupeImage.Frame.Crop(spot.At, LoupeZoom, spot.LoupeImage.Aspect) is not { } focus) continue;
                spot.LoupeRing.style.left = focus.x;
                spot.LoupeRing.style.top = focus.y;
            }
        }

        private Spot NewSpot(int at)
        {
            var spot = new Spot { Number = new Label { pickingMode = PickingMode.Ignore } };
            spot.Pin = new VisualElement();
            TsTap.Hook(spot.Pin, () => Tap(at));
            spot.Pin.AddToClassList("card-hotspot__pin");
            spot.Number.AddToClassList("card-hotspot__number");
            spot.Pin.Add(spot.Number);
            spot.Pin.Add(NewJumpBadge());
            spot.Loupe = new VisualElement();
            TsTap.Hook(spot.Loupe, () => Tap(at));
            spot.Loupe.AddToClassList("card-hotspot__loupe");
            spot.Loupe.AddToClassList("card-tap");
            spot.LoupeImage = new CardImage("card-hotspot__loupe-picture", "stretch");
            spot.LoupeImage.Root.pickingMode = PickingMode.Ignore;
            spot.LoupeRing = new VisualElement { pickingMode = PickingMode.Ignore };
            spot.LoupeRing.AddToClassList("card-hotspot__loupe-ring");
            spot.LoupeImage.Frame.Frame.Add(spot.LoupeRing);
            spot.Loupe.Add(spot.LoupeImage.Root);
            spot.Loupe.Add(NewJumpBadge());
            spot.Loupe.RegisterCallback<GeometryChangedEvent>(_ => Place());
            return spot;
        }

        private static VisualElement NewJumpBadge()
        {
            var badge = new VisualElement { pickingMode = PickingMode.Ignore };
            badge.AddToClassList("card-hotspot__jump");
            var icon = CardIconKeys.Slot();
            icon.pickingMode = PickingMode.Ignore;
            CardIconKeys.Set(icon, CardIconKeys.OpenBlock);
            badge.Add(icon);
            return badge;
        }

        private static void ReleaseSpot(Spot spot)
        {
            spot.Jump = "";
            spot.Pin.RemoveFromHierarchy();
            spot.Loupe.RemoveFromHierarchy();
            spot.LoupeImage.Clear(null);
        }
    }
}
