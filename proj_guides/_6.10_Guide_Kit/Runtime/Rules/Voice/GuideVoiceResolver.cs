using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // Which sources speak a line, in which voices, at what speed, under which name (the Lab's src/services/voice.js guideVoiceFor,
    // voiceSpeedFor, voiceIdLabel; VOICE_MAP section 2's rules 1-7; Unity GuideVoiceResolver). Editor rows
    // guide.the-mascot.voice-and-guide.the-voice, speeds-speed, a-line-with-no-recording, spoken-answer-voice-of-the-answers.
    //   1. A line: recorded, then live, then the device (or Silent when A line with no recording is Silent). An answer: live, then
    //      recorded, then the device; never Silent. A clip missing from the pack is the recorded source failing: the line goes on.
    //   2. The live voice derives from the set: an Azure set speaks live in its own voices, an ElevenLabs set in its ids, an Edge set
    //      as Azure with the same names, a Gemini set as Azure's default; a chosen provider (with its ids) wins; "device" never speaks.
    //   3. A live voice needs its key on this device and a build that allows it (a development build: README question 6); else it
    //      says why and hands the line on.
    //   4. The device voice: the author's pick for the language when the phone has it, else the best for the accent.
    //   5. The visitor's voice replaces the set when Settings offers the voice and the set is offered (or is the phone's voice); the
    //      phone's voice speaks every line AND every answer.
    //   6. The speed: the visitor's (when offered), else the author's; one list per AudioSpeedRule preset (Unity's, reused); Off is 1.
    //   7. The label: the set's name; a set not on the device: a published set stands in (the most lines, a private one last), said.
    // Pure.
    public static class GuideVoiceResolver
    {
        public const string Device = "device";
        public const string PhoneVoiceLabel = "The phone's voice";

        // The recipes a line may be rendered with (voicebench render.py; VoiceLineKey's recipe)
        public const string SecretRecipe = "secret";
        public const string CameoManRecipe = "cameo_man";
        public const string CameoWomanRecipe = "cameo_woman";

        private static readonly Dictionary<string, string> LiveOfSet = new Dictionary<string, string>
        {
            { "azure", "azure" }, { "edge", "azure" }, { "eleven", "eleven" }, { "gemini", "azure" },
        };

        private static readonly Dictionary<string, string> LiveName = new Dictionary<string, string>
        {
            { "azure", "Azure" }, { "eleven", "ElevenLabs" }, { "device", "the device voice" },
        };

        private static readonly Dictionary<string, string> AzureDefault = new Dictionary<string, string>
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

        // A set's name from its id alone ("azure-libby-fernanda": "Libby · Fernanda (Azure)") (Lab voiceIdLabel)
        public static string IdLabel(string id)
        {
            if (id == Device) return PhoneVoiceLabel;
            var q = (id ?? "").Split('-');
            if (q.Length <= 2) return id ?? "";
            string names = string.Join(" · ", q.Skip(1).Select(w => w.Length == 0 ? w : char.ToUpperInvariant(w[0]) + w.Substring(1)));
            return names + " (" + (ProviderName.TryGetValue(q[0], out var p) ? p : q[0]) + ")";
        }

        public static VoicePlan For(VoiceRequest req)
        {
            var V = req.Voice ?? new GuideVoiceSettings();
            var env = req.Env ?? new VoiceEnv();
            var vis = req.Visitor ?? new VisitorVoice();
            string lang = req.Lang ?? "";
            bool answer = req.Kind == SpeechKind.Answer;

            string id = V.set;
            bool mine = vis.VoiceOffered && vis.Voice != null && (vis.Voice == Device || env.Offered.Contains(vis.Voice));
            if (mine) id = vis.Voice;
            float speed = SpeedOf(V, vis);
            var speeds = AudioSpeedRule.OptionsOf(V.speeds);

            var dv = env.DeviceVoices.TryGetValue(lang, out var list) ? list : new List<string>();
            string pick = V.device?.FirstOrDefault(c => c != null && c.key == lang)?.value;
            var device = new VoiceSource { Kind = VoiceSourceKind.Device, Voice = !string.IsNullOrEmpty(pick) && dv.Contains(pick) ? pick : dv.FirstOrDefault() ?? "" };

            if (id == Device)
                return new VoicePlan { Order = new List<VoiceSource> { device }, Set = Device, Speed = speed, Speeds = speeds, Label = PhoneVoiceLabel, Mine = mine };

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

            var L = V.live ?? new LiveVoiceSettings();
            string prov = string.IsNullOrEmpty(L.provider) || L.provider == "set"
                ? (set != null && LiveOfSet.TryGetValue(set.Provider ?? "", out var p) ? p : "azure")
                : L.provider;
            VoiceSource live;
            if (prov == Device)
                live = new VoiceSource { Kind = VoiceSourceKind.Live, Provider = Device, Ok = false, Why = "the live voice is set to the device voice" };
            else
            {
                string sv = set != null && set.Voices.TryGetValue(lang, out var x) ? x : null;
                string own = L.ids?.FirstOrDefault(c => c != null && c.key == lang)?.value;
                string voice = set != null && LiveOfSet.TryGetValue(set.Provider ?? "", out var sp) && sp == prov && set.Provider != "gemini" && !string.IsNullOrEmpty(sv)
                    ? sv
                    : !string.IsNullOrEmpty(own) ? own : prov == "azure" && AzureDefault.TryGetValue(lang, out var dflt) ? dflt : "";
                string name = LiveName.TryGetValue(prov, out var n) ? n : prov;
                bool key = env.LiveKeys.Contains(prov);
                string why = !env.LiveAllowed ? "no live voice in this build" : !key ? "no " + name + " key on this device" : voice == "" ? "no " + name + " voice for " + lang.ToUpperInvariant() : "";
                live = new VoiceSource { Kind = VoiceSourceKind.Live, Provider = prov, Voice = voice, Model = prov == "eleven" ? L.model ?? "" : "", Ok = why == "", Why = why };
            }

            var tail = !answer && V.no_rec == "silent" ? new VoiceSource { Kind = VoiceSourceKind.Silent } : device;
            return new VoicePlan
            {
                Order = answer ? new List<VoiceSource> { live, rec, tail } : new List<VoiceSource> { rec, live, tail },
                Set = set?.Id ?? "", Speed = speed, Speeds = speeds, Label = set != null ? set.Name : PhoneVoiceLabel, StandIn = standIn, Mine = mine,
            };
        }

        // The source that speaks once the ones before it failed (a missing clip, no key, no live voice): the first able one after
        // `failed` (null: from the first), with each skipped source's why collected; null when none is left
        public static VoiceSource NextAfter(VoicePlan plan, VoiceSourceKind? failed, List<string> whys)
        {
            int i = 0;
            if (failed != null)
                for (int j = 0; j < plan.Order.Count; j++)
                    if (plan.Order[j].Kind == failed.Value) i = j + 1;
            for (; i < plan.Order.Count; i++)
            {
                var s = plan.Order[i];
                if (s.Kind == VoiceSourceKind.Device || s.Kind == VoiceSourceKind.Silent || s.Ok) return s;
                whys?.Add(s.Why);
            }
            return null;
        }
    }
}
