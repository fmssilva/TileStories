using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Wall;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The build guard for developer-only switches (_5.1 Dev-only features).
    // Which switches ON in a config would really change the shipped app, per kind of build. The modal "Build anyway?" dialog is not clicked by tests; its decision logic is what is proven here.
    [Category("AppShell")]
    public class DevFeatureBuildGuardTests
    {
        private static WallConfigData ShippedConfig()
        {
            var config = TestWall.Load();
            Assert.IsNotNull(config, "The shipped LivingRoom config must load.");
            return config;
        }

        [Test]
        public void SecretsInAssets_TheKeysAreLookedFor_AFileHoldingOneIsNamed_NeverTheKey()
        {
            var keysFile = new System.Collections.Generic.Dictionary<string, string>
            {
                ["AZURE_SPEECH_KEY"] = "0123456789abcdef0123", ["AZURE_SPEECH_REGION"] = "westeurope-region-long",
                ["ELEVENLABS_VOICE_PT"] = "voice-id-0123456789", ["SHORT_KEY"] = "abc",
            };
            var values = DevFeatureBuildGuard.SecretValues(keysFile);
            CollectionAssert.AreEqual(new[] { "0123456789abcdef0123" }, values, "only a key's value, long enough to be one");
            var files = new[] { ("Assets/a.json", "{\"k\":\"0123456789abcdef0123\"}"), ("Assets/b.json", "{\"region\":\"westeurope-region-long\"}") };
            var found = DevFeatureBuildGuard.FilesHoldingSecrets(files, values);
            CollectionAssert.AreEqual(new[] { "Assets/a.json" }, found);
            Assert.IsFalse(found.Any(f => f.Contains("0123456789")), "the path, never the value");
            CollectionAssert.IsEmpty(SecretsBuildCheck.Find(Application.dataPath), "the project holds no key of this machine's keys file");
        }

        [Test]
        public void PreviewOn_DevelopmentBuild_IsReported_WithTheHowToDisableText()
        {
            var config = ShippedConfig();
            config.effect_defaults.preview.enabled = true;

            var messages = DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true);

            Assert.AreEqual(1, messages.Count);
            StringAssert.Contains("Add effects demo grid", messages[0]);
            StringAssert.Contains("untick", messages[0]);
            StringAssert.Contains("Save All to JSON", messages[0]);
        }

        [Test]
        public void PreviewOn_ReleaseBuild_IsNotReported_BecauseTheRuntimeIgnoresIt()
        {
            var config = ShippedConfig();
            config.effect_defaults.preview.enabled = true;

            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: false));
        }

        [Test]
        public void PreviewOff_NothingIsReported_InAnyBuild()
        {
            var config = ShippedConfig();
            config.effect_defaults.preview.enabled = false;

            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true));
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: false));
        }

        [Test]
        public void NullConfigOrBlocks_AreSafe()
        {
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(null, true));
            var bare = new WallConfigData { effect_defaults = null };
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(bare, true));
        }

        [Test]
        public void ReleaseFlag_MatchesWhatTheRuntimeReallyDoes()
        {
            var effectsSwitch = DevFeatureBuildGuard.Registry.Single(r => r.Name == "Add effects demo grid");
            Assert.IsFalse(effectsSwitch.ActiveInReleaseBuild);
            Assert.IsFalse(EffectsPreviewSpawner.IsAllowed(isEditor: false, isDebugBuild: false), "release must ignore the grid");
            Assert.IsTrue(EffectsPreviewSpawner.IsAllowed(isEditor: false, isDebugBuild: true), "development builds DO show it");
        }

        [Test]
        public void OutlinePreviewOn_DevelopmentBuild_IsReported_WithTheHowToDisableText()
        {
            var config = ShippedConfig();
            config.outline_preview.enabled = true;

            var messages = DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true);

            Assert.AreEqual(1, messages.Count);
            StringAssert.Contains("Add outline demo grid", messages[0]);
            StringAssert.Contains("untick", messages[0]);
            StringAssert.Contains("Save All to JSON", messages[0]);
        }

        [Test]
        public void OutlinePreviewOn_ReleaseBuild_IsNotReported_BecauseTheRuntimeIgnoresIt()
        {
            var config = ShippedConfig();
            config.outline_preview.enabled = true;

            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: false));
        }

        [Test]
        public void OutlinePreviewReleaseFlag_MatchesWhatTheRuntimeReallyDoes()
        {
            var outlineSwitch = DevFeatureBuildGuard.Registry.Single(r => r.Name == "Add outline demo grid");
            Assert.IsFalse(outlineSwitch.ActiveInReleaseBuild);
            Assert.IsFalse(OutlinePreviewSpawner.IsAllowed(isEditor: false, isDebugBuild: false), "release must ignore the grid");
            Assert.IsTrue(OutlinePreviewSpawner.IsAllowed(isEditor: false, isDebugBuild: true), "development builds DO show it");
        }

        [Test]
        public void LodDemoField_On_IsReportedForADevelopmentBuild_AndIgnoredForRelease()
        {
            var config = new WallConfigData();
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true), "off by default: nothing to report");
            config.demo_field.enabled = true;
            var messages = DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true);
            Assert.AreEqual(1, messages.Count);
            StringAssert.Contains("Add LOD demo field", messages[0]);
            StringAssert.Contains("Global Scene > LOD > Test", messages[0]);
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: false), "release builds ignore the field");
        }

        [Test]
        public void LodDemoFieldReleaseFlag_MatchesWhatTheRuntimeReallyDoes()
        {
            var fieldSwitch = DevFeatureBuildGuard.Registry.Single(r => r.Name == "Add LOD demo field");
            Assert.IsFalse(fieldSwitch.ActiveInReleaseBuild);
            Assert.IsFalse(DemoFieldSpawner.IsAllowed(isEditor: false, isDebugBuild: false), "release must ignore the field");
            Assert.IsTrue(DemoFieldSpawner.IsAllowed(isEditor: false, isDebugBuild: true), "development builds DO show it");
            Assert.IsFalse(new DemoFieldSettings().enabled, "the switch is OFF by default");
        }

        [Test]
        public void DisplacementDemo_On_IsReportedForADevelopmentBuild_AndIgnoredForRelease()
        {
            var config = new WallConfigData();
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true), "off by default: nothing to report");
            config.displacement_demo.enabled = true;
            var messages = DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true);
            Assert.AreEqual(1, messages.Count);
            StringAssert.Contains("Add displacement demo", messages[0]);
            StringAssert.Contains("Global Scene > Displacement > Test", messages[0]);
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: false), "release builds ignore the demo");

            var sw = DevFeatureBuildGuard.Registry.Single(r => r.Name == "Add displacement demo");
            Assert.IsFalse(sw.ActiveInReleaseBuild);
            Assert.IsFalse(DisplacementDemoSpawner.IsAllowed(isEditor: false, isDebugBuild: false), "release must ignore the demo");
            Assert.IsTrue(DisplacementDemoSpawner.IsAllowed(isEditor: false, isDebugBuild: true), "development builds DO show it");
            Assert.IsFalse(new DisplacementDemoSettings().enabled, "the switch is OFF by default");
        }

        [Test]
        public void ShowDemoCard_On_IsReportedForADevelopmentBuild_WithTheHowToDisableText_AndIgnoredForRelease()
        {
            var config = new WallConfigData();
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true), "off by default: nothing to report");
            config.card_settings.demo_card.enabled = true;
            var messages = DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true);
            Assert.AreEqual(1, messages.Count);
            StringAssert.Contains("Show demo card", messages[0]);
            StringAssert.Contains("Detail Card > Card Container > Test", messages[0], "it says where to turn it off");
            StringAssert.Contains("Save All to JSON", messages[0]);
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: false), "release builds ignore the demo card");
            config.card_settings.demo_card = null;
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true));
            config.card_settings = null;
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(config, developmentBuild: true));
        }

        [Test]
        public void ShowDemoCardReleaseFlag_MatchesWhatTheRuntimeReallyDoes()
        {
            var demoSwitch = DevFeatureBuildGuard.Registry.Single(r => r.Name == "Show demo card");
            Assert.IsFalse(demoSwitch.ActiveInReleaseBuild);
            Assert.IsFalse(CardDemoRule.IsAllowed(isEditor: false, isDebugBuild: false), "release must ignore the demo card");
            Assert.IsTrue(CardDemoRule.IsAllowed(isEditor: false, isDebugBuild: true), "development builds DO show it");
            Assert.IsFalse(new CardDemoSettings().enabled, "the switch is OFF by default");
            Assert.IsEmpty(DevFeatureBuildGuard.ActiveMessages(ShippedConfig(), developmentBuild: true), "the shipped wall holds no developer switch ON");
        }

        [Test]
        public void EveryRegisteredSwitch_HasNameHowToAndPredicate_InAscii()
        {
            foreach (var sw in DevFeatureBuildGuard.Registry)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(sw.Name));
                Assert.IsFalse(string.IsNullOrWhiteSpace(sw.HowToDisable), sw.Name + " needs a how-to-disable text");
                Assert.IsNotNull(sw.IsOn, sw.Name + " needs a predicate");
                Assert.IsTrue((sw.Name + sw.HowToDisable).All(ch => ch < 128), sw.Name + " must be ASCII");
            }
        }

        [Test]
        public void TheWallSessionStandIns_LiveInDevTools_AndNoShippedSourceSetsThem()
        {
            Assert.AreEqual("TileStories.DevTools", typeof(TileStories.DevTools.WallSessionSection).Assembly.GetName().Name);
            var asmdef = File.ReadAllText(Path.Combine(FrameworkPaths.Framework, "DevTools", "TileStories.DevTools.asmdef"));
            StringAssert.Contains("UNITY_EDITOR || DEVELOPMENT_BUILD", asmdef, "DevTools never reaches a release build");
            var guid = System.Text.RegularExpressions.Regex.Match(File.ReadAllText(Path.Combine(FrameworkPaths.Framework, "DevTools", "TileStories.DevTools.asmdef.meta")), @"guid:\s*(\w+)").Groups[1].Value;
            Assert.IsNotEmpty(guid, "the DevTools asmdef's GUID is read");
            var devFolders = Directory.GetDirectories(FrameworkPaths.Framework).Select(d => Path.Combine(d, "Dev")).Where(Directory.Exists).ToList();
            Assert.IsNotEmpty(devFolders, "the domains' Dev folders are found");
            foreach (var dev in devFolders)
            {
                Assert.IsEmpty(Directory.GetFiles(dev, "*.asmdef", SearchOption.AllDirectories), dev + " has no assembly of its own: it compiles into TileStories.DevTools");
                Assert.AreEqual(1, Directory.GetFiles(dev, "*.asmref").Length, dev + " joins TileStories.DevTools through one .asmref");
                foreach (var asmref in Directory.GetFiles(dev, "*.asmref", SearchOption.AllDirectories))
                    StringAssert.Contains("GUID:" + guid, File.ReadAllText(asmref), asmref + " references TileStories.DevTools: a <Domain>/Dev folder never reaches a release build");
            }
            int scanned = 0;
            foreach (var root in SourceRoots.Runtime())
            foreach (var file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                string path = file.Replace(Path.DirectorySeparatorChar, '/');
                if (path.Contains("/DevTools/") || System.Text.RegularExpressions.Regex.IsMatch(path, @"/Framework/[^/]+/Dev/")) continue;
                scanned++;
                bool editorOnly = false;
                foreach (var line in File.ReadAllLines(file))
                {
                    string t = line.Trim();
                    if (t.StartsWith("#if UNITY_EDITOR")) editorOnly = true;
                    else if (t.StartsWith("#endif")) editorOnly = false;
                    bool sets = System.Text.RegularExpressions.Regex.IsMatch(t, @"\b(DeviceStandIn|NoArStandIn)\s*=[^=]");
                    if (sets && !t.StartsWith("public") && !t.StartsWith("//"))
                        Assert.IsTrue(editorOnly, Path.GetFileName(file) + " sets a wall session stand-in in shipped code: " + t);
                }
            }
            Assert.Greater(scanned, 0, "the runtime sources were scanned");
        }
    }
}
