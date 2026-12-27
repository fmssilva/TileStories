// The card's head is the kit top bar (U-CL-CARD-2).
// One TsTopBar on the card: ✕, ‹, Where, ⌄ and the menu are its parts, asked by function, each with its label field;
// no ✕, ‹ or ⌄ of the card's own anywhere else on the sheet.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Tests;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class CardHeadTests
    {
        private const string Poi = "painting";
        private readonly List<PoiCardSheetView> _sheets = new();

        [TearDown]
        public void CloseEverySheet()
        {
            foreach (var sheet in _sheets) sheet.Hide();
            _sheets.Clear();
        }

        private PoiCardSheetView Open(out BlockBindContext context)
        {
            var wall = TestWall.Load();
            var sheet = new PoiCardSheetView(new VisualElement(), BlockRegistry.Shared, Array.Empty<StyleSheet>());
            _sheets.Add(sheet);
            var poi = wall.pois.Single(p => p.id == Poi);
            var stack = BlockStackBuilder.Build(poi, wall.card_settings, BlockRegistry.Shared, wall.pois);
            context = CardContextBuilder.Build(new BlockBindContext { Media = new ResourcesMediaSource(wall.card_settings.media_resources_path) },
                poi, wall, wall.card_settings, "en", WordKeyChecks.Framework);
            sheet.Show(stack.Entries, context, SheetStopRule.Stop.Full, wall.card_settings.container.half_max_ratio);
            sheet.Flow.Words(context.Strings.Get(CardStrings.Keys.WhereWall), context.Strings.Get(CardStrings.Keys.FlowDown));
            return sheet;
        }

        [Test]
        public void TheCardsHead_IsOneKitTopBar_ItsButtonsAreTheBarsParts()
        {
            var sheet = Open(out _);
            var head = sheet.Head;
            Assert.AreSame(sheet.Root, head.parent, "the bar sits on the card");
            Assert.AreEqual(1, sheet.Root.Children().OfType<TsTopBar>().Count(), "one head on the card");
            Assert.IsTrue(sheet.Root.ClassListContains(TsTopBar.HostClass), "the card is the bar's host: its band spans the card");
            Assert.AreSame(head.Close, sheet.CloseButton, "✕ is the bar's");
            Assert.AreSame(head.Where, sheet.Flow.Where, "Where is the bar's");
            Assert.AreSame(head.Down, sheet.Flow.Down, "⌄ is the bar's");
            Assert.AreSame(head.Back, sheet.Flow.Back, "‹ is the bar's");
            CollectionAssert.Contains(head.TrailParts.ToList(), sheet.MenuButton, "the menu is a trail part of the bar");
            Assert.IsTrue(head.Bar.Contains(sheet.MenuButton), "...inside its row");
            Assert.AreEqual(TsTopBar.Row, head.Form, "the card's head is the Row form");
        }

        [Test]
        public void NoCloseBackOrDownOfTheCardsOwn_OutsideTheBar()
        {
            var sheet = Open(out _);
            var heads = new HashSet<string> { TsIcons.Close, TsIcons.Back, TsIcons.Down };
            var own = sheet.Root.Query<TsIconButton>().ToList()
                .Where(b => heads.Contains(b.Icon) && !sheet.Head.Contains(b) && !sheet.Overlay.Root.Contains(b) && !sheet.Takeover.Root.Contains(b)
                    && !sheet.Stack.Scroll.contentContainer.Contains(b) && b.GetFirstAncestorOfType<TsChevron>()?.Passive != true)
                .Select(b => b.name + " in " + b.parent?.name).ToList();
            Assert.IsEmpty(own, "a ✕, ‹ or ⌄ of the card's own beside the bar");
            Assert.IsNull(sheet.Root.Q(className: "poi-card__close"), "the card's old ✕ class is gone");
            Assert.IsNull(sheet.Root.Q("poi-card-band"), "the card's old band is gone");
        }

        [Test]
        public void TheHeadsIcons_AreAskedByFunction_EachWithItsLabel()
        {
            var sheet = Open(out var context);
            var parts = new (string What, TsIconButton Button)[]
            {
                ("✕", sheet.CloseButton), ("menu", sheet.MenuButton), ("Where", sheet.Flow.Where), ("⌄", sheet.Flow.Down), ("‹", sheet.Flow.Back),
            };
            foreach (var (what, button) in parts)
            {
                Assert.IsTrue(TsIcons.IsFunction(button.Icon), what + ": its icon is a function id, not a drawing (" + button.Icon + ")");
                Assert.IsNotEmpty(button.Label, what + ": its label field holds its name");
            }
            Assert.AreEqual(context.Strings.Get(CardStrings.Keys.NavMenu), sheet.MenuButton.Label, "the menu's label is the card's word");
            Assert.AreEqual(context.Strings.Get(CardStrings.Keys.FlowDown), sheet.Flow.Down.Label, "⌄'s label is the card's word");
        }
    }
}
