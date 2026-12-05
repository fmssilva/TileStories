using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // Which sources say a line, in which voice, at what speed, under which name.
    // The Lab's src/services/voice.js guideVoiceFor, voiceSpeedFor, voiceIdLabel (VOICE_MAP section 2), with _6.0 section 9's rule:
    // never the device's voice. Editor rows 7.1.2 (guide.the-mascot.voice-and-guide).
    //   1. A line: recorded, then live (unless A line with no recording is "captions"), then the words alone. An answer: live, then
    //      recorded, then the words alone. A clip missing from the pack is the recorded source failing: the line goes on.
    //   2. The live voice is always Azure: the set's own voice for the language (an Azure or Edge set), else the wall's Azure name for
    //      the language (live.ids), else Azure's default (Ryan, Duarte).
    //   3. A live voice needs an Azure key on this device, a build that allows it and a network that answers; else it says why and
    //      hands the line on.
    //   4. The visitor's voice replaces the set when Settings offers the voice and the set is offered.
    //   5. The speed: the visitor's (when offered), else the author's; one list per AudioSpeedRule preset; Off is 1.
    //   6. The label: the set's name; a set not on the device: a published set stands in (the most lines, a private one last), said.
    // Pure.
    public static class GuideVoiceResolver
    {
        public const string NoRecVoice = "voice", NoRecCaptions = "captions";
        public const string LiveName = "Azure";

        // The recipes a line may be rendered with (voicebench render.py; VoiceLineKey's recipe)
        public const string SecretRecipe = "secret";
        public const string CameoManRecipe = "cameo_man";
        public const string CameoWomanRecipe = "cameo_woman";

        // The set providers whose voices are Azure's own names (Edge speaks Azure's neural voices)
        private static readonly HashSet<string> AzureNamed = new HashSet<string> { "azure", "edge" };

        // Azure's default voice per language (the set azure-ryan-duarte's), when neither the set nor the wall names one
        public static readonly IReadOnlyDictionary<string, string> AzureDefault = new Dictionary<string, string>
        {
            { "en", "en-GB-RyanNeural" }, { "pt", "pt-PT-DuarteNeural" },
        };

        private static readonly Dictionary<string, string> ProviderName = new Dictionary<string, string>
        {
            { "azure", "Azure" }, { "eleven", "ElevenLabs" }, { "gemini", "Gemini" }, { "edge", "Edge, this computer only" },
        };

        // The speed in force (Lab voiceSpeedFor)
        public static float SpeedOf(GuideVoiceSettings voice, VisitorVoice visitor)
        {
            if (voice.speeds == AudioSpeedRule.Off) return AudioSpeedRule.Normal;
            float v = visitor != null && visitor.SpeedOffered && visitor.Speed != null ? visitor.Speed.Value : voice.speed;
            return v > 0 ? v : AudioSpeedRule.Normal;
        }

        // A set's name from its id alone ("azure-libby-fernanda": "Libby - Fernanda (Azure)") (Lab voiceIdLabel)
        public static string IdLabel(string id)
        {
            var q = (id ?? "").Split('-');
            if (q.Length <= 2) return id ?? "";
            string names = string.Join(" \u00b7 ", q.Skip(1).Select(w => w.Length == 0 ? w : char.ToUpperInvariant(w[0]) + w.Substring(1)));
            return names + " (" + (ProviderName.TryGetValue(q[0], out var p) ? p : q[0]) + ")";
        }

        // The Azure voice that says `lang` live for this set (rule 2); "" when none is known
        public static string LiveVoiceOf(VoiceSetInfo set, LiveVoiceSettings live, string lang)
        {
            if (set != null && AzureNamed.Contains(set.Provider ?? "") && set.Voices.TryGetValue(lang ?? "", out var own) && !string.IsNullOrEmpty(own))
                return own;
            string wall = live?.ids?.FirstOrDefault(c => c != null && c.key == lang)?.value;
            if (!string.IsNullOrEmpty(wall)) return wall;
            return AzureDefault.TryGetValue(lang ?? "", out var d) ? d : "";
        }

        public static VoicePlan For(VoiceRequest req)
        {
            var v = req.Voice ?? new GuideVoiceSettings();
            var env = req.Env ?? new VoiceEnv();
            var vis = req.Visitor ?? new VisitorVoice();
            string lang = req.Lang ?? "";
            bool answer = req.Kind == SpeechKind.Answer;

            string id = v.set;
            bool mine = vis.VoiceOffered && vis.Voice != null && env.Offered.Contains(vis.Voice);
            if (mine) id = vis.Voice;

            var set = env.Sets.FirstOrDefault(s => s.Id == id);
            string standIn = "";
            if (set == null)
            {
                set = env.Sets.OrderBy(s => s.Private ? 1 : 0).ThenByDescending(s => s.Lines).FirstOrDefault();
                if (set != null) standIn = IdLabel(id) + " is not on this device: " + set.Name + " stands in";
            }
            var rec = new VoiceSource
            {
                Kind = VoiceSourceKind.Recorded, Set = set?.Id ?? "", Voice = set?.Name ?? "", Ok = set != null,
                Why = set != null ? "" : "no recorded voice set on this device",
            };

            string voice = LiveVoiceOf(set, v.live, lang);
            string why = !answer && v.no_rec == NoRecCaptions ? "a line with no recording shows its words"
                : !env.LiveAllowed ? "no live voice in this build"
                : !env.LiveKey ? "no " + LiveName + " key on this device"
                : !env.Online ? "offline"
                : voice == "" ? "no " + LiveName + " voice for " + lang.ToUpperInvariant() : "";
            var live = new VoiceSource { Kind = VoiceSourceKind.Live, Set = set?.Id ?? id ?? "", Voice = voice, Ok = why == "", Why = why };
            var words = new VoiceSource { Kind = VoiceSourceKind.Captions };

            return new VoicePlan
            {
                Order = answer ? new List<VoiceSource> { live, rec, words } : new List<VoiceSource> { rec, live, words },
                Set = set?.Id ?? id ?? "", Speed = SpeedOf(v, vis), Speeds = AudioSpeedRule.OptionsOf(v.speeds),
                Label = set != null ? set.Name : IdLabel(id), StandIn = standIn, Mine = mine,
            };
        }

        // The source that speaks once the ones before it failed (a missing clip, no key, the service failing): the first able one
        // after `failed` (null: from the first), with each skipped source's why collected; the words alone are always able
        public static VoiceSource NextAfter(VoicePlan plan, VoiceSourceKind? failed, List<string> whys)
        {
            int i = 0;
            if (failed != null)
                for (int j = 0; j < plan.Order.Count; j++)
                    if (plan.Order[j].Kind == failed.Value) i = j + 1;
            for (; i < plan.Order.Count; i++)
            {
                var s = plan.Order[i];
                if (s.Kind == VoiceSourceKind.Captions || s.Ok) return s;
                whys?.Add(s.Why);
            }
            return new VoiceSource { Kind = VoiceSourceKind.Captions };
        }
    }
}
