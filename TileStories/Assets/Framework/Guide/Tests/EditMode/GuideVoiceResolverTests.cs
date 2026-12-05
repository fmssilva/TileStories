using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The voice resolver: recorded, live Azure, the words alone; never the device.
    // The voice resolver (src/services/voice.js guideVoiceFor; tests/test10l [order] [live] [keys] [visitor] [speed] [label]) without
    // the device voice (_6.0 section 9): a line is recorded, live, then the words alone; an answer live first; the live voice always
    // Azure. The Guide kit's GuideVoiceResolverTests, the device's checks rewritten to "never the device".
    [Category("Guide")]
    public class GuideVoiceResolverTests
    {
        // test10l's voice sets (voicebench's own ids and voices)
        private static List<VoiceSetInfo> Sets() => new List<VoiceSetInfo>
        {
            new VoiceSetInfo { Id = "azure-ryan-duarte", Provider = "azure", Voices = V("en-GB-RyanNeural", "pt-PT-DuarteNeural"), Lines = 596, Name = "Ryan \u00b7 Duarte (Azure)" },
            new VoiceSetInfo { Id = "azure-sonia-raquel", Provider = "azure", Voices = V("en-GB-SoniaNeural", "pt-PT-RaquelNeural"), Lines = 596, Name = "Sonia \u00b7 Raquel (Azure)" },
            new VoiceSetInfo { Id = "eleven-a-b", Provider = "eleven", Voices = V("idEN", "idPT"), Lines = 58, Name = "Bella \u00b7 Luis (ElevenLabs)" },
            new VoiceSetInfo { Id = "edge-sonia-raquel", Provider = "edge", Voices = V("en-GB-SoniaNeural", "pt-PT-RaquelNeural"), Lines = 59, Private = true, Name = "Sonia \u00b7 Raquel (Edge, this computer only)" },
            new VoiceSetInfo { Id = "gemini-kore-kore", Provider = "gemini", Voices = V("Kore", "Kore"), Lines = 8, Name = "Kore \u00b7 Kore (Gemini)" },
        };

        private static Dictionary<string, string> V(string en, string pt) => new Dictionary<string, string> { { "en", en }, { "pt", pt } };
        private static List<ScopeCell> T(string en, string pt) => new List<ScopeCell> { new ScopeCell("en", en), new ScopeCell("pt", pt) };

        private static VoiceEnv Env() => new VoiceEnv
        {
            LiveKey = true, LiveAllowed = true, Online = true, Sets = Sets(), Offered = new List<string> { "azure-ryan-duarte", "azure-sonia-raquel" },
        };

        private static VoicePlan F(string lang = "en", SpeechKind kind = SpeechKind.Line, GuideVoiceSettings voice = null, VisitorVoice visitor = null, VoiceEnv env = null) =>
            GuideVoiceResolver.For(new VoiceRequest { Lang = lang, Kind = kind, Voice = voice ?? new GuideVoiceSettings(), Visitor = visitor ?? new VisitorVoice(), Env = env ?? Env() });

        private static string Srcs(VoicePlan p) => string.Join(",", p.Order.Select(s => s.Kind.ToString().ToLowerInvariant()));
        private static VoiceSource Live(VoicePlan p) => p.Order.First(s => s.Kind == VoiceSourceKind.Live);

        [Test]
        public void Order_ALineRecordedFirst_AnAnswerLiveFirst_TheWordsAloneLast_NeverTheDevice()
        {
            Assert.AreEqual("recorded,live,captions", Srcs(F()));
            Assert.AreEqual("live,recorded,captions", Srcs(F(kind: SpeechKind.Answer)));
            CollectionAssert.AreEqual(new[] { "Recorded", "Live", "Captions" }, System.Enum.GetNames(typeof(VoiceSourceKind)), "no device source exists");
            var captions = new GuideVoiceSettings { no_rec = GuideVoiceResolver.NoRecCaptions };
            Assert.AreEqual((false, "a line with no recording shows its words"), (Live(F(voice: captions)).Ok, Live(F(voice: captions)).Why));
            Assert.IsTrue(Live(F(kind: SpeechKind.Answer, voice: captions)).Ok, "an answer is always said live when it can be");
        }

        [Test]
        public void Live_AlwaysAzure_TheSetsOwnVoice_ElseTheWallsName_ElseAzuresDefault()
        {
            VoiceSource L(string set, string lang = "en", LiveVoiceSettings live = null) => Live(F(lang, voice: new GuideVoiceSettings { set = set, live = live ?? new LiveVoiceSettings() }));
            Assert.AreEqual(("en-GB-SoniaNeural", "pt-PT-RaquelNeural"), (L("azure-sonia-raquel").Voice, L("azure-sonia-raquel", "pt").Voice));
            Assert.AreEqual("en-GB-SoniaNeural", L("edge-sonia-raquel").Voice, "an Edge set: Azure's same names");
            Assert.AreEqual("pt-PT-DuarteNeural", L("eleven-a-b", "pt").Voice, "an ElevenLabs set's ids are no Azure voices: Azure's default");
            Assert.AreEqual("pt-PT-DuarteNeural", L("gemini-kore-kore", "pt").Voice, "a Gemini set: Azure's default");
            Assert.AreEqual("pt-PT-FernandaNeural", L("eleven-a-b", "pt", new LiveVoiceSettings { ids = T("en-GB-LibbyNeural", "pt-PT-FernandaNeural") }).Voice,
                "the wall's Azure name for the language speaks for a set with none");
            Assert.AreEqual("pt-PT-RaquelNeural", L("azure-sonia-raquel", "pt", new LiveVoiceSettings { ids = T("x", "pt-PT-FernandaNeural") }).Voice,
                "an Azure set's own voice wins");
            Assert.AreEqual((false, "no Azure voice for FR"), (L("eleven-a-b", "fr").Ok, L("eleven-a-b", "fr").Why));
        }

        [Test]
        public void Keys_NoKey_ABuildWithoutLive_Offline_DoNotSpeak_AndSayWhy()
        {
            var nk = Env();
            nk.LiveKey = false;
            Assert.AreEqual((false, "no Azure key on this device"), (Live(F(env: nk)).Ok, Live(F(env: nk)).Why));
            var rel = Env();
            rel.LiveAllowed = false;
            Assert.AreEqual((false, "no live voice in this build"), (Live(F(env: rel)).Ok, Live(F(env: rel)).Why));
            var off = Env();
            off.Online = false;
            Assert.AreEqual((false, "offline"), (Live(F(env: off)).Ok, Live(F(env: off)).Why));
            Assert.IsTrue(Live(F()).Ok);
        }

        [Test]
        public void Visitor_AnOfferedSetReplaces_NotOfferedKeepsTheAuthors_ThePhonesVoiceIsNoChoice()
        {
            var vs = F(visitor: new VisitorVoice { Voice = "azure-sonia-raquel" });
            Assert.AreEqual(("azure-sonia-raquel", "azure-sonia-raquel", "en-GB-SoniaNeural"), (vs.Set, vs.Order[0].Set, Live(vs).Voice));
            Assert.AreEqual("azure-ryan-duarte", F(visitor: new VisitorVoice { Voice = "eleven-a-b" }).Set, "a set not offered (58 lines)");
            Assert.AreEqual("azure-ryan-duarte", F(visitor: new VisitorVoice { Voice = "azure-sonia-raquel", VoiceOffered = false }).Set, "the voice not offered in Settings");
            var device = F(kind: SpeechKind.Answer, visitor: new VisitorVoice { Voice = "device" });
            Assert.AreEqual(("azure-ryan-duarte", "live,recorded,captions"), (device.Set, Srcs(device)), "\"device\" is no set: the author's voice speaks");
        }

        [Test]
        public void Speed_TheVisitorsOverTheAuthors_OffIsOne_OneListPerAudioSpeedRulePreset()
        {
            Assert.AreEqual(1.5f, F(visitor: new VisitorVoice { Speed = 1.5f }).Speed);
            Assert.AreEqual(1f, F(visitor: new VisitorVoice { Speed = 1.5f, SpeedOffered = false }).Speed);
            Assert.AreEqual(0.75f, F(voice: new GuideVoiceSettings { speed = 0.75f }).Speed);
            var off = F(voice: new GuideVoiceSettings { speeds = "off" }, visitor: new VisitorVoice { Speed = 2f });
            Assert.AreEqual((1f, "1"), (off.Speed, string.Join(",", off.Speeds)));
            Assert.AreEqual("0.75,1,1.25,1.5", string.Join(",", F(voice: new GuideVoiceSettings { speeds = "narration" }).Speeds));
            Assert.AreEqual("0.5,0.75,1,1.25,1.5,2", string.Join(",", F().Speeds));
        }

        [Test]
        public void Label_TheSetsName_ASetNotHere_APublishedSetStandsIn_AndSaysSo()
        {
            Assert.AreEqual("Sonia \u00b7 Raquel (Azure)", F(voice: new GuideVoiceSettings { set = "azure-sonia-raquel" }).Label);
            var env = Env();
            env.Sets = Sets().Skip(2).ToList();
            var si = F(voice: new GuideVoiceSettings { set = "azure-libby-fernanda" }, env: env);
            Assert.AreEqual("eleven-a-b", si.Set, "the most lines, a private set last");
            Assert.AreEqual("Libby \u00b7 Fernanda (Azure) is not on this device: Bella \u00b7 Luis (ElevenLabs) stands in", si.StandIn);
            var none = F(env: new VoiceEnv { LiveKey = true, LiveAllowed = true });
            Assert.AreEqual((false, "no recorded voice set on this device"), (none.Order[0].Ok, none.Order[0].Why));
            Assert.AreEqual("en-GB-RyanNeural", Live(none).Voice, "no pack here: the live voice still speaks in Azure's default");
        }

        [Test]
        public void AMissingClip_HandsTheLineOn_ToTheNextSourceThatCanSpeak_TheWordsAloneAlwaysCan()
        {
            var env = Env();
            env.LiveKey = false;
            var plan = F(env: env);
            var whys = new List<string>();
            var next = GuideVoiceResolver.NextAfter(plan, VoiceSourceKind.Recorded, whys);
            Assert.AreEqual(VoiceSourceKind.Captions, next.Kind, "the clip is missing, no live key: the words alone");
            CollectionAssert.AreEqual(new[] { "no Azure key on this device" }, whys);
            Assert.AreEqual(VoiceSourceKind.Recorded, GuideVoiceResolver.NextAfter(plan, null, null).Kind);
            Assert.AreEqual(VoiceSourceKind.Live, GuideVoiceResolver.NextAfter(F(), VoiceSourceKind.Recorded, null).Kind);
            Assert.AreEqual(VoiceSourceKind.Captions, GuideVoiceResolver.NextAfter(F(), VoiceSourceKind.Captions, null).Kind, "nothing after the words: still the words");
        }
    }
}
