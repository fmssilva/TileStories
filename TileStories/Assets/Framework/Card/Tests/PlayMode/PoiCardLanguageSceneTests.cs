using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Phase B of the visitor's language choice (_3.1 15.3.2): on the REAL LivingRoomScene, a real tap on the card's language chip shows The
    // Lamp's card in the other language in place (the sheet's stop and the stack's scroll kept), the pick is remembered for the wall's other
    // points, a text missing in the shown language reads the wall's FIRST language (and the other way round), and the developer's Preview
    // Language moves the open card live. The card's state is an in-memory store: the run never touches the developer's saved pick.
    [Category("Card")]
    public class PoiCardLanguageSceneTests : SearchSceneFixture
    {
        private PoiCardSheetView Sheet => Card.Sheet;

        private void UseMemoryState() => Card.State = new CardLocalState(new MemoryCardStateStore(), FindHost.Of(Session).SearchConfig.wall_id);

        private IEnumerator OpenFull(string poiId)
        {
            SelectionEventBus.Select(poiId);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Sheet.SetStop(SheetStopRule.Stop.Full);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            // - a tap during the rise lands where the chip was: wait for the sheet to REST (an unfocused Editor runs fewer frames per second)
            for (int frame = 0; frame < 600 && Mathf.Abs(Sheet.Root.layout.height - Sheet.Stops.Full) > 0.5f; frame++) yield return null;
        }

        private IEnumerator Push(Action<WallConfigData> edit)
        {
            var copy = ConfigCopy();
            edit(copy);
            CardHost.Of(Session).ApplyCardSettings(copy);
            yield return CardTestInput.Settle(0.3f);
        }

        private IEnumerator TapTheChip() => CardTestInput.TapNextLanguage(Sheet);

        private IEnumerator ScrollToSources()
        {
            var late = Sheet.Stack.BoundViews.OfType<SourcesBlockView>().First();
            Sheet.Stack.Scroll.ScrollTo(Sheet.Stack.SlotOf(late));
            yield return CardTestInput.Settle(0.2f);
        }

        private string FactsHeading() => Sheet.Stack.HeadingOf(Sheet.Stack.BoundViews.OfType<QuickFactsBlockView>().First()).text;

        private BlockInstanceData FactsBlock() => FindHost.Of(Session).SearchPois.Single(p => p.id == "lamp").card.blocks.First(b => b.kind == "quick_facts");

        private static void SetHeading(BlockInstanceData block, params (string Lang, string Value)[] texts)
        {
            var field = block.fields.Find(f => f.key == BlockKindDefinition.HeadingField);
            if (field == null) block.fields.Insert(0, field = new BlockFieldValue { key = BlockKindDefinition.HeadingField });
            field.text = texts.Select(t => new LocalizedEntry { lang = t.Lang, value = t.Value }).ToList();
        }

        private static BlockInstanceData Facts(WallConfigData c) =>
            c.pois.Single(p => p.id == "lamp").card.blocks.First(b => b.kind == "quick_facts");

        [Category("Core")]
        [UnityTest]
        public IEnumerator ARealTap_ShowsThePortugueseCardInPlace_AnotherTapBringsEnglishBack_TheScrollKept()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            var block = FactsBlock();
            string english = new BlockFieldReader(block, "en", "en").Text(BlockKindDefinition.HeadingField);
            string portuguese = new BlockFieldReader(block, "pt", "en").Text(BlockKindDefinition.HeadingField);
            Assert.AreNotEqual(english, portuguese, "precondition: The Lamp's Quick Facts has both an English and a Portuguese heading");
            Assert.AreEqual(english, FactsHeading(), "precondition: the card opens in the wall's first language");
            Assert.AreEqual("en", Sheet.Context.Language, "the card opens in English");

            yield return ScrollToSources();
            float scrolled = Sheet.Stack.Scroll.scrollOffset.y;
            Assert.Greater(scrolled, 300f, "precondition: the card is scrolled well down: " + scrolled);
            yield return CardGalleryChecks.Render("Card_Lamp_language_EN_scrolled");

            yield return TapTheChip();
            Assert.AreEqual("pt", AppProfile.Service.Profile.lang, "the tap is the visitor's profile's language now");
            Assert.AreEqual(portuguese, FactsHeading(), "the open card now speaks Portuguese");
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "and so do the card's own words");
            Assert.AreEqual("pt", Sheet.Context.Language, "the card is in Portuguese now");
            Assert.AreEqual(SheetStopRule.Stop.Full, Sheet.Stop, "the sheet kept its stop");
            Assert.AreEqual(scrolled, Sheet.Stack.Scroll.scrollOffset.y, 2f, "and the reader kept their place");
            Assert.AreEqual("lamp", Card.ShownPoiId);
            yield return CardGalleryChecks.Render("Card_Lamp_language_PT_scrolled");

            yield return TapTheChip();
            Assert.AreEqual("en", AppProfile.Service.Profile.lang);
            Assert.AreEqual(english, FactsHeading(), "a second tap: English again");
            Assert.AreEqual("Close", Sheet.CloseButton.tooltip);
            Assert.AreEqual(scrolled, Sheet.Stack.Scroll.scrollOffset.y, 2f, "the place is still kept");
        }

        [UnityTest]
        public IEnumerator ThePick_StaysForAnotherPoint_AndForANewCard()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            yield return TapTheChip();
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "precondition: Portuguese");

            var other = FindHost.Of(Session).SearchPois.First(p => p.id != "lamp" && p.card?.blocks != null && p.card.blocks.Count > 0);
            SelectionEventBus.Select(other.id);
            yield return CardTestInput.Settle();
            Assert.AreEqual(other.id, Card.ShownPoiId, "another point's card is open");
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "it speaks Portuguese too: the pick is the visitor's, not a point's");
            Assert.AreEqual("pt", Sheet.Context.Language);

            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();
            SelectionEventBus.Select("lamp");
            yield return CardTestInput.Settle();
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "closing the card and opening it again keeps it");
        }

        [UnityTest]
        public IEnumerator AnEnglishOnlyHeading_OnThePortugueseCard_ReadsEnglish_AndAPortugueseOnlyOne_OnTheEnglishCard_ReadsPortuguese()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            yield return TapTheChip();
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "precondition: Portuguese");

            yield return Push(c => SetHeading(Facts(c), ("en", "English wall words")));
            Assert.AreEqual("English wall words", FactsHeading(), "no Portuguese heading: the wall's first language, not an empty block");

            yield return TapTheChip();
            Assert.AreEqual("Close", Sheet.CloseButton.tooltip, "precondition: English");
            yield return Push(c => SetHeading(Facts(c), ("pt", "Palavras so em portugues")));
            Assert.AreEqual("Palavras so em portugues", FactsHeading(), "no English heading either: the language the field has");

            yield return Push(c => SetHeading(Facts(c)));
            Assert.AreEqual("", FactsHeading(), "a heading with no text in any language shows nothing, as before");
        }

        // The card opens in the wall's fallback (the stand-in phone has no language); the POI Editor's scope bar picks Portuguese: the open
        // card moves live; the visitor's Aa tap moves it back and is their pick
        [UnityTest]
        public IEnumerator TheCard_OpensInTheFallback_TheBarsPickPreviewsLive_AndTheAaTapWins()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            Assert.AreEqual("Close", Sheet.CloseButton.tooltip, "precondition: English, the wall's fallback");
            Assert.AreEqual(("en", LanguageWhy.Fallback), (AppProfile.Service.Language.Lang, AppProfile.Service.Language.Why));

            AppProfile.Service.Set(ProfileService.Lang, "pt", ProfileService.BarSource);
            yield return CardTestInput.UntilSettled(Card.Sheet);
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "the bar's pick opens the card in Portuguese, live");
            Assert.AreEqual("pt", Sheet.Context.Language);

            yield return TapTheChip();
            Assert.AreEqual("Close", Sheet.CloseButton.tooltip, "the visitor's tap: English");
            Assert.AreEqual("en", AppProfile.Service.Profile.lang);
        }

        [UnityTest]
        public IEnumerator AWallWithOneLanguage_KeepsAa_ItsSettingsDropTheLanguageGroup_Live()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            yield return Push(c => c.card_settings.langs = WallLanguageRule.Of("en"));
            Assert.AreEqual(DisplayStyle.Flex, Sheet.SettingsButton.resolvedStyle.display, "one language: the mode is still a choice, Aa stays");
            yield return CardTestInput.Tap(Sheet.SettingsButton.panel, Sheet.SettingsButton.worldBound.center);
            yield return null;
            Assert.AreEqual(DisplayStyle.None, Sheet.Settings.Choice("en").parent.parent.resolvedStyle.display, "no Language group to choose in");
            Sheet.Overlay.Close();

            yield return Push(c => c.card_settings.langs = WallLanguageRule.Of("en", "pt"));
            yield return CardTestInput.TapNextLanguage(Sheet);
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "two again: the language is a choice again, live");
        }

        [UnityTest]
        public IEnumerator TheWallsFirstLanguage_IsTheFallback_NotTheShownOne()
        {
            UseMemoryState();
            // - Portuguese first: it is the fallback now, and the chip offers English
            CardHost.Of(Session).CardSettings.langs = WallLanguageRule.Of("pt", "en");
            yield return OpenFull("lamp");
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "precondition: the first language is Portuguese");
            yield return Push(c => SetHeading(Facts(c), ("en", "English only"), ("es", "Solo espanol")));
            Assert.AreEqual("English only", FactsHeading(), "no pt text and the fallback (pt) has none: the first language the field has");
            yield return Push(c => SetHeading(Facts(c), ("es", "Solo espanol"), ("en", "English only")));
            Assert.AreEqual("Solo espanol", FactsHeading(), "with neither pt nor a fallback text, the first language the field has");
        }
    }
}
