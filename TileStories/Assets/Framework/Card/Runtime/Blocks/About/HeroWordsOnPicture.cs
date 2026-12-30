// How the hero's words stand on its picture.
// Plain C#, owned by HeaderBlockView: a two-layer halo and the tone layer's gradient (HeroWordsRule).
using System.Collections.Generic;
using TileStories.LookKit;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using FontAsset = UnityEngine.TextCore.Text.FontAsset;

namespace TileStories.Card
{
    public sealed class HeroWordsOnPicture
    {
        public const float WordsRatio = 4.5f;
        public const float WorkedRatio = 4.75f;
        public const float Ring = 4f;
        public const string NoHaloClass = "card-hero--no-halo";
        public const string HaloLayerClass = "card-hero__halo-layer";
        public const string HaloClass = "card-hero__halo";
        public const string BareClass = "card-hero__title";
        public const float HaloReach = 0.375f;
        private static readonly CustomStyleProperty<FontAsset> DisplayFace = new("--ts-font-display");
        private static readonly CustomStyleProperty<FontAsset> DisplayHalo = new("--ts-font-display-halo");
        private static readonly CustomStyleProperty<FontAsset> BodyHalo = new("--ts-font-body-halo");

        public VisualElement Layer { get; }
        public TonePainter Painter { get; }
        public VisualElement HaloLayer { get; }
        public IReadOnlyList<Label> HaloLabels => _shownHalo;
        public string Mode { get; private set; } = HeroWordsRule.ToneHalo;
        public float Strength { get; private set; } = 1f;
        public bool ReadsPicture { get; private set; }
        public PictureLuminance Luminance { get; private set; }
        public IReadOnlyList<Ink> Inks => _inks;

        private readonly List<Ink> _inks = new();
        private readonly List<Label> _words = new();
        private readonly List<Label> _halo = new();
        private readonly List<Label> _shownHalo = new();
        private Vector2 _restAnchor;

        public HeroWordsOnPicture(VisualElement layer)
        {
            Layer = layer;
            Painter = new TonePainter();
            layer.AddManipulator(Painter);
            HaloLayer = new VisualElement { name = "card-hero-halo", pickingMode = PickingMode.Ignore };
            HaloLayer.AddToClassList(HaloLayerClass);
            layer.Add(HaloLayer);
        }

        public float Risen { get; private set; }

        public void Fit(string mode, float spread, VisualElement hero, IEnumerable<VisualElement> wordRoots, CardImage picture,
            VisualElement media, VisualElement frame, string motion, bool loopStill, float overflow, float rise)
        {
            Mode = HeroWordsRule.Of(mode);
            bool halo = HeroWordsRule.HasHalo(Mode);
            hero.EnableInClassList(NoHaloClass, !halo);
            _inks.Clear();
            _words.Clear();
            foreach (var root in wordRoots)
            {
                InkRects.Collect(root, Layer, _inks);
                InkRects.ShownLabels(root, _words);
            }
            _words.RemoveAll(w => w.ClassListContains(BareClass));
            for (int i = 0; i < _inks.Count; i++)
                _inks[i] = new Ink(new Rect(_inks[i].Rect.x, _inks[i].Rect.y - rise, _inks[i].Rect.width, _inks[i].Rect.height), _inks[i].Colour, _inks[i].IsWord);
            Rise(rise);
            // the halo round the words is the kit's (TsText On = "picture", HeaderBlockView.DressWords): no second, mirrored halo here
            LayHalo(false);
            var box = Layer.contentRect;
            if (_inks.Count == 0 || !(box.width > 0f) || !ThemeController.TryResolverFor(Layer, out var theme) || !theme.TryColour(KitTheme.HeroScrim, out Color colour))
            {
                Painter.Options = null;
                return;
            }
            colour.a = 1f;
            var words = _inks[0].Rect;
            foreach (var ink in _inks) words = Rect.MinMaxRect(Mathf.Min(words.xMin, ink.Rect.xMin), Mathf.Min(words.yMin, ink.Rect.yMin),
                Mathf.Max(words.xMax, ink.Rect.xMax), Mathf.Max(words.yMax, ink.Rect.yMax));
            var layer = HeroWordsRule.Layer(Mode, box.width, box.yMin, words, colour, spread);
            if (layer == null)
            {
                Strength = 0f;
                ReadsPicture = false;
                Painter.Options = null;
                return;
            }
            layer.Strength = StrengthOver(layer, picture, media, frame, HeroMotionRule.Sweep(motion, loopStill, overflow));
            if (!ReadsPicture) layer.Strength = 1f / Mathf.Max(1e-4f, layer.Peak);
            Strength = layer.Strength;
            _restAnchor = layer.Anchor;
            layer.Anchor = _restAnchor + new Vector2(0f, Risen);
            Painter.Options = layer;
        }

        public void Rise(float rise)
        {
            Risen = float.IsNaN(rise) ? 0f : rise;
            HaloLayer.style.translate = new Translate(0f, Risen);
            var layer = Painter.Options;
            if (layer == null) return;
            layer.Anchor = _restAnchor + new Vector2(0f, Risen);
            Painter.Options = layer;
        }

        private void LayHalo(bool shown)
        {
            _shownHalo.Clear();
            int used = shown ? _words.Count : 0;
            for (int i = 0; i < used; i++)
            {
                if (i == _halo.Count)
                {
                    var made = new Label { pickingMode = PickingMode.Ignore };
                    made.AddToClassList(HaloClass);
                    _halo.Add(made);
                }
                var back = _halo[i];
                Mirror(_words[i], back);
                if (back.parent != HaloLayer) HaloLayer.Add(back);
                _shownHalo.Add(back);
            }
            for (int i = used; i < _halo.Count; i++) _halo[i].RemoveFromHierarchy();
        }

        private void Mirror(Label front, Label back)
        {
            var s = front.resolvedStyle;
            back.text = front.text;
            back.style.unityFontDefinition = HaloFaceOf(s.unityFontDefinition);
            back.style.fontSize = s.fontSize;
            back.style.unityFontStyleAndWeight = s.unityFontStyleAndWeight;
            back.style.letterSpacing = s.letterSpacing;
            back.style.wordSpacing = s.wordSpacing;
            back.style.unityTextAlign = s.unityTextAlign;
            back.style.whiteSpace = s.whiteSpace;
            back.style.textOverflow = s.textOverflow;
            back.style.overflow = s.textOverflow == TextOverflow.Ellipsis ? Overflow.Hidden : Overflow.Visible;
            var box = front.contentRect;
            var min = front.ChangeCoordinatesTo(HaloLayer, box.min);
            bool placed = box.width > 0f && box.height > 0f && !float.IsNaN(min.x);
            back.style.display = placed ? DisplayStyle.Flex : DisplayStyle.None;
            if (!placed) return;
            float reach = HaloReach * s.fontSize;
            back.style.left = min.x - reach;
            back.style.top = min.y - reach;
            back.style.width = box.width + 2f * reach;
            back.style.height = box.height + 2f * reach;
            back.style.paddingLeft = back.style.paddingRight = back.style.paddingTop = back.style.paddingBottom = reach;
        }

        private FontDefinition HaloFaceOf(FontDefinition front)
        {
            var root = HaloLayer;
            while (root != null && !root.ClassListContains("ts-app")) root = root.parent;
            if (root == null) return front;
            var styles = root.customStyle;
            bool display = styles.TryGetValue(DisplayFace, out FontAsset displayFace) && front.fontAsset == displayFace;
            return styles.TryGetValue(display ? DisplayHalo : BodyHalo, out FontAsset twin) && twin != null ? FontDefinition.FromSDFFont(twin) : front;
        }

        private float StrengthOver(ToneOptions layer, CardImage picture, VisualElement media, VisualElement frame,
            (float PanFrom, float PanTo, float ZoomMost) sweep)
        {
            ReadsPicture = false;
            var texture = picture?.Texture;
            var surface = picture?.Picture;
            if (texture == null || surface == null || surface.panel == null) return 1f;
            var box = surface.contentRect;
            if (!(box.width > 0f) || !(box.height > 0f)) return 1f;
            float scale = Mathf.Max(box.width / texture.width, box.height / texture.height);
            var drawn = new Rect((box.width - texture.width * scale) * 0.5f, (box.height - texture.height * scale) * 0.5f, texture.width * scale, texture.height * scale);
            int cellsX = Mathf.Max(1, Mathf.Min(texture.width, Mathf.CeilToInt(drawn.width)));
            int cellsY = Mathf.Max(1, Mathf.Min(texture.height, Mathf.CeilToInt(drawn.height)));
            if (Luminance == null || Luminance.Source != texture || Luminance.Width != cellsX || Luminance.Height != cellsY)
                Luminance = PictureLuminance.Read(texture, cellsX, cellsY);
            if (Luminance == null) return 1f;

            float shadeY = ToneRule.Luminance(layer.Colour), peak = layer.Peak;
            var centre = media.layout.size * 0.5f;
            float most = 0f;
            foreach (var ink in _inks)
            {
                if (!ink.IsWord) continue;
                var r = ink.Rect;
                var ringed = Rect.MinMaxRect(r.xMin - Ring, r.yMin - Ring, r.xMax + Ring, r.yMax + Ring);
                float ground = GroundUnder(ringed, media, frame, surface, drawn, centre, sweep);
                if (float.IsNaN(ground)) continue;
                ReadsPicture = true;
                float needed = ToneRule.NeededAlpha(ground, ToneRule.Luminance(ink.Colour), shadeY, WorkedRatio);
                float stops = float.MaxValue;
                foreach (var corner in new[] { ringed.min, ringed.max, new Vector2(ringed.xMin, ringed.yMax), new Vector2(ringed.xMax, ringed.yMin) })
                    stops = Mathf.Min(stops, ToneRule.StopAlpha(layer.Stops, ToneRule.Distance(layer, corner)));
                most = Mathf.Max(most, ToneRule.StrengthFor(needed, stops, peak));
            }
            return ReadsPicture ? most : 1f;
        }

        private float GroundUnder(Rect rect, VisualElement media, VisualElement frame, VisualElement surface, Rect drawn, Vector2 centre,
            (float PanFrom, float PanTo, float ZoomMost) sweep)
        {
            var min = Layer.ChangeCoordinatesTo(frame, rect.min);
            var max = Layer.ChangeCoordinatesTo(frame, rect.max);
            float xMin = float.MaxValue, yMin = float.MaxValue, xMax = float.MinValue, yMax = float.MinValue;
            foreach (float pan in new[] { sweep.PanFrom, sweep.PanTo })
                foreach (float zoom in new[] { 1f, sweep.ZoomMost })
                    foreach (var p in new[] { min, max })
                    {
                        var m = centre + (p - new Vector2(pan, 0f) - centre) / zoom;
                        xMin = Mathf.Min(xMin, m.x);
                        yMin = Mathf.Min(yMin, m.y);
                        xMax = Mathf.Max(xMax, m.x);
                        yMax = Mathf.Max(yMax, m.y);
                    }
            var a = media.ChangeCoordinatesTo(surface, new Vector2(xMin, yMin)) - drawn.position;
            var b = media.ChangeCoordinatesTo(surface, new Vector2(xMax, yMax)) - drawn.position;
            var uv = Rect.MinMaxRect(Mathf.Min(a.x, b.x) / drawn.width, Mathf.Min(a.y, b.y) / drawn.height,
                Mathf.Max(a.x, b.x) / drawn.width, Mathf.Max(a.y, b.y) / drawn.height);
            return Luminance.MaxIn(uv);
        }
    }
}
