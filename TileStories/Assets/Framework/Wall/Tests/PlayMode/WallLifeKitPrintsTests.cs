// The Wall life kit's prints on the Panorama dev wall (Explicit).
// The round's evidence in one run: every use's strip, mask, seam pair and cost line (strips/, strips_reduced/), the option prints (options/) and kit_r6_place settled in the 4 looks (four_looks/<look>/).
// tools/life_frames.py reads them (--all, --sheet, --options); the four-look sheet is built from four_looks/.
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class WallLifeKitPrintsTests : WallLifeKitFixture
    {
        private const int W = 1688, H = 780;
        private static readonly string[] Reduced = { "kit_r1_zone", "kit_r3", "kit_r9_zone", "kit_r6_place", "kit_r4", "kit_r11" };
        private static readonly (string Theme, string Mode)[] Looks = { ("premium", "light"), ("premium", "dark"), ("playful", "light"), ("playful", "dark") };

        private static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, "../../TestEvidence/rounds/U-LIFE-KIT-1"));

        [UnityTest, Explicit("prints"), Timeout(1800000)]
        public IEnumerator Prints_StripsOptionsAndFourLooks()
        {
            yield return Demo.All(Path.Combine(Root, "strips"), Path.Combine(Root, "strips_reduced"), Reduced, W, H);
            Assert.IsTrue(File.Exists(Path.Combine(Root, "strips", "all.done")), "the strips are done");

            Directory.CreateDirectory(Path.Combine(Root, "options"));
            yield return Demo.Options(Path.Combine(Root, "options"), W, H);

            string theme = ThemeController.Theme, mode = ThemeController.Mode;
            try
            {
                foreach (var (t, m) in Looks)
                {
                    ThemeController.SetTheme(t);
                    ThemeController.SetMode(m);
                    string folder = Path.Combine(Root, "four_looks", t + "_" + m);
                    Directory.CreateDirectory(folder);
                    yield return Demo.Strip(Demo.IndexOf("kit_r6_place"), folder, 1, 0f, W, H, true);
                }
            }
            finally
            {
                ThemeController.SetTheme(string.IsNullOrEmpty(theme) ? "premium" : theme);
                ThemeController.SetMode(string.IsNullOrEmpty(mode) ? "light" : mode);
            }
            Assert.IsTrue(File.Exists(Path.Combine(Root, "four_looks", "playful_dark", "kit_r6_place_0.png")), "the 4 looks are printed");
        }
    }
}
