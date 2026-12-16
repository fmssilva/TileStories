using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Tier 0 of the Navigation Bar (_3.3 S4 third round, NavBarRule): the five default groups (one per navigable family in the families'
    // order, AR inside Media, Community inside Play), a wall's own rows (hidden, merged, their blanks filled from the first family), the groups
    // ONE card shows -- on the SHIPPED Ribeira Palace through the real BlockStackBuilder and CardNavModel -- the group a block belongs to, the
    // words, v5's defaults (an unknown value reads as its default), a pre-v5 config read unchanged, the disc and the over-the-hero rule;
    // the Sticky Action row (its default, a config from before it, its matrix).
    [Category("Card")]
    public class NavBarRuleTests
    {
        private const string Painting = TileStories.Tests.ReferenceCard.Golden;

        private static CardNavigationSettings Nav(System.Action<CardNavBarSettings> edit = null)
        {
            var nav = new CardNavigationSettings { bar = new CardNavBarSettings() };
            edit?.Invoke(nav.bar);
            return nav;
        }

        private static WallConfigData Shipped() =>
            TestWall.Load();

        private static List<BlockStackBuilder.Entry> Entries(WallConfigData config, string poiId) =>
            BlockStackBuilder.Build(config.pois.Single(p => p.id == poiId), config.card_settings, BlockRegistry.Shared, config.pois).Entries;

        private static string FamilyOf(List<BlockStackBuilder.Entry> entries, string block) =>
            entries.First(e => e.Instance.key == block).Definition.Family;

        [Test]
        public void TheCardsBarOptions_AreTheKitBarsOwnValues()
        {
            CollectionAssert.AreEqual(TsNavBar.Shapes, CardOptions.NavBarShapes, "shapes");
            CollectionAssert.AreEqual(TsNavBar.Fills, CardOptions.NavBarFills, "fills");
            CollectionAssert.AreEqual(TsNavBar.Indicators, CardOptions.NavBarIndicators, "indicators");
            CollectionAssert.AreEqual(NavBarLookRule.Labels, CardOptions.NavBarLabels, "labels");
            Assert.AreEqual(TsNavBar.Bottom, CardOptions.NavBarBottom);
            Assert.AreEqual(TsNavBar.Top, CardOptions.NavBarTop);
            Assert.AreEqual(NavBarLookRule.IconGroup, CardOptions.NavBarIconGroup);
            Assert.AreEqual(NavBarLookRule.IconAccent, CardOptions.NavBarIconAccent);
        }

        [Test]
        public void WithNoRows_TheBarHasTheSixGroups_InTheFamiliesOrder_ArInMedia_CommunityInPlay_WithTheFamilysIconAndColour()
        {
            var nav = new CardNavigationSettings();
            var items = NavBarRule.Items(nav, BlockRegistry.Shared);
            // - every navigable family that joins no other, in the families' order (an app's own family is a group of its own)
            var navigable = BlockRegistry.Shared.Families.Where(f => f.InNav).OrderBy(f => f.Order).Select(f => f.Key).ToList();
            var hosts = navigable.Where(f => !NavBarRule.DefaultJoins.ContainsKey(f)).ToList();
            CollectionAssert.AreEqual(hosts, items.Select(i => i.Key).ToList(), "one per family that joins no other, in order");
            // - DC-16: About, Stories, Media, Games, Visit (Listen joins Media; Play reads Games)
            var builtIn = new[] { BuiltInFamilies.About, BuiltInFamilies.Stories, BuiltInFamilies.Media, BuiltInFamilies.Play, BuiltInFamilies.Visit };
            CollectionAssert.AreEqual(builtIn, items.Select(i => i.Key).ToList(), "the framework's five groups, exactly and in order");
            CollectionAssert.AreEqual(new[] { BuiltInFamilies.Media, BuiltInFamilies.Ar, BuiltInFamilies.Guides }, items.Single(i => i.Key == BuiltInFamilies.Media).Families,
                "AR's blocks show the point and the audio guide plays it: in Media, after it");
            CollectionAssert.AreEqual(new[] { BuiltInFamilies.Play, BuiltInFamilies.Community }, items.Single(i => i.Key == BuiltInFamilies.Play).Families,
                "Community's blocks ask the visitor something: in Play");
            CollectionAssert.DoesNotContain(items.Select(i => i.Key).ToList(), BuiltInFamilies.Navigation, "a nav block family is never a group");
            foreach (string family in navigable)
                Assert.AreEqual(1, items.Count(i => i.Families.Contains(family)), family + " sits in exactly one default group");
            BlockRegistry.Shared.TryGetFamily(BuiltInFamilies.Play, out var play);
            var games = items.Single(i => i.Key == BuiltInFamilies.Play);
            Assert.AreEqual(play.IconKey, games.Icon);
            Assert.AreEqual(CardIconKeys.Star, games.Icon, "Games wears the kit's star");
            Assert.AreEqual(play.IconKey, games.SelectedIcon, "no chosen icon of its own: the same icon");
            Assert.AreEqual(play.ColorToken, games.ColorToken);
            Assert.AreEqual(play.LabelKey, games.LabelKey);
        }

        [Test]
        public void TheFamiliesTable_OrdersTheDefaultGroups()
        {
            var nav = new CardNavigationSettings();
            nav.families.Add(new CardFamilySetting { family = BuiltInFamilies.Visit, order = 1 });
            Assert.AreEqual(BuiltInFamilies.Visit, NavBarRule.Items(nav, BlockRegistry.Shared)[0].Key, "a family moved first leads the bar");
        }

        [Test]
        public void AWallsRows_AreTheBar_HiddenOnesLeftOut_TheirBlanksFromTheFirstFamily()
        {
            var nav = new CardNavigationSettings();
            nav.bar.items.Add(new CardNavBarItem { key = "group_1", families = new List<string> { BuiltInFamilies.Media, BuiltInFamilies.Guides },
                icon = CardIconKeys.Video, icon_selected = CardIconKeys.Play, color = "--ts-accent" });
            nav.bar.items.Add(new CardNavBarItem { key = BuiltInFamilies.About, families = new List<string> { BuiltInFamilies.About } });
            nav.bar.items.Add(new CardNavBarItem { key = BuiltInFamilies.Visit, shown = false, families = new List<string> { BuiltInFamilies.Visit } });
            var items = NavBarRule.Items(nav, BlockRegistry.Shared);
            CollectionAssert.AreEqual(new[] { "group_1", BuiltInFamilies.About }, items.Select(i => i.Key).ToList(), "the rows' order, the hidden one out");
            Assert.AreEqual(CardIconKeys.Video, items[0].Icon);
            Assert.AreEqual(CardIconKeys.Play, items[0].SelectedIcon);
            Assert.AreEqual("--ts-accent", items[0].ColorToken);
            BlockRegistry.Shared.TryGetFamily(BuiltInFamilies.Media, out var media);
            Assert.AreEqual(media.LabelKey, items[0].LabelKey, "no words of its own: its first family's");
            BlockRegistry.Shared.TryGetFamily(BuiltInFamilies.About, out var about);
            Assert.AreEqual(about.IconKey, items[1].Icon, "a blank icon: the family's");
            Assert.AreEqual(about.ColorToken, items[1].ColorToken, "a blank colour: the family's");
        }

        [Test]
        public void TheRibeiraPalace_ShowsEachGroupItHasBlocksOf_InTheBarsOrder_EachLandingOnItsFirstBlock()
        {
            var config = Shipped();
            var entries = Entries(config, Painting);
            var model = CardNavModel.Build(entries, BlockRegistry.Shared, config.card_settings);
            var items = NavBarRule.Items(new CardNavigationSettings(), BlockRegistry.Shared);
            var bar = NavBarRule.Entries(items, model.Targets, block => FamilyOf(entries, block));
            var families = model.Targets.Select(t => FamilyOf(entries, t)).Distinct().ToList();
            CollectionAssert.AreEquivalent(items.Where(i => i.Families.Any(families.Contains)).Select(i => i.Key).ToList(),
                bar.Select(e => e.Item.Key).ToList(), "one group per group of families the card has blocks of");
            Assert.GreaterOrEqual(bar.Count, NavBarRule.MinEntries, "precondition: the card shows a bar");
            var order = items.Select(i => i.Key).ToList();
            CollectionAssert.IsOrdered(bar.Select(e => order.IndexOf(e.Item.Key)).ToList(), "the bar's order, never the scroll's");
            foreach (var entry in bar)
            {
                string first = model.Targets.First(t => entry.Item.Families.Contains(FamilyOf(entries, t)));
                Assert.AreEqual(first, entry.FirstTarget, entry.Item.Key + " lands on its first block in the stack");
                foreach (string target in entry.Targets) Assert.AreEqual(bar.IndexOf(entry), NavBarRule.EntryOf(bar, target), target + " belongs to it");
            }
            Assert.AreEqual(-1, NavBarRule.EntryOf(bar, "no_such_block"));
            Assert.AreEqual(-1, NavBarRule.EntryOf(bar, null));
        }

        [Test]
        public void AFamilyInTwoRows_BelongsToTheFirst_AndAGroupWithNoBlockIsLeftOut()
        {
            var items = new List<NavBarRule.Item>
            {
                new("a", null, null, null, null, null, new[] { "about" }),
                new("b", null, null, null, null, null, new[] { "about", "media" }),
                new("c", null, null, null, null, null, new[] { "visit" }),
            };
            var targets = new[] { "x1", "x2", "x3" };
            var family = new Dictionary<string, string> { ["x1"] = "media", ["x2"] = "about", ["x3"] = "media" };
            var bar = NavBarRule.Entries(items, targets, t => family[t]);
            CollectionAssert.AreEqual(new[] { "a", "b" }, bar.Select(e => e.Item.Key).ToList(), "c has no block here");
            CollectionAssert.AreEqual(new[] { "x2" }, bar[0].Targets, "about's block goes to the first row that holds it");
            CollectionAssert.AreEqual(new[] { "x1", "x3" }, bar[1].Targets);
        }

        [Test]
        public void TheBarShows_OnlyWhenOn_OnACardWithNavigation_WithTwoGroups()
        {
            var nav = new CardNavigationSettings();
            Assert.IsTrue(NavBarRule.Enabled(nav), "on by default: the visitor's main way round the card");
            Assert.AreEqual(CardOptions.NavNone, nav.top, "with the bar on, the old Top Bar defaults to none");
            Assert.AreEqual(CardOptions.NavNone, nav.bottom);
            Assert.AreEqual(CardOptions.NavNone, nav.menu);
            Assert.IsTrue(NavBarRule.Shows(nav, true, 2));
            Assert.IsFalse(NavBarRule.Shows(nav, true, 1), "one group is no choice");
            Assert.IsFalse(NavBarRule.Shows(nav, false, 6), "a short card stays clean (Show Navigation From)");
            Assert.IsFalse(NavBarRule.Enabled(null));
            nav.bar.enabled = false;
            Assert.IsFalse(NavBarRule.Shows(nav, true, 6), "off: the old elements instead");
        }

        [Test]
        public void TheWords_AreTheRowsOwn_ElseTheFamilysWord_ElseTheKey()
        {
            var own = new NavBarRule.Item("group_1", new List<ScopeCell> { new ScopeCell("en", "Watch") }, null, null, null, null, new string[0]);
            Assert.AreEqual("Watch", NavBarRule.Words(own, null), "its own words");
            var bare = new NavBarRule.Item("group_2", null, "no_such_string_key", null, null, null, new string[0]);
            Assert.AreEqual("group_2", NavBarRule.Words(bare, null), "no words anywhere: the key");
        }

        [Test]
        public void TheDefaults_AreV5sAndTheP3cReviews_AndEveryOption_ReadsItsDefault_ForAnUnknownValue()
        {
            var fresh = new CardNavBarSettings();
            Assert.AreEqual(CardOptions.NavBarBottom, NavBarRule.Position(fresh));
            Assert.AreEqual(CardOptions.NavBarFloating, NavBarRule.Shape(fresh));
            Assert.AreEqual(CardOptions.NavBarSolid, NavBarRule.Fill(fresh));
            Assert.AreEqual(CardOptions.NavBarIndicatorRaised, NavBarRule.Indicator(fresh));
            Assert.AreEqual(CardOptions.NavBarChosenIconFilled, NavBarRule.ChosenIcon(fresh));
            Assert.AreEqual(CardOptions.NavBarLabelsIconAndText, NavBarRule.Labels(fresh));
            // - the P3c review, second pass c: the chosen disc in its group's colour, every icon in its group's tone
            Assert.AreEqual(CardOptions.NavBarColourGroup, NavBarRule.SelectedColour(fresh));
            Assert.AreEqual(CardOptions.NavBarIconGroup, NavBarRule.IconColour(fresh));
            Assert.IsTrue(NavBarRule.BoldChosen(fresh));
            Assert.AreEqual(CardOptions.NavBarShowAlways, NavBarRule.Show(fresh));
            Assert.IsFalse(NavBarRule.HidesWhileScrolling(fresh));
            // - the raw fields carry the same values (what a new config writes)
            Assert.AreEqual(NavBarRule.Position(fresh), fresh.position);
            Assert.AreEqual(NavBarRule.Fill(fresh), fresh.fill);
            Assert.AreEqual(NavBarRule.Indicator(fresh), fresh.indicator);
            Assert.AreEqual(NavBarRule.ChosenIcon(fresh), fresh.chosen_icon);
            Assert.AreEqual(NavBarRule.SelectedColour(fresh), fresh.selected_color);
            Assert.AreEqual(NavBarRule.IconColour(fresh), fresh.icon_color);
            Assert.AreEqual(NavBarRule.Show(fresh), fresh.show);

            var unknown = new CardNavBarSettings
            {
                position = "x", shape = "x", fill = "x", indicator = "x", chosen_icon = "x", labels = "x", selected_color = "x", show = "x",
                hide_on_scroll = "x", icon_color = "x",
            };
            Assert.AreEqual(NavBarRule.Position(fresh), NavBarRule.Position(unknown));
            Assert.AreEqual(NavBarRule.Shape(fresh), NavBarRule.Shape(unknown));
            Assert.AreEqual(NavBarRule.Fill(fresh), NavBarRule.Fill(unknown));
            Assert.AreEqual(NavBarRule.Indicator(fresh), NavBarRule.Indicator(unknown));
            Assert.AreEqual(NavBarRule.ChosenIcon(fresh), NavBarRule.ChosenIcon(unknown), "Plain is listed first, Filled stays the default");
            Assert.AreEqual(NavBarRule.Labels(fresh), NavBarRule.Labels(unknown));
            Assert.AreEqual(NavBarRule.SelectedColour(fresh), NavBarRule.SelectedColour(unknown));
            Assert.AreEqual(NavBarRule.IconColour(fresh), NavBarRule.IconColour(unknown));
            Assert.AreEqual(NavBarRule.Show(fresh), NavBarRule.Show(unknown));
            Assert.AreEqual(NavBarRule.HideOnScroll(fresh), NavBarRule.HideOnScroll(unknown));
            Assert.IsTrue(NavBarRule.AtBottom(fresh));
            fresh.position = CardOptions.NavBarTop;
            Assert.IsFalse(NavBarRule.AtBottom(fresh));
            // - the Editor's option lists are v5's, in its order
            CollectionAssert.AreEqual(new[] { "Bottom", "Top" }, CardOptions.NavBarPositionLabels);
            CollectionAssert.AreEqual(new[] { "Floating", "Full Width" }, CardOptions.NavBarShapeLabels);
            CollectionAssert.AreEqual(new[] { "Solid", "Glass", "Clear" }, CardOptions.NavBarFillLabels);
            CollectionAssert.AreEqual(new[] { "Raised", "Pill", "Underline", "None" }, CardOptions.NavBarIndicatorLabels);
            CollectionAssert.AreEqual(new[] { "Plain", "Filled" }, CardOptions.NavBarChosenIconLabels);
            CollectionAssert.AreEqual(new[] { "Icon And Text", "Icon", "Text", "Text On The Chosen" }, CardOptions.NavBarLabelLabels);
            CollectionAssert.AreEqual(new[] { "Accent", "Ink", "Group" }, CardOptions.NavBarSelectedColourLabels);
            CollectionAssert.AreEqual(new[] { "Group", "Accent", "Neutral" }, CardOptions.NavBarIconColourLabels);
            CollectionAssert.AreEqual(new[] { "Always", "After The Hero" }, CardOptions.NavBarShowLabels);
        }

        // A config written before P3d (no sticky_action) loads Sticky Action Automatic
        [Test]
        public void AConfigFromBeforeStickyAction_LoadsItAutomatic()
        {
            var old = JsonUtility.FromJson<CardNavBarSettings>("{\"position\":\"bottom\"}");
            Assert.AreEqual(CardOptions.NavBarStickyAuto, NavBarRule.StickyAction(old));
        }

        // Sticky Action: Automatic leaves the old sticky action out only while the bar floats at the bottom; Shown / Hidden as picked; with the
        // bar off it is drawn as before the bar; an unknown value reads Automatic
        [Test]
        public void TheStickyAction_IsOffUnderABottomBar_ByDefault_KeptAsAnOption()
        {
            Assert.IsFalse(NavBarRule.StickyActionShown(Nav()), "the default (bar at the Bottom, Automatic): off");
            Assert.IsTrue(NavBarRule.StickyActionShown(Nav(b => b.position = CardOptions.NavBarTop)), "the bar at Top, Automatic: drawn");
            Assert.IsTrue(NavBarRule.StickyActionShown(Nav(b => b.sticky_action = CardOptions.NavBarStickyShown)), "Shown under a bottom bar");
            Assert.IsFalse(NavBarRule.StickyActionShown(Nav(b => { b.position = CardOptions.NavBarTop; b.sticky_action = CardOptions.NavBarStickyHidden; })), "Hidden at Top");
            Assert.IsTrue(NavBarRule.StickyActionShown(Nav(b => { b.enabled = false; b.sticky_action = CardOptions.NavBarStickyHidden; })), "the bar off: drawn as before");
            Assert.IsTrue(NavBarRule.StickyActionShown(null), "no navigation settings: drawn");
            Assert.AreEqual(CardOptions.NavBarStickyAuto, NavBarRule.StickyAction(new CardNavBarSettings { sticky_action = "sometimes" }), "unknown = Automatic");
            CollectionAssert.AreEqual(new[] { "Automatic", "Shown", "Hidden" }, CardOptions.NavBarStickyActionLabels);
        }

        [Test]
        public void APreV5Config_LoadsUnchanged_ItsUnderTitleReadsAsTop_TheDroppedKeysIgnored()
        {
            // - the bar as the shipped wall wrote it before v5 (git history of config.json), with other values and a merged group of its own
            const string json = "{\"enabled\": true, \"position\": \"under_title\", \"show\": \"after_hero\", \"hide_on_scroll\": \"down\", "
                + "\"shape\": \"full_width\", \"corner_radius\": 26.0, \"side_margin\": 12.0, \"height\": 56.0, \"fill\": \"glass\", "
                + "\"fill_opacity\": 0.5, \"border\": true, \"shadow\": true, \"indicator\": \"pill\", \"slide_indicator\": true, "
                + "\"bold_selected\": false, \"enlarge_selected\": true, \"selected_color\": \"group\", \"idle_color\": \"muted\", "
                + "\"labels\": \"selected_only\", \"items\": [{\"key\": \"group_1\", \"shown\": true, \"families\": [\"media\", \"guides\"]}]}";
            var bar = JsonUtility.FromJson<CardNavBarSettings>(json);
            Assert.IsTrue(bar.enabled);
            Assert.AreEqual(CardOptions.NavBarTop, NavBarRule.Position(bar), "under_title is Top");
            Assert.AreEqual(CardOptions.NavBarUnderTitle, bar.position, "...read as Top, never rewritten by a read");
            Assert.AreEqual(CardOptions.NavBarShowAfterHero, NavBarRule.Show(bar));
            Assert.IsTrue(NavBarRule.HidesWhileScrolling(bar));
            Assert.AreEqual(CardOptions.NavBarFullWidth, NavBarRule.Shape(bar));
            Assert.AreEqual(CardOptions.NavBarGlass, NavBarRule.Fill(bar));
            Assert.AreEqual(CardOptions.NavBarIndicatorPill, NavBarRule.Indicator(bar));
            Assert.IsFalse(NavBarRule.BoldChosen(bar));
            Assert.AreEqual(CardOptions.NavBarColourGroup, NavBarRule.SelectedColour(bar), "Group is kept");
            Assert.AreEqual(CardOptions.NavBarLabelsSelectedOnly, NavBarRule.Labels(bar));
            Assert.AreEqual(CardOptions.NavBarChosenIconFilled, NavBarRule.ChosenIcon(bar), "a key it never wrote: v5's default");
            Assert.AreEqual(1, bar.items.Count);
            CollectionAssert.AreEqual(new[] { "media", "guides" }, bar.items[0].families);
            // - written back, the dropped keys are simply gone and everything it set is kept
            string written = JsonUtility.ToJson(bar);
            StringAssert.DoesNotContain("corner_radius", written);
            StringAssert.DoesNotContain("idle_color", written);
            Assert.AreEqual(written, JsonUtility.ToJson(JsonUtility.FromJson<CardNavBarSettings>(written)));
        }

        [Test]
        public void TheShippedWall_CarriesV5sDefaults_AndTheOldElementsAtNone()
        {
            var nav = Shipped().card_settings.navigation;
            Assert.AreEqual(JsonUtility.ToJson(new CardNavBarSettings()), JsonUtility.ToJson(nav.bar), "the wall's bar = the framework's");
            Assert.AreEqual(CardOptions.NavNone, nav.top);
            Assert.AreEqual(CardOptions.NavNone, nav.bottom);
            Assert.AreEqual(CardOptions.NavNone, nav.menu);
        }

        [Test]
        public void TheChosenDisc_IsRaisedsOrFilleds_NeverOnABarOfWordsAlone()
        {
            var bar = new CardNavBarSettings();
            Assert.IsTrue(NavBarRule.ChosenDisc(bar), "Raised");
            bar.indicator = CardOptions.NavBarIndicatorPill;
            Assert.IsTrue(NavBarRule.ChosenDisc(bar), "Filled with any indicator");
            bar.chosen_icon = CardOptions.NavBarChosenIconPlain;
            Assert.IsFalse(NavBarRule.ChosenDisc(bar), "Plain, no Raised: no disc");
            bar.chosen_icon = CardOptions.NavBarChosenIconFilled;
            bar.labels = CardOptions.NavBarLabelsText;
            Assert.IsFalse(NavBarRule.ChosenDisc(bar), "words alone: no icon to fill");
            bar.indicator = CardOptions.NavBarIndicatorRaised;
            Assert.IsTrue(NavBarRule.ChosenDisc(bar), "Raised always rides a disc");
        }

        [Test]
        public void OverTheHero_AtTheBottom_ByItsTopEdge_AtTop_ByItsFoot_NeverWithoutAPictureHero()
        {
            // - a hero ending at 600; v5's 24 margin
            Assert.IsTrue(NavBarRule.OverHero(true, 575f, 637f, 600f, 24f), "bottom: the top edge 25 above the hero's foot");
            Assert.IsFalse(NavBarRule.OverHero(true, 577f, 639f, 600f, 24f), "...23 above: no longer on it");
            Assert.IsTrue(NavBarRule.OverHero(false, 513f, 575f, 600f, 24f), "top: the foot 25 above the hero's foot");
            Assert.IsFalse(NavBarRule.OverHero(false, 515f, 577f, 600f, 24f));
            Assert.IsFalse(NavBarRule.OverHero(true, 0f, 62f, float.NaN, 24f), "no picture hero");
            var nav = new CardNavigationSettings();
            Assert.IsTrue(NavBarRule.ClearsHeroFoot(nav), "the default bar floats at the bottom from the start: the words rise over it");
            nav.bar.show = CardOptions.NavBarShowAfterHero;
            Assert.IsFalse(NavBarRule.ClearsHeroFoot(nav));
            nav.bar.show = CardOptions.NavBarShowAlways;
            nav.bar.position = CardOptions.NavBarTop;
            Assert.IsFalse(NavBarRule.ClearsHeroFoot(nav));
        }

        [Test]
        public void TheLabels_SayWhatEachGroupShows()
        {
            Assert.IsTrue(NavBarLookRule.ShowsIcon(CardOptions.NavBarLabelsIconAndText, true));
            Assert.IsFalse(NavBarLookRule.ShowsIcon(CardOptions.NavBarLabelsText, true));
            Assert.IsFalse(NavBarLookRule.ShowsIcon(CardOptions.NavBarLabelsIcon, false), "no icon to show");
            Assert.IsTrue(NavBarLookRule.ShowsWords(CardOptions.NavBarLabelsIcon, false, false), "a group with no icon always shows its words");
            Assert.IsFalse(NavBarLookRule.ShowsWords(CardOptions.NavBarLabelsIcon, true, true));
            Assert.IsTrue(NavBarLookRule.ShowsWords(CardOptions.NavBarLabelsSelectedOnly, true, true), "the chosen group's words");
            Assert.IsFalse(NavBarLookRule.ShowsWords(CardOptions.NavBarLabelsSelectedOnly, true, false), "...the others' not");
        }

        [Test]
        public void Label_TheChosenInItsGroupsColour_TheLitGuideInDarkGold_BothBold()
        {
            Assert.AreEqual("--ts-family-media", NavBarLookRule.LabelToken(true, false, "--ts-family-media", "--ts-family-media", null));
            Assert.AreEqual("--ts-family-media-text", NavBarLookRule.LabelToken(true, true, "--ts-ink-2", "--ts-family-media", "--ts-family-media-text"));
            Assert.AreEqual("--ts-accent", NavBarLookRule.LabelToken(true, false, null, null, null));
            Assert.AreEqual("--ts-guide-label", NavBarLookRule.LabelToken(false, true, "--ts-family-about", "--ts-family-about", null));
            Assert.AreEqual("--ts-family-about", NavBarLookRule.LabelToken(false, false, "--ts-family-about", "--ts-family-about", null));
            Assert.AreEqual("--ts-ink-2", NavBarLookRule.LabelToken(false, false, null, null, null));
            Assert.IsTrue(NavBarLookRule.LabelBold(true, false));
            Assert.IsTrue(NavBarLookRule.LabelBold(false, true));
            Assert.IsFalse(NavBarLookRule.LabelBold(false, false));
        }

        // Icon Colour (the P3c review, second pass c), on the theme's own values in both modes: Group -- every icon in its group's -text tone
        // (a family's, the accent's), each >= 4.5:1 on the solid bar (--ts-bar, the default fill and Clear's after the hero); the chosen disc
        // in the group's colour with the ink made for it (InkOn: the family's -ink, the accent's on-accent) at >= 4.5:1; Accent -- the
        // accent's text tone; Neutral -- the idle ink. The render tests read the other fills
        [Test]
        public void IconColour_GroupIconsReadOnTheBar_AndTheChosenDiscsInkReadsOnItsColour_InBothModes()
        {
            Assert.AreEqual("--ts-family-media", NavBarLookRule.IconToken(CardOptions.NavBarIconGroup, "--ts-family-media"), "the section's own colour (DC3 b01)");
            Assert.AreEqual("--ts-accent", NavBarLookRule.IconToken(CardOptions.NavBarIconGroup, "--ts-accent"), "a group coloured by the accent");
            Assert.AreEqual("--ts-ink-2", NavBarLookRule.IconToken(CardOptions.NavBarIconGroup, ""), "a group with no colour: the idle ink");
            Assert.AreEqual("--ts-accent-text", NavBarLookRule.IconToken(CardOptions.NavBarIconAccent, "--ts-family-media"));
            Assert.AreEqual("--ts-ink-2", NavBarLookRule.IconToken(CardOptions.NavBarIconNeutral, "--ts-family-media"));
            Assert.AreEqual("--ts-family-media-ink", NavBarLookRule.InkOn("--ts-family-media"));
            Assert.AreEqual("--ts-on-accent", NavBarLookRule.InkOn("--ts-accent"));

            var theme = UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(FrameworkPaths.ThemeDefaultAsset);
            Assert.IsNotNull(theme, "precondition: the framework theme");
            // - every colour a Bar Groups row can wear: each registered family's and the accent (the Colour popup's choices)
            var colours = BlockRegistry.Shared.Families.Select(f => "--ts-family-" + f.Key).Distinct().Append("--ts-accent").ToList();
            Assert.GreaterOrEqual(colours.Count, 8, "precondition: the families are registered");
            float worstIcon = float.MaxValue, worstDisc = float.MaxValue;
            string worstIconWhat = "", worstDiscWhat = "";
            foreach (string mode in CardOptions.Modes)
            {
                var r = theme.ResolverFor(mode);
                Color Of(string token)
                {
                    Assert.IsTrue(r.TryColour(token, out Color c), mode + ": the theme has " + token);
                    return new Color(c.r, c.g, c.b, 1f);
                }
                Color bar = Of("--ts-bar");
                foreach (string colour in colours)
                    foreach (string option in CardOptions.NavBarIconColours)
                    {
                        string token = NavBarLookRule.IconToken(option, colour);
                        float icon = UIAccessibility.ContrastRatio(Of(token), bar);
                        if (icon < worstIcon) { worstIcon = icon; worstIconWhat = $"{mode} {option}: {token} on --ts-bar"; }
                    }
                foreach (string colour in colours)
                {
                    float disc = UIAccessibility.ContrastRatio(Of(NavBarLookRule.InkOn(colour)), Of(colour));
                    if (disc < worstDisc) { worstDisc = disc; worstDiscWhat = $"{mode}: {NavBarLookRule.InkOn(colour)} on {colour}"; }
                }
            }
            Assert.GreaterOrEqual(worstIcon, 4.5f, "every icon reads on the bar -- worst: " + worstIconWhat + " = " + worstIcon.ToString("0.00") + ":1");
            Assert.GreaterOrEqual(worstDisc, 4.5f, "every chosen disc's icon reads on it -- worst: " + worstDiscWhat + " = " + worstDisc.ToString("0.00") + ":1");
        }

        // AT-94/95 (U-AT3a4): the main bar's chosen is its own token -- Playful light the AT2 print's navy where the accent is marigold, the
        // other looks the accent -- its glyph reads on it and its bold label reads on the bar; the path ink is the same navy in Playful light
        [Test]
        public void MainChosen_PlayfulLightNavy_TheOtherLooksTheAccent_ItsInkAndLabelRead_AndThePathInkFollows()
        {
            Assert.AreEqual("--ts-navbar-main-chosen-ink", NavBarLookRule.InkOn(NavBarLookRule.MainChosen));
            Assert.AreEqual(NavBarLookRule.MainChosen, NavBarLookRule.LabelToken(true, false, "--ts-ink-2", NavBarLookRule.MainChosen, null), "the chosen label wears the chosen colour");
            foreach (string style in new[] { "premium", "playful" })
                foreach (string mode in new[] { "light", "dark" })
                {
                    // - the look as a screen wears it (its root's classes: the style, the mode and the knobs the app lays)
                    var root = new UnityEngine.UIElements.VisualElement();
                    ThemeController.ApplyLook(root, style, mode);
                    Assert.IsTrue(ThemeController.TryResolverFor(root, out var r), $"precondition: the look {style} {mode}");
                    Color Of(string token)
                    {
                        Assert.IsTrue(r.TryColour(token, out Color c), $"{style} {mode}: the theme has {token}");
                        return new Color(c.r, c.g, c.b, 1f);
                    }
                    Color chosen = Of(NavBarLookRule.MainChosen);
                    bool navy = style == "playful" && mode == "light";
                    Color expected = navy ? Of("--ts-pal-glass-blue-650") : Of("--ts-accent");
                    Assert.AreEqual(expected, chosen, $"{style} {mode}: the main chosen is " + (navy ? "the AT2 navy" : "the accent"));
                    float ink = UIAccessibility.ContrastRatio(Of(NavBarLookRule.InkOn(NavBarLookRule.MainChosen)), chosen);
                    Assert.GreaterOrEqual(ink, 4.5f, $"{style} {mode}: the glyph reads on the chosen disc ({ink:0.00}:1)");
                    float label = UIAccessibility.ContrastRatio(chosen, Of("--ts-bar"));
                    Assert.GreaterOrEqual(label, 3f, $"{style} {mode}: the bold chosen label reads on the bar ({label:0.00}:1)");
                    Assert.AreEqual(navy ? Of("--ts-pal-glass-blue-650") : Of("--ts-accent-text"), Of("--ts-path-ink"), $"{style} {mode}: the path ink (AT-95)");
                }
        }
    }
}
