using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Guide
{
    // The voice resolver's records: speech kinds, sources, device facts, the plan.
    // Guide kit Runtime/Records/VoiceRecords.cs, without the device voice (_6.0 section 9: never the device's voice).

    // What a line is: a line (recorded first) or an answer (live first)
    public enum SpeechKind
    {
        Line,
        Answer,
    }

    // A source that may say a line: its rendered clip, Azure live, or its words alone (captions only, silent)
    public enum VoiceSourceKind
    {
        Recorded,
        Live,
        Captions,
    }

    // One voice set as the resolver reads it (built from the packs' manifests; Lab voiceSetsInfo)
    public sealed class VoiceSetInfo
    {
        public string Id = "";
        public string Provider = "";
        public Dictionary<string, string> Voices = new Dictionary<string, string>();
        public int Lines;
        public bool Private;
        public string Name = "";
    }

    // The device the resolver runs on: whether an Azure key is stored here, whether this build may speak live at all, whether the
    // network answers (Wi-Fi or mobile, not slow), the sets here, the sets offered to visitors (Lab voiceEnv)
    public sealed class VoiceEnv
    {
        public bool LiveKey;
        public bool LiveAllowed;
        public bool Online = true;
        public List<VoiceSetInfo> Sets = new List<VoiceSetInfo>();
        public List<string> Offered = new List<string>();
    }

    // The visitor's own voice and speed (Settings > The guide; P.guide), and what the App's Settings offer (D.app.settings.guide)
    public sealed class VisitorVoice
    {
        public string Voice;
        public float? Speed;
        public bool VoiceOffered = true;
        public bool SpeedOffered = true;
    }

    public sealed class VoiceRequest
    {
        public string Lang = "en";
        public SpeechKind Kind = SpeechKind.Line;
        public GuideVoiceSettings Voice = new GuideVoiceSettings();
        public VisitorVoice Visitor = new VisitorVoice();
        public VoiceEnv Env = new VoiceEnv();
    }

    public sealed class VoiceSource
    {
        public VoiceSourceKind Kind;
        public string Set = "";

        // The Azure voice name (live), or the set's name (recorded)
        public string Voice = "";
        public bool Ok = true;

        // Why it cannot speak ("" when it can): said in Speaking now
        public string Why = "";
    }

    // The resolution of one line or answer: the sources in order (one that fails hands the line on, with why), the set, the speed, the
    // speeds offered, the label of the voice, and a stand-in's note
    public sealed class VoicePlan
    {
        public List<VoiceSource> Order = new List<VoiceSource>();
        public string Set = "";
        public float Speed = 1f;
        public IReadOnlyList<float> Speeds;
        public string Label = "";
        public string StandIn = "";
        public bool Mine;
    }
}
