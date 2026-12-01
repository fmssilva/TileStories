using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Guide
{
    // What a line is: a line (recorded first) or an answer (the model's or the search's words: live first, never Silent)
    public enum SpeechKind
    {
        Line,
        Answer,
    }

    // A source that may speak a line
    public enum VoiceSourceKind
    {
        Recorded,
        Live,
        Device,
        Silent,
    }

    // One voice set as the resolver reads it (the host builds it from the packs it can load; Lab voiceSetsInfo)
    public sealed class VoiceSetInfo
    {
        public string Id = "";
        public string Provider = "";
        public Dictionary<string, string> Voices = new Dictionary<string, string>();
        public int Lines;
        public bool Private;
        public string Name = "";
    }

    // The device the resolver runs on (Lab voiceEnv): which live providers have a key here, whether a live voice may run in this
    // build at all, the sets here, the sets offered to visitors (100 % in every language), the platform voices per language (best first)
    public sealed class VoiceEnv
    {
        public HashSet<string> LiveKeys = new HashSet<string>();
        public bool LiveAllowed;
        public List<VoiceSetInfo> Sets = new List<VoiceSetInfo>();
        public List<string> Offered = new List<string>();
        public Dictionary<string, List<string>> DeviceVoices = new Dictionary<string, List<string>>();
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
        public string Provider = "";
        public string Voice = "";
        public string Model = "";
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
