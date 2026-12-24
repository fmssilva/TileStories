// The Divider: the kit's one line between things, across or down.
// Level 2 (AT-261/272): track and rail wear one look, --ts-divider*. Light (U-KIT-TOPBAR, across only): a hair with a glow, strongest at the centre,
// gone at the ends (--ts-line-light*; LightTokens is its owner list); the seam of TsTopBar.Filters.
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsDivider : VisualElement
    {
        public const string Block = "ts-divider";
        public const string Track = "track", Rail = "rail", Light = "light";
        public static readonly string[] Forms = { Track, Rail, Light };
        public const string LightInk = "--ts-line-light", LightGlow = "--ts-line-light-glow", LightWidth = "--ts-line-light-width",
            LightGlowWidth = "--ts-line-light-glow-width", LightFade = "--ts-line-light-fade";
        public static readonly string[] LightTokens = { LightInk, LightGlow, LightWidth, LightGlowWidth, LightFade };
        private static readonly string[] Ways = { "across", "down" };
        private string _form = Track;

        public TsDivider() : this(Track) { }

        public TsDivider(string form, bool down = false)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
            RegisterCallback<CustomStyleResolvedEvent>(_ => Size());
            RegisterCallback<AttachToPanelEvent>(_ => Size());
            Form = form;
            Down = down;
        }

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : Track; TsParts.Modifier(this, Block, Forms, _form); Size(); } }
        [UxmlAttribute] public bool Down { get => ClassListContains(Block + "--down"); set { TsParts.Modifier(this, Block, Ways, value ? "down" : "across"); Size(); } }

        public float Drawn { get; private set; }
        private bool _sized, _none;

        private void Size()
        {
            bool none = _form == Light && Down;
            if (none != _none)
            {
                style.width = none ? 0f : StyleKeyword.Null;
                _none = none;
            }
            if (!none && _form == Light && ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(LightGlowWidth, out float glow))
            {
                if (!_sized || Mathf.Abs(style.height.value.value - glow) > 0.01f) style.height = glow;
                _sized = true;
            }
            else if (_sized && (none || _form != Light))
            {
                style.height = StyleKeyword.Null;
                _sized = false;
            }
            MarkDirtyRepaint();
        }

        private void Paint(MeshGenerationContext mgc)
        {
            Drawn = 0f;
            if (_form != Light || Down || !ThemeController.TryResolverFor(this, out var theme)) return;
            if (!theme.TryColour(LightInk, out var ink)) { theme.Missing(LightInk); return; }
            if (!theme.TryColour(LightGlow, out var glow)) { theme.Missing(LightGlow); return; }
            if (!theme.TryPixels(LightWidth, out float line)) { theme.Missing(LightWidth); return; }
            if (!theme.TryPixels(LightGlowWidth, out float halo)) { theme.Missing(LightGlowWidth); return; }
            if (!theme.TryStops(LightFade, out var fade) || fade.stops == null || fade.stops.Count < 2) { theme.Missing(LightFade); return; }
            float w = contentRect.width, h = contentRect.height;
            if (float.IsNaN(w) || w < 1f || float.IsNaN(h)) return;
            var shape = fade.stops.ToArray();
            var at = shape.Select(v => Mathf.Clamp01(v.x)).Distinct().OrderBy(x => x).ToList();
            float mid = h / 2f;
            halo = Mathf.Max(halo, line) / 2f;
            var rows = new[] { (mid - halo, glow, 0f), (mid, glow, 1f), (mid + halo, glow, 0f), (mid - line / 2f, ink, 1f), (mid + line / 2f, ink, 1f) };
            int n = at.Count;
            var verts = new Vertex[n * rows.Length];
            for (int i = 0; i < n; i++)
            {
                float a = GlintRule.StopAt(shape, at[i]);
                for (int r = 0; r < rows.Length; r++)
                {
                    var c = rows[r].Item2;
                    c.a *= a * rows[r].Item3;
                    verts[r * n + i] = new Vertex { position = new Vector3(at[i] * w, rows[r].Item1, Vertex.nearZ), tint = c };
                }
            }
            var bands = new[] { (0, 1), (1, 2), (3, 4) };
            var idx = new ushort[bands.Length * (n - 1) * 6];
            int k = 0;
            foreach (var (top, bottom) in bands)
                for (int i = 0; i < n - 1; i++)
                {
                    int a0 = top * n + i, b0 = bottom * n + i;
                    idx[k++] = (ushort)a0; idx[k++] = (ushort)(a0 + 1); idx[k++] = (ushort)(b0 + 1);
                    idx[k++] = (ushort)a0; idx[k++] = (ushort)(b0 + 1); idx[k++] = (ushort)b0;
                }
            var mesh = mgc.Allocate(verts.Length, idx.Length);
            mesh.SetAllVertices(verts);
            mesh.SetAllIndices(idx);
            Drawn = w;
        }
    }
}
