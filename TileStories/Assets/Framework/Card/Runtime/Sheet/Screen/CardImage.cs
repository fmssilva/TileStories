// One picture on the card: the kit's plain media frame.
// Loads lazily in Show through the block's media scope, only a path MediaPathRule accepts; Fit cover / contain / stretch.
// card-image, card-image__picture and card-image--unavailable stay on it: the show marks, motion and region maths read them.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CardImage
    {
        public TsMediaFrame Frame { get; }
        public VisualElement Root => Frame;
        public VisualElement Picture { get; }
        public TsText Unavailable { get; }

        public Texture2D Texture { get; private set; }
        public string Path { get; private set; } = "";
        public float Aspect => Texture != null && Texture.height > 0 ? (float)Texture.width / Texture.height : 1f;

        public static System.Collections.Generic.List<VisualElement> FramesIn(VisualElement slot) =>
            slot.Query<VisualElement>().Where(e => e.ClassListContains("card-image") || e.ClassListContains(TsMediaTile.Block)).ToList();

        public CardImage(string modifierClass = null, string fit = "cover", bool flush = false)
        {
            Frame = new TsMediaFrame { Plain = true, Fit = fit, Flush = flush };
            Frame.AddToClassList("card-image");
            if (modifierClass != null) Frame.AddToClassList(modifierClass);
            Picture = Frame.PlainPicture;
            Picture.AddToClassList("card-image__picture");
            Unavailable = Frame.Unavailable;
            Unavailable.AddToClassList("card-image__unavailable");
            Clear(null);
        }

        public bool Show(IMediaSource media, string path, CardStrings strings)
        {
            Path = (path ?? "").Trim();
            Texture = MediaPathRule.IsValid(Path, MediaKind.Image) ? media?.Load<Texture2D>(Path) : null;
            if (Texture == null)
            {
                Clear(strings);
                return false;
            }
            Picture.style.backgroundImage = new StyleBackground(Texture);
            Mark(false);
            Unavailable.Words = "";
            return true;
        }

        public void Clear(CardStrings strings)
        {
            Texture = null;
            Picture.style.backgroundImage = StyleKeyword.None;
            Mark(true);
            Unavailable.Words = strings?.Get(CardStrings.Keys.MediaUnavailable) ?? "";
        }

        private void Mark(bool missing)
        {
            Frame.Missing = missing;
            Frame.EnableInClassList("card-image--unavailable", missing);
        }
    }
}
