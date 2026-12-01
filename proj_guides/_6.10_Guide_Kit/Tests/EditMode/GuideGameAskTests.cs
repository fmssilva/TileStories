using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    // Asking during a game (src/guide/game-ask.js gaAbout, gaSteps, gaWrongOf, gaBand, gaRule, gaKeys, gaSpoils; tests/test9w's
    // detection and ladder, their pure kernels)
    public class GuideGameAskTests
    {
        // The palace tour's quiz (D.tour.tourQ: Which king moved the court to the river?)
        private static AskGame Quiz() => new AskGame
        {
            Kind = "quiz", Question = "Which king moved the court to the river?", Choices = new List<string> { "Philip II", "Manuel I", "Joseph I" }, Right = 1,
        };

        private static AskGame Guess() => new AskGame { Kind = "guess", Question = "When did the palace fall?", Year = 1755, From = 1500, To = 1900 };

        [Test]
        public void About_TwoSharedWordsOrAChoicesWord_OrAskingForTheAnswer_IsAboutTheGame()
        {
            Assert.IsTrue(GameAskRule.About("Which king moved the court?", Quiz()).About, "king, moved, court shared");
            Assert.IsTrue(GameAskRule.About("Tell me about Manuel", Quiz()).About, "a choice's word");
            Assert.IsTrue(GameAskRule.About("Give me a hint", Quiz()).About, "hint asks for it at every level");
            Assert.IsTrue(GameAskRule.About("Qual e a resposta?", Quiz()).About);
            Assert.IsFalse(GameAskRule.About("Who painted this picture?", Quiz()).About, "about anything else: answered as usual");
            Assert.IsFalse(GameAskRule.About("What about the river?", Quiz()).About, "one shared word is not enough at Normal");
            Assert.IsTrue(GameAskRule.About("What about the river?", Quiz(), "loose").About);
            Assert.IsFalse(GameAskRule.About("Which king lived by the river in the palace with the library?", Quiz(), "strict").About, "Strict: under half of its words");
            Assert.AreEqual(new List<string> { "king", "moved", "court" }, GameAskRule.About("Which king moved the court?", Quiz()).Shared);
            Assert.IsFalse(GameAskRule.About("anything", new AskGame()).About, "no question on screen");
        }

        [Test]
        public void Words_StopWordsOut_AccentsFolded_StemsOf5_NumbersOf2Digits()
        {
            CollectionAssert.AreEqual(new[] { "terramoto", "lisboa", "1755" }, GameAskRule.Words("Quando foi o terramoto de Lisboa, em 1755?"));
            CollectionAssert.AreEqual(new[] { "terra", "lisbo", "1755" }, GameAskRule.Tokens("Quando foi o terramoto de Lisboa, em 1755?"));
            CollectionAssert.AreEqual(new[] { "palac" }, GameAskRule.Tokens("Palácio, palacio 7"), "accents off, one stem once, one digit out");
        }

        [Test]
        public void TheLadder_WhereToLook_OneWrongOut_TheChoice_PastTheLastTheLastAgain()
        {
            var s = new GameAskSettings();
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, GameAskRule.Steps(Quiz(), s, true));
            CollectionAssert.AreEqual(new[] { 2, 3 }, GameAskRule.Steps(Quiz(), s, false), "no hint and no block holds the answer");
            var own = Quiz();
            own.Hint = "He was called the Fortunate.";
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, GameAskRule.Steps(own, s, false));
            CollectionAssert.AreEqual(new[] { 1, 3 }, GameAskRule.Steps(own, new GameAskSettings { hint_one_out = false }, false));
            var two = Quiz();
            two.Choices = new List<string> { "Philip II", "Manuel I" };
            CollectionAssert.AreEqual(new[] { 3 }, GameAskRule.Steps(two, s, false), "two choices: nothing to take out");
            Assert.AreEqual((1, 3, 3, 0), (GameAskRule.Next(new[] { 1, 2, 3 }, 0), GameAskRule.Next(new[] { 1, 2, 3 }, 2), GameAskRule.Next(new[] { 1, 2, 3 }, 7), GameAskRule.Next(new int[0], 0)));
            CollectionAssert.IsEmpty(GameAskRule.Steps(new AskGame { Kind = "breather" }, s, false));
        }

        [Test]
        public void OneWrongOut_TheLastWrongChoiceStillInPlay_GuessTheYearsBandToARoundYear()
        {
            var q = Quiz();
            Assert.AreEqual(2, GameAskRule.WrongOf(q));
            q.Out = 2;
            Assert.AreEqual(0, GameAskRule.WrongOf(q));
            var b = GameAskRule.Band(Guess()).Value;
            Assert.AreEqual((1700.0, 1900.0, "after", 1700.0), (b.From, b.To, b.Word, b.At), "the middle 1700 is a round 100");
            var g = Guess();
            g.BandFrom = 1700;
            g.BandTo = 1900;
            var b2 = GameAskRule.Band(g).Value;
            Assert.AreEqual((1800.0, "before"), (b2.At, b2.Word));
            var tight = new AskGame { Kind = "guess", Year = 1755, From = 1754, To = 1756 };
            Assert.IsNull(GameAskRule.Band(tight), "no edge fits but the answer itself");
            Assert.IsTrue(GameAskRule.CanTakeOneOut(Guess()));
        }

        [Test]
        public void TheModelsRule_NamesTheAnswerNeverToSay_AndTheHint_OnlyWhileGuarded()
        {
            string r = GameAskRule.ModelRule(Quiz(), true, "Have a look at the story: the answer is hiding there.");
            StringAssert.StartsWith("THE VISITOR IS PLAYING A GAME, paused while they ask: the question is “Which king moved the court to the river?” (choices: Philip II / Manuel I / Joseph I)", r);
            StringAssert.Contains("never to be said or hinted in any form (its words, its number in figures or in words, in any language): “Manuel I”", r);
            StringAssert.EndsWith("HINT: Have a look at the story: the answer is hiding there.", r);
            var done = Quiz();
            done.Answered = true;
            Assert.AreEqual("", GameAskRule.ModelRule(done, true, "x"), "answered: answered in full");
            Assert.AreEqual("", GameAskRule.ModelRule(new AskGame { Kind = "poll", Question = "Do you like it?" }, false, "x"), "a poll has no answer to keep");
        }

        [Test]
        public void TheGuard_DropsEverySentenceThatSaysTheAnswer_KeepsTheRest()
        {
            string a = "It was a king who loved the river. Manuel I moved the court there around 1500. The palace grew for centuries.";
            Assert.AreEqual("It was a king who loved the river. The palace grew for centuries.", GameAskRule.Guard(a, Quiz()));
            Assert.AreEqual("The palace stood for centuries.", GameAskRule.Guard("The palace stood for centuries. It fell in 1755!", Guess()), "its number");
            Assert.AreEqual("Philip II came later.", GameAskRule.Guard("Philip II came later.", Quiz()), "a wrong choice's words are not the answer");
            var kings = new AskGame { Kind = "quiz", Question = "Who moved the court?", Choices = new List<string> { "King Philip II", "King Manuel I", "King Joseph I" }, Right = 1 };
            Assert.AreEqual("A king came to the river.", GameAskRule.Guard("A king came to the river.", kings), "a word every choice shares says nothing");
            var done = Quiz();
            done.Answered = true;
            Assert.AreEqual(a, GameAskRule.Guard(a, done));
        }
    }
}
