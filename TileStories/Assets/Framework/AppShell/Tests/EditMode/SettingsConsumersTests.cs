// The keys' readers: the profile, the UI cues and the motion gate.
// The run's own visitor store holds the picks; the theme, the device and the cue settings are put back after each case.
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("AppShell")]
    public class SettingsConsumersTests
    {
        private string _style, _mode, _text;
        private MotionLevel _motion;
        private bool _cut;
        private IDeviceAppearance _device;
        private IHaptics _haptics;
        private EditorWindow _window;

        private static TileStories.Services.SettingsService Keys => AppSettings.Service;

        [SetUp]
        public void SetUp()
        {
            (_style, _mode, _text, _motion, _cut) = (ThemeController.Theme, ThemeController.Mode, ThemeController.Text, ThemeController.Motion, ThemeController.ReduceCut);
            _device = AppProfile.Device;
            _haptics = UiCueService.Haptics;
            AppProfile.Device = new StandInDeviceAppearance();
            AppProfileHost.Compose();
            AppProfile.Service.Forget();
            foreach (var k in Keys.Keys)
                if (k.Stored) Keys.Set(k.Id, "");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var k in Keys.Keys)
                if (k.Stored) Keys.Set(k.Id, "");
            AppProfile.Service.Forget();
            AppProfile.Device = _device;
            AppProfileHost.ResetStaticState();
            ThemeController.SetTheme(_style);
            ThemeController.SetMode(_mode);
            ThemeController.SetText(_text);
            ThemeController.SetMotion(_motion, _cut);
            UiCueService.ResetStaticState();
            UiCueService.Haptics = _haptics;
            if (_window != null) _window.Close();
            _window = null;
        }

        [Test]
        public void TheProfile_ReadsAndWritesThroughTheKeys_AKeySetElsewhereResolvesOnce()
        {
            var profile = AppProfile.Service;
            int changed = 0;
            profile.Changed += () => changed++;
            Keys.Set(ServicesSettings.LookText, "l");
            Assert.AreEqual(("l", 1), (profile.Profile.text, changed), "a key set through the service: the profile resolves once");
            Assert.AreEqual("l", ThemeController.Text, "and reaches the theme");
            profile.Set(ProfileService.Text, "xl", ProfileService.SettingsSource);
            Assert.AreEqual(("xl", 2), (Keys.Choice(ServicesSettings.LookText), changed), "the profile's pick is the key's value, one Changed");
            Assert.AreEqual(ServicesSettings.LookText, ProfileService.IdOf(ProfileService.Text));
            AppSettingsKeys.Compose();
            Keys.Set(ServicesSettings.LookText, "s");
            Assert.AreEqual("s", AppProfile.Service.Profile.text, "the keys composed again: the profile follows the new service");
        }

        [Test]
        public void MotionReduce_FullCalmReduced_ReachesTheOneGate_AndTellsTheLiveParts()
        {
            int told = 0;
            System.Action tell = () => told++;
            ThemeController.MotionChanged += tell;
            try
            {
                Keys.Set(ServicesSettings.MotionReduce, ServicesSettings.MotionReduced);
                Assert.AreEqual((MotionLevel.Reduced, 1), (ThemeController.Motion, told), "Reduced: the gate is reduced, the live parts told once");
                Assert.IsTrue(UiMotion.MotionNow().Reduce);
                Keys.Set(ServicesSettings.MotionReduce, ServicesSettings.MotionCalm);
                Assert.AreEqual(MotionLevel.Calm, ThemeController.Motion, "Calm is the visitor's to pick now");
                Assert.AreEqual(MotionForm.Off, MotionRule.Of(MotionRule.AmbientLoop, UiMotion.MotionNow(), ReducedTransition.Fade), "Calm stops the loops");
                ((StandInDeviceAppearance)AppProfile.Device).ReduceMotion = true;
                Keys.Set(ServicesSettings.MotionReduce, ServicesSettings.MotionFull);
                Assert.AreEqual(MotionLevel.Follow, ThemeController.Motion, "Full: the phone's Reduce Motion is not followed");
                Keys.Set(ServicesSettings.MotionReduce, ServicesSettings.MotionPhone);
                Assert.AreEqual(MotionLevel.Reduced, ThemeController.Motion, "Phone: the phone's Reduce Motion is");
                int before = told;
                AppProfile.Service.Refresh();
                Assert.AreEqual(before, told, "no change of level: nobody is told");
            }
            finally { ThemeController.MotionChanged -= tell; }
        }

        [UnityTest]
        public IEnumerator APartShown_TakesTheNewLevel_WhileShown_NotAfterItLeaves()
        {
            _window = ScriptableObject.CreateInstance<EditorWindow>();
            _window.titleContent = new GUIContent("SettingsConsumersTests");
            UnityBehind.ShowUtility(_window);
            _window.position = new Rect(120, 120, 240, 160);
            var part = new VisualElement();
            var levels = new List<bool>();
            UiMotion.Follow(part, () => levels.Add(UiMotion.Plays(part, MotionRule.AmbientLoop)));
            _window.rootVisualElement.Add(part);
            yield return null;
            Keys.Set(ServicesSettings.MotionReduce, ServicesSettings.MotionReduced);
            Keys.Set(ServicesSettings.MotionReduce, ServicesSettings.MotionFull);
            CollectionAssert.AreEqual(new[] { false, true }, levels, "the shown part re-reads the gate at each change: stops, then plays again");
            part.RemoveFromHierarchy();
            Keys.Set(ServicesSettings.MotionReduce, ServicesSettings.MotionReduced);
            Assert.AreEqual(2, levels.Count, "a part that left is not told");
        }

        [Test]
        public void TheCues_ReadTheirSwitchesAndVolumesFromTheKeys_MusicStartsAt08()
        {
            var haptics = new NullHaptics();
            UiCueService.Haptics = haptics;
            var loud = new UiCueSettings { sound = true, haptics = true, volume = 0.5f };
            UiCueService.Apply(loud);
            float full = UiCueService.Play(UiCueRule.Reward).Volume;
            Assert.Greater(full, 0f, "precondition: the reward cue has a sound");
            Keys.Set(ServicesSettings.EffectsVolume, 0.5f);
            Keys.Set(ServicesSettings.HapticStrength, 0.25f);
            var half = UiCueService.Play(UiCueRule.Found);
            var decided = UiCueRule.Decide(loud, UiCueRule.Found, true, true);
            Assert.AreEqual(decided.Volume * 0.5f, half.Volume, 0.0001f, "the effects channel scales the cue's own volume");
            Assert.AreEqual(decided.Level * 0.25f, half.Level, 0.0001f, "the haptic strength scales its level");
            Keys.Set(ServicesSettings.SoundCues, false);
            Assert.IsFalse(UiCueService.SoundsOn, "Sounds is sound.cues");
            UiCueService.VibrationOn = false;
            Assert.IsFalse(Keys.Bool(ServicesSettings.SoundVibration), "the switch writes its key");
            Assert.AreEqual(0.8f, Keys.Float(ServicesSettings.MusicVolume), 0.0001f, "the place's music starts at 0.8");
            Assert.AreEqual(1f, Keys.Float(ServicesSettings.VoiceVolume), 0.0001f);
        }
    }
}
