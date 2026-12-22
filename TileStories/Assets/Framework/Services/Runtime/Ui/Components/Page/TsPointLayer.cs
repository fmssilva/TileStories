// The Point layer: numbered points over a picture, model or 360.
// One TsPointMarker a point; a chosen box wears the gold show frame and its number moves beside it (PointMarkerPlaceRule; MD-405, 671; U-MD-B1-FIX); a spot (3D, 360) holds its number on it; a tap on a number never starts the stage's drag.
// Pages only add points, give boxes (0..1 of the picture, OnPicture = its place, else the whole layer) or spots (pixels, null = hidden), and choose; a number never leaves the layer (Full's cover): its whole touch target stays inside, the disc a margin off the edge.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPointLayer : VisualElement
    {
        public const string Block = "ts-pointlayer";

        private readonly List<TsPointMarker> _markers = new();
        private readonly List<Rect?> _boxes = new();
        private Rect? _picture;

        public TsPointLayer()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Frame = new TsShowFrame { name = "chosen", pickingMode = PickingMode.Ignore };
            Frame.AddToClassList(Block + "__frame");
            Add(Frame);
            RegisterCallback<GeometryChangedEvent>(_ => Layout());
        }

        public TsShowFrame Frame { get; }
        public IReadOnlyList<TsPointMarker> Markers => _markers;
        public int Chosen => _markers.FindIndex(m => m.Chosen);

        public TsPointMarker Point(int number, Action tapped)
        {
            var marker = new TsPointMarker(number, tapped) { name = "point-" + number };
            marker.AddToClassList(Block + "__marker");
            marker.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
            marker.RegisterCallback<GeometryChangedEvent>(_ => Layout());
            _markers.Add(marker);
            _boxes.Add(null);
            Add(marker);
            return marker;
        }

        public void OnPicture(Rect picture) { _picture = picture; Layout(); }

        public void Box(int index, Rect unit) { _boxes[index] = unit; Layout(); }

        public void At(int index, Vector2? spot)
        {
            var marker = _markers[index];
            marker.style.display = spot.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!spot.HasValue) return;
            marker.style.left = spot.Value.x;
            marker.style.top = spot.Value.y;
        }

        public void Choose(int index)
        {
            for (int i = 0; i < _markers.Count; i++) _markers[i].Chosen = i == index;
            Layout();
        }

        private void Layout()
        {
            var picture = _picture ?? contentRect;
            Frame.Clear();
            if (!(picture.width > 0f) || !(picture.height > 0f)) return;
            for (int i = 0; i < _markers.Count; i++)
            {
                if (_boxes[i] is not { } unit) continue;
                var marker = _markers[i];
                var box = new Rect(unit.x * picture.width, unit.y * picture.height, unit.width * picture.width, unit.height * picture.height);
                var at = picture.position + (marker.Chosen ? PointMarkerPlaceRule.Beside(box, picture.size, marker.Half, marker.Line)
                    : PointMarkerPlaceRule.Middle(box, picture.size, marker.Half));
                at = PointMarkerPlaceRule.InView(at, contentRect, marker.Reach);
                marker.style.left = at.x;
                marker.style.top = at.y;
                if (marker.Chosen) Frame.SetRect(new Rect(picture.position + box.position, box.size));
            }
        }
    }
}
