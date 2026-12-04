using System.Collections.Generic;
using NUnit.Framework;
using TileStories.WallTime;
using TileStories.Data;

namespace TileStories.Editor.Tests
{
    // A place across the dates: its record's time facts (PlaceTimeRule.FactsOf), its marker's presence under the wall's mode
    // (PlacePresenceRule.At, the Lab's twlAlpha / twlPlace) and its Wall Life's wait (PlacePresenceRule.LifeWait, the Lab's life.timeWait).
    [Category("WallTime")]
    public class WallTimePresenceTests
    {
        private static TimeRule Rule() => LabWallTimeFixture.Rule();

        private static POIData Place(int built, int lostIn = 0, string today = "", string level = null, float pct = 0, bool status = false) =>
            new POIData
            {
                id = "p", built = built > 0 ? new List<int> { built } : new List<int>(), lost_in = lostIn, today = new PlaceToday { state = today },
                has_status = status, status_level_key = level, status_pct = pct,
            };

        [Test]
        public void TheRecordsFacts_BuiltLostToday_AndItsConditionOnTheWallsScale()
        {
            var facts = PlaceTimeRule.FactsOf(Place(1520, 1755, PlaceTodayStates.Gone, "b", 0, true), new[] { "a", "b", "c", "d" });
            CollectionAssert.AreEqual(new[] { 1520 }, facts.BuiltYears);
            Assert.AreEqual(1755, facts.LostYear);
            Assert.AreEqual("gone", facts.TodayState);
            Assert.AreEqual((1, 4), (facts.ConditionStep, facts.ConditionSteps), "its level's place on the wall's outline levels");
            var stock = PlaceTimeRule.FactsOf(Place(0, 0, "", null, 80, true), new string[0]);
            Assert.AreEqual((4, PlaceTimeRule.StockConditionSteps), (stock.ConditionStep, stock.ConditionSteps), "no levels: the stock ramp by its percentage");
            Assert.IsNull(stock.LostYear, "lost_in 0: none");
            Assert.AreEqual(-1, PlaceTimeRule.FactsOf(Place(0), new string[0]).ConditionStep, "no status: no condition");
            var unknown = Place(0, 0, "", null, 50, true);
            unknown.status_unknown = true;
            Assert.AreEqual(-1, PlaceTimeRule.FactsOf(unknown, new string[0]).ConditionStep, "an unknown fate: no condition");
        }

        // Before it was built: hidden (Hide), a ghost (Ghost) or shown (Always); after it is lost: hollow at full or faded; the year tag
        // short, full or none, never for Fun; standing: shown, no tag
        [Test]
        public void TheMarker_FollowsTheWallsMode_BeforeBuilt_AndOnceGone()
        {
            var time = Rule();
            var facts = PlaceTimeRule.FactsOf(Place(1520, 1700), new string[0]);
            var mode = new TimeMarkersSettings();
            var before = PlacePresenceRule.At(time, facts, 1147, mode, "expert");
            Assert.AreEqual((PlaceTimeState.Before, 0.0, false), (before.State, before.Alpha, before.Ghost), "Hide by default");
            mode.mode = TimeMarkerModes.Ghost;
            var ghost = PlacePresenceRule.At(time, facts, 1147, mode, "expert");
            Assert.AreEqual((PlacePresenceRule.GhostAlpha, true), (ghost.Alpha, ghost.Ghost));
            mode.mode = TimeMarkerModes.Always;
            Assert.AreEqual(1.0, PlacePresenceRule.At(time, facts, 1147, mode, "expert").Alpha);

            var gone = PlacePresenceRule.At(time, facts, 1758, mode, "expert");
            Assert.AreEqual((PlaceTimeState.Gone, 1.0, true, LostTagForm.Short, (double?)1700), (gone.State, gone.Alpha, gone.Hollow, gone.Tag, gone.LostIn), "Hollow and Short by default");
            mode.after = TimeMarkerModes.Faded;
            mode.tag = TimeMarkerModes.Full;
            var faded = PlacePresenceRule.At(time, facts, 1758, mode, "expert");
            Assert.AreEqual((PlacePresenceRule.FadedAlpha, false, LostTagForm.Full), (faded.Alpha, faded.Hollow, faded.Tag));
            Assert.AreEqual(LostTagForm.None, PlacePresenceRule.At(time, facts, 1758, mode, "fun").Tag, "Fun: no years by the name");
            mode.tag = TimeMarkerModes.OnFocus;
            Assert.AreEqual(LostTagForm.None, PlacePresenceRule.At(time, facts, 1758, mode, "expert").Tag, "On focus: none until focused");

            var standing = PlacePresenceRule.At(time, facts, 1600, mode, "expert");
            Assert.AreEqual((PlaceTimeState.Standing, 1.0, LostTagForm.None), (standing.State, standing.Alpha, standing.Tag));
        }

        // A use waits while its place is not built yet or gone, only while the time is live; the zoom holds the city still, but for a
        // zoom stop whose life is on or a use whose When names a zoom
        [Test]
        public void WallLife_WaitsForItsPlacesTime_AndTheZoomsStillCity()
        {
            Assert.AreEqual("its place is not built yet", PlacePresenceRule.LifeWait(null, "", null, true, PlaceTimeState.Before));
            Assert.AreEqual("its place is gone", PlacePresenceRule.LifeWait(null, "", null, true, PlaceTimeState.Gone));
            Assert.AreEqual("", PlacePresenceRule.LifeWait(null, "", null, false, PlaceTimeState.Gone), "the time at rest: every place plays");
            Assert.AreEqual("", PlacePresenceRule.LifeWait(null, "", null, true, PlaceTimeState.Struck));
            Assert.AreEqual("", PlacePresenceRule.LifeWait(null, "", null, true, null), "the wall's own use has no place");

            var shock = new TimeZoomStop { id = "z_shock" };
            Assert.AreEqual("the zoom's the ground shakes: the city holds still", PlacePresenceRule.LifeWait(shock, "The ground shakes", null, false, null));
            Assert.AreEqual("", PlacePresenceRule.LifeWait(new TimeZoomStop { life = "on" }, "A quiet morning", null, false, null), "a life-on stop: the city goes on");
            var namesZoom = new List<TimeTag> { new TimeTag { zoom = "hl_quake", stops = new List<string> { "z_shock" } } };
            Assert.AreEqual("", PlacePresenceRule.LifeWait(shock, "The ground shakes", namesZoom, false, null), "its own When names the zoom");
        }
    }
}
