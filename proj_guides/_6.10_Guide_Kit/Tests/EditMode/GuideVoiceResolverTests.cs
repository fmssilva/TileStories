using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The voice resolver (src/services/voice.js guideVoiceFor; tests/test10l [order] [live] [keys] [device] [visitor] [speed] [label])
    public class GuideVoiceResolverTests
    {
        private static VoicePlan F(string lang = "en", SpeechKind kind = SpeechKind.Line, GuideVoiceSettings voice = null, VisitorVoice visitor = null, VoiceEnv env = null) =>
            GuideVoiceResolver.For(new VoiceRequest { Lang = lang, Kind = kind, Voice = voice ?? new GuideVoiceSettings(), Visitor = visitor ?? new VisitorVoice(), Env = env ?? LabGuideFixture.Env() });

        private static string Srcs(VoicePlan p) => string.Join(",", p.Order.Select(s => s.Kind.ToString().ToLowerInvariant()));
        private static VoiceSource Live(VoicePlan p) => p.Order.First(s => s.Kind == VoiceSourceKind.Live);
        private static VoiceSource Dev(VoicePlan p) => p.Order.First(s => s.Kind == VoiceSourceKind.Device);

        [Test]
        public void Order_ALineRecordedFirst_AnAnswerLiveFirst_SilentOnlyForLines()
        {
            Assert.AreEqual("recorded,live,device", Srcs(F()));
            Assert.AreEqual("live,recorded,device", Srcs(F(kind: SpeechKind.Answer)));
            var silent = new GuideVoiceSettings { no_rec = "silent" };
            Assert.AreEqual("recorded,live,silent", Srcs(F(voice: silent)));
            Assert.AreEqual("live,recorded,device", Srcs(F(kind: SpeechKind.Answer, voice: silent)), "an answer never ends Silent");
        }

        [Test]
        public void Live_DerivesFromTheSet_Azure_Eleven_Edge_Gemini()
        {
            VoiceSource L(string set, string lang = "en") => Live(F(lang, voice: new GuideVoiceSettings { set = set }));
            Assert.AreEqual(("azure", "en-GB-SoniaNeural", "pt-PT-RaquelNeural"), (L("azure-sonia-raquel").Provider, L("azure-sonia-raquel").Voice, L("azure-sonia-raquel", "pt").Voice));
            Assert.AreEqual(("eleven", "idPT", "eleven_flash_v2_5"), (L("eleven-a-b").Provider, L("eleven-a-b", "pt").Voice, L("eleven-a-b").Model));
            Assert.AreEqual(("azure", "en-GB-SoniaNeural"), (L("edge-sonia-raquel").Provider, L("edge-sonia-raquel").Voice), "an Edge set: Azure with the same names");
            Assert.AreEqual(("azure", "pt-PT-DuarteNeural"), (L("gemini-kore-kore", "pt").Provider, L("gemini-kore-kore", "pt").Voice), "a Gemini set: Azure's default");
        }

        [Test]
        public void Live_AChosenProviderWins_InItsOwnIds_TheDeviceNeverSpeaksLive()
        {
            var own = Live(F("pt", voice: new GuideVoiceSettings { set = "azure-sonia-raquel", live = new LiveVoiceSettings { provider = "eleven", ids = LabGuideFixture.T("x", "luisPT"), model = "eleven_multilingual_v2" } }));
            Assert.AreEqual(("eleven", "luisPT", "eleven_multilingual_v2"), (own.Provider, own.Voice, own.Model));
            var az = Live(F("pt", voice: new GuideVoiceSettings { set = "azure-sonia-raquel", live = new LiveVoiceSettings { provider = "azure", ids = LabGuideFixture.T("x", "luisPT") } }));
            Assert.AreEqual("pt-PT-RaquelNeural", az.Voice, "chosen as the set's own provider: the set's voices");
            var dv = Live(F(voice: new GuideVoiceSettings { live = new LiveVoiceSettings { provider = "device" } }));
            Assert.IsFalse(dv.Ok);
            StringAssert.Contains("device", dv.Why);
        }

        [Test]
        public void Keys_NoKeyOrABuildWithoutLive_DoesNotSpeak_AndSaysWhy()
        {
            var env = LabGuideFixture.Env();
            env.LiveKeys.Clear();
            var nk = Live(F(env: env));
            Assert.AreEqual((false, "no Azure key on this device"), (nk.Ok, nk.Why));
            var rel = LabGuideFixture.Env();
            rel.LiveAllowed = false;
            Assert.AreEqual((false, "no live voice in this build"), (Live(F(env: rel)).Ok, Live(F(env: rel)).Why));
            Assert.IsTrue(Live(F()).Ok);
        }

        [Test]
        public void Device_TheAuthorsPickWhenThePhoneHasIt_ElseTheBestForTheAccent()
        {
            Assert.AreEqual("Plain EN", Dev(F(voice: new GuideVoiceSettings { device = LabGuideFixture.T("Plain EN", "") })).Voice);
            Assert.AreEqual("Natural EN", Dev(F(voice: new GuideVoiceSettings { device = LabGuideFixture.T("Not here", "") })).Voice);
            Assert.AreEqual("Natural PT", Dev(F("pt")).Voice);
        }

        [Test]
        public void Visitor_AnOfferedSetReplaces_ThePhonesVoiceSpeaksEverything_NotOfferedKeepsTheAuthors()
        {
            var vs = F(visitor: new VisitorVoice { Voice = "azure-sonia-raquel" });
            Assert.AreEqual(("azure-sonia-raquel", "azure-sonia-raquel", "en-GB-SoniaNeural"), (vs.Set, vs.Order[0].Set, Live(vs).Voice));
            var ph = F(kind: SpeechKind.Answer, visitor: new VisitorVoice { Voice = "device" });
            Assert.AreEqual(("device", "The phone's voice"), (Srcs(ph), ph.Label), "the phone's voice speaks the answers too");
            Assert.AreEqual("azure-ryan-duarte", F(visitor: new VisitorVoice { Voice = "eleven-a-b" }).Set, "a set not offered (58 lines)");
            Assert.AreEqual("azure-ryan-duarte", F(visitor: new VisitorVoice { Voice = "device", VoiceOffered = false }).Set, "the voice not offered in Settings");
            Assert.AreEqual("device", Srcs(F(kind: SpeechKind.Answer, voice: new GuideVoiceSettings { set = "device" })));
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
            var n = new[] { 0.75f, 1f, 1.25f, 1.5f };
            Assert.AreEqual((0.75f, 1.25f, 1f), (AudioSpeedRule.Next(n, 1.5f), AudioSpeedRule.Next(n, 1f), AudioSpeedRule.Next(n, 0.85f)), "the chip: Unity's AudioSpeedRule.Next, reused");
        }

        [Test]
        public void Label_TheSetsName_ASetNotHere_APublishedSetStandsIn_AndSaysSo()
        {
            Assert.AreEqual("Sonia · Raquel (Azure)", F(voice: new GuideVoiceSettings { set = "azure-sonia-raquel" }).Label);
            var env = LabGuideFixture.Env();
            env.Sets = LabGuideFixture.Sets().Skip(2).ToList();
            var si = F(voice: new GuideVoiceSettings { set = "azure-libby-fernanda" }, env: env);
            Assert.AreEqual("eleven-a-b", si.Set, "the most lines, a private set last");
            Assert.AreEqual("Libby · Fernanda (Azure) is not on this device: Bella · Luis (ElevenLabs) stands in", si.StandIn);
        }

        [Test]
        public void AMissingClip_HandsTheLineOn_ToTheNextSourceThatCanSpeak()
        {
            var env = LabGuideFixture.Env();
            env.LiveKeys.Clear();
            var plan = F(env: env);
            var whys = new List<string>();
            var next = GuideVoiceResolver.NextAfter(plan, VoiceSourceKind.Recorded, whys);
            Assert.AreEqual(VoiceSourceKind.Device, next.Kind, "the clip is missing, no live key: the device voice");
            CollectionAssert.AreEqual(new[] { "no Azure key on this device" }, whys);
            Assert.AreEqual(VoiceSourceKind.Recorded, GuideVoiceResolver.NextAfter(plan, null, null).Kind);
        }
    }
}
