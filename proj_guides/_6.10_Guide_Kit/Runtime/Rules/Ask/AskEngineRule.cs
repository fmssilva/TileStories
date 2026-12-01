using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // Who answers, and what a failure becomes (the Lab's src/agent/agent.js agProvider, agentSample's cap and timeout, agErr, agNote;
    // src/guide/ask.js ask()'s offline path; _6.0 section 9: Ask with real AI for the pilot on the developer's own device, the key
    // pasted once in a development build and kept in the device's secure storage, never in the build or git; the proxy after the
    // pilot). Editor rows guide.ask-the-mascot.the-engine, what-the-visitor-sees (Answers from), the-development-key-field.
    //   - The model answers when Answers from is AI, the build is a development build, a key is stored on the device, the visitor said
    //     Yes to the consent (its words say the questions go to the AI service: README question 1), the device is online and the
    //     session's questions are under the cap (40). Otherwise the offline reading of the library answers, with a short note.
    //   - A failure mid-answer (timeout after 12 s, rate limited, an HTTP error, a refusal) gives the note and the offline answer; a
    //     cancel (the visitor closed Ask, a new question) gives nothing.
    //   - The model's last step may call no tool (tool_choice none), so it answers in words.
    // No network call and no key here: the host's transport sends the shaped request (AskRequestRule) with the key it reads from
    // Services' ISecretStore (SecretNames.AskApiKey). Pure.
    public static class AskEngineRule
    {
        public static AskEngineChoice Choose(AskSettings s, AskDeviceFacts d)
        {
            s = s ?? new AskSettings();
            d = d ?? new AskDeviceFacts();
            if (s.answers_from != "ai") return new AskEngineChoice(AskEngine.Offline, "");
            if (!d.DevelopmentBuild) return new AskEngineChoice(AskEngine.Offline, "no_build");
            if (!d.HasKey) return new AskEngineChoice(AskEngine.Offline, "no_key");
            if (d.Consent != ConsentAnswer.Yes) return new AskEngineChoice(AskEngine.Offline, "no_consent");
            if (!d.Online) return new AskEngineChoice(AskEngine.Offline, "offline");
            if (d.AskedThisSession >= s.cap) return new AskEngineChoice(AskEngine.Offline, "cap");
            return new AskEngineChoice(AskEngine.Model, "");
        }

        // Whether the model's step n (1 = the first) may call tools: the last allowed step may not
        public static bool ToolsAllowed(AskSettings s, int step) => step < (s?.steps ?? 3);

        // A model step's end as the transport saw it (Lab agErr and agentSample's catch)
        public static AskFailure FailureOf(int httpStatus, bool timedOut, bool cancelled, string stopReason)
        {
            if (cancelled) return AskFailure.Cancelled;
            if (timedOut) return AskFailure.Timeout;
            if (httpStatus == 429) return AskFailure.RateLimited;
            if (httpStatus != 0 && (httpStatus < 200 || httpStatus >= 300)) return AskFailure.Http;
            if (stopReason == "refusal") return AskFailure.Refusal;
            return AskFailure.None;
        }

        // The failure's code, as the note and the trace say it ("timeout", "rate_limited", "http_503", "refusal", "cap", ...)
        public static string Code(AskFailure f, int httpStatus = 0)
        {
            switch (f)
            {
                case AskFailure.None: return "";
                case AskFailure.Http: return "http_" + httpStatus;
                case AskFailure.RateLimited: return "rate_limited";
                case AskFailure.NoKey: return "no_key";
                case AskFailure.NoConsent: return "no_consent";
                default: return f.ToString().ToLowerInvariant();
            }
        }

        // The note before an offline answer (Lab agNote): the cap's own words, else the offline words naming the code; a cancel none
        public static string NoteKey(AskFailure f) => f == AskFailure.Cancelled || f == AskFailure.None ? "" : f == AskFailure.Cap ? "ag_note_cap" : "ag_note_offline";

        // The engine's why as a failure (the note before the offline answer when the model was not asked at all)
        public static AskFailure FailureOf(AskEngineChoice c)
        {
            switch (c.Why)
            {
                case "cap": return AskFailure.Cap;
                case "no_key": return AskFailure.NoKey;
                case "no_consent": return AskFailure.NoConsent;
                case "offline": return AskFailure.Offline;
                case "no_build": return AskFailure.Offline;
                default: return AskFailure.None;
            }
        }

        // Whether a failure falls back to the offline answer (every one but a cancel)
        public static bool FallsBack(AskFailure f) => f != AskFailure.None && f != AskFailure.Cancelled;
    }
}
