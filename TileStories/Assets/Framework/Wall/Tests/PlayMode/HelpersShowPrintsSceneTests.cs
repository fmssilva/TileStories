// The final Helpers sheet: every helper applied on the Panorama wall (Fill).
// Phone portrait, 4 looks: Toward (Ellipse and Rim; the gold light vs the warm light), placing aids, the phone aid turned away, pointers, figure ways with the pill, move arrows, snap and re-snap, goal and medal (one over the camera's dark surround), the show frame on screen and on the wall;
// the choices side by side (edge peak .25/.35/.5, Next kit CTA vs a gold fill, the frame's breath and glow one step stronger, the wall frame's stroke 3/5/7, in memory only); a Reduced column. Prints (Explicit) → rounds/U-KIT-HELPERS-5/raw.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class HelpersShowPrintsSceneTests : PanoramaWorldFixture
    {
        private const string BreathLow = "--ts-cmp-show-frame-breath-low", Glow = "--ts-cmp-show-frame-glow";
        private const float CloseM = 0.7f;
        private static readonly float[] Peaks = { 0.25f, 0.35f, 0.5f };
        private static readonly float[] WallStrokes = { 3f, 5f, 7f };
        private readonly List<string> _written = new();
        private readonly Dictionary<string, float> _was = new();
        private (Dictionary<string, Color> Colours, Dictionary<string, string> Roles, Color Colour, string Role, EdgeIndicatorView Edge)? _light;
        private (MotionLevel Level, bool Cut) _motion;

        private static string Raw
        {
            get
            {
                string to = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-HELPERS-5", "raw"));
                Directory.CreateDirectory(to);
                return to;
            }
        }

        [UnitySetUp]
        public IEnumerator KeepMotion()
        {
            _motion = (ThemeController.Motion, ThemeController.ReduceCut);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator PutBack()
        {
            Layer?.Chosen.Clear();
            if (WorldStatesDemo.TurnedAway) WorldStatesDemo.TurnAway(_session, false);
            CelebrateDemo.Clear();
            HelpersWorldDemo.Pin = null;
            HelpersWorldDemo.Clear();
            InMemory(null, _was);
            PutBackLight();
            ThemeController.SetMotion(_motion.Level, _motion.Cut);
            yield return null;
        }

        private IEnumerator Print(string block, string look, float settle = 0.6f)
        {
            yield return Wait(settle);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            string name = block + "__" + look;
            try { File.WriteAllBytes(Path.Combine(Raw, name + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
            _written.Add(name);
        }

        private void Close()
        {
            WorldStatesDemo.Look(_session, Layer.Place(Place), Place, DemoView.Front, widthM: CloseM);
            Fill();
        }

        private void Fill()
        {
            var cam = Camera.main;
            var face = MarkerOf(Place)?.Face;
            if (cam == null || face == null || !_session.TryGetComponent(out MockLocalizationProvider mock)) return;
            var drawn = _backdrop.Root.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToList();
            if (drawn.Count == 0) return;
            var bounds = drawn[0].bounds;
            foreach (var r in drawn) bounds.Encapsulate(r.bounds);
            var spot = cam.transform.position + cam.transform.forward * Vector3.Dot(face.position - cam.transform.position, cam.transform.forward);
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var c in Corners(bounds))
            {
                float up = Vector3.Dot(c - face.position, face.up);
                lo = Mathf.Min(lo, up);
                hi = Mathf.Max(hi, up);
            }
            var frame = TileStories.Services.ScreenFrame.Of(cam);
            var free = Layer.FreeArea(frame);
            float share = (float)(free.H / frame.H), half = Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad / 2f);
            float faceH = hi - lo, seenH = Mathf.Min(faceH, 2f * Vector3.Distance(cam.transform.position, spot) * half * share);
            float d = seenH / (2f * half * share);
            float lift = (float)((free.T + free.H / 2.0) / frame.H - 0.5) * 2f * d * half;
            float along = Vector3.Dot(spot - face.position, face.right);
            var aim = face.position + face.right * along + face.up * ((lo + hi) / 2f + lift);
            mock.Place(new Pose(aim - face.forward * d, Quaternion.LookRotation(face.forward, face.up)));
        }

        private static IEnumerable<Vector3> Corners(Bounds b)
        {
            for (int i = 0; i < 8; i++)
                yield return new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
        }

        private MarkerView MarkerOf(string id) => _session.SpawnedMarkers.FirstOrDefault(m => m != null && m.PoiId == id);

        private static HelperHandle Live(HelperKind kind, System.Func<object, bool> owner) => Helpers.Live.FirstOrDefault(h => !h.Disposed && h.Kind == kind && owner(h.Owner));

        private static readonly Color WarmLight = new(1f, 0.9098039f, 0.7058824f);

        private void PutBackLight()
        {
            if (_light is not { } l) return;
            l.Colours.Remove(EdgeIndicatorView.GlowLightToken);
            if (l.Role != null) l.Roles[EdgeIndicatorView.GlowLightToken] = l.Role;
            else l.Colours[EdgeIndicatorView.GlowLightToken] = l.Colour;
            l.Edge?.GlowLayer.MarkDirtyRepaint();
            _light = null;
        }

        private IEnumerator TowardFarOff(string block, string look, float? peak = null, string light = null, bool warm = false)
        {
            yield return Reset();
            Close();
            yield return Wait(0.3f);
            var far = WorldStatesDemo.FarOff(_session);
            Assert.IsNotNull(far, "precondition: a place off screen");
            Layer.Chosen.Show(far.PoiId, () => ChosenPlaceGuide.MarkerBox(far));
            EdgeIndicatorView edge = null;
            yield return Until(() => (edge = Live(HelperKind.Toward, o => o is ChosenPlaceGuide)?.Part<EdgeIndicatorView>()) != null && edge.Side != EdgeSide.None);
            Assert.IsNotNull(edge, look + ": Toward shown");
            edge.Peak = peak;
            Live(HelperKind.Toward, o => o is ChosenPlaceGuide).EdgeLight = light;
            if (warm && ThemeController.TryResolverFor(edge, out var theme))
            {
                const System.Reflection.BindingFlags Own = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
                var colours = (Dictionary<string, Color>)typeof(ThemeResolver).GetField("_colours", Own).GetValue(theme);
                var roles = (Dictionary<string, string>)typeof(ThemeResolver).GetField("_roles", Own).GetValue(theme);
                string token = EdgeIndicatorView.GlowLightToken;
                _light = (colours, roles, colours.TryGetValue(token, out var c) ? c : default, roles.TryGetValue(token, out var r) ? r : null, edge);
                roles.Remove(token);
                colours[token] = WarmLight;
                edge.GlowLayer.MarkDirtyRepaint();
            }
            try { yield return Print(block, look, 1f); }
            finally { PutBackLight(); }
            Layer.Chosen.Clear();
        }

        private IEnumerator ScreenFrame(string block, string look, double at)
        {
            yield return Reset();
            Close();
            yield return Wait(0.3f);
            var near = MarkerOf(Place);
            Assert.IsNotNull(near, "precondition: the place's marker in view");
            Layer.Chosen.Show(near.PoiId, () => ChosenPlaceGuide.MarkerBox(near));
            HelperHandle h = null;
            yield return Until(() => (h = Live(HelperKind.Highlight, o => o is ChosenPlaceGuide)) != null);
            Assert.IsNotNull(h, look + ": the show frame on screen");
            h.Pinned = at;
            yield return Print(block, look);
            Layer.Chosen.Clear();
        }

        private IEnumerator WallFrame(string block, string look, double at)
        {
            yield return Reset();
            HelpersWorldDemo.Pin = at;
            Assert.IsNotNull(HelpersWorldDemo.Highlight(_session)?.Body3D<WallHighlightView>(), look + ": the wall highlight");
            Close();
            yield return Print(block, look);
            HelpersWorldDemo.Clear();
            HelpersWorldDemo.Pin = null;
        }

        private IEnumerator Visitor(WorldStatesDemo.VisitorStep step, string block, string look)
        {
            yield return Reset();
            WorldStatesDemo.Walk(_session, step);
            if (step == WorldStatesDemo.VisitorStep.Arrival)
            {
                yield return Until(() => !double.IsNaN(Layer.Standing.ArrivedAt), 6f);
                yield return Wait((float)Helpers.Timing.Pulse * 0.45f);
            }
            else yield return Until(() => Layer.Standing.Shown != StandingHint.Ok && Layer.Standing.Lead?.View.Figure != null && Layer.Standing.Lead.View.Figure.Drawn, 5f);
            yield return Print(block, look, step == WorldStatesDemo.VisitorStep.Arrival ? 0.2f : 0.8f);
        }

        private IEnumerator Celebrate(string form, string block, string look, bool gold = false, bool surround = false)
        {
            yield return Reset();
            if (!surround) Close();
            yield return Wait(0.2f);
            CelebrateDemo.Play(_session, CelebrateDemo.Of(form));
            yield return Until(() => CelebrateDemo.Shown != null, CelebrateDemo.SnapWaitS + 3f);
            Assert.IsNotNull(CelebrateDemo.Shown, look + ": " + form + " shown");
            bool goal = CelebrateDemo.Shown.Kind == HelperKind.Celebrate && CelebrateDemo.Shown.Celebration?.Next != null;
            if (gold && goal)
            {
                var next = CelebrateDemo.Shown.Celebration.Next;
                Color c = default;
                Assert.IsTrue(ThemeController.TryResolverFor(next, out var r) && r.TryColour("--ts-cta-gold", out c), "the look's CTA gold");
                next.style.backgroundColor = c;
            }
            yield return Print(block, look, form.StartsWith("Stars") || form == "Medal" ? 2.2f : 0.35f);
            CelebrateDemo.Clear();
        }

        private static void InMemory(IReadOnlyDictionary<string, float> values, Dictionary<string, float> was)
        {
            var resolver = ThemeController.Load(ThemeController.DefaultThemeKey).SharedResolver;
            var numbers = (Dictionary<string, float>)typeof(ThemeResolver).GetField("_numbers", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(resolver);
            var pixels = (Dictionary<string, float>)typeof(ThemeResolver).GetField("_pixels", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(resolver);
            var roles = (Dictionary<string, string>)typeof(ThemeResolver).GetField("_roles", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(resolver);
            string Key(string token)
            {
                while (roles.TryGetValue(token, out var next)) token = next;
                return token;
            }
            if (values == null)
            {
                foreach (var (key, v) in was) (numbers.ContainsKey(key) ? numbers : pixels)[key] = v;
                was.Clear();
                return;
            }
            foreach (var (token, v) in values)
            {
                string key = Key(token);
                var into = numbers.ContainsKey(key) ? numbers : pixels;
                if (!was.ContainsKey(key)) was[key] = into[key];
                into[key] = v;
            }
        }

        [UnityTest, Explicit("prints"), Timeout(900000)]
        public IEnumerator Prints_TheHelpersSheet_FourLooks_TheChoices_AndReduced()
        {
            _written.Clear();
            using (new CardTestInput.FixedGameViewSize(390, 844))
            {
                yield return Wait(0.3f);
                foreach (var (theme, mode) in Looks)
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    string look = theme + "_" + mode;
                    yield return TowardFarOff("b2_toward", look);
                    yield return TowardFarOff("c1_warm_light", look, warm: true);
                    foreach (float p in Peaks)
                    {
                        yield return TowardFarOff("c1_peak_" + Mathf.RoundToInt(p * 100), look, p);
                        yield return TowardFarOff("c1_rim_" + Mathf.RoundToInt(p * 100), look, p, HelperLookRule.Rim);
                    }

                    yield return Reset();
                    Close();
                    yield return Wait(0.2f);
                    var laid = WorldStatesDemo.Placing(_session);
                    Assert.IsNotNull(laid, "precondition: a piece laid");
                    yield return Print("b2_placing_aids", look, 0.15f);
                    yield return Until(() => laid == null || laid.IsSnapped, 4f);
                    Assert.IsTrue(WorldStatesDemo.TurnAway(_session, true), "the phone turned off the place");
                    yield return Print("b2_phone_aid", look, 1.5f);
                    WorldStatesDemo.TurnAway(_session, false);

                    yield return Reset();
                    HelpersWorldDemo.Pin = 0.3;
                    HelpersWorldDemo.Pointers(_session);
                    Close();
                    yield return Print("b2_pointers", look);
                    HelpersWorldDemo.Clear();
                    HelpersWorldDemo.Pin = null;

                    yield return Visitor(WorldStatesDemo.VisitorStep.Left, "b2_figure_left", look);
                    yield return Visitor(WorldStatesDemo.VisitorStep.Diagonal, "b2_figure_diagonal", look);
                    yield return Visitor(WorldStatesDemo.VisitorStep.Arrival, "b2_figure_arrival", look);

                    yield return Reset();
                    WorldStatesDemo.Handling(_session, DemoView.Front, arrows: true);
                    yield return Until(() => Helpers.Live.Any(x => x.Kind == HelperKind.Move && x.InWorld && x.Body.Drawn));
                    yield return Print("b2_move_arrows", look, 1.2f);

                    yield return Celebrate("Rim", "b2_snap_rim", look);
                    yield return Celebrate("Re-snap", "b2_snap_resnap", look);
                    yield return Celebrate("Stars 3", "b2_goal_stars", look);
                    yield return Celebrate("Stars 3", "c4_next_gold", look, gold: true);
                    yield return Celebrate("Stars 3", "c7_goal_dark_surround", look, surround: true);
                    yield return Celebrate("Medal", "b2_goal_medal", look);

                    foreach (var (moment, at) in new[] { ("fly", 0.16), ("run", 0.9), ("breathe", 2.5) })
                    {
                        yield return ScreenFrame("b2_frame_screen_" + moment, look, at);
                        yield return WallFrame("b2_frame_wall_" + moment, look, at);
                    }
                    InMemory(new Dictionary<string, float> { [BreathLow] = 0.7f, [Glow] = 0.2f }, _was);
                    try
                    {
                        yield return ScreenFrame("c5_frame_screen_stronger", look, 2.5);
                        yield return WallFrame("c5_frame_wall_stronger", look, 2.5);
                    }
                    finally { InMemory(null, _was); }
                    foreach (float w in WallStrokes)
                    {
                        InMemory(new Dictionary<string, float> { [ShowFrameRule.WallStrokeToken] = w }, _was);
                        try { yield return WallFrame("c6_wall_stroke_" + Mathf.RoundToInt(w), look, 2.5); }
                        finally { InMemory(null, _was); }
                    }
                }

                foreach (var (theme, mode) in new[] { Looks[0], Looks[3] })
                {
                    ThemeController.SetTheme(theme);
                    ThemeController.SetMode(mode);
                    ThemeController.SetMotion(MotionLevel.Reduced, false);
                    string look = theme + "_" + mode + "_reduced";
                    yield return TowardFarOff("r_toward", look);
                    yield return Visitor(WorldStatesDemo.VisitorStep.Left, "r_figure_left", look);
                    yield return ScreenFrame("r_frame_screen", look, 0.16);
                    yield return WallFrame("r_frame_wall", look, 0.16);
                    ThemeController.SetMotion(_motion.Level, _motion.Cut);
                }
            }
            Assert.AreEqual(Looks.Length * 32 + 2 * 4, _written.Count, string.Join(" ", _written));
        }
    }
}
