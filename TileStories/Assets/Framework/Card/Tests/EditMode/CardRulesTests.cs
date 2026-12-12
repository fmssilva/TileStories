using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's pure rules (_3.1 sections 3-4): BlockFieldReader (typed, language-aware reads) and CardTapRule (tap vs drag,
    // tap-outside dismiss). The sheet's stops: SheetStopRuleTests (Services) and CardSheetOptionsTests.
    [Category("Card")]
    public class CardRulesTests
    {
        private static List<ScopeCell> Text(params (string lang, string value)[] entries)
        {
            var list = new List<ScopeCell>();
            foreach (var (lang, value) in entries) list.Add(new ScopeCell(lang, value));
            return list;
        }

        // ---------------- BlockFieldReader ----------------

        [Test]
        public void Localized_ReadsTheVisitorLanguageOnly_NoOtherLanguageStandsIn()
        {
            var block = new BlockInstanceData { fields = new List<BlockFieldValue>
            {
                new() { key = "both", text = Text(("en", "Castle"), ("pt", "Castelo")) },
                new() { key = "en_only", text = Text(("en", "Gate")) },
                new() { key = "fr_only", text = Text(("fr", "Porte")) },
                new() { key = "blank_pt", text = Text(("pt", "  "), ("en", "Tower")) },
            } };
            var pt = new BlockFieldReader(block, new WordAt("pt", "expert"));
            Assert.AreEqual("Castelo", pt.Text("both"));
            Assert.AreEqual("", pt.Text("en_only"), "missing translation: nothing (M2a3: no other language stands in)");
            Assert.AreEqual("", pt.Text("fr_only"), "another language only: nothing");
            Assert.AreEqual("", pt.Text("blank_pt"), "a blank translation shows nothing");
            Assert.AreEqual("", pt.Text("absent"));
        }

        [Test]
        public void TypedReads_ReturnTheStoredValue_OrEmpty()
        {
            var item = new BlockItemData { fields = new List<BlockItemFieldValue> { new() { key = "label", text = Text(("en", "Height")) } } };
            var block = new BlockInstanceData { fields = new List<BlockFieldValue>
            {
                new() { key = "n", number = 12.5f }, new() { key = "f", flag = true }, new() { key = "c", value = "grid" },
                new() { key = "a", asset = "castle/hero.png" }, new() { key = "rows", items = new List<BlockItemData> { item } },
            } };
            var r = new BlockFieldReader(block, new WordAt("en", "expert"));
            Assert.AreEqual(12.5f, r.Number("n"));
            Assert.IsTrue(r.Flag("f"));
            Assert.AreEqual("grid", r.Value("c"));
            Assert.AreEqual("castle/hero.png", r.Asset("a"));
            Assert.AreEqual("Height", r.ItemText(r.Items("rows")[0], "label"));
            Assert.AreEqual(0f, r.Number("missing"));
            Assert.AreEqual(0, r.Items("missing").Count);
        }

        [Test]
        public void HasContent_FollowsTheFieldType()
        {
            Assert.IsFalse(BlockFieldReader.HasContent(null, BlockFieldType.Number));
            Assert.IsFalse(BlockFieldReader.HasContent(new BlockFieldValue { text = Text(("en", " ")) }, BlockFieldType.LocalizedText));
            Assert.IsTrue(BlockFieldReader.HasContent(new BlockFieldValue { text = Text(("pt", "x")) }, BlockFieldType.LocalizedLongText));
            Assert.IsFalse(BlockFieldReader.HasContent(new BlockFieldValue(), BlockFieldType.Asset));
            Assert.IsFalse(BlockFieldReader.HasContent(new BlockFieldValue(), BlockFieldType.Items));
            Assert.IsFalse(BlockFieldReader.HasContent(new BlockFieldValue { value = "" }, BlockFieldType.PoiRef));
            Assert.IsTrue(BlockFieldReader.HasContent(new BlockFieldValue(), BlockFieldType.Toggle), "a toggle always has a value");
        }

        // ---------------- CardTapRule ----------------

        [Test]
        public void ATap_IsShortAndStill_ADragOrLongPressIsNot()
        {
            Assert.IsTrue(CardTapRule.IsTap(new Vector2(100, 100), new Vector2(105, 102), 0f, 0.1f, 1000f));
            Assert.IsFalse(CardTapRule.IsTap(new Vector2(100, 100), new Vector2(100, 160), 0f, 0.1f, 1000f), "moved 6% of the screen: a drag");
            Assert.IsFalse(CardTapRule.IsTap(new Vector2(100, 100), new Vector2(100, 100), 0f, 0.8f, 1000f), "held: a long press");
        }

        [Test]
        public void OnlyATapOnNothing_WithTheSettingOn_ClosesAnOpenCard()
        {
            Assert.IsTrue(CardTapRule.ShouldDismiss(cardOpen: true, dismissOnTapOutside: true, isTap: true, anythingUnderTap: false));
            Assert.IsFalse(CardTapRule.ShouldDismiss(true, true, true, anythingUnderTap: true), "a marker or the card itself was tapped");
            Assert.IsFalse(CardTapRule.ShouldDismiss(true, dismissOnTapOutside: false, true, false), "Tap Outside Closes off");
            Assert.IsFalse(CardTapRule.ShouldDismiss(true, true, isTap: false, false), "a drag across the wall");
            Assert.IsFalse(CardTapRule.ShouldDismiss(cardOpen: false, true, true, false), "no card open");
        }

        // _3.3 S4a: a tap belongs to what was under its PRESS -- a block page's Back closes the page on the release, and the same point then
        // shows the camera. The real CardTapOutside with no zoom (it closes at once) and no EventSystem in Edit Mode, so the release lands on
        // nothing: only the press decides
        [Test]
        public void CardTapOutside_ATapThatLandedOnSomething_NeverClosesTheCard_EvenWhenItsReleaseFindsNothing()
        {
            int closes = 0;
            var tapOutside = new CardTapOutside(() => 0f, () => new CardSettings(), () => null, () => true, () => closes++);
            var at = new Vector2(40f, 40f);
            Assert.IsFalse(tapOutside.HandleScreenTap(at, at, 0f, 0.1f, pressedOnSomething: true), "the press landed on a button: the button's tap");
            Assert.AreEqual(0, closes, "...the card stays open");
            Assert.IsTrue(tapOutside.HandleScreenTap(at, at, 1f, 1.1f, pressedOnSomething: false), "a press and a release on nothing: a tap on empty space");
            Assert.AreEqual(1, closes, "...closes the card");
        }

        // _3.1 step 7B: only a whole web address ever reaches the device (today_map's Directions)
        [Test]
        public void WebLinkRule_OpensOnlyAWholeHttpOrHttpsAddress()
        {
            Assert.IsTrue(WebLinkRule.IsOpenable("https://maps.example.org/place?q=38.7,-9.1"));
            Assert.IsTrue(WebLinkRule.IsOpenable("http://example.org"));
            Assert.AreEqual("https://example.org/a", WebLinkRule.Openable("  https://example.org/a  "), "trimmed");
            foreach (var refused in new[] { null, "", "   ", "www.example.org", "example.org/place", "javascript:alert(1)", "file:///C:/secret.txt",
                         "mailto:someone@example.org", "https://", "maps" })
            {
                Assert.IsFalse(WebLinkRule.IsOpenable(refused), "refused: '" + refused + "'");
                Assert.AreEqual("", WebLinkRule.Openable(refused));
            }
            // - a stored Url field: HasContent is "a link the card opens", so a required one that is not is not shown
            Assert.IsTrue(BlockFieldReader.HasContent(new BlockFieldValue { value = "https://example.org" }, BlockFieldType.Url));
            Assert.IsFalse(BlockFieldReader.HasContent(new BlockFieldValue { value = "example.org" }, BlockFieldType.Url));
        }
    }
}
