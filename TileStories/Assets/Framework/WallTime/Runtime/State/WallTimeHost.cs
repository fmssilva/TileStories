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
    // WallTime's host on a wall: owns the wall's one TimeState.
    // It reads the wall's time through the session's documents (WallTimeRegistrations.Time: the authored file in the Editor, the baked
    // copy on a device) -- and a wall without one gets an empty definition (no axes: no time features). Every surface
    [DisallowMultipleComponent]
    public sealed class WallTimeHost : MonoBehaviour
    {
        private WallSession _session;
        private Func<DateTime> _utcNow = () => DateTime.UtcNow;
        private WallArSession _ar;

        public TimeState State { get; private set; }
        public bool IsReady => State != null;
        public event Action Ready;

        public TimeEvents Events { get; private set; }

        public TimeSweepRunner Sweeper { get; private set; }

        public event Action<StopCrossing> StopCrossed;

        public SolarSite? Site { get; private set; }

        public bool ControlOpen { get; set; }

        public bool Live => State != null && (ControlOpen || State.Away());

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
            if (_session != null)
            {
                var player = EffectDirector.Of(_session).Player;
                var state = State;
                player.WhenFits = tags => TimeTagRule.Fits(state.Rule, tags, state);
                player.TimeWait = LifeWait;
            }
            Ready?.Invoke();
        }

        public void UseSite(SolarSite? site) => Site = site;

        public SunReading? SunNow() => Site == null ? (SunReading?)null : SolarRule.SunPhase(_utcNow(), Site.Value.Latitude, Site.Value.Longitude);

        public string SunDayStop()
        {
            var sun = SunNow();
            return sun == null || State == null ? "" : State.Rule.DayStopOfSun(sun.Value.Phase);
        }

        public void OnResumed(double awaySeconds)
        {
            if (State == null || !State.Away() || !State.Rule.PauseHome(TimeSpan.FromSeconds(awaySeconds))) return;
            State.Home(TimeMover.Session);
            TsLog.Info("[WallTime] home after a pause of " + Mathf.RoundToInt((float)(awaySeconds / 60)) + " min");
        }

        public List<TimeChange> WhatChanged(string fromStop, string toStop, WhatChangedKind kind = WhatChangedKind.Changed, int n = 0) =>
            State == null ? new List<TimeChange>()
                : WhatChangedRule.Changes(State.Rule, fromStop, toStop, null, ChangePlacesOf(_session != null ? _session.Config : null), kind, n);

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

        private IReadOnlyList<PlaceTimeFacts> PlaceFacts()
        {
            var config = _session != null ? _session.Config : null;
            var keys = ConditionKeys(config);
            return (config?.pois ?? new List<POIData>()).Where(p => p != null).Select(p => PlaceTimeRule.FactsOf(p, keys)).ToList();
        }

        private static (bool Calm, bool Reduce) MotionNow() => (UiMotion.LevelAt(null).Calm, !UiMotion.Plays(null, MotionRule.Transition));

        private void OnDestroy()
        {
            if (_ar != null) _ar.Resumed -= OnResumed;
            Events?.Detach();
        }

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

        private static IReadOnlyList<string> ConditionKeys(WallConfigData config) =>
            (config?.outline_levels ?? new List<OutlineLevelEntry>()).Where(l => l != null && !string.IsNullOrEmpty(l.key)).Select(l => l.key).ToList();

        private IEnumerator Load(WallSession session)
        {
            WallTimeDefinition definition = null;
            ErasDocument eras = null;
            var read = session.Documents.Read(WallTimeRegistrations.Time, record => definition = record);
            while (read.MoveNext()) yield return read.Current;
            var readEras = session.Documents.Read(WallTimeRegistrations.Eras, record => eras = record);
            while (readEras.MoveNext()) yield return readEras.Current;

            if (State != null) yield break;
            Use(definition, DateTime.UtcNow.Year, () => DateTime.UtcNow, eras?.terms);
            TsLog.Info("[WallTime] " + session.WallFolder + ": " + (definition.axes?.Count ?? 0) + " axes");
        }
    }
}
