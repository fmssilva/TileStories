// The celebrations through their one owner on the running LivingRoom wall (U-KIT-HELPERS-3).
// A piece's first snap asks Helpers.Celebrate(Snap) on its corners, a later one Resnap, none on Found; app/helpers.json's forms (defaults Rim, Stars) play; a goal's
// stars are the game's, the app's Back closes it and its words read 5:1 over the wall in 4 looks; motion.reduce gives the still forms, sound and vibration off silence the cue; the cost per form (batches, particles, largest filled surface) is written.
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class CelebrateSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";
        private readonly List<GameObject> _hidden = new();
        private IHaptics _haptics;

        [UnitySetUp]
        public IEnumerator Keep()
        {
            _haptics = UiCueService.Haptics;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            CelebrateDemo.Clear();
            if (_haptics != null) UiCueService.Haptics = _haptics;
            AppDesignHost.ApplyHelpers(null);
            if (Session != null)
            {
                WorldStatesDemo.Reset(Session);
                WallArSessionHost.Of(Session).ShowFlat(false);
            }
            foreach (var g in _hidden) if (g != null) g.SetActive(true);
            _hidden.Clear();
            yield return null;
        }

        private static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        private IEnumerator Snapped(List<WorldPiece> into)
        {
            yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.35f), _hidden);
            var piece = WorldStatesDemo.Lay(Session, WorldLayer.Of(Session).Place(Place), Place, false);
            float t = Time.realtimeSinceStartup;
            while (!piece.IsSnapped && Time.realtimeSinceStartup - t < 3f) yield return null;
            yield return Frames(2);
            Assert.IsTrue(piece.IsSnapped, "precondition: the visit flight snapped it");
            into.Add(piece);
        }

        [UnityTest]
        public IEnumerator TheFirstSnap_AsksTheOwner_OnItsCorners_ALaterOneIsSoft_FoundNone()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var piece = got[0];
            var party = piece.View.Party;
            Assert.IsNotNull(party?.Celebration, "the first snap: a celebration");
            Assert.AreEqual((HelperKind.Celebrate, CelebrateKind.Snap, CelebrateRule.Rim), (party.Kind, party.Celebration.Kind, party.Celebration.Form), "the full one, Rim by default");
            CollectionAssert.Contains(Helpers.Of(piece.View).ToList(), party, "in the census, its owner the piece's aids");
            Assert.AreSame(piece.View.Host, party.View.parent, "over the piece's aids host (the world's screen layer)");
            var cam = Camera.main;
            var frame = ScreenFrame.Of(cam);
            var corner = (Vector2)frame.ToPt(cam.WorldToScreenPoint(piece.Spot[0]));
            Assert.Less(Vector2.Distance(corner, party.Celebration.Quad[0]), 2f, "the rim follows the spot's corners on the wall: " + corner + " vs " + party.Celebration.Quad[0]);

            piece.View.Celebrate(piece.CelebrateTarget(cam), SnapParty.Soft, true);
            Assert.AreEqual(CelebrateKind.Resnap, piece.View.Party.Celebration.Kind, "a later snap: the soft one");
            Assert.IsNull(party.View.parent, "the earlier one gave way");
            var soft = piece.View.Party;
            piece.View.Celebrate(piece.CelebrateTarget(cam), SnapAidRule.Party(3, SnapCause.Found), true);
            Assert.AreSame(soft, piece.View.Party, "back after the wall is found: none");
            yield return new WaitForSecondsRealtime(CelebrateRule.RimSeconds + 0.2f);
            Assert.IsNull(soft.View.parent, "the snap's layer left at its end");
        }

        [UnityTest]
        public IEnumerator TheHelpersFile_GivesTheForms_DefaultsRimAndStars_TheGameGivesTheStars()
        {
            AppDesignHost.ApplyHelpers(null);
            Assert.AreEqual((CelebrateRule.Rim, CelebrateRule.Stars), (Helpers.SnapForm, Helpers.GoalForm), "no file: Rim and Stars");
            AppDesignHost.ApplyHelpers(JsonUtility.FromJson<AppHelpersSettings>("{\"celebrate\": {\"snap\": \"neon\", \"goal\": \"fireworks\"}}"));
            Assert.AreEqual((CelebrateRule.Rim, CelebrateRule.Stars), (Helpers.SnapForm, Helpers.GoalForm), "an unknown form: its default");
            AppDesignHost.ApplyHelpers(JsonUtility.FromJson<AppHelpersSettings>("{\"celebrate\": {\"snap\": \"seal\", \"goal\": \"medal\"}}"));
            Assert.AreEqual((CelebrateRule.Seal, CelebrateRule.Medal), (Helpers.SnapForm, Helpers.GoalForm), "the file's picks");
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            Assert.AreEqual(CelebrateRule.Seal, got[0].View.Party.Celebration.Form, "the snap plays the file's form");
            AppDesignHost.ApplyHelpers(null);
            var goal = CelebrateDemo.Goal(Session, CelebrateKind.Goal, null, 2);
            yield return Frames(2);
            Assert.AreEqual((CelebrateRule.Stars, 2), (goal.Celebration.Form, goal.Celebration.Stars.Count), "the goal's stars: the game's 2");
            Assert.AreSame(WorldLayers.Root(WorldLayer.Of(Session), WorldLayerId.ScreenUi), goal.View.parent, "on the Screen UI row");
            yield return new WaitForSecondsRealtime(CelebrateRule.GoalSeconds + 0.2f);
            Assert.IsNotNull(goal.View.parent, "the goal panel stays");
            Assert.AreEqual(2, goal.Celebration.Stars.Lit);
            CelebrateDemo.Clear();
            Assert.IsNull(goal.View.parent, "gone when the game goes on");
        }

        [UnityTest]
        public IEnumerator MotionReduce_GivesTheStillForms_SoundAndVibrationOff_Silence()
        {
            var keys = AppSettings.Service;
            string motion = keys.Raw(ServicesSettings.MotionReduce);
            var haptics = new NullHaptics();
            UiCueService.Haptics = haptics;
            try
            {
                keys.Set(ServicesSettings.MotionReduce, ServicesSettings.MotionReduced);
                var goal = CelebrateDemo.Goal(Session, CelebrateKind.Goal, CelebrateRule.Stars, 3);
                yield return Frames(3);
                Assert.IsTrue(goal.Celebration.Still, "Reduced: the still panel and stars");
                Assert.AreEqual((0, 3), (goal.Celebration.PiecesShown, goal.Celebration.Stars.Lit));
                var got = new List<WorldPiece>();
                yield return Snapped(got);
                var rim = got[0].View.Party.Celebration;
                Assert.IsTrue(rim.Still, "Reduced: the still glow and check");
                Assert.AreEqual((0, 1f), (rim.PiecesShown, rim.CheckScale));
                keys.Set(ServicesSettings.MotionReduce, motion);

                UiCueService.SoundsOn = false;
                UiCueService.VibrationOn = false;
                int played = haptics.Played.Count;
                CelebrateDemo.Goal(Session, CelebrateKind.Goal, CelebrateRule.Stars, 1);
                Assert.AreEqual(("", HapticKind.None), (UiCueService.Last.Sound ?? "", UiCueService.Last.Haptic), "sound and vibration off: a silent cue");
                got[0].View.Celebrate(got[0].CelebrateTarget(Camera.main), SnapParty.Soft, true);
                Assert.AreEqual(played, haptics.Played.Count, "the soft one plays no vibration either");
            }
            finally
            {
                keys.Set(ServicesSettings.MotionReduce, motion);
                UiCueService.SoundsOn = true;
                UiCueService.VibrationOn = true;
            }
        }

        [UnityTest]
        public IEnumerator TheGoal_ClosesOnTheAppsBack_ItsWordsRead5To1_OverTheWall_InFourLooks()
        {
            yield return WorldSceneStage.Flat(Session, Place, new Vector2(0.5f, 0.35f), _hidden);
            var goal = CelebrateDemo.Goal(Session, CelebrateKind.Goal, CelebrateRule.Stars, 3).Celebration;
            yield return Frames(3);
            Assert.AreEqual("inner", AppScreens.Router.Back(), "the app's Back is taken by the goal");
            Assert.IsTrue(goal.Closed && goal.parent == null, "Back closed the goal panel");
            string theme = ThemeController.Theme, mode = ThemeController.Mode;
            try
            {
                foreach (string look in new[] { "premium", "playful" })
                    foreach (string light in new[] { "light", "dark" })
                    {
                        ThemeController.SetTheme(look);
                        ThemeController.SetMode(light);
                        var layer = CelebrateDemo.Goal(Session, CelebrateKind.Goal, CelebrateRule.Stars, 3).Celebration;
                        layer.Pin(CelebrateRule.GoalSeconds);
                        yield return Frames(6);
                        var words = layer.Words;
                        var ink = words.resolvedStyle.color;
                        Texture2D drawn = null, under = null;
                        try
                        {
                            yield return ThemePixelSet.GrabStill("Celebrate_goal_" + look + "_" + light, words, t => drawn = t);
                            words.style.color = Color.clear;
                            words.MarkDirtyRepaint();
                            yield return ThemePixelSet.GrabStill("Celebrate_goal_" + look + "_" + light + "_under", words, t => under = t);
                            var read = ThemePixelSet.RingContrast(drawn, under, new RectInt(0, 0, drawn.width, drawn.height), ink);
                            Assert.Greater(read.InkPixels, 0, "precondition: the goal's words draw in " + look + " " + light);
                            Assert.GreaterOrEqual(read.Ratio, 5f, "\"" + words.text + "\" reads over the wall in " + look + " " + light + ": " + read.Ratio.ToString("F2") + ":1 (worst "
                                + (Color32)read.Worst + ")");
                        }
                        finally
                        {
                            words.style.color = StyleKeyword.Null;
                            if (drawn != null) Object.Destroy(drawn);
                            if (under != null) Object.Destroy(under);
                        }
                        CelebrateDemo.Clear();
                        yield return Frames(2);
                    }
            }
            finally
            {
                ThemeController.SetTheme(theme);
                ThemeController.SetMode(mode);
            }
        }

        private const int Plays = 3;
        private const double Spell = 40;

        private static void OwnDrawingOnly(CelebrateEffect.Layer layer)
        {
            if (layer.Stars != null && layer.Panel != null) layer.Add(layer.Stars);
            foreach (var kit in new[] { (VisualElement)layer.Panel, layer.Next, layer.Words?.parent as TsBadge })
                if (kit != null) kit.style.visibility = Visibility.Hidden;
        }

        private IEnumerator Measure(WorldPiece piece, (string Name, CelebrateKind Kind, string Form, int Stars) f, bool own, List<double> added, System.Action<CelebrateEffect.Layer> seen)
        {
            for (int play = 0; play < Plays * 3 && added.Count < Plays; play++)
            {
                var before = new List<double>();
                yield return Batches(before, 0.5f);
                var h = f.Kind is CelebrateKind.Snap or CelebrateKind.Resnap ? CelebrateDemo.On(piece, f.Kind, f.Form) : CelebrateDemo.Goal(Session, f.Kind, f.Form, f.Stars);
                var layer = h.Celebration;
                if (own) OwnDrawingOnly(layer);
                var during = new List<double>();
                yield return Batches(during, Mathf.Min(layer.Duration, CelebrateRule.GoalSeconds), () => seen(layer));
                double add = Median(during) - Median(before);
                if (System.Math.Abs(add) < Spell) added.Add(add);
                CelebrateDemo.Clear();
                yield return Frames(2);
            }
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator TheCostPerForm_IsWithinThePhoneBudget_AndWritten()
        {
            var got = new List<WorldPiece>();
            yield return Snapped(got);
            var piece = got[0];
            piece.View.Party?.Dispose();
            var lines = new List<string>
            {
                "U-KIT-HELPERS-3 \u00b7 celebration cost per form, Editor Play Mode on the LivingRoom flat wall (390 x 844 pt).",
                "Rule: the budget counts the celebration's own drawing - glow, light run, wave, check, rays, sparks, stars (TsStars), medal - and not the kit parts it sits in"
                    + " (the goal's glass panel, its words, the chip and the CTA: hidden for the 'own' number, shown for the 'with kit parts' one).",
                "Budget: <= " + CelebrateRule.DrawCallBudget + " batches added, <= " + CelebrateRule.ParticleBudget + " particles, no full-screen flash (largest filled surface - glow,"
                    + " panel, medal - under 50 % of the screen; particles fly, they fill nothing).",
                "Batches added = the median of " + Plays + " plays, each the median over the form's life minus the median of the 0.5 s just before it, same look;"
                    + " a play the Editor scene's own spells (about 80 batches up or down for a second) moved by " + Spell + " or more is played again.",
            };
            var over = new List<string>();
            var screen = ScreenFrame.Of(Camera.main);
            float screenArea = (float)(screen.W * screen.H);
            foreach (string look in new[] { "premium", "playful" })
            {
                ThemeController.SetTheme(look);
                yield return Frames(3);
                foreach (var f in CelebrateDemo.Forms)
                {
                    float filled = 0f;
                    int peak = 0;
                    bool kitParts = f.Kind is CelebrateKind.Goal or CelebrateKind.Route;
                    var own = new List<double>();
                    yield return Measure(piece, (f.Name, f.Kind, f.Form, f.Stars), kitParts, own, l =>
                    {
                        peak = Mathf.Max(peak, l.PiecesPeak);
                        if (!kitParts) filled = Mathf.Max(filled, Filled(l));
                    });
                    var whole = new List<double>();
                    if (kitParts) yield return Measure(piece, (f.Name, f.Kind, f.Form, f.Stars), false, whole, l => filled = Mathf.Max(filled, Filled(l)));
                    double added = Median(own);
                    float share = filled / screenArea;
                    lines.Add(look + " \u00b7 " + f.Name + ": +" + added.ToString("F1", CultureInfo.InvariantCulture) + " batches (own; plays "
                        + string.Join(", ", own.Select(x => x.ToString("F0", CultureInfo.InvariantCulture))) + ")"
                        + (kitParts ? ", +" + Median(whole).ToString("F1", CultureInfo.InvariantCulture) + " with kit parts" : "")
                        + ", " + peak + " particles (peak), largest filled surface " + (share * 100f).ToString("F0", CultureInfo.InvariantCulture) + " % of the screen");
                    if (own.Count == 0) over.Add(look + " " + f.Name + ": no play free of the Editor's spells");
                    if (peak > CelebrateRule.ParticleBudget) over.Add(look + " " + f.Name + ": " + peak + " particles");
                    if (share >= 0.5f) over.Add(look + " " + f.Name + ": a full-screen flash");
                    if (added > CelebrateRule.DrawCallBudget) over.Add(look + " " + f.Name + ": +" + added + " batches");
                }
            }
            ThemeController.SetTheme("premium");
            string to = Path.Combine(Application.dataPath, "..", "..", "TestEvidence", "rounds", "U-KIT-HELPERS-3");
            Directory.CreateDirectory(to);
            File.WriteAllText(Path.Combine(to, "cost.txt"), string.Join("\n", lines) + "\n");
            CollectionAssert.IsEmpty(over, "every form within the phone budget");
        }

        private static float Filled(CelebrateEffect.Layer layer)
        {
            float most = 0f;
            foreach (var el in new VisualElement[] { layer.Glow, layer.Panel, layer.Medal })
                if (el != null) most = Mathf.Max(most, el.worldBound.width * el.worldBound.height);
            return most;
        }

        private static double Median(List<double> v)
        {
            if (v.Count == 0) return 0;
            var s = v.OrderBy(x => x).ToList();
            return s[s.Count / 2];
        }

        private static IEnumerator Batches(List<double> into, float seconds, System.Action each = null)
        {
            using var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
            float t = Time.realtimeSinceStartup;
            yield return null;
            while (Time.realtimeSinceStartup - t < seconds)
            {
                yield return null;
                into.Add(batches.LastValue);
                each?.Invoke();
            }
        }
    }
}
