// The tour's plan and stage; the reference place's written tour on real data.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;
using TileStories.Tests;

namespace TileStories.Editor.Tests
{
    // The tour's plan and its stage (src/audiences/audiences.js stepFits, src/guide/tour.js, src/world/tour-stage.js (tests/test12o
    // [stage]), src/world/wall-moments.js stepMomentOf (tests/test12q [word]), src/world/step-onwall.js's time, src/guide/controls.js),
    // and what a step says on the LivingRoom's real data: the reference place's written tour (places/painting.json, the Lab's step g0)
    // and the words table's mascot name. The Fun line in English is exactly the line voicebench rendered, so its key is the clip.
    [Category("Guide")]
    public class GuideTourTests
    {
        private static List<string> Ids(IEnumerable<GuideStep> s) => s.Select(x => x.id).ToList();

        [Test]
        public void Told_QuickLeavesOutNormalsSteps_DeepAddsWhatWasLost()
        {
            var steps = LabGuideFixture.PalaceSteps();
            var quick = TourPlanRule.Told(steps, null, new ScopeOptions(audience: "expert", length: "quick"));
            var normal = TourPlanRule.Told(steps, null, new ScopeOptions(audience: "expert", length: "normal")); // the depth id since the M2 Services kit K3 (gap 6: the Lab's "classic" is "normal")
            var deep = TourPlanRule.Told(steps, null, new ScopeOptions(audience: "expert", length: "deep"));
            Assert.IsFalse(Ids(quick).Contains("g5") || Ids(quick).Contains("g8") || Ids(quick).Contains("g7x"));
            Assert.IsTrue(Ids(normal).Contains("g5") && Ids(normal).Contains("g8") && !Ids(normal).Contains("g7x"));
            Assert.AreEqual(12, deep.Count);
            Assert.AreEqual("g0,g1,g2,g3,g4,g6,g7,g9,g10", string.Join(",", Ids(quick)), "the order kept");
        }

        [Test]
        public void Told_TheAudienceOnTheStepAndOnItsBlock_ThenTheOtherDomainsFits()
        {
            var steps = LabGuideFixture.PalaceSteps();
            steps[2].tags = new ShownTags { aud = new List<string> { "fun" } };
            var blocks = new Dictionary<string, ShownTags> { { "b:b_gal", new ShownTags { aud = new List<string> { "expert" } } } };
            var fun = TourPlanRule.Told(steps, r => blocks.TryGetValue(r, out var t) ? t : null, new ScopeOptions(audience: "fun", length: "deep"));
            Assert.IsTrue(Ids(fun).Contains("g2") && !Ids(fun).Contains("g8"), "the flip is Fun's; the gallery's block is Expert's");
            var exp = TourPlanRule.Told(steps, null, new ScopeOptions(audience: "expert", length: "deep"), s => s.kind != "request");
            Assert.IsFalse(Ids(exp).Contains("g2") || Ids(exp).Contains("g6"), "another domain's fit (no Requests here)");
            steps[1].tags = new ShownTags { len = ShownRule.Never };
            Assert.IsFalse(Ids(TourPlanRule.Told(steps, null, new ScopeOptions(audience: "expert"))).Contains("g1"), "Never");
        }

        [Test]
        public void Says_ItsOwnCell_ElseItsBlocksWords_AndTheTourLength()
        {
            var g0 = LabGuideFixture.PalaceSteps()[0];
            StringAssert.StartsWith("Hi! I'm", TourPlanRule.Says(g0, "en", "fun", "Azu"));
            StringAssert.StartsWith("The Ribeira Palace", TourPlanRule.Says(g0, "en", "expert", "Azu"));
            var g4 = LabGuideFixture.PalaceSteps()[4];
            Assert.AreEqual("Manuel I moved the court.", TourPlanRule.Says(g4, "en", "expert", "Azu", LabGuideFixture.T("Manuel I moved the court.", "D. Manuel I mudou a corte.")));
            Assert.AreEqual((1, 1, 1, 2, 3), (TourPlanRule.Minutes(5), TourPlanRule.Minutes(60), TourPlanRule.Minutes(65), TourPlanRule.Minutes(70), TourPlanRule.Minutes(130)), "rounded up past 0.15 of a minute");
            Assert.AreEqual((true, false), (TourPlanRule.IsShort(1), TourPlanRule.IsShort(2)));
            double secs = VoiceLineKey.LinesSecs(LabGuideFixture.PalaceSteps().Select(s => TourPlanRule.Says(s, "en", "expert", "Azu")), 1, null);
            Assert.AreEqual(2, TourPlanRule.Minutes(secs), "the palace's written tour (Expert, Deep): about 2 minutes at 170 words a minute (the Lab's fixed 3 for a written tour was a stand-in)");
        }

        [Test]
        public void Stage_TheStepsWhere_ElseItsKinds_ElseTheBalloon_FallsQuieter_ReduceMotionToTheWall()
        {
            var decl = new StageDecl { Def = "wall", Allow = new List<string> { "balloon" } };
            var r0 = TourStageRule.Resolve("balloon", decl, null, false);
            var r1 = TourStageRule.Resolve("", decl, null, false);
            var r2 = TourStageRule.Resolve("out", decl, null, false);
            var r3 = TourStageRule.Resolve("", null, null, false);
            var r4 = TourStageRule.Resolve("", decl, s => s != "wall", false);
            var r5 = TourStageRule.Resolve("", new StageDecl { Def = "out", Allow = new List<string> { "full" } }, null, true);
            Assert.AreEqual(("balloon", "step"), (r0.Stage, r0.From));
            Assert.AreEqual(("wall", "kind"), (r1.Stage, r1.From));
            Assert.AreEqual("wall", r2.Stage, "an Out of the wall its kind does not allow is ignored");
            Assert.AreEqual(("balloon", "default"), (r3.Stage, r3.From));
            Assert.AreEqual(("balloon", "wall"), (r4.Stage, r4.Fell), "a missing part: one stage quieter, saying from where");
            Assert.AreEqual("wall", r5.Stage, "Reduce Motion");
            var flip = new StageDecl { Def = "out", Allow = new List<string> { "balloon" }, Fall = "balloon" };
            Assert.AreEqual(("balloon", "wall"), (TourStageRule.Resolve("", flip, s => false, false).Stage, TourStageRule.Resolve("", flip, s => true, true).Stage), "the flip card's tile falls to the balloon");
        }

        [Test]
        public void Stage_TheBalloonsSizePerStage_OneSizeUpToTheCard_AWallStepWaitsThroughM3sLookAway()
        {
            string S(string stage, bool asks) => TourStageRule.SizeFor(stage, asks, "bead", "caption", "panel");
            Assert.AreEqual("bead,bead,caption,panel,bead", string.Join(",", S("wall", false), S("out", false), S("balloon", false), S("balloon", true), S("wall", true)));
            Assert.AreEqual("caption,panel,card,card,balloon", string.Join(",", TourStageRule.SizeUp("bead"), TourStageRule.SizeUp("caption"), TourStageRule.SizeUp("panel"), TourStageRule.Quieter("card"), TourStageRule.Quieter("?")));
            var stage = TourStageRule.Resolve("", new StageDecl { Def = "wall" }, null, false).Stage;
            Assert.IsTrue(LookAwayRule.Waits(LookState.Away, stage), "away from the wall: a wall step waits at its sentence's end");
            Assert.IsFalse(LookAwayRule.Waits(LookState.Away, TourStageRule.Resolve("", null, null, false).Stage), "a balloon step goes on");
        }

        [Test]
        public void Moment_AtTheStartTheEndOrAWord_EachVersionItsOwnWord()
        {
            var g4 = LabGuideFixture.PalaceSteps()[4];
            Assert.AreEqual(16, TourPlanRule.MomentOf("word", g4.on_wall_word, "en|expert").Word);
            Assert.AreEqual(24, TourPlanRule.MomentOf("word", g4.on_wall_word, "pt|fun").Word, "each version its own word (test12q MUTATE word)");
            var unset = TourPlanRule.MomentOf("word", new List<ScopeCell> { new ScopeCell("en|expert", "3") }, "en|fun");
            Assert.AreEqual(("start", true), (unset.At, unset.Unset), "no word tapped for this version: it plays at the start, marked");
            Assert.AreEqual(("end", "start"), (TourPlanRule.MomentOf("end", null, "en|fun").At, TourPlanRule.MomentOf("", null, "x").At));
        }

        [Test]
        public void Time_AStepGoesToItsStop_TheNextWithNoneSweepsHome_TheEndAndStopAlwaysHome()
        {
            var time = LabGuideFixture.Time();
            var steps = LabGuideFixture.PalaceSteps();
            var times = LabGuideFixture.PalaceTimes();
            Assert.AreEqual(("y1500", false), (TourPlanRule.TimeOnStep(time, steps[4], times, 0, false).Stop, TourPlanRule.TimeOnStep(time, steps[4], times, 0, false).Home), "r:r2: c. 1500");
            Assert.AreEqual(("", true), (TourPlanRule.TimeOnStep(time, steps[5], times, 0, true).Stop, TourPlanRule.TimeOnStep(time, steps[5], times, 0, true).Home), "the next step with none: home");
            Assert.IsFalse(TourPlanRule.TimeOnStep(time, steps[5], times, 0, false).Moves);
            steps[5].on_wall_time = "y1580";
            Assert.AreEqual("y1580", TourPlanRule.TimeOnStep(time, steps[5], times, 0, false).Stop, "its own stop first");
            steps[5].on_wall_time = "y9999";
            Assert.AreEqual("", TourPlanRule.TimeOnStep(time, steps[5], times, 0, false).Stop, "a stop the axis lacks: none");
            Assert.IsTrue(TourPlanRule.TimeOnStep(time, steps[11], times, 0, true).Home, "the end step");
            Assert.IsTrue(TourPlanRule.HomeOnStop(false, TimeMover.Step, true));
            Assert.IsFalse(TourPlanRule.HomeOnStop(false, TimeMover.Visitor, true), "the visitor's own time stays");
        }

        [Test]
        public void Time_StepKCountsTheStepsOnOneBlock_AndTheLeadIn()
        {
            var steps = LabGuideFixture.PalaceSteps();
            Assert.AreEqual((0, 1, 0), (TourPlanRule.StepK(steps, 7), TourPlanRule.StepK(steps, 8), TourPlanRule.StepK(steps, 0)), "g7x is r:r9's second step");
            Assert.AreEqual(("at_time_lever_back", false), (TourPlanRule.LeadOf(1, 3, "fun", "c. 1500", "").Key, TourPlanRule.LeadOf(1, 3, "fun", "c. 1500", "").WithDate));
            Assert.AreEqual(("at_time_back", true), (TourPlanRule.LeadOf(1, 3, "expert", "c. 1500", "Manuel moved the court.").Key, TourPlanRule.LeadOf(1, 3, "expert", "c. 1500", "Manuel moved the court.").WithDate));
            Assert.IsFalse(TourPlanRule.LeadOf(1, 3, "expert", "c. 1500", "Around 1500 Manuel I...").WithDate, "its words say the year");
            Assert.AreEqual("at_time_on", TourPlanRule.LeadOf(4, 3, "expert", "1755", "").Key);
            Assert.AreEqual(("", ""), (TourPlanRule.LeadOf(3, 3, "fun", "", "").Key, TourPlanRule.LeadOf(1, 3, "kids", "", "").Key));
        }

        [Test]
        public void Previous_MidSentenceTheSentenceAgain_ASecondTapWithin2S_TheStepBefore()
        {
            var w = "It was the royal home. Until it was lost on the first of November.".Split(' ').ToList();
            Assert.AreEqual((0, 5, 5), (SentenceRule.SentenceStart(w, 3), SentenceRule.SentenceStart(w, 8), SentenceRule.SentenceStart(w, 5)));
            var a = TourPlanRule.Previous(true, 8, w, 10, null);
            Assert.AreEqual((PreviousAction.Replay, 5, (double?)10.0), (a.Action, a.FromWord, a.TapAt));
            Assert.AreEqual(PreviousAction.BackAStep, TourPlanRule.Previous(true, 9, w, 11.5, a.TapAt).Action);
            Assert.AreEqual(PreviousAction.Replay, TourPlanRule.Previous(true, 9, w, 12.5, a.TapAt).Action, "after 2 s it replays again");
            Assert.AreEqual(PreviousAction.BackAStep, TourPlanRule.Previous(false, 8, w, 10, null).Action, "not speaking");
        }

        private static GuideStep FirstStep() => TourPlanRule.FirstToured(TestWall.Load().pois).tour.steps[0];

        [Test]
        public void TheWallsFirstWrittenTour_IsTheReferencePlaces()
        {
            var config = TestWall.Load();
            Assert.AreEqual(ReferenceCard.Golden, TourPlanRule.FirstToured(config.pois).id);
            Assert.AreEqual("written", TourPlanRule.FirstToured(config.pois).tour.source);
            Assert.IsNull(TourPlanRule.FirstToured(config.pois.Where(p => p.id != ReferenceCard.Golden)), "no other place has a written tour");
            Assert.AreEqual("azure-ryan-duarte", config.guide.voice.set, "guide.json absent: the guide's default voice set");
        }

        [Test]
        public void TheFunLine_FillsTheMascotsName_AndIsTheRenderedClipsText()
        {
            string line = TourPlanRule.Says(FirstStep(), "en", "fun", "Azu");
            Assert.AreEqual(LabVoiceLines.Hi().text, line);
            Assert.AreEqual("97798edb", VoiceLineKey.Key("en", line), "the clip's key is the line's text hash");
        }

        [Test]
        public void EachVersion_ItsOwnCell_ALanguageOnlyCellForEveryAudience_NoneIsEmpty()
        {
            var step = FirstStep();
            StringAssert.StartsWith("The Ribeira Palace:", TourPlanRule.Says(step, "en", "expert", "Azu"));
            Assert.AreEqual("Ol\u00e1! Sou o Azu. Reis e rainhas viveram aqui, junto ao rio, durante muito tempo. Queres ver o pal\u00e1cio deles?",
                TourPlanRule.Says(step, "pt", "fun", "Azu"), "Portuguese keeps its accents");
            var plain = new GuideStep { text = new List<ScopeCell> { new ScopeCell("en", " Hello, I'm {name}. ") } };
            Assert.AreEqual("Hello, I'm Rui.", TourPlanRule.Says(plain, "en", "fun", "Rui"), "a language-only cell, trimmed");
            Assert.AreEqual("", TourPlanRule.Says(plain, "pt", "fun", "Rui"), "no Portuguese cell: nothing");
            Assert.AreEqual("", TourPlanRule.Says(null, "en", "fun", "Azu"));
        }

        [Test]
        public void TheMascotsName_IsTheWordsTables_TheWallsOwnFirst()
        {
            var framework = new WordTable(null, new[]
            {
                new WordFile { domain = "Guide", words = { new WordEntry { key = CardStrings.Keys.MascotCalled, cells = { new ScopeCell("en", "Azu") } } } },
            });
            var wall = new List<WordEntry> { new WordEntry { key = CardStrings.Keys.MascotCalled, cells = { new ScopeCell("en", "Tile") } } };
            Assert.AreEqual("Azu", framework.Get(CardStrings.Keys.MascotCalled, "en", "fun"));
            Assert.AreEqual("Tile", framework.WithWall(wall).Get(CardStrings.Keys.MascotCalled, "en", "fun"), "a wall names its own mascot");
            Assert.AreEqual("Azu", WordKeyChecks.Framework.Get(CardStrings.Keys.MascotCalled, "pt", "expert"), "the framework's word files name it in each language");
        }
    }
}
