using System;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Effects library's roles and picks: defaults per style, own picks, overshoot.
    // 15 roles (the Celebration, MD-624), every style a default for each, a part's own pick first, a pick from another shelf an error; the nine shared presets are EnterExitPresetRule's; Glass never overshoots, Balloons'
    // entrances do.
    [Category("Services")]
    public class EffectRoleRuleTests
    {
        private static EffectLibrary Lib => EffectLibraryDefaults.Shared;
        private static readonly string[] Styles = { EffectLibraryDefaults.Glass, EffectLibraryDefaults.Balloons };

        [Test]
        public void FifteenRoles_TenMotion_ThreeSounds_TwoHaptics()
        {
            Assert.AreEqual(15, EffectRoles.All.Count);
            Assert.AreEqual(EffectRoles.All.Count, EffectRoles.All.Distinct().Count(), "each role once");
            Assert.AreEqual(10, EffectRoles.All.Count(r => EffectRoles.ChannelOf(r) == EffectChannel.Motion));
            Assert.AreEqual(3, EffectRoles.All.Count(r => EffectRoles.ChannelOf(r) == EffectChannel.Sound));
            Assert.AreEqual(2, EffectRoles.All.Count(r => EffectRoles.ChannelOf(r) == EffectChannel.Haptic));
            CollectionAssert.AreEqual(EffectRoles.All.Where(r => EffectRoles.ChannelOf(r) == EffectChannel.Motion), EffectRoles.Motion);
            Assert.Throws<ArgumentException>(() => EffectRoles.ChannelOf("wobble"), "an unknown role is an error");
        }

        [Test]
        public void EveryStyle_ADefaultForEveryRole_OfItsOwnShelf()
        {
            foreach (string style in Styles)
                foreach (string role in EffectRoles.All)
                {
                    var p = EffectRoleRule.Resolve(Lib, style, role);
                    Assert.IsTrue(p.FromStyle, style + " " + role + ": the style's own");
                    switch (p.Channel)
                    {
                        case EffectChannel.Motion: Assert.AreEqual(EffectRoles.FamilyOf(role), p.Motion.Family, style + " " + role); break;
                        case EffectChannel.Sound: Assert.IsNotNull(p.Sound, style + " " + role); break;
                        default: Assert.IsNotNull(p.Haptic, style + " " + role); break;
                    }
                }
        }

        [Test]
        public void TheV7eDefaults_GlassCalm_BalloonsBouncy()
        {
            string Of(string style, string role) => EffectRoleRule.Resolve(Lib, style, role).Key;
            CollectionAssert.AreEqual(new[] { "rise", "grow", "rise", "exit_fade", "dim_shrink", "shine", "zoom_preview", "swipe", "parallax", "gold_seal", "tick", "open", "found", "selection_tick", "success" },
                EffectRoles.All.Select(r => Of(EffectLibraryDefaults.Glass, r)));
            CollectionAssert.AreEqual(new[] { "bounce_in", "bounce_anchor", "side", "shrink_away", "lip_down", "wiggle", "pop_page", "card_deck", "parallax_soft", "confetti_pop", "pop", "boop", "reward_chime", "light", "reward" },
                EffectRoles.All.Select(r => Of(EffectLibraryDefaults.Balloons, r)));
        }

        [Test]
        public void APartsOwnPick_Wins_FromTheStyleTakesTheDefault()
        {
            var own = EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, EffectRoles.Press, "squash");
            Assert.AreEqual(("squash", false), (own.Key, own.FromStyle));
            foreach (string style in new[] { null, "", EffectRoleRule.FromTheStyle })
                Assert.AreEqual("dim_shrink", EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, EffectRoles.Press, style).Key);
            Assert.AreEqual("hmm", EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Balloons, EffectRoles.SuccessSound, "hmm").Sound.Key);
        }

        [Test]
        public void APickFromAnotherShelf_OrAnUnknownStyle_IsAnError()
        {
            Assert.Throws<ArgumentException>(() => EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, EffectRoles.EnterContent, "dim_shrink"), "a press preset for an entrance");
            Assert.Throws<ArgumentException>(() => EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, EffectRoles.PressHaptic, "tick"), "a sound for a haptic");
            Assert.Throws<ArgumentException>(() => EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, EffectRoles.Press, "nope"), "no such preset");
            Assert.Throws<ArgumentException>(() => EffectRoleRule.Resolve(Lib, "neon", EffectRoles.Press), "no such style");
        }

        [Test]
        public void TheNineSharedPresets_AreEnterExitPresetRules_InTheLibrarysOrder()
        {
            var shaped = Lib.Motion.Where(m => m.Shape != null).ToList();
            CollectionAssert.AreEqual(new[] { "rise", "pop", "fade", "grow", "reveal", "drop", "slide", "side", "exit_fade" }, shaped.Select(m => m.Key));
            CollectionAssert.AreEqual(shaped.Select(m => m.Key), EnterExitPresetRule.Presets.Select(p => p.Key));
            Assert.IsTrue(shaped.All(m => !m.Provisional), "the nine are final (round L1b)");
            Assert.AreEqual(Lib.Motion.Count, Lib.Motion.Select(m => m.Key).Distinct().Count(), "each motion key once");
        }

        // Glass: no motion role overshoots its rest (its eases never pass 1); Balloons: its entrances swell past rest and settle
        [Test]
        public void Glass_NeverOvershoots_BalloonsEntrances_SpringPastRest()
        {
            foreach (string role in EffectRoles.Motion)
            {
                var glass = EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, role).Motion;
                if (glass.Keyframes.Count == 0) continue;
                // - the Premium theme's emphasis ease is ease-out-circ (theme.json); a literal curve is its own
                string ease = glass.EaseToken.StartsWith("--") ? "ease-out-circ" : glass.EaseToken;
                double peak = Enumerable.Range(0, 201).Select(i => EffectCurveRule.Sample(glass, MotionForm.Play, i / 200.0, ease).ScaleX).Max();
                double top = glass.Keyframes.Max(k => k.ScaleX);
                Assert.LessOrEqual(peak, top + 1e-6, "Glass " + role + " (" + glass.Name + "): never past its keyframes");
            }
            foreach (string role in new[] { EffectRoles.EnterContent, EffectRoles.EnterPanel })
            {
                var b = EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Balloons, role).Motion;
                double peak = Enumerable.Range(0, 201).Select(i => EffectCurveRule.Sample(b, MotionForm.Play, i / 200.0, b.EaseToken).ScaleX).Max();
                Assert.Greater(peak, 1.01, "Balloons " + role + " (" + b.Name + "): swells past rest");
                Assert.Less(peak, 1.06, "...gently");
                Assert.AreEqual(1, EffectCurveRule.Sample(b, MotionForm.Play, 1, b.EaseToken).ScaleX, 1e-9, "...and settles at rest");
            }
        }
    }
}
