// The Panorama's Editor-only pictures: their import settings, and never in a device build
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Panorama.Tests
{
    // The printed wall's pictures (Content/PanoramaWall: the 7 whole-wall tiles, the overview, the 3 face prints, about 300 MB) and the
    // Castelo's draft media are Editor and dev backdrops (full_wall_images.md section 5): read at full detail in the Editor, never
    // shipped. WallPrintsBackdrop loads them by path in the Editor only, so nothing a build packs can reference them.
    [Category("Panorama")]
    public class PanoramaDeviceBuildTests
    {
        private const string App = FrameworkPaths.Apps + "/Panorama";
        private const string Pictures = App + "/Content/PanoramaWall";

        private static List<string> PicturePaths() =>
            AssetDatabase.FindAssets("t:Texture2D", new[] { Pictures }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p).ToList();

        // Check each picture keeps its full detail (max size at least its longest side), clamps, mips, sRGB and high-quality compression
        [Test]
        public void ThePictures_ImportAtFullDetail_Clamped_WithMips_InHighQuality()
        {
            var paths = PicturePaths();
            Assert.AreEqual(11, paths.Count, "7 tiles + the overview + 3 face prints: " + string.Join(", ", paths));
            foreach (string path in paths)
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.GetSourceTextureWidthAndHeight(out int w, out int h);
                Assert.GreaterOrEqual(importer.maxTextureSize, Mathf.Max(w, h), path + ": the default 2048 throws the detail away");
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode, path);
                Assert.IsTrue(importer.mipmapEnabled, path + ": mips for the far views");
                Assert.IsTrue(importer.sRGBTexture, path);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ, importer.textureCompression, path);
            }
        }

        // Check no build scene, no shipping Resources folder and no Addressables entry reaches a Panorama picture or its draft media
        [Test]
        public void NoDeviceBuild_CarriesAPanoramaPicture()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            Assert.IsEmpty(scenes.Where(s => s.StartsWith(App + "/")), "the Panorama's dev scene is never a build scene");
            var reached = AssetDatabase.GetDependencies(scenes, true).Where(p => p.StartsWith(App + "/")).ToList();
            Assert.IsEmpty(reached, "the build scenes reach: " + string.Join(", ", reached));

            var devScene = App + "/Dev/PanoramaDevScene.unity";
            Assert.IsTrue(File.Exists(devScene), devScene);
            var fromDevScene = AssetDatabase.GetDependencies(devScene, true).Where(p => p.StartsWith(Pictures)).ToList();
            Assert.IsEmpty(fromDevScene, "even the dev scene holds no picture (they load by path in the Editor): " + string.Join(", ", fromDevScene));

            var shipping = Directory.GetDirectories(App, "Resources", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/'))
                .Where(p => !p.Substring(App.Length).Split('/').Contains("Editor")).ToList();
            Assert.IsEmpty(shipping, "the Panorama has no shipping Resources folder");
            Assert.IsNotEmpty(Directory.GetFiles(App + "/Editor/Resources", "*.jpg", SearchOption.AllDirectories), "the draft media sit in an Editor folder's Resources");

            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null) return;
            var entries = settings.groups.Where(g => g != null).SelectMany(g => g.entries).Select(e => e.AssetPath).Where(p => p.StartsWith(App + "/")).ToList();
            Assert.IsEmpty(entries, "no Addressables entry under the Panorama: " + string.Join(", ", entries));
        }
    }
}
