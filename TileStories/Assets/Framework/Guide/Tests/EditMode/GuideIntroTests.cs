// Azu's warm link lines: the intro picker, the join, the cap.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    // Azu's warm link lines: the intro picker, the join, the cap.
    // The warm link lines (src/guide/autotour.js round 16c: the intro picker, the lead-in join, atSentences, atCapText; tests/test9t's
    // intro checks, their pure kernels)
    [Category("Guide")]
    public class GuideIntroTests
    {
        private static IntroPicker P(string place, string name = "the Ribeira Palace", int cap = 20)
        {
            var lines = LabGuideFixture.IntroLines();
            return new IntroPicker(s => lines.TryGetValue(s, out var l) ? l : new List<IntroLine>(),
                TourIntroRule.Seed(place, LabGuideFixture.PointsWithCard), LabGuideFixture.PointsWithCard.Count, name, "this place", cap);
        }

        [Test]
        public void Words_Sentences_NeverSplitAfterATitleOrCirca()
        {
            Assert.AreEqual(5, TourIntroRule.Words(" a  b c\td e "));
            Assert.AreEqual(12, TourIntroRule.IntroWords("There are a few things you might like to know about {point}."));
            CollectionAssert.AreEqual(new[] { "It was D. Manuel I who moved it.", "St. George watched c. 1500.", "Yes!" },
                TourIntroRule.Sentences("It was D. Manuel I who moved it. St. George watched c. 1500. Yes!"));
            Assert.AreEqual(("Done.", "Done!"), (TourIntroRule.End("Done"), TourIntroRule.End("Done!")));
        }

        [Test]
        public void CapText_FirstSentencesUpToTheCap_ALongFirstKeptWhole_OrCut()
        {
            string t = "One two three. Four five six seven. Eight.";
            Assert.AreEqual(("One two three.", true), (TourIntroRule.CapText(t, 5, true).Text, TourIntroRule.CapText(t, 5, true).Cut));
            Assert.AreEqual((t, false), (TourIntroRule.CapText(t, 40, true).Text, TourIntroRule.CapText(t, 40, true).Cut));
            var whole = TourIntroRule.CapText("One two three four five six.", 4, true);
            Assert.AreEqual(("One two three four five six.", 2), (whole.Text, whole.Over), "Kept whole: said in full, 2 words over");
            Assert.AreEqual("One two three\u2026", TourIntroRule.CapText("One two three, four five six.", 4, false).Text, "Cut with an ellipsis, its comma dropped");
        }

        [Test]
        public void Picker_StableForAPlace_DifferentAcrossPlaces()
        {
            var a = P("painting").Pick("facts");
            Assert.AreEqual(a.Key, P("painting").Pick("facts").Key, "deterministic");
            Assert.AreEqual("at_in_facts_1", a.Key, "the painting's seed 0, facts' salt 0");
            Assert.AreNotEqual(a.Key, P("torreao").Pick("facts").Key, "the next place starts one line on");
            Assert.AreEqual("at_in_story_2", P("painting").Pick("story").Key, "the set's salt: story is the second set");
            var painting = P("painting");
            painting.Pick("pics");
            Assert.AreNotEqual(P("torreao").Pick("pics").Key, painting.Pick("pics").Key, "a second use takes a line no other place's first use takes (one stride a place)");
            Assert.AreEqual(P("story-x").Pick("pics").Key, P("story-x").Pick("pics").Key, "a place with no card: a seed from its id, still stable");
        }

        [Test]
        public void Picker_NeverTheSameLineTwiceInATour()
        {
            var p = P("painting");
            var keys = Enumerable.Range(0, 5).Select(_ => p.Pick("pics").Key).ToList();
            Assert.AreEqual(5, keys.Distinct().Count());
            Assert.IsNull(p.Pick("pics"), "the set used up: no line (the step goes on with its own words)");
        }

        [Test]
        public void Picker_TheNameInAtMostTwoLines_ThenAnotherLine_ElseThisPlace()
        {
            var lines = new Dictionary<string, List<IntroLine>>
            {
                { "other", new List<IntroLine>
                    {
                        new IntroLine { Key = "n1", Text = "About {point}:", Names = true, MaxWords = 2 },
                        new IntroLine { Key = "n2", Text = "More of {point}:", Names = true, MaxWords = 3 },
                        new IntroLine { Key = "n3", Text = "And {point} again:", Names = true, MaxWords = 3 },
                        new IntroLine { Key = "p1", Text = "Look here:", MaxWords = 2 },
                    } },
            };
            var p = new IntroPicker(s => lines[s], 2, 4, "the palace", "this place");
            var picks = Enumerable.Range(0, 4).Select(_ => p.Pick("other")).ToList();
            Assert.AreEqual("About the palace:,More of the palace:,Look here:", string.Join(",", picks.Take(3).Select(x => x.Text)), "the third named line skipped for one without the name");
            Assert.AreEqual(("And this place again:", true), (picks[3].Text, picks[3].NoName), "nothing else left: \"this place\"");
            Assert.AreEqual(2, p.NamesSaid);
            var end = new IntroPicker(s => new List<IntroLine> { new IntroLine { Key = "e", Text = "Thank you for exploring {point}.", Names = true, MaxWords = 5 } }, 0, 4, "the palace", "this place");
            Assert.AreEqual("Thank you for exploring the palace.", end.Pick("end", free: true).Text, "the end's line: the name as it comes");
            Assert.AreEqual(0, end.NamesSaid, "a free line is not counted toward the two");
        }

        [Test]
        public void Picker_ALineOverTheCapInAnyLanguage_IsNeverPicked()
        {
            var p = P("painting", cap: 12);
            var keys = new List<string>();
            IntroPick x;
            while ((x = p.Pick("end", true)) != null) keys.Add(x.Key);
            CollectionAssert.IsEmpty(keys, "both end lines run over 12 words");
            var q = P("painting", cap: 9);
            var facts = new List<string>();
            while ((x = q.Pick("facts")) != null) facts.Add(x.Key);
            CollectionAssert.DoesNotContain(facts, "at_in_facts_3", "its English runs to 11 words");
            CollectionAssert.DoesNotContain(facts, "at_in_facts_4");
        }

        [Test]
        public void Join_ALeadingLineLeadsIntoTheBlocksWords_AnyOtherIsASentenceBefore_NeverNowPlusABlockName()
        {
            Assert.AreEqual("Here's something I love: the square through three centuries.", TourIntroRule.Join("Here's something I love:", "The square through three centuries."));
            Assert.AreEqual("Look closely at the pictures: Philip's palace by the river.", TourIntroRule.Join("Look closely at the pictures:", "Philip's palace by the river."), "a name keeps its capital");
            Assert.AreEqual("Some facts to keep in mind as we go. Royal home for 250 years.", TourIntroRule.Join("Some facts to keep in mind as we go.", "royal home for 250 years."));
            Assert.AreEqual("Here's something I love. What was inside: a library.", TourIntroRule.Join("Here's something I love:", "What was inside: a library."), "before a heading's own colon: a full stop");
            Assert.AreEqual("Here's something I love.", TourIntroRule.Join("Here's something I love:", ""));
            Assert.AreEqual("O rio.", TourIntroRule.Join("", "o rio."));
            Assert.AreEqual("Repare bem nas imagens: o paco junto ao rio.", TourIntroRule.Join("Repare bem nas imagens:", "O paco junto ao rio.", "pt"));
            foreach (var set in LabGuideFixture.IntroLines())
                foreach (var l in set.Value)
                    Assert.IsFalse(System.Text.RegularExpressions.Regex.IsMatch(l.Text, "^Now (the )?(facts|story|gallery|pictures|timeline|quiz)[.:]"), l.Key + " is a robot's line");
        }
    }
}
