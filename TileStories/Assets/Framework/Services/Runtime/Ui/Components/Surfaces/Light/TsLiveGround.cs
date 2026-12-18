using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Live ground's layer (AT-247, V11): LiveGroundRule's soft blobs drawn as baked pictures (each blob's radial stops in the theme's
    // colours, clipped to its corners and blurred once, as the mockup's CSS filter), moved by the rule every tick, under the frost
    // (--ts-live-frost). Fills its surface, clipped to the surface's corners; TsLight owns it (Live) and ticks it in the light's one time.
    public sealed class TsLiveGround : VisualElement
    {
        public const string Block = "ts-live-ground", BlobClass = Block + "__blob", FrostClass = Block + "__frost";
        // Picture points per pt: the blobs are soft, half a point per pixel holds them
        private const float Res = 0.5f;

        private readonly VisualElement _field = new() { name = "live-ground-field", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _frost = new() { name = "live-ground-frost", pickingMode = PickingMode.Ignore };
        private readonly List<VisualElement> _blobs = new();
        private readonly List<Texture2D> _pictures = new();
        private string _painted = "";

        public int Form { get; private set; } = -1;
        public float Seconds { get; private set; }
        public IReadOnlyList<VisualElement> Blobs => _blobs;

        public TsLiveGround()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            // - laid over the whole surface, clipped to it: Surfaces.uss (.ts-live-ground)
            _field.style.position = Position.Absolute;
            Add(_field);
            _frost.AddToClassList(FrostClass);
            Add(_frost);
            RegisterCallback<GeometryChangedEvent>(_ => Place());
            RegisterCallback<AttachToPanelEvent>(_ => Paint());
            RegisterCallback<DetachFromPanelEvent>(_ => Free());
        }

        // Bake the blobs again in the theme the ground sits under now (a mode or look switch; nothing found = no blobs)
        public void Paint()
        {
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            int form = theme.TryNumber(LiveGroundRule.GroundToken, out float f) && f >= 0.5f ? LiveGroundRule.Cloud : LiveGroundRule.Lights;
            var blobs = LiveGroundRule.BlobsOf(form);
            var colours = new List<Color[]>();
            float seen = theme.TryNumber(LiveGroundRule.SeenToken, out float k) ? k : 0f;
            bool light = !theme.TryColour("--ts-glass-panel", out var face) || face.r * 0.2126f + face.g * 0.7152f + face.b * 0.0722f > 0.5f;
            var key = new System.Text.StringBuilder(form + "|" + seen + "|" + light);
            foreach (var b in blobs)
            {
                var c = new Color[b.Stops.Length];
                for (int i = 0; i < c.Length; i++)
                {
                    c[i] = theme.TryColour(b.Stops[i].Token, out var col) ? col : default;
                    key.Append('|').Append(ColorUtility.ToHtmlStringRGBA(c[i]));
                }
                colours.Add(c);
            }
            if (key.ToString() == _painted) return;
            _painted = key.ToString();
            Free();
            Form = form;
            for (int i = 0; i < blobs.Count; i++)
            {
                var pic = Bake(blobs[i], colours[i], seen, light);
                _pictures.Add(pic);
                var e = new VisualElement { name = "live-blob-" + i, pickingMode = PickingMode.Ignore };
                e.AddToClassList(BlobClass);
                e.style.position = Position.Absolute;
                e.style.backgroundImage = pic;
                e.style.transformOrigin = new TransformOrigin(Length.Percent(50f), Length.Percent(50f));
                _field.Add(e);
                _blobs.Add(e);
            }
            Place();
            Pose(Seconds);
        }

        private void Free()
        {
            foreach (var e in _blobs) e.RemoveFromHierarchy();
            _blobs.Clear();
            foreach (var t in _pictures) if (t != null) Object.DestroyImmediate(t);
            _pictures.Clear();
            _painted = "";
        }

        // The field reaches the rule's outset past the surface; each blob's box (its blur's margin round it) in that field
        private void Place()
        {
            var r = layout;
            if (float.IsNaN(r.width) || r.width <= 0f || Form < 0) return;
            float o = LiveGroundRule.Outset(Form), gw = r.width + 2f * o, gh = r.height + 2f * o;
            _field.style.left = _field.style.top = -o;
            _field.style.width = gw;
            _field.style.height = gh;
            var blobs = LiveGroundRule.BlobsOf(Form);
            for (int i = 0; i < _blobs.Count && i < blobs.Count; i++)
            {
                var box = LiveGroundRule.Box(blobs[i], gw, gh);
                float m = Margin(blobs[i]);
                var s = _blobs[i].style;
                s.left = box.x - m;
                s.top = box.y - m;
                s.width = box.width + 2f * m;
                s.height = box.height + 2f * m;
            }
        }

        // The blobs where the cycle stands `seconds` in
        public void Pose(float seconds)
        {
            Seconds = seconds;
            if (Form < 0) return;
            float cycle = LiveStateRule.LightsCycleS;
            var blobs = LiveGroundRule.BlobsOf(Form);
            for (int i = 0; i < _blobs.Count && i < blobs.Count; i++)
            {
                var p = LiveGroundRule.At(blobs[i], seconds, cycle);
                var s = _blobs[i].style;
                s.translate = new Translate(p.X, p.Y);
                s.rotate = new Rotate(p.Rotate);
                s.scale = new Scale(new Vector2(p.ScaleX, p.ScaleY));
            }
        }

        // The blur's reach past the blob's box (3 sigma; CSS blur(r) = a gaussian of deviation r)
        private static float Margin(LiveGroundRule.Blob b) => 3f * b.Blur;

        // One blob as a picture: its radial stops (premultiplied, as CSS), clipped to its corners, blurred, in straight alpha on the look's
        // seen curve (LiveGroundRule.Seen)
        private static Texture2D Bake(LiveGroundRule.Blob b, Color[] colours, float seen, bool lightFace)
        {
            float m = Margin(b);
            int w = Mathf.Max(2, Mathf.CeilToInt((b.Width + 2f * m) * Res)), h = Mathf.Max(2, Mathf.CeilToInt((b.Height + 2f * m) * Res));
            var px = new Vector4[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float bx = (x + 0.5f) / Res - m, by = (y + 0.5f) / Res - m;
                if (!LiveGroundRule.Inside(b, bx, by)) continue;
                px[y * w + x] = StopAt(b, colours, LiveGroundRule.Radius(b, bx, by));
            }
            float sigma = b.Blur * Res;
            px = Blur(px, w, h, sigma, true);
            px = Blur(px, w, h, sigma, false);
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "live-blob", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
            var outPx = new Color32[w * h];
            for (int i = 0; i < px.Length; i++)
            {
                var v = px[i];
                float a = Mathf.Clamp01(v.w), shown = LiveGroundRule.Seen(a, seen, lightFace);
                outPx[(h - 1 - i / w) * w + i % w] = a <= 0.0001f ? default(Color32)
                    : new Color(Mathf.Clamp01(v.x / a), Mathf.Clamp01(v.y / a), Mathf.Clamp01(v.z / a), shown);
            }
            tex.SetPixels32(outPx);
            tex.Apply(false, true);
            return tex;
        }

        // Premultiplied colour at the radial share `r`: between the stops, then to clear at the edge (1)
        private static Vector4 StopAt(LiveGroundRule.Blob b, Color[] c, float r)
        {
            if (r >= 1f) return Vector4.zero;
            var stops = b.Stops;
            int n = stops.Length;
            for (int i = 0; i < n; i++)
            {
                float at = stops[i].At, next = i + 1 < n ? stops[i + 1].At : 1f;
                if (r > next) continue;
                if (r <= at) return Pre(c[i]);
                var to = i + 1 < n ? Pre(c[i + 1]) : Vector4.zero;
                return Vector4.Lerp(Pre(c[i]), to, (r - at) / Mathf.Max(1e-5f, next - at));
            }
            return Vector4.zero;
        }

        private static Vector4 Pre(Color c) => new(c.r * c.a, c.g * c.a, c.b * c.a, c.a);

        private static Vector4[] Blur(Vector4[] src, int w, int h, float sigma, bool across)
        {
            if (sigma < 0.3f) return src;
            int k = Mathf.CeilToInt(3f * sigma);
            var weights = new float[2 * k + 1];
            float sum = 0f;
            for (int i = -k; i <= k; i++) sum += weights[i + k] = Mathf.Exp(-(i * i) / (2f * sigma * sigma));
            for (int i = 0; i < weights.Length; i++) weights[i] /= sum;
            var dst = new Vector4[src.Length];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var acc = Vector4.zero;
                for (int i = -k; i <= k; i++)
                {
                    int sx = across ? x + i : x, sy = across ? y : y + i;
                    if (sx < 0 || sy < 0 || sx >= w || sy >= h) continue;
                    acc += src[sy * w + sx] * weights[i + k];
                }
                dst[y * w + x] = acc;
            }
            return dst;
        }
    }
}
