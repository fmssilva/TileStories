using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Stamp: one place of the visitor's collection, collected or still an empty slot.
    // The Stamp (the Lab's components/lists.js "stamp"): a square tile of the wall. Collected: the place's picture in full, the accent
    // frame and the check seal at its corner (Collected shows: Seal, or the frame alone); a stamp with no picture shows its glyph in the
    // accent. Not yet: the slot with the category's symbol. Sizes s (a thumb), m (fills its cell), l (Collect's hero). Playful's
    // collected stamp is a sticker at rest on the badge tilt (--ts-tilt-badge, set here: USS has no calc for a negative angle).
    [UxmlElement]
    public partial class TsStamp : VisualElement
    {
        public const string Block = "ts-stamp";
        public static readonly string[] Sizes = { "s", "m", "l" };
        private static readonly CustomStyleProperty<float> Tilt = new("--stamp-tilt");
        // Each size's width in thumbs (m fills its cell); every stamp is square
        private static float SmallThumbs => KitTheme.Number("--ts-stamp-small-thumbs");
        private static float LargeThumbs => KitTheme.Number("--ts-stamp-large-thumbs");
        private float _thumbPx;

        private readonly TsIcon _glyph = new("sparkles") { name = "glyph" };
        private readonly VisualElement _seal = new() { name = "seal", pickingMode = PickingMode.Ignore };
        private string _size = "m";

        public TsStamp() : this(false, "sparkles") { }

        public TsStamp(bool collected, string symbol, Texture2D picture = null, string size = "m")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Add(TsParts.Frame());
            _glyph.AddToClassList(Block + "__glyph");
            Add(_glyph);
            _seal.AddToClassList(Block + "__seal");
            _seal.Add(TsParts.Frame());
            _seal.Add(new TsIcon("check"));
            Add(_seal);
            Symbol = symbol;
            Picture = picture;
            Size = size;
            Collected = collected;
            RegisterCallback<CustomStyleResolvedEvent>(OnTokens);
            RegisterCallback<GeometryChangedEvent>(_ => Square());
        }

        [UxmlAttribute] public bool Collected { get => ClassListContains(Block + "--got"); set { EnableInClassList(Block + "--got", value); ShowGlyph(); } }
        [UxmlAttribute] public string Symbol { get => _glyph.Key; set => _glyph.Key = value; }
        [UxmlAttribute] public string Size { get => _size; set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Modifier(this, Block, Sizes, _size); } }

        private Texture2D _picture;
        [UxmlAttribute] public Texture2D Picture { get => _picture; set { _picture = value; style.backgroundImage = value; ShowGlyph(); } }

        // The frame alone, no seal (Collected shows: Frame)
        [UxmlAttribute] public bool FrameOnly { get => ClassListContains(Block + "--seal-frame"); set => EnableInClassList(Block + "--seal-frame", value); }

        // Turn the sticker by its look's tilt token (degrees, the other way round; 0 where the look sets none) and size it in thumbs
        private void OnTokens(CustomStyleResolvedEvent e)
        {
            var turn = new Rotate(Angle.Degrees(e.customStyle.TryGetValue(Tilt, out float deg) ? -deg : 0f));
            style.rotate = turn;
            // - a length token is read through the look's resolver (a custom property reads numbers only)
            _thumbPx = ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels("--ts-thumb-size", out float px) ? px : 0f;
            Square();
        }

        // s and l: a width in thumbs; m: its cell's width; the height always the width
        private void Square()
        {
            float side = _size == "m" ? resolvedStyle.width : _thumbPx * (_size == "l" ? LargeThumbs : SmallThumbs);
            if (side <= 0f || float.IsNaN(side)) return;
            if (_size != "m") style.width = side;
            if (Mathf.Abs(resolvedStyle.height - side) > 0.5f) style.height = side;
        }

        // A collected stamp with a picture hides its glyph; a slot, or one with no picture, shows it
        private void ShowGlyph() => _glyph.EnableInClassList(Block + "__glyph--hidden", Collected && _picture != null);
    }
}
