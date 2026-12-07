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
    // points, a text missing in the shown language shows nothing there (no other language stands in; a block whose required text is missing
    // is left out), a text's audience cells follow the visitor's audience, and the scope bar's Language pick moves the open card live. The card's state is an in-memory store: the run never touches the developer's saved pick.
    [Category("Card")]
    public class PoiCardLanguageSceneTests : SearchSceneFixture
    {
        // The card's own Peek stop, the app's bar aside (SearchSceneFixture.TheCardsOwnPeek)
        protected override bool TheCardsOwnPeek => true;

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
            field.text = texts.Select(t => new ScopeCell(t.Lang, t.Value)).ToList();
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
            string english = new BlockFieldReader(block, new WordAt("en", "expert")).Text(BlockKindDefinition.HeadingField);
            string portuguese = new BlockFieldReader(block, new WordAt("pt", "expert")).Text(BlockKindDefinition.HeadingField);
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
        public IEnumerator AnEnglishOnlyHeading_OnThePortugueseCard_ShowsNothing_AndAPortugueseOnlyOne_OnTheEnglishCard_ShowsNothing()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            yield return TapTheChip();
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "precondition: Portuguese");

            yield return Push(c => SetHeading(Facts(c), ("en", "English wall words")));
            Assert.AreEqual("", FactsHeading(), "no Portuguese heading: nothing (no other language stands in; the block keeps its facts)");

            yield return TapTheChip();
            Assert.AreEqual("Close", Sheet.CloseButton.tooltip, "precondition: English");
            yield return Push(c => SetHeading(Facts(c), ("pt", "Palavras so em portugues")));
            Assert.AreEqual("", FactsHeading(), "no English heading: nothing");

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
            yield return Push(c => c.langs = WallLanguageRule.Of("en"));
            Assert.AreEqual(DisplayStyle.Flex, Sheet.SettingsButton.resolvedStyle.display, "one language: the mode is still a choice, Aa stays");
            yield return CardTestInput.Tap(Sheet.SettingsButton.panel, Sheet.SettingsButton.worldBound.center);
            yield return null;
            Assert.AreEqual(DisplayStyle.None, Sheet.Settings.Choice("en").parent.parent.resolvedStyle.display, "no Language group to choose in");
            Sheet.Overlay.Close();

            yield return Push(c => c.langs = WallLanguageRule.Of("en", "pt"));
            yield return CardTestInput.TapNextLanguage(Sheet);
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "two again: the language is a choice again, live");
        }

        [UnityTest]
        public IEnumerator NoOtherLanguageStandsIn_NotEvenTheWallsFirst()
        {
            UseMemoryState();
            // - Portuguese first: it is the fallback now, and the chip offers English
            Session.Config.langs = WallLanguageRule.Of("pt", "en");
            yield return OpenFull("lamp");
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "precondition: the first language is Portuguese");
            yield return Push(c => SetHeading(Facts(c), ("en", "English only"), ("es", "Solo espanol")));
            Assert.AreEqual("", FactsHeading(), "no pt text: nothing, whatever languages the field has");
            yield return Push(c => SetHeading(Facts(c), ("es", "Solo espanol"), ("pt", "Só português")));
            Assert.AreEqual("Só português", FactsHeading(), "its own language's words");
        }

        // A block whose REQUIRED text has no words in the visitor's language is left out of the card: no frame, no warning (M2a3 part 3)
        [Category("Core")]
        [UnityTest]
        public IEnumerator ABlockWithAnEnglishOnlyRequiredText_IsAbsentForAPortugueseVisitor_NoFrame_NoWarning()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            string key = FindHost.Of(Session).SearchPois.Single(p => p.id == "lamp").card.blocks.First(b => b.kind == BuiltInBlocks.RichTextKind).key;
            yield return Push(c =>
            {
                var body = c.pois.Single(p => p.id == "lamp").card.blocks.Single(b => b.key == key).fields.Single(f => f.key == BuiltInBlocks.RichTextBodyField);
                body.text = new List<ScopeCell> { new ScopeCell("en|expert", "Only in English."), new ScopeCell("en|fun", "Only in English.") };
            });
            Assert.IsTrue(Sheet.Stack.TryGetEntryOfBlock(key, out _), "precondition: English, the block is shown");
            yield return TapTheChip();
            Assert.AreEqual("Fechar", Sheet.CloseButton.tooltip, "precondition: Portuguese");
            Assert.IsFalse(Sheet.Stack.TryGetEntryOfBlock(key, out _), "no Portuguese words in its required text: the block is left out");
            var built = BlockStackBuilder.Build(FindHost.Of(Session).SearchPois.Single(p => p.id == "lamp"), CardHost.Of(Session).CardSettings, BlockRegistry.Shared,
                null, AppProfile.Service.Scope);
            Assert.IsFalse(built.Skipped.Any(s => s.Instance.key == key), "left out, never Skipped: no warning");
            yield return TapTheChip();
            Assert.IsTrue(Sheet.Stack.TryGetEntryOfBlock(key, out _), "English again: back");
        }

        // A text given a Fun cell of its own shows it to Fun, the other to Expert; the open card follows the audience
        [UnityTest]
        public IEnumerator ATextWithAFunCellOfItsOwn_ShowsItToFun_TheOtherToExpert()
        {
            UseMemoryState();
            yield return OpenFull("lamp");
            yield return Push(c => SetHeading(Facts(c), ("en|expert", "For experts"), ("en|fun", "For kids")));
            AppProfile.Service.Set(ProfileService.Audience, "expert", ProfileService.SettingsSource);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual("For experts", FactsHeading());
            AppProfile.Service.Set(ProfileService.Audience, "fun", ProfileService.SettingsSource);
            yield return CardTestInput.Settle(0.3f);
            Assert.AreEqual("For kids", FactsHeading(), "the open card rebinds on the audience");
        }
    }
}
