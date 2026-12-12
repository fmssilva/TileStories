using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // One declared feature of the event list: its events, the block that emits them, what its fields hold (the ethics text and the
    // study's reader cite it), the domain that registers it
    public sealed class MetricEventDecl
    {
        public readonly string Feature;
        public readonly IReadOnlyList<string> Evs;
        public readonly string Block;
        public readonly string Fields;
        public readonly string Owner;

        public MetricEventDecl(string feature, IReadOnlyList<string> evs, string block, string fields, string owner = "")
        {
            Feature = feature ?? "";
            Evs = evs ?? Array.Empty<string>();
            Block = block ?? "";
            Fields = fields ?? "";
            Owner = owner ?? "";
        }
    }

    // The declared event list (_6.0 §4.6: v1 fixed before 17 Dec; a block adds its events when it is built, recipe 4e; Services'
    // "metric features" registry, _6.0 §2; the Lab's studyEventOk). The metrics port writes only a declared pair
    // (MetricsEventRule.CleanDeclared). An instance composed at boot (AppMetricEvents.Build) from each owner's Register(list).
    public sealed class MetricEventList
    {
        private readonly List<MetricEventDecl> features = new List<MetricEventDecl>();

        public IReadOnlyList<MetricEventDecl> All => features;

        public void Register(MetricEventDecl decl)
        {
            if (decl == null || decl.Feature == "" || decl.Evs.Count == 0) throw new ArgumentException("an event needs a feature and its events");
            if (Of(decl.Feature) != null) throw new ArgumentException("event feature registered twice: " + decl.Feature);
            features.Add(decl);
        }

        public MetricEventDecl Of(string feature) => features.FirstOrDefault(f => f.Feature == feature);

        public bool IsDeclared(string feature, string ev) => Of(feature)?.Evs.Contains(ev) ?? false;
    }

    // THE FROZEN REFERENCE of the event list (the Lab's services/study-plan.js STUDY_EVENTS, round L2e, plus `place tap`, decided
    // 2026-12-02 D3). Never composed at boot: each owner registers its own features in its Registrations (_6.0 §5: no static list of
    // another domain's keys) and a test compares the composed list with this one (Differences). LabStudyFixture checks it is the
    // Lab's own.
    public static class EventListV1
    {
        public const string M2a = "M2a", M2b = "M2b";

        // Every feature the Lab declares, its block and the owner that registers it, in the Lab's order (place before card)
        public static IReadOnlyList<MetricEventDecl> Reference => new[]
        {
            D("session", "start end", M2a, "start: the profile (audience, depth, style, language), the adaptation switch, the condition; end: the minutes", "Services"),
            D("app", "consent error", M2a, "consent: yes / no, who (adult / guardian + assent); error: its first 40 characters", "Services"),
            D("profile", "change", M2a, "what: the field = its value, where from (Settings, the scope bar, the tour)", "Services"),
            D("place", "tap", M2a, "what: the place's id (the visitor tapped its marker; a search result's select is not a tap)", "Wall"),
            D("card", "open close", M2a, "what: the place; close: ms = the dwell, n = the blocks reached", "Card"),
            D("tour", "start step skip stop complete answer", "M5a", TourFields, "Guide"),
            D("voice", "live cached none", "M5a", VoiceFields, "Guide"),
            D("route", "open complete time skip stop", "M10", "what: the route; ms its time", "Routes"),
            D("time", "change travel travel_end", "M4", TimeFields, "WallTime"),
            D("search", "use", M2a, "what: text / voice / filter (never the words typed)", "Find"),
            D("ar", "state", "M3", "what: the session's state (Lab stand-in: tracking / away / flat / no camera)", "Wall"),
            D("frame", "perf", M2a, "ms: the frame time's p95 over the last minute (Lab stand-in: the page's frames); what: the thermal state", "Services"),
            D("study", "mark", M2b, "what: the researcher's mark (its number)", "Services"),
            D("unprompted", "shown taken notnow ignored", M2a, "what: the thing (services/unprompted.js), for features found unprompted", "Services"),
            D("scene", "open complete", "M6", "what: the scene; ms its time", "Stories"),
            D("keepsake", "complete", "M11", "what: its kind", "Album"),
            D("learn_more", "open", "M12b", "what: the link's kind", "Card"),
            D("stars", "answer", "M13", "what: the visit's stars", "Feedback"),
            D("sus", "answer", "M13", "what: the SUS score", "Feedback"),
            D("ueq_p", "answer", "M13", "what: UEQ-S pragmatic", "Feedback"),
            D("ueq_h", "answer", "M13", "what: UEQ-S hedonic", "Feedback"),
            D("survey", "start answer resume complete", "M13", SurveyFields, "Feedback"),
            D("know_pre", "answer", "M13", "what: the knowledge check's score before the visit (right/scored)", "Feedback"),
            D("know_post", "answer", "M13", "what: the knowledge check's score after the visit (right/scored)", "Feedback"),
            D("link", "open missing", "U-MD16", "what = the from path -> the to path; missing: + the nearest that exists", "Media"),
            D("show", "missing", "U-MD16", "what = the path -> the nearest that exists (the guide, a tour)", "Services"),
        };

        // time's fields: the Lab's `change`, and Unity's time travel (declared in Unity first, M4 2026-12-04; the Lab's parity is a TODO)
        public const string TimeFields = "change: what = the axis = the year, by whom (never the Editor's moves); travel: what = the highlight whose "
            + "zoom opened; travel_end: what = it, ms = the time in it";

        // tour's fields: the Lab's, and the tour end's answers (declared in Unity first, M5a2 2026-12-05; the Lab's parity is a TODO)
        public const string TourFields = "what: the step (place/step); skip = a step left before its line ended; answer: what = the question = "
            + "its option";

        // voice's fields (declared in Unity first, M5a 2026-12-05; the Lab logs no voice event yet: its parity is a TODO)
        public const string VoiceFields = "live / cached: a line said by the live voice, made now or from the cache; what = its sentences, ms = to "
            + "its first sound, n = its sentences; none: a line said by its words alone, what = why (never the words)";

        // survey's fields (declared in Unity first, M13a 2026-12-05; the Lab logs none yet: its parity is a TODO)
        public const string SurveyFields = "start / resume / complete: what = the run (sus, know.pre...); answer: what = run.item=value, a typed "
            + "answer's words in text (local only)";

        // The v1 freeze (the schema freezes before 17 Dec): the features of M2a and of M2b's researcher's mark
        public static IReadOnlyList<MetricEventDecl> V1 => Reference.Where(d => d.Block == M2a || d.Block == M2b).ToList();

        // A registry holding the given declarations (tests and the parity check; boot composes its own from each owner's Register)
        public static MetricEventList Registry(IEnumerable<MetricEventDecl> decls = null)
        {
            var l = new MetricEventList();
            foreach (var d in decls ?? V1) l.Register(d);
            return l;
        }

        // The composed list against the reference: a composed feature the reference lacks or names with other events or another owner,
        // and a feature of a built block that nobody registered. Empty: the boot's composition is the reference's (the parity guard)
        public static List<string> Differences(MetricEventList composed, IEnumerable<MetricEventDecl> reference, IEnumerable<string> builtBlocks)
        {
            var r = new List<string>();
            var refs = (reference ?? Reference).ToList();
            var built = new HashSet<string>(builtBlocks ?? Array.Empty<string>());
            foreach (var c in composed?.All ?? Array.Empty<MetricEventDecl>())
            {
                var d = refs.FirstOrDefault(x => x.Feature == c.Feature);
                if (d == null) r.Add(c.Feature + ": not in the reference");
                else
                {
                    if (string.Join(" ", c.Evs) != string.Join(" ", d.Evs)) r.Add(c.Feature + ": events " + string.Join(" ", c.Evs) + ", the reference " + string.Join(" ", d.Evs));
                    if (c.Owner != d.Owner) r.Add(c.Feature + ": owner " + c.Owner + ", the reference " + d.Owner);
                }
            }
            foreach (var d in refs.Where(x => built.Contains(x.Block) && composed?.Of(x.Feature) == null)) r.Add(d.Feature + ": not registered (" + d.Owner + ", " + d.Block + ")");
            return r;
        }

        private static MetricEventDecl D(string feature, string evs, string block, string fields, string owner) =>
            new MetricEventDecl(feature, evs.Split(' '), block, fields, owner);
    }
}

namespace TileStories.Services
{
    // The study's events from the domains' own (the Lab's services/study.js, round L2e): what each v1 event carries, so every emitter
    // writes the same line. Pure: the host's StudySession and each owner's AppMetrics.Log call read these.
    //   - At the consent's Yes, in this order: `app consent` (what = "yes · adult" | "yes · guardian + assent"), then `session start`
    //     (what = the profile "audience/depth/style/language"); the adaptation switch and the condition ride every event's own fields
    //     (adapt, cond), not the start's what.
    //   - `session end`: only New visitor writes it (why "new visitor"), while a session is open under a Yes; ms = from the session
    //     file's first event to now. A kill or a quit continues the same session (decided 2026-12-02, D2): the Lab's pagehide line
    //     ("the app left") is not ported.
    //   - `profile change`: what = "field=value (where from)"; a change the study or an experiment makes is not the visitor's: none.
    //   - `card close`: ms = the dwell, n = the blocks whose top the deepest scroll passed.
    //   - `search use`: what = text (a query of 2+ characters, once it rests 1.5 s, never twice the same), voice, or filter (one event
    //     per filter chip toggle, decided 2026-12-02).
    //   - `frame perf`: ms = the p95 of the minute's frame times; what = the thermal state.
    //   - `unprompted <outcome>`: shown, taken, notnow, ignored (ended and played are the manager's, not events).
    public static class StudyEventRule
    {
        public const string EndNewVisitor = "new visitor";
        public const int SearchRestMs = 1500;
        public const int SearchMinChars = 2;
        public const int FrameMinuteMs = 60000;

        // The events the consent's Yes writes, in order
        public static readonly IReadOnlyList<(string Feature, string Ev)> AtYes = new[] { ("app", "consent"), ("session", "start") };

        // The adaptation switch as every event's adapt field
        public static string Adapt(bool on) => on ? "on" : "off";

        // The session start's what: the profile in short
        public static string StartWhat(string audience, string depth, string style, string lang) =>
            string.Join("/", new[] { audience ?? "", depth ?? "", style ?? "", lang ?? "" });

        // The consent event's what (only a yes is written: without it nothing is)
        public static string ConsentWhat(ConsentWho who) => "yes · " + (who == ConsentWho.None ? ConsentRule.WhoWord(ConsentWho.Adult) : ConsentRule.WhoWord(who));

        // A profile change's what; null when the study or an experiment made it (Adaptive Off's fixed profile, a variant)
        public static string ProfileChangeWhat(string field, string value, string source)
        {
            if (source == "study" || source == "experiment") return null;
            return (field ?? "") + "=" + (value ?? "") + (string.IsNullOrEmpty(source) ? "" : " (" + source + ")");
        }

        // The study event of an unprompted outcome; null for the manager's own (ended, played)
        public static string UnpromptedEv(UnpromptedOutcome outcome) =>
            outcome == UnpromptedOutcome.Shown ? "shown" : outcome == UnpromptedOutcome.Taken ? "taken"
            : outcome == UnpromptedOutcome.NotNow ? "notnow" : outcome == UnpromptedOutcome.Ignored ? "ignored" : null;

        // May the session end be written now (a session open under a Yes)
        public static bool MayEnd(string session, ConsentAnswer answer) => !string.IsNullOrEmpty(session) && answer == ConsentAnswer.Yes;

        // The session end's ms: from the file's first event to now (no event yet: 0)
        public static double EndMs(DateTime? firstEvent, DateTime now) => firstEvent.HasValue ? Math.Max(0, (now - firstEvent.Value).TotalMilliseconds) : 0;

        // A card's blocks reached: those whose top the deepest scroll passed (tops and deepest in the card's own units)
        public static int BlocksReached(IEnumerable<double> blockTops, double deepest) => (blockTops ?? Enumerable.Empty<double>()).Count(t => t < deepest);

        // The minute's frame-time p95 (the Lab's studyFrameFlush); null with no frame
        public static double? FrameP95(IEnumerable<double> frameMs)
        {
            var d = (frameMs ?? Enumerable.Empty<double>()).OrderBy(x => x).ToList();
            if (d.Count == 0) return null;
            return d[Math.Min(d.Count - 1, (int)Math.Floor(d.Count * 0.95))];
        }

        // A text search is written once its query rests: 2+ characters, not the one written last
        public static bool SearchTextDue(string query, string lastWritten) => (query ?? "").Length >= SearchMinChars && query != lastWritten;
    }
}
