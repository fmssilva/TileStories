using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The Page Chrome's pure rule (_3.3 R17.5): whether a block page shows its Previous / Next row (the wall's default, the block's own
    // override). The head is always whole (NB-81): no switch.
    [Category("Card")]
    public class PageChromeRuleTests
    {
        [Test]
        public void AWallWithNoSettings_ShowsTheRow_AndTheFrameworkDefaultIsOn()
        {
            Assert.IsTrue(PageChromeRule.Wall(null).PrevNext);
            Assert.IsTrue(new CardComponentSettings().page_chrome_prev_next, "the schema default: on");
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TheWallsDefault_IsWhatABlockWithNoOverrideShows(bool prevNext)
        {
            var wall = new CardComponentSettings { page_chrome_prev_next = prevNext };
            Assert.AreEqual(prevNext, PageChromeRule.Of(wall, new BlockInstanceData { key = "block_1", kind = "story" }).PrevNext);
        }

        [Test]
        public void ABlocksOverrideThatIsOn_ReplacesTheWallsValue_AndOneThatIsOffIsIgnoredWithItsValueKept()
        {
            var wall = new CardComponentSettings { page_chrome_prev_next = true };
            var block = new BlockInstanceData { key = "block_1", kind = "story" };
            var row = new BlockItemData();
            row.fields.Add(new BlockItemFieldValue { key = BlockSurfaces.ComponentKey, value = ElementOptions.ComponentPageChrome });
            row.fields.Add(new BlockItemFieldValue { key = BlockSurfaces.OverrideKey, flag = false });
            row.fields.Add(new BlockItemFieldValue { key = BlockSurfaces.PrevNextKey, value = ElementOptions.ChromeHidden });
            block.fields.Add(new BlockFieldValue { key = BlockSurfaces.ComponentOverridesField });
            block.fields[0].items.Add(row);

            Assert.IsTrue(PageChromeRule.Of(wall, block).PrevNext, "Override off: the wall's, the block's value kept");
            row.fields[1].flag = true;
            Assert.IsFalse(PageChromeRule.Of(wall, block).PrevNext, "Override on: the block's own Previous / Next");

            // - an override row that stores no value reads its default (shown), never the wall's
            row.fields.RemoveAt(2);
            wall.page_chrome_prev_next = false;
            Assert.IsTrue(PageChromeRule.Of(wall, block).PrevNext, "a part the override row does not store reads Shown");
        }

        [Test]
        public void AnOverrideForAnotherComponent_DoesNotChangeThePageChrome()
        {
            var wall = new CardComponentSettings { page_chrome_prev_next = false };
            var block = new BlockInstanceData { key = "block_1", kind = "story" };
            var row = new BlockItemData();
            row.fields.Add(new BlockItemFieldValue { key = BlockSurfaces.ComponentKey, value = ElementOptions.ComponentOpenRow });
            row.fields.Add(new BlockItemFieldValue { key = BlockSurfaces.OverrideKey, flag = true });
            block.fields.Add(new BlockFieldValue { key = BlockSurfaces.ComponentOverridesField });
            block.fields[0].items.Add(row);
            Assert.IsFalse(PageChromeRule.Of(wall, block).PrevNext);
        }

        [Test]
        public void AConfigWrittenBeforeThePageChrome_ReadsTheRowOn_AndAnOldBreadcrumbValueIsIgnored()
        {
            // - a card_settings.components block that holds only the Open Row's emphasis (and the retired breadcrumb switch): JsonUtility
            //   keeps the schema default for the rest and drops the unknown field
            var settings = JsonUtility.FromJson<CardSettings>("{\"components\":{\"open_row_emphasis\":\"shine\",\"page_chrome_breadcrumb\":false}}");
            Assert.AreEqual("shine", settings.components.open_row_emphasis);
            Assert.IsTrue(settings.components.page_chrome_prev_next);
            StringAssert.DoesNotContain("breadcrumb", JsonUtility.ToJson(settings.components), "the retired switch is not written back");
        }

        [Test]
        public void ThePageChromeComponent_IsOfferedToABlockAndItsOneFieldExistsOnlyUnderIt()
        {
            CollectionAssert.Contains(ElementOptions.Components, ElementOptions.ComponentPageChrome);
            Assert.AreEqual(ElementOptions.Components.Length, ElementOptions.ComponentLabels.Length);
            int shownWhenPageChrome = 0;
            foreach (var f in BlockSurfaces.ComponentOverridesDefinition.ItemFields)
            {
                Assert.AreNotEqual("breadcrumb", f.Key, "NB-81: the head is always whole, no Breadcrumb field");
                if (f.Key == BlockSurfaces.PrevNextKey)
                {
                    Assert.IsNotNull(f.ShownWhen, f.Key);
                    shownWhenPageChrome++;
                }
            }
            Assert.AreEqual(1, shownWhenPageChrome);
        }
    }
}
