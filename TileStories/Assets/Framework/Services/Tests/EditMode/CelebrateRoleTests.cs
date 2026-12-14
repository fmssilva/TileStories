using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Celebration role: each style's default, Off on the same shelf, ConfettiRule's seconds.
    // MD-144, 624. Premium (Glass) the gold seal, Playful (Balloons) the confetti pop; the theme names both; the three presets need their own call.
    [Category("Services")]
    public class CelebrateRoleTests
    {
        private static EffectLibrary Lib => EffectLibraryDefaults.Shared;

        [Test]
        public void EachStyle_ItsLook_AndOffOnTheSameShelf()
        {
            Assert.AreEqual(MotionFamily.Celebrate, EffectRoles.FamilyOf(EffectRoles.Celebrate));
            Assert.AreEqual("Celebration", EffectRoles.NameOf(EffectRoles.Celebrate));
            Assert.AreEqual(ConfettiRule.GoldSeal, EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, EffectRoles.Celebrate).Key);
            Assert.AreEqual(ConfettiRule.ConfettiPop, EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Balloons, EffectRoles.Celebrate).Key);
            var off = EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, EffectRoles.Celebrate, EffectLibraryDefaults.CelebrateOff);
            Assert.AreEqual(("Off", MotionFamily.Celebrate), (off.Motion.Name, off.Motion.Family), "Off is a pick of the shelf");
            Assert.Throws<System.ArgumentException>(() => EffectRoleRule.Resolve(Lib, EffectLibraryDefaults.Glass, EffectRoles.Celebrate, "shine"), "another shelf's preset");
        }

        [Test]
        public void TheSeconds_AreConfettiRules_TheSealOneSecond()
        {
            Assert.AreEqual(1.0f, ConfettiRule.Duration(ConfettiRule.GoldSeal), 1e-6f, "MD-144: the seal 1.0 s");
            Assert.AreEqual(1.2f, ConfettiRule.Duration(ConfettiRule.ConfettiPop), 1e-6f, "the confetti 1.2 s");
            Assert.AreEqual(0f, ConfettiRule.Duration(EffectLibraryDefaults.CelebrateOff), "Off: none");
            foreach (string key in new[] { ConfettiRule.GoldSeal, ConfettiRule.ConfettiPop, EffectLibraryDefaults.CelebrateOff })
                Assert.AreEqual(0, Lib.FindMotion(key).Keyframes.Count, key + ": CelebrateEffect draws it, no keyframes");
        }

        [Test]
        public void TheTheme_GivesBothStylesTheirCelebration()
        {
            var asset = ThemeController.Load(ThemeController.DefaultThemeKey);
            Assert.AreEqual(ConfettiRule.GoldSeal, EffectRoleRule.DefaultOf(UiEffects.Library, EffectLibraryDefaults.Glass, EffectRoles.Celebrate), "Premium");
            Assert.AreEqual(ConfettiRule.ConfettiPop, EffectRoleRule.DefaultOf(UiEffects.Library, EffectLibraryDefaults.Balloons, EffectRoles.Celebrate), "Playful");
            Assert.IsNotNull(asset);
        }
    }
}
