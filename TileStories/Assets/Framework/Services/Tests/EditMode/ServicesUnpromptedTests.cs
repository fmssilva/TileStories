using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The one manager of everything unprompted (the Lab's services/unprompted-plan.js, unprompted.js, round L2e; test15q [unprompted]'s
    // kernels): the Lab's 36 records registered (LabUnpromptedFixture), the manager's answers for every record over 7 slots x 5 pace states
    // compared with the Lab's own, the next one, the dock's order, the burst, the manager's state through a run of calls
    [Category("Services")]
    public class ServicesUnpromptedTests
    {
        private static readonly UnpromptedSlot[] Slots =
        {
            new UnpromptedSlot(), new UnpromptedSlot { Notices = new[] { "net.notice" } }, new UnpromptedSlot { Safety = true, Notices = new[] { "spot.back" } },
            new UnpromptedSlot { Showing = "suggest.look" }, new UnpromptedSlot { Answer = true }, new UnpromptedSlot { Busy = "the welcome plays" }, null,
        };

        // The fixture's pace states (minutes in the Lab's ms, here visit seconds): open at 20:00, the first minute, the gap (last at
        // 18:00), done (the thing shown this visit), off (How often Off, a show already offered)
        private static (OfferPaceState Pace, bool Done, double Now)[] States() => new[]
        {
            (new OfferPaceState { Often = "sometimes", T0 = 0 }, false, 20 * 60.0),
            (new OfferPaceState { Often = "sometimes", T0 = 0 }, false, 1 * 60.0),
            (new OfferPaceState { Often = "sometimes", T0 = 0, Last = 18 * 60 }, false, 20 * 60.0),
            (new OfferPaceState { Often = "sometimes", T0 = 0 }, true, 20 * 60.0),
            (new OfferPaceState { Often = "off", T0 = 0, Shows = 1 }, false, 20 * 60.0),
        };

        private static OfferKind? Kind(string k) => k == "" ? (OfferKind?)null : (OfferKind)Enum.Parse(typeof(OfferKind), k, true);

        private static UnpromptedDecl Decl((string Id, string Cls, string Kind, int Priority, string Pace, bool Once, bool HoldsWhileDrawn, string Name, string Node, string Unity, string Planned, bool Silent, string Module, string May) r) =>
            new UnpromptedDecl(r.Id, (UnpromptedClass)Enum.Parse(typeof(UnpromptedClass), r.Cls, true), (UnpromptedPace)Enum.Parse(typeof(UnpromptedPace), r.Pace, true),
                r.Priority, r.Name, r.Node, r.Unity, Kind(r.Kind), r.Once, r.HoldsWhileDrawn, r.Planned, r.Silent);

        private static UnpromptedRegistry Lab()
        {
            var reg = new UnpromptedRegistry();
            foreach (var r in LabUnpromptedFixture.Records) reg.Register(Decl(r));
            return reg;
        }

        private static string Say(PaceAnswer a) => (a.Ok ? "ok" : "no") + "|" + a.Why + "|" + (a.At.HasValue ? a.At.Value.ToString(CultureInfo.InvariantCulture) : "");

        [Test]
        public void Registry_TheLabs36Records_InTheManagersOrder_EachRegisteredOnce()
        {
            var reg = Lab();
            Assert.AreEqual(36, reg.All.Count, "J section 9's things (test15q: at least 34)");
            Assert.IsTrue(reg.All.All(d => d.Name != "" && d.Node != "" && d.Owner != ""), "each with its name, owner node and Unity owner");
            CollectionAssert.AreEqual(LabUnpromptedFixture.Order, reg.InOrder.Select(d => d.Id).ToArray(), "unpromptedList: class, then priority (a tie: the Lab's order)");
            CollectionAssert.AreEqual(LabUnpromptedFixture.Classes, Enum.GetNames(typeof(UnpromptedClass)).Select(n => n.ToLowerInvariant()).ToArray(), "UNPROMPTED_CLASSES, the one order");
            CollectionAssert.AreEqual(LabUnpromptedFixture.Paces, Enum.GetNames(typeof(UnpromptedPace)).Select(n => n.ToLowerInvariant()).ToArray());
            var p = "{\"gap_min\":{\"rarely\":" + OfferPaceRule.RarelyGapMin + ",\"sometimes\":" + OfferPaceRule.SometimesGapMin + "},\"first_min\":" + OfferPaceRule.FirstMin +
                ",\"solemn_min\":" + OfferPaceRule.SolemnMin + ",\"asks_max\":" + OfferPaceRule.AsksMax + ",\"notnow_max\":" + OfferPaceRule.NotNowMax + ",\"ignored\":" + OfferPaceRule.IgnoredToDouble +
                ",\"fold_s\":" + OfferPaceRule.FoldS + ",\"order\":[\"ask\",\"ambient\",\"look\"],\"show_max\":" + OfferPaceRule.ShowMax + ",\"show_gap_min\":" + OfferPaceRule.ShowGapMin + "}";
            Assert.AreEqual(LabUnpromptedFixture.PaceJson, p, "UNPROMPTED_PACE.offer: the pace moved from suggest-plan.js is OfferPaceRule's");
            Assert.Throws<ArgumentException>(() => reg.Register(new UnpromptedDecl("net.notice", UnpromptedClass.Notice, UnpromptedPace.State, 1, "n", "app.policy", "X")), "twice");
            Assert.Throws<ArgumentException>(() => reg.Register(new UnpromptedDecl("x.offer", UnpromptedClass.Offer, UnpromptedPace.Offer, 1, "x", "guide.the-mascot-speaks-up", "X")), "an offer pace needs its kind");
        }

        [Test]
        public void May_EveryRecordOverEverySlotAndPace_AsTheLab()
        {
            var reg = Lab();
            var states = States();
            int n = 0;
            foreach (var r in LabUnpromptedFixture.Records)
            {
                var want = r.May.Split(';');
                var d = reg.Of(r.Id);
                for (int s = 0; s < Slots.Length; s++)
                    for (int t = 0; t < states.Length; t++)
                    {
                        var slot = Slots[s] ?? new UnpromptedSlot { Showing = r.Id };
                        var done = states[t].Done ? new HashSet<string> { r.Id } : new HashSet<string>();
                        Assert.AreEqual(want[s * states.Length + t], Say(UnpromptedRule.May(d, slot, states[t].Pace, done, states[t].Now)),
                            r.Id + " in slot " + LabUnpromptedFixture.SlotNames[s] + ", pace " + LabUnpromptedFixture.StateNames[t]);
                        n++;
                    }
            }
            Assert.AreEqual(36 * 7 * 5, n);
            Assert.AreEqual("no|not registered|", Say(UnpromptedRule.May(null, null, null, null, 0)));
        }

        [Test]
        public void Next_OverTheSlotsClients_AsTheLab()
        {
            var clients = Lab().All.Where(d => !UnpromptedRule.IsSystem(d)).ToList();
            var states = States();
            for (int s = 0; s < Slots.Length; s++)
                for (int t = 0; t < states.Length; t++)
                {
                    var slot = Slots[s] ?? new UnpromptedSlot { Showing = "route.doors" };
                    var done = states[t].Done ? new HashSet<string> { "route.doors" } : new HashSet<string>();
                    Assert.AreEqual(LabUnpromptedFixture.Next[s].Split(';')[t], UnpromptedRule.Next(clients, slot, states[t].Pace, done, states[t].Now)?.Id ?? "",
                        "slot " + LabUnpromptedFixture.SlotNames[s] + ", pace " + LabUnpromptedFixture.StateNames[t]);
                }
        }

        [Test]
        public void TheRules_test15q_NoticesHoldOffers_SafetyFirst_OneAtATime_TheBurst_TheDock()
        {
            var o = new UnpromptedDecl("x.offer", UnpromptedClass.Offer, UnpromptedPace.Offer, 0, "o", "guide.the-mascot-speaks-up", "X", OfferKind.Look);
            var a = new UnpromptedDecl("x.ask", UnpromptedClass.Ask, UnpromptedPace.Offer, 0, "a", "guide.the-mascot-speaks-up", "X", OfferKind.Ask);
            var nt = new UnpromptedDecl("x.note", UnpromptedClass.Notice, UnpromptedPace.State, 0, "n", "app.policy", "X");
            var sf = new UnpromptedDecl("x.safe", UnpromptedClass.Safety, UnpromptedPace.State, 0, "s", "places.the-wall.standing", "X");
            var st = new OfferPaceState { Often = "sometimes", T0 = -1e6 };
            var none = new HashSet<string>();
            Assert.IsTrue(UnpromptedRule.May(o, new UnpromptedSlot(), st, none, 0).Ok, "free");
            var held = UnpromptedRule.May(o, new UnpromptedSlot { Notices = new[] { "net.notice" } }, st, none, 0);
            Assert.IsFalse(held.Ok);
            StringAssert.Contains("system notice", held.Why, "a system notice holds every offer back");
            Assert.IsFalse(UnpromptedRule.May(nt, new UnpromptedSlot { Safety = true }, st, none, 0).Ok, "a safety notice beats a notice");
            Assert.IsTrue(UnpromptedRule.May(sf, new UnpromptedSlot { Safety = true, Notices = new[] { "x" } }, st, none, 0).Ok);
            Assert.IsFalse(UnpromptedRule.May(o, new UnpromptedSlot { Showing = "x.ask" }, st, none, 0).Ok, "one at a time");
            Assert.IsFalse(UnpromptedRule.May(o, new UnpromptedSlot { Answer = true }, st, none, 0).Ok, "the visitor's answer holds them");
            Assert.IsTrue(UnpromptedRule.May(nt, new UnpromptedSlot { Showing = "x.ask", Answer = true }, st, none, 0).Ok, "a notice never waits");
            Assert.AreEqual("x.note", UnpromptedRule.Next(new[] { o, nt, a }, new UnpromptedSlot(), st, none, 0).Id, "notice > ask > offer");
            Assert.IsNull(UnpromptedRule.Next(new[] { o, a }, new UnpromptedSlot { Notices = new[] { "n" } }, st, none, 0));
            var reg = Lab();
            var burst = new[] { "net.notice", "guide.ask", "suggest.look", "time.offer" };
            Assert.AreEqual("net.notice,guide.ask,suggest.look,time.offer", string.Join(",", burst.Select(reg.Of).OrderBy(UnpromptedRule.Rank).Select(d => d.Id)), "the burst's order");
            Assert.AreEqual("net.notice,main.hint,pack.offer", string.Join(",", UnpromptedRule.Dock(reg, new[] { "pack.offer", "net.notice", "main.hint" })), "the dock: class and priority");
            CollectionAssert.AreEqual(LabUnpromptedFixture.Dock, UnpromptedRule.Dock(reg, reg.All.Where(UnpromptedRule.IsSystem).Select(d => d.Id)), "every system notice's place in the dock");
            Assert.Less(UnpromptedRule.DockOrder(reg, "net.notice", "unregistered"), 0, "an unknown id counts as a plain notice");
        }

        [Test]
        public void TheManagersState_ThroughARunOfCalls_AsTheLab()
        {
            var reg = Lab();
            var st = new UnpromptedState();
            foreach (var r in LabUnpromptedFixture.Run)
            {
                double now = r.AtMin * 60;
                string ev;
                if (r.Call == "notice")
                {
                    var o = UnpromptedRule.Notice(st, r.Id, r.A == "true", r.B == "true");
                    ev = o == null ? "" : r.Id + ":" + (o == UnpromptedOutcome.Shown ? "shown" : "ended");
                }
                else
                {
                    var outcome = (UnpromptedOutcome)Enum.Parse(typeof(UnpromptedOutcome), r.A == "notnow" ? "NotNow" : r.A, true);
                    UnpromptedRule.After(st, reg.Of(r.Id), outcome, now, r.B == "" ? (OfferKind?)null : Kind(r.B));
                    ev = r.Id + ":" + r.A;
                }
                var p = st.Offer;
                string offer = string.Join(",", F(p.Last), p.Asks, p.Ignored, p.NotNow, p.Shows, F(p.LastBig), p.LastBigKind?.ToString().ToLowerInvariant() ?? "");
                string at = r.Call + " " + r.Id + " " + r.A + " at " + r.AtMin;
                Assert.AreEqual((r.Notices, r.Marks, r.Showing, r.Done, r.Offer, r.Events),
                    (string.Join("+", st.Notices), string.Join("+", st.Marks), st.Showing, string.Join("+", st.Done.OrderBy(x => x, StringComparer.Ordinal)), offer, ev), at);
            }
        }

        private static string F(double? v) => v.HasValue ? v.Value.ToString(CultureInfo.InvariantCulture) : "";

        [Test]
        public void TheSlot_ItsClientWhileDrawn_FoldsWithoutAView_FreeHoldsBusy_ThePaceNow_ANewVisit()
        {
            var reg = Lab();
            var st = new UnpromptedState();
            UnpromptedRule.After(st, reg.Of("suggest.look"), UnpromptedOutcome.Shown, 100);
            Assert.AreEqual("suggest.look", UnpromptedRule.Showing(st, reg, id => id == "suggest.look", 300, false), "drawn: it holds the slot");
            Assert.AreEqual("guidance.tip", UnpromptedRule.Showing(st, reg, id => false, 300, true), "gone: the slot is free (a tip shows)");
            Assert.AreEqual("", st.Showing);
            UnpromptedRule.After(st, reg.Of("route.addstop"), UnpromptedOutcome.Shown, 100);
            Assert.AreEqual("route.addstop", UnpromptedRule.Showing(st, reg, id => false, 107.9, false), "no view: it holds the slot until it folds");
            Assert.AreEqual("", UnpromptedRule.Showing(st, reg, id => false, 108, false), "8 s");
            UnpromptedRule.Notice(st, "spot.back", true, false);
            UnpromptedRule.Notice(st, "net.notice", true, true);
            var slot = UnpromptedRule.Slot(st, reg, "", false, "");
            Assert.AreEqual((true, "spot.back"), (slot.Safety, string.Join("+", slot.Notices)), "a mark holds nothing");
            Assert.IsFalse(UnpromptedRule.Free(slot));
            Assert.AreEqual("A step back (too close to the wall)", UnpromptedRule.Holds(reg, slot, "guidance.tip"), "by its Editor name");
            UnpromptedRule.Notice(st, "spot.back", false, false);
            slot = UnpromptedRule.Slot(st, reg, "guide.ask", false, "");
            Assert.AreEqual("In-tour asks: interests, quiz, together, captions", UnpromptedRule.Holds(reg, slot, "guidance.tip"));
            Assert.IsNull(UnpromptedRule.Holds(reg, slot, "guide.ask"), "its own showing holds nothing");
            Assert.IsTrue(UnpromptedRule.Free(UnpromptedRule.Slot(st, reg, "", false, "")), "only a mark in the dock: free");
            Assert.IsFalse(UnpromptedRule.Free(UnpromptedRule.Slot(st, reg, "guide.ask", false, "")), "a client in the slot: not free");
            Assert.AreEqual("the first pages run", UnpromptedRule.Busy(true, true, true, true));
            Assert.AreEqual("never over a sentence: the guide is speaking", UnpromptedRule.Busy(false, true, true, false));
            Assert.AreEqual(("the welcome plays", "On tap is open", ""), (UnpromptedRule.Busy(false, false, true, true), UnpromptedRule.Busy(false, false, false, true), UnpromptedRule.Busy(false, false, false, false)));
            var pace = UnpromptedRule.PaceNow(new UnpromptedState(), "", 0, false, 0);
            Assert.AreEqual(("sometimes", (double?)null), (pace.Often, pace.SolemnEnd), "a Solemn end of 0 is none");
            Assert.IsTrue(UnpromptedRule.May(reg.Of("route.ambient"), new UnpromptedSlot(), pace, st.Done, 60).Ok, "the ambient offer at 1:00, no Solemn scene");
            Assert.AreEqual("after a solemn scene", OfferPaceRule.May(new OfferPaceState { T0 = 0, SolemnEnd = 0 }, 60, OfferKind.Ambient).Why, "unmapped, a 0 would hold it");
            st.Done.Add("route.doors");
            UnpromptedRule.ForVisit(st, "v2");
            Assert.AreEqual((0, (double?)null), (st.Done.Count, st.Offer.Last), "a new visit starts again");
            UnpromptedRule.After(st, reg.Of("suggest.look"), UnpromptedOutcome.Shown, 5);
            UnpromptedRule.ForVisit(st, "v2");
            Assert.AreEqual(1, st.Done.Count, "the same visit keeps its memory");
            UnpromptedRule.Forgotten(st);
            Assert.AreEqual(("", (string)null), (st.Showing, st.Visit), "New visitor: nothing shown, the visit forgotten");
            Assert.AreEqual("shown", UnpromptedRule.After(st, reg.Of("consent"), UnpromptedOutcome.Shown, 1), "each outcome a study event");
            Assert.IsNull(UnpromptedRule.After(st, reg.Of("consent"), UnpromptedOutcome.Ended, 2));
            Assert.Throws<ArgumentException>(() => UnpromptedRule.After(st, null, UnpromptedOutcome.Shown, 0));
        }

        [Test]
        public void TheEditorRow_EachThingsLine_InTheManagersOrder()
        {
            var reg = Lab();
            var ar = UnpromptedRule.Row(reg.Of("ar.state"));
            Assert.AreEqual(("(planned, L3 (M3)) The AR session's seven states", "System notice · while its state holds"), (ar.Name, ar.Value));
            StringAssert.StartsWith("Its owner: ArStateNoticeView. A system notice", ar.Help);
            var ask = UnpromptedRule.Row(reg.Of("guide.ask"));
            Assert.AreEqual("Ask · the offer pace (How often, 7.4)", ask.Value);
            StringAssert.Contains("waits for the one slot", ask.Help);
            Assert.IsTrue(reg.Of("bright.light").Silent, "Bright light: a silent state");
        }
    }
}
