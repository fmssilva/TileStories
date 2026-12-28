// Phase A promises of the play family: knowledge_check, poll, collect.
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

namespace TileStories.Tests
{
    public partial class CardGalleryTests
    {

        private static string MarkOf(KnowledgeCheckBlockView.Choice choice) =>
            CardTestInput.IsSeen(choice.Mark, choice.Button) && choice.Mark.worldBound.width > 4f ? choice.Mark.Key : null;

        private static void AssertMarks(KnowledgeCheckBlockView quiz, int wrongChoice, int rightChoice)
        {
            for (int i = 0; i < quiz.Choices.Count; i++)
            {
                string expected = i == rightChoice ? "check" : i == wrongChoice ? "close" : null;
                Assert.AreEqual(expected, MarkOf(quiz.Choices[i]), "choice " + i + " carries its own mark, as an element and not only a class");
            }
            Assert.IsTrue(CardTestInput.IsShown(quiz.VerdictMark, quiz.Result), "the verdict has its icon");
            Assert.AreEqual(wrongChoice >= 0 ? "close" : "check", quiz.VerdictMark.Key, "a tick before a right verdict, a cross before a wrong one");
            Assert.Less(quiz.VerdictMark.worldBound.xMax, quiz.Verdict.worldBound.xMin + 1f, "the icon comes before the words");
        }

        private static void AssertPlainPrompt(KnowledgeCheckBlockView quiz)
        {
            Assert.AreEqual(0f, quiz.Stage.resolvedStyle.borderTopWidth, "no border round the question");
            Assert.AreEqual(0f, quiz.Stage.resolvedStyle.backgroundColor.a, 0.001f, "no box behind the question");
            Assert.AreEqual(0f, quiz.Stage.resolvedStyle.paddingLeft, "no card padding");
        }

        [UnityTest]
        public IEnumerator KnowledgeCheck_MultipleChoice_AWrongTapSaysActually_ExplainsMarksTheRightOne_IsRemembered_AndNeverRetried()
        {
            const string entry = "knowledge_check_multiple_choice_short";
            KnowledgeCheckBlockView quiz = null;
            yield return ShowBlock(entry, v => quiz = (KnowledgeCheckBlockView)v);
            Assert.AreEqual(1, quiz.Count);
            Assert.AreEqual(CardGalleryDefinitions.KeepQuestion, quiz.Prompt.text);
            CollectionAssert.AreEqual(new[] { "The curtain wall", "The keep", "The gatehouse" }, quiz.Choices.Select(c => c.Text.text).ToList());
            Assert.IsFalse(quiz.Answered, "a fresh visitor: nothing answered");
            Assert.IsFalse(CardTestInput.IsShown(quiz.Result, quiz.Root), "no verdict before an answer");
            Assert.IsFalse(CardTestInput.IsShown(quiz.Counter, quiz.Root), "one question: no 'Question 1 of 1'");
            Assert.IsFalse(CardTestInput.IsShown(quiz.Nav, quiz.Root), "one question: no Previous / Next");
            foreach (var choice in quiz.Choices)
                Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(choice.Button.worldBound.width, choice.Button.worldBound.height), "each choice is a tap target >= 44 px");

            yield return ScrollAndTap(quiz.Choices[0].Button);
            Assert.AreEqual(0, quiz.Chosen);
            Assert.AreEqual("Actually...", quiz.Verdict.text, "a gentle correction, no 'Wrong!'");
            Assert.AreEqual(CardGalleryDefinitions.KeepExplanation, quiz.Explanation.text);
            Assert.IsTrue(CardTestInput.IsShown(quiz.Result, quiz.Root));
            Assert.IsTrue(quiz.Choices[0].Button.ClassListContains(TsChoice.Block + "__opt--wrong"), "the tapped one is marked wrong");
            Assert.IsTrue(quiz.Choices[1].Button.ClassListContains(TsChoice.Block + "__opt--right"), "the right one is shown");
            Assert.IsFalse(quiz.Choices[2].Button.ClassListContains(TsChoice.Block + "__opt--wrong") || quiz.Choices[2].Button.ClassListContains(TsChoice.Block + "__opt--right"));
            Assert.AreNotEqual(MarkOf(quiz.Choices[0]), MarkOf(quiz.Choices[1]), "wrong and right are told apart by more than a class name: a cross, a tick");
            AssertMarks(quiz, wrongChoice: 0, rightChoice: 1);
            AssertPlainPrompt(quiz);
            Assert.GreaterOrEqual(CardTestInput.Contrast(quiz.Explanation.resolvedStyle.color, CardTestInput.EffectiveBackground(quiz.Explanation)),
                UIAccessibility.MinRatioNormalText, "the explanation reads");
            Assert.AreEqual(0, _harness.State.Answer(entry, CardGalleryDefinitions.QuizBlockKey, 0), "remembered under the POI, the block and the question's row");
            Assert.IsTrue(_harness.StateStore.TryGet(StateKeyOf(entry), out string stored));
            Assert.AreEqual("0", stored);
            yield return Render("Card_knowledge_check_multiple_choice_wrong");

            yield return ScrollAndTap(quiz.Choices[1].Button);
            Assert.AreEqual(0, quiz.Chosen, "the first answer stands");
            Assert.AreEqual("Actually...", quiz.Verdict.text);
            Assert.AreEqual(0, _harness.State.Answer(entry, CardGalleryDefinitions.QuizBlockKey, 0));

            yield return ShowBlock(entry, v => quiz = (KnowledgeCheckBlockView)v);
            Assert.AreEqual(0, quiz.Chosen, "remembered across a rebind");
            Assert.IsTrue(CardTestInput.IsShown(quiz.Result, quiz.Root));
            Assert.AreEqual("Actually...", quiz.Verdict.text);
            Assert.IsTrue(quiz.Choices[1].Button.ClassListContains(TsChoice.Block + "__opt--right"));
        }

        [UnityTest]
        public IEnumerator KnowledgeCheck_ARightTapConfirms_SeveralQuestionsMoveWithPreviousNext_AndItReopensAtTheFirstUnanswered()
        {
            const string entry = "knowledge_check_multiple_choice_long";
            KnowledgeCheckBlockView quiz = null;
            yield return ShowBlock(entry, v => quiz = (KnowledgeCheckBlockView)v);
            Assert.AreEqual(3, quiz.Count);
            Assert.AreEqual("Question 1 of 3", quiz.Counter.text, "the counter from the card strings");
            Assert.AreEqual(Visibility.Hidden, quiz.Previous.resolvedStyle.visibility, "nothing before the first question");
            Assert.AreEqual("Next question", quiz.Next.Words);
            Assert.AreEqual(3, quiz.Choices.Count);

            yield return ScrollAndTap(quiz.Choices[1].Button);
            Assert.AreEqual(1, quiz.Chosen);
            Assert.AreEqual("Correct!", quiz.Verdict.text);
            StringAssert.StartsWith("The keep is the strongest tower of a castle.", quiz.Explanation.text);
            Assert.IsTrue(quiz.Choices[1].Button.ClassListContains(TsChoice.Block + "__opt--right"));
            Assert.IsFalse(quiz.Choices.Any(c => c.Button.ClassListContains(TsChoice.Block + "__opt--wrong")), "nothing wrong to show");
            AssertMarks(quiz, wrongChoice: -1, rightChoice: 1);
            AssertPlainPrompt(quiz);
            yield return Render("Card_knowledge_check_multiple_choice_correct");

            yield return ScrollAndTap(quiz.Next);
            Assert.AreEqual(1, quiz.Index);
            Assert.AreEqual("Question 2 of 3", quiz.Counter.text);
            Assert.AreEqual(4, quiz.Choices.Count);
            Assert.IsFalse(quiz.Answered);
            yield return ScrollAndTap(quiz.Choices[0].Button);
            Assert.AreEqual("Actually...", quiz.Verdict.text);
            Assert.AreEqual(2, quiz.Choices.Count(c => c.Button.ClassListContains(TsChoice.Block + "__opt--wrong") || c.Button.ClassListContains(TsChoice.Block + "__opt--right")),
                "one wrong, one right");
            yield return ScrollAndTap(quiz.Previous);
            Assert.AreEqual(0, quiz.Index);
            Assert.AreEqual(1, quiz.Chosen, "question 1 still shows its own answer");
            Assert.AreEqual("Correct!", quiz.Verdict.text);

            yield return ShowBlock(entry, v => quiz = (KnowledgeCheckBlockView)v);
            Assert.AreEqual(2, quiz.Index, "questions 1 and 2 are answered: it opens on the third");
            Assert.AreEqual("Question 3 of 3", quiz.Counter.text);
            Assert.IsFalse(quiz.Answered);
            Assert.AreEqual(Visibility.Hidden, quiz.Next.resolvedStyle.visibility, "nothing after the last question");
            Assert.AreEqual(2, _harness.StateStore.Keys.Count(k => k.Contains(".answer-")), "two answers stored, one per question row");
        }

        [UnityTest]
        public IEnumerator KnowledgeCheck_TrueFalse_ARealSwipeRightIsTrue_LeftIsFalse_ShortOrVerticalDragsDoNothing_TheButtonsWorkToo()
        {
            const string entry = "knowledge_check_true_false_swipe_short";
            KnowledgeCheckBlockView quiz = null;
            yield return ShowBlock(entry, v => quiz = (KnowledgeCheckBlockView)v);
            Assert.AreEqual(CardGalleryDefinitions.CurtainStatement, quiz.Prompt.text);
            Assert.AreEqual("Swipe right for true, left for false", quiz.SwipeHint.text);
            Assert.IsTrue(CardTestInput.IsShown(quiz.SwipeHint, quiz.Root));
            CollectionAssert.AreEqual(new[] { "True", "False" }, quiz.Choices.Select(c => c.Text.text).ToList(), "the two fixed choices, from the card strings");
            Rect stage = quiz.Stage.worldBound;
            Vector2 centre = stage.center;

            yield return CardTestInput.DragFrom(quiz.Root.panel, centre, new Vector2(stage.width * 0.1f, 0f));
            Assert.IsFalse(quiz.Answered, "a short drag is not a swipe");
            Assert.AreEqual(0f, quiz.Stage.resolvedStyle.translate.x, 0.01f, "the card came back");
            yield return CardTestInput.DragFrom(quiz.Root.panel, centre, new Vector2(0f, 90f));
            Assert.IsFalse(quiz.Answered, "a vertical drag is not a swipe");
            Assert.IsFalse(quiz.IsSwiping, "the pointer was let go");

            yield return CardTestInput.DragFrom(quiz.Root.panel, centre, new Vector2(stage.width * 0.5f, 6f));
            yield return null;
            Assert.AreEqual(KnowledgeCheckRule.ChoiceTrue, quiz.Chosen, "a real swipe right answered True");
            Assert.AreEqual("Correct!", quiz.Verdict.text);
            AssertMarks(quiz, wrongChoice: -1, rightChoice: KnowledgeCheckRule.ChoiceTrue);
            Assert.AreEqual(CardGalleryDefinitions.CurtainExplanation, quiz.Explanation.text);
            Assert.AreEqual(0f, quiz.Stage.resolvedStyle.translate.x, 0.01f, "the card came back after the swipe");
            Assert.IsFalse(CardTestInput.IsShown(quiz.SwipeHint, quiz.Root), "no hint once answered");
            Assert.AreEqual(0, _harness.State.Answer(entry, CardGalleryDefinitions.QuizBlockKey, 0));
            yield return Render("Card_knowledge_check_true_false_swipe_correct");

            yield return CardTestInput.DragFrom(quiz.Root.panel, centre, new Vector2(-stage.width * 0.5f, 0f));
            Assert.AreEqual(KnowledgeCheckRule.ChoiceTrue, quiz.Chosen, "no retry");

            yield return ShowBlock("knowledge_check_true_false_swipe_long", v => quiz = (KnowledgeCheckBlockView)v);
            stage = quiz.Stage.worldBound;
            yield return CardTestInput.DragFrom(quiz.Root.panel, stage.center, new Vector2(-stage.width * 0.5f, -4f));
            yield return null;
            Assert.AreEqual(KnowledgeCheckRule.ChoiceFalse, quiz.Chosen, "a real swipe left answered False");
            Assert.AreEqual("Correct!", quiz.Verdict.text, "the statement is false: swiping left is right");

            yield return ScrollAndTap(quiz.Next);
            Assert.AreEqual("Question 2 of 3", quiz.Counter.text);
            yield return ScrollAndTap(quiz.Choices[KnowledgeCheckRule.ChoiceFalse].Button);
            Assert.AreEqual(KnowledgeCheckRule.ChoiceFalse, quiz.Chosen);
            Assert.AreEqual("Actually...", quiz.Verdict.text);
            Assert.IsTrue(quiz.Choices[KnowledgeCheckRule.ChoiceTrue].Button.ClassListContains(TsChoice.Block + "__opt--right"), "True is shown as the right one");
            AssertMarks(quiz, wrongChoice: KnowledgeCheckRule.ChoiceFalse, rightChoice: KnowledgeCheckRule.ChoiceTrue);
            Assert.AreSame(quiz.Stage, quiz.Card.parent, "the swipe look keeps its statement card (what a swipe moves), a kit panel");
            Assert.IsTrue(quiz.Card.Contains(quiz.Prompt), "...holding the statement");
            yield return Render("Card_knowledge_check_true_false_swipe_wrong");
        }

        [UnityTest]
        public IEnumerator KnowledgeCheck_ImageChoice_PicturesAreTheChoices_ARealTapAnswers_AndEveryPictureIsGivenBack()
        {
            const string entry = "knowledge_check_image_choice_short";
            KnowledgeCheckBlockView quiz = null;
            yield return ShowBlock(entry, v => quiz = (KnowledgeCheckBlockView)v);
            Assert.AreEqual(2, quiz.Choices.Count);
            Assert.AreEqual("before.png", quiz.Choices[0].Image.Path, "the first choice is the first picture");
            Assert.IsNotNull(quiz.Choices[0].Image.Texture, "and it loaded");
            Assert.AreEqual("after.png", quiz.Choices[1].Image.Path);
            CollectionAssert.AreEqual(new[] { "Before", "After" }, quiz.Choices.Select(c => c.Text.text).ToList(), "the captions");
            Assert.AreEqual(1, _harness.Media.RefCount("before.png"));
            Assert.Greater(quiz.Choices[0].Image.Root.worldBound.height, 40f, "a picture, not a text button");

            yield return ScrollAndTap(quiz.Choices[1].Button);
            Assert.AreEqual(1, quiz.Chosen);
            Assert.AreEqual("Actually...", quiz.Verdict.text);
            Assert.AreEqual(CardGalleryDefinitions.PanelExplanation, quiz.Explanation.text);
            Assert.IsTrue(quiz.Choices[0].Button.ClassListContains(TsChoice.Block + "__opt--right"), "the right picture is framed");
            Assert.IsTrue(quiz.Choices[1].Button.ClassListContains(TsChoice.Block + "__opt--wrong"));
            AssertMarks(quiz, wrongChoice: 1, rightChoice: 0);
            AssertPlainPrompt(quiz);
            yield return Render("Card_knowledge_check_image_choice_wrong");

            _harness.Sheet.Hide();
            yield return null;
            Assert.AreEqual(0, _harness.Media.HeldCount, "a closed card holds no picture");

            yield return ShowBlock("knowledge_check_image_choice_long", v => quiz = (KnowledgeCheckBlockView)v);
            Assert.AreEqual(4, quiz.Choices.Count);
            yield return ScrollAndTap(quiz.Choices[2].Button);
            Assert.AreEqual("Correct!", quiz.Verdict.text);
            yield return Render("Card_knowledge_check_image_choice_correct");
        }

        [UnityTest]
        public IEnumerator KnowledgeCheck_RowsTheLookCannotShow_AreLeftOut_ForEveryLook()
        {
            foreach (string variant in BuiltInBlocks.KnowledgeCheck.Variants)
            {
                KnowledgeCheckBlockView quiz = null;
                yield return ShowBlock("knowledge_check_" + variant + "_partial", v => quiz = (KnowledgeCheckBlockView)v);
                Assert.AreEqual(1, quiz.Count, variant + ": only the complete question is shown");
                Assert.AreEqual("Complete question.", quiz.Prompt.text, variant);
                Assert.IsFalse(CardTestInput.IsShown(quiz.Nav, quiz.Root), variant + ": one question left, no Previous / Next");
            }
        }

        [UnityTest]
        public IEnumerator KnowledgeCheck_ShowAfterReading_StaysHiddenUntilARealWheelReachesTheEnd_ThenStays_AndACardThatFitsShowsItAtOnce()
        {
            var wall = CardGalleryDefinitions.Taxonomy();
            var poi = CardGalleryDefinitions.GatedKnowledgePoi(longText: true);
            _harness.ShowPoi(poi, wall, null, SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle();
            var stack = _harness.Sheet.Stack;
            var quiz = stack.BoundViews.OfType<KnowledgeCheckBlockView>().Single();
            var slot = stack.SlotOf(quiz);
            Assert.AreEqual(DisplayStyle.None, slot.resolvedStyle.display, "hidden while the card is unread (its heading and gap with it)");
            Assert.IsFalse(stack.ContentSeen);
            Assert.IsFalse(_harness.State.Seen(poi.id, CardGalleryDefinitions.GatedQuizBlockKey));
            Assert.Greater(stack.Scroll.contentContainer.layout.height, stack.Scroll.contentViewport.layout.height, "precondition: the long card scrolls");

            float rangeBeforeTheLastNotch = 0f;
            for (int notch = 0; notch < 60 && !stack.ContentSeen; notch++)
            {
                Assert.AreEqual(DisplayStyle.None, slot.resolvedStyle.display, "unread: the question is still hidden (notch " + notch + ")");
                rangeBeforeTheLastNotch = stack.Scroll.contentContainer.layout.height - stack.Scroll.contentViewport.layout.height;
                yield return CardTestInput.Wheel(stack.Scroll, 2f);
            }
            Assert.IsTrue(stack.ContentSeen, "the wheel got to the end");
            Assert.GreaterOrEqual(stack.Scroll.scrollOffset.y, rangeBeforeTheLastNotch - ContentSeenRule.EndTolerance - 1f, "it appeared at the end of the unread card");
            Assert.AreNotEqual(DisplayStyle.None, slot.resolvedStyle.display, "the question appeared");
            Assert.IsTrue(_harness.State.Seen(poi.id, CardGalleryDefinitions.GatedQuizBlockKey), "the reveal is remembered");
            yield return CardTestInput.Wheel(stack.Scroll, -3f);
            Assert.AreNotEqual(DisplayStyle.None, slot.resolvedStyle.display, "once revealed it stays, whichever way the card is scrolled");

            _harness.ShowPoi(CardGalleryDefinitions.GatedKnowledgePoi(longText: true), CardGalleryDefinitions.Taxonomy(), null, SheetStopRule.Stop.Half);
            yield return CardTestInput.Settle();
            stack = _harness.Sheet.Stack;
            quiz = stack.BoundViews.OfType<KnowledgeCheckBlockView>().Single();
            Assert.AreNotEqual(DisplayStyle.None, stack.SlotOf(quiz).resolvedStyle.display, "a visitor who read it once meets the question at once");
            Assert.IsFalse(stack.ContentSeen, "...although this time nothing has been scrolled");

            _harness.State.ResetAll();
            var shortPoi = CardGalleryDefinitions.GatedKnowledgePoi(longText: false);
            _harness.ShowPoi(shortPoi, CardGalleryDefinitions.Taxonomy(), null, SheetStopRule.Stop.Full);
            yield return CardTestInput.Settle();
            stack = _harness.Sheet.Stack;
            quiz = stack.BoundViews.OfType<KnowledgeCheckBlockView>().Single();
            Assert.IsTrue(stack.ContentSeen, "everything fits: nothing left to read");
            Assert.AreNotEqual(DisplayStyle.None, stack.SlotOf(quiz).resolvedStyle.display);

            _harness.State.ResetAll();
            _harness.ShowPoi(CardGalleryDefinitions.GatedKnowledgePoi(longText: false), CardGalleryDefinitions.Taxonomy(), null, SheetStopRule.Stop.Peek);
            yield return CardTestInput.Settle();
            stack = _harness.Sheet.Stack;
            Assert.IsFalse(stack.ContentSeen, "peek: the content is not on screen (viewport " + stack.Scroll.contentViewport.layout.height + ", content "
                + stack.Scroll.contentContainer.layout.height + ", offset " + stack.Scroll.scrollOffset.y + ", sheet " + _harness.Sheet.Root.layout.height
                + " at " + _harness.Sheet.Stop + ")");
            Assert.AreEqual(DisplayStyle.None, stack.SlotOf(stack.BoundViews.OfType<KnowledgeCheckBlockView>().Single()).resolvedStyle.display);
        }

        private sealed class FakePollResults : IPollResults
        {
            public System.Collections.Generic.IReadOnlyList<int> Counts;
            public bool TryGet(string wallId, string poiId, string blockKey, out System.Collections.Generic.IReadOnlyList<int> votesPerRow)
            {
                votesPerRow = Counts;
                return Counts != null;
            }
        }

        private static string PollKeyOf(string entry) => "ts.card.gallery." + entry + "." + CardGalleryDefinitions.QuizBlockKey + ".poll";

        private static System.Collections.Generic.List<string> ShownPercents(VisualElement root) =>
            root.Query<Label>().ToList().Where(l => CardTestInput.IsShown(l, root) && l.text.Contains("%")).Select(l => l.text).ToList();

        [UnityTest]
        public IEnumerator Poll_ARealTapVotes_ShowsYourChoiceAndAThankYou_NeverAPercentage_OneEvent_Remembered_AndFinal()
        {
            var events = new RecordingEvents();
            _harness.Events = events;
            const string entry = "poll_bars_short";
            PollBlockView poll = null;
            yield return ShowBlock(entry, v => poll = (PollBlockView)v);
            Assert.AreEqual(CardGalleryDefinitions.PollQuestion, poll.Question.text);
            CollectionAssert.AreEqual(CardGalleryDefinitions.PollShortOptions, poll.Options.Select(o => o.Text.text).ToList());
            Assert.AreEqual(-1, poll.Voted, "a fresh visitor: no vote");
            Assert.IsFalse(CardTestInput.IsShown(poll.Thanks, poll.Root), "no thank-you before a vote");
            foreach (var option in poll.Options)
            {
                Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(option.Button.worldBound.width, option.Button.worldBound.height), "an option is a tap target >= 44 px");
                Assert.IsFalse(CardTestInput.IsSeen(option.Mark, option.Button), "no tick before a vote");
            }
            yield return Render("Card_poll_bars_open");

            yield return ScrollAndTap(poll.Options[1].Button);
            Assert.AreEqual(1, poll.Voted);
            Assert.IsTrue(CardTestInput.IsSeen(poll.Options[1].Mark, poll.Options[1].Button) && poll.Options[1].Mark.worldBound.width > 4f, "the picked option carries a tick ELEMENT");
            Assert.AreEqual("check", poll.Options[1].Mark.Key);
            Assert.IsTrue(CardTestInput.IsShown(poll.Options[1].Caption, poll.Options[1].Button));
            Assert.AreEqual("Your choice", poll.Options[1].Caption.text, "the caption, from the card strings");
            Assert.IsFalse(poll.Options[0].Caption != null || CardTestInput.IsSeen(poll.Options[2].Mark, poll.Options[2].Button), "only the picked option is marked");
            Assert.IsTrue(CardTestInput.IsShown(poll.Thanks, poll.Root));
            Assert.AreEqual("Thank you for voting", poll.Thanks.text);
            Assert.IsFalse(poll.ResultsShown, "no results without an IPollResults that has some");
            CollectionAssert.IsEmpty(ShownPercents(poll.Root), "no invented percentages");
            Assert.IsFalse(poll.Options.Any(o => o.Fill != null), "no results bar");
            Assert.GreaterOrEqual(CardTestInput.Contrast(poll.Options[1].Caption.resolvedStyle.color, CardTestInput.EffectiveBackground(poll.Options[1].Caption)),
                UIAccessibility.MinRatioNormalText, "Your choice reads");
            Assert.AreEqual(1, events.Raised.Count);
            var raised = events.Raised[0];
            Assert.AreEqual(CardEventKinds.Poll, raised.Kind);
            Assert.AreEqual("gallery", raised.WallId);
            Assert.AreEqual(entry, raised.PoiId);
            Assert.AreEqual(CardGalleryDefinitions.QuizBlockKey, raised.BlockKey);
            Assert.AreEqual("bars", raised.Variant);
            Assert.AreEqual("2", raised.Value, "the option's row number counted from 1");
            Assert.AreEqual(1, _harness.State.PollVote(entry, CardGalleryDefinitions.QuizBlockKey), "remembered under the POI, the block and the authored row");
            Assert.IsTrue(_harness.StateStore.TryGet(PollKeyOf(entry), out string stored));
            Assert.AreEqual("1", stored);
            yield return Render("Card_poll_bars_voted");

            yield return ScrollAndTap(poll.Options[0].Button);
            Assert.AreEqual(1, poll.Voted);
            Assert.AreEqual(1, events.Raised.Count, "no second event");

            yield return ShowBlock(entry, v => poll = (PollBlockView)v);
            Assert.AreEqual(1, poll.Voted, "remembered across a rebind");
            Assert.IsTrue(CardTestInput.IsSeen(poll.Options[1].Mark, poll.Options[1].Button));
            Assert.IsTrue(CardTestInput.IsShown(poll.Thanks, poll.Root));
            Assert.AreEqual(1, events.Raised.Count, "showing a remembered vote reports nothing");

            yield return ShowBlock("poll_bars_partial", v => poll = (PollBlockView)v);
            CollectionAssert.AreEqual(new[] { "The arcade", "The river gate" }, poll.Options.Select(o => o.Text.text).ToList());
            yield return ScrollAndTap(poll.Options[1].Button);
            Assert.AreEqual(2, _harness.State.PollVote("poll_bars_partial", CardGalleryDefinitions.QuizBlockKey), "the second SHOWN option is authored row 2");
            Assert.AreEqual("3", events.Raised[1].Value);
            _harness.State.SetPollVote("poll_bars_short", CardGalleryDefinitions.QuizBlockKey, 5);
            yield return ShowBlock("poll_bars_short", v => poll = (PollBlockView)v);
            Assert.AreEqual(-1, poll.Voted, "there is no option 6 in a poll of three");
        }

        [UnityTest]
        public IEnumerator Poll_TheResultsSeam_DrawsBarsAndSharesOnlyFromWhatAnIPollResultsGives_AfterTheVote()
        {
            var results = new FakePollResults { Counts = new[] { 1, 3, 0 } };
            var withResults = new CardServices();
            withResults.Add<IPollResults>(results);
            _harness.Services = withResults;
            PollBlockView poll = null;
            yield return ShowBlock("poll_bars_short", v => poll = (PollBlockView)v);
            Assert.IsFalse(poll.ResultsShown, "results wait for the visitor's own vote");
            yield return ScrollAndTap(poll.Options[0].Button);
            Assert.IsTrue(poll.ResultsShown, "the seam had numbers: the bars show");
            CollectionAssert.AreEqual(new[] { "25%", "75%", "0%" }, poll.Options.Select(o => o.Percent.text).ToList(),
                "1, 3 and 0 votes of 4 are 25, 75 and 0 percent (counts are per authored row)");
            float first = poll.Options[0].Fill.resolvedStyle.width;
            float second = poll.Options[1].Fill.resolvedStyle.width;
            Assert.Greater(first, 4f, "a bar with a real width");
            Assert.AreEqual(3f, second / first, 0.05f, "the bars are drawn in proportion: 75 to 25");
            Assert.AreEqual(0f, poll.Options[2].Fill.resolvedStyle.width, 0.5f, "no votes: no bar");
            yield return Render("Card_poll_bars_with_results");

            _harness.Services = new CardServices();
            yield return ShowBlock("poll_bars_short", v => poll = (PollBlockView)v);
            Assert.IsFalse(poll.ResultsShown);
            CollectionAssert.IsEmpty(ShownPercents(poll.Root), "no data: no percentage");
        }

        [UnityTest]
        public IEnumerator Collect_ARealTapAddsTheItem_TheCountIsReadFromTheWallsConfig_ItPersists_AndReportsOneEvent()
        {
            var events = new RecordingEvents();
            _harness.Events = events;
            const string entry = "collect_add_to_story_short";
            CollectBlockView collect = null;
            _harness.State.SetCollected("collect_1", "block_9");
            yield return ShowBlock(entry, v => collect = (CollectBlockView)v);
            Assert.AreEqual(CardGalleryDefinitions.CollectSeries, collect.Series.text);
            Assert.AreEqual(CardGalleryDefinitions.CollectItem, collect.ItemName.text);
            Assert.AreEqual(4, collect.Total, "the shown point + the three more collectables the fabricated wall holds: counted from the config");
            Assert.AreEqual(1, collect.Have);
            Assert.AreEqual("1 of 4 collected", collect.Progress.text, "the card strings' words");
            Assert.IsFalse(collect.IsCollected);
            Assert.AreEqual("Add to my story", collect.AddLabel.text);
            Assert.IsFalse(collect.StampStar.Filled, "the stamp's star is an outline until collected");
            Assert.IsTrue(UIAccessibility.MeetsMinTapTarget(collect.Add.worldBound.width, collect.Add.worldBound.height), "the button is a tap target >= 44 px");
            Assert.GreaterOrEqual(CardTestInput.Contrast(collect.AddLabel.resolvedStyle.color, CardTestInput.FaceGround(collect.Add)), UIAccessibility.MinRatioNormalText, "the button reads");
            yield return Render("Card_collect_open");

            yield return ScrollAndTap(collect.Add);
            Assert.IsTrue(collect.IsCollected);
            Assert.AreEqual("In your story", collect.AddLabel.text, "the button says where it went");
            Assert.IsTrue(CardTestInput.IsShown(collect.AddMark, collect.Add) && collect.AddMark.worldBound.width > 4f, "a tick element, not only a colour");
            Assert.IsTrue(collect.StampStar.Filled, "the stamp's star is filled");
            Assert.AreEqual("2 of 4 collected", collect.Progress.text);
            yield return CardTestInput.Settle(1f);
            Assert.AreEqual(0.5f, collect.ProgressFill.resolvedStyle.width / collect.ProgressTrack.resolvedStyle.width, 0.02f, "the bar is half full");
            Assert.AreEqual(1, events.Raised.Count);
            var raised = events.Raised[0];
            Assert.AreEqual(CardEventKinds.Collect, raised.Kind);
            Assert.AreEqual(entry, raised.PoiId);
            Assert.AreEqual(CardGalleryDefinitions.QuizBlockKey, raised.BlockKey);
            Assert.AreEqual("collected", raised.Value);
            Assert.IsTrue(_harness.State.Collected(entry, CardGalleryDefinitions.QuizBlockKey), "kept in CardLocalState under the POI and the block");
            Assert.IsTrue(_harness.StateStore.TryGet("ts.card.gallery." + entry + "." + CardGalleryDefinitions.QuizBlockKey + ".collected", out string stored));
            Assert.AreEqual("1", stored);
            yield return Render("Card_collect_collected");

            yield return ScrollAndTap(collect.Add);
            Assert.AreEqual(1, events.Raised.Count, "no second event");
            Assert.AreEqual("2 of 4 collected", collect.Progress.text);

            yield return ShowBlock(entry, v => collect = (CollectBlockView)v);
            Assert.IsTrue(collect.IsCollected, "remembered across a rebind");
            Assert.AreEqual("2 of 4 collected", collect.Progress.text);
            Assert.AreEqual(1, events.Raised.Count);

            yield return ShowBlock("collect_add_to_story_alone", v => collect = (CollectBlockView)v);
            Assert.AreEqual(1, collect.Total, "a total that is not a constant");
            Assert.AreEqual("0 of 1 collected", collect.Progress.text);
            var wall = CardGalleryDefinitions.Taxonomy();
            wall.card_settings.kinds.Add(new BlockKindSetting { kind = BuiltInBlocks.CollectKind, enabled = false });
            Assert.AreEqual(0, CollectRule.Items(new[] { new POIData { id = "a", card = new POICardData { blocks = { new BlockInstanceData { key = "b", kind = BuiltInBlocks.CollectKind } } } } }, wall.card_settings).Count);

            yield return ShowBlock("collect_add_to_story_defaults", v => collect = (CollectBlockView)v);
            Assert.AreEqual("Gate", collect.ItemName.text, "the point's card title");
            Assert.AreEqual("Civic Buildings", collect.Series.text, "the point's category name");
        }
    }
}
