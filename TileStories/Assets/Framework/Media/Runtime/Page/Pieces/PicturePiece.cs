using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // The item page's picture (md-09, md-12; MD-42, 321, 529): the Media frame (TsMediaFrame) sized by ItemFrameRule inside the stage, the
    // picture contained, never black: a picture flatter than 2:1 or taller than the stage gets its own picture blurred behind it (Fill).
    // Its points (MD-405, 484) are Point markers at their boxes' middles; the chosen one wears the show frame's corners round its box in its own colour (MD-671: the gold is the Guide's)
    // (TsShowFrame). See through (MD-233) lowers the picture's opacity so the camera shows through. Plain C#: the page adds Root.
    public sealed class PicturePiece
    {
        public const string Block = "md-picture";

        public VisualElement Root { get; }
        public VisualElement Fill { get; }
        public TsMediaFrame Frame { get; }
        public VisualElement Points { get; }
        public TsShowFrame Chosen { get; }
        public List<TsPointMarker> Markers { get; } = new();
        public Texture2D Picture { get; }
        public ItemFrameRule.Frame Shape { get; private set; }

        public event Action<string> PointTapped;

        private readonly List<(string Address, Rect Box)> _boxes = new();

        public PicturePiece(Texture2D picture, MediaRecord record)
        {
            Picture = picture;
            Root = new VisualElement { name = "md-picture" };
            Root.AddToClassList(Block);
            Fill = new VisualElement { name = "fill", pickingMode = PickingMode.Ignore };
            Fill.AddToClassList(Block + "__fill");
            if (picture != null) Fill.style.backgroundImage = picture;
            Root.Add(Fill);
            Frame = new TsMediaFrame(picture) { name = "frame" };
            Frame.AddToClassList(Block + "__frame");
            Frame.pickingMode = PickingMode.Ignore;
            Root.Add(Frame);
            Points = new VisualElement { name = "points", pickingMode = PickingMode.Ignore };
            Points.AddToClassList(Block + "__points");
            Root.Add(Points);
            Chosen = new TsShowFrame { name = "chosen", pickingMode = PickingMode.Ignore };
            Chosen.AddToClassList(Block + "__chosen");
            Points.Add(Chosen);
            var all = MediaPointRule.All(record);
            for (int i = 0; i < all.Count; i++)
            {
                var (point, home) = all[i];
                if (MediaPointRule.Where(point, home) != MediaPointRule.Place.Rect) continue;
                string address = MediaPointRule.PrefixOf(home) + ":" + point.id;
                var marker = new TsPointMarker(i + 1, !string.IsNullOrEmpty(point.opens), () => PointTapped?.Invoke(address)) { name = "point-" + (i + 1) };
                marker.AddToClassList(Block + "__marker");
                marker.RegisterCallback<GeometryChangedEvent>(_ => { if (marker.Chosen) Tint(marker); });
                Markers.Add(marker);
                _boxes.Add((address, MediaPointRule.RectOf(point)));
                Points.Add(marker);
            }
        }

        public float Aspect => Picture != null && Picture.height > 0 ? (float)Picture.width / Picture.height : 0f;

        // Size the piece for a stage `width` x `tallest` (points); its height follows ItemFrameRule
        public void Fit(float width, float tallest)
        {
            Shape = ItemFrameRule.Of(Aspect, width, tallest);
            Root.style.width = Shape.Size.x;
            Root.style.height = Shape.Size.y;
            Fill.style.display = Shape.Fill == ItemFrameRule.Fill.None ? DisplayStyle.None : DisplayStyle.Flex;
            Frame.style.width = Shape.Picture.x;
            Frame.style.height = Shape.Picture.y;
            Frame.style.left = (Shape.Size.x - Shape.Picture.x) / 2f;
            Frame.style.top = (Shape.Size.y - Shape.Picture.y) / 2f;
            Place();
        }

        // Full (md-23): the picture covers a `width` x `height` page, centred, cut at its sides or top and bottom (no fill)
        public void Cover(float width, float height)
        {
            float aspect = Aspect;
            if (aspect <= 0f || width <= 0f || height <= 0f) return;
            var picture = width / height > aspect ? new Vector2(width, width / aspect) : new Vector2(height * aspect, height);
            Shape = new ItemFrameRule.Frame(new Vector2(width, height), picture, ItemFrameRule.Fill.None);
            Root.style.width = width;
            Root.style.height = height;
            Fill.style.display = DisplayStyle.None;
            Frame.style.width = picture.x;
            Frame.style.height = picture.y;
            Frame.style.left = (width - picture.x) / 2f;
            Frame.style.top = (height - picture.y) / 2f;
            Place();
        }

        // The chosen point ("" none): its marker ringed, its box in the show frame's corners, in the point's colour
        public void Choose(string address)
        {
            for (int i = 0; i < _boxes.Count; i++) Markers[i].Chosen = _boxes[i].Address == address;
            Place();
        }

        // See through: how much of the camera shows through the picture (0-1)
        public void SeeThrough(float amount)
        {
            float shown = 1f - Mathf.Clamp01(amount);
            Frame.style.opacity = shown;
            Fill.style.opacity = shown;
        }

        private void Place()
        {
            var origin = new Vector2((Shape.Size.x - Shape.Picture.x) / 2f, (Shape.Size.y - Shape.Picture.y) / 2f);
            Chosen.Clear();
            for (int i = 0; i < _boxes.Count; i++)
            {
                var box = _boxes[i].Box;
                var middle = origin + new Vector2(box.center.x * Shape.Picture.x, box.center.y * Shape.Picture.y);
                Markers[i].style.left = middle.x;
                Markers[i].style.top = middle.y;
                if (!Markers[i].Chosen) continue;
                Chosen.SetRect(new Rect(origin.x + box.x * Shape.Picture.x, origin.y + box.y * Shape.Picture.y, box.width * Shape.Picture.x, box.height * Shape.Picture.y));
                Tint(Markers[i]);
            }
        }

        private void Tint(TsPointMarker marker) => Chosen.Tint = marker.Colour.a > 0f ? marker.Colour : (Color?)null;
    }
}
