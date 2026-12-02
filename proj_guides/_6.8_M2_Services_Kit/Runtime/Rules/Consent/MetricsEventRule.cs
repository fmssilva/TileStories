using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The visit's side of every event (the Lab's fbBase): the anonymous id, the session, the profile's options, the experiment's
    // variant, study mode and the app's version
    public sealed class MetricsVisit
    {
        public string Id = "";
        public string Session = "";
        public string Audience = "";
        // The style and the mode, "playful . dark"
        public string Look = "";
        public string Length = "";
        public string Lang = "";
        public IReadOnlyDictionary<string, string> Variant;
        public bool Study;
        public string App = "";
    }

    // One event, in the one schema: only ids and numbers, never a name nor the words typed
    public sealed class MetricsEvent
    {
        public int V;
        public string Id = "";
        public string Session = "";
        public string T = "";
        public string Ev = "";
        public string Feature = "";
        public string What = "";
        public int? Ms;
        // A count (part 5: a card's close carries the blocks reached, _6.0 §4.6)
        public int? N;
        public string Aud = "";
        public string Look = "";
        public string Len = "";
        public string Lang = "";
        public Dictionary<string, string> Variant;
        public bool? Study;
        public string App = "";

        // A copy (its variant too)
        public MetricsEvent Copy()
        {
            var c = (MetricsEvent)MemberwiseClone();
            if (Variant != null) c.Variant = new Dictionary<string, string>(Variant);
            return c;
        }
    }

    // The one event schema (the Lab's feedback/feedback-plan.js FB_EVENT_FIELDS, FB_EVENT_KINDS, fbEvent): a place's card opened, a
    // route or a scene played and ended (its time), a keepsake made, the opinion's answers, an error. The metrics port cleans every
    // event here, after ConsentRule.MaySend(Metrics).
    public static class MetricsEventRule
    {
        public const int Schema = 1;
        public const int WhatMax = 40;

        // The event's fields, in order: what a sender writes, nothing else
        public static readonly string[] Fields =
            { "v", "id", "session", "t", "ev", "feature", "what", "ms", "n", "aud", "look", "len", "lang", "variant", "study", "app" };

        // The profile's fields: written only to the local study file under the study's consent; never sent to a remote service outside
        // study mode (_6.0 §9 Privacy)
        public static readonly string[] ProfileFields = { "aud", "look", "len", "lang" };

        public static readonly string[] Kinds = { "consent", "open", "complete", "time", "error", "answer" };

        // One event cleaned to the schema; null for an event kind outside it. what: an id or a score, at most 40 characters; ms: a
        // whole number of milliseconds, never negative; t: the time stamp the port adds
        public static MetricsEvent Clean(MetricsVisit visit, string ev, string feature, string what = null, double? ms = null, string t = "")
        {
            if (!Kinds.Contains(ev)) return null;
            return Build(visit, ev, feature, what, ms, null, t);
        }

        // Part 5: one event of the declared list (EventListV1 and each block's own), null for a pair the list does not declare; n: a
        // count, whole and never negative
        public static MetricsEvent CleanDeclared(MetricsVisit visit, MetricEventList list, string feature, string ev, string what = null,
            double? ms = null, int? n = null, string t = "")
        {
            if (list == null || !list.IsDeclared(feature, ev)) return null;
            return Build(visit, ev, feature, what, ms, n, t);
        }

        // What a remote sender may carry (_6.0 §9 Privacy): outside study mode the profile's fields are dropped; the local study file
        // keeps the event whole (SessionLineRule)
        public static MetricsEvent ForRemote(MetricsEvent e)
        {
            if (e == null) return null;
            var r = e.Copy();
            if (e.Study != true) r.Aud = r.Look = r.Len = r.Lang = "";
            return r;
        }

        private static MetricsEvent Build(MetricsVisit visit, string ev, string feature, string what, double? ms, int? n, string t)
        {
            visit = visit ?? new MetricsVisit();
            var e = new MetricsEvent
            {
                V = Schema,
                Id = visit.Id ?? "",
                Session = visit.Session ?? "",
                T = t ?? "",
                Ev = ev,
                Feature = feature ?? "",
                What = what == null ? "" : what.Length > WhatMax ? what.Substring(0, WhatMax) : what,
                Aud = visit.Audience ?? "",
                Look = visit.Look ?? "",
                Len = visit.Length ?? "",
                Lang = visit.Lang ?? "",
                Variant = visit.Variant != null && visit.Variant.Count > 0 ? new Dictionary<string, string>(visit.Variant.ToDictionary(p => p.Key, p => p.Value)) : null,
                Study = visit.Study ? true : (bool?)null,
                App = visit.App ?? "",
            };
            if (ms.HasValue) e.Ms = Math.Max(0, (int)Math.Floor((double.IsNaN(ms.Value) ? 0 : ms.Value) + 0.5));
            if (n.HasValue) e.N = Math.Max(0, n.Value);
            return e;
        }

        // The event's fields that hold a value, in the schema's order: what the sender writes (an empty field is dropped)
        public static List<KeyValuePair<string, object>> Pairs(MetricsEvent e)
        {
            var result = new List<KeyValuePair<string, object>>();
            if (e == null) return result;
            void Add(string name, object v)
            {
                if (v == null || v is string s && s == "") return;
                result.Add(new KeyValuePair<string, object>(name, v));
            }
            Add("v", e.V);
            Add("id", e.Id);
            Add("session", e.Session);
            Add("t", e.T);
            Add("ev", e.Ev);
            Add("feature", e.Feature);
            Add("what", e.What);
            Add("ms", e.Ms);
            Add("n", e.N);
            Add("aud", e.Aud);
            Add("look", e.Look);
            Add("len", e.Len);
            Add("lang", e.Lang);
            Add("variant", e.Variant);
            Add("study", e.Study);
            Add("app", e.App);
            return result;
        }
    }
}
