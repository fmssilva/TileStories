// Media's five remembered choices are setting keys and survive a restart.
// The device's store is swapped for slice files under a temp folder for each case, then put back.
using System;
using System.IO;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Media")]
    public class MediaSettingsTests
    {
        private string _root;
        private ICardStateStore _previous;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ts_media_keys_" + Guid.NewGuid().ToString("N"));
            _previous = DeviceStateStore.Current;
            Launch();
        }

        [TearDown]
        public void TearDown()
        {
            DeviceStateStore.Current = _previous;
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private static SettingsService Keys => AppSettings.Service;

        private void Launch() => DeviceStateStore.Current = new SliceFileStore(_root, AppSaveSlices.Build(), SettingsMigration.Steps(AppSettingsKeys.Build()));

        [Test]
        public void TheFiveChoices_AreDeclaredKeys_WithTheirKindsAndDefaults()
        {
            Assert.AreEqual((SettingKind.Int, "0"), (Keys.Key(MediaSettings.Columns).Kind, Keys.Key(MediaSettings.Columns).Default), "0 = the author's columns");
            Assert.AreEqual((SettingKind.Float, "1"), (Keys.Key(MediaSettings.Speed).Kind, Keys.Key(MediaSettings.Speed).Default));
            Assert.AreEqual((SettingKind.Choice, "slide"), (Keys.Key(MediaSettings.Compare).Kind, Keys.Key(MediaSettings.Compare).Default));
            Assert.AreEqual((SettingKind.Bool, "off"), (Keys.Key(MediaSettings.Gyro).Kind, Keys.Key(MediaSettings.Gyro).Default));
            Assert.AreEqual((SettingKind.Bool, "on"), (Keys.Key(MediaSettings.Captions).Kind, Keys.Key(MediaSettings.Captions).Default), "one captions key (SE-19)");
            foreach (string id in new[] { MediaSettings.Columns, MediaSettings.Speed, MediaSettings.Compare, MediaSettings.Gyro, MediaSettings.Captions })
                Assert.AreEqual(SaveSlices.Prefs, Keys.Key(id).Slice, id + ": a visitor's choice in the prefs slice");
            Assert.AreEqual("", Keys.Key(MediaSettings.ResumeAsk).StoreKey, "Ask to continue is the author's: never stored for the visitor");
        }

        [Test]
        public void TheFiveChoices_SurviveARestart()
        {
            Assert.AreEqual(0, MediaSettings.PinnedColumns, "a new visitor: the author's columns");
            Assert.IsTrue(MediaSettings.CaptionsOn(true) && !MediaSettings.CaptionsOn(false), "no pick: the author's captions start (1.2.9)");
            MediaSettings.PinnedColumns = 4;
            Keys.Set(MediaSettings.Speed, 1.5f);
            Keys.Set(MediaSettings.Compare, MediaSettings.Fade);
            Keys.Set(MediaSettings.Gyro, true);
            Keys.Set(MediaSettings.Captions, false);

            Launch();
            Assert.AreEqual(4, MediaSettings.PinnedColumns, "the columns");
            Assert.AreEqual(1.5f, MediaSettings.SpeedOr(1f), 0.0001f, "the speed");
            Assert.AreEqual(MediaSettings.Fade, Keys.Choice(MediaSettings.Compare), "then and now: Fade");
            Assert.IsTrue(Keys.Bool(MediaSettings.Gyro), "turn with the phone");
            Assert.IsFalse(MediaSettings.CaptionsOn(true), "the visitor's captions over the author's start");
        }
    }
}
