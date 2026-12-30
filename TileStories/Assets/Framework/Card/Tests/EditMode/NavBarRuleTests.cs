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
    // Tier 0 of the Navigation Bar.
    // the five default groups (one per navigable family in the families' (_3.3 S4 third round, NavBarRule) order, AR inside Media, Community inside Play), a wall's own rows (hidden, merged, their blanks filled from the first family), the groups
    // ONE card shows -- on the SHIPPED Ribeira Palace through the real BlockStackBuilder and CardNavModel -- the group a block belongs to, the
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
        public void WithNoRows_TheBarHasTheFiveGroups_InTheFamiliesOrder_ArInVisit_CommunityInPlay_WithTheFamilysIconAndColour()
        {
            var nav = new CardNavigationSettings();
            var items = NavBarRule.Items(nav, BlockRegistry.Shared);
            var navigable = BlockRegistry.Shared.Families.Where(f => f.InNav).OrderBy(f => f.Order).Select(f => f.Key).ToList();
            var hosts = navigable.Where(f => !NavBarRule.DefaultJoins.ContainsKey(f)).ToList();
            CollectionAssert.AreEqual(hosts, items.Select(i => i.Key).ToList(), "one per family that joins no other, in order");
            var builtIn = new[] { BuiltInFamilies.About, BuiltInFamilies.Stories, BuiltInFamilies.Media, BuiltInFamilies.Play, BuiltInFamilies.Visit };
            CollectionAssert.AreEqual(builtIn, items.Select(i => i.Key).ToList(), "the framework's five groups, exactly and in order");
            CollectionAssert.AreEqual(new[] { BuiltInFamilies.Media }, items.Single(i => i.Key == BuiltInFamilies.Media).Families,
                "Media alone: the audio guide is retired (R3)");
            CollectionAssert.AreEquivalent(new[] { BuiltInFamilies.Visit, BuiltInFamilies.Ar }, items.Single(i => i.Key == BuiltInFamilies.Visit).Families,
                "AR's blocks show the point on the wall or here: in Visit (R2 Q3)");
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
            nav.bar.items.Add(new CardNavBarItem { key = "group_1", families = new List<string> { BuiltInFamilies.Media, BuiltInFamilies.Ar },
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
        public void TheMediaItemWithNoBlock_IsInTheBar_WhenThePlaceHasAMediaRecord()
        {
            var items = new List<NavBarRule.Item>
            {
                new("a", null, null, null, null, null, new[] { "about" }),
                new("m", null, null, null, null, null, new[] { "media", "guides" }),
                new("v", null, null, null, null, null, new[] { "visit" }),
            };
            var family = new Dictionary<string, string> { ["x1"] = "about" };
            CollectionAssert.AreEqual(new[] { "a" }, NavBarRule.Entries(items, new[] { "x1" }, t => family[t]).Select(e => e.Item.Key).ToList(), "no block, no media record: no item");
            var bar = NavBarRule.Entries(items, new[] { "x1" }, t => family[t], mediaRecords: 1);
            CollectionAssert.AreEqual(new[] { "a", "m" }, bar.Select(e => e.Item.Key).ToList(), "the place's media give Media its item");
            CollectionAssert.IsEmpty(bar[1].Targets, "with no block of its own: its tap opens the gallery");
        }

        [Test]
        public void TheArFamily_JoinsVisit_ByDefault()
        {
            Assert.AreEqual(BuiltInFamilies.Visit, NavBarRule.DefaultJoins[BuiltInFamilies.Ar], "Show on the wall and See it here in 3D sit in Visit (R2 Q3)");
            var items = NavBarRule.Items(new CardNavigationSettings(), BlockRegistry.Shared);
            Assert.IsTrue(items.Single(i => i.Key == BuiltInFamilies.Visit).Families.Contains(BuiltInFamilies.Ar), "the Visit item holds the AR blocks");
            Assert.IsFalse(items.Any(i => i.Key == BuiltInFamilies.Ar), "no AR item of its own");
        }

        [Test]
        public void TheBarShows_OnlyWhenOn_OnACardWithNavigation_WithTwoGroups()
        {
            var nav = new CardNavigationSettings();
            Assert.IsTrue(NavBarRule.Enabled(nav), "on by default: the visitor's main way round the card");
            Assert.IsTrue(NavBarRule.Shows(nav, true, 2));
            Assert.IsFalse(NavBarRule.Shows(nav, true, 1), "one group is no choice");
            Assert.IsFalse(NavBarRule.Shows(nav, false, 6), "a short card stays clean (Show Navigation From)");
            Assert.IsFalse(NavBarRule.Enabled(null));
            nav.bar.enabled = false;
            Assert.IsFalse(NavBarRule.Shows(nav, true, 6), "off: no bar");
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
        public void TheDefaults_AreV5s_EveryOption_ReadsItsDefault_ForAnUnknownValue_AndTheBarHoldsNoLook()
        {
            var fresh = new CardNavBarSettings();
            Assert.AreEqual(CardOptions.NavBarShowAlways, NavBarRule.Show(fresh));
            Assert.IsFalse(NavBarRule.HidesWhileScrolling(fresh));
            Assert.AreEqual(NavBarRule.Show(fresh), fresh.show);

            var unknown = new CardNavBarSettings { show = "x", hide_on_scroll = "x" };
            Assert.AreEqual(NavBarRule.Show(fresh), NavBarRule.Show(unknown));
            Assert.AreEqual(NavBarRule.HideOnScroll(fresh), NavBarRule.HideOnScroll(unknown));
            CollectionAssert.AreEqual(new[] { "Always", "After The Hero" }, CardOptions.NavBarShowLabels);
            foreach (string look in new[] { "position", "shape", "fill", "indicator", "chosen_icon", "labels", "icon_color", "selected_color", "bold_selected" })
                Assert.IsNull(typeof(CardNavBarSettings).GetField(look), look + ": the bar's look is the kit's (U-KIT-ONE-LOOK)");
        }

        [Test]
        public void AConfigFromBeforeStickyAction_LoadsItAutomatic()
        {
            var old = JsonUtility.FromJson<CardNavBarSettings>("{\"position\":\"bottom\"}");
            Assert.AreEqual(CardOptions.NavBarStickyAuto, NavBarRule.StickyAction(old));
        }

        [Test]
        public void TheStickyAction_IsOffUnderTheBar_ByDefault_KeptAsAnOption()
        {
            Assert.IsFalse(NavBarRule.StickyActionShown(Nav()), "the default (Automatic): off, the bar stands at the foot");
            Assert.IsTrue(NavBarRule.StickyActionShown(Nav(b => b.sticky_action = CardOptions.NavBarStickyShown)), "Shown under the bar");
            Assert.IsFalse(NavBarRule.StickyActionShown(Nav(b => b.sticky_action = CardOptions.NavBarStickyHidden)), "Hidden");
            Assert.IsTrue(NavBarRule.StickyActionShown(Nav(b => { b.enabled = false; b.sticky_action = CardOptions.NavBarStickyHidden; })), "the bar off: drawn as before");
            Assert.IsTrue(NavBarRule.StickyActionShown(null), "no navigation settings: drawn");
            Assert.AreEqual(CardOptions.NavBarStickyAuto, NavBarRule.StickyAction(new CardNavBarSettings { sticky_action = "sometimes" }), "unknown = Automatic");
            CollectionAssert.AreEqual(new[] { "Automatic", "Shown", "Hidden" }, CardOptions.NavBarStickyActionLabels);
        }

        [Test]
        public void APreV5Config_LoadsItsData_ItsLookKeysIgnored()
        {
            const string json = "{\"enabled\": true, \"position\": \"under_title\", \"show\": \"after_hero\", \"hide_on_scroll\": \"down\", "
                + "\"shape\": \"full_width\", \"corner_radius\": 26.0, \"side_margin\": 12.0, \"height\": 56.0, \"fill\": \"glass\", "
                + "\"fill_opacity\": 0.5, \"border\": true, \"shadow\": true, \"indicator\": \"pill\", \"slide_indicator\": true, "
                + "\"bold_selected\": false, \"enlarge_selected\": true, \"selected_color\": \"group\", \"idle_color\": \"muted\", "
                + "\"labels\": \"selected_only\", \"items\": [{\"key\": \"group_1\", \"shown\": true, \"families\": [\"media\", \"guides\"]}]}";
            var bar = JsonUtility.FromJson<CardNavBarSettings>(json);
            Assert.IsTrue(bar.enabled);
            Assert.AreEqual(CardOptions.NavBarShowAfterHero, NavBarRule.Show(bar));
            Assert.IsTrue(NavBarRule.HidesWhileScrolling(bar));
            Assert.AreEqual(1, bar.items.Count);
            CollectionAssert.AreEqual(new[] { "media", "guides" }, bar.items[0].families);
            string written = JsonUtility.ToJson(bar);
            foreach (string gone in new[] { "corner_radius", "idle_color", "position", "indicator", "labels", "bold_selected" })
                StringAssert.DoesNotContain("\"" + gone + "\"", written, gone);
            Assert.AreEqual(written, JsonUtility.ToJson(JsonUtility.FromJson<CardNavBarSettings>(written)));
        }

        [Test]
        public void TheShippedWall_CarriesV5sDefaults()
        {
            var nav = Shipped().card_settings.navigation;
            Assert.AreEqual(JsonUtility.ToJson(new CardNavBarSettings()), JsonUtility.ToJson(nav.bar), "the wall's bar = the framework's");
        }

        [Test]
        public void OverTheHero_ByItsTopEdge_NeverWithoutAPictureHero()
        {
            Assert.IsTrue(NavBarRule.OverHero(575f, 600f, 24f), "the top edge 25 above the hero's foot");
            Assert.IsFalse(NavBarRule.OverHero(577f, 600f, 24f), "...23 above: no longer on it");
            Assert.IsFalse(NavBarRule.OverHero(0f, float.NaN, 24f), "no picture hero");
            var nav = new CardNavigationSettings();
            Assert.IsTrue(NavBarRule.ClearsHeroFoot(nav), "the default bar floats at the bottom from the start: the words rise over it");
            nav.bar.show = CardOptions.NavBarShowAfterHero;
            Assert.IsFalse(NavBarRule.ClearsHeroFoot(nav));
        }

        [Test]
        public void TheLabels_SayWhatEachGroupShows()
        {
            Assert.IsTrue(NavBarLookRule.ShowsIcon(NavBarLookRule.LabelsIconAndText, true));
            Assert.IsFalse(NavBarLookRule.ShowsIcon(NavBarLookRule.LabelsText, true));
            Assert.IsFalse(NavBarLookRule.ShowsIcon(NavBarLookRule.LabelsIcon, false), "no icon to show");
            Assert.IsTrue(NavBarLookRule.ShowsWords(NavBarLookRule.LabelsIcon, false, false), "a group with no icon always shows its words");
            Assert.IsFalse(NavBarLookRule.ShowsWords(NavBarLookRule.LabelsIcon, true, true));
            Assert.IsTrue(NavBarLookRule.ShowsWords(NavBarLookRule.LabelsSelectedOnly, true, true), "the chosen group's words");
            Assert.IsFalse(NavBarLookRule.ShowsWords(NavBarLookRule.LabelsSelectedOnly, true, false), "...the others' not");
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

        [Test]
        public void IconColour_GroupIconsReadOnTheBar_AndTheChosenDiscsInkReadsOnItsColour_InBothModes()
        {
            Assert.AreEqual("--ts-family-media", NavBarLookRule.IconToken(NavBarLookRule.IconGroup, "--ts-family-media"), "the section's own colour (DC3 b01)");
            Assert.AreEqual("--ts-accent", NavBarLookRule.IconToken(NavBarLookRule.IconGroup, "--ts-accent"), "a group coloured by the accent");
            Assert.AreEqual("--ts-ink-2", NavBarLookRule.IconToken(NavBarLookRule.IconGroup, ""), "a group with no colour: the idle ink");
            Assert.AreEqual("--ts-accent-text", NavBarLookRule.IconToken(NavBarLookRule.IconAccent, "--ts-family-media"));
            Assert.AreEqual("--ts-ink-2", NavBarLookRule.IconToken(NavBarLookRule.IconNeutral, "--ts-family-media"));
            Assert.AreEqual("--ts-family-media-ink", NavBarLookRule.InkOn("--ts-family-media"));
            Assert.AreEqual("--ts-on-accent", NavBarLookRule.InkOn("--ts-accent"));

            var theme = UnityEditor.AssetDatabase.LoadAssetAtPath<ThemeAsset>(FrameworkPaths.ThemeDefaultAsset);
            Assert.IsNotNull(theme, "precondition: the framework theme");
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
                    foreach (string option in new[] { NavBarLookRule.IconGroup, NavBarLookRule.IconAccent, NavBarLookRule.IconNeutral })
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

        [Test]
        public void MainChosen_PlayfulLightNavy_TheOtherLooksTheAccent_ItsInkAndLabelRead_AndThePathInkFollows()
        {
            Assert.AreEqual("--ts-navbar-main-chosen-ink", NavBarLookRule.InkOn(NavBarLookRule.MainChosen));
            Assert.AreEqual(NavBarLookRule.MainChosen, NavBarLookRule.LabelToken(true, false, "--ts-ink-2", NavBarLookRule.MainChosen, null), "the chosen label wears the chosen colour");
            foreach (string style in new[] { "premium", "playful" })
                foreach (string mode in new[] { "light", "dark" })
                {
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
