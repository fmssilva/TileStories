using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // The visit's side of every event (the Lab's feedback.js fbBase): the anonymous id, the session, the profile's options, the
    // adaptation switch and the condition (the study's own record), the experiment's variant, study mode, the app's version and build
    public sealed class MetricsVisit
    {
        public string Id = "";
        public string Session = "";
        public string Audience = "";
        // The style and the mode, "playful · dark"
        public string Look = "";
        public string Length = "";
        public string Lang = "";
        // The adaptation switch: "on" | "off" (StudyEventRule.Adapt); "" none
        public string Adapt = "";
        // The study's condition ("", "A", "B"); "" none
        public string Cond = "";
        public IReadOnlyDictionary<string, string> Variant;
        public bool Study;
        // Application.version ("1.0.0"); the Lab's APP_VERSION.version
        public string App = "";
        // The build number (Android's versionCode; 0 in the Editor); null: none
        public int? Build;
    }

    // One event, in the one schema: only ids and numbers, never a name nor the words typed (but `text`: a typed survey answer, local only)
    public sealed class MetricsEvent
    {
        public int V;
        public string Id = "";
        public string Session = "";
        public string T = "";
        public string Ev = "";
        public string Feature = "";
        public string What = "";
        // A survey answer the visitor typed (M13): the local study file only, never sent (ForRemote drops it in any mode)
        public string Text = "";
        public int? Ms;
        // A count (a card's close carries the blocks reached, _6.0 §4.6)
        public int? N;
        public string Aud = "";
        public string Look = "";
        public string Len = "";
        public string Lang = "";
        public string Adapt = "";
        public string Cond = "";
        public Dictionary<string, string> Variant;
        public bool? Study;
        public string App = "";
        public int? Build;

        // A copy (its variant too)
        public MetricsEvent Copy()
        {
            var c = (MetricsEvent)MemberwiseClone();
            if (Variant != null) c.Variant = new Dictionary<string, string>(Variant);
            return c;
        }
    }

    // The one event schema (the Lab's feedback/feedback-plan.js FB_EVENT_FIELDS and fbEvent, round L2e): a pair the declared event
    // list (MetricEventList, the Lab's services/study-plan.js STUDY_EVENTS) does not declare is dropped; every field outside the schema
    // too. The metrics port cleans every event here, after ConsentRule.MaySend(Metrics). The committed Lab before L2e kept six event kinds
    // (FB_EVENT_KINDS, part 1's Clean): L2e retired them for the declared list, and so does the kit.
    public static class MetricsEventRule
    {
        public const int Schema = 1;
        public const int WhatMax = 40;
        public const int TextMax = 2000;

        // The event's fields, in order: what a sender writes, nothing else (the Lab's FB_EVENT_FIELDS, plus Unity's `text`, M13)
        public static readonly string[] Fields =
            { "v", "id", "session", "t", "ev", "feature", "what", "text", "ms", "n", "aud", "look", "len", "lang", "adapt", "cond", "variant", "study", "app", "build" };

        // The study's own fields: written to the local study file under the study's consent; never sent to a remote service outside
        // study mode (_6.0 §9 Privacy; the Lab's fbLog drops these six from the remote copy)
        public static readonly string[] ProfileFields = { "aud", "look", "len", "lang", "adapt", "cond" };

        // The fields that never leave the device, in any mode: a typed survey answer (M13)
        public static readonly string[] LocalOnlyFields = { "text" };

        // One event of the declared list (EventListV1 and each block's own), null for a pair the list does not declare. what: an id or
        // a score, at most 40 characters; ms: whole milliseconds, never negative; n: a count, never negative; t: the port's time stamp
        public static MetricsEvent CleanDeclared(MetricsVisit visit, MetricEventList list, string feature, string ev, string what = null,
            double? ms = null, int? n = null, string t = "", string text = null)
        {
            if (list == null || !list.IsDeclared(feature, ev)) return null;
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
                Text = text == null ? "" : text.Length > TextMax ? text.Substring(0, TextMax) : text,
                Aud = visit.Audience ?? "",
                Look = visit.Look ?? "",
                Len = visit.Length ?? "",
                Lang = visit.Lang ?? "",
                Adapt = visit.Adapt ?? "",
                Cond = visit.Cond ?? "",
                Variant = visit.Variant != null && visit.Variant.Count > 0 ? new Dictionary<string, string>(visit.Variant.ToDictionary(p => p.Key, p => p.Value)) : null,
                Study = visit.Study ? true : (bool?)null,
                App = visit.App ?? "",
                Build = visit.Build,
            };
            if (ms.HasValue) e.Ms = Math.Max(0, (int)Math.Floor((double.IsNaN(ms.Value) ? 0 : ms.Value) + 0.5));
            if (n.HasValue) e.N = Math.Max(0, n.Value);
            return e;
        }

        // What a remote sender may carry (_6.0 §9 Privacy): outside study mode the study's own fields are dropped; a typed answer
        // (LocalOnlyFields) is dropped in every mode; the local study file keeps the event whole (SessionLineRule)
        public static MetricsEvent ForRemote(MetricsEvent e)
        {
            if (e == null) return null;
            var r = e.Copy();
            if (e.Study != true) r.Aud = r.Look = r.Len = r.Lang = r.Adapt = r.Cond = "";
            r.Text = "";
            return r;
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
            Add("text", e.Text);
            Add("ms", e.Ms);
            Add("n", e.N);
            Add("aud", e.Aud);
            Add("look", e.Look);
            Add("len", e.Len);
            Add("lang", e.Lang);
            Add("adapt", e.Adapt);
            Add("cond", e.Cond);
            Add("variant", e.Variant);
            Add("study", e.Study);
            Add("app", e.App);
            Add("build", e.Build);
            return result;
        }
    }
}
