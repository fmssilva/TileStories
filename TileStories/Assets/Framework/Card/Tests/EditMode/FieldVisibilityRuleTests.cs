using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Which fields the Editor draws (_3.1 step 15.1): FieldShownWhen judged by FieldVisibilityRule on the REAL built-in kinds -- the look a
    // block is drawn in (its own, else the Block Library's), a Choice's effective option (its own, else the Library's), a row's own words.
    // Hiding never touches a value; BlockRegistry.Validate refuses a ShownWhen that names something the kind does not have.
    [Category("Card")]
    public class FieldVisibilityRuleTests
    {
        private static BlockInstanceData Block(string kind, string variant = "") => new() { key = "b", kind = kind, variant = variant };

        private static CardSettings LibraryWith(string kind, string defaultVariant = "", string fieldKey = null, string fieldValue = null)
        {
            var row = new BlockKindSetting { kind = kind, default_variant = defaultVariant };
            if (fieldKey != null) row.field_defaults = new List<BlockFieldDefault> { new() { key = fieldKey, value = fieldValue } };
            return new CardSettings { kinds = new List<BlockKindSetting> { row } };
        }

        private static string[] ShownFields(BlockKindDefinition kind, BlockInstanceData block, CardSettings settings) =>
            kind.Fields.Where(f => FieldVisibilityRule.IsShown(f, block, kind, settings)).Select(f => f.Key).ToArray();

        private static string[] ShownSubFields(BlockKindDefinition kind, string itemsKey, BlockItemData row, BlockInstanceData block, CardSettings settings)
        {
            var items = kind.Field(itemsKey);
            return items.ItemFields.Where(s => FieldVisibilityRule.IsShown(s, row, items, block, kind, settings)).Select(s => s.Key).ToArray();
        }

        private static BlockItemData RowWithText(params (string key, string lang, string text)[] values)
        {
            var row = new BlockItemData();
            foreach (var (key, lang, text) in values)
                row.fields.Add(new BlockItemFieldValue { key = key, text = new List<ScopeCell> { new ScopeCell(lang, text) } });
            return row;
        }

        [Test]
        public void ThePredicate_Looks_Choice_Filled_HoldOnlyForWhatTheyName()
        {
            var looks = FieldShownWhen.Looks("a", "b");
            Assert.IsTrue(looks.Holds("b", null, null));
            Assert.IsFalse(looks.Holds("c", null, null));
            Assert.IsFalse(looks.Holds(null, null, null), "no look: not shown");

            var choice = FieldShownWhen.Choice("scale", "height_cm");
            Assert.IsTrue(choice.Holds("x", key => key == "scale" ? "height_cm" : "", null));
            Assert.IsFalse(choice.Holds("x", key => "real_size", null));
            Assert.IsFalse(choice.Holds("x", key => null, null), "no option: not shown");

            var filled = FieldShownWhen.Filled("choice_1");
            Assert.IsTrue(filled.Holds("x", null, key => key == "choice_1"));
            Assert.IsFalse(filled.Holds("x", null, key => false));
        }

        [Test]
        public void AFieldWithoutACondition_IsAlwaysShown_InEveryLook()
        {
            var title = BuiltInBlocks.Header.Field(BlockStackBuilder.HeaderTitleField);
            Assert.IsNull(title.ShownWhen);
            foreach (string look in BuiltInBlocks.Header.Variants)
                Assert.IsTrue(FieldVisibilityRule.IsShown(title, Block(BuiltInBlocks.HeaderKind, look), BuiltInBlocks.Header, null), look);
        }

        [Test]
        public void PlaceInAr_HeightAndMarkerMultiple_FollowTheEffectiveScaleMode_TheBlocksOwnThenTheBlockLibrarys()
        {
            var kind = BuiltInBlocks.PlaceInAr;
            var block = Block(BuiltInBlocks.PlaceInArKind);
            string[] common = { BlockKindDefinition.HeadingField, BlockKindDefinition.MinutesField, BuiltInBlocks.PlaceInArModelField, BuiltInBlocks.PlaceInArAnchorField,
                BuiltInBlocks.PlaceInArOffsetField, BuiltInBlocks.PlaceInArScaleField, BuiltInBlocks.PlaceInArKeepOnSwitchField, BuiltInBlocks.PlaceInArLabelField };

            CollectionAssert.AreEqual(common, ShownFields(kind, block, null), "no Scale Mode: Real Size (the field's default) needs neither");

            POIEditorToolWindow.SetChoiceValue(block, BuiltInBlocks.PlaceInArScaleField, ArPlacementRule.ScaleHeightCm);
            CollectionAssert.Contains(ShownFields(kind, block, null), BuiltInBlocks.PlaceInArHeightField);
            CollectionAssert.DoesNotContain(ShownFields(kind, block, null), BuiltInBlocks.PlaceInArMultipleField);

            POIEditorToolWindow.SetChoiceValue(block, BuiltInBlocks.PlaceInArScaleField, ArPlacementRule.ScaleMarkerMultiple);
            CollectionAssert.Contains(ShownFields(kind, block, null), BuiltInBlocks.PlaceInArMultipleField);
            CollectionAssert.DoesNotContain(ShownFields(kind, block, null), BuiltInBlocks.PlaceInArHeightField);

            var empty = Block(BuiltInBlocks.PlaceInArKind);
            var wall = LibraryWith(BuiltInBlocks.PlaceInArKind, fieldKey: BuiltInBlocks.PlaceInArScaleField, fieldValue: ArPlacementRule.ScaleHeightCm);
            CollectionAssert.Contains(ShownFields(kind, empty, wall), BuiltInBlocks.PlaceInArHeightField, "the Block Library's default reaches the Editor");
            POIEditorToolWindow.SetChoiceValue(empty, BuiltInBlocks.PlaceInArScaleField, "giant");
            CollectionAssert.Contains(ShownFields(kind, empty, wall), BuiltInBlocks.PlaceInArHeightField, "a stale option reads the default");
        }

        [Test]
        public void KnowledgeCheck_EachLook_DrawsOnlyTheRowFieldsItUses_AndANamelessBlockUsesTheLibrarysLook()
        {
            var kind = BuiltInBlocks.KnowledgeCheck;
            var row = new BlockItemData();
            string[] options = { "option_1", "option_2", "option_3", "option_4" };
            string[] pictures = { "image_1", "image_2", "image_3", "image_4" };
            string q = BuiltInBlocks.KnowledgeCheckQuestionField, right = BuiltInBlocks.KnowledgeCheckCorrectField,
                isTrue = BuiltInBlocks.KnowledgeCheckIsTrueField, why = BuiltInBlocks.KnowledgeCheckExplanationField;

            CollectionAssert.AreEqual(new[] { q }.Concat(options).Concat(new[] { right, why }),
                ShownSubFields(kind, BuiltInBlocks.KnowledgeCheckQuestionsField, row, Block(kind.Key, BuiltInBlocks.KnowledgeCheckMultipleChoice), null),
                "Multiple Choice: the question, four options, the right one, the explanation (7)");
            CollectionAssert.AreEqual(new[] { q, isTrue, why },
                ShownSubFields(kind, BuiltInBlocks.KnowledgeCheckQuestionsField, row, Block(kind.Key, BuiltInBlocks.KnowledgeCheckTrueFalseSwipe), null),
                "True / False Swipe: the statement, whether it is true, the explanation (3)");
            CollectionAssert.AreEqual(new[] { q }.Concat(options).Concat(pictures).Concat(new[] { right, why }),
                ShownSubFields(kind, BuiltInBlocks.KnowledgeCheckQuestionsField, row, Block(kind.Key, BuiltInBlocks.KnowledgeCheckImageChoice), null),
                "Image Choice: the options as captions AND their pictures (11)");

            var wall = LibraryWith(kind.Key, BuiltInBlocks.KnowledgeCheckTrueFalseSwipe);
            CollectionAssert.AreEqual(new[] { q, isTrue, why }, ShownSubFields(kind, BuiltInBlocks.KnowledgeCheckQuestionsField, row, Block(kind.Key), wall),
                "a block with no look of its own is drawn in the Block Library's default look");
            CollectionAssert.AreEqual(new[] { q, isTrue, why }, ShownSubFields(kind, BuiltInBlocks.KnowledgeCheckQuestionsField, row, Block(kind.Key, "flashcards"), wall),
                "a look the kind lacks reads the default too");
            CollectionAssert.AreEqual(kind.Fields.Select(f => f.Key), ShownFields(kind, Block(kind.Key, BuiltInBlocks.KnowledgeCheckTrueFalseSwipe), null));
        }

        [Test]
        public void Dialogue_ChoiceAndReplyNPlusOne_AppearOnlyOnceChoiceNHasWords_InAnyLanguage()
        {
            var kind = BuiltInBlocks.Dialogue;
            var block = Block(kind.Key);
            string[] Shown(BlockItemData row) => ShownSubFields(kind, BuiltInBlocks.DialogueLinesField, row, block, null);
            string speaker = BuiltInBlocks.DialogueSpeakerField, line = BuiltInBlocks.DialogueTextField;

            CollectionAssert.AreEqual(new[] { speaker, line, "choice_1", "reply_1" }, Shown(new BlockItemData()), "a plain line: one Choice, one Reply");
            CollectionAssert.AreEqual(new[] { speaker, line, "choice_1", "choice_2", "reply_1", "reply_2" }, Shown(RowWithText(("choice_1", "pt", "Sim"))),
                "Choice 1 has words (Portuguese only is enough): Choice 2 and Reply 2 appear");
            CollectionAssert.AreEqual(new[] { speaker, line, "choice_1", "choice_2", "choice_3", "reply_1", "reply_2", "reply_3" },
                Shown(RowWithText(("choice_1", "en", "Yes"), ("choice_2", "en", "No"))), "all three once Choice 2 has words");
            CollectionAssert.AreEqual(new[] { speaker, line, "choice_1", "reply_1" }, Shown(RowWithText(("choice_1", "en", "   "))),
                "blank words are no words");
        }

        [Test]
        public void Header_EachLook_DrawsItsOwnFields_AndNoOther()
        {
            var kind = BuiltInBlocks.Header;
            string title = BlockStackBuilder.HeaderTitleField, subtitle = BlockStackBuilder.HeaderSubtitleField, eyebrow = BuiltInBlocks.HeaderEyebrowField,
                picture = BuiltInBlocks.HeaderImageField, heading = BlockKindDefinition.HeadingField,
                words = BuiltInBlocks.HeaderWordsOnPictureField, spread = BuiltInBlocks.HeaderToneSpreadField, depth = BuiltInBlocks.HeaderScrollDepthField;
            var expected = new Dictionary<string, string[]>
            {
                [BuiltInBlocks.HeaderCompact] = new[] { heading, title },
                [BuiltInBlocks.HeaderTextOnly] = new[] { heading, title, eyebrow, subtitle, depth },
                [BuiltInBlocks.HeaderImageParallax] = new[] { heading, title, eyebrow, subtitle, picture, BuiltInBlocks.HeaderHeroMotionField, depth, words, spread },
                [BuiltInBlocks.HeaderSplitThenNow] = new[] { heading, title, eyebrow, subtitle, picture, depth, words, spread, BuiltInBlocks.HeaderSecondImageField },
                [BuiltInBlocks.HeaderSpotlightCrop] = new[] { heading, title, eyebrow, subtitle, picture, depth, words, spread, BuiltInBlocks.HeaderFocusXField, BuiltInBlocks.HeaderFocusYField, BuiltInBlocks.HeaderZoomField },
                [BuiltInBlocks.HeaderVideoLoop] = new[] { heading, title, eyebrow, subtitle, picture, depth, words, spread, BuiltInBlocks.HeaderLoopClipField },
                [BuiltInBlocks.HeaderModelTurntable] = new[] { heading, title, eyebrow, subtitle, picture, depth, words, spread, BuiltInBlocks.HeaderModelField },
            };
            CollectionAssert.AreEquivalent(kind.Variants, expected.Keys, "every look is checked");
            foreach (var pair in expected)
                CollectionAssert.AreEqual(pair.Value, ShownFields(kind, Block(kind.Key, pair.Key), null), pair.Key);
        }

        [Test]
        public void JudgingVisibility_NeverChangesTheBlock()
        {
            var block = Block(BuiltInBlocks.PlaceInArKind);
            block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.PlaceInArHeightField, number = 80f });
            string before = UnityEngine.JsonUtility.ToJson(block);
            ShownFields(BuiltInBlocks.PlaceInAr, block, LibraryWith(BuiltInBlocks.PlaceInArKind));
            Assert.AreEqual(before, UnityEngine.JsonUtility.ToJson(block), "a hidden Height keeps its 80 cm");
        }

        [Test]
        public void TheDisplayPopup_IsOfferedOnlyByKindsWithTwoDisplaysOrMore()
        {
            var offering = BlockRegistry.Shared.All.Where(POIEditorToolWindow.CardBlockOffersDisplayChoice).Select(k => k.Key).ToList();
            var expected = BlockRegistry.Shared.All.Where(k => k.Key != BuiltInBlocks.HeaderKind).Select(k => k.Key).ToList();
            CollectionAssert.AreEquivalent(expected, offering, "every kind but the header (inline / expandable, + takeover on the teaser kinds)");
            Assert.IsFalse(POIEditorToolWindow.CardBlockOffersDisplayChoice(BuiltInBlocks.Header), "the pinned title has one display");
            CollectionAssert.AreEqual(new[] { "Inline", "Expandable", "Takeover" },
                new[] { CardOptions.DisplayInline, CardOptions.DisplayExpandable, CardOptions.DisplayTakeover }.Select(POIEditorToolWindow.CardBlockDisplayLabel), "the popup names its options, never their ids");
        }

        [Test]
        public void BlockRegistryValidate_RefusesACondition_ThatNamesALookAFieldOrAnOptionTheKindDoesNotHave()
        {
            BlockKindDefinition KindWith(params BlockFieldDefinition[] fields) => new()
            {
                Key = "k", Family = "about", Format = CardOptions.FormatRead, IconKey = CardIconKeys.Info, DisplayName = "K", Help = "h", Variants = new[] { "one", "two" }, DefaultVariant = "one",
                DisplayModes = new[] { CardOptions.DisplayInline }, Fields = fields,
            };
            var mode = new BlockFieldDefinition { Key = "mode", Type = BlockFieldType.Choice, Options = new[] { "a", "b" } };
            var words = new BlockFieldDefinition { Key = "words", Type = BlockFieldType.LocalizedText };
            BlockFieldDefinition Shown(FieldShownWhen when) => new() { Key = "x", Type = BlockFieldType.Number, ShownWhen = when };

            Assert.IsNull(BlockRegistry.Validate(KindWith(mode, words, Shown(FieldShownWhen.Looks("two")))), "a real look");
            Assert.IsNull(BlockRegistry.Validate(KindWith(mode, words, Shown(FieldShownWhen.Choice("mode", "b")))), "a real option");
            Assert.IsNull(BlockRegistry.Validate(KindWith(mode, words, Shown(FieldShownWhen.Filled("words")))), "a real text field");

            StringAssert.Contains("not one of the kind's looks", BlockRegistry.Validate(KindWith(mode, Shown(FieldShownWhen.Looks("three")))));
            StringAssert.Contains("not one of its options", BlockRegistry.Validate(KindWith(mode, Shown(FieldShownWhen.Choice("mode", "c")))));
            StringAssert.Contains("not a Choice field", BlockRegistry.Validate(KindWith(words, Shown(FieldShownWhen.Choice("words", "a")))));
            StringAssert.Contains("not a text field", BlockRegistry.Validate(KindWith(mode, Shown(FieldShownWhen.Filled("mode")))));
            StringAssert.Contains("not another field beside it", BlockRegistry.Validate(KindWith(mode, Shown(FieldShownWhen.Filled("missing")))));
            StringAssert.Contains("not another field beside it", BlockRegistry.Validate(KindWith(new BlockFieldDefinition
                { Key = "self", Type = BlockFieldType.LocalizedText, ShownWhen = FieldShownWhen.Filled("self") })), "never itself");
            var rows = new BlockFieldDefinition { Key = "rows", Type = BlockFieldType.Items, ItemFields = new[] { Shown(FieldShownWhen.Filled("words")) } };
            StringAssert.Contains("not another field beside it", BlockRegistry.Validate(KindWith(words, rows)));
            foreach (var kind in BlockRegistry.Shared.All) Assert.IsNull(BlockRegistry.Validate(kind), kind.Key);
        }
    }
}
