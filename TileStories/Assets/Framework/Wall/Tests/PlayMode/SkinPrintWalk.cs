// One walk for the skin option prints: stage, try, print.
// U-WC2-7b: each open world look (SkinDemo) today and its options in memory (TokenTrial), 4 looks, phone portrait, a print (3 × the phone's points, as a phone's screen) and a close-up (.zoom.png: frame A's gallery and its chosen corner (_chosen) beside FINAL.png, the ghost, the chevron, the squeezed panel, the sight); each print holds no black void in the free area and nothing of the page over the part's own box.
// Frame A staged as FINAL.png: the place's own snapped piece and 2 floats carried by a finger to overlap its corners, sized against it as there, the last one chosen. Shadow, arrows, trail, the figure and the frame's running light are judged in motion on the tablet (§19 R12), not here.
// The fixtures hand it their wall (LivingRoom's flat wall; Panorama for the ghost, which needs depth) and their reset → TestEvidence/rounds/U-WC2-7b/raw.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;
using Object = UnityEngine.Object;

namespace TileStories.Tests
{
    public sealed class SkinPrintWalk
    {
        private static (string, (string, float)[]) O(string name, params (string, float)[] values) => (name, values);

        public static readonly (string Part, (string Name, (string Token, float Value)[] Values)[] Options)[] Sheet =
        {
            ("frame", new[] { O("today") }),
            ("ghost", new[] { O("today"), O("o020", (WorldPiece.GhostToken, 0.2f)), O("o075", (WorldPiece.GhostToken, 0.75f)) }),
            ("edge", new[] { O("today"), O("o025", (EdgeGuideRule.EdgeChevronToken, 0.25f)), O("o085", (EdgeGuideRule.EdgeChevronToken, 0.85f)) }),
            ("squeeze", new[] { O("today"), O("o050", (EdgeGuideRule.SqueezeMinToken, 0.5f)), O("o090", (EdgeGuideRule.SqueezeMinToken, 0.9f)) }),
            ("see", new[] { O("today"), O("o025", (ItemSeeThroughRule.FirstToken, 0.25f)), O("o080", (ItemSeeThroughRule.FirstToken, 0.8f)) }),
        };

        public static readonly (string theme, string mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };
        public const float VoidMost = 0.01f, OverMost = 0.05f, ChevronRoom = 3f, GroupShare = 0.85f, LowShare = 0.05f, HighShare = 0.95f;
        public const int DragSteps = 8;
        // Frame A's floats against the snapped piece's centre, in its widths and heights (FINAL.png: Lisboa over its top right, the chosen Paço over its bottom right; a phone holds 3).
        public static readonly Vector2[] Overlaps = { new(0.5f, -0.6f), new(0.42f, 0.78f) };
        public static readonly float[] FloatWidths = { 0.7f, 0.85f };
        public const int Dark = 10, Scale = 3;

        private readonly Func<WallSession> _session;
        private readonly Func<IEnumerator> _reset, _stage;
        public readonly List<string> Written = new();

        public SkinPrintWalk(Func<WallSession> session, Func<IEnumerator> reset, Func<IEnumerator> stage)
        {
            _session = session;
            _reset = reset;
            _stage = stage;
        }

        private WallSession Session => _session();
        private WorldLayer Layer => WorldLayer.Of(Session);

        public static string Raw
        {
            get
            {
                string to = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-WC2-7b", "raw"));
                Directory.CreateDirectory(to);
                return to;
            }
        }

        public static IEnumerator Until(Func<bool> done, float s = 6f)
        {
            float t = Time.realtimeSinceStartup;
            while (!done() && Time.realtimeSinceStartup - t < s) yield return null;
        }

        public static IEnumerator Wait(float s)
        {
            float t = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t < s) yield return null;
        }

        public IEnumerator Print(string name, float settle, Func<(Rect Zoom, Rect? Own)?> part = null, bool checkVoid = true, Func<Texture2D, string> note = null)
        {
            yield return Wait(settle);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(Scale);
            try
            {
                File.WriteAllBytes(Path.Combine(Raw, name + ".png"), tex.EncodeToPNG());
                var f = ScreenFrame.Of(Camera.main);
                if (note != null) File.WriteAllText(Path.Combine(Raw, name + ".note.txt"), note(tex));
                if (checkVoid)
                {
                    float share = VoidShare(tex, Layer.FreeArea(f), f);
                    Assert.LessOrEqual(share, VoidMost, name + ": the wall fills the free area (" + (share * 100f).ToString("F1") + " % black)");
                }
                var r = part?.Invoke();
                if (r.HasValue)
                {
                    if (r.Value.Own is Rect own) Assert.LessOrEqual(Over(own, f), OverMost, name + ": nothing of the page over the part " + own + " (px), camera " + (Camera.main.orthographic ? "flat" : "perspective"));
                    var z = new Rect(r.Value.Zoom.x * Scale, r.Value.Zoom.y * Scale, r.Value.Zoom.width * Scale, r.Value.Zoom.height * Scale);
                    int x0 = Mathf.Clamp(Mathf.FloorToInt(z.xMin), 0, tex.width - 2), y0 = Mathf.Clamp(Mathf.FloorToInt(z.yMin), 0, tex.height - 2);
                    int x1 = Mathf.Clamp(Mathf.CeilToInt(z.xMax), x0 + 2, tex.width), y1 = Mathf.Clamp(Mathf.CeilToInt(z.yMax), y0 + 2, tex.height);
                    var crop = new Texture2D(x1 - x0, y1 - y0, TextureFormat.RGBA32, false);
                    crop.SetPixels(tex.GetPixels(x0, y0, x1 - x0, y1 - y0));
                    crop.Apply();
                    try { File.WriteAllBytes(Path.Combine(Raw, name + ".zoom.png"), crop.EncodeToPNG()); }
                    finally { Object.Destroy(crop); }
                }
            }
            finally { Object.Destroy(tex); }
            Written.Add(name);
        }

        private static float VoidShare(Texture2D tex, ScreenRect area, ScreenFrame f)
        {
            var px = tex.GetPixels32();
            int dark = 0, all = 0;
            for (double y = area.T; y < area.T + area.H; y += 4)
                for (double x = area.L; x < area.L + area.W; x += 4)
                {
                    var at = f.ToPx(new Vector2((float)x, (float)y)) * Scale;
                    int ix = Mathf.Clamp((int)at.x, 0, tex.width - 1), iy = Mathf.Clamp((int)at.y, 0, tex.height - 1);
                    var c = px[iy * tex.width + ix];
                    all++;
                    if (c.r < Dark && c.g < Dark && c.b < Dark) dark++;
                }
            return all == 0 ? 0f : (float)dark / all;
        }

        public static IEnumerator Contrast(VisualElement root, Action<float> got)
        {
            var f = ScreenFrame.Of(Camera.main);
            var texts = root.Query<TextElement>().ToList().Where(t => !string.IsNullOrWhiteSpace(t.text) && t.resolvedStyle.display == DisplayStyle.Flex && t.resolvedStyle.visibility == Visibility.Visible && t.resolvedStyle.opacity >= 0.1f
                && ScreenFrame.RectOf(t) is ScreenRect r && r.H >= 6 && r.W >= 6).ToList();
            var inks = texts.Select(t => t.resolvedStyle.color).ToList();
            var was = texts.Select(t => t.style.color).ToList();
            foreach (var t in texts) t.style.color = Color.clear;
            yield return null;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture(Scale);
            for (int i = 0; i < texts.Count; i++) texts[i].style.color = was[i];
            float least = float.MaxValue;
            try
            {
                for (int i = 0; i < texts.Count; i++)
                {
                    var r = ScreenFrame.RectOf(texts[i]).Value;
                    Vector2 a = f.ToPx(new Vector2((float)r.L, (float)(r.T + r.H))) * Scale, b = f.ToPx(new Vector2((float)(r.L + r.W), (float)r.T)) * Scale;
                    int x0 = Mathf.Clamp((int)a.x, 0, tex.width - 1), y0 = Mathf.Clamp((int)a.y, 0, tex.height - 1), x1 = Mathf.Clamp((int)b.x, x0 + 1, tex.width), y1 = Mathf.Clamp((int)b.y, y0 + 1, tex.height);
                    var lum = tex.GetPixels(x0, y0, x1 - x0, y1 - y0).Select(Lum).OrderBy(l => l).ToList();
                    if (lum.Count < 20) continue;
                    float mid = lum[lum.Count / 2], ink = inks[i].a * Lum(inks[i]) + (1f - inks[i].a) * mid;
                    float back = ink < mid ? lum[(int)(lum.Count * LowShare)] : lum[(int)(lum.Count * HighShare)];
                    least = Mathf.Min(least, (Mathf.Max(ink, back) + 0.05f) / (Mathf.Min(ink, back) + 0.05f));
                }
            }
            finally { Object.Destroy(tex); }
            got(least == float.MaxValue ? 0f : least);
        }

        private static float Lum(Color c) => 0.2126f * Lin(c.r) + 0.7152f * Lin(c.g) + 0.0722f * Lin(c.b);

        private static float Lin(float c) => c <= 0.04045f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);

        private float Over(Rect partPx, ScreenFrame f)
        {
            Vector2 a = f.ToPt(new Vector2(partPx.xMin, partPx.yMax)), b = f.ToPt(new Vector2(partPx.xMax, partPx.yMin));
            var part = Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
            float area = Mathf.Max(1f, part.width * part.height), most = 0f;
            foreach (var row in Layer.Rows(WorldRow.Top).Concat(Layer.Rows(WorldRow.Dock)))
            {
                var r = new Rect((float)row.L, (float)row.T, (float)row.W, (float)row.H);
                float w = Mathf.Min(part.xMax, r.xMax) - Mathf.Max(part.xMin, r.xMin), h = Mathf.Min(part.yMax, r.yMax) - Mathf.Max(part.yMin, r.yMin);
                if (w > 0f && h > 0f) most = Mathf.Max(most, w * h / area);
            }
            return most;
        }

        public static Rect? Around(IEnumerable<Vector3> world, float pad = 0.35f, float least = 120f)
        {
            var cam = Camera.main;
            var seen = world.Select(w => cam.WorldToScreenPoint(w)).Where(s => s.z > 0f).ToList();
            if (seen.Count == 0) return null;
            float xMin = seen.Min(s => s.x), xMax = seen.Max(s => s.x), yMin = seen.Min(s => s.y), yMax = seen.Max(s => s.y);
            var c = new Vector2((xMin + xMax) / 2f, (yMin + yMax) / 2f);
            float half = Mathf.Max(least, Mathf.Max(xMax - xMin, yMax - yMin) * (1f + pad)) / 2f;
            return new Rect(c.x - half, c.y - half, 2f * half, 2f * half);
        }

        private static (Rect Zoom, Rect? Own)? Both(IEnumerable<Vector3> world, float pad, float least)
        {
            var list = world.ToList();
            var zoom = Around(list, pad, least);
            if (zoom == null) return null;
            var cam = Camera.main;
            var seen = list.Select(w => cam.WorldToScreenPoint(w)).Where(s => s.z > 0f).ToList();
            return (zoom.Value, Rect.MinMaxRect(seen.Min(s => s.x), seen.Min(s => s.y), seen.Max(s => s.x), seen.Max(s => s.y)));
        }

        private static IEnumerable<Vector3> Corners(IEnumerable<WorldPiece> pieces) =>
            pieces.Where(p => p != null).SelectMany(p => p.Body.Body.GetComponentsInChildren<Renderer>()).SelectMany(r =>
            {
                var b = r.bounds;
                return new[] { b.min, b.max, new Vector3(b.min.x, b.max.y, b.min.z), new Vector3(b.max.x, b.min.y, b.max.z) };
            });

        private static (Rect Zoom, Rect? Own)? Corner(WorldPiece piece, float share)
        {
            if (piece == null) return null;
            var cam = Camera.main;
            var b = piece.Body.Renderer.bounds;
            var seen = new[] { b.min, b.max, new Vector3(b.min.x, b.max.y, b.min.z), new Vector3(b.max.x, b.min.y, b.max.z) }.Select(w => cam.WorldToScreenPoint(w)).ToList();
            float xMin = seen.Min(s => s.x), yMax = seen.Max(s => s.y), w = (seen.Max(s => s.x) - xMin) * share;
            return (new Rect(xMin - w * 0.25f, yMax - w * 0.75f, w, w), Rect.MinMaxRect(xMin, seen.Min(s => s.y), seen.Max(s => s.x), yMax));
        }

        private IEnumerator Laid(SkinDemo.Part part)
        {
            for (int i = 0; i < 3; i++) yield return null;
            SkinDemo.Reframe(Session, part);
        }

        private IEnumerator Fit(List<WorldPiece> pieces)
        {
            var flat = Object.FindFirstObjectByType<FlatWallView>();
            var cam = Camera.main;
            if (flat == null || cam == null || !cam.orthographic) yield break;
            var f = ScreenFrame.Of(cam);
            var a = Layer.FreeArea(f);
            var box = pieces.Select(p => p.SeenRect).Aggregate((x, y) => Rect.MinMaxRect(Mathf.Min(x.xMin, y.xMin), Mathf.Min(x.yMin, y.yMin), Mathf.Max(x.xMax, y.xMax), Mathf.Max(x.yMax, y.yMax)));
            float k = Mathf.Min((float)a.W * GroupShare / box.width, (float)a.H * GroupShare / box.height);
            var free = new Vector2((float)(a.L + a.W / 2), (float)(a.T + a.H / 2));
            var screen = new Vector2((float)f.W / 2f, (float)f.H / 2f);
            var c = box.center - (free - screen) / k;
            var half = new Vector2((float)f.W, (float)f.H) / k * FlatWallRule.SpotShare / 2f;
            float px = Screen.height / (float)f.H, depth = cam.nearClipPlane + 1f;
            Vector3 World(Vector2 pt) => cam.ScreenToWorldPoint(new Vector3(pt.x * px, ((float)f.H - pt.y) * px, depth));
            flat.Look(new[] { World(c - half), World(new Vector2(c.x + half.x, c.y - half.y)), World(c + half), World(new Vector2(c.x - half.x, c.y + half.y)) });
            for (int i = 0; i < 3; i++) yield return null;
        }

        private static Rect Seen(GameObject marker)
        {
            var cam = Camera.main;
            var f = ScreenFrame.Of(cam);
            var lo = new Vector2(float.MaxValue, float.MaxValue);
            var hi = new Vector2(float.MinValue, float.MinValue);
            foreach (var r in marker.GetComponentsInChildren<Renderer>())
            {
                var b = r.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var w = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
                    var pt = f.ToPt(WorldLayer.OnScreenPx(cam, w));
                    lo = Vector2.Min(lo, pt);
                    hi = Vector2.Max(hi, pt);
                }
            }
            if (lo.x > hi.x) { var at = f.ToPt(WorldLayer.OnScreenPx(cam, marker.transform.position)); return new Rect(at, Vector2.zero); }
            return Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
        }

        private static WallPanelView Panel => Object.FindObjectsByType<WallPanelView>(FindObjectsSortMode.None).FirstOrDefault(v => v != null && v.Placed);

        public IEnumerator Part(string part, string name, string look)
        {
            yield return _reset();
            yield return _stage();
            string file = part + "_" + name + "__" + look;
            switch (part)
            {
                case "frame":
                {
                    var motion = (ThemeController.Motion, ThemeController.ReduceCut);
                    ThemeController.SetMotion(MotionLevel.Reduced, false);
                    try
                    {
                        SkinDemo.Show(Session, SkinDemo.Part.Frame);
                        yield return Laid(SkinDemo.Part.Frame);
                        int count = SkinDemo.FrameCase.Floats + 1;
                        yield return Until(() => WorldStatesDemo.AtOncePieces.Count == count && WorldStatesDemo.AtOncePieces.All(p => p != null && !p.Flying && !p.Settling), 8f);
                        var pieces = WorldStatesDemo.AtOncePieces.Where(p => p != null).ToList();
                        Assert.AreEqual(count, pieces.Count, look + ": the snapped piece and 2 floats (a phone holds 3, U-WC2-8f2)");
                        var main = pieces.FirstOrDefault(p => p.IsSnapped);
                        Assert.IsNotNull(main, look + ": the place's own snapped piece (snapped: " + string.Join(", ", pieces.Select(p => p.IsSnapped + "/" + p.Floating)) + ")");
                        var floats = pieces.Where(p => p != main).ToList();
                        var cam = Camera.main;
                        for (int i = 0; i < floats.Count && i < FloatWidths.Length; i++)
                            floats[i].SetPose(PiecePose.Auto.With(scale: FloatWidths[i] * main.SeenRect.width / Mathf.Max(1f, floats[i].SeenRect.width)));
                        yield return Wait(0.4f);
                        for (int i = 0; i < floats.Count && i < Overlaps.Length; i++)
                        {
                            var s = main.SeenRect;
                            var to = s.center + Vector2.Scale(Overlaps[i], s.size);
                            var from = floats[i].SeenRect.center;
                            floats[i].Press(cam, from);
                            for (int k = 1; k <= DragSteps; k++)
                            {
                                floats[i].DragTo(cam, Vector2.Lerp(from, to, (float)k / DragSteps));
                                yield return null;
                            }
                            floats[i].Release();
                            yield return null;
                        }
                        var chosen = floats.Last();
                        foreach (var p in pieces) { p.FoldBar(false); p.CloseGizmo(); p.HideControls(); }
                        yield return Wait(0.6f);
                        yield return Fit(pieces);
                        yield return Wait(0.6f);
                        Assert.AreEqual(chosen, Layer.Active, look + ": the last one carried is the chosen");
                        yield return Print(file, 0.4f, () => Both(Corners(pieces), 0.05f, 120f));
                        yield return Print(part + "_" + name + "_chosen__" + look, 0f, () => Corner(chosen, 0.55f));
                    }
                    finally { ThemeController.SetMotion(motion.Motion, motion.ReduceCut); }
                    break;
                }
                case "ghost":
                {
                    var piece = SkinDemo.Show(Session, SkinDemo.Part.Ghost).FirstOrDefault();
                    Assert.IsNotNull(piece, look + ": a handled piece");
                    yield return Laid(SkinDemo.Part.Ghost);
                    yield return Until(() => piece == null || Mathf.Abs(piece.Depth) > 0.01f, 8f);
                    Assert.Greater(Mathf.Abs(piece.Depth), 0.01f, look + ": the piece behind the wall (snapped " + piece.IsSnapped + ", flying " + piece.Flying + ", inert " + Layer.Inert + ", page " + (SkinDemo.Page != null) + ", pose depth " + piece.Pose.Depth + ", step " + piece.Step + ", spot seen " + piece.SpotOnScreen + " at " + piece.RestRect + " in " + piece.Area + ")");
                    yield return Wait(1f);
                    piece.CloseGizmo();
                    piece.FoldBar(false);
                    piece.HideControls();
                    var box = piece.SeenRect;
                    var hidden = Session.SpawnedMarkers.Where(m => m != null && m.gameObject.activeSelf && Seen(m.gameObject).Overlaps(box)).ToList();
                    foreach (var m in hidden) m.gameObject.SetActive(false);
                    var controls = piece.Controls?.Host;
                    if (controls != null) controls.style.visibility = Visibility.Hidden;
                    try { yield return Print(file, 0.8f, () => Both(Corners(new[] { piece }), 0.12f, 160f)); }
                    finally
                    {
                        foreach (var m in hidden) if (m != null) m.gameObject.SetActive(true);
                        if (controls != null) controls.style.visibility = StyleKeyword.Null;
                    }
                    break;
                }
                case "edge":
                case "squeeze":
                {
                    SkinDemo.Show(Session, part == "edge" ? SkinDemo.Part.Edge : SkinDemo.Part.Squeeze);
                    var want = part == "edge" ? EdgeStage.Edge : EdgeStage.Squeeze;
                    yield return Until(() => Panel != null && Panel.Guide != null && Panel.Guide.Stage == want, 4f);
                    Assert.AreEqual(want, Panel?.Guide?.Stage, look + ": the panel's place off the screen by " + Panel?.Guide?.OffM.ToString("F2") + " m");
                    yield return Print(file, 1f, () =>
                    {
                        var ind = Panel?.Indicator;
                        if (ind == null) return null;
                        float half = Mathf.Max(ind.ChevronSize, ind.RunHalf) * ChevronRoom;
                        var f = ScreenFrame.Of(Camera.main);
                        Vector2 a = f.ToPx(ind.ChevronAt + new Vector2(-half, half)), b = f.ToPx(ind.ChevronAt + new Vector2(half, -half));
                        return (Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)), null);
                    });
                    break;
                }
                case "see":
                {
                    SkinDemo.Show(Session, SkinDemo.Part.SeeThrough);
                    yield return Laid(SkinDemo.Part.SeeThrough);
                    Assert.IsNotNull(SeeThroughDemo.Open, look + ": a picture seen through on the place's spot");
                    yield return Print(file, 1.2f, () => Both((SeeThroughDemo.Open as SeeThroughView ?? Layer.Sights.LastOrDefault())?.Corners ?? new Vector3[0], 0.3f, 120f));
                    break;
                }
            }
        }

        public IEnumerator Prints(params string[] parts)
        {
            Written.Clear();
            var sheet = Sheet.Where(s => parts.Contains(s.Part)).ToArray();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Wait(0.3f);
                foreach (var (theme, mode) in Looks)
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    string look = theme + "_" + mode;
                    foreach (var (part, options) in sheet)
                        foreach (var (name, values) in options)
                            using (new TokenTrial(values))
                                yield return Part(part, name, look);
                }
            }
            int each = sheet.Sum(s => s.Options.Length * (s.Part == "frame" ? 2 : 1));
            Assert.AreEqual(Looks.Length * each, Written.Count, string.Join(" ", Written));
        }
    }
}
