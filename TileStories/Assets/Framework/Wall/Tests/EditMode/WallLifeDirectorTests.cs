// Tests for WallLifeDirector: counts, slots, spotlight and Calm.
// wall-life.js lifeStates, lifeFire: test11w, test12r, test12q, WallTime's When. The policy holds: never more loops than it allows, then a use waits; Calm and Reduced still every loop; the Lab's resting uses: 3 loops, 3 runs.
// The kit's clock (LifeClock): the wall lost, a wall-bound recipe waits and an item's plays on; a hitch steps at most LifeHandle.MaxStepS.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallLifeDirectorTests
    {
        private static LifeUse U(string id, LifeTrigger trig, double run, string place = "", bool showcase = false, double min = 6, double max = 11,
            double wipe = 0, double dur = 0, bool still = false, double start = 0) => new LifeUse
        {
            Id = id, Trigger = trig, RunS = run, Place = place, Showcase = showcase, EveryMinS = min, EveryMaxS = max, WipeS = wipe, DurS = dur, Still = still, StartS = start,
        };

        private static List<LifeUse> Resting() => new List<LifeUse>
        {
            U("sky", LifeTrigger.Loop, 2), U("curtain", LifeTrigger.Loop, 4), U("river", LifeTrigger.Loop, 2),
            U("birds", LifeTrigger.Every, 3, min: 1, max: 2), new LifeUse { Id = "guest", Trigger = LifeTrigger.Every, RunS = 3.9, EveryMinS = 1, EveryMaxS = 2, HideOnCard = true },
            U("tram", LifeTrigger.Every, 2.5, min: 1, max: 2),
        };

        private static LifeUseState Of(List<LifeUseState> s, string id) => s.Single(x => x.Id == id);

        private static (int Max, HashSet<string> Ran, int Waits) Sample(List<LifeUse> uses, int loops, double seconds = 6, double step = 0.15)
        {
            var state = new LifeDirectorState();
            int max = 0, waits = 0;
            var ran = new HashSet<string>();
            for (double t = 0; t <= seconds; t += step)
            {
                var s = WallLifeDirector.Step(state, uses, new LifeContext { Now = t, Loops = loops }, () => 0.5);
                max = Math.Max(max, WallLifeDirector.Playing(s));
                waits = Math.Max(waits, s.Count(x => x.Waiting));
                foreach (var x in s.Where(x => x.Run >= 0 || x.Env > 0)) ran.Add(x.Id);
            }
            return (max, ran, waits);
        }

        [Test]
        public void Policy_NeverMoreLoopsThanThePolicy_At3AndAt1_ThenAUseWaits()
        {
            var at3 = Sample(Resting(), 3);
            Assert.LessOrEqual(at3.Max, 3, "test11w [life]: sampled over 6 s");
            Assert.AreEqual(3, at3.Max, "the slots are used");
            Assert.IsTrue(at3.Ran.Contains("birds") || at3.Ran.Contains("tram") || at3.Ran.Contains("guest"), "an occasional run gets its slot");
            var at1 = Sample(Resting(), 1);
            Assert.AreEqual(1, at1.Max);
            Assert.Greater(at1.Waits, 0, "then a use waits");
        }

        [Test]
        public void TierOff_TheKindIsLeftOut_ItsReasonSaid_TheOthersKeepTheirSlots()
        {
            var uses = Resting();
            uses.Single(u => u.Id == "birds").TierOff = "off on a low phone (its kind's budget)";
            var state = new LifeDirectorState();
            List<LifeUseState> s = null;
            bool birdsRan = false;
            for (double t = 0; t <= 6; t += 0.15)
            {
                s = WallLifeDirector.Step(state, uses, new LifeContext { Now = t, Loops = 3 }, () => 0.5);
                birdsRan |= Of(s, "birds").Run >= 0 || Of(s, "birds").Env > 0;
            }
            Assert.IsFalse(birdsRan, "Off on this tier: never plays");
            Assert.AreEqual(("off on a low phone (its kind's budget)", false), (Of(s, "birds").Paused, Of(s, "birds").On));
            Assert.AreEqual("", Of(s, "tram").Paused, "the other kinds play");
        }

        [Test]
        public void LoopCap_TheContinuousHostsLeaveOneSlotToAnOccasionalRun()
        {
            var state = new LifeDirectorState();
            var s = WallLifeDirector.Step(state, Resting(), new LifeContext { Now = 0.1, Loops = 3 }, () => 0.5);
            Assert.AreEqual("sky,curtain", string.Join(",", s.Where(x => x.Trigger == LifeTrigger.Loop && x.Env > 0).Select(x => x.Id)), "two of three hosts play");
            Assert.IsTrue(Of(s, "river").Waiting);
            var due = WallLifeDirector.Step(state, Resting(), new LifeContext { Now = 1.3, Loops = 3 }, () => 0.5);
            Assert.AreEqual(0, Of(due, "birds").Run, "the birds take the free slot when due (0.5 + 0.5 x 1.5 s)");
            Assert.IsTrue(Of(due, "tram").Waiting, "the slots are full: the tram waits");
            var alone = WallLifeDirector.Step(new LifeDirectorState(), Resting().Where(u => u.Trigger == LifeTrigger.Loop).ToList(), new LifeContext { Now = 0.1, Loops = 3 }, () => 0.5);
            Assert.IsTrue(alone.All(x => x.Env > 0 && !x.Waiting), "with no occasional run in view all three hosts play");
            var idle = WallLifeDirector.Step(new LifeDirectorState(), Resting().Where(u => u.Trigger == LifeTrigger.Loop).ToList(), new LifeContext { Now = 0.1, Loops = 3, LoopsTaken = 1 }, () => 0.5);
            Assert.AreEqual(2, idle.Count(x => x.Env > 0), "test15n [idle]: an open float's idle takes one of the 3 loops in view");
            Assert.AreEqual(1, idle.Count(x => x.Waiting));
        }

        [Test]
        public void Still_AnOccasionalRunHides_ALoopShowsItsStillFrame_ARepaintItsEndAtOnce()
        {
            var uses = new List<LifeUse>
            {
                U("birds", LifeTrigger.Every, 3, still: true), U("curtain", LifeTrigger.Loop, 4, still: true),
                U("night", LifeTrigger.Reveal, 6.4, showcase: true, wipe: 2.4, still: true), U("layers", LifeTrigger.Stand, 2),
            };
            var state = new LifeDirectorState();
            List<LifeUseState> s = null;
            for (double t = 0; t <= 5; t += 0.25) s = WallLifeDirector.Step(state, uses, new LifeContext { Now = t, Loops = 3 }, () => 0);
            Assert.AreEqual((0.0, -1.0, false), (Of(s, "birds").Env, Of(s, "birds").Run, Of(s, "birds").Waiting), "a repeating row always hides");
            Assert.AreEqual((1.0, -1.0), (Of(s, "curtain").Env, Of(s, "curtain").Run), "a still frame, no run, no slot");
            Assert.AreEqual(1.0, Of(s, "night").Env, "the repainted panel, shown at once");
            Assert.AreEqual(1.0, Of(s, "layers").Env, "a standing use is there while in view");
            Assert.AreEqual(0, WallLifeDirector.Playing(s.Where(x => x.Id != "curtain")), "nothing runs");
        }

        [Test]
        public void When_OutsideIt_TheUseWaits_ItsWordsSaid_ThenPlaysAgainFromItsStart()
        {
            var night = U("night", LifeTrigger.Reveal, 6.4, showcase: true, wipe: 2);
            var state = new LifeDirectorState();
            var a = WallLifeDirector.Step(state, new[] { night }, new LifeContext { Now = 1 }, () => 0);
            Assert.AreEqual(0, Of(a, "night").T);
            WallLifeDirector.Step(state, new[] { night }, new LifeContext { Now = 2 }, () => 0);
            night.WhenFits = false;
            night.WhenWords = "until 1755";
            var b = WallLifeDirector.Step(state, new[] { night }, new LifeContext { Now = 3 }, () => 0);
            Assert.AreEqual((false, "its When (until 1755)"), (Of(b, "night").On, Of(b, "night").Paused));
            night.WhenFits = true;
            var c = WallLifeDirector.Step(state, new[] { night }, new LifeContext { Now = 10 }, () => 0);
            Assert.AreEqual((0.0, 0.0), (Of(c, "night").T, Of(c, "night").Env), "the reveal starts again when the time comes back");
            night.TimeWait = "not built yet";
            Assert.AreEqual("not built yet", Of(WallLifeDirector.Step(state, new[] { night }, new LifeContext { Now = 11 }, () => 0), "night").Paused);
        }

        [Test]
        public void AScene_SuspendsEveryUse()
        {
            var s = WallLifeDirector.Step(new LifeDirectorState(), Resting(), new LifeContext { Now = 1, Suspend = "The earthquake" }, () => 0);
            Assert.IsTrue(s.All(x => !x.On && x.Paused == "The earthquake" && x.Env == 0));
        }

        [Test]
        public void Spotlight_TheLoopsOutsideTheToldPlacePause_OneQuietLoopInside_AShowcaseAndAFocusPlay()
        {
            var uses = new List<LifeUse>
            {
                U("sky", LifeTrigger.Loop, 2), U("river", LifeTrigger.Loop, 2, place: "palace"), U("quay", LifeTrigger.Loop, 2, place: "palace"),
                U("colour", LifeTrigger.Reveal, 7, place: "palace", showcase: true, wipe: 3), U("window", LifeTrigger.Focus, 3.8, place: "gate", showcase: true, dur: 0.9),
            };
            var s = WallLifeDirector.Step(new LifeDirectorState(), uses, new LifeContext { Now = 1, Told = "palace", Spotlight = true }, () => 0);
            Assert.AreEqual("outside the told place", Of(s, "sky").Paused);
            Assert.IsTrue(Of(s, "river").On);
            Assert.AreEqual("one loop inside the told place", Of(s, "quay").Paused);
            Assert.IsTrue(Of(s, "colour").On, "a showcase inside plays");
            Assert.IsTrue(Of(s, "window").On, "a focus use is not paused by the spotlight");
            var asIs = WallLifeDirector.Step(new LifeDirectorState(), uses, new LifeContext { Now = 1, Told = "palace", Spotlight = false }, () => 0);
            Assert.IsTrue(asIs.All(x => x.Paused == ""), "As is: they play");
        }

        [Test]
        public void AStepsMoment_PlaysOnlyWhenFired_OneAtATime_AStaleFireDropped()
        {
            var uses = new List<LifeUse> { U("ships", LifeTrigger.Cue, 4), U("colour", LifeTrigger.Cue, 7.2, wipe: 3.2) };
            var state = new LifeDirectorState();
            Assert.AreEqual(-1, Of(WallLifeDirector.Step(state, uses, new LifeContext { Now = 1 }, () => 0), "ships").Run, "never fired, never plays");
            Assert.IsTrue(WallLifeDirector.Fire(state, uses, "ships", 2, "the word river"));
            Assert.IsFalse(WallLifeDirector.Fire(state, uses, "gone", 2), "a use the wall lacks");
            var a = WallLifeDirector.Step(state, uses, new LifeContext { Now = 2 }, () => 0);
            Assert.AreEqual((0.0, 1.0), (Of(a, "ships").Run, Of(a, "ships").Env));
            Assert.AreEqual("the word river", state.Runs["ships"].Why);
            WallLifeDirector.Fire(state, uses, "colour", 3);
            var b = WallLifeDirector.Step(state, uses, new LifeContext { Now = 3 }, () => 0);
            Assert.IsTrue(Of(b, "colour").Waiting, "one moment at a time");
            Assert.AreEqual(0.25, Of(b, "ships").Run, 1e-9);
            var c = WallLifeDirector.Step(state, uses, new LifeContext { Now = 6.5 }, () => 0);
            Assert.AreEqual(0.0, Of(c, "colour").Run, "after the ships' run");
            Assert.AreEqual(0.0, Of(c, "colour").Env, "a repaint opens over its wipe");
            Assert.AreEqual(0.5, Of(WallLifeDirector.Step(state, uses, new LifeContext { Now = 8.1 }, () => 0), "colour").Env, 1e-9);
            WallLifeDirector.Fire(state, uses, "ships", 20);
            var late = WallLifeDirector.Step(state, uses, new LifeContext { Now = 28.5 }, () => 0);
            Assert.AreEqual(-1, Of(late, "ships").Run, "a fire not played within 8 s is dropped");
            Assert.IsFalse(state.Fires.ContainsKey("ships"));
        }

        [Test]
        public void Reveals_AShowcaseWaitsForTheOneBefore()
        {
            var uses = new List<LifeUse> { U("night", LifeTrigger.Reveal, 6.4, showcase: true, wipe: 2.4), U("golden", LifeTrigger.Reveal, 7, showcase: true, wipe: 3) };
            var state = new LifeDirectorState();
            var a = WallLifeDirector.Step(state, uses, new LifeContext { Now = 0 }, () => 0);
            Assert.IsTrue(Of(a, "golden").Waiting);
            Assert.AreEqual(0.5, Of(WallLifeDirector.Step(state, uses, new LifeContext { Now = 1.2 }, () => 0), "night").Env, 1e-9);
            var b = WallLifeDirector.Step(state, uses, new LifeContext { Now = 2.5 }, () => 0);
            Assert.AreEqual((false, 0.0, 1.0), (Of(b, "golden").Waiting, Of(b, "golden").Env, Of(b, "night").Env), "after the night's wipe");
        }

        [Test]
        public void Focus_AWindowOpensOnItsPlacesTap_ClosesWithIt_UnlessItStaysOpen()
        {
            var w = U("window", LifeTrigger.Focus, 3.8, place: "gate", showcase: true, dur: 1);
            var state = new LifeDirectorState();
            Assert.AreEqual(0, Of(WallLifeDirector.Step(state, new[] { w }, new LifeContext { Now = 1 }, () => 0), "window").Env, "shut until focused");
            WallLifeDirector.Step(state, new[] { w }, new LifeContext { Now = 2, Focus = "gate", FocusT0 = 2 }, () => 0);
            Assert.AreEqual(1 - Math.Pow(0.5, 3), Of(WallLifeDirector.Step(state, new[] { w }, new LifeContext { Now = 2.5, Focus = "gate", FocusT0 = 2 }, () => 0), "window").Env, 1e-9);
            WallLifeDirector.Step(state, new[] { w }, new LifeContext { Now = 4 }, () => 0);
            Assert.AreEqual(0, Of(WallLifeDirector.Step(state, new[] { w }, new LifeContext { Now = 5.5 }, () => 0), "window").Env, 1e-9, "closed with the card");
            var stays = U("window", LifeTrigger.Focus, 3.8, place: "gate", dur: 1);
            stays.CloseOnUnfocus = false;
            var s2 = new LifeDirectorState();
            WallLifeDirector.Step(s2, new[] { stays }, new LifeContext { Now = 2, Focus = "gate", FocusT0 = 2 }, () => 0);
            WallLifeDirector.Step(s2, new[] { stays }, new LifeContext { Now = 4 }, () => 0);
            Assert.AreEqual(1, Of(WallLifeDirector.Step(s2, new[] { stays }, new LifeContext { Now = 6 }, () => 0), "window").Env, 1e-9, "stays open");
        }

        [Test]
        public void EveryNM_TheFirstRunAfterItsStart_TheNextAfterItsRunAndItsWait_AGuestWaitsWhileACardIsOpen()
        {
            var birds = U("birds", LifeTrigger.Every, 3, min: 6, max: 11, start: 1);
            var state = new LifeDirectorState();
            Assert.AreEqual(-1, Of(WallLifeDirector.Step(state, new[] { birds }, new LifeContext { Now = 1.4 }, () => 0), "birds").Run, "not before its start + 0.5 s");
            Assert.AreEqual(0, Of(WallLifeDirector.Step(state, new[] { birds }, new LifeContext { Now = 1.5 }, () => 0), "birds").Run);
            Assert.AreEqual(1.5 + 3 + 6, state.Runs["birds"].Next, 1e-9, "its run, then 6 to 11 s (the draw 0: 6)");
            var guest = new LifeUse { Id = "guest", Trigger = LifeTrigger.Every, RunS = 3.9, EveryMinS = 14, EveryMaxS = 22, HideOnCard = true };
            var g = new LifeDirectorState();
            var s = WallLifeDirector.Step(g, new[] { guest }, new LifeContext { Now = 3, CardOpen = true }, () => 1);
            Assert.AreEqual((-1.0, 4.2), (Of(s, "guest").Run, g.Runs["guest"].Next), "a guest that hides on a card waits 1.2 s");
            Assert.AreEqual(0, Of(WallLifeDirector.Step(g, new[] { guest }, new LifeContext { Now = 4.2 }, () => 1), "guest").Run);
            Assert.AreEqual(4.2 + 3.9 + 22, g.Runs["guest"].Next, 1e-9, "the draw 1: 22 s");
        }

        [Test]
        public void TheCarriagesWhen_ThroughWallTimesTimeTagRule_PlaysAtCirca1700_WaitsAtToday()
        {
            var years = new TimeAxisDefinition
            {
                id = "years", kind = TimeAxisKinds.Years, home = "c1700",
                stops = new List<TimeStop> { new TimeStop { id = "c1700", date = "c. 1700" }, new TimeStop { id = "quake", date = "1755" }, new TimeStop { id = "today", date = "today" } },
            };
            var time = new TimeRule(new WallTimeDefinition { axes = new List<TimeAxisDefinition> { years } }, 2026);
            var when = LabWallFixture.WallUses().Single(u => u.id == "ow4").when;
            var carriage = U("ow4", LifeTrigger.Every, 22, min: 10, max: 18);
            var state = new LifeDirectorState();
            foreach (var (stop, plays) in new[] { (0.0, true), (2.0, false), (1.0, true) })
            {
                carriage.WhenFits = TimeTagRule.Fits(time, when, new TimePoint(new Dictionary<string, double> { { "years", stop } }));
                carriage.WhenWords = TimeTagRule.Words(time, when, "en");
                var s = Of(WallLifeDirector.Step(state, new[] { carriage }, new LifeContext { Now = 1 }, () => 0), "ow4");
                Assert.AreEqual(plays, s.Paused == "", "at stop " + stop + ": " + s.Paused);
            }
            Assert.IsTrue(TimeTagRule.FitsHome(time, when), "at home the carriage counts in the resting budget");
            Assert.AreEqual("until 1755", carriage.WhenWords);
        }

        [Test]
        public void TheKitsClock_TheWallLost_AWallBoundRecipeWaits_AnItemsPlaysOn_AHitchStepsAtMostMaxStepS()
        {
            var full = new TileStories.Services.MotionResolved(false, false, TileStories.Services.MotionReason.None);
            var recipe = LifeRecipeRule.Of(LifeRecipeRule.Highlight);
            var item = new LifeHandle(recipe, LifeTarget.Item(null, null, null, UnityEngine.Vector2.one * 20), "", null) { Length = 9 };
            var place = new LifeHandle(recipe, LifeTarget.Place(null, "p"), "", null) { Length = 9 };
            var clock = new LifeClock();
            try
            {
                clock.Add(item, full, null);
                clock.Add(place, full, null);
                Assert.IsTrue(place.WallBound && !item.WallBound, "precondition: a place waits for the wall, an item does not");
                for (int i = 0; i < 4; i++) clock.Step(new WallLifeFrame { Dt = 0.05, Motion = full, Suspend = "the wall is out of view" });
                Assert.AreEqual(0.2, item.T, 1e-9, "the item's effect keeps playing while the wall is lost");
                Assert.AreEqual(0, place.T, "the place's effect waits for the wall");
                clock.Step(new WallLifeFrame { Dt = 2, Motion = full });
                Assert.AreEqual(LifeHandle.MaxStepS, place.T, 1e-9, "the wall found: it plays on, a 2 s hitch steps at most MaxStepS");
                Assert.AreEqual(0.2 + LifeHandle.MaxStepS, item.T, 1e-9);
                place.Stop();
                clock.Step(new WallLifeFrame { Dt = 0.05, Motion = full });
                Assert.AreEqual(1, clock.Handles.Count, "a stopped handle leaves the clock");
            }
            finally
            {
                clock.StopAll();
            }
            Assert.IsTrue(item.Root == null && place.Root == null, "no object left behind");
        }
    }
}
