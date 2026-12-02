using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The card's one local state store (_3.1 step 8A): CardLocalState's scoping, its reading of a damaged store, its reset, on
    // the in-memory store AND on the app's slice file store (a new store = the app restarted), plus the pure "content seen" rule.
    [Category("Card")]
    public class CardLocalStateTests
    {
        // ---------------- scoping ----------------

        [Test]
        public void AnswersVotesAndSeen_AreScopedByWallPoiAndBlock_AndUnsetReadsAsNothing()
        {
            var store = new MemoryCardStateStore();
            var state = new CardLocalState(store, "living_room");
            Assert.AreEqual(-1, state.Answer("lamp", "block_1", 0), "nothing answered yet");
            Assert.AreEqual(-1, state.Vote("lamp", "block_2"));
            Assert.IsFalse(state.Seen("lamp", "block_1"));

            state.SetAnswer("lamp", "block_1", 0, 2);
            state.SetVote("lamp", "block_2", 4);
            state.MarkSeen("lamp", "block_1");
            Assert.AreEqual(2, state.Answer("lamp", "block_1", 0));
            Assert.AreEqual(4, state.Vote("lamp", "block_2"));
            Assert.IsTrue(state.Seen("lamp", "block_1"));

            Assert.AreEqual(-1, state.Answer("lamp", "block_9", 0), "another block");
            Assert.AreEqual(-1, state.Answer("lamp_military", "block_1", 0), "another POI");
            Assert.AreEqual(-1, new CardLocalState(store, "chafariz").Answer("lamp", "block_1", 0), "another wall on the same store");
            Assert.IsFalse(state.Seen("lamp", "block_2"), "a vote is not a 'seen'");
            Assert.AreEqual(-1, state.Vote("lamp", "block_1"), "an answer is not a vote");
        }

        [Test]
        public void EachQuestionOfABlock_KeepsItsOwnAnswer_ZeroIsAnAnswerToo()
        {
            var state = new CardLocalState(new MemoryCardStateStore(), "w");
            state.SetAnswer("p", "b", 0, 0);
            state.SetAnswer("p", "b", 1, 3);
            state.SetAnswer("p", "b", 1, 1);
            Assert.AreEqual(0, state.Answer("p", "b", 0), "choice 0 is an answer, not 'none'");
            Assert.AreEqual(1, state.Answer("p", "b", 1), "the later choice replaced the earlier one");
            Assert.AreEqual(-1, state.Answer("p", "b", 2));
        }

        [Test]
        public void IdsWithDotsOrPercentSigns_NeverMakeTwoPlacesOneKey()
        {
            var store = new MemoryCardStateStore();
            var state = new CardLocalState(store, "w");
            Assert.AreNotEqual(state.KeyOf("a.b", "c", "vote"), state.KeyOf("a", "b.c", "vote"), "a dot moved between two parts");
            Assert.AreNotEqual(state.KeyOf("a%2Eb", "c", "vote"), state.KeyOf("a.b", "c", "vote"), "a literal escape is not a dot");
            state.SetVote("a.b", "c", 1);
            Assert.AreEqual(1, state.Vote("a.b", "c"));
            Assert.AreEqual(-1, state.Vote("a", "b.c"));
            Assert.AreEqual(-1, state.Vote("a%2Eb", "c"));
        }

        // ---------------- what is not a state ----------------

        [Test]
        public void ANegativeChoice_IsNotStored_AndDamagedStoredValues_ReadAsNothing()
        {
            var store = new MemoryCardStateStore();
            var state = new CardLocalState(store, "w");
            state.SetAnswer("p", "b", 0, -1);
            state.SetVote("p", "b", -5);
            Assert.AreEqual(0, store.Count, "nothing was written for a value that is not a choice");
            foreach (string damaged in new[] { "", "abc", "-3", "2.5", " " })
            {
                store.Set(state.KeyOf("p", "b", "answer-0"), damaged);
                Assert.AreEqual(-1, state.Answer("p", "b", 0), "'" + damaged + "' is not a stored choice");
            }
            store.Set(state.KeyOf("p", "b", "seen"), "2");
            Assert.IsFalse(state.Seen("p", "b"), "only 1 means seen");
        }

        [Test]
        public void ANullStore_IsRefused()
        {
            Assert.Throws<ArgumentNullException>(() => new CardLocalState(null, "w"));
        }

        // ---------------- reset ----------------

        [Test]
        public void ResetAll_RemovesExactlyThisWallsEntries_AndCountsThem()
        {
            var store = new MemoryCardStateStore();
            var a = new CardLocalState(store, "wall_a");
            var b = new CardLocalState(store, "wall_b");
            a.SetAnswer("lamp", "block_1", 0, 1);
            a.SetAnswer("lamp", "block_1", 1, 2);
            a.SetVote("lamp", "block_2", 5);
            a.MarkSeen("lamp", "block_3");
            b.SetAnswer("lamp", "block_1", 0, 3);
            b.SetVote("lamp", "block_2", 1);

            Assert.AreEqual(4, a.ResetAll(), "two answers, a vote and a seen");
            Assert.AreEqual(-1, a.Answer("lamp", "block_1", 0));
            Assert.AreEqual(-1, a.Answer("lamp", "block_1", 1));
            Assert.AreEqual(-1, a.Vote("lamp", "block_2"));
            Assert.IsFalse(a.Seen("lamp", "block_3"));
            Assert.AreEqual(3, b.Answer("lamp", "block_1", 0), "the other wall keeps its own");
            Assert.AreEqual(1, b.Vote("lamp", "block_2"));
            foreach (string key in store.Keys) StringAssert.DoesNotContain("wall_a", key, "no key of the reset wall is left, its index included");

            Assert.AreEqual(0, a.ResetAll(), "a second reset has nothing left");
            a.SetVote("lamp", "block_2", 2);
            Assert.AreEqual(1, a.ResetAll(), "the state works again after a reset");
        }

        [Test]
        public void WritingTheSameStateTwice_IndexesItOnce()
        {
            var store = new MemoryCardStateStore();
            var state = new CardLocalState(store, "w");
            state.SetVote("p", "b", 1);
            state.SetVote("p", "b", 5);
            Assert.AreEqual(2, store.Count, "the vote and one index entry");
            Assert.AreEqual(1, state.ResetAll(), "one thing to forget");
        }

        // ---------------- the app's real store: the slice files ----------------

        // The app's store over a folder of this test's own, with the card's slice as the card registers it
        private static SliceFileStore CardStore(string root)
        {
            var slices = new SaveSliceRegistry();
            CardRegistrations.Register(slices);
            return new SliceFileStore(root, slices);
        }

        private static string TempRoot() => Path.Combine(Path.GetTempPath(), "ts_card_state_" + Guid.NewGuid().ToString("N"));

        [Test]
        public void OnTheSliceFiles_TheStateSurvivesANewStore_AndResetLeavesNoTrace()
        {
            string root = TempRoot();
            const string wall = "test_wall";
            try
            {
                var first = new CardLocalState(CardStore(root), wall);
                string answerKey = first.KeyOf("lamp", "block_1", "answer-0");
                string voteKey = first.KeyOf("lamp", "block_2", "vote");
                first.SetAnswer("lamp", "block_1", 0, 2);
                first.SetVote("lamp", "block_2", 5);
                first.MarkSeen("lamp", "block_1");
                string file = Path.Combine(root, SliceFileStore.FolderName, SaveFileRule.FileName("card"));
                FileAssert.Exists(file, "the card's slice has its own file");
                StringAssert.Contains(answerKey, File.ReadAllText(file), "written to the file itself, under the scoped key");

                var store = CardStore(root);
                var restarted = new CardLocalState(store, wall);
                Assert.AreEqual(2, restarted.Answer("lamp", "block_1", 0), "a new store on the same folder (the app restarted) reads the answer");
                Assert.AreEqual(5, restarted.Vote("lamp", "block_2"));
                Assert.IsTrue(restarted.Seen("lamp", "block_1"));

                Assert.AreEqual(3, restarted.ResetAll(), "a reset by the new instance finds what the first wrote (the index is in the store)");
                Assert.IsFalse(store.TryGet(answerKey, out _));
                Assert.IsFalse(store.TryGet(voteKey, out _));
                Assert.IsFalse(store.TryGet(restarted.KeyOf("lamp", "block_1", "seen"), out _));
                StringAssert.DoesNotContain(answerKey, File.ReadAllText(file), "nor in the file");
                Assert.AreEqual(-1, new CardLocalState(CardStore(root), wall).Answer("lamp", "block_1", 0), "and a third store finds nothing");
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }

        [Test]
        public void TheSliceFileStore_ReportsAMissingKey_AndRemovingOneIsHarmless()
        {
            string root = TempRoot();
            try
            {
                var store = CardStore(root);
                string key = CardLocalState.KeyPrefix + "test_key";
                Assert.IsFalse(store.TryGet(key, out string none));
                Assert.AreEqual("", none);
                store.Remove(key);
                Assert.IsFalse(Directory.Exists(Path.Combine(root, SliceFileStore.FolderName)), "removing nothing writes nothing");
                store.Set(key, "");
                Assert.IsTrue(store.TryGet(key, out string empty), "an empty value is stored, not 'missing'");
                Assert.AreEqual("", empty);
                store.Set(key, "7");
                Assert.IsTrue(store.TryGet(key, out string seven));
                Assert.AreEqual("7", seven);
                CollectionAssert.AreEqual(new[] { key }, store.Keys);
                store.Remove(key);
                Assert.IsFalse(store.TryGet(key, out _));
                Assert.IsFalse(CardStore(root).TryGet(key, out _), "the removal is saved");
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }

        // ---------------- viewed (the contents list's tick, _3.2 step 11b) ----------------

        [Test]
        public void Viewed_IsScopedByWallPoiAndBlock_AndIsNotASeenOrAnAnswer()
        {
            var store = new MemoryCardStateStore();
            var state = new CardLocalState(store, "living_room");
            Assert.IsFalse(state.Viewed("lamp", "block_2"), "never in view yet");
            state.MarkViewed("lamp", "block_2");
            Assert.IsTrue(state.Viewed("lamp", "block_2"));
            // - risk (a) of the brief: the key holds the wall, so a visitor who walks to another wall arrives with no tick
            Assert.IsFalse(new CardLocalState(store, "chafariz").Viewed("lamp", "block_2"), "another wall on the same device: no tick");
            Assert.IsFalse(state.Viewed("lamp_military", "block_2"), "another POI");
            Assert.IsFalse(state.Viewed("lamp", "block_3"), "another block");
            Assert.IsFalse(state.Seen("lamp", "block_2"), "in view is not 'revealed'");
            state.MarkSeen("lamp", "block_4");
            Assert.IsFalse(state.Viewed("lamp", "block_4"), "a revealed block is not ticked by that alone");
            StringAssert.Contains("living_room", state.KeyOf("lamp", "block_2", CardLocalState.ViewedSlot), "the wall is a part of the key");
        }

        [Test]
        public void MarkViewedTwice_WritesOnce_AndCountViewedCountsOnlyTheViewedEntries()
        {
            var store = new MemoryCardStateStore();
            var state = new CardLocalState(store, "w");
            Assert.AreEqual(0, state.CountViewed(), "nothing saved");
            state.MarkViewed("p", "b1");
            int afterOne = store.Count;
            state.MarkViewed("p", "b1");
            Assert.AreEqual(afterOne, store.Count, "a second mark writes nothing");
            state.MarkViewed("p", "b2");
            state.SetAnswer("p", "b3", 0, 1);
            state.MarkSeen("p", "b4");
            state.SetLanguage("pt");
            Assert.AreEqual(2, state.CountViewed(), "two viewed blocks, whatever else is saved");
            Assert.AreEqual(0, new CardLocalState(store, "other").CountViewed(), "another wall's count is its own");
            Assert.AreEqual(5, state.ResetAll(), "the reset clears the viewed slot with everything else: 2 viewed + answer + seen + language");
            Assert.AreEqual(0, state.CountViewed());
            Assert.IsFalse(state.Viewed("p", "b1"));
        }

        // The visitor's mode (_3.3 P4.4b, the Aa button): one pick per wall, beside the language, forgotten by a blank and by the reset
        [Test]
        public void TheVisitorsMode_IsKeptPerWall_ForgottenByABlank_AndByTheReset()
        {
            var store = new MemoryCardStateStore();
            var state = new CardLocalState(store, "w");
            Assert.AreEqual("", state.Mode(), "never picked: the wall's Default Mode shows");
            state.SetMode("dark");
            state.SetLanguage("pt");
            Assert.AreEqual("dark", new CardLocalState(store, "w").Mode(), "read back by a new instance (the app restarted)");
            Assert.AreEqual("", new CardLocalState(store, "other").Mode(), "another wall's pick is its own");
            Assert.AreEqual("pt", state.Language(), "the mode and the language are separate slots");
            state.SetMode(" ");
            Assert.AreEqual("", state.Mode(), "a blank forgets it");
            state.SetMode("light");
            Assert.AreEqual(2, state.ResetAll(), "the reset finds it: mode + language");
            Assert.AreEqual("", state.Mode());
        }

        // ---------------- content seen ----------------

        [Test]
        public void ContentSeen_WhenTheEndIsReached_OrAllOfItFits_NeverBeforeALayoutOrAtPeek()
        {
            Assert.IsFalse(ContentSeenRule.HasSeenAll(0f, 400f, 300f), "top of a long card");
            Assert.IsFalse(ContentSeenRule.HasSeenAll(200f, 400f, 300f), "half way");
            Assert.IsFalse(ContentSeenRule.HasSeenAll(400f - ContentSeenRule.EndTolerance - 1f, 400f, 300f), "just short of the tolerance");
            Assert.IsTrue(ContentSeenRule.HasSeenAll(400f - ContentSeenRule.EndTolerance, 400f, 300f), "within the tolerance of the end");
            Assert.IsTrue(ContentSeenRule.HasSeenAll(400f, 400f, 300f), "at the end");
            Assert.IsTrue(ContentSeenRule.HasSeenAll(0f, 0f, 300f), "all of it fits: nothing to scroll");
            Assert.IsTrue(ContentSeenRule.HasSeenAll(0f, ContentSeenRule.EndTolerance, 300f), "a range of about nothing counts as fitting");
            Assert.IsFalse(ContentSeenRule.HasSeenAll(0f, 400f, 0f), "no viewport (the peek stop): nothing is visible");
            Assert.IsFalse(ContentSeenRule.HasSeenAll(0f, 0f, 0f), "...even when there is nothing to scroll");
            Assert.IsFalse(ContentSeenRule.HasSeenAll(float.NaN, 0f, 300f), "no layout yet");
            Assert.IsFalse(ContentSeenRule.HasSeenAll(0f, float.NaN, 300f));
            Assert.IsFalse(ContentSeenRule.HasSeenAll(0f, 0f, float.NaN));
        }

        // _3.2 step 14: ONE reading rule for every layout. Scroll / accordion show every section in one scroll (all shown now); tabs and
        // pages show one section and set the others aside, which then count only once each was read to its end
        [Test]
        public void TheCard_IsRead_WhenTheShownPartIsAtItsEnd_AndEverySectionSetAsideWasReadToItsEnd()
        {
            var shown = new ContentSeenRule.Section(shownNow: true, readToItsEnd: false);
            var asideRead = new ContentSeenRule.Section(shownNow: false, readToItsEnd: true);
            var asideUnread = new ContentSeenRule.Section(shownNow: false, readToItsEnd: false);

            // - scroll: every section in the one scroll, so the stack's end is the card's end (unchanged)
            Assert.IsTrue(ContentSeenRule.HasReadCard(true, new[] { shown, shown, shown }), "scroll at its end");
            Assert.IsFalse(ContentSeenRule.HasReadCard(false, new[] { shown, shown, shown }), "scroll half way");
            Assert.IsTrue(ContentSeenRule.HasReadCard(true, null), "no layout bound: the stack's end decides");
            // - tabs / pages: a short section at its end is not the card
            Assert.IsFalse(ContentSeenRule.HasReadCard(true, new[] { asideUnread, shown, asideUnread }), "one short section read, two left");
            Assert.IsFalse(ContentSeenRule.HasReadCard(true, new[] { asideRead, shown, asideUnread }), "one section left");
            Assert.IsTrue(ContentSeenRule.HasReadCard(true, new[] { asideRead, shown, asideRead }), "the last one read to its end");
            Assert.IsFalse(ContentSeenRule.HasReadCard(false, new[] { asideRead, shown, asideRead }), "every other read, the shown one not at its end");
        }

        [Test]
        public void ASection_IsReadToItsEnd_WhenItsLastTargetShowingContentWasViewed()
        {
            Assert.IsTrue(ContentSeenRule.ReadToItsEnd(new[] { false, false, true }, new[] { false, false, false }),
                "the last block viewed: the reader reached the end (blocks above flown past still count)");
            Assert.IsFalse(ContentSeenRule.ReadToItsEnd(new[] { true, true, false }, new[] { false, false, false }), "stopped before the last block");
            Assert.IsTrue(ContentSeenRule.ReadToItsEnd(new[] { false, true, false }, new[] { false, false, true }),
                "a closed row last shows nothing: the block before it decides");
            Assert.IsFalse(ContentSeenRule.ReadToItsEnd(new[] { true, false, false }, new[] { false, false, true }), "...and it was not viewed");
            Assert.IsTrue(ContentSeenRule.ReadToItsEnd(new[] { false, false }, new[] { true, true }), "only closed rows: nothing to read");
        }
    }
}
