using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // The item page's picture (md-09, md-12; MD-42, 321, 529).
    // The Media frame (TsMediaFrame) sized by ItemFrameRule inside the stage, the picture contained, never black: flatter than 2:1 or taller than the stage, its own picture blurred behind it (Fill).
    // Its points (MD-405, 484) are the kit's Point layer over the picture (TsPointLayer: numbers, the chosen one's gold frame, its number beside it).
    public sealed class PicturePiece
    {
        public const string Block = "md-picture";

        public VisualElement Root { get; }
        public VisualElement Fill => Frame.Fill;
        public TsMediaFrame Frame { get; }
        public TsPointLayer Points { get; }
        public TsShowFrame Chosen => Points.Frame;
        public IReadOnlyList<TsPointMarker> Markers => Points.Markers;
        public Texture2D Picture { get; }
        public ItemFrameRule.Frame Shape { get; private set; }

        public event Action<string> PointTapped;

        private readonly List<string> _addresses = new();

        public PicturePiece(Texture2D picture, MediaRecord record)
        {
            Picture = picture;
            Root = new VisualElement { name = "md-picture" };
            Root.AddToClassList(Block);
            Frame = new TsMediaFrame(picture) { name = "frame", Flush = true };
            Frame.AddToClassList(Block + "__frame");
            Frame.pickingMode = PickingMode.Ignore;
            Root.Add(Frame.Fill);
            Root.Add(Frame);
            Points = new TsPointLayer { name = "points" };
            Root.Add(Points);
            var all = MediaPointRule.All(record);
            for (int i = 0; i < all.Count; i++)
            {
                var (point, home) = all[i];
                if (MediaPointRule.Where(point, home) != MediaPointRule.Place.Rect) continue;
                string address = MediaPointRule.PrefixOf(home) + ":" + point.id;
                Points.Point(i + 1, () => PointTapped?.Invoke(address));
                Points.Box(_addresses.Count, MediaPointRule.RectOf(point));
                _addresses.Add(address);
            }
        }

        public float Aspect => Picture != null && Picture.height > 0 ? (float)Picture.width / Picture.height : 0f;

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

        public void Choose(string address)
        {
            Points.Choose(_addresses.IndexOf(address));
        }

        public void SeeThrough(float amount)
        {
            float shown = 1f - Mathf.Clamp01(amount);
            TsMediaFrame.Through(Frame, shown);
            TsMediaFrame.Through(Fill, shown);
        }

        private void Place() => Points.OnPicture(new Rect((Shape.Size.x - Shape.Picture.x) / 2f, (Shape.Size.y - Shape.Picture.y) / 2f, Shape.Picture.x, Shape.Picture.y));
    }
}
