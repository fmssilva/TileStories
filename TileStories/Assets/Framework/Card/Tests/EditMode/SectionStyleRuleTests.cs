// SectionStyleRule, tier 0: v6's defaults and every option's reading.
// An old config loads (old divider names read as TsDivider forms); the nearest level wins; the Intensity cap keeps every eyebrow
// token and the body ink at 7:1 over a black and a white camera (_3.3 fourth round, P3).
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.LookKit;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class SectionStyleRuleTests
    {
        private static float Amount(SectionStyleRule.Style s, int position, float y) => WashRule.AmountAt(s.Start, s.Intensity, s.TintDepth, position % 2 == 1, y);

        private static System.Collections.Generic.List<(float Offset, float Amount)> Stops(SectionStyleRule.Style s, int position, float top) =>
            WashRule.Stops(s.Start, s.Intensity, s.TintDepth, position % 2 == 1, top);

        [Test]
        public void TheDefaults_AreV6s_AndAnOldConfigLoadsThemUnchanged()
        {
            var s = new CardSectionSettings();
            Assert.AreEqual(CardOptions.SectionStartTiles, SectionStyleRule.Start(s));
            Assert.AreEqual(CardOptions.SectionDividerNone, SectionStyleRule.Divider(s));
            Assert.AreEqual(CardOptions.SectionColourGroup, SectionStyleRule.Colour(s));
            Assert.AreEqual(0.12f, SectionStyleRule.Intensity(s), 1e-6f);
            Assert.AreEqual(CardOptions.SectionMotionReveal, SectionStyleRule.Motion(s));
            Assert.AreEqual(CardOptions.SectionVarySame, SectionStyleRule.Vary(s));
            Assert.AreEqual(CardOptions.SectionReplayEveryPass, SectionStyleRule.Replay(s), "P3d: Replay Every Pass");
            Assert.AreEqual(120f, SectionStyleRule.TintDepth(s), "P3d: Tint Depth 120");
            Assert.IsFalse(SectionStyleRule.Of(s, 1, 1, "").Once);
            Assert.AreEqual(120f, SectionStyleRule.Of(s, 1, 1, "").TintDepth);
            Assert.IsTrue(SectionStyleRule.IsOpen(new CardContainerSettings()), "Blocks Open by default");
            var old = JsonUtility.FromJson<CardSettings>("{\"container\":{\"open_stop\":\"half\"},\"navigation\":{\"bar\":{\"items\":[{\"key\":\"about\",\"families\":[\"about\"]}]}}}");
            Assert.AreEqual(CardOptions.SectionStartTiles, old.sections.start);
            Assert.AreEqual(CardOptions.BlocksOpen, old.container.blocks);
            Assert.AreEqual("", old.navigation.bar.items[0].section_style);
            Assert.AreEqual(CardOptions.StopHalf, old.container.open_stop, "its own values kept");
            var p3c = JsonUtility.FromJson<CardSettings>("{\"sections\":{\"start\":\"wave\",\"motion\":\"drift\"}}");
            Assert.AreEqual(CardOptions.SectionStartWave, p3c.sections.start, "its own Start kept");
            Assert.AreEqual(CardOptions.SectionReplayEveryPass, SectionStyleRule.Replay(p3c.sections));
            Assert.AreEqual(120f, SectionStyleRule.TintDepth(p3c.sections));
            Assert.IsTrue(SectionStyleRule.Of(new CardSectionSettings { replay = CardOptions.SectionReplayOnce }, 1, 1, "").Once, "Once read");
            Assert.AreEqual(CardSectionSettings.TintDepthMin, SectionStyleRule.TintDepth(new CardSectionSettings { tint_depth = 2f }), "clamped low");
            Assert.AreEqual(CardSectionSettings.TintDepthMax, SectionStyleRule.TintDepth(new CardSectionSettings { tint_depth = 900f }), "clamped high");
            Assert.AreEqual(120f, SectionStyleRule.TintDepth(new CardSectionSettings { tint_depth = float.NaN }), "unreadable = the default");
            var odd = new CardSectionSettings { start = "zigzag", divider = "?", colour = "pink", motion = "spin", vary = "x", intensity = 0.3f, replay = "twice" };
            Assert.AreEqual(CardOptions.SectionReplayEveryPass, SectionStyleRule.Replay(odd));
            CollectionAssert.AreEqual(new[] { "Every Pass", "Once" }, CardOptions.SectionReplayLabels);
            Assert.AreEqual(CardOptions.SectionStartTiles, SectionStyleRule.Start(odd));
            Assert.AreEqual(CardOptions.SectionDividerNone, SectionStyleRule.Divider(odd));
            Assert.AreEqual(CardOptions.SectionColourGroup, SectionStyleRule.Colour(odd));
            Assert.AreEqual(CardOptions.SectionMotionReveal, SectionStyleRule.Motion(odd));
            Assert.AreEqual(CardOptions.SectionVarySame, SectionStyleRule.Vary(odd));
            Assert.AreEqual(CardSectionSettings.IntensityMax, SectionStyleRule.Intensity(odd), "v6's 0.30 reads as the cap");
            Assert.IsFalse(SectionStyleRule.IsOpen(new CardContainerSettings { blocks = CardOptions.BlocksCards }));
            CollectionAssert.AreEqual(new[] { "Plain", "Bands", "Fade", "Wave", "Tiles" }, CardOptions.SectionStartLabels, "v6's names and order");
            CollectionAssert.AreEqual(new[] { "None", "Base line", "Light line", "Line with symbol", "Tile line", "Important line" }, DividerNameRule.SectionLabels, "the kit's line names");
        }

        [Test]
        public void ATilesOrWaveStart_ReplacesTheDividerBeforeIt_ThePlainerStartsKeepIt()
        {
            foreach (string divider in DividerNameRule.SectionForms)
                foreach (string start in CardOptions.SectionStarts)
                {
                    var s = new CardSectionSettings { start = start, divider = divider };
                    bool ornament = start == CardOptions.SectionStartTiles || start == CardOptions.SectionStartWave;
                    Assert.AreEqual(ornament, SectionStyleRule.OrnamentStart(start), start);
                    Assert.AreEqual(ornament ? CardOptions.SectionDividerNone : divider, SectionStyleRule.Of(s, 2, 2, "").Divider,
                        $"{start} start, {divider} divider: one ornament per boundary");
                    Assert.AreEqual(CardOptions.SectionDividerNone, SectionStyleRule.Of(s, 0, 0, "").Divider, "never before the first section");
                }
            var card = new CardSectionSettings { start = CardOptions.SectionStartFade, divider = CardOptions.SectionDividerMosaic };
            Assert.AreEqual(CardOptions.SectionDividerNone, SectionStyleRule.Of(card, 1, 1, CardOptions.SectionStartTiles).Divider,
                "a group's own Tiles takes its divider away, for that group alone");
            Assert.AreEqual(TsDivider.Tiles, SectionStyleRule.Of(card, 2, 2, "").Divider, "...the card's Fade sections keep theirs (old Mosaic reads as the Tile line)");
            card.vary = CardOptions.SectionVaryByGroup;
            CollectionAssert.AreEqual(new[] { TsDivider.Tiles, "none", "none", TsDivider.Tiles },
                Enumerable.Range(1, 4).Select(g => SectionStyleRule.Of(card, g, g - 1, "").Divider), "By Group: fade keeps it, wave and tiles replace it");
            Assert.AreEqual(CardOptions.SectionDividerNone, SectionStyleRule.Divider(new CardSectionSettings()), "precondition: the default card has no divider");
        }

        [Test]
        public void TheNearestLevelWins_TheGroupsSectionStyle_OverVary_OverTheCardsStart_AndTheFirstSectionHasNoDivider()
        {
            var s = new CardSectionSettings { start = CardOptions.SectionStartWave, divider = CardOptions.SectionDividerAzulejo };
            Assert.AreEqual(CardOptions.SectionStartWave, SectionStyleRule.Of(s, 1, 3, "").Start, "the card's Start");
            Assert.AreEqual(CardOptions.SectionStartBands, SectionStyleRule.Of(s, 1, 3, CardOptions.SectionStartBands).Start, "the group's own wins");
            Assert.AreEqual(CardOptions.SectionStartWave, SectionStyleRule.Of(s, 1, 3, "nonsense").Start, "an unknown group value is the card's");
            s.vary = CardOptions.SectionVaryByGroup;
            CollectionAssert.AreEqual(new[] { "fade", "wave", "tiles", "fade", "wave", "tiles" },
                Enumerable.Range(0, 6).Select(g => SectionStyleRule.Of(s, g, g, "").Start), "By Group: v6's walk, group by group");
            Assert.AreEqual(CardOptions.SectionStartPlain, SectionStyleRule.Of(s, 2, 2, CardOptions.SectionStartPlain).Start, "...the group's own still wins");
            Assert.AreEqual(CardOptions.SectionDividerNone, SectionStyleRule.Of(s, 0, 0, "").Divider, "nothing stands before the first section");
            Assert.AreEqual(TsDivider.Tiles, SectionStyleRule.Of(s, 3, 3, "").Divider, "a Fade start keeps the card's divider (old azulejo: the tile line)");
            Assert.AreEqual("--ts-family-about", TsWash.TintTokenOf(OpenSectionView.ToneOf(CardOptions.SectionColourGroup), "about"));
            Assert.AreEqual(TsWash.AccentToken, TsWash.TintTokenOf(OpenSectionView.ToneOf(CardOptions.SectionColourAccent), "about"));
            Assert.AreEqual(TsWash.NeutralToken, TsWash.TintTokenOf(OpenSectionView.ToneOf(CardOptions.SectionColourNeutral), "about"));
            Assert.AreEqual("--ts-family-about-text", TsWash.TextTokenOf("about"), "the eyebrow's words: the colour's text token");
            CollectionAssert.AreEquivalent(WashRule.Starts, CardOptions.SectionStarts, "the card's Starts are the kit's TsWash starts");
        }

        [Test]
        public void TheTint_FadesOverTintDepth_ThenThePaper_BandsTintEveryOtherSectionFlat_PlainNone()
        {
            foreach (float depth in new[] { CardSectionSettings.TintDepthMin, 120f, CardSectionSettings.TintDepthMax })
            {
                var tiles = SectionStyleRule.Of(new CardSectionSettings { intensity = 0.2f, tint_depth = depth }, 1, 1, "");
                Assert.AreEqual(0.2f, Amount(tiles, 1, 0f), 1e-6f, depth + ": the intensity where it begins");
                Assert.AreEqual(0.1f, Amount(tiles, 1, depth * 0.5f), 1e-6f, depth + ": half at half the depth");
                Assert.AreEqual(0f, Amount(tiles, 1, depth), 1e-6f, depth + ": gone at the depth");
                Assert.AreEqual(0f, Amount(tiles, 1, depth + 200f), depth + ": the paper below it");
                var stops = Stops(tiles, 1, 24f);
                Assert.AreEqual((24f, 0f), stops[0], "clear above the ground's top");
                Assert.AreEqual(0.2f, stops[1].Amount, 1e-6f, "the intensity right under the start");
                Assert.AreEqual(24f + depth, stops.Last().Offset, 1e-4f, depth + ": the fade ends the depth under it");
                Assert.AreEqual(0f, stops.Last().Amount, 1e-6f, "...at nothing");
            }
            var bands = SectionStyleRule.Of(new CardSectionSettings { start = CardOptions.SectionStartBands, intensity = 0.2f, tint_depth = 40f }, 1, 1, "");
            Assert.AreEqual(0.14f, Amount(bands, 1, 600f), 1e-6f, "an odd section: flat at 0.7 of it, all the way down, whatever the depth");
            Assert.AreEqual(0f, Amount(bands, 2, 0f), "an even one: none");
            var plain = SectionStyleRule.Of(new CardSectionSettings { start = CardOptions.SectionStartPlain }, 1, 1, "");
            Assert.IsFalse(plain.HasTint);
            Assert.AreEqual(0, Stops(plain, 1, 0f).Count, "plain draws no tint");
        }

        [Test]
        public void AtIntensityMax_EveryEyebrowAndTheBodyInk_Keep7To1_OverEveryTint_LightAndDark_OverAnyCamera()
        {
            var theme = UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(FrameworkPaths.ThemeDefaultAsset);
            Assert.IsNotNull(theme, "precondition: the framework theme");
            string[] families = { "meta", "about", "media", "guides", "stories", "ar", "play", "visit", "community", "navigation" };
            float max = CardSectionSettings.IntensityMax, worst = float.MaxValue;
            string worstWhat = "";
            foreach (string mode in CardOptions.Modes)
            {
                var r = theme.ResolverFor(mode);
                Color Of(string token)
                {
                    Assert.IsTrue(r.TryColour(token, out Color c), mode + ": the theme has " + token);
                    return c;
                }
                Color sheet = Of("--ts-sheet-open");
                var tints = families.Select(f => Of("--ts-family-" + f)).Append(Of("--ts-accent")).Append(Of(TsWash.NeutralToken)).ToList();
                var words = families.Select(f => ("--ts-family-" + f + "-text", Of("--ts-family-" + f + "-text"))).Append(("--ts-ink", Of("--ts-ink")));
                foreach (var tint in tints)
                    foreach (float a in new[] { 0f, max })
                        foreach (var camera in new[] { Color.black, Color.white })
                        {
                            var opaque = new Color(sheet.r, sheet.g, sheet.b, 1f);
                            var section = WashRule.BlendLinear(opaque, WashRule.Tint(opaque, tint, a));
                            var ground = WashRule.BlendLinear(camera, new Color(section.r, section.g, section.b, sheet.a));
                            foreach (var (token, ink) in words)
                            {
                                float ratio = UIAccessibility.ContrastRatio(ink, ground);
                                if (ratio < worst) { worst = ratio; worstWhat = $"{mode} {token} over {(Color32)tint} at {a}, camera {(Color32)camera}"; }
                            }
                        }
            }
            Assert.GreaterOrEqual(worst, 7f, "worst: " + worstWhat + " = " + worst.ToString("0.00") + ":1");
        }
    }
}
