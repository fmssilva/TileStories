using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace TileStories.Services
{
    // The study's session: the consent's answer, the readable session id, and every declared event written to the session's file.
    //   - Nothing is written before a Yes nor after a No. A Yes makes the session id and writes `app consent`, then `session start`.
    //   - The answer, the anonymous id, the session id and its start live in the visitor's store (the consent slice): a relaunch
    //     finds them and goes on in the same file. Only New visitor (VisitorReset) ends a session.
    //   - The adaptation switch and the condition are the study's (the study slice, kept by New visitor) and ride every event. In study
    //     mode every event also says so (`study`) and carries the experiment's variant (ExperimentRule: `adapt`); the researcher sets the
    //     switch (the default) or, with automatic assignment, a study Yes picks it from the anonymous id.
    // Plain C#: the store, the folder, the clock and the random source are handed in. The app's one is AppMetrics.Session.
    public sealed class StudySession
    {
        private const string Off = "off";

        private readonly Func<ICardStateStore> _store;
        private readonly MetricEventList _events;
        private readonly Func<DateTime> _now;
        private readonly Func<double> _random;
        private readonly HashSet<string> _warnedPairs = new HashSet<string>();

        public SessionFileSink Sink { get; }
        public string AppVersion { get; }
        public int Build { get; }

        // The profile's fields of every event: the visitor's language (the profile service's at the session's start), the look
        public string Lang = "";
        public Func<string> Look;
        // The resolved profile's options (the session start's audience, depth and style) and the visitor's language, set by the
        // composition
        public Func<ProfileOptions> Profile;
        public Func<string> Language;
        // Study mode (App > 1.7 Study mode) and the adaptation's automatic assignment, set by the composition (off when unset)
        public Func<bool> StudyMode;
        public Func<bool> AutoAssign;

        // Raised after the researcher's adaptation switch was set (the profile service resolves again)
        public event Action AdaptationChanged;

        // Raised after the consent was answered (the crash recorder starts at a Yes; the panel redraws)
        public event Action<ConsentAnswer> Answered;

        // Raised with every event written to the session's file (the dev panel's count, the tests)
        public event Action<MetricsEvent> Written;

        public StudySession(Func<ICardStateStore> store, Func<string> root, MetricEventList events, string appVersion, int build,
            Func<DateTime> now = null, Func<double> random = null)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _events = events ?? throw new ArgumentNullException(nameof(events));
            Sink = new SessionFileSink(root);
            AppVersion = appVersion ?? "";
            Build = build;
            _now = now ?? (() => DateTime.UtcNow);
            var fallback = new System.Random();
            _random = random ?? fallback.NextDouble;
        }

        private string Read(string key) => _store().TryGet(key, out string v) ? v : "";

        // The visitor's answer (Not asked until the consent is answered; New visitor asks again)
        public ConsentAnswer Consent => ConsentRule.Parse(Read(ServicesSaveKeys.ConsentAnswer));

        // Who said yes ("" before a yes)
        public ConsentWho Who => ConsentRule.ParseWho(Read(ServicesSaveKeys.ConsentWho));

        // The open session's readable id ("" when none)
        public string SessionId => Read(ServicesSaveKeys.Session);

        public string AnonymousId => Read(ServicesSaveKeys.AnonymousId);

        // The version as people read it: "1.0.0 (212)"
        public string Stamp => SessionIdRule.AppStamp(AppVersion, Build);

        // The researcher's adaptation switch (on by default; its effect comes with the profile service)
        public bool Adaptation
        {
            get => Read(ServicesSaveKeys.Adaptation) != Off;
            set
            {
                _store().Set(ServicesSaveKeys.Adaptation, value ? "on" : Off);
                AdaptationChanged?.Invoke();
            }
        }

        // The study's condition ("" until the researcher's tools set one)
        public string Condition => Read(ServicesSaveKeys.Condition);

        // Answer the consent. Yes: who said it, a session id, then the Yes events. No: the answer only, no file, no line
        public void Answer(bool yes, ConsentWho who = ConsentWho.Adult)
        {
            var store = _store();
            if (!yes)
            {
                store.Set(ServicesSaveKeys.ConsentAnswer, "no");
                store.Remove(ServicesSaveKeys.ConsentWho);
                Answered?.Invoke(ConsentAnswer.No);
                return;
            }
            store.Set(ServicesSaveKeys.ConsentAnswer, "yes");
            store.Set(ServicesSaveKeys.ConsentWho, ConsentRule.WhoWord(who));
            if (AnonymousId == "") store.Set(ServicesSaveKeys.AnonymousId, ConsentRule.NewAnonymousId(_random));
            // - a Yes over an open session (the panel pressed twice) goes on in it: one session, one file
            if (SessionId == "")
            {
                // - automatic assignment: this visitor's condition from the anonymous id, before `session start` carries it
                if ((StudyMode?.Invoke() ?? false) && (AutoAssign?.Invoke() ?? false))
                    Adaptation = ExperimentRule.Pick(AnonymousId, ExperimentRule.Adapt, ExperimentRule.AdaptOptions) == ExperimentRule.On;
                store.Set(ServicesSaveKeys.Session, SessionIdRule.New(_random));
                store.Set(ServicesSaveKeys.SessionStarted, _now().Ticks.ToString(CultureInfo.InvariantCulture));
                Log("app", "consent", StudyEventRule.ConsentWhat(who));
                var profile = Profile?.Invoke();
                if (Language != null) Lang = Language() ?? Lang;
                Log("session", "start", StudyEventRule.StartWhat(profile?.Audience, profile?.Length, profile?.Style ?? Look?.Invoke(), Lang));
            }
            Answered?.Invoke(ConsentAnswer.Yes);
        }

        // Write one declared event to the session's file; false when nothing was written (no Yes, no session, an undeclared pair).
        // text: a survey answer the visitor typed (local only, MetricsEventRule.LocalOnlyFields)
        public bool Log(string feature, string ev, string what = null, double? ms = null, int? n = null, string text = null)
        {
            if (!SessionLineRule.MayWrite(Consent) || SessionId == "") return false;
            bool study = StudyMode?.Invoke() ?? false;
            var visit = new MetricsVisit
            {
                Id = AnonymousId, Session = SessionId, Look = Look?.Invoke() ?? "", Lang = Lang ?? "",
                Adapt = StudyEventRule.Adapt(Adaptation), Cond = Condition, App = AppVersion, Build = Build,
                Study = study, Variant = study ? ExperimentRule.Variant(Adaptation) : null,
            };
            var e = MetricsEventRule.CleanDeclared(visit, _events, feature, ev, what, ms, n, _now().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture), text);
            if (e == null)
            {
                // - a pair no owner declared: said once, never written
                if ((Application.isEditor || Debug.isDebugBuild) && _warnedPairs.Add(feature + " " + ev))
                    TsLog.Warn("[Study] event '" + feature + " " + ev + "' is in no declared event list: not written (register it in its domain's Registrations)");
                return false;
            }
            if (!Sink.Append(e)) return false;
            Written?.Invoke(e);
            return true;
        }

        // End the open session (New visitor): `session end` with the session's length, then the session id is gone
        public void End(string why)
        {
            if (!StudyEventRule.MayEnd(SessionId, Consent)) return;
            DateTime? started = long.TryParse(Read(ServicesSaveKeys.SessionStarted), NumberStyles.Integer, CultureInfo.InvariantCulture, out long ticks)
                ? new DateTime(ticks, DateTimeKind.Utc) : (DateTime?)null;
            Log("session", "end", why, StudyEventRule.EndMs(started, _now()));
            var store = _store();
            store.Remove(ServicesSaveKeys.Session);
            store.Remove(ServicesSaveKeys.SessionStarted);
        }

        // The open session's file as written so far ("" before a Yes or without a file): the surveys' resume reads it
        public string SessionFileText() => SessionId == "" ? "" : Sink.ReadAll(SessionId);

        // A new anonymous id for the next visitor (New visitor, after the consent slice was cleared)
        public void NewAnonymousId() => _store().Set(ServicesSaveKeys.AnonymousId, ConsentRule.NewAnonymousId(_random));
    }
}
