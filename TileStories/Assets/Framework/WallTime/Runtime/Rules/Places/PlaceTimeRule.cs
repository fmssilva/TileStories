using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // What the time rules read of a place (POIData's built_years, lost_year, today.state and its condition on the wall's scale,
    // _4.11 section 2.1 and section 3 Place). The Wall domain fills it from its POIData; WallTime never reads POIData's other fields.
    public readonly struct PlaceTimeFacts
    {
        public readonly string Id;

        // Its Built years (the first is the one that counts)
        public readonly IReadOnlyList<int> BuiltYears;

        // Its own Lost year, null when it has none
        public readonly int? LostYear;

        // Its state today: "standing", "altered", "gone", "ruin" or "" (Lab placeToday)
        public readonly string TodayState;

        // Its condition's place on the wall's condition scale (0-based) and the scale's length; -1 when it has no condition
        // (Lab conditionStep(p.status) {i, n})
        public readonly int ConditionStep;
        public readonly int ConditionSteps;

        public PlaceTimeFacts(string id, IReadOnlyList<int> builtYears, int? lostYear, string todayState, int conditionStep, int conditionSteps)
        {
            Id = id;
            BuiltYears = builtYears ?? new List<int>();
            LostYear = lostYear;
            TodayState = todayState ?? "";
            ConditionStep = conditionStep;
            ConditionSteps = conditionSteps;
        }
    }

    // A place's state at a year (Lab placeAt's state)
    public enum PlaceTimeState
    {
        // before its first Built year: it waits
        Before,
        Standing,
        // at the event's year a damaged place (or one lost that year) shows its condition
        Struck,
        // after its Lost year
        Gone
    }

    // A place's Lost year and whether it is proposed (the wall's event year for a place whose Today is Gone) (Lab placeLost's
    // return {y, proposed})
    public readonly struct PlaceLost
    {
        public readonly double Year;
        public readonly bool Proposed;

        public PlaceLost(double year, bool proposed)
        {
            Year = year;
            Proposed = proposed;
        }
    }

    // A place at a year (Lab placeAt's return {present, state, built, lostIn})
    public readonly struct PlaceAtYear
    {
        public readonly bool Present;
        public readonly PlaceTimeState State;
        public readonly double? Built;
        public readonly double? LostIn;

        public PlaceAtYear(bool present, PlaceTimeState state, double? built, double? lostIn)
        {
            Present = present;
            State = state;
            Built = built;
            LostIn = lostIn;
        }
    }

    // One dot of a place's life line (Lab placeLifeLine's entries {k, y, proposed, state})
    public enum LifeLineKind
    {
        Built,
        Fall,
        Today
    }

    public readonly struct LifeLineDot
    {
        public readonly LifeLineKind Kind;
        public readonly double Year;

        // The fall: its year is proposed (the wall's event year), not the place's own
        public readonly bool Proposed;

        // Today: the place's state today
        public readonly string State;

        public LifeLineDot(LifeLineKind kind, double year, bool proposed, string state)
        {
            Kind = kind;
            Year = year;
            Proposed = proposed;
            State = state;
        }
    }

    // A place's life line (C4; Unity PROPOSED LifeLine, QuickFactsLifeLine): built, lost, today
    public sealed class LifeLine
    {
        public IReadOnlyList<LifeLineDot> Dots { get; }

        public LifeLine(IReadOnlyList<LifeLineDot> dots)
        {
            Dots = dots;
        }
    }

    // A place through time (Unity PROPOSED PlaceTimeRule, + .LifeLine): its presence at a year from its Built years and its Lost
    // year. Lab origin: src/world/time-plan.js placeLost, placeAt, placeLifeLine.
    public static class PlaceTimeRule
    {
        public const string TodayGone = PlaceTodayStates.Gone;

        // The stock condition scale's steps when the wall has no outline levels (StatusRamp's six, 0-100 % by 20)
        public const int StockConditionSteps = 6;

        // What the time rules read of a place's record (POIData's built, lost_in, today.state, its condition): conditionKeys, the wall's
        // condition scale in order (its outline levels' keys); empty: the stock scale, read from its status percentage. No status, or an
        // unknown one: no condition (-1)
        public static PlaceTimeFacts FactsOf(POIData place, IReadOnlyList<string> conditionKeys)
        {
            if (place == null) return new PlaceTimeFacts("", null, null, "", -1, 0);
            int step = -1, steps = 0;
            if (place.has_status && !place.status_unknown)
            {
                var keys = conditionKeys ?? new List<string>();
                int i = keys.Count > 0 && !string.IsNullOrEmpty(place.status_level_key) ? keys.ToList().IndexOf(place.status_level_key) : -1;
                if (i >= 0) { step = i; steps = keys.Count; }
                else
                {
                    steps = StockConditionSteps;
                    step = (int)Math.Max(0, Math.Min(steps - 1, Math.Round(place.status_pct / 20f, MidpointRounding.AwayFromZero)));
                }
            }
            return new PlaceTimeFacts(place.id ?? "", (place.built ?? new List<int>()).ToList(), place.lost_in > 0 ? place.lost_in : (int?)null,
                place.today?.state ?? "", step, steps);
        }

        // Its Lost year: its own, else (Today: Gone) the wall's event year, proposed; null when it is not lost (Lab placeLost)
        public static PlaceLost? Lost(TimeRule time, PlaceTimeFacts place)
        {
            if (place.LostYear != null) return new PlaceLost(place.LostYear.Value, false);
            if (place.TodayState == TodayGone)
            {
                var e = time.EventYear();
                return e != null ? new PlaceLost(e.Value, true) : (PlaceLost?)null;
            }
            return null;
        }

        // Its first Built year, null with none
        public static double? FirstBuilt(PlaceTimeFacts place) => place.BuiltYears.Count > 0 ? place.BuiltYears.Min() : (double?)null;

        // The place at a year (null: no year, it stands): before its first Built year it waits; at the event's year a place struck
        // (its condition in the upper half of the scale: Damaged and worse, or lost that year) shows its condition; after its Lost
        // year it is gone; a place with no Built year stands at every year (Lab placeAt)
        public static PlaceAtYear At(TimeRule time, PlaceTimeFacts place, double? year)
        {
            double? built = FirstBuilt(place);
            var lost = Lost(time, place);
            double? lostIn = lost?.Year;
            double? eventYear = time.EventYear();
            bool hit = place.ConditionStep >= 0 && place.ConditionStep >= place.ConditionSteps / 2;
            if (year == null) return new PlaceAtYear(true, PlaceTimeState.Standing, built, lostIn);

            double y = year.Value;
            var state = PlaceTimeState.Standing;
            if (built != null && y < built.Value) state = PlaceTimeState.Before;
            else if (lostIn != null && y > lostIn.Value) state = PlaceTimeState.Gone;
            else if (eventYear != null && y >= eventYear.Value && ((lostIn != null && y == lostIn.Value) || hit)) state = PlaceTimeState.Struck;
            return new PlaceAtYear(state != PlaceTimeState.Before, state, built, lostIn);
        }

        // The place's life line (C4): built (its first Built year), fall (its Lost year, own or proposed), today (this year, its
        // state) (Lab placeLifeLine)
        public static LifeLine LifeLine(TimeRule time, PlaceTimeFacts place)
        {
            var dots = new List<LifeLineDot>();
            double? built = FirstBuilt(place);
            if (built != null) dots.Add(new LifeLineDot(LifeLineKind.Built, built.Value, false, ""));
            var lost = Lost(time, place);
            if (lost != null) dots.Add(new LifeLineDot(LifeLineKind.Fall, lost.Value.Year, lost.Value.Proposed, ""));
            dots.Add(new LifeLineDot(LifeLineKind.Today, time.NowYear, false, place.TodayState));
            return new LifeLine(dots);
        }
    }
}
