using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Tests;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Every family: a drawn icon and theme colours; every kind: words.
    // Over BlockRegistry.Shared (framework and app): icons resolve through the TsIcons registry (CardIconKeys), colours through the
    // theme asset's resolver (contrast, section-sheet ink/glass, living-glass lights), words in English and Portuguese.
    [Category("Card")]
    public class FamilyIconAndWordsTests
    {
        private static ThemeAsset Theme()
        {
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey);
            Assert.IsNotNull(theme, "precondition: the default theme loads");
            return theme;
        }

        [Test]
        public void EveryRegisteredFamily_HasAnIconTheSetDraws_AndAColourTheThemeHolds()
        {
            var theme = Theme().ResolverFor(Theme().DefaultMode);
            var families = BlockRegistry.Shared.Families;
            Assert.GreaterOrEqual(families.Count, 9, "precondition: the nine built-in families are registered");
            foreach (var family in families)
            {
                Assert.IsFalse(string.IsNullOrEmpty(family.IconKey), family.Key + ": has an icon");
                CollectionAssert.Contains(CardIconKeys.All, family.IconKey, family.Key + ": its icon is one the set has");
                DrawnByTheKit(family.IconKey, family.Key);
                StringAssert.StartsWith("--ts-", family.ColorToken ?? "", family.Key + ": its colour is a token");
                Assert.IsTrue(theme.TryColour(family.ColorToken, out _), family.Key + ": the theme holds " + family.ColorToken);
            }
            CollectionAssert.AllItemsAreUnique(families.Select(f => f.ColorToken), "one colour per family");
            Assert.AreEqual(families.Count, families.Select(f => f.IconKey).Distinct().Count(), "one icon per family");
        }

        [Test]
        public void EveryFamilyColour_ReadsAtThreeToOne_OnTheCardsSurface()
        {
            var theme = Theme();
            Assert.Greater(theme.Modes.Count, 0, "precondition: the theme has a mode");
            foreach (var mode in theme.Modes)
            {
                var colours = theme.ResolverFor(mode.key);
                Assert.IsTrue(colours.TryColour("--ts-surface", out var surface), mode.key + ": the theme holds --ts-surface");
                foreach (var family in BlockRegistry.Shared.Families)
                {
                    Assert.IsTrue(colours.TryColour(family.ColorToken, out var colour), mode.key + ": the theme holds " + family.ColorToken);
                    float ratio = UIAccessibility.ContrastRatio(colour, surface);
                    Assert.GreaterOrEqual(ratio, 3f, mode.key + ": " + family.ColorToken + " on --ts-surface: " + ratio.ToString("F2"));
                }
            }
        }

        [Test]
        public void EveryRegisteredFamily_FindsItsSectionColours_InEveryMode()
        {
            var theme = Theme();
            foreach (var mode in theme.Modes)
            {
                var colours = theme.ResolverFor(mode.key);
                foreach (string part in new[] { "--ts-glass-edge", "--ts-glass-hi", "--ts-glass-shadow" })
                    Assert.IsTrue(colours.TryColour(part, out _), mode.key + ": the theme holds " + part);
                foreach (var family in BlockRegistry.Shared.Families)
                {
                    Assert.IsTrue(colours.TryColour(family.ColorToken, out var fill), mode.key + ": the theme holds " + family.ColorToken);
                    string ink = SectionSheetRule.InkOf(family.ColorToken), glass = SectionSheetRule.GlassOf(family.ColorToken);
                    Assert.IsTrue(colours.TryColour(ink, out var words), mode.key + ": the theme holds " + ink);
                    Assert.IsTrue(colours.TryColour(glass, out var sheet), mode.key + ": the theme holds " + glass);
                    float ratio = UIAccessibility.ContrastRatio(words, fill);
                    Assert.GreaterOrEqual(ratio, UIAccessibility.MinRatioEnhancedText, mode.key + ": " + ink + " on " + family.ColorToken + ": " + ratio.ToString("F2"));
                    Assert.That(sheet.a, Is.GreaterThan(0f).And.LessThan(1f), mode.key + ": " + glass + " is translucent glass, alpha " + sheet.a);
                }
            }
        }

        [Test]
        public void EveryRegisteredFamily_FindsItsLights_InEveryMode_TheRimLightInItsHueAtSevenTenths_NarrowerOnDark()
        {
            var theme = Theme();
            var light = theme.ResolverFor(CardOptions.ModeLight);
            var dark = theme.ResolverFor(CardOptions.ModeDark);
            Assert.IsNotNull(light, "precondition: a light mode");
            Assert.IsNotNull(dark, "precondition: a dark mode");
            foreach (var mode in theme.Modes)
            {
                var colours = theme.ResolverFor(mode.key);
                Assert.IsTrue(colours.TryNumber(TsLight.SweepArcToken, out float arc), mode.key + ": the theme holds " + TsLight.SweepArcToken);
                Assert.That(arc, Is.GreaterThan(0f).And.LessThan(360f), mode.key + ": the rim light's arc is part of a turn");
                foreach (var family in BlockRegistry.Shared.Families)
                {
                    foreach (string token in new[] { SectionSheetRule.LightOf(family.ColorToken), SectionSheetRule.Light2Of(family.ColorToken) })
                    {
                        Assert.IsTrue(colours.TryColour(token, out var glow), mode.key + ": the theme holds " + token);
                        Assert.That(glow.a, Is.GreaterThan(0f).And.LessThan(1f), mode.key + ": " + token + " is a translucent light, alpha " + glow.a);
                    }
                    Assert.IsTrue(colours.TryColour(SectionSheetRule.SweepOf(family.ColorToken), out _), mode.key + ": the theme holds " + SectionSheetRule.SweepOf(family.ColorToken));
                }
            }
            foreach (var family in BlockRegistry.Shared.Families)
            {
                light.TryColour(SectionSheetRule.SweepOf(family.ColorToken), out var onLight);
                dark.TryColour(SectionSheetRule.SweepOf(family.ColorToken), out var onDark);
                Assert.AreEqual(0.7f, onLight.a, 0.01f, family.Key + ": the family's hue at 0.7 on light metal (kit_gaps)");
                Assert.AreEqual(0.7f, onDark.a, 0.01f, family.Key + ": ...and on dark metal");
            }
            light.TryNumber(TsLight.SweepArcToken, out float lightArc);
            dark.TryNumber(TsLight.SweepArcToken, out float darkArc);
            Assert.Less(darkArc, lightArc, "the rim light is narrower on dark metal");
        }

        [Test]
        public void EveryIconOfTheSet_IsDrawnByTheKit()
        {
            foreach (string key in CardIconKeys.All) DrawnByTheKit(key, key);
        }

        private static void DrawnByTheKit(string key, string who) =>
            Assert.IsTrue(TsIcons.Resolves(CardIconKeys.KitKeyOf(key)), who + ": the kit's TsIcon draws " + key + " (TsIcons registry)");

        [Test]
        public void EveryRegisteredKind_HasWordsForAVisitor_InEnglishAndPortuguese()
        {
            var words = WordKeyChecks.Framework.WithWall(TestWall.Load().card_settings.strings);
            var kinds = BlockRegistry.Shared.All;
            Assert.IsTrue(kinds.Any(k => k.Key == "size_comparison"), "precondition: the app's kind is registered beside the framework's");
            foreach (var kind in kinds)
            {
                Assert.IsFalse(string.IsNullOrEmpty(kind.LabelKey), kind.Key + ": names its words");
                foreach (string lang in new[] { "en", "pt" })
                    Assert.IsFalse(string.IsNullOrWhiteSpace(words.Has(kind.LabelKey) ? words.Get(kind.LabelKey, lang, "expert") : ""), kind.Key + ": " + kind.LabelKey + " has " + lang + " words");
                Assert.AreNotEqual(kind.DisplayName, kind.LabelKey, kind.Key + ": a CardStrings key, not the Editor's name");
            }
        }
    }
}
