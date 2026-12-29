using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The POI Detail Card config survives Save All to JSON -> load
    // through JsonUtility, the one (_3.1 section 5) serializer of the POI Editor, its undo history and WallConfigLoader. The whole card tree is walked by
    // reflection -- every leaf set to a non-default, every list given one filled element -- so a field added later
    [Category("Card")]
    public class CardConfigRoundTripTests
    {
        private static readonly Type[] CardTypes =
        {
            typeof(CardSettings), typeof(CardContainerSettings), typeof(CardNavigationSettings), typeof(CardFamilySetting),
            typeof(BlockKindSetting), typeof(POICardData),
            typeof(BlockInstanceData), typeof(BlockFieldValue), typeof(BlockItemData), typeof(BlockItemFieldValue),
            typeof(ScopeCell), typeof(WordEntry), typeof(GlossaryEntry), typeof(BlockFieldDefault),
        };

        private static void Fill(object target, HashSet<Type> reached, int seed)
        {
            reached.Add(target.GetType());
            foreach (var f in target.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                var t = f.FieldType;
                if (t == typeof(bool)) f.SetValue(target, !(bool)f.GetValue(target));
                else if (t == typeof(int)) f.SetValue(target, (int)f.GetValue(target) + 7 + seed);
                else if (t == typeof(float)) f.SetValue(target, (float)f.GetValue(target) + 0.125f + seed);
                else if (t == typeof(string)) f.SetValue(target, f.Name + "_" + seed);
                else if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
                {
                    var list = (IList)Activator.CreateInstance(t);
                    var element = t.GetGenericArguments()[0];
                    if (element == typeof(string)) list.Add("s_" + seed);
                    else { var item = Activator.CreateInstance(element); Fill(item, reached, seed + 1); list.Add(item); }
                    f.SetValue(target, list);
                }
                else if (t.IsClass)
                {
                    var child = Activator.CreateInstance(t);
                    Fill(child, reached, seed + 1);
                    f.SetValue(target, child);
                }
                else throw new AssertionException("no round-trip value for " + target.GetType().Name + "." + f.Name);
            }
        }

        [Category("Core")]
        [Test]
        public void EveryCardField_WalkedByReflection_SurvivesAJsonRoundTrip()
        {
            var reached = new HashSet<Type>();
            var config = new WallConfigData { wall_id = "rt" };
            Fill(config.card_settings, reached, 0);
            var poi = new POIData { id = "p", name = PlaceText.Words("P") };
            Fill(poi.card, reached, 0);
            config.pois.Add(poi);

            CollectionAssert.IsSubsetOf(CardTypes, reached, "the walk reached every card type (not vacuous)");
            string written = JsonUtility.ToJson(config, true);
            Assert.AreNotEqual(JsonUtility.ToJson(new CardSettings()), JsonUtility.ToJson(config.card_settings), "precondition: values differ from the defaults");

            var loaded = JsonUtility.FromJson<WallConfigData>(written);
            Assert.AreEqual(JsonUtility.ToJson(config.card_settings), JsonUtility.ToJson(loaded.card_settings), "card_settings survives");
            Assert.AreEqual(JsonUtility.ToJson(poi.card), JsonUtility.ToJson(loaded.pois[0].card), "POIData.card survives");

            var deep = loaded.pois[0].card.blocks[0].fields[0].items[0].fields[0].text[0];
            Assert.AreEqual("key_5", deep.key);
            Assert.AreEqual("value_5", deep.value);
        }

        [Test]
        public void AConfigWrittenBeforeTheCard_LoadsWithTheDefaults_AndEveryPoiGetsAnEmptyCard()
        {
            var loaded = JsonUtility.FromJson<WallConfigData>("{\"wall_id\":\"old\",\"pois\":[{\"id\":\"a\",\"name\":\"A\"}]}");
            var s = loaded.card_settings;
            Assert.IsNotNull(s);
            Assert.IsTrue(s.enabled, "the card is on by default");
            CollectionAssert.AreEqual(new[] { "en", "pt" }, WallLanguageRule.Codes(loaded.langs), "English first (the fallback), then Portuguese");
            Assert.AreEqual("", s.media_resources_path);
            Assert.AreEqual(CardOptions.StopPeek, s.container.open_stop, "opens at peek, never auto-expanded");
            Assert.AreEqual(0.40f, s.container.half_max_ratio, 1e-6);
            Assert.AreEqual(CardOptions.FullHeightTop, s.container.full_height);
            Assert.IsTrue(s.container.dismiss_on_tap_outside);
            CollectionAssert.IsEmpty(s.kinds, "no Block Library rows = every kind enabled with its default variant");
            Assert.AreEqual(CardOptions.GroupByFamily, s.navigation.group_by, "sections are families unless the wall says format");
            Assert.AreEqual(8, s.navigation.min_blocks, "a card shows navigation from 8 targets");
            Assert.AreEqual(5, s.navigation.max_slots, "a bar holds 5 slots before More");
            Assert.AreEqual(CardOptions.NavNone, s.navigation.bottom, "no bottom bar unless the wall picks one");
            Assert.AreEqual(CardOptions.NavNone, s.navigation.menu, "no menu button unless the wall picks one");
            Assert.AreEqual(CardOptions.PlacedModelChip, s.navigation.placed_model_control, "a placed model says so above the card");
            Assert.IsTrue(s.navigation.follow_scroll, "the marked section follows the scroll");
            Assert.AreEqual(CardOptions.JumpRaisesFull, s.navigation.jump_raises_to, "a jump first raises the card to Full");
            Assert.AreEqual(CardOptions.JumpMotionSmooth, s.navigation.jump_motion, "a jump glides");
            Assert.AreEqual(CardOptions.BackButtonStepDown, s.navigation.back_button, "Back steps the card down");
            Assert.AreEqual(CardOptions.ShowNavHalfAndFull, s.navigation.show_at, "the strip may show at Half and Full");
            Assert.AreEqual(CardOptions.HideOnScrollDown, s.navigation.hide_on_scroll, "the bottom area hides while the reader moves down");
            Assert.AreEqual(CardOptions.LabelsIconAndText, s.navigation.labels, "icon tabs show icon and words");
            Assert.IsFalse(s.navigation.show_counts, "no block counts");
            Assert.IsNotNull(loaded.pois[0].card);
            CollectionAssert.IsEmpty(loaded.pois[0].card.blocks, "no blocks = the header-only card");
        }

        [Test]
        public void AnExplicitNullCard_IsRepairedOnLoad()
        {
            var loaded = JsonUtility.FromJson<POIData>("{\"id\":\"a\",\"card\":{\"blocks\":null}}");
            Assert.IsNotNull(loaded.card.blocks, "OnAfterDeserialize guards the list like the keyword lists");
        }

        [Test]
        public void TheShippedWall_LoadsWithItsCard_AndKeepsEveryPoiIdentityTheSearchTestsRelyOn()
        {
            var config = TestWall.Load();
            Assert.IsNotNull(config.card_settings);
            Assert.IsTrue(config.pois.All(p => p.card != null && p.card.blocks != null), "every POI has a card object");
            var lamp = config.pois.Single(p => p.id == "lamp");
            var military = config.pois.Single(p => p.id == "lamp_military");
            Assert.IsNotEmpty(lamp.name, "the wall's own name is the identity the scene tests read back from the config");
            Assert.IsNotEmpty(military.name);
            Assert.AreEqual("military", military.category);
        }

        [Test]
        public void AnOldConfigNamingRetiredElements_LoadsCleanly_OnTheNavigationBarDefault()
        {
            var shipped = TestWall.Load();
            var nav = shipped.card_settings.navigation;
            nav.top = "text_tabs";
            nav.bottom = "dock";
            nav.menu = "grid_overlay";
            nav.layout = "bento";
            nav.bar = new CardNavBarSettings();
            nav.families = new List<CardFamilySetting> { new() { family = "about", order = 10, at_end = false } };
            int lampBlocks = shipped.pois.Single(p => p.id == "lamp").card.blocks.Count;
            shipped.pois.Single(p => p.id == "lamp").card.blocks.Add(new BlockInstanceData { key = "block_900", kind = "nav_rails", variant = "rails" });
            string json = JsonUtility.ToJson(shipped, true);
            const string navigationOpens = "\"navigation\": {";
            Assert.AreEqual(1, json.Split(new[] { navigationOpens }, StringSplitOptions.None).Length - 1, "precondition: one navigation object to write the old keys into");
            json = json.Replace(navigationOpens, navigationOpens + "\"floating\": \"fab_dial\", \"edge\": \"edge_scrubber\", \"auto_nav_block\": \"nav_icon_grid\", "
                + "\"groups\": [{\"key\": \"group_1\", \"label\": [{\"lang\": \"en\", \"value\": \"Discover\"}]}], ");
            const string aboutRow = "\"family\": \"about\",";
            Assert.AreEqual(1, json.Split(new[] { aboutRow }, StringSplitOptions.None).Length - 1, "precondition: one About row to give a group");
            json = json.Replace(aboutRow, aboutRow + " \"group\": \"group_1\",");
            StringAssert.Contains("\"edge_scrubber\"", json, "precondition: the old file names the retired elements");

            WallConfigData old = null;
            Assert.DoesNotThrow(() => old = JsonUtility.FromJson<WallConfigData>(json), "the old file loads");
            var loaded = old.card_settings.navigation;
            Assert.IsTrue(NavBarRule.Enabled(loaded), "the card's way round is the Navigation Bar");
            Assert.IsTrue(NavBarRule.AtBottom(loaded.bar), "at its default place");
            Assert.AreEqual(CardOptions.LayoutScroll, CardLayoutRule.Layout(loaded), "Bento reads as the default layout, Scroll");
            Assert.AreEqual("about", loaded.families.Single().family, "the Families row keeps what still exists (its group is dropped)");

            var lamp = old.pois.Single(p => p.id == "lamp");
            var stack = BlockStackBuilder.Build(lamp, old.card_settings, BlockRegistry.Shared, old.pois);
            var skipped = stack.Skipped.Single(s => s.Instance.key == "block_900");
            Assert.AreEqual(BlockStackBuilder.SkipReason.UnknownKind, skipped.Reason, "a Rails block is a kind the card no longer has: left out, never drawn");
            var model = CardNavModel.Build(stack.Entries, BlockRegistry.Shared, old.card_settings);
            Assert.IsTrue(model.ShowsNavigation, "precondition: The Lamp shows navigation");
            NavElementDefinition OfSlot(string slot, string key) =>
                NavElementRegistry.Shared.TryGet(key, out var d) && d.Slot == slot ? d : null;
            Assert.IsNull(NavSlotRule.TopElement(loaded, model, key => OfSlot(NavSlotKeys.Top, key)), "even with the bar off, Text Tabs draws nothing");
            Assert.IsNull(NavSlotRule.BottomElement(loaded, model, key => OfSlot(NavSlotKeys.Bottom, key)), "nor the Dock");
            Assert.IsNull(NavSlotRule.MenuElement(loaded, model, key => OfSlot(NavSlotKeys.Menu, key)), "nor Big Tiles");
            Assert.AreEqual(lampBlocks, stack.Entries.Count + stack.Skipped.Count - 1, "every other block of The Lamp is read as before");

            string saved = JsonUtility.ToJson(old, true);
            foreach (string key in new[] { "\"floating\":", "\"edge\":", "\"auto_nav_block\":", "\"groups\":", "\"group\":" })
                StringAssert.DoesNotContain(key, saved, key + " is not written again");
        }

        [Test]
        public void AnOldPlaceWithAuthorMediaBlocks_ReadsWithThemSkipped_AndSavesWithoutThem()
        {
            CollectionAssert.Contains(RetiredMediaBlocks.Kinds, "audio_guide", "the audio guide block is one of them (R3)");
            string dir = Path.Combine(Path.GetFullPath("Temp"), "__RetiredMedia_" + Guid.NewGuid().ToString("N"));
            try
            {
                foreach (string path in Directory.GetFiles(TestPaths.WallData, "*.json", SearchOption.AllDirectories))
                {
                    string target = Path.Combine(dir, path.Substring(TestPaths.WallData.Length + 1));
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    File.Copy(path, target);
                }
                var load = WallDataStore.LoadAuthoring(dir, null);
                var place = load.Config.pois.Single(p => p.id == "lamp");
                int kept = place.card.blocks.Count;
                foreach (string kind in RetiredMediaBlocks.Kinds)
                    place.card.blocks.Add(new BlockInstanceData { key = "block_9" + Array.IndexOf(RetiredMediaBlocks.Kinds, kind), kind = kind });
                var built = BlockStackBuilder.Build(place, load.Config.card_settings, BlockRegistry.Shared);
                Assert.AreEqual(RetiredMediaBlocks.Kinds.Length, built.Skipped.Count(s => s.Reason == BlockStackBuilder.SkipReason.Retired), "every old media block is skipped on read");
                Assert.IsFalse(built.Entries.Any(e => RetiredMediaBlocks.IsRetired(e.Instance.kind)), "none reaches the card");

                WallDataStore.Save(dir, load.Documents, load.SavedTexts, out _);
                string saved = File.ReadAllText(Path.Combine(dir, "places", "lamp.json"));
                foreach (string kind in RetiredMediaBlocks.Kinds)
                    StringAssert.DoesNotContain("\"kind\": \"" + kind + "\"", saved, kind + " is dropped on save");
                Assert.AreEqual(kept, WallDataStore.LoadAuthoring(dir, null).Config.pois.Single(p => p.id == "lamp").card.blocks.Count, "the other blocks stay");
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void AnOldConfigWithKeepAudioOnClose_Loads_AndSavesWithoutIt()
        {
            string json = JsonUtility.ToJson(TestWall.Load(), true);
            const string container = "\"container\": {";
            Assert.AreEqual(1, json.Split(new[] { container }, StringSplitOptions.None).Length - 1, "precondition: one container object");
            json = json.Replace(container, container + "\"keep_audio_on_close\": false, ");
            WallConfigData old = null;
            Assert.DoesNotThrow(() => old = JsonUtility.FromJson<WallConfigData>(json), "the old file loads");
            Assert.IsTrue(old.card_settings.container.dismiss_on_tap_outside, "the rest of the container is read as before");
            StringAssert.DoesNotContain("keep_audio_on_close", JsonUtility.ToJson(old, true), "the setting is not written again");
        }
    }
}
