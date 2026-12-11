using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The four formats against the Lab's fixture: classes, tokens, type sizes.
    // The four formats (the Lab's core/theme.js formatOf, formatClasses and D.theme.formats; screen/device.js DEVICES; round L2e):
    // the defaults are the Lab's, every size of the Lab's table picks the Lab's format and classes, pixels turn into dp before the
    // rule, the safe insets follow, and the live wall keeps its share beside a card in both landscapes (_6.0 M2b's gate)
    [Category("AppShell")]
    public class AppShellFormatTests
    {
        [Test]
        public void Formats_TheDefaults_AreTheLabsOwn()
        {
            var mine = ScreenFormats.Defaults();
            Assert.AreEqual(LabAppShellFixture.TabletMinShort, new FormatRuleSettings().tabletMinShort, "D.theme.formatRule.tabletMinShort");
            Assert.AreEqual(LabAppShellFixture.Formats.Length, mine.Count);
            for (int i = 0; i < mine.Count; i++)
            {
                var (format, name, land, wide, lengths, numbers) = LabAppShellFixture.Formats[i];
                var f = mine[i];
                Assert.AreEqual(format + "|" + name + "|" + land + "|" + wide, f.format + "|" + f.name + "|" + f.land + "|" + f.wide);
                Assert.AreEqual(string.Join(",", lengths.Select(t => t.Name + "=" + t.Value)), string.Join(",", f.lengths.Where(t => !ScreenFormats.UnityAhead.Contains(t.name)).Select(t => t.name + "=" + t.value)), f.name);
                Assert.AreEqual(string.Join(",", numbers.Select(t => t.Name + "=" + t.Value)), string.Join(",", f.numbers.Select(t => t.name + "=" + t.value)), f.name + " (L2f's type scale)");
            }
            CollectionAssert.IsEmpty(ScreenFormatRule.Problems(mine));
        }

        [Test]
        public void Of_EverySizeOfTheLabsTable_TheLabsFormatAndRootClasses()
        {
            var formats = ScreenFormats.Defaults();
            foreach (var (w, h, format, classes) in LabAppShellFixture.Sizes)
            {
                var f = ScreenFormatRule.Of(w, h, formats);
                Assert.AreEqual(format, f.format, w + " x " + h);
                Assert.AreEqual(classes, string.Join(" ", ScreenFormatRule.Classes(f)), w + " x " + h);
            }
            CollectionAssert.AreEquivalent(new[] { "ts-fmt-phone-p", "ts-fmt-phone-l", "ts-fmt-tablet-p", "ts-fmt-tablet-l", "ts-fmt-land", "ts-fmt-wide" },
                ScreenFormatRule.AllClasses(formats), "every class the host removes before it adds the new format's");
            Assert.Throws<ArgumentException>(() => ScreenFormatRule.Of(400, 800, formats.Where(f => f.format != "phone-p").ToList()), "a theme without the format");
        }

        [Test]
        public void Now_PixelsTurnIntoDp_ThePhoneStaysAPhone_TheSafeInsetsFollow()
        {
            var formats = ScreenFormats.Defaults();
            Assert.AreEqual("tablet-p", ScreenFormatRule.IdOf(1080, 2400), "in pixels a phone reads as a tablet: the rule is in dp");
            var phone = ScreenFormatRule.Now(1080, 2400, 420, new SafeInsets(0, 0, 0, 0), formats);
            Assert.AreEqual("phone-p", phone.Format.format);
            Assert.AreEqual(411.43f, phone.Width, 0.01f);
            Assert.AreEqual("tablet-l", ScreenFormatRule.Now(2560, 1600, 320, new SafeInsets(0, 0, 0, 0), formats).Format.format, "a 10-inch tablet at xhdpi: 1280 x 800 dp");
            Assert.AreEqual(500f, ScreenFormatRule.ToDp(500, 0), "no dpi known: the pixels stand");
            // each of the Lab's four devices, drawn at 2x (320 dpi): the format and the safe insets in dp are the Lab's
            foreach (var d in LabAppShellFixture.Devices)
            {
                var now = ScreenFormatRule.Now(d.W * 2, d.H * 2, 320, new SafeInsets(d.Top * 2, d.Right * 2, d.Bottom * 2, d.Left * 2), formats);
                Assert.AreEqual(d.Id.Replace("_", "-"), now.Format.format, d.Label);
                Assert.AreEqual(d.Top + "," + d.Right + "," + d.Bottom + "," + d.Left, now.Insets.ToString(), d.Label);
                Assert.AreEqual(d.Kind == "tablet", now.Format.wide, d.Label);
            }
        }

        [Test]
        public void Lengths_TheCardsSideSheet_TheWallKeepsItsShareInBothLandscapes()
        {
            var formats = ScreenFormats.Defaults();
            Assert.AreEqual(560f, FormatLength.Parse("560px").In(844));
            Assert.AreEqual(281.33f, FormatLength.Parse("33.333%").In(844), 0.01f);
            Assert.Throws<FormatException>(() => FormatLength.Parse("40vw"));
            foreach (var d in LabAppShellFixture.Devices)
            {
                var f = ScreenFormatRule.Of(d.W, d.H, formats);
                float share = ScreenFormatRule.WallShareWithCard(f, d.W);
                if (f.land) Assert.GreaterOrEqual(share, 0.55f, d.Label + ": the wall keeps 55 % beside the side sheet (" + ScreenFormatRule.SideSheet(f, d.W) + " dp)");
                else Assert.AreEqual(1f, share, d.Label + ": a bottom sheet; its share is the card's stop");
            }
            Assert.AreEqual(360f, ScreenFormatRule.SideSheet(formats[1], 844));
            Assert.AreEqual(440f, ScreenFormatRule.SideSheet(formats[3], 1180));
            Assert.AreEqual("880px", ScreenFormatRule.Token(formats[3], ScreenFormats.Column));
            Assert.AreEqual(28f * 1.17f, ScreenFormatRule.TypeSize(28, formats[2]), 0.001f, "a tablet's entry title: the Lab's calc(size * type), precomputed (USS has no calc)");
            Assert.AreEqual(17f * (1f + 1.17f) / 2f, ScreenFormatRule.TypeSize(17, formats[3], half: true), 0.001f, "its lines: calc(size * (1 + type) / 2)");
            Assert.AreEqual(17f, ScreenFormatRule.TypeSize(17, formats[0]), "a phone: as drawn");
            Assert.AreEqual(1f, ScreenFormatRule.TypeScale(new ScreenFormat()), "none: 1");
            Assert.AreEqual((1.25f, 1.2f, 1f, 1f), (ScreenFormatRule.TitleScale(formats[2]), ScreenFormatRule.BodyScale(formats[3]), ScreenFormatRule.TitleScale(formats[0]), ScreenFormatRule.BodyScale(new ScreenFormat())),
                "L3e's type scale per format: titles and the rest, a tablet's, none: 1");
            var broken = ScreenFormats.Defaults();
            broken[2].lengths.First(t => t.name == ScreenFormats.Column).value = "wide";
            broken.RemoveAt(0);
            CollectionAssert.AreEqual(new[] { "Formats: \"phone-p\" is there 0 times (once each)", "Tablet, portrait: --ts-fmt-column \"wide\" is not a length" },
                ScreenFormatRule.Problems(broken));
        }
    }
}
