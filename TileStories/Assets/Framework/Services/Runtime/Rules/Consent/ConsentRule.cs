using System;
using System.Text;

namespace TileStories.Services
{
    // The visitor's answer to the consent, once a visit, after Start (the Lab's P.fb.consent: null | "yes" | "no")
    public enum ConsentAnswer
    {
        Unasked,
        Yes,
        No,
    }

    // What the app may send off the phone
    public enum SendKind
    {
        // The automatic metrics (the one event schema: MetricsEventRule)
        Metrics,
        // A crash report (none in the Lab: README question 3)
        CrashReport,
        // A correction or an addition the visitor writes and sends
        ContentMessage,
        // The visit's opinion (the stars, a comment, the questionnaires) the visitor fills and sends
        Opinion,
    }

    // Consent gating (the Lab's feedback/feedback.js fbConsentDue, fbLog's gate, fbStudyEnd's id, feedback-plan.js fbAnonId; GDPR):
    //   - before any metric, once a visit, after Start: Yes (an anonymous id, never the phone's) or No thanks;
    //   - nothing is measured before Yes, nothing after No;
    //   - what the visitor writes and sends (a correction, the opinion) needs no consent; the opinion carries the anonymous id only
    //     after Yes.
    // The gate sits in Services, at the metrics port every domain logs through; the consent's view, its words and the outbox are the
    // Feedback domain's (PORT_MAP section 5). Pure: every input is an argument.
    public static class ConsentRule
    {
        // The anonymous id's letters: no 0/o, 1/l/i (readable when a visitor reads it out)
        public const string IdAlphabet = "abcdefghjkmnpqrstuvwxyz23456789";
        public const int IdLength = 10;

        // The consent shows: the metrics are on (App > 1.7 Automatic metrics) and the visitor has not answered this visit
        public static bool Due(bool metricsOn, ConsentAnswer answer) => metricsOn && answer == ConsentAnswer.Unasked;

        // May the app send this now? metricsOn: App > 1.7 Automatic metrics; crashReportsOn: the build's crash reporting;
        // developmentBuild: a development build on the developer's own device
        public static bool MaySend(SendKind kind, ConsentAnswer answer, bool metricsOn, bool crashReportsOn, bool developmentBuild)
        {
            switch (kind)
            {
                case SendKind.Metrics: return metricsOn && answer == ConsentAnswer.Yes;
                case SendKind.CrashReport: return crashReportsOn && (developmentBuild || answer == ConsentAnswer.Yes);
                default: return true;
            }
        }

        // The id an opinion is sent with: the visit's anonymous id after Yes, else none (answers only)
        public static string OpinionId(ConsentAnswer answer, string anonymousId) => answer == ConsentAnswer.Yes ? anonymousId ?? "" : "";

        // A new anonymous id at Yes: "v-" and ten random letters and digits, never derived from the phone or the visitor.
        // random: 0 <= x < 1 (tests pass their own)
        public static string NewAnonymousId(Func<double> random)
        {
            var s = new StringBuilder("v-");
            for (int i = 0; i < IdLength; i++)
                s.Append(IdAlphabet[(int)Math.Floor(random() * IdAlphabet.Length) % IdAlphabet.Length]);
            return s.ToString();
        }

        // The stored answer ("yes" | "no" | anything else unasked)
        public static ConsentAnswer Parse(string stored) =>
            stored == "yes" ? ConsentAnswer.Yes : stored == "no" ? ConsentAnswer.No : ConsentAnswer.Unasked;
    }
}
