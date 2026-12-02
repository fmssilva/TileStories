using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // No new shipping Resources folder: everything in one ships in every build.
    // (_6.0 section 3; 10-structure 1.6.) Whatever the wall, tier or language.
    // Under Apps/** none but today's two, each leaving with its block; under Framework/** none beyond today's ratchet (boot assets
    // loaded by name: the theme, cue clips, materials). A Resources folder inside an Editor folder never ships (Unity strips it) and
    // is where test assets go, so it is not counted. Both lists only shrink: a line whose folder is gone fails.
    [Category("TestKit")]
    public class NoNewResourcesFolderTests
    {
        // - project-relative: the walls' shipping Resources folders today, each with the block that removes it
        private static readonly Dictionary<string, string> AppsAllowed = new()
        {
            [FrameworkPaths.Apps + "/LivingRoom/Resources"] = "the card media and the app's words: leaves at M2a (media records, Addressables)",
            [FrameworkPaths.Apps + "/LivingRoom/MarkerAssets/Resources"] = "the marker icon and font libraries: leaves at M3 (Content/Symbols)",
        };

        // - project-relative: the Framework's shipping Resources folders today (boot assets by name), each with why
        private static readonly Dictionary<string, string> FrameworkAllowed = new()
        {
            [FrameworkPaths.ServicesRoot + "/Runtime/Resources"] = "the theme, the UI cues' clips, the kit's materials and the stock media: loaded by name at boot",
            [FrameworkPaths.CardRoot + "/Runtime/Resources"] = "the card's three materials, loaded by name",
        };

        // The shipping Resources folders under a root: named Resources, with no Editor folder on the way
        public static List<string> ShippingResources(string root)
        {
            return Directory.GetDirectories(root, "Resources", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/'))
                .Where(p => !p.Substring(root.Length).Split('/').Contains("Editor"))
                .OrderBy(p => p, StringComparer.Ordinal).ToList();
        }

        // The folders not in the allowed list, and the allowed lines whose folder is gone
        public static (List<string> New, List<string> Stale) Compare(IEnumerable<string> found, IReadOnlyDictionary<string, string> allowed)
        {
            var list = found.ToList();
            return (list.Where(f => !allowed.ContainsKey(f)).ToList(), allowed.Keys.Where(k => !list.Contains(k)).ToList());
        }

        [Test]
        public void TheWalls_HoldNoResourcesFolderButTodaysTwo_AndTheFrameworkNoneBeyondItsRatchet()
        {
            foreach (var (root, allowed) in new[] { (FrameworkPaths.Apps, AppsAllowed), (FrameworkPaths.Framework, FrameworkAllowed) })
            {
                var found = ShippingResources(root);
                Assert.Greater(found.Count, 0, "precondition: the scan of " + root + " found today's folders");
                var (added, stale) = Compare(found, allowed);
                CollectionAssert.IsEmpty(added, "a new shipping Resources folder under " + root + ": media go to Addressables, test assets to an Editor folder");
                CollectionAssert.IsEmpty(stale, "an allowed folder is gone: delete its line");
                Assert.IsTrue(allowed.Values.All(r => !string.IsNullOrWhiteSpace(r)), "every line says why");
            }
        }

        // The check catches what it is for, on a planted tree: a new Resources folder is red, one inside an Editor folder is not
        [Test]
        public void APlantedResourcesFolder_IsFound_ButNotInsideAnEditorFolder()
        {
            string root = Path.Combine(Path.GetTempPath(), "resources_guard_" + Guid.NewGuid().ToString("N")).Replace('\\', '/');
            try
            {
                foreach (string folder in new[] { "Wall/Resources", "Wall/Tests/Fixtures/Editor/Resources", "Wall/Content/Media" })
                    Directory.CreateDirectory(root + "/" + folder);
                var found = ShippingResources(root);
                CollectionAssert.AreEqual(new[] { root + "/Wall/Resources" }, found);
                var (added, stale) = Compare(found, new Dictionary<string, string> { [root + "/Old/Resources"] = "gone" });
                CollectionAssert.AreEqual(new[] { root + "/Wall/Resources" }, added);
                CollectionAssert.AreEqual(new[] { root + "/Old/Resources" }, stale);
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
