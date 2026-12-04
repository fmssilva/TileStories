using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // The one clock (TimeState). Ports tests/test14f.js [clock], and the pure kernels of the browser checks tests/test14z.js [ids]
    // (stop ids survive an Accept and its Undo) and [rules] (home after a pause).
    [Category("WallTime")]
    public class WallTimeStateTests
    {
        private TimeRule _time;
        private TimeState _state;
        private List<TimeMoved> _moves;

        [SetUp]
        public void Build()
        {
            _time = LabWallTimeFixture.Rule();
            _state = new TimeState(_time, LabWallTimeFixture.Clock);
            _moves = new List<TimeMoved>();
            _state.Changed += _moves.Add;
        }

        private int Index(string id) => _time.StopIndex(LabWallTimeFixture.YearsId, id);

        // Lab test14f [clock] a move with no by is refused (it throws): no surface moves the wall's time unnamed
        [Test]
        public void MoveWithoutAMover_IsRefused()
        {
            var e = Assert.Throws<ArgumentException>(() => _state.SetTime(LabWallTimeFixture.YearsId, 1, default));
            StringAssert.Contains("who moves", e.Message);
            Assert.Throws<ArgumentException>(() => _state.SetZoom("hl_quake", 1, default));
            CollectionAssert.IsEmpty(_moves);
        }

        // Lab test14f [clock] the state starts at home (c. 1700); setTime moves it, says who (the visitor), emits timeChanged once;
        // the same value emits nothing; timeHome takes it back
        [Test]
        public void StartsAtHome_MovesOnce_SameValueIsSilent_HomeTakesItBack()
        {
            Assert.AreEqual(Index("c1700"), _state.ValueOf(LabWallTimeFixture.YearsId));
            Assert.IsTrue(_state.SetTime(LabWallTimeFixture.YearsId, Index("rebuild"), TimeMover.Visitor));
            Assert.AreEqual(1, _moves.Count);
            Assert.IsFalse(_state.SetTime(LabWallTimeFixture.YearsId, Index("rebuild"), TimeMover.Visitor));
            Assert.AreEqual(1, _moves.Count);
            Assert.AreEqual((double)Index("rebuild"), _state.ValueOf(LabWallTimeFixture.YearsId));
            Assert.AreEqual(TimeMover.Visitor, _state.By);
            Assert.AreEqual(LabWallTimeFixture.Clock(), _state.At);
            Assert.IsTrue(_state.Away());

            _state.Home();
            Assert.AreEqual((double)Index("c1700"), _state.ValueOf(LabWallTimeFixture.YearsId));
            Assert.AreEqual(TimeMover.Home, _state.By);
            Assert.IsFalse(_state.Away());
        }

        // Lab test14z [ids] (its pure kernel): the wall at 1758; Accept adds a stop before it: the wall stays at 1758 (its index one
        // on); Undo takes the stop away: still 1758, never home (TimeState keeps stop ids)
        [Test]
        public void AcceptAndUndo_NeverMoveTheWall()
        {
            var before = Clone(_time.Definition);
            _state.SetTime(LabWallTimeFixture.YearsId, Index("rebuild"), TimeMover.Visitor);
            double v0 = _state.ValueOf(LabWallTimeFixture.YearsId);
            int n0 = _time.Axis(LabWallTimeFixture.YearsId).stops.Count;

            var years = _time.Axis(LabWallTimeFixture.YearsId);
            var first = TimeProposalRule.Proposals(_time, years, LabWallTimeFixture.ProposalPlaces(), null, LabWallTimeFixture.Media(), LabWallTimeFixture.Languages)[0];
            TimeProposalRule.Accept(_time, years, first);
            Assert.AreEqual(n0 + 1, years.stops.Count, "precondition: Accept added a stop");
            Assert.AreEqual(v0 + 1, _state.ValueOf(LabWallTimeFixture.YearsId));
            Assert.AreEqual("rebuild", years.stops[TimeRule.StopAt(years, _state.ValueOf(LabWallTimeFixture.YearsId))].id);
            Assert.AreEqual(1758, _time.Year(years, _state.ValueOf(LabWallTimeFixture.YearsId)));

            // Undo puts the document's earlier text back: a new definition object
            _state.UseRule(new TimeRule(before, LabWallTimeFixture.NowYear));
            var restored = _state.Rule.Axis(LabWallTimeFixture.YearsId);
            Assert.AreEqual(n0, restored.stops.Count);
            Assert.AreEqual(v0, _state.ValueOf(LabWallTimeFixture.YearsId));
            Assert.AreEqual(1758, _state.Rule.Year(restored, _state.ValueOf(LabWallTimeFixture.YearsId)));
            Assert.IsTrue(_state.Away());
        }

        // Lab test14z [rules] (its pure kernel): Home after a pause, 10 min: 11 minutes paused, the wall home; Never (0): two hours
        // paused, it stays
        [Test]
        public void PauseHome_AfterTheWallsMinutes_NeverWhenZero()
        {
            var tenMinutes = new WallTimeRules { home_min = 10 };
            Assert.IsTrue(_time.PauseHome(TimeSpan.FromMinutes(11), tenMinutes));
            Assert.IsFalse(_time.PauseHome(TimeSpan.FromMinutes(9), tenMinutes));
            Assert.IsFalse(_time.PauseHome(TimeSpan.FromMinutes(120), new WallTimeRules { home_min = 0 }));
        }

        // A deep copy of the definition (the document's earlier text, as Undo restores it)
        private static WallTimeDefinition Clone(WallTimeDefinition d) => new WallTimeDefinition
        {
            axes = d.axes.Select(a => new TimeAxisDefinition
            {
                id = a.id, kind = a.kind, name = a.name, home = a.home, scale = a.scale, cyclic = a.cyclic, real_hour = a.real_hour, hours = a.hours,
                highlights = a.highlights, stops = a.stops.ToList()
            }).ToList(),
            loupe = d.loupe, hidden = d.hidden.ToList(), rules = d.rules, date_offers = d.date_offers
        };
    }
}
