// U-CL K9b: kit look numbers moved to the theme, byte for byte.
// AT-198, KIT-17/18, C2-2. K9bKitValues.json = every moved member and its literal at HEAD 8b592a4: the member now reads the theme (KitTheme)
// and gives exactly that float; the values built from them and the inline literals that became tokens are checked against HEAD.
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class K9bKitValueTests
    {
        private const string Frozen = "Assets/Framework/Services/Tests/EditMode/K9bKitValues.json";
        private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

        [Test]
        public void EveryMovedMember_GivesItsHeadLiteral_ByteForByte()
        {
            var rows = Regex.Matches(File.ReadAllText(Frozen), @"""type"": ""([^""]+)"",\s*""member"": ""([^""]+)"",\s*""value"": ""([^""]+)""");
            Assert.GreaterOrEqual(rows.Count, 128, "precondition: the frozen members were read (AT-261: the deleted parts' members dropped; U-KIT-TOPBAR-C: the fade knee dropped; U-WC2-8b: the edge glow's depth members dropped)");
            var bad = new List<string>();
            foreach (Match row in rows)
            {
                var type = typeof(KitTheme).Assembly.GetType(row.Groups[1].Value);
                var prop = type?.GetProperty(row.Groups[2].Value, Any);
                if (prop == null) { bad.Add(row.Groups[1].Value + "." + row.Groups[2].Value + ": no such member"); continue; }
                object now = prop.GetValue(null);
                string head = row.Groups[3].Value;
                bool same = now switch
                {
                    float f => f == float.Parse(head, CultureInfo.InvariantCulture),
                    double d => d == double.Parse(head, CultureInfo.InvariantCulture),
                    int i => i == int.Parse(head, CultureInfo.InvariantCulture),
                    _ => false,
                };
                if (!same) bad.Add(row.Groups[1].Value + "." + row.Groups[2].Value + " = " + now + " (HEAD " + head + ")");
            }
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        [Test]
        public void TheValuesBuiltFromThem_AndTheInlineLiterals_EqualHead()
        {
            Assert.AreEqual(0.62f + 0.12f + 0.14f + 0.06f + 0.26f, DemoHandRule.TapS, "DemoHandRule.TapS");
            Assert.AreEqual(26f + 12f, EdgeIndicatorView.ChevronRoom, "EdgeIndicatorView.ChevronRoom");
            Assert.AreEqual(26f + 14f, EdgeIndicatorView.SmallGap, "EdgeIndicatorView.SmallGap (inset + chevron + the Lab's --ts-edge-small-gap)");
            Assert.AreEqual(26f * 0.7f, EdgeIndicatorView.PlateR, "EdgeIndicatorView.PlateR");
            Assert.AreEqual((0.46f, 0.34f), (ReadAlongBandRule.Light.HeadAlpha, ReadAlongBandRule.Light.TailAlpha), "read-along light");
            Assert.AreEqual((0.28f, 0.34f), (ReadAlongBandRule.Dark.HeadAlpha, ReadAlongBandRule.Dark.TailAlpha), "read-along dark");
            Assert.AreEqual((44f, 54f, 58f), (AvatarBadgeRule.Px(AvatarBadgeRule.S), AvatarBadgeRule.Px(AvatarBadgeRule.M), AvatarBadgeRule.Px(AvatarBadgeRule.L)), "avatar sizes");
            var hues = new Dictionary<string, float> { ["guide"] = 43f, ["story"] = 206f, ["media"] = 338f, ["save"] = 142f, ["play"] = 270f, ["saved"] = 352f };
            foreach (var kv in hues) Assert.AreEqual(kv.Value, ButtonStateRule.RoleHue(kv.Key).Value, "role hue " + kv.Key);
            float[] rest = { 0.45f, 0.7f, 0.9f, 0.6f, 1f, 0.75f, 0.55f, 0.85f, 0.5f };
            float[] pace = { 5.1f, 7.3f, 6.2f, 8.4f, 5.7f, 7.9f, 6.6f, 8.8f, 5.4f };
            for (int i = 0; i < 9; i++)
            {
                Assert.AreEqual(rest[i], TsVoiceWave.Share(i, true, true, 0f), "wave rest " + i);
                Assert.AreEqual(rest[i], KitTheme.Number("--ts-wave-rest-" + (i + 1)), "wave rest token " + i);
                Assert.AreEqual(pace[i], KitTheme.Number("--ts-wave-pace-" + (i + 1)), "wave pace token " + i);
            }
            var inline = new Dictionary<string, float>
            {
                ["--ts-demo-hand-trail-width"] = 6f, ["--ts-demo-hand-ripple-line"] = 2f, ["--ts-demo-hand-pill-line"] = 2.2f,
                ["--ts-halo-spark-edge-width"] = 4.6f, ["--ts-halo-spark-width"] = 2.6f, ["--ts-hand-dash-on"] = 5f, ["--ts-hand-dash-off"] = 4f,
                ["--ts-scroll-roller-line"] = 1f, ["--ts-scroll-knob-line"] = 0.8f, ["--ts-navbar-hair-width"] = 1f,
                ["--ts-tile-ground-alpha"] = 0.16f, ["--ts-tile-corner-alpha"] = 0.55f, ["--ts-tile-petal-alpha"] = 1f, ["--ts-fade-strip"] = 28f,
            };
            foreach (var kv in inline) Assert.AreEqual(kv.Value, KitTheme.Number(kv.Key), kv.Key);
            Assert.AreEqual(1f / 3f, TsNavBar.HiOver, "TsNavBar.HiOver written as its float");
        }
    }
}
