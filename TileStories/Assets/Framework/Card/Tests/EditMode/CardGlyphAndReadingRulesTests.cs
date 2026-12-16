using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The pure rules of step 8A-fix (_3.1): the swipe's grab rule, the card words' kit drawings, and the show-after-reading placement
    // rule with the Editor warning that uses it; and the card's pages (_3.2 step 14): which page a swipe lands on, how a drag follows the
    // finger, and which drags a paged area leaves to the parts inside it.
    [Category("Card")]
    public class CardGlyphAndReadingRulesTests
    {
        // ---------------- SwipeGrabRule ----------------

        [Test]
        public void SwipeGrab_NeedsMoreThanTheSlop_AndAClearlySidewaysDrag()
        {
            Assert.IsFalse(SwipeGrabRule.ClaimsPointer(Vector2.zero), "a finger that has not moved");
            Assert.IsFalse(SwipeGrabRule.ClaimsPointer(new Vector2(SwipeGrabRule.Slop, 0f)), "exactly the slop: not yet");
            Assert.IsTrue(SwipeGrabRule.ClaimsPointer(new Vector2(SwipeGrabRule.Slop + 1f, 0f)), "sideways past the slop");
            Assert.IsTrue(SwipeGrabRule.ClaimsPointer(new Vector2(-SwipeGrabRule.Slop - 1f, 3f)), "sideways to the left, a little off level");
            Assert.IsFalse(SwipeGrabRule.ClaimsPointer(new Vector2(0f, 200f)), "straight down: the stack's to scroll");
            Assert.IsFalse(SwipeGrabRule.ClaimsPointer(new Vector2(40f, 40f)), "as far down as across: not clearly sideways");
            Assert.IsFalse(SwipeGrabRule.ClaimsPointer(new Vector2(30f, -60f)), "mostly up: the stack's to scroll");
            Assert.IsTrue(SwipeGrabRule.ClaimsPointer(new Vector2(41f, 40f)), "just more across than down");
        }

        // _3.2 step 14: an area holding whole blocks (the card's pages) leaves a finger to a part that drags by itself; a button is no such part
        [Test]
        public void APagedArea_LeavesAFingerToAPartThatDragsByItself_NeverToAButton()
        {
            Assert.IsFalse(SwipeGrabRule.LeavesToPart(false, false, false), "a press on plain content (or a button): the page's");
            Assert.IsTrue(SwipeGrabRule.LeavesToPart(true, false, false), "inside a filmstrip that scrolls sideways");
            Assert.IsTrue(SwipeGrabRule.LeavesToPart(false, true, false), "inside another swipeable part (the true / false card)");
            Assert.IsTrue(SwipeGrabRule.LeavesToPart(false, false, true), "taken at touch-down by a stage, a slider, a scrubber");
        }

        // ---------------- SwipePageRule (the card's pages, _3.2 step 14) ----------------

        // The page a released swipe lands on, at 358 px pages (a 390 px phone less the 32 px peek; the threshold is a share of the width)
        [Test]
        public void ASwipe_TurnsOnePageInItsDirection_OnlyPastTheThreshold_AndNeverPastTheFirstOrLast()
        {
            const float width = 358f;
            float threshold = SwipePageRule.MinTravelShare * width;
            // - half a pixel either side of the threshold (exactly on it is a float's last bit, not a behaviour)
            Assert.AreEqual(1, SwipePageRule.Direction(new Vector2(-threshold - 0.5f, 0f), width), "left just past the threshold: the next page");
            Assert.AreEqual(0, SwipePageRule.Direction(new Vector2(-threshold + 0.5f, 0f), width), "a hair short of it: no turn");
            Assert.AreEqual(-1, SwipePageRule.Direction(new Vector2(threshold + 20f, 0f), width), "right: the previous page");
            Assert.AreEqual(0, SwipePageRule.Direction(new Vector2(-threshold - 20f, threshold), width), "not clearly sideways: no turn");

            Assert.AreEqual(3, SwipePageRule.Landing(2, 8, 1), "the next page");
            Assert.AreEqual(1, SwipePageRule.Landing(2, 8, -1), "the previous page");
            Assert.AreEqual(2, SwipePageRule.Landing(2, 8, 0), "a swipe that did not pass the threshold stays");
            Assert.AreEqual(0, SwipePageRule.Landing(0, 8, -1), "the first page: nothing before it");
            Assert.AreEqual(7, SwipePageRule.Landing(7, 8, 1), "the last page: no wrap to the first");
            Assert.AreEqual(1, SwipePageRule.Landing(0, 8, 5), "one page per swipe, however hard");
            Assert.AreEqual(-1, SwipePageRule.Landing(0, 0, 1), "no pages at all");
        }

        [Test]
        public void WhileDragging_ThePageFollowsTheFinger_WithResistanceTowardsAPageThatDoesNotExist()
        {
            Assert.AreEqual(-120f, SwipePageRule.DragOffset(-120f, hasPrevious: true, hasNext: true), "towards the next page: all the way");
            Assert.AreEqual(80f, SwipePageRule.DragOffset(80f, hasPrevious: true, hasNext: true), "towards the previous page: all the way");
            Assert.AreEqual(80f * SwipePageRule.EdgeResistance, SwipePageRule.DragOffset(80f, hasPrevious: false, hasNext: true), 1e-4f,
                "right on the first page: a fraction");
            Assert.AreEqual(-120f * SwipePageRule.EdgeResistance, SwipePageRule.DragOffset(-120f, hasPrevious: true, hasNext: false), 1e-4f,
                "left on the last page: a fraction");
            Assert.AreEqual(-120f, SwipePageRule.DragOffset(-120f, hasPrevious: false, hasNext: true), "left on the first page: all the way");
            Assert.AreEqual(0f, SwipePageRule.DragOffset(0f, hasPrevious: false, hasNext: false));
        }

        // ---------------- CardIconKeys: every card word is a kit drawing ----------------

        // AT-177: the card draws no icon of its own -- each word of its data maps once to a UiIcons key the kit's TsIcon draws
        [Test]
        public void EveryCardWord_MapsToAKitDrawing_AnUnknownWordDrawsNothing()
        {
            foreach (string word in CardIconKeys.All)
            {
                string key = CardIconKeys.KitKeyOf(word);
                Assert.IsNotEmpty(key, word + " maps to a kit key");
                Assert.IsNotEmpty(UiIcons.Of(key), word + ": the kit draws " + key);
                Assert.IsNotEmpty(IconPathRule.Parse(UiIcons.Of(key)), word + ": " + key + " parses");
            }
            Assert.AreEqual("", CardIconKeys.KitKeyOf("no_such_word"));
            Assert.AreEqual("", CardIconKeys.KitKeyOf(null));
        }

        [Test]
        public void ASlot_HoldsOneTsIcon_DrawingItsWord()
        {
            var slot = CardIconKeys.Slot();
            Assert.IsTrue(slot.ClassListContains(CardIconKeys.SlotClass));
            Assert.IsNull(CardIconKeys.KeyOf(slot), "no word yet");
            CardIconKeys.Set(slot, CardIconKeys.Time);
            Assert.AreEqual(CardIconKeys.Time, CardIconKeys.KeyOf(slot));
            Assert.AreEqual("clock", CardIconKeys.GlyphOf(slot).Key);
            Assert.IsTrue(CardIconKeys.GlyphOf(slot).ClassListContains(CardIconKeys.GlyphClass));
            CardIconKeys.Set(slot, "no_such_word");
            Assert.IsNull(CardIconKeys.KeyOf(slot));
            Assert.AreEqual("", CardIconKeys.GlyphOf(slot).Key, "an unknown word draws nothing");
        }

        // A language in the card's settings is named as its speakers name it (the wall's record, 8.1); a code with no name shows the code
        [Test]
        public void ALanguage_IsNamedByItsNativeName_ACodeWithNoNameShowsTheCode()
        {
            var langs = new WallLanguages();
            Assert.AreEqual("English", WallLanguageRule.NameOf(langs, "en"));
            Assert.AreEqual("Português (Portugal)", WallLanguageRule.NameOf(langs, "pt"), "the native name, accent and all");
            Assert.AreEqual("ES", WallLanguageRule.NameOf(langs, "es"), "not one of the wall's: its code");
            langs.list.Add(new WallLanguage { code = "fr" });
            Assert.AreEqual("FR", WallLanguageRule.NameOf(langs, "fr"), "no name: the code");
            Assert.AreEqual("FR", WallLanguageRule.NameOf(null, "fr"));
        }

        // ---------------- show after reading ----------------

        [Test]
        public void ABlockThatWaitsForTheReading_IsInView_OnlyWhenNothingButMetaFollowsIt()
        {
            Assert.IsTrue(ContentSeenRule.RevealsInView(new string[0]), "the last block of the card");
            Assert.IsTrue(ContentSeenRule.RevealsInView(new[] { "meta" }), "only sources after it");
            Assert.IsTrue(ContentSeenRule.RevealsInView(new[] { "meta", "meta" }));
            Assert.IsFalse(ContentSeenRule.RevealsInView(new[] { "about" }), "content after it");
            Assert.IsFalse(ContentSeenRule.RevealsInView(new[] { "meta", "play" }), "content after a meta block");
            Assert.IsFalse(ContentSeenRule.RevealsInView(new[] { "" }), "a kind nobody registered counts as content");
        }

        private static BlockInstanceData Block(string key, string kind, bool showAfterReading = false)
        {
            var block = new BlockInstanceData { key = key, kind = kind, variant = "", display = "inline" };
            if (showAfterReading) block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.KnowledgeCheckShowAfterViewedField, flag = true });
            return block;
        }

        [Test]
        public void TheCardContentWarns_OfAShowAfterReadingBlock_ThatIsNotTheLastContentBlockBeforeMeta()
        {
            var settings = new CardSettings();
            var poi = new POIData { id = "p", name = PlaceText.Words("Tower") };
            var header = Block("block_1", BuiltInBlocks.HeaderKind);
            var quiz = Block("block_2", BuiltInBlocks.KnowledgeCheckKind, showAfterReading: true);
            var facts = Block("block_3", BuiltInBlocks.QuickFactsKind);
            var sources = Block("block_4", BuiltInBlocks.SourcesKind);
            poi.card.blocks.AddRange(new[] { header, quiz, facts, sources });

            var warnings = POIEditorToolWindow.CardBlockWarnings(quiz, BuiltInBlocks.KnowledgeCheck, settings, poi);
            Assert.AreEqual(POIEditorToolWindow.CardShowAfterReadingMidCardNote, warnings.Single(), "quick facts follow it: warned");

            poi.card.blocks.Clear();
            poi.card.blocks.AddRange(new[] { header, facts, quiz, sources });
            CollectionAssert.IsEmpty(POIEditorToolWindow.CardBlockWarnings(quiz, BuiltInBlocks.KnowledgeCheck, settings, poi), "only sources follow it: fine");

            poi.card.blocks.Clear();
            poi.card.blocks.AddRange(new[] { header, facts, quiz });
            CollectionAssert.IsEmpty(POIEditorToolWindow.CardBlockWarnings(quiz, BuiltInBlocks.KnowledgeCheck, settings, poi), "the very last block: fine");

            var plain = Block("block_2", BuiltInBlocks.KnowledgeCheckKind);
            poi.card.blocks.Clear();
            poi.card.blocks.AddRange(new[] { header, plain, facts });
            CollectionAssert.IsEmpty(POIEditorToolWindow.CardBlockWarnings(plain, BuiltInBlocks.KnowledgeCheck, settings, poi), "Show After Reading is off: nothing to say");
        }

        [Test]
        public void TheShowAfterReadingWarning_NamesNoInternalId()
        {
            StringAssert.DoesNotContain("block_", POIEditorToolWindow.CardShowAfterReadingMidCardNote);
            StringAssert.Contains("Show After Reading", POIEditorToolWindow.CardShowAfterReadingMidCardNote, "the toggle's own label");
        }
    }
}
