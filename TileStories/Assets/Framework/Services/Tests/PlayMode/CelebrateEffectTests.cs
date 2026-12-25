// The celebration forms on the gallery's panel, both styles, injected clock.
// The Celebration role is a door to 1.2.7's snap form (Rim by default; the shelf's picks play Seal and Burst, Off nothing); Rim's run, wave, sparks or stars and check on
// their times; the goal Stars pop 1-2-3, Medal spins in, Confetti; every goal takes the game's Next, catches taps, closes on Next or Back; Reduce Motion: the still forms.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.DevTools;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    [Category("Services")]
    public class CelebrateEffectTests
    {
        private const string ScenePath = FrameworkPaths.ComponentGalleryScene;
        private ComponentGalleryHarness _harness;
        private VisualElement _layer;
        private UiEffectDriver _driver;
        private double _now;
        private MotionLevel _motionBefore;
        private bool _cutBefore;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _motionBefore = ThemeController.Motion;
            _cutBefore = ThemeController.ReduceCut;
            ThemeController.SetMotion(MotionLevel.Follow, false);
            Helpers.ResetStaticState();
#if UNITY_EDITOR
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            Assert.Ignore("Needs the Editor to load the gallery scene by path.");
#endif
            for (int i = 0; i < 60 && _harness == null; i++)
            {
                _harness = Object.FindFirstObjectByType<ComponentGalleryHarness>();
                yield return null;
            }
            Assert.IsNotNull(_harness, "the gallery scene holds ComponentGalleryHarness");
            _layer = new VisualElement { name = "celebrate-test-layer" };
            _layer.style.position = Position.Absolute;
            _layer.style.left = 0;
            _layer.style.top = 0;
            _layer.style.width = 390;
            _layer.style.height = 844;
            _harness.GetComponent<UIDocument>().rootVisualElement.Add(_layer);
            _now = 0;
            _driver = new UiEffectDriver(() => _now, false);
            UiEffects.Driver = _driver;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            UiEffects.ResetStaticState();
            Helpers.ResetStaticState();
            ThemeController.SetMotion(_motionBefore, _cutBefore);
            var scene = SceneManager.GetSceneByPath(ScenePath);
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterCelebrateEffectTest"));
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private VisualElement Stage(string style)
        {
            _layer.Clear();
            var table = ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));
            var stage = new VisualElement { name = "stage" };
            stage.style.position = Position.Absolute;
            stage.style.width = 390;
            stage.style.height = 844;
            ThemeController.ApplyLook(stage, table.Themes.First(t => table.StyleOf(t) == style), "light");
            _layer.Add(stage);
            return stage;
        }

        private VisualElement Subject(string style)
        {
            var el = new VisualElement { name = "subject" };
            el.style.position = Position.Absolute;
            el.style.left = 100;
            el.style.top = 300;
            el.style.width = 160;
            el.style.height = 100;
            Stage(style).Add(el);
            return el;
        }

        private void At(double seconds)
        {
            _now = seconds;
            _driver.Tick();
        }

        private static HelperTarget Spot(VisualElement host)
        {
            var t = HelperTarget.On(host, "spot-celebration");
            t.Anchor = new Rect(100, 300, 160, 100);
            return t;
        }

        [UnityTest]
        public IEnumerator TheRole_IsADoor_ToTheSnapForm_RimByDefault_TheShelfsPicksSealAndBurst_OffNothing()
        {
            var el = Subject(EffectLibraryDefaults.Glass);
            yield return null;
            int done = 0;
            var h = UiEffects.Play(el, EffectRoles.Celebrate, done: () => done++);
            Assert.AreEqual(CelebrateRule.RimSeconds, (float)h.DurationS, 1e-4f, "Rim: 1.2 s");
            var layer = CelebrateEffect.LayerOf(el);
            Assert.AreEqual((CelebrateKind.Snap, CelebrateRule.Rim), (layer.Kind, layer.Form), "no pick: 1.2.7's snap form, Rim");
            At(h.DurationS);
            yield return null;
            Assert.AreEqual(1, done, "done once");
            Assert.IsNull(CelebrateEffect.LayerOf(el), "a snap leaves at its end");

            Helpers.Use(2, HelperLookRule.Ellipse, snap: CelebrateRule.Burst);
            UiEffects.Play(el, EffectRoles.Celebrate);
            Assert.AreEqual(CelebrateRule.Burst, CelebrateEffect.LayerOf(el).Form, "the door follows 1.2.7's pick");
            CelebrateEffect.LayerOf(el).RemoveFromHierarchy();
            UiEffects.Play(el, EffectRoles.Celebrate, ConfettiRule.GoldSeal);
            var seal = CelebrateEffect.LayerOf(el);
            Assert.AreEqual(CelebrateRule.Seal, seal.Form, "the shelf's gold seal: Seal");
            Assert.AreEqual(AppWords.Get("celebrate_in_place"), seal.Words.text);
            At(h.DurationS + 0.5);
            Assert.AreEqual(ConfettiRule.SealStroke(0.5f), seal.Stroke, 1e-4f, "the seal's stroke on its curve");
            seal.RemoveFromHierarchy();
            done = 0;
            UiEffects.Play(el, EffectRoles.Celebrate, EffectLibraryDefaults.CelebrateOff, done: () => done++);
            Assert.IsNull(CelebrateEffect.LayerOf(el), "Off: no layer");
            Assert.AreEqual(1, done, "done once");
        }

        [UnityTest]
        public IEnumerator Rim_RunsTheLight_ThenTheWave_ThenSparksOrStars_AndTheCheck([Values(EffectLibraryDefaults.Glass, EffectLibraryDefaults.Balloons)] string style)
        {
            var stage = Stage(style);
            yield return null;
            var h = Helpers.Celebrate(CelebrateKind.Snap, Spot(stage), this);
            var layer = h.Celebration;
            yield return null;
            Assert.IsNotNull(layer.Glow, "the gold glow behind");
            Assert.IsNotNull(layer.Check, "the small check");
            At(0.05);
            Assert.AreEqual(0f, layer.CheckScale, "no check yet");
            Assert.Less(layer.Run, 0f, "the light waits");
            At(0.4);
            Assert.That(layer.Run, Is.InRange(0f, 1f), "0.4 s: the light runs round the edge");
            Assert.Greater(layer.GlowStrength, 0.5f, "the glow swelled");
            At(0.7);
            Assert.Greater(layer.WaveGrow, 0f, "0.7 s: the wave on the wall");
            At(0.9);
            yield return null;
            int pieces = style == EffectLibraryDefaults.Glass ? CelebrateRule.RimSparks : CelebrateRule.RimStars;
            Assert.That(layer.PiecesShown, Is.InRange(1, pieces), style + ": 10 sparks or 8 stars");
            Assert.Greater(layer.CheckScale, 0.9f, "the check in the corner");
            var corner = layer.Check.layout.center;
            Assert.AreEqual(260f, corner.x, 2f, "the check on the spot's top right corner");
            Assert.AreEqual(300f, corner.y, 2f);
            At(CelebrateRule.RimSeconds);
            yield return null;
            Assert.IsNull(layer.parent, "gone at its end");
            CollectionAssert.DoesNotContain(Helpers.Live, h, "and off the census");
        }

        [UnityTest]
        public IEnumerator TheResnap_IsTheRunAndTheCheck_NoWaveNoSparks()
        {
            var stage = Stage(EffectLibraryDefaults.Glass);
            yield return null;
            var layer = Helpers.Celebrate(CelebrateKind.Resnap, Spot(stage), this).Celebration;
            Assert.AreEqual((CelebrateKind.Resnap, CelebrateRule.Rim), (layer.Kind, layer.Form));
            for (double t = 0; t <= CelebrateRule.ResnapSeconds; t += 0.1)
            {
                At(t);
                Assert.AreEqual(0f, layer.WaveGrow, "no wave");
                Assert.AreEqual(0, layer.PiecesShown, "no sparks");
                Assert.AreEqual(0f, layer.GlowStrength, "no glow");
            }
            At(0.3);
            Assert.That(layer.Run, Is.InRange(0f, 1f), "the light runs");
            At(0.8);
            Assert.Greater(layer.CheckScale, 0.9f, "the check");
        }

        [UnityTest]
        public IEnumerator TheGoalStars_PopOneTwoThree_TheGamesCount_TheGoldNext_AndTheyStay([Values(0, 1, 3)] int stars)
        {
            var stage = Stage(EffectLibraryDefaults.Glass);
            yield return null;
            var t = HelperTarget.On(stage, "goal");
            t.Stars = stars;
            t.Next = () => { };
            var h = Helpers.Celebrate(CelebrateKind.Goal, t, this);
            var layer = h.Celebration;
            yield return null;
            Assert.AreEqual((CelebrateKind.Goal, CelebrateRule.Stars), (layer.Kind, layer.Form), "the goal's default: Stars");
            Assert.AreEqual(stars, layer.Stars.Count, "the stars the game gives");
            Assert.AreEqual(AppWords.Get("celebrate_goal"), layer.Words.text);
            Assert.AreEqual(AppWords.Get("celebrate_next"), layer.Next.Words, "the game's action, in the gold CTA");
            At(CelebrateRule.StarAt(0) + 0.1);
            if (stars >= 2)
            {
                Assert.Greater(layer.Stars.ScaleOf(0), 0f, "the first star pops");
                Assert.AreEqual(0f, layer.Stars.ScaleOf(1), "the second waits");
            }
            At(CelebrateRule.GoalSeconds);
            yield return null;
            Assert.AreEqual(stars, layer.Stars.Lit, "every given star lit");
            Assert.LessOrEqual(layer.PiecesPeak, CelebrateRule.ParticleBudget, "within the budget");
            Assert.IsNotNull(layer.parent, "the goal panel stays");
            Assert.IsTrue(layer.Rays, "slow rays behind");
            h.Dispose();
            Assert.IsNull(layer.parent, "gone with its handle");
        }

        [UnityTest]
        public IEnumerator TheMedal_SpinsIn_ForARoute_AndConfettiIsAnOption([Values(EffectLibraryDefaults.Glass, EffectLibraryDefaults.Balloons)] string style)
        {
            var stage = Stage(style);
            yield return null;
            var medal = Helpers.Celebrate(CelebrateKind.Route, HelperTarget.On(stage, "route"), this).Celebration;
            Assert.AreEqual(CelebrateRule.Medal, medal.Form, "a route: the Medal, whatever the goal form");
            Assert.AreEqual(AppWords.Get("celebrate_route"), medal.Words.text);
            At(0.2);
            Assert.Less(Mathf.Abs(medal.MedalTurn), 1f, "spinning");
            At(CelebrateRule.SpinS + 0.1);
            Assert.AreEqual(1f, medal.MedalTurn, 1e-4f, "face on");
            Assert.LessOrEqual(medal.PiecesPeak, CelebrateRule.ParticleBudget);
            Helpers.Use(2, HelperLookRule.Ellipse, goal: CelebrateRule.Confetti);
            var confetti = Helpers.Celebrate(CelebrateKind.Goal, HelperTarget.On(stage, "confetti"), this).Celebration;
            Assert.AreEqual(CelebrateRule.Confetti, confetti.Form);
            At(CelebrateRule.SpinS + 0.3);
            Assert.That(confetti.PiecesShown, Is.InRange(1, CelebrateRule.ParticleBudget));
        }

        private static void Submit(VisualElement button)
        {
            using var e = NavigationSubmitEvent.GetPooled();
            e.target = button;
            button.SendEvent(e);
        }

        [UnityTest]
        public IEnumerator EveryGoalForm_TakesTheGamesNext_ClosesOnNext_OrOnBack_AndCatchesTaps(
            [Values(CelebrateRule.Stars, CelebrateRule.Medal, CelebrateRule.Confetti, "route")] string form, [Values(false, true)] bool back)
        {
            var stage = Stage(EffectLibraryDefaults.Balloons);
            yield return null;
            int went = 0;
            var t = HelperTarget.On(stage, "goal");
            t.Stars = 2;
            t.Next = () => went++;
            if (form != "route") t.Form = form;
            var h = Helpers.Celebrate(form == "route" ? CelebrateKind.Route : CelebrateKind.Goal, t, this);
            var layer = h.Celebration;
            yield return null;
            At(CelebrateRule.MedalSeconds + 0.5);
            yield return null;
            Assert.AreEqual(form == "route" ? CelebrateRule.Medal : form, layer.Form);
            Assert.IsNotNull(layer.parent, form + ": a goal stays until the game goes on");
            Assert.AreEqual((DisplayStyle.Flex, AppWords.Get("celebrate_next")), (layer.Next.resolvedStyle.display, layer.Next.Words), form + ": the game's action in the CTA");
            var catcher = layer.Catch;
            Assert.IsNotNull(catcher, form + ": a part that catches taps");
            var inside = catcher.worldBound;
            var picked = stage.panel.Pick(new Vector2(inside.xMin + 4f, inside.center.y));
            Assert.IsTrue(picked != null && (picked == catcher || catcher.Contains(picked)), form + ": a tap on the panel stays on it, never the wall behind (" + picked?.name + ")");
            if (back) Assert.IsTrue(Helpers.Back(), form + ": Back closes the goal");
            else Submit(layer.Next);
            yield return null;
            Assert.AreEqual(back ? 0 : 1, went, form + ": Next runs the game's action once; Back only closes");
            Assert.IsTrue(layer.Closed && layer.parent == null, form + ": closed");
            Assert.IsFalse(Helpers.Back(), "nothing left for Back");
        }

        [UnityTest]
        public IEnumerator ReduceMotion_TheStillForms_NoPieces([Values(EffectLibraryDefaults.Glass, EffectLibraryDefaults.Balloons)] string style)
        {
            var stage = Stage(style);
            stage.AddToClassList(UiMotion.ReducedClass);
            yield return null;
            var rim = Helpers.Celebrate(CelebrateKind.Snap, Spot(stage), this).Celebration;
            var t = HelperTarget.On(stage, "goal");
            t.Stars = 2;
            var stars = Helpers.Celebrate(CelebrateKind.Goal, t, this).Celebration;
            At(0.5);
            Assert.IsTrue(rim.Still && stars.Still, style + ": the still forms");
            Assert.AreEqual((0, 1f, 1f), (rim.PiecesShown, rim.GlowStrength, rim.CheckScale), "the still glow and the check");
            var again = Helpers.Celebrate(CelebrateKind.Resnap, Spot(stage), this).Celebration;
            At(0.5);
            Assert.AreEqual((0f, 1f), (again.GlowStrength, again.CheckScale), "a re-snap under Reduce: the still check only");
            Assert.Less(rim.Run, 0f, "no run");
            Assert.AreEqual((0, 2), (stars.PiecesShown, stars.Stars.Lit), "still stars, no sparks");
        }
    }
}
