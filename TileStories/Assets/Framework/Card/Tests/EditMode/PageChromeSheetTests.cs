// The Page Chrome on a real sheet with the shipped cards.
// TearDown closes every sheet, so a gyro panorama gives the device sensor back (static count).
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class PageChromeSheetTests
    {
        private static WallConfigData Shipped() => TestWall.Load();

        private readonly System.Collections.Generic.List<PoiCardSheetView> _sheets = new();

        private PoiCardSheetView Sheet()
        {
            var sheet = new PoiCardSheetView(new VisualElement(), BlockRegistry.Shared, Array.Empty<StyleSheet>());
            _sheets.Add(sheet);
            return sheet;
        }

        [TearDown]
        public void CloseEverySheet()
        {
            foreach (var sheet in _sheets) sheet.Hide();
            _sheets.Clear();
        }

        private static BlockBindContext ShowCard(PoiCardSheetView sheet, WallConfigData wall, string poiId, string language = "en")
        {
            var media = new ResourcesMediaSource(wall.card_settings.media_resources_path);
            var poi = wall.pois.Single(p => p.id == poiId);
            var stack = BlockStackBuilder.Build(poi, wall.card_settings, BlockRegistry.Shared, wall.pois);
            var context = CardContextBuilder.Build(new BlockBindContext { Media = media }, poi, wall, wall.card_settings, language,
                WordKeyChecks.Framework);
            sheet.Show(stack.Entries, context, SheetStopRule.Stop.Full, wall.card_settings.container.half_max_ratio);
            return context;
        }

        private static bool FootIsOnThePage(PoiCardSheetView sheet) => sheet.FullView.Foot.Root.hierarchy.parent == sheet.FullView.Scroll.contentContainer;

        [Test]
        public void TheHeadsButtons_DrawNoWord_TheirTooltipsAreTheirNames()
        {
            var wall = Shipped();
            var sheet = Sheet();
            var context = ShowCard(sheet, wall, "lamp");
            sheet.OpenFullView("block_58");
            var back = sheet.Takeover.Back;
            var close = sheet.Takeover.CloseAll;
            Assert.AreEqual("", back.text, "no word on ‹");
            Assert.AreEqual("", close.text, "no word on ✕");
            Assert.AreEqual(AppWords.Get("path_back"), back.tooltip, "‹: one page back");
            Assert.AreNotEqual("path_back", back.tooltip, "the word exists");
            Assert.AreEqual(context.Strings.Get(CardStrings.Keys.Close), close.tooltip, "✕ off the path: the card's Close");
            var row = sheet.Takeover.Bar.Bar;
            Assert.AreEqual(0, row.IndexOf(close), "✕ in the lead slot");
            Assert.Less(row.IndexOf(close), row.IndexOf(sheet.Takeover.Bar.BackChevron), "✕ at the left, ‹ at the right");
        }

        [Test]
        public void TheFoot_NamesTheNeighbouringPages_OneCardAtEitherEnd_AndEveryTurnMovesIt()
        {
            var wall = Shipped();
            var sheet = Sheet();
            var context = ShowCard(sheet, wall, "lamp");
            var model = sheet.Nav.Model;
            var siblings = FullViewSiblingRule.Siblings(model, BlockRegistry.Shared, "block_58").ToList();
            sheet.OpenFullView("block_58");
            var takeover = sheet.Takeover;
            var foot = sheet.FullView.Foot;
            int at = siblings.IndexOf("block_58");
            Assert.IsTrue(FootIsOnThePage(sheet), "the foot is at the end of the page's scroll");
            Assert.AreSame(sheet.FullView.Scroll.contentContainer[sheet.FullView.Scroll.contentContainer.childCount - 1], foot, "the LAST thing on the page");
            Assert.AreEqual(context.Strings.Get(CardStrings.Keys.PagePrevious), foot.PreviousLabel.text);
            Assert.AreEqual(context.Strings.Get(CardStrings.Keys.PageNext), foot.NextLabel.text);
            Assert.AreEqual(sheet.Nav.RowOf(siblings[at - 1]).Words, foot.PreviousName.text, "Previous names the block before");
            Assert.AreEqual(sheet.Nav.RowOf(siblings[at + 1]).Words, foot.NextName.text, "Next names the block after");
            Assert.IsTrue(foot.Previous.visible && foot.Next.visible);

            takeover.Turn(+1);
            Assert.AreEqual(sheet.Nav.RowOf(siblings[at]).Words, foot.PreviousName.text, "after a turn Previous names the block just left");
            Assert.AreEqual(sheet.Nav.RowOf(siblings[at + 2]).Words, foot.NextName.text, "and Next the one after the new page");
            Assert.IsTrue(FootIsOnThePage(sheet), "still one foot on the new page");

            takeover.ShowPage(0);
            Assert.IsFalse(foot.Previous.visible, "no page before the first: no Previous card");
            Assert.IsTrue(foot.Next.visible, "Next stays");
            takeover.ShowPage(siblings.Count - 1);
            Assert.IsTrue(foot.Previous.visible);
            Assert.IsFalse(foot.Next.visible, "no page after the last: no Next card");
            Assert.AreEqual("", foot.Next.tooltip, "an absent card names nothing");
        }

        [Test]
        public void APageAlone_HasNoFoot_ABackThatClosesLeavesNoFootBehind()
        {
            var wall = ReferenceCard.WithListenApart(Shipped());
            var sheet = Sheet();
            ShowCard(sheet, wall, "lamp");
            var listen = sheet.Nav.Model.Sections.Single(s => s.Key == BuiltInFamilies.Guides);
            sheet.OpenFullView(listen.Targets[0]);
            Assert.AreEqual(1, sheet.Takeover.PageCount, "precondition: Listen is a family of one");
            Assert.IsFalse(FootIsOnThePage(sheet), "nothing to turn to: no foot");
            sheet.OpenFullView("block_58");
            Assert.IsTrue(FootIsOnThePage(sheet));
            Assert.IsTrue(sheet.Sheet.Back(true));
            Assert.IsFalse(FootIsOnThePage(sheet), "closed: the foot left the page");
        }

        [Test]
        public void TheWallsSwitch_HidesTheFoot_TheHeadStaysWhole()
        {
            var wall = Shipped();
            var sheet = Sheet();
            ShowCard(sheet, wall, "lamp");
            sheet.OpenFullView("block_58");
            Assert.IsTrue(FootIsOnThePage(sheet), "precondition: the foot shows");
            sheet.Hide();

            wall.card_settings.components.page_chrome_prev_next = false;
            ShowCard(sheet, wall, "lamp");
            sheet.OpenFullView("block_58");
            Assert.IsFalse(FootIsOnThePage(sheet), "Previous / Next off: no foot");
            Assert.AreNotEqual("", sheet.Takeover.TitleText, "the head is always whole (NB-81)");
            Assert.IsTrue(sheet.FullView.TurnsBetweenBlocks, "the sibling swipe and the chips are unchanged");
            Assert.AreEqual(sheet.FullView.Scroll.contentContainer.childCount, 1, "just the page");
        }

        [Test]
        public void TheStorysPage_IsNotNamedAgain_ANeighbourWithoutATitleIsNamed()
        {
            var wall = Shipped();
            var painting = wall.pois.Single(p => p.id == PaintingStory.PaintingId);
            string storyKey = painting.card.blocks.Single(b => b.kind == "story").key;
            var sheet = Sheet();
            ShowCard(sheet, wall, PaintingStory.PaintingId);
            var siblings = FullViewSiblingRule.Siblings(sheet.Nav.Model, BlockRegistry.Shared, storyKey).ToList();
            Assert.GreaterOrEqual(siblings.Count, 2, "precondition: the story has neighbours to turn to");
            sheet.OpenFullView(storyKey);
            var bar = sheet.Takeover.Bar;
            Assert.AreEqual("", sheet.Takeover.TitleText, "the story: no title in the head");
            Assert.AreEqual(DisplayStyle.None, bar.Title.style.display.value, "and not drawn");

            int at = siblings.IndexOf(storyKey);
            sheet.Takeover.ShowPage(at == 0 ? 1 : at - 1);
            string neighbour = sheet.FullView.BlockKey;
            Assert.AreNotEqual(storyKey, neighbour);
            Assert.AreEqual(sheet.Takeover.NameOf(sheet.Takeover.PageIndex), sheet.Takeover.TitleText, "a neighbour with no title of its own is named");
        }

        [Test]
        public void ABlocksOwnOverride_ReplacesTheWallsChoiceForThatBlocksPageOnly()
        {
            var wall = Shipped();
            var painting = wall.pois.Single(p => p.id == PaintingStory.PaintingId);
            var story = painting.card.blocks.Single(b => b.kind == "story");
            string storyKey = story.key;
            var row = new BlockItemData();
            row.fields.Add(new BlockItemFieldValue { key = BlockSurfaces.ComponentKey, value = ElementOptions.ComponentPageChrome });
            row.fields.Add(new BlockItemFieldValue { key = BlockSurfaces.OverrideKey, flag = true });
            row.fields.Add(new BlockItemFieldValue { key = BlockSurfaces.PrevNextKey, value = ElementOptions.ChromeHidden });
            var overrides = story.fields.Find(f => f.key == BlockSurfaces.ComponentOverridesField);
            if (overrides == null)
            {
                overrides = new BlockFieldValue { key = BlockSurfaces.ComponentOverridesField };
                story.fields.Add(overrides);
            }
            overrides.items.Add(row);

            var sheet = Sheet();
            ShowCard(sheet, wall, PaintingStory.PaintingId);
            var siblings = FullViewSiblingRule.Siblings(sheet.Nav.Model, BlockRegistry.Shared, storyKey).ToList();
            Assert.GreaterOrEqual(siblings.Count, 2, "precondition: the story has neighbours to turn to");
            sheet.OpenFullView(storyKey);
            Assert.AreEqual(storyKey, sheet.FullView.BlockKey, "precondition: the story's page is open");
            Assert.IsFalse(FootIsOnThePage(sheet), "the story's override hides its Previous / Next row");

            int at = siblings.IndexOf(storyKey);
            sheet.Takeover.ShowPage(at == 0 ? 1 : at - 1);
            Assert.AreNotEqual(storyKey, sheet.FullView.BlockKey);
            Assert.IsTrue(FootIsOnThePage(sheet), "another block follows the wall: the foot is back");

            row.fields.Find(f => f.key == BlockSurfaces.OverrideKey).flag = false;
            sheet.Hide();
            ShowCard(sheet, wall, PaintingStory.PaintingId);
            sheet.OpenFullView(storyKey);
            Assert.IsTrue(FootIsOnThePage(sheet), "Override off: the wall's foot");
            Assert.AreEqual(ElementOptions.ChromeHidden, row.fields.Find(f => f.key == BlockSurfaces.PrevNextKey).value, "its value is kept");
        }
    }
}
