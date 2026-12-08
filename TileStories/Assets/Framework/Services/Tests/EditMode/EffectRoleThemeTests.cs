using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Tests
{
    // U-FX3 (E3): the 14 effect roles live per style in the theme (App > 1.2.9); the kit reads them over the Framework's defaults; the
    // press and the tap's sound and haptic go through the roles; AT-C1's Glass press and page open.
    [Category("Services")]
    public class EffectRoleThemeTests
    {
        private static ThemeAsset Theme() => ThemeController.Load(ThemeController.DefaultThemeKey);

        [Test]
        public void TheTheme_GivesBothStylesEveryRole_EachOnItsOwnShelf()
        {
            var theme = Theme();
            var lib = UiEffects.FromTheme(theme);
            foreach (string style in new[] { EffectLibraryDefaults.Glass, EffectLibraryDefaults.Balloons })
            {
                var st = theme.Styles.First(s => s.key == style);
                CollectionAssert.AreEquivalent(EffectRoles.All, st.effects.Select(e => e.role), style + ": the 14 roles in the theme");
                foreach (string role in EffectRoles.All)
                    Assert.DoesNotThrow(() => EffectRoleRule.Resolve(lib, style, role), style + " " + role + ": a preset of its shelf");
            }
            // - Glass calm, Balloons bouncy (AT-07)
            Assert.AreEqual(("rise", "dim_shrink", "tick"), (EffectRoleRule.DefaultOf(lib, "glass", EffectRoles.EnterContent),
                EffectRoleRule.DefaultOf(lib, "glass", EffectRoles.Press), EffectRoleRule.DefaultOf(lib, "glass", EffectRoles.TapSound)));
            Assert.AreEqual(("bounce_in", "lip_down", "pop"), (EffectRoleRule.DefaultOf(lib, "balloons", EffectRoles.EnterContent),
                EffectRoleRule.DefaultOf(lib, "balloons", EffectRoles.Press), EffectRoleRule.DefaultOf(lib, "balloons", EffectRoles.TapSound)));
        }

        [Test]
        public void AStylesPick_OverlaysOnlyItsRole_AndANewStyleStartsFromGlass()
        {
            var lib = EffectLibraryDefaults.WithStyles(EffectLibraryDefaults.Shared,
                new[] { ("glass", EffectRoles.Press, "squash"), ("glass", EffectRoles.Exit, ""), ("ink", EffectRoles.Attention, "wiggle") });
            Assert.AreEqual("squash", EffectRoleRule.DefaultOf(lib, "glass", EffectRoles.Press), "the pick");
            Assert.AreEqual("exit_fade", EffectRoleRule.DefaultOf(lib, "glass", EffectRoles.Exit), "an empty pick keeps the default");
            Assert.AreEqual("lip_down", EffectRoleRule.DefaultOf(lib, "balloons", EffectRoles.Press), "another style untouched");
            Assert.AreEqual(("wiggle", "rise"), (EffectRoleRule.DefaultOf(lib, "ink", EffectRoles.Attention), EffectRoleRule.DefaultOf(lib, "ink", EffectRoles.EnterContent)),
                "a new style: its pick over Glass's");
            Assert.AreEqual("dim_shrink", EffectRoleRule.DefaultOf(EffectLibraryDefaults.Shared, "glass", EffectRoles.Press), "the shared library unchanged");
        }

        [Test]
        public void GlassPress_IsDimAndShrink_95PercentAnd8PercentDimmer()
        {
            var press = EffectLibraryDefaults.Shared.FindMotion("dim_shrink");
            var deepest = EffectCurveRule.Sample(press, MotionForm.Play, 0.3, "linear", 0, 100, 40, 1, 0);
            Assert.AreEqual(0.95, deepest.ScaleX, 1e-6, "AT-C1: 0.95");
            Assert.AreEqual(0.95, deepest.ScaleY, 1e-6, "both axes");
            Assert.AreEqual(0.92, deepest.Opacity, 1e-6, "AT-C1: 8 % dim");
            var rest = EffectCurveRule.Sample(press, MotionForm.Play, 1, "linear", 0, 100, 40, 1, 0);
            Assert.AreEqual((1.0, 1.0), (rest.ScaleX, rest.Opacity), "back at rest");
            var reducedForm = EffectRoleRule.FormOf(press, new MotionResolved(true, false, MotionReason.Wall), ReducedTransition.Fade);
            var reduced = EffectCurveRule.Sample(press, reducedForm, 0.3, "linear", 0, 100, 40, 1, 0);
            Assert.AreEqual((1.0, 1.0), (reduced.ScaleX, reduced.ScaleY), "Reduce Motion: the press never shrinks (the shade may stay)");
        }

        [Test]
        public void ThePageOpens_OnThePageOpenToken_About0Point3Seconds()
        {
            Assert.AreEqual("--ts-duration-page-open", OriginZoomRule.OpenDuration);
            Assert.AreEqual("--ts-duration-page-close", OriginZoomRule.CloseDuration);
            Assert.AreEqual(0.3, EnterExitPresetRule.Seconds(UiMotion.TokenReader(null)("--ts-duration-page-open")), 1e-6, "AT-C1: ~0.3 s");
            Assert.AreEqual("--ts-duration-page-open", EffectLibraryDefaults.Shared.FindMotion("zoom_preview").DurationToken, "the page presets on it");
        }

        [Test]
        public void ACue_PlaysThroughTheStylesRoles_ItsSwitchesStillDecide()
        {
            CollectionAssert.AreEqual(new[] { (EffectRoles.TapSound, EffectRoles.PressHaptic), (EffectRoles.OpenSound, EffectRoles.PressHaptic),
                (EffectRoles.SuccessSound, EffectRoles.SuccessHaptic), ((string)null, (string)null) },
                new[] { UiCueRule.Tap, UiCueRule.Open, UiCueRule.Found, UiCueRule.SoftOops }.Select(EffectRoles.CueRoles).ToArray());
            var settings = new UiCueSettings { sound = true };
            var own = UiCueRule.Decide(settings, UiCueRule.Tap, true, true);
            Assume.That(own.Sound, Is.Not.Empty, "the tap cue sounds by default");
            var role = UiCueRule.Decide(settings, UiCueRule.Tap, true, true, "found", HapticKind.Heavy);
            Assert.AreEqual(("found", HapticKind.Heavy), (role.Sound, role.Haptic), "the role's clip and haptic");
            Assert.AreEqual(own.Volume, role.Volume, "the cue's volume");
            Assert.AreEqual(own.Sound, UiCueRule.Decide(settings, UiCueRule.Tap, true, true, "", null).Sound, "a draft role sound (no clip): the cue's own");
            var off = UiCueRule.Decide(settings, UiCueRule.Tap, false, false, "found", HapticKind.Heavy);
            Assert.AreEqual(("", HapticKind.None), (off.Sound, off.Haptic), "the visitor's switches off: nothing");
        }
    }
}
