using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Media;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Display Expandable (_3.2 step 12, section 6.2) on a REAL BlockStackView with The Lamp's real card, the shipped words and the wall's real
    // media folder (ResourcesMediaSource: every picture, clip and caption file a view loads is counted). The point of the step, proved by
    // COUNTING: a card of expandable rows binds no view and holds no file until a row is opened; opening binds the kind's real view through
    [Category("Card")]
    public class ExpandableBlocksTests
    {
        private const string Lamp = "lamp";
        private const string LampMilitary = "lamp_military";

        private static WallConfigData Shipped()
        {
            var wall = TestWall.Load();
            wall.card_settings.navigation.bar.sticky_action = CardOptions.NavBarStickyShown;
            return wall;
        }

        private static WallConfigData AllAs(string display)
        {
            var wall = Shipped();
            foreach (var poi in wall.pois)
                if (poi.card?.blocks != null)
                    foreach (var block in poi.card.blocks) block.display = display;
            return wall;
        }

        private static List<BlockStackBuilder.Entry> Entries(WallConfigData wall, string poiId) =>
            BlockStackBuilder.Build(wall.pois.Single(p => p.id == poiId), wall.card_settings, BlockRegistry.Shared, wall.pois).Entries;

        private static BlockBindContext Context(WallConfigData wall, string poiId, IMediaSource media, string language = "en", ICardVideo video = null)
        {
            var poi = wall.pois.Single(p => p.id == poiId);
            return CardContextBuilder.Build(new BlockBindContext { Media = media, Video = video }, poi, wall, wall.card_settings, language,
                WordKeyChecks.Framework);
        }

        private static BlockStackView Stack() => new(new VisualElement(), new VisualElement(), BlockRegistry.Shared);

        [OneTimeSetUp]
        public void Preconditions()
        {
            Assert.IsTrue(BlockRegistry.Shared.TryGet("size_comparison", out _), "precondition: the LivingRoom app's kind is registered in Edit Mode");
            Assert.IsTrue(WordKeyChecks.Framework.Has(CardStrings.Keys.Close), "precondition: the framework's words");
        }

        [Test]
        public void EveryRegisteredKindButTheHeader_ListsExpandable_AfterItsDefaultDisplay()
        {
            Assert.Greater(BlockRegistry.Shared.All.Count, 30, "precondition: the whole catalogue, the app's kind included");
            foreach (var kind in BlockRegistry.Shared.All)
            {
                if (kind.Key == BuiltInBlocks.HeaderKind)
                {
                    CollectionAssert.AreEqual(new[] { CardOptions.DisplayInline }, kind.DisplayModes, "the pinned title is never a row");
                    continue;
                }
                CollectionAssert.Contains(kind.DisplayModes, CardOptions.DisplayExpandable, kind.Key);
                Assert.AreEqual(CardOptions.DisplayInline, kind.DisplayModes[0], kind.Key + ": inline stays the default (an unset display)");
            }
        }

        [Test]
        public void ShowsCompact_OnlyForAnExpandableBlockInTheScroll_NeverAFooterLook()
        {
            var entries = Entries(AllAs(CardOptions.DisplayExpandable), Lamp);
            BlockStackBuilder.Entry Of(string key) => entries.Single(e => e.Instance.key == key);
            Assert.IsTrue(BlockDisplayRule.ShowsCompact(Of("block_2")), "a rich text in the scroll");
            Assert.IsTrue(BlockDisplayRule.ShowsCompact(Of("block_55")), "the audio player in the scroll");
            Assert.IsFalse(BlockDisplayRule.ShowsCompact(Of("block_19")), "the sticky call to action is the footer: drawn whole");
            Assert.IsFalse(BlockDisplayRule.ShowsCompact(Of("block_1")), "the header has no Expandable: it resolves to inline");

            var shipped = Entries(Shipped(), Lamp);
            Assert.IsFalse(shipped.Any(BlockDisplayRule.ShowsCompact), "the shipped wall authors no expandable block: the card is unchanged");
            var typo = new BlockStackBuilder.Entry(new BlockInstanceData { key = "x", kind = BuiltInBlocks.RichTextKind, display = "expandible" },
                BuiltInBlocks.RichText, BuiltInBlocks.RichText.DefaultVariant, false);
            Assert.IsFalse(BlockDisplayRule.ShowsCompact(typo), "a display the kind does not offer reads as its first (inline)");
        }

        [Test]
        public void TheLamp_AllExpandable_BindsNoViewAndHoldsNoFile_InItsRows_UntilOneIsOpened()
        {
            var inline = Shipped();
            var expandable = AllAs(CardOptions.DisplayExpandable);
            string folder = inline.card_settings.media_resources_path;

            var wholeSource = new ResourcesMediaSource(folder);
            var whole = Stack();
            whole.Bind(Entries(inline, Lamp), Context(inline, Lamp, wholeSource));
            Assert.AreEqual(47, whole.BoundViews.Count, "precondition: drawn whole, the 47 stack views are bound");
            Assert.AreEqual(1, whole.HeroActionViews.Count, "precondition: and the hero's one");
            int wholeFiles = wholeSource.LoadedCount;
            Assert.GreaterOrEqual(wholeFiles, 5, "precondition: The Lamp drawn whole holds many files (" + wholeFiles + ")");
            whole.UnbindAll();

            var source = new ResourcesMediaSource(folder);
            var stack = Stack();
            var entries = Entries(expandable, Lamp);
            stack.Bind(entries, Context(expandable, Lamp, source));
            var rows = entries.Where(e => stack.CompactRowOf(e.Instance.key) != null).Select(e => e.Instance.key).ToList();
            Assert.AreEqual(45, rows.Count, "every scrolling block of The Lamp is a row: 47 less the header and the footer CTA");
            CollectionAssert.AreEqual(new[] { BuiltInBlocks.HeaderKind, BuiltInBlocks.ActionsKind },
                stack.BoundViews.Select(v => entries.First(e => stack.ViewOfBlock(e.Instance.key) == v).Definition.Key),
                "the only stack views bound: the header and the sticky footer");
            CollectionAssert.AreEqual(new[] { typeof(ActionsBlockView) }, stack.HeroActionViews.Select(v => v.GetType()),
                "and the hero's: the sticky action");
            foreach (string key in rows)
            {
                Assert.IsNull(stack.ViewOfBlock(key), key + ": a closed row binds no view");
                Assert.AreEqual(0, stack.HeldMediaOf(key), key + ": and holds no file");
            }
            Assert.AreEqual(stack.HeldMedia, source.LoadedCount, "every file the card holds is held by the whole blocks and the hero's actions");
            Assert.Less(source.LoadedCount, wholeFiles, "the rows load nothing of what the whole card loads (" + source.LoadedCount + " of " + wholeFiles + ")");
            Assert.AreEqual(47, stack.BoundKinds.Count, "every block of the stack is still on the card, in its order");

            int before = source.LoadedCount;
            Assert.AreEqual(3, stack.CreatedViewCount, "only the whole blocks built a view: header, footer and the hero's action");
            Assert.IsTrue(stack.Expand("block_40"));
            int created = stack.CreatedViewCount;
            Assert.AreEqual(4, created, "opening built the map's view, the first time only");
            var gallery = stack.ViewOfBlock("block_40");
            Assert.IsInstanceOf<TodayMapBlockView>(gallery, "the kind's own view, bound under its row");
            Assert.IsTrue(stack.IsExpanded("block_40"));
            Assert.IsTrue(stack.CompactRowOf("block_40").IsExpanded, "the row shows it open");
            Assert.AreSame(stack.SlotOfBlock("block_40"), gallery.Root.parent, "in the row's own slot");
            Assert.Greater(stack.HeldMediaOf("block_40"), 0, "its picture loaded through its own scope");
            Assert.LessOrEqual(source.LoadedCount, before + stack.HeldMediaOf("block_40"), "the map loads at most its own file (one the card already holds is shared)");
            Assert.IsFalse(stack.Expand("block_40"), "already open: nothing more");

            Assert.IsTrue(stack.Collapse("block_40"));
            Assert.IsNull(stack.ViewOfBlock("block_40"));
            Assert.AreEqual(0, stack.HeldMediaOf("block_40"));
            Assert.AreEqual(before, source.LoadedCount, "closing gave every file back");
            Assert.IsNull(gallery.Root.parent, "the view left the card");
            Assert.IsFalse(stack.Collapse("block_40"), "already closed: nothing");

            stack.Expand("block_40");
            Assert.AreSame(gallery, stack.ViewOfBlock("block_40"), "opened again: the pooled view, never a new one");
            Assert.AreEqual(created, stack.CreatedViewCount, "no view built for a second opening");
            stack.UnbindAll();
            Assert.AreEqual(0, source.LoadedCount, "closing the card holds nothing");
        }

        [Test]
        public void OpeningAndClosing_RedrawTheRow_AndRaiseExpandedChanged()
        {
            var wall = AllAs(CardOptions.DisplayExpandable);
            var stack = Stack();
            stack.Bind(Entries(wall, Lamp), Context(wall, Lamp, new ResourcesMediaSource(wall.card_settings.media_resources_path)));
            var changed = new List<string>();
            stack.ExpandedChanged += changed.Add;
            var row = stack.CompactRowOf("block_2");
            Assert.AreEqual("The story", row.Words.text);
            Assert.AreEqual(DisplayStyle.None, row.FullView.style.display.value, "closed: no full-view button");
            StringAssert.StartsWith("Open - ", row.Toggle.tooltip, "its name says what a tap does");

            stack.Expand("block_2");
            Assert.IsTrue(stack.IsExpanded("block_2"));
            Assert.IsInstanceOf<RichTextBlockView>(stack.ViewOfBlock("block_2"));
            Assert.AreEqual(DisplayStyle.Flex, row.FullView.style.display.value, "open: the full-view button joins it");
            StringAssert.StartsWith("Close - ", row.Toggle.tooltip);
            stack.Collapse("block_2");
            Assert.IsFalse(stack.IsExpanded("block_2"));
            Assert.IsNull(stack.ViewOfBlock("block_2"));
            CollectionAssert.AreEqual(new[] { "block_2", "block_2" }, changed);
        }

        [Test]
        public void ARowLeftOpen_StaysOpenOverARebindOfTheSamePoint_AndAnotherPointStartsClosed()
        {
            var wall = AllAs(CardOptions.DisplayExpandable);
            var media = new ResourcesMediaSource(wall.card_settings.media_resources_path);
            var stack = Stack();
            stack.Bind(Entries(wall, Lamp), Context(wall, Lamp, media));
            stack.Expand("block_2");
            stack.Expand("block_40");

            stack.Bind(Entries(wall, Lamp), Context(wall, Lamp, media, "pt"));
            Assert.IsTrue(stack.IsExpanded("block_2") && stack.IsExpanded("block_40"), "both rows open again after the rebind");
            Assert.AreEqual("A história", stack.CompactRowOf("block_2").Words.text, "in Portuguese");
            Assert.Greater(stack.HeldMediaOf("block_40"), 0, "the gallery's view is bound again with its files");

            stack.Bind(Entries(wall, LampMilitary), Context(wall, LampMilitary, media));
            stack.Bind(Entries(wall, Lamp), Context(wall, Lamp, media));
            Assert.IsFalse(stack.IsExpanded("block_2"), "another point in between: The Lamp opens with every row closed");
            Assert.AreEqual(stack.HeldMedia, media.LoadedCount);
            stack.UnbindAll();
            Assert.AreEqual(0, media.LoadedCount);
        }

    }
}
