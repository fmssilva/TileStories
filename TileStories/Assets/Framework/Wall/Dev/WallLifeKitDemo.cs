// The 1.2.7 Wall life kit stage on the running wall.
// The fixture's uses, one at a time, the wall in its WallAnimating state (markers and labels away). Lays the fixture's zones and role shapes in memory (LifeShapes), shows the item and the photo on hosts, then asks WallLife.Play with content only; Clear takes all of it away.
// Motion writes motion.reduce through AppSettings (Full, Calm, Reduced); Close gives back the visitor's choice, the camera where it stood and the places at rest; Stand frames the target (the whole wall: its first zone); Options prints each group's default beside 1-2 others, never saved; Strip prints frames (at the effect's own time, never before the wall clock; settled: from the end pose) and frame 0's region mask (the look checks).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    [DisallowMultipleComponent]
    public sealed class WallLifeKitDemo : MonoBehaviour
    {
        public const string FixturePath = "Assets/Framework/Wall/Dev/WallLifeKit/fixture.json";
        public const string ItemTarget = "item", PhotoTarget = "photo";
        public static readonly string[] Motions = { ServicesSettings.MotionFull, ServicesSettings.MotionCalm, ServicesSettings.MotionReduced };

        private const float FitMargin = 1.25f, StandMinM = 0.35f;

        [Serializable] public sealed class Use { public string place = "", target = ""; public float[] view_cm = new float[0]; public EffectUse use = new EffectUse(); }
        [Serializable] public sealed class PlaceShape { public string place = ""; public WallShape shape = new WallShape(); }
        [Serializable] public sealed class Picture { public string picture = ""; public float[] size_cm = new float[2]; public float[] at_cm = new float[2]; }
        [Serializable] public sealed class Plates { public string paint_photo = "", paint_art = ""; }

        [Serializable]
        public sealed class Fixture
        {
            public string wall = "";
            public List<PlaceShape> place_shapes = new List<PlaceShape>();
            public List<WallShape> zones = new List<WallShape>();
            public Picture item = new Picture(), photo = new Picture();
            public Plates plates = new Plates();
            public List<Use> uses = new List<Use>();
        }

        private WallSession _session;
        private Fixture _fixture;
        private readonly Dictionary<string, Transform> _hosts = new Dictionary<string, Transform>();
        private bool _motionTaken;
        private PlaceWorldGroup _animating;
        private (Vector3 At, Quaternion Turn)? _camera;
        private string _motionBefore = "";

        public LifeHandle Shown { get; private set; }
        public int At { get; private set; } = -1;
        public Fixture Data => _fixture ??= Load();
        public IReadOnlyList<Use> Uses => Data.uses;

        public static WallLifeKitDemo Of(WallSession session)
        {
            if (session == null) return null;
            var d = session.GetComponent<WallLifeKitDemo>();
            if (d == null) d = session.gameObject.AddComponent<WallLifeKitDemo>();
            d._session = session;
            return d;
        }

        public int IndexOf(string id) => Uses.ToList().FindIndex(u => u.use.id == id);

        public LifeHandle Play(int at)
        {
            Stop();
            if (at < 0 || at >= Uses.Count) return null;
            Lay();
            At = at;
            var u = Uses[at];
            foreach (var pair in _hosts) if (pair.Value != null) pair.Value.gameObject.SetActive(pair.Key == u.target);
            var target = TargetOf(u);
            Shown = target.WallBound && target.Plate == null ? WallLife.Play(u.use, u.place, _session) : WallLife.Play(u.use.look, target, u.use.cue);
            Animating(u.place);
            var cam = Camera.main;
            if (_camera == null && cam != null) _camera = (cam.transform.position, cam.transform.rotation);
            Stand(target);
            return Shown;
        }

        public LifeTarget TargetOf(Use u)
        {
            if (u.target == ItemTarget) return LifeTarget.Item(_session, Texture(Data.item.picture), Host(ItemTarget, Data.item), Size(Data.item), null, Plate(u.use.look));
            if (u.target == PhotoTarget) return LifeTarget.Photo(_session, Texture(Data.photo.picture), Host(PhotoTarget, Data.photo), Size(Data.photo));
            var plate = Plate(u.use.look);
            if (plate != null && !string.IsNullOrEmpty(u.place)) return LifeTarget.Place(_session, u.place, plate);
            return WallLife.TargetOf(u.use, u.place, _session);
        }

        public void Stop()
        {
            Shown?.Stop();
            Shown = null;
            _animating?.Enter(PlaceState.Rest);
            _animating = null;
        }

        // The wall animating: places' identities and the other places hidden (PlaceGroupRule), so the effect is seen whole
        private void Animating(string place)
        {
            var layer = WorldLayer.Of(_session);
            if (layer == null || Shown == null) return;
            if (string.IsNullOrEmpty(place)) place = _session.Config?.pois?.FirstOrDefault(p => p != null)?.id;
            _animating = layer.Place(place);
            _animating?.Enter(PlaceState.WallAnimating);
        }

        public void Clear()
        {
            Stop();
            At = -1;
            foreach (var h in _hosts.Values) if (h != null) Destroy(h.gameObject);
            _hosts.Clear();
            LifeShapes.Of(_session)?.Clear();
        }

        public void Motion(string pick)
        {
            var settings = AppSettings.Service;
            if (!_motionTaken)
            {
                _motionTaken = true;
                _motionBefore = settings.Picked(ServicesSettings.MotionReduce, out string old) ? old : ServicesSettings.MotionPhone;
            }
            settings.Set(ServicesSettings.MotionReduce, pick);
            AppProfile.Service?.Refresh();
        }

        public string MotionPicked => AppSettings.Service.Choice(ServicesSettings.MotionReduce);

        public void Close()
        {
            Clear();
            var cam = Camera.main;
            if (_camera is { } was && cam != null)
            {
                cam.transform.SetPositionAndRotation(was.At, was.Turn);
                cam.ResetAspect();
            }
            _camera = null;
            if (!_motionTaken) return;
            _motionTaken = false;
            AppSettings.Service.Set(ServicesSettings.MotionReduce, _motionBefore);
            AppProfile.Service?.Refresh();
        }

        public string Cost()
        {
            var h = Shown;
            if (h == null) return "";
            return h.Recipe.Code + " · " + h.Target + " · " + h.Trigger + " · " + h.Form + " · " + h.DrawCalls + " draw calls · " + h.Particles + " particles · "
                + h.CpuMs.ToString("0.00") + " ms CPU · " + (AppDevice.LastFrameMs ?? 0).ToString("0.0") + " ms frame";
        }

        private void OnDestroy() => Close();

        public System.Collections.IEnumerator Strip(int at, string folder, int frames, float spanS, int w, int h, bool settled = false)
        {
            var cam = Camera.main;
            if (cam != null) cam.aspect = (float)w / h;
            var shown = Play(at);
            if (shown == null || cam == null) yield break;
            string id = Uses[at].use.id;
            float wait = Time.unscaledTime;
            while (settled && shown.T < shown.Length && Time.unscaledTime - wait < 3f) yield return null;
            float start = Time.unscaledTime, span = spanS > 0 ? spanS : Mathf.Max(1f, (float)shown.Length);
            for (int k = 0; k < frames; k++)
            {
                float when = span * k / Mathf.Max(1, frames - 1);
                while (((!settled && shown.T < when) || Time.unscaledTime - start < when) && Time.unscaledTime - start < when + 3f) yield return null;
                yield return new WaitForEndOfFrame();
                Shot(cam, System.IO.Path.Combine(folder, id + "_" + k + ".png"), w, h);
                if (k == 0) Masks(cam, System.IO.Path.Combine(folder, id + "_mask"), w, h);
            }
        }

        // A loop's own period: the seam prints are one period apart
        public double LoopS(LifeHandle h)
        {
            var look = h?.Look;
            if (look == null || !h.Recipe.Loop) return 0;
            return h.Recipe.Id == LifeRecipeRule.Wind ? look.GustS : h.Recipe.Id == LifeRecipeRule.River ? look.FlowS : look.BreathS;
        }

        // Every use's strip, mask, seam pair (loops) and cost line, then the Reduced strips: the round's look checks read them (tools/life_frames.py)
        public System.Collections.IEnumerator All(string folder, string reducedFolder, string[] reducedUses, int w, int h)
        {
            var log = new System.Text.StringBuilder();
            System.IO.Directory.CreateDirectory(folder);
            Motion(ServicesSettings.MotionFull);
            for (int at = 0; at < Uses.Count; at++)
            {
                yield return Strip(at, folder, 5, 0f, w, h);
                var shown = Shown;
                if (shown == null) { log.AppendLine(Uses[at].use.id + " none"); continue; }
                double frameMs = 0;
                int n = 0;
                for (int k = 0; k < 10; k++) { yield return null; frameMs += shown.CpuMs; n++; }
                double period = LoopS(shown);
                if (period > 0)
                {
                    var cam = Camera.main;
                    yield return new WaitForEndOfFrame();
                    Shot(cam, System.IO.Path.Combine(folder, Uses[at].use.id + "_seam0.png"), w, h);
                    double from = shown.T;
                    float wait = Time.unscaledTime;
                    while (shown.T < from + period && Time.unscaledTime - wait < period + 3) yield return null;
                    yield return new WaitForEndOfFrame();
                    Shot(cam, System.IO.Path.Combine(folder, Uses[at].use.id + "_seam1.png"), w, h);
                }
                log.AppendLine(Uses[at].use.id + " " + shown.Recipe.Code + " len " + shown.Length.ToString("0.00") + " dc " + shown.DrawCalls + " p " + shown.Particles
                    + " cpu " + (frameMs / Math.Max(1, n)).ToString("0.000") + " ms · " + Overdraw(shown) + " · " + Cost());
            }
            if (!string.IsNullOrEmpty(reducedFolder))
            {
                System.IO.Directory.CreateDirectory(reducedFolder);
                Motion(ServicesSettings.MotionReduced);
                foreach (var id in reducedUses) yield return Strip(IndexOf(id), reducedFolder, 5, 2f, w, h);
            }
            Close();
            System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "strips.log"), log.ToString());
            System.IO.File.WriteAllText(System.IO.Path.Combine(folder, "all.done"), DateTime.Now.ToString("HH:mm:ss"));
        }

        // The most additive (light) layers on one wall point and the most blended layers, sampled every half cm over the handle's pieces
        public static string Overdraw(LifeHandle h)
        {
            var lights = h.Pieces.OfType<LightPiece>().ToList();
            int additive = 0;
            if (lights.Count > 0)
            {
                double x0 = lights.Min(l => l.XCm - l.WCm / 2), x1 = lights.Max(l => l.XCm + l.WCm / 2), y0 = lights.Min(l => l.YCm - l.HCm / 2), y1 = lights.Max(l => l.YCm + l.HCm / 2);
                for (double x = x0; x <= x1; x += 0.5)
                    for (double y = y0; y <= y1; y += 0.5)
                    {
                        int k = 0;
                        foreach (var l in lights)
                        {
                            double u = (x - l.XCm) / (l.WCm / 2), v = (y - l.YCm) / (l.HCm / 2);
                            if (u * u + v * v < 1) k++;
                        }
                        additive = Math.Max(additive, k);
                    }
            }
            var blend = h.Pieces.Where(p => !(p is LightPiece) && !(p is ParticlePiece)).SelectMany(p => p.Renderers).Where(r => r != null).ToList();
            int blended = blend.Count == 0 ? 0 : blend.Max(a => blend.Count(b => a.bounds.Intersects(b.bounds) || a.bounds.SqrDistance(b.bounds.center) < 1e-4f));
            return additive + " additive layers max · " + blended + " blended layers max";
        }

        public void Masks(Camera cam, string path, int w, int h)
        {
            var shown = Shown;
            if (shown == null || cam == null) return;
            var t = shown.Target;
            var shapes = LifeShapes.Of(_session);
            var outline = shapes.OutlineCm(t);
            if (outline.Count < 3) return;
            var b = LifeShapes.Bounds(outline);
            var frame = t.WallBound ? _session.Faces.At((b.X0 + b.X1) / 2) : t.Host;
            bool band = shown.Recipe.Id == LifeRecipeRule.Highlight || shown.Recipe.Id == LifeRecipeRule.Out;
            var piece = shown.Recipe.Id == LifeRecipeRule.Out ? shapes.Roles(t, new[] { LifeRecipeRule.Piece }).Select(x => x.Cm).FirstOrDefault() ?? outline : outline;
            double shadowCm = Math.Max(0.5, shown.Look != null ? shown.Look.ShadowCm : 1);
            var plane = new Plane(frame.forward, frame.position);
            cam.aspect = (float)w / h;
            Vector2 Cm(float x, float y)
            {
                var ray = cam.ViewportPointToRay(new Vector3(x / w, y / h, 0f));
                if (!plane.Raycast(ray, out float d)) return new Vector2(float.NaN, float.NaN);
                var l = frame.InverseTransformPoint(ray.GetPoint(d));
                return t.WallBound ? new Vector2(l.x * 100f, -l.y * 100f) : new Vector2(l.x * 100f + t.SizeCm.x / 2f, -l.y * 100f + t.SizeCm.y / 2f);
            }
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    var c = Cm(x + 0.5f, y + 0.5f);
                    if (float.IsNaN(c.x)) continue;
                    bool inside = WallShapeRule.Inside(outline, c.x, c.y);
                    bool under = band && !WallShapeRule.Inside(piece, c.x, c.y) && WallShapeRule.Inside(piece, c.x, c.y - shadowCm);
                    px[y * w + x] = new Color32(inside ? (byte)255 : (byte)0, 0, under ? (byte)255 : (byte)0, 255);
                }
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.SetPixels32(px);
            System.IO.File.WriteAllBytes(path + ".png", tex.EncodeToPNG());
            Destroy(tex);
            var mid = Cm(w / 2f, h / 2f);
            float cmPerPx = (Cm(w / 2f + 10, h / 2f) - mid).magnitude / 10f;
            float tile = 0f;
            if (t.WallBound && LifePictures.Of(_session).Find((b.X0 + b.X1) / 2, out var picture) && picture.Du > 0)
                tile = LifeJoints.Of(picture.Texture, picture.WCm / picture.Du, picture.HCm)?.PitchCm ?? 0f;
            System.IO.File.WriteAllText(path + ".json", "{\"tile_cm\": " + tile.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", \"cm_per_px\": "
                + cmPerPx.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", \"recipe\": \"" + shown.Recipe.Id + "\"}");
        }

        // Each group's default beside 1-2 options on the use that shows it best; a timing group (rhythm) is printed at several times so the pace shows on a still sheet
        public static readonly (string Group, string Use, string Token, string[] Values, float[] AtS)[] OptionSets =
        {
            ("edge", "kit_r1_place", "edge-cm", new[] { "0.5", "3" }, new[] { 1.6f }),
            ("light", "kit_r4", "light", new[] { "#FFD27A", "#FFF1D6" }, new[] { 4f }),
            ("lift", "kit_r7", "lift-cm", new[] { "0.3", "1.2" }, new[] { 3f }),
            ("rhythm", "kit_r6_place", "enter-s", new[] { "0.8", "2" }, new[] { 0.4f, 0.8f, 1.6f }),
            ("particles", "kit_r3", "leaf-count", new[] { "12", "40" }, new[] { 1f }),
            ("strength", "kit_r1_zone", "colour", new[] { "0.7", "0.5" }, new[] { 3.5f }),
        };

        public System.Collections.IEnumerator Options(string folder, int w, int h)
        {
            var cam = Camera.main;
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey);
            if (cam == null || theme == null) yield break;
            foreach (var set in OptionSets)
            {
                string token = LifeLook.Prefix + set.Token, before = Shared(theme, token, null);
                try
                {
                    var values = new[] { before }.Concat(set.Values).ToArray();
                    for (int k = 0; k < values.Length; k++)
                    {
                        Shared(theme, token, values[k]);
                        cam.aspect = (float)w / h;
                        if (Play(IndexOf(set.Use)) == null) continue;
                        float start = Time.unscaledTime;
                        for (int i = 0; i < set.AtS.Length; i++)
                        {
                            while (Time.unscaledTime - start < set.AtS[i]) yield return null;
                            yield return new WaitForEndOfFrame();
                            string at = set.AtS.Length > 1 ? "_t" + i : "";
                            Shot(cam, System.IO.Path.Combine(folder, set.Group + "_" + k + "_" + values[k].TrimStart('#') + at + ".png"), w, h);
                        }
                    }
                }
                finally { Shared(theme, token, before); }
            }
            Stop();
        }

        public static string Shared(ThemeAsset theme, string token, string value)
        {
            var set = theme.Shared;
            int c = set.colours.FindIndex(t => t.name == token), n = set.numbers.FindIndex(t => t.name == token);
            string was = c >= 0 ? "#" + ColorUtility.ToHtmlStringRGB(set.colours[c].value) : n >= 0 ? set.numbers[n].value.ToString("R", System.Globalization.CultureInfo.InvariantCulture) : null;
            if (value == null || was == null) return was;
            if (c >= 0 && ColorUtility.TryParseHtmlString(value, out var colour))
            {
                var t = set.colours[c];
                t.value = colour;
                set.colours[c] = t;
            }
            else if (n >= 0 && float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float f))
            {
                var t = set.numbers[n];
                t.value = f;
                set.numbers[n] = t;
            }
            theme.ForgetResolvers();
            return was;
        }

        public static void Shot(Camera cam, string path, int w, int h)
        {
            var rt = RenderTexture.GetTemporary(w, h, 24);
            var old = cam.targetTexture;
            cam.targetTexture = rt;
            cam.aspect = (float)w / h;
            cam.Render();
            cam.targetTexture = old;
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            Destroy(tex);
        }

        private void Lay()
        {
            var shapes = LifeShapes.Of(_session);
            if (shapes.Zones.Count > 0) return;
            foreach (var z in Data.zones) shapes.Lay(z);
            foreach (var p in Data.place_shapes) shapes.Lay(p.place, p.shape);
        }

        private Transform Host(string name, Picture picture)
        {
            if (_hosts.TryGetValue(name, out var h) && h != null) return h;
            float x = picture.at_cm.Length > 1 ? picture.at_cm[0] : 0f, y = picture.at_cm.Length > 1 ? picture.at_cm[1] : 0f;
            var wall = _session.Faces.At(x);
            var host = new GameObject("WallLife " + name).transform;
            host.SetParent(_session.MarkerSpawnRoot, false);
            host.SetPositionAndRotation(WorldLayers.Place(wall, wall.TransformPoint(new Vector3(x / 100f, -y / 100f, 0f)), WorldDepth.FrontCm), wall.rotation);
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Picture";
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(host, false);
            var size = Size(picture);
            quad.transform.localScale = new Vector3(size.x / 100f, size.y / 100f, 1f);
            var r = quad.GetComponent<MeshRenderer>();
            r.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { mainTexture = Texture(picture.picture) };
            WorldLayers.Seat(r, WorldLayerId.FloatingPieces, WorldDepth.FrontCm, 0, true);
            _hosts[name] = host;
            return host;
        }

        private void Stand(LifeTarget target)
        {
            var cam = Camera.main;
            if (cam == null || target.Session == null) return;
            Vector3 centre;
            Vector2 sizeM;
            Transform frame;
            float wallM = 0f;
            if (target.WallBound)
            {
                var view = target.Kind == LifeTargetKind.Wall && Data.zones.Count > 0 ? LifeTarget.Zone(_session, Data.zones[0].key) : target;
                var shapes = LifeShapes.Of(_session);
                var b = LifeShapes.Bounds(shapes.OutlineCm(view));
                var roles = Shown != null && Shown.Recipe.Roles.Length > 0 && Shown.Recipe.Loop ? shapes.Roles(view, Shown.Recipe.Roles) : null;
                if (roles != null && roles.Count > 0) b = LifeShapes.Bounds(roles.SelectMany(r => r.Cm).ToList());
                var close = At >= 0 && At < Uses.Count ? Uses[At].view_cm : null;
                if (close != null && close.Length == 4) b = (close[0], close[1], close[2], close[3]);
                double wallH = shapes.Units.HeightCm, half = (b.Y1 - b.Y0) / 2, mid = (b.Y0 + b.Y1) / 2;
                if (wallH > 0) b = (b.X0, Math.Max(0, Math.Min(mid - half, wallH - 2 * half)), b.X1, Math.Min(wallH, Math.Max(mid + half, 2 * half)));
                if (b.X1 <= b.X0) return;
                frame = _session.Faces.At((b.X0 + b.X1) / 2);
                var a = frame.TransformPoint(new Vector3((float)(b.X0 / 100), (float)(-b.Y0 / 100), 0f));
                var c = frame.TransformPoint(new Vector3((float)(b.X1 / 100), (float)(-b.Y1 / 100), 0f));
                centre = (a + c) / 2;
                var d = frame.InverseTransformDirection(c - a);
                sizeM = new Vector2(Mathf.Abs(d.x) * frame.lossyScale.x, Mathf.Abs(d.y) * frame.lossyScale.y);
                wallM = (float)(shapes.Units.HeightCm / 100) * frame.lossyScale.y;
            }
            else
            {
                frame = target.Host;
                centre = frame.position;
                sizeM = target.SizeCm / 100f * frame.lossyScale.x;
            }
            Vector3 back = frame.TransformDirection(Vector3.back);
            float tanV = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float fit = FitMargin * Mathf.Max(sizeM.y / 2 / tanV, sizeM.x / 2 / (tanV * cam.aspect));
            if (target.WallBound && wallM > 0)
            {
                fit = Mathf.Min(fit, wallM / 2 / tanV);
                float halfCm = Mathf.Max(StandMinM, fit) * tanV / frame.lossyScale.y * 100f, wallCm = wallM / frame.lossyScale.y * 100f;
                var local = frame.InverseTransformPoint(centre);
                float y = Mathf.Clamp(-local.y * 100f, halfCm, Mathf.Max(halfCm, wallCm - halfCm));
                centre = frame.TransformPoint(new Vector3(local.x, -y / 100f, local.z));
            }
            cam.transform.SetPositionAndRotation(centre + back * Mathf.Max(StandMinM, fit), Quaternion.LookRotation(-back, frame.up));
        }

        private Texture Plate(string look) =>
            look == LifeRecipeRule.PaintPhoto ? Texture(Data.plates.paint_photo) : look == LifeRecipeRule.PaintArt ? Texture(Data.plates.paint_art) : null;

        private static Texture Texture(string path) => string.IsNullOrEmpty(path) ? null : Resources.Load<Texture2D>(path);

        private static Vector2 Size(Picture p) => p.size_cm.Length > 1 ? new Vector2(p.size_cm[0], p.size_cm[1]) : Vector2.zero;

        private static Fixture Load()
        {
#if UNITY_EDITOR
            var text = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(FixturePath);
            if (text != null) return JsonUtility.FromJson<Fixture>(text.text);
#endif
            return new Fixture();
        }
    }
}
