using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    // The item page's then and now (md-07; MD-110, 581): the kit's compare frame (TsCompare, AT-171) with the record's then and now
    // pictures and years, sized to the stage by the then picture's proportion (ItemFrameRule). Plain C#: the page adds Root.
    public sealed class ThenNowPiece
    {
        public TsCompare Root { get; }
        public float Position => Root.Position;
        public string Mode => Root.Mode;
        public Texture2D ThenPicture { get; }

        public event Action<float> Moved;

        public ThenNowPiece(Texture2D then, Texture2D now, string thenYear, string nowYear)
        {
            ThenPicture = then;
            Root = new TsCompare { name = "md-thennow" };
            Root.SetPictures(then, now);
            Root.SetTags(thenYear, nowYear);
            Root.Moved += at => Moved?.Invoke(at);
        }

        // Size the piece: the stage's width, the then picture's proportion (ItemFrameRule)
        public void Fit(float width, float tallest)
        {
            float aspect = ThenPicture != null && ThenPicture.height > 0 ? (float)ThenPicture.width / ThenPicture.height : 0f;
            var shape = ItemFrameRule.Of(aspect, width, tallest);
            Root.style.width = shape.Size.x;
            Root.style.height = shape.Size.y;
        }

        public void Use(string mode, float position) => Root.Use(mode, position);
    }
}
