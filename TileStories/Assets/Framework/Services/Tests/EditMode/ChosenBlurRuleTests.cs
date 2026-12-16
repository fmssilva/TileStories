// The chosen disc's soft blur values: three typed theme tokens (U-CL K9b, C1-12), none when absent or broken.
using NUnit.Framework;
using TileStories.Services;
using UnityEngine;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class ChosenBlurRuleTests
    {
        private static ThemeResolver Look(string style, string mode) =>
            UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(ThemeTableImport.AssetPath).ResolverFor(mode, new[] { "style-" + style });

        private static ThemeResolver With(float alpha, float size, float down)
        {
            var set = new ThemeTokenSet();
            set.tints.Add(new ThemeToken<float> { name = ChosenBlurRule.Alpha, value = alpha });
            set.lengths.Add(new ThemeToken<ThemeLength> { name = ChosenBlurRule.Size, value = new ThemeLength { value = size } });
            set.lengths.Add(new ThemeToken<ThemeLength> { name = ChosenBlurRule.Down, value = new ThemeLength { value = down } });
            return new ThemeResolver(set);
        }

        [TestCase("light")]
        [TestCase("dark")]
        public void Premium_GivesAlphaBlurAndDrop_AsAt62(string mode)
        {
            var b = ChosenBlurRule.Of(Look("glass", mode));
            Assert.AreEqual((0.45f, 3f, 2f), (b.Alpha, b.Size, b.Down), "AT-62: ~45 % of the disc's colour, 3 pt blur, 2 pt down");
            Assert.IsTrue(b.Draws);
        }

        [TestCase("light")]
        [TestCase("dark")]
        public void Playful_DrawsNoBlur(string mode) => Assert.IsFalse(ChosenBlurRule.Of(Look("balloons", mode)).Draws, mode);

        [Test]
        public void NoTheme_OrABrokenValue_DrawsNothing()
        {
            Assert.IsFalse(ChosenBlurRule.Of(null).Draws);
            Assert.IsFalse(ChosenBlurRule.Of(new ThemeResolver()).Draws, "no token");
            Assert.IsFalse(ChosenBlurRule.Of(With(0f, 3f, 2f)).Draws, "no alpha");
            Assert.IsFalse(ChosenBlurRule.Of(With(0.4f, -1f, 2f)).Draws, "a negative blur");
            Assert.AreEqual(1f, ChosenBlurRule.Of(With(1.5f, 3f, 2f)).Alpha, "an alpha past 1 is 1");
        }
    }
}
