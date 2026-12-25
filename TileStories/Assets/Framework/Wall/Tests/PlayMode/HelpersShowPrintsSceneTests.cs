// The final Helpers sheet: every helper applied on the Panorama wall.
// Phone portrait, 4 looks: Toward, placing aids, the phone aid turned away, pointers, figure ways with the pill, move arrows, snap and re-snap, goal and medal, the show frame on screen and on the wall;
// the choices side by side (edge peak .25/.35/.5, Next kit CTA vs a gold fill, the frame's breath and glow one step stronger, in memory only); a Reduced column. Prints (Explicit) → rounds/U-HELPERS-SHOW/raw.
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
        private readonly List<string> _written = new();
        private (MotionLevel Level, bool Cut) _motion;

        private static string Raw
        {
            get
            {
                string to = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-HELPERS-SHOW", "raw"));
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

        private void Close() => WorldStatesDemo.Look(_session, Layer.Place(Place), Place, DemoView.Front, widthM: CloseM);

        private MarkerView MarkerOf(string id) => _session.SpawnedMarkers.FirstOrDefault(m => m != null && m.PoiId == id);

        private static HelperHandle Live(HelperKind kind, System.Func<object, bool> owner) => Helpers.Live.FirstOrDefault(h => !h.Disposed && h.Kind == kind && owner(h.Owner));

        private IEnumerator TowardFarOff(string block, string look, float? peak = null)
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
            yield return Print(block, look, 1f);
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

        private IEnumerator Celebrate(string form, string block, string look, bool gold = false)
        {
            yield return Reset();
            Close();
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

        private static void Stronger(bool on, Dictionary<string, float> was)
        {
            var resolver = ThemeController.Load(ThemeController.DefaultThemeKey).SharedResolver;
            var numbers = (Dictionary<string, float>)typeof(ThemeResolver).GetField("_numbers", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(resolver);
            var roles = (Dictionary<string, string>)typeof(ThemeResolver).GetField("_roles", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(resolver);
            foreach (string token in new[] { BreathLow, Glow })
            {
                string key = token;
                while (roles.TryGetValue(key, out var next)) key = next;
                if (on)
                {
                    was[key] = numbers[key];
                    numbers[key] = token == BreathLow ? 0.7f : 0.2f;
                }
                else if (was.TryGetValue(key, out var v)) numbers[key] = v;
            }
        }

        [UnityTest, Explicit("prints")]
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
                    foreach (float p in Peaks) yield return TowardFarOff("c1_peak_" + Mathf.RoundToInt(p * 100), look, p);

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
                    yield return Celebrate("Medal", "b2_goal_medal", look);

                    foreach (var (moment, at) in new[] { ("fly", 0.16), ("run", 0.9), ("breathe", 2.5) })
                    {
                        yield return ScreenFrame("b2_frame_screen_" + moment, look, at);
                        yield return WallFrame("b2_frame_wall_" + moment, look, at);
                    }
                    var was = new Dictionary<string, float>();
                    Stronger(true, was);
                    try
                    {
                        yield return ScreenFrame("c5_frame_screen_stronger", look, 2.5);
                        yield return WallFrame("c5_frame_wall_stronger", look, 2.5);
                    }
                    finally { Stronger(false, was); }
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
            Assert.AreEqual(Looks.Length * 24 + 2 * 4, _written.Count, string.Join(" ", _written));
        }
    }
}
