using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.WallTime
{
    // WallTime's host on a wall: one per WallSession, on the session's object, owning the wall's ONE TimeState (the kit's README 3).
    // It reads the wall's time through the session's documents (WallTimeRegistrations.Time: the authored file in the Editor, the baked
    // copy on a device) -- and a wall without one gets an empty definition (no axes: no time features). Every surface
    // (the time control, the card's chip) reads State; only the control and the chip's x write it. WallTimeHost.Of(session) reaches it.
    // Beside the clock it holds:
    //   - Events (TimeEvents): the clock crossed a stop (StopCrossed, typed, upward) and the study's `time` lines, ticked each frame;
    //   - Sweeper (TimeSweepRunner): the one sweep every surface asks for (the time control's tap, As painted, Done), paced by the wall's
    //     places, Calm and Reduce Motion (the app's motion now), ticked each frame;
    //   - What changed between two Years stops (WhatChangedRule over the wall's places; a place's box is its marker's point: the places
    //     carry no box, and Unity's data has no painted patches yet);
    //   - home after a pause: the AR session's step out of the background (WallArSession.Resumed) sends the wall home when the rule says
    //     (TimeRule.PauseHome, the wall's home_min);
    //   - the site (UseSite, handed in by Geo from geo.json) and the sun there now (SunNow, SunDayStop); no site: no sun;
    //   - Wall's seams: a Wall Life use's When and its wait for the wall's time (EffectDirector's player; Wall never names WallTime).
    [DisallowMultipleComponent]
    public sealed class WallTimeHost : MonoBehaviour
    {
        private WallSession _session;
        private Func<DateTime> _utcNow = () => DateTime.UtcNow;
        private WallArSession _ar;

        // The wall's clock (null until time.json is read)
        public TimeState State { get; private set; }
        public bool IsReady => State != null;
        // Raised once the clock exists (a surface attached later reads IsReady)
        public event Action Ready;

        // The clock's typed events and study lines (null until the clock exists)
        public TimeEvents Events { get; private set; }

        // The wall's one sweep (null until the clock exists)
        public TimeSweepRunner Sweeper { get; private set; }

        // The clock crossed a stop (forwarded from Events, so a listener may subscribe before the clock exists)
        public event Action<StopCrossing> StopCrossed;

        // The wall's site, null when it has none (Geo hands it in: GeoSiteHost)
        public SolarSite? Site { get; private set; }

        // The time control is open (its view says so): with the time away from home, the wall's time is live (Lab timeLive)
        public bool ControlOpen { get; set; }

        // The wall's time is live: the places follow it (Lab timeLive: the control open, or the time away from home)
        public bool Live => State != null && (ControlOpen || State.Away());

        // The session's time host, attached on first use
        public static WallTimeHost Of(WallSession session)
        {
            if (session == null) return null;
            var host = session.GetComponent<WallTimeHost>();
            if (host == null) host = session.gameObject.AddComponent<WallTimeHost>();
            host.Bind(session);
            return host;
        }

        private void Bind(WallSession session)
        {
            if (_session == session) return;
            _session = session;
            _ar = WallArSessionHost.Of(session)?.Session;
            if (_ar != null) _ar.Resumed += OnResumed;
            StartCoroutine(Load(session));
        }

        // Use this definition now (a test, or a reload of time.json): positions are stop ids, so a reload never moves the wall
        public void Use(WallTimeDefinition definition, int nowYear, Func<DateTime> utcNow, IReadOnlyList<TermEntry> eras = null)
        {
            var rule = new TimeRule(definition ?? new WallTimeDefinition(), nowYear, eras);
            if (utcNow != null) _utcNow = utcNow;
            if (State == null)
            {
                State = new TimeState(rule, _utcNow);
                Events = new TimeEvents(State, () => Time.realtimeSinceStartupAsDouble, (f, e, w, ms) => AppMetrics.Log(f, e, w, ms));
                Events.StopCrossed += c => StopCrossed?.Invoke(c);
                Sweeper = new TimeSweepRunner(State, () => Time.realtimeSinceStartupAsDouble, PlaceFacts, MotionNow);
            }
            else State.UseRule(rule);
            // - Wall's seams: a Wall Life use's When and its wait against this clock (Wall never names WallTime)
            if (_session != null)
            {
                var player = EffectDirector.Of(_session).Player;
                var state = State;
                player.WhenFits = tags => TimeTagRule.Fits(state.Rule, tags, state);
                player.TimeWait = LifeWait;
            }
            Ready?.Invoke();
        }

        // The wall's site (Geo's geo.json; null: none, the sun's features off)
        public void UseSite(SolarSite? site) => Site = site;

        // The sun at the wall's site now; null without a site
        public SunReading? SunNow() => Site == null ? (SunReading?)null : SolarRule.SunPhase(_utcNow(), Site.Value.Latitude, Site.Value.Longitude);

        // The Day stop of the sun now (by the stops' sun phase); "" without a site or a Day axis
        public string SunDayStop()
        {
            var sun = SunNow();
            return sun == null || State == null ? "" : State.Rule.DayStopOfSun(sun.Value.Phase);
        }

        // The app came back after this many seconds away: the wall goes home when the pause was long enough (the wall's Rules)
        public void OnResumed(double awaySeconds)
        {
            if (State == null || !State.Away() || !State.Rule.PauseHome(TimeSpan.FromSeconds(awaySeconds))) return;
            State.Home(TimeMover.Session);
            TsLog.Info("[WallTime] home after a pause of " + Mathf.RoundToInt((float)(awaySeconds / 60)) + " min");
        }

        // What changed from one Years stop to another (n <= 0: the loupe's count); kind Stayed: what stood at both
        public List<TimeChange> WhatChanged(string fromStop, string toStop, WhatChangedKind kind = WhatChangedKind.Changed, int n = 0) =>
            State == null ? new List<TimeChange>()
                : WhatChangedRule.Changes(State.Rule, fromStop, toStop, null, ChangePlacesOf(_session != null ? _session.Config : null), kind, n);

        // The wall's places as What changed reads them: each one's name (the visitor's words), its marker's point on the wall (x right,
        // y down, metres: a box of no size) and its time facts
        public static List<ChangePlace> ChangePlacesOf(WallConfigData config)
        {
            var keys = ConditionKeys(config);
            return (config?.pois ?? new List<POIData>()).Where(p => p != null).Select(p =>
            {
                double x = p.position?.x ?? 0, y = -(p.position?.y ?? 0);
                return new ChangePlace(p.id, PlaceText.Name(p), new ChangeBox(x, y, x, y), PlaceTimeRule.FactsOf(p, keys));
            }).ToList();
        }

        private void Update()
        {
            Sweeper?.Tick();
            Events?.Tick();
        }

        // The wall's places' time facts (the sweep's beats)
        private IReadOnlyList<PlaceTimeFacts> PlaceFacts()
        {
            var config = _session != null ? _session.Config : null;
            var keys = ConditionKeys(config);
            return (config?.pois ?? new List<POIData>()).Where(p => p != null).Select(p => PlaceTimeRule.FactsOf(p, keys)).ToList();
        }

        // The app's motion now: Calm, and whether a transition is reduced (the Lab's motionOf("transition") !== "play")
        private static (bool Calm, bool Reduce) MotionNow()
        {
            var m = UiMotion.MotionNow();
            var reduced = ThemeController.ReduceCut ? ReducedTransition.Cut : ReducedTransition.Fade;
            return (m.Calm, MotionRule.Of(TransitionKind, m, reduced) != MotionForm.Play);
        }

        private const string TransitionKind = "transition";

        private void OnDestroy()
        {
            if (_ar != null) _ar.Resumed -= OnResumed;
            Events?.Detach();
        }

        // Why a Wall Life use waits for the wall's time now ("" = it does not): the zoom's still city, its place not built yet or gone
        private string LifeWait(EffectUse use, string placeId)
        {
            if (State == null) return "";
            var zoom = State.Now();
            PlaceTimeState? placeState = null;
            bool live = Live;
            if (live && !string.IsNullOrEmpty(placeId))
            {
                var config = _session != null ? _session.Config : null;
                var place = config?.pois?.FirstOrDefault(p => p != null && p.id == placeId);
                if (place != null)
                {
                    var facts = PlaceTimeRule.FactsOf(place, ConditionKeys(config));
                    var years = State.Rule.YearsAxis;
                    double? year = years == null ? null : State.Rule.Year(years, State.ValueOf(years.id));
                    placeState = PlaceTimeRule.At(State.Rule, facts, year).State;
                }
            }
            return PlacePresenceRule.LifeWait(zoom?.Stop, zoom == null ? "" : TimeWords.Name(zoom.Value.Stop.name, "en", ""), use?.when, live, placeState);
        }

        // The wall's condition scale: its outline levels' keys in order (none: the stock scale)
        private static IReadOnlyList<string> ConditionKeys(WallConfigData config) =>
            (config?.outline_levels ?? new List<OutlineLevelEntry>()).Where(l => l != null && !string.IsNullOrEmpty(l.key)).Select(l => l.key).ToList();

        private IEnumerator Load(WallSession session)
        {
            WallTimeDefinition definition = null;
            ErasDocument eras = null;
            // - stepped by hand: in the Editor the read never waits, so the clock exists before Of() returns
            var read = session.Documents.Read(WallTimeRegistrations.Time, record => definition = record);
            while (read.MoveNext()) yield return read.Current;
            var readEras = session.Documents.Read(WallTimeRegistrations.Eras, record => eras = record);
            while (readEras.MoveNext()) yield return readEras.Current;

            if (State != null) yield break;   // a test set its own before the file arrived
            Use(definition, DateTime.UtcNow.Year, () => DateTime.UtcNow, eras?.terms);
            TsLog.Info("[WallTime] " + session.WallFolder + ": " + (definition.axes?.Count ?? 0) + " axes");
        }
    }
}
