using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // A move of the wall's time, told to every reader (Lab emit("timeChanged", {axis, v, was, by, id}))
    public readonly struct TimeMoved
    {
        // The axis's id, or ZoomAxis for the zoom
        public readonly string Axis;

        // The new position (the zoom: its position over its stops)
        public readonly double V;

        // The axis's position before (null when it had none yet); the zoom's previous one is WasZoom
        public readonly double? Was;
        public readonly TimeMover By;

        // The zoom: the highlight now open (null: closed) and the zoom before
        public readonly string ZoomId;
        public readonly ZoomPosition? WasZoom;

        public TimeMoved(string axis, double v, double? was, TimeMover by, string zoomId, ZoomPosition? wasZoom)
        {
            Axis = axis;
            V = v;
            Was = was;
            By = by;
            ZoomId = zoomId;
            WasZoom = wasZoom;
        }
    }

    // The zoom stop playing now (Lab zoomNow's return {h, stop, i})
    public readonly struct ZoomNow
    {
        public readonly TimeHighlight Highlight;
        public readonly TimeZoomStop Stop;
        public readonly int Index;

        public ZoomNow(TimeHighlight highlight, TimeZoomStop stop, int index)
        {
            Highlight = highlight;
            Stop = stop;
            Index = index;
        }
    }

    // The one clock of the wall's time (Unity PROPOSED TimeState: one per wall, runtime only, never in time.json). A position per
    // axis kept as stop ids (an edit that adds or removes a stop, or its Undo, never moves the wall), the open zoom and who moved it
    // last. SetTime and SetZoom are its only writers and refuse a move that does not say who made it; Changed tells every reader.
    // Lab origin: src/world/time-plan.js timeState (G.time), setTime, setZoom, timeHome, timeAway, zoomNow. Plain C#: the
    // runtime's host (a MonoBehaviour of the rig) owns one and forwards Changed.
    public sealed class TimeState : ITimeReading
    {
        // The axis name a zoom move carries (Lab axis:"zoom")
        public const string ZoomAxis = "zoom";

        private readonly Func<DateTime> _utcNow;
        private readonly Dictionary<string, StoredPosition> _positions = new Dictionary<string, StoredPosition>();
        private int _knownAxisCount = -1;

        public TimeRule Rule { get; private set; }
        public ZoomPosition? Zoom { get; private set; }

        // Who moved it last (Lab G.time.by; it starts at home)
        public TimeMover By { get; private set; } = TimeMover.Home;

        // When it last moved (Lab G.time.at; default before any move)
        public DateTime At { get; private set; }

        public event Action<TimeMoved> Changed;

        // A clock at every axis's home. utcNow: the clock the moves are stamped with (tests pass their own)
        public TimeState(TimeRule rule, Func<DateTime> utcNow)
        {
            Rule = rule ?? throw new ArgumentNullException(nameof(rule));
            _utcNow = utcNow ?? throw new ArgumentNullException(nameof(utcNow));
            AddNewAxes();
        }

        // The wall's time was replaced (an Undo, a reload): keep the positions (stop ids) and read them against the new axes
        public void UseRule(TimeRule rule)
        {
            Rule = rule ?? throw new ArgumentNullException(nameof(rule));
            AddNewAxes();
        }

        // An axis's position as a number: its stop's index now plus k (Lab TS[axis] getter, timeVOfPos)
        public double ValueOf(string axisId)
        {
            AddNewAxes();
            return _positions.TryGetValue(axisId ?? "", out var p) ? Rule.VOfPosition(Rule.Axis(axisId), p) : 0;
        }

        // An axis's stored position, null when it has none (Lab G.time.pos[axis])
        public StoredPosition? PositionOf(string axisId)
        {
            AddNewAxes();
            return _positions.TryGetValue(axisId ?? "", out var p) ? p : (StoredPosition?)null;
        }

        // The one writer of an axis: its position and who moved it. Throws when the move names no mover. Returns true when the
        // position changed (and Changed was told) (Lab setTime)
        public bool SetTime(string axisId, double v, TimeMover by)
        {
            RequireMover(by, "SetTime", axisId);
            var axis = Rule.Axis(axisId);
            // an axis with no stops has no position (the Lab throws there; PORT_MAP.md, deliberate differences)
            if (axis == null || TimeRule.StopsOf(axis).Count == 0) return false;
            AddNewAxes();
            double x = TimeMath.Round3(TimeRule.Wrap(axis, v));
            double? was = _positions.ContainsKey(axisId) ? ValueOf(axisId) : (double?)null;
            By = by;
            if (was != null && x == was.Value) return false;
            _positions[axisId] = Rule.Position(axis, x);
            At = _utcNow();
            Changed?.Invoke(new TimeMoved(axisId, x, was, by, null, null));
            return true;
        }

        // The zoom's one writer (a highlight's zoom ruler): its id (null or "" closes it) and its position over its stops. Throws
        // when the move names no mover. Returns true when it changed (Lab setZoom)
        public bool SetZoom(string highlightId, double v, TimeMover by)
        {
            RequireMover(by, "SetZoom", "zoom " + highlightId);
            AddNewAxes();
            var was = Zoom;
            var h = string.IsNullOrEmpty(highlightId) ? null : Rule.Highlight(highlightId);
            int n = h != null ? h.zoom.stops.Count - 1 : 0;
            double x = h != null ? TimeMath.Round3(TimeMath.Clamp(TimeMath.OrZero(v), 0, n)) : 0;
            ZoomPosition? now = h != null ? new ZoomPosition(highlightId, x) : (ZoomPosition?)null;
            By = by;
            if (Nullable.Equals(was, now)) return false;
            Zoom = now;
            At = _utcNow();
            Changed?.Invoke(new TimeMoved(ZoomAxis, x, null, by, highlightId, was));
            return true;
        }

        // Every axis home (As painted; a tour's end; a long pause); an open zoom closes (Lab timeHome)
        public void Home(TimeMover by = TimeMover.Home)
        {
            if (Zoom != null) SetZoom(null, 0, by);
            foreach (var axis in Rule.Axes.ToList()) SetTime(axis.id, TimeRule.Home(axis), by);
        }

        // Is the wall's time away from home on any axis (Lab timeAway)
        public bool Away() =>
            Rule.Axes.Any(a => TimeRule.StopsOf(a).Count > 0 && (!_positions.ContainsKey(a.id) || ValueOf(a.id) != TimeRule.Home(a)));

        // The zoom stop playing now, null when no zoom is open (Lab zoomNow)
        public ZoomNow? Now()
        {
            if (Zoom == null) return null;
            var h = Rule.Highlight(Zoom.Value.HighlightId);
            if (h == null) return null;
            var za = TimeRule.ZoomAt(h, Zoom.Value.V);
            return new ZoomNow(h, h.zoom.stops[za.I], za.I);
        }

        // A new axis gains its position (at its home) when the number of axes changes, as the Lab's G.time does at its next read
        private void AddNewAxes()
        {
            var axes = Rule.Axes;
            if (_knownAxisCount == axes.Count) return;
            foreach (var axis in axes)
                if (axis != null && TimeRule.StopsOf(axis).Count > 0 && !_positions.ContainsKey(axis.id))
                    _positions[axis.id] = Rule.Position(axis, TimeRule.Home(axis));
            _knownAxisCount = axes.Count;
        }

        // No surface keeps a clock of its own or moves the wall's time unnamed
        private static void RequireMover(TimeMover by, string writer, string what)
        {
            if (!Enum.IsDefined(typeof(TimeMover), by))
                throw new ArgumentException(writer + ": who moves the wall's time? (" + what + ", by " + by + ")", nameof(by));
        }
    }
}
