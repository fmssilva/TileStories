using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using TileStories.DevTools;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The device build: its size report, the profile's identity, and the development build's device tools (the frame-time window
    // and the Ask key field over a memory store)
    [Category("AppShell")]
    public class DeviceBuildTests
    {
        private const ulong Mb = 1024UL * 1024UL;

        [Test]
        public void SizeReport_PackageAgainstTheStoreLimit_ByFolder_BiggestFirst()
        {
            var packed = new List<PackedEntry>
            {
                new PackedEntry("Assets/Framework/Card/Runtime/x.uss", 1 * Mb),
                new PackedEntry("Assets/Apps/LivingRoom/Resources/LivingRoom/CardMedia/video/a.mp4", 4 * Mb),
                new PackedEntry("Assets/Framework/Card/Dev/y.png", 2 * Mb),
                new PackedEntry("Packages/com.unity.xr.arcore/z.so", 3 * Mb),
                new PackedEntry("", 512 * 1024),
            };
            string text = BuildSizeReport.Text("Builds/Android/TileStories-dev.apk", 75 * Mb, packed);

            StringAssert.Contains("Package size: 75.00 MB (50 % of the store's 150 MB base limit)", text);
            StringAssert.Contains("Packed assets: 5, 10.50 MB before compression", text);
            var byFolder = BuildSizeReport.ByFolder(packed);
            CollectionAssert.AreEqual(
                new[] { "Assets/Apps/LivingRoom", "Assets/Framework/Card", "Packages/com.unity.xr.arcore", "(built-in)" },
                byFolder.Select(kv => kv.Key).ToArray());
            Assert.AreEqual(3 * Mb, byFolder[1].Value, "a domain's runtime and Dev files add up under the domain");
            int video = text.IndexOf("a.mp4"), uss = text.IndexOf("x.uss");
            Assert.That(video, Is.GreaterThan(0).And.LessThan(uss), "the biggest asset is listed first");
            EditorTextChecks.AssertAscii(text, "the size report");
        }

        [Test]
        public void FolderOf_DomainsAndWallsByName_OtherFoldersAtTheirTop()
        {
            Assert.AreEqual("Assets/Framework/Wall", BuildSizeReport.FolderOf("Assets/Framework/Wall/Runtime/Markers/a.prefab"));
            Assert.AreEqual("Assets/Apps/LivingRoom", BuildSizeReport.FolderOf("Assets\\Apps\\LivingRoom\\config.json"));
            Assert.AreEqual("Assets/TextMesh Pro", BuildSizeReport.FolderOf("Assets/TextMesh Pro/Fonts/x.asset"));
            Assert.AreEqual("Resources", BuildSizeReport.FolderOf("Resources/unity_builtin_extra"));
            Assert.AreEqual("(built-in)", BuildSizeReport.FolderOf(null));
        }

        [Test]
        public void Profile_PinsTheAppsIdentity_InPlayerSettings()
        {
            Assert.AreEqual(DeviceBuild.ProductName, PlayerSettings.productName);
            Assert.AreEqual(DeviceBuild.BundleId, PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android));
            Assert.AreEqual("Builds/Android/TileStories-dev.apk", DeviceBuild.PackagePath);
        }

        [Test]
        public void FrameTimeWindow_AverageFpsAndWorst_OverTheLastFrames()
        {
            var window = new FrameTimeWindow(4);
            Assert.AreEqual("-- ms", window.Text());
            window.Add(0.010f); window.Add(0.020f); window.Add(0.030f); window.Add(0.040f);
            Assert.AreEqual(25f, window.AverageMs, 0.001f);
            Assert.AreEqual(40f, window.WorstMs, 0.001f);
            Assert.AreEqual(40f, window.Fps, 0.01f);
            window.Add(0.010f);   // the 40 ms frame is the newest; the 10 ms one drops out
            Assert.AreEqual(4, window.Count);
            Assert.AreEqual(25f, window.AverageMs, 0.001f);
            window.Add(0.010f); window.Add(0.010f); window.Add(0.010f);
            Assert.AreEqual(10f, window.WorstMs, 0.001f, "a hitch leaves the window after N frames");
            Assert.AreEqual("10.0 ms  100 fps  worst 10.0 ms", window.Text());
        }

        [Test]
        public void AskKeyField_StoresThePastedKey_NeverShowsIt_RemoveForgetsIt()
        {
            var store = new MemorySecretStore();
            var panel = new DevSettingsPanel(store);
            Assert.AreEqual("No key stored.", panel.Status.text);
            Assert.IsTrue(panel.KeyField.isPasswordField, "the field masks what is pasted");

            panel.KeyField.value = "  sk-ant-test-key  ";
            panel.SaveKey();
            Assert.AreEqual("sk-ant-test-key", store.Get(SecretNames.AskApiKey), "trimmed and stored");
            Assert.AreEqual("", panel.KeyField.value, "the field is emptied after Save");
            Assert.AreEqual("A key is stored on this device.", panel.Status.text);
            StringAssert.DoesNotContain("sk-ant", panel.Status.text);

            panel.KeyField.value = "   ";
            panel.SaveKey();
            Assert.AreEqual("sk-ant-test-key", store.Get(SecretNames.AskApiKey), "a blank field stores nothing");

            panel.RemoveKey();
            Assert.IsFalse(store.Has(SecretNames.AskApiKey));
            Assert.AreEqual("No key stored.", panel.Status.text);
        }

        // The live voice's Azure key + region (M5a): the same field, beside Ask's, each its own; a key from the Editor's local file is
        // read through the store's fallback and never shown
        [Test]
        public void VoiceKeyField_StoresTheKeyAndRegion_ApartFromAsks_RemoveForgetsBoth()
        {
            var store = new MemorySecretStore();
            var panel = new DevSettingsPanel(store);
            Assert.AreEqual("No key stored.", panel.VoiceKey.Status.text);
            Assert.IsTrue(panel.VoiceKey.KeyField.isPasswordField);
            panel.VoiceKey.KeyField.value = " az-test-key ";
            panel.VoiceKey.Extra(SecretNames.AzureSpeechRegion).value = " westeurope ";
            panel.VoiceKey.Save();
            Assert.AreEqual(("az-test-key", "westeurope"), (store.Get(SecretNames.AzureSpeechKey), store.Get(SecretNames.AzureSpeechRegion)));
            Assert.AreEqual(("A key is stored on this device.", "No key stored."), (panel.VoiceKey.Status.text, panel.Status.text), "Ask's key is its own");
            Assert.AreEqual("", panel.VoiceKey.KeyField.value);
            panel.VoiceKey.Remove();
            Assert.AreEqual((false, false), (store.Has(SecretNames.AzureSpeechKey), store.Has(SecretNames.AzureSpeechRegion)));

            var local = new MemorySecretStore(name => name == SecretNames.AzureSpeechKey ? "from-the-file" : null);
            Assert.AreEqual((true, false), (local.Has(SecretNames.AzureSpeechKey), local.Has(SecretNames.AskApiKey)), "the fallback answers its names only");
            local.Remove(SecretNames.AzureSpeechKey);
            Assert.IsFalse(local.Has(SecretNames.AzureSpeechKey), "a removed name never asks the fallback again");
            CollectionAssert.AreEqual(new[] { "AZURE_SPEECH_KEY", "AZURE_SPEECH_REGION" },
                new[] { LocalSecretsFile.FileNameOf[SecretNames.AzureSpeechKey], LocalSecretsFile.FileNameOf[SecretNames.AzureSpeechRegion] });
            var parsed = LocalSecretsFile.Parse("# keys\nAZURE_SPEECH_KEY=\"abc\"\r\n\nAZURE_SPEECH_REGION = westeurope\nBROKEN\n");
            Assert.AreEqual(("abc", "westeurope", 2), (parsed["AZURE_SPEECH_KEY"], parsed["AZURE_SPEECH_REGION"], parsed.Count));
            Assert.IsNull(LocalSecretsFile.Get(SecretNames.AzureSpeechKey), "outside Play Mode (and in any test run) the file is never read");
        }

        [Test]
        public void TheBuildNumber_IsTheCommitCount_NeverBelowTheStoredOne_AndTheStoredOneWithoutGit()
        {
            Assert.AreEqual(412, BuildNumberRule.Choose("412\n", 1), "git's count, as it prints it");
            Assert.AreEqual(500, BuildNumberRule.Choose("412", 500), "never below the stored number");
            Assert.AreEqual(7, BuildNumberRule.Choose(null, 7), "no git: the stored number");
            Assert.AreEqual(7, BuildNumberRule.Choose("fatal: not a git repository", 7));
            Assert.AreEqual(1, BuildNumberRule.Choose("", 0), "a build number is at least 1");
        }

        // Check a build starts from no package: the last .apk and Gradle's in-place copy are deleted, so no dead space is carried over
        [Test]
        public void StalePackages_TheLastApkAndGradlesCopy_AreDeletedBeforeABuild()
        {
            string root = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ts_stale_" + System.Guid.NewGuid().ToString("N"));
            string apk = System.IO.Path.Combine(root, "TileStories-dev.apk");
            string gradle = System.IO.Path.Combine(root, "outputs", "apk");
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(gradle, "debug"));
            System.IO.File.WriteAllText(apk, "old");
            System.IO.File.WriteAllText(System.IO.Path.Combine(gradle, "debug", "launcher-debug.apk"), "old");
            try
            {
                Assert.AreEqual(2, DeviceBuild.DeleteStalePackages(apk, gradle));
                Assert.IsFalse(System.IO.File.Exists(apk));
                Assert.IsFalse(System.IO.Directory.Exists(gradle));
                Assert.AreEqual(0, DeviceBuild.DeleteStalePackages(apk, gradle), "a first build has nothing to delete");
                StringAssert.EndsWith("/launcher/build/outputs/apk", DeviceBuild.GradlePackageFolder);
            }
            finally { if (System.IO.Directory.Exists(root)) System.IO.Directory.Delete(root, true); }
        }

        [Test]
        public void DeviceSecrets_InTheEditor_AreAMemoryStore_NothingWrittenToDisk()
        {
            Assert.IsInstanceOf<MemorySecretStore>(DeviceSecrets.Open());
            var first = DeviceSecrets.Open();
            first.Put(SecretNames.AskApiKey, "x");
            Assert.IsFalse(DeviceSecrets.Open().Has(SecretNames.AskApiKey), "the Editor forgets a key with its store");
        }
    }
}
