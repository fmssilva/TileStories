// card 2 -> 3 (CardBarLooksDropped, U-KIT-ONE-LOOK): the card's bar wears the kit's look, so its nine stored look keys go; what the bar
// shows, when, and its actions and groups stay, in their place; the record reads the migrated file.
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("PoiEditor")]
    public class CardDataMigrationTests
    {
        private const string V2 = "{\"format\":\"card\",\"version\":2,\"container\":{\"open_stop\":\"half\"},\"navigation\":{\"min_blocks\":6,\"bar\":{"
            + "\"enabled\":true,\"position\":\"top\",\"shape\":\"full_width\",\"fill\":\"glass\",\"indicator\":\"pill\",\"chosen_icon\":\"plain\","
            + "\"labels\":\"selected_only\",\"icon_color\":\"neutral\",\"selected_color\":\"ink\",\"bold_selected\":false,\"show\":\"after_hero\","
            + "\"hide_on_scroll\":\"down\",\"sticky_action\":\"shown\",\"items\":[{\"key\":\"about\",\"color\":\"--ts-family-about\"}],"
            + "\"actions\":[{\"action\":\"menu\"}]}}}";

        [Test]
        public void TheBarsLookKeys_Go_ItsDataStays_InItsPlace()
        {
            var v3 = WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(V2), "card", 2, 3);
            var bar = (JsonObject)((JsonObject)v3.Get("navigation")).Get("bar");
            foreach (string key in CardBarLooksDropped.Dropped) Assert.IsFalse(bar.Has(key), key + ": a look key, the kit's now");
            CollectionAssert.AreEqual(new[] { "enabled", "show", "hide_on_scroll", "sticky_action", "items", "actions" }, bar.Keys.ToList(), "the data, in its order");
            Assert.AreEqual(6, (int)((JsonNumber)((JsonObject)v3.Get("navigation")).Get("min_blocks")).Value, "the rest of the file kept");
            Assert.AreEqual(3, (int)((JsonNumber)v3.Get("version")).Value);

            var settings = UnityEngine.JsonUtility.FromJson<CardSettings>(v3.ToCompact());
            Assert.AreEqual(CardOptions.NavBarShowAfterHero, settings.navigation.bar.show);
            Assert.AreEqual(CardOptions.NavBarStickyShown, settings.navigation.bar.sticky_action);
            Assert.AreEqual("--ts-family-about", settings.navigation.bar.items[0].color, "a group's colour is data: it stays");
        }

        [Test]
        public void AFileWithNoBar_IsKeptAsItIs_AndTheCardIsAtThree()
        {
            const string bare = "{\"format\":\"card\",\"version\":2,\"navigation\":{\"min_blocks\":6}}";
            Assert.AreEqual(JsonTree.Canonical(JsonTree.Parse(bare.Replace("\"version\":2", "\"version\":3"))),
                JsonTree.Canonical(WallDataMigrator.Migrate((JsonObject)JsonTree.Parse(bare), "card", 2, 3)));
            Assert.AreEqual((MigrationStep)CardBarLooksDropped.Apply, WallDataMigrator.Steps[("card", 2)]);
            Assert.AreEqual(3, WallRegistrations.VersionOf("card"));
        }

        [Test]
        public void TheFreshBar_WritesNoLookKey()
        {
            string fresh = UnityEngine.JsonUtility.ToJson(new CardNavBarSettings());
            foreach (string key in CardBarLooksDropped.Dropped) StringAssert.DoesNotContain("\"" + key + "\"", fresh, key);
        }
    }
}
