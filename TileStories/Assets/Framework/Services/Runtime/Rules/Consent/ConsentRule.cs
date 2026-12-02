using System;
using System.Collections.Generic;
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

    // Who said yes (the Lab's P.fb.who, round L2e): a visitor old enough to say yes alone, or a child with the guardian's consent and
    // the child's own assent; None before a yes (a no keeps it None)
    public enum ConsentWho
    {
        None,
        Adult,
        GuardianAssent,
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

        // Who said yes, as stored and written in the consent event ("adult" | "guardian + assent" | "")
        public static string WhoWord(ConsentWho who) => who == ConsentWho.Adult ? "adult" : who == ConsentWho.GuardianAssent ? "guardian + assent" : "";

        public static ConsentWho ParseWho(string stored) =>
            stored == "adult" ? ConsentWho.Adult : stored == "guardian + assent" ? ConsentWho.GuardianAssent : ConsentWho.None;

        // The stored answer ("yes" | "no" | anything else unasked)
        public static ConsentAnswer Parse(string stored) =>
            stored == "yes" ? ConsentAnswer.Yes : stored == "no" ? ConsentAnswer.No : ConsentAnswer.Unasked;
    }
}

namespace TileStories.Services
{
    // The consent panel's step (the Lab's ui.fbx.step, round L2e): the adult's question, the guardian's consent for a child, the child's
    // own assent; Closed once answered
    public enum ConsentStep
    {
        Adult,
        Guardian,
        Assent,
        Closed,
    }

    // A tap on the consent panel (the Lab's data-fbconsent values): Yes, No thanks, A child with a grown-up, the guardian's yes, the
    // child's yes
    public enum ConsentTap
    {
        Yes,
        No,
        Child,
        Guardian,
        Assent,
    }

    // What a tap does: the next step, the answer (null while the panel is still open), who said yes, the manager's outcome for the
    // "consent" record (null while open), and whether the session starts (fbStart: a new session id, the variants, the Yes events)
    public readonly struct ConsentTapResult
    {
        public readonly ConsentStep Step;
        public readonly ConsentAnswer? Answer;
        public readonly ConsentWho Who;
        public readonly UnpromptedOutcome? Outcome;
        public readonly bool Starts;

        public ConsentTapResult(ConsentStep step, ConsentAnswer? answer, ConsentWho who, UnpromptedOutcome? outcome, bool starts)
        {
            Step = step;
            Answer = answer;
            Who = who;
            Outcome = outcome;
            Starts = starts;
        }
    }

    // The consent with a child's path (the Lab's feedback/feedback.js fbConsentShow, fbConsentAge, fbConsentLines, fbConsentChildHtml,
    // fbConsent; round L2e, children-ready):
    //   - "adult": who may say yes alone (from AloneAge: study mode the study's age, else the metrics'), Yes, No thanks, More, and "A
    //     child, with a grown-up";
    //   - "guardian": the grown-up decides for the child (the study's line first in study mode), then "assent": the child's own yes, in a
    //     child's words;
    //   - a no at any step is a no: nothing is written, no session (the outcome Not now); only the child's assent after the guardian's
    //     consent is a child's yes ("guardian + assent"). A guardian's consent alone is never a yes.
    // Pure: the view (ConsentView, M2a6) draws the step's words and sends each tap here.
    public static class ConsentFlowRule
    {
        // The panel opens on the adult's question (the manager's "consent" record: shown)
        public const ConsentStep First = ConsentStep.Adult;

        // The age from which a visitor says yes alone: in study mode the study's, else the metrics'; none set (0): 18
        public static int AloneAge(bool studyOn, int studyAge, int metricsAge)
        {
            int a = studyOn ? studyAge : metricsAge;
            return a > 0 ? a : 18;
        }

        public static ConsentTapResult Tap(ConsentStep step, ConsentTap tap)
        {
            switch (tap)
            {
                case ConsentTap.Child: return new ConsentTapResult(ConsentStep.Guardian, null, ConsentWho.None, null, false);
                case ConsentTap.Guardian: return new ConsentTapResult(ConsentStep.Assent, null, ConsentWho.None, null, false);
                case ConsentTap.Yes: return new ConsentTapResult(ConsentStep.Closed, ConsentAnswer.Yes, ConsentWho.Adult, UnpromptedOutcome.Taken, true);
                case ConsentTap.Assent: return new ConsentTapResult(ConsentStep.Closed, ConsentAnswer.Yes, ConsentWho.GuardianAssent, UnpromptedOutcome.Taken, true);
                default: return new ConsentTapResult(ConsentStep.Closed, ConsentAnswer.No, ConsentWho.None, UnpromptedOutcome.NotNow, false);
            }
        }

        // The step's lines (word keys, in order; the details are the privacy sheet's)
        public static IReadOnlyList<string> Lines(ConsentStep step, bool studyOn)
        {
            var l = new List<string>();
            if (step == ConsentStep.Assent) return new[] { "fb_assent_l1", "fb_assent_l2", "fb_assent_l3" };
            if (step == ConsentStep.Closed) return l;
            if (studyOn) l.Add("fb_consent_study_l0");
            if (step == ConsentStep.Guardian) l.AddRange(new[] { "fb_guardian_line", "fb_consent_l1", "fb_consent_l2", "fb_consent_l3" });
            else l.AddRange(new[] { "fb_consent_l1", "fb_consent_l2", "fb_consent_l3", "fb_consent_l4" });
            return l;
        }

        // The step's eyebrow, title, yes and no words (keys); the adult's step also shows fb_consent_who_adult with AloneAge, More and
        // fb_consent_who_child
        public static (string Eyebrow, string Title, string Yes, string No) Words(ConsentStep step) =>
            step == ConsentStep.Guardian ? ("fb_guardian_eye", "fb_guardian_title", "fb_guardian_yes", "fb_consent_no")
            : step == ConsentStep.Assent ? ("fb_assent_eye", "fb_assent_title", "fb_assent_yes", "fb_assent_no")
            : ("fb_consent_eye", "fb_consent_title", "fb_consent_yes", "fb_consent_no");
    }
}
