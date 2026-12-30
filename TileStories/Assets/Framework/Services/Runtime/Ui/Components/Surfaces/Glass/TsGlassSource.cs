// The world behind the glass: a picture, its blurred copies.
// Shows a picture in place and keeps one blurred copy per blur token for the level-1 faces over it;
// Blurry shows the copy blurred by BlurToken itself, Covers fits the picture to cover the box (the item page's full ground on the flat wall, MD-321; U-WC2-6b).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsGlassSource : VisualElement
    {
        public const string Block = "ts-glass-source";
        public const string ShaderPath = "TileStories/Ui/Glass/GlassBlur";
        private const int CopyPass = 0, HalvePass = 1, BlurPass = 2, FacePass = 3;
        private static readonly int PlaceId = Shader.PropertyToID("_Place"), GradeId = Shader.PropertyToID("_Grade"), BlurId = Shader.PropertyToID("_Blur"),
            FaceId = Shader.PropertyToID("_Face"), Face2Id = Shader.PropertyToID("_Face2");

        private Texture _world;
        private Vector4 _place = new(1f, 1f, 0f, 0f);
        private Vector4 _grade = new(1f, 1f, 1f, 0f);
        private RenderTexture _sharp;
        private readonly Dictionary<string, RenderTexture> _blurred = new();
        private readonly Dictionary<string, RenderTexture> _faced = new();
        private readonly List<RenderTexture> _retired = new();
        private Material _material;
        private Color32[] _ground;
        private int _groundW, _groundH;

        public event Action Blurred;
        public int PassesLastBlur { get; private set; }
        public int BlurCount { get; private set; }
        public Texture Sharp => _sharp;

        public TsGlassSource()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            RegisterCallback<GeometryChangedEvent>(_ => Render());
            RegisterCallback<CustomStyleResolvedEvent>(_ => Render());
            RegisterCallback<DetachFromPanelEvent>(_ => Release());
        }

        public static TsGlassSource Under(VisualElement from)
        {
            for (var e = from?.parent; e != null; e = e.parent)
                foreach (var child in e.hierarchy.Children())
                    if (child is TsGlassSource source) return source;
            return App != null && App.panel != null ? App : null;
        }

        public static TsGlassSource App
        {
            get => _app;
            set { _app = value; AppChanged?.Invoke(); }
        }

        public static event Action AppChanged;
        private static TsGlassSource _app;

        public static void ResetStaticState()
        {
            _app = null;
            AppChanged = null;
        }

        public bool Hidden { get => ClassListContains(Block + "--hidden"); set => EnableInClassList(Block + "--hidden", value); }

        public bool Blurry { get; set; }

        public bool Covers { get; set; }

        public string BlurToken { get; set; } = SurfaceRule.GlassBlur;

        public static Vector4 Cover(float boxW, float boxH, float pictureW, float pictureH)
        {
            if (boxW <= 0f || boxH <= 0f || pictureW <= 0f || pictureH <= 0f) return new Vector4(1f, 1f, 0f, 0f);
            float box = boxW / boxH, picture = pictureW / pictureH;
            float sx = picture > box ? box / picture : 1f, sy = picture > box ? 1f : picture / box;
            return new Vector4(sx, sy, (1f - sx) / 2f, (1f - sy) / 2f);
        }

        public bool HasWorld => _world != null;

        // The wall's average colour, kept when the picture goes (AR: the camera is not fed to the glass yet, U-AR-BLUR): a face over this
        // source with no picture takes it as its ground, so VolumeRule.Seen gives the token's glass as it reads over the wall (U-KIT-LAYERS W4)
        public Color? GroundGuess { get; private set; }

        // the guess from a picture of the wall that is not shown (a tiny copy, read once per picture)
        public void Guess(Texture wall)
        {
            if (wall == null || wall == _guessed) return;
            _guessed = wall;
            var rt = RenderTexture.GetTemporary(8, 8, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(wall, rt);
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var read = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, 8, 8), 0, 0, false);
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(rt);
            GroundGuess = Average(read.GetPixels32());
            UnityEngine.Object.DestroyImmediate(read);
            Blurred?.Invoke(); // the faces over it repaint on their new ground
        }

        private Texture _guessed;

        private static Color Average(Color32[] cells)
        {
            float r = 0f, g = 0f, b = 0f;
            foreach (var c in cells) { r += c.r; g += c.g; b += c.b; }
            int n = Mathf.Max(1, cells.Length);
            return ThemeColour.Rgb(r / n / 255f, g / n / 255f, b / n / 255f);
        }

        public void Clear()
        {
            if (_world == null) return;
            _world = null;
            style.backgroundImage = StyleKeyword.Null;
            Release();
            Blurred?.Invoke();
        }

        public void Show(Texture world, Vector4 place, Vector4 grade)
        {
            _world = world;
            _place = place;
            _grade = grade;
            Render();
        }

        public Color? GroundAt(Rect world)
        {
            if (_ground == null || worldBound.width < 1f || worldBound.height < 1f) return null;
            int x0 = Cell(world.xMin - worldBound.xMin, worldBound.width, _groundW), x1 = Cell(world.xMax - worldBound.xMin, worldBound.width, _groundW);
            int y0 = Cell(worldBound.yMax - world.yMax, worldBound.height, _groundH), y1 = Cell(worldBound.yMax - world.yMin, worldBound.height, _groundH);
            float r = 0f, g = 0f, b = 0f;
            int n = 0;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++, n++)
                {
                    var c = _ground[y * _groundW + x];
                    r += c.r; g += c.g; b += c.b;
                }
            return ThemeColour.Rgb(r / n / 255f, g / n / 255f, b / n / 255f);
        }

        private static int Cell(float at, float across, int cells) => Mathf.Clamp(Mathf.FloorToInt(at / across * cells), 0, cells - 1);

        public Texture BlurredFor(string token) => _blurred.TryGetValue(token, out var rt) ? rt : null;

        public Texture GroundFor(string token) => BlurredFor(token) ?? _sharp;
        public int BlurredCount => _blurred.Count;

        public Texture FacedFor(string token, Color face)
        {
            if (!(GroundFor(token) is RenderTexture blurred)) return null;
            string key = token + "|" + ColorUtility.ToHtmlStringRGBA(face);
            if (_faced.TryGetValue(key, out var done) && done.width == blurred.width && done.height == blurred.height) return done;
            done = Sized(done, blurred.width, blurred.height);
            _material.SetVector(FaceId, new Vector4(face.r, face.g, face.b, face.a));
            _material.SetVector(Face2Id, new Vector4(QualitySettings.activeColorSpace == ColorSpace.Linear ? 1f : 0f, 0f, 0f, 0f));
            Graphics.Blit(blurred, done, _material, FacePass);
            _faced[key] = done;
            return done;
        }

        public void Render()
        {
            if (_world == null || panel == null || !ThemeController.TryResolverFor(this, out var theme)) return;
            float ppp = panel.scaledPixelsPerPoint;
            int w = Mathf.RoundToInt(layout.width * ppp), h = Mathf.RoundToInt(layout.height * ppp);
            if (w < 2 || h < 2) return;
            _material ??= new Material(Resources.Load<Shader>(ShaderPath) ?? throw new InvalidOperationException("no glass shader at Resources/" + ShaderPath));
            _sharp = Sized(_sharp, w, h);
            _material.SetVector(PlaceId, Covers ? Cover(layout.width, layout.height, _world.width, _world.height) : _place);
            _material.SetVector(GradeId, _grade);
            Graphics.Blit(_world, _sharp, _material, CopyPass);
            style.backgroundImage = Background.FromRenderTexture(_sharp);
            theme.TryNumber(SurfaceRule.Saturate, out float saturate);
            int passes = 1;
            if ((theme.TryPixels(BlurToken, out float sigma) || theme.TryNumber(BlurToken, out sigma)) && sigma > 0f) passes += Blur(BlurToken, GlassBlurRule.Plan(sigma, ppp), saturate <= 0f ? 1f : saturate);
            else if (_blurred.Remove(BlurToken, out var none)) Free(none);
            Retire();
            if (Blurry && _blurred.TryGetValue(BlurToken, out var soft)) style.backgroundImage = Background.FromRenderTexture(soft);
            ReadGround();
            PassesLastBlur = passes;
            BlurCount++;
            Blurred?.Invoke();
        }

        private int Blur(string token, GlassBlurPlan plan, float saturate)
        {
            RenderTexture from = _sharp;
            var temps = new List<RenderTexture>();
            for (int i = 0; i < plan.Halvings; i++)
            {
                var half = RenderTexture.GetTemporary(Mathf.Max(1, from.width / 2), Mathf.Max(1, from.height / 2), 0, RenderTextureFormat.ARGB32);
                half.filterMode = FilterMode.Bilinear;
                Graphics.Blit(from, half, _material, HalvePass);
                temps.Add(half);
                from = half;
            }
            var across = RenderTexture.GetTemporary(from.width, from.height, 0, RenderTextureFormat.ARGB32);
            across.filterMode = FilterMode.Bilinear;
            _material.SetVector(BlurId, new Vector4(1f, 0f, plan.Sigma, 1f));
            Graphics.Blit(from, across, _material, BlurPass);
            _blurred.TryGetValue(token, out var done);
            done = Sized(done, from.width, from.height);
            _material.SetVector(BlurId, new Vector4(0f, 1f, plan.Sigma, saturate));
            Graphics.Blit(across, done, _material, BlurPass);
            _blurred[token] = done;
            RenderTexture.ReleaseTemporary(across);
            foreach (var t in temps) RenderTexture.ReleaseTemporary(t);
            return plan.Passes;
        }

        private void Retire()
        {
            if (_faced.Count == 0) return;
            var old = new List<RenderTexture>(_faced.Values);
            _faced.Clear();
            _retired.AddRange(old);
            schedule.Execute(() =>
            {
                foreach (var rt in old)
                    if (_retired.Remove(rt)) Free(rt);
            }).ExecuteLater(1);
        }

        private void ReadGround()
        {
            if (!_blurred.TryGetValue(SurfaceRule.GlassBlur, out var rt)) rt = _sharp;
            if (rt == null) { _ground = null; return; }
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var read = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            read.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0, false);
            RenderTexture.active = was;
            _ground = read.GetPixels32();
            _groundW = rt.width;
            _groundH = rt.height;
            GroundGuess = Average(_ground);
            UnityEngine.Object.DestroyImmediate(read);
        }

        private static RenderTexture Sized(RenderTexture rt, int w, int h)
        {
            if (rt != null && rt.width == w && rt.height == h) return rt;
            if (rt != null) { rt.Release(); UnityEngine.Object.DestroyImmediate(rt); }
            var made = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "glass" };
            made.Create();
            return made;
        }

        private static void Free(RenderTexture rt)
        {
            rt.Release();
            UnityEngine.Object.DestroyImmediate(rt);
        }

        private void Release()
        {
            if (_sharp != null) { _sharp.Release(); UnityEngine.Object.DestroyImmediate(_sharp); _sharp = null; }
            foreach (var rt in _blurred.Values) Free(rt);
            _blurred.Clear();
            foreach (var rt in _faced.Values) Free(rt);
            _faced.Clear();
            foreach (var rt in _retired) Free(rt);
            _retired.Clear();
            if (_material != null) UnityEngine.Object.DestroyImmediate(_material);
            _material = null;
        }
    }
}
