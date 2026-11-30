using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test12s [ai], [label] and [heroes]' labels (the Lab's core/media.js mediaAi, mediaAnimates, mediaLabel)
    public class ServicesMediaLabelTests
    {
        private static MediaRecord Generated(string kind, bool moves = false, bool frame0 = false)
        {
            var r = LabMediaFixture.Rec("x", kind);
            r.make.how = "generate";
            r.moves = moves;
            r.fits.frame0 = frame0;
            return r;
        }

        [Test]
        public void Ai_DerivedFromMake_GenerateIsUsedWithItsToolAndModel_OthersNot()
        {
            var g = LabMediaFixture.Rec("g", "video");
            g.make = new MediaMake { how = "generate", tool = "Gemini API", model = "gemini-omni-1.2-flash", prompt = "p", when = "2026-11" };
            var ai = MediaLabelRule.Ai(g);
            Assert.IsTrue(ai.Used);
            Assert.AreEqual("Gemini API · gemini-omni-1.2-flash", ai.Tool);
            Assert.AreEqual("p", ai.Prompt);
            Assert.AreEqual("2026-11", ai.When);
            var voice = MediaLabelRule.Ai(LabMediaFixture.Get(LabMediaFixture.Records(), "voice_azure_sonia_raquel"));
            Assert.AreEqual("Azure Speech, the set's two neural voices", voice.Tool, "a tool with no model is the tool alone");
            var blender = LabMediaFixture.Rec("b", "video");
            blender.make = new MediaMake { how = "blender", tool = "Blender" };
            Assert.IsFalse(MediaLabelRule.Ai(blender).Used);
            Assert.AreEqual("", MediaLabelRule.Ai(blender).Tool, "no AI, no tool");
            Assert.IsFalse(MediaLabelRule.Ai(LabMediaFixture.Rec("u", "picture")).Used, "an upload");
            Assert.IsFalse(MediaLabelRule.Ai(null).Used);
        }

        [Test]
        public void Label_AnimatedReconstructionMadeWithAiOrNone_TheFixedRule()
        {
            var lost = Generated("picture");
            lost.evidence = new MediaEvidence { kind = MediaVocabulary.EvidenceReconstruction, how = LabMediaFixture.T("x", "x") };
            var hand = LabMediaFixture.Rec("hand", "video");
            hand.make.how = "blender";
            hand.moves = true;
            hand.fits.frame0 = true;
            var recon = LabMediaFixture.Rec("r", "picture");
            recon.evidence.kind = MediaVocabulary.EvidenceReconstruction;
            var labels = new[]
            {
                MediaLabelRule.Of(Generated("video", true, true)), MediaLabelRule.Of(lost), MediaLabelRule.Of(Generated("video", true, false)),
                MediaLabelRule.Of(Generated("picture", false, true)), MediaLabelRule.Of(hand), MediaLabelRule.Of(recon), MediaLabelRule.Of(null),
            };
            Assert.AreEqual("animated-ai,reconstruction-ai,ai,ai,none,reconstruction,none", string.Join(",", labels.Select(MediaLabelRule.Id)),
                "Animated with AI only when it moves AND its frame 0 is the wall; a still picture with frame 0 is Made with AI");
        }

        [Test]
        public void Label_TheLabsRecordsKeepTheirLabels_AndTheHeroes()
        {
            var records = LabMediaFixture.Records();
            string labelled = string.Join(",", records.Where(r => MediaLabelRule.Of(r) != MediaLabel.None).Select(r => r.id + ":" + MediaLabelRule.Id(MediaLabelRule.Of(r))));
            Assert.AreEqual("paco_before_1755:reconstruction,scene_quake1755:reconstruction,azulejo_arch:reconstruction,azulejo_arch_still:reconstruction,"
                + "voice_azure_sonia_raquel:ai,sfx_quake_rumble:ai,h2_fall_video:reconstruction,h2_fall_glb:reconstruction,h2_fall_still:reconstruction,"
                + "h4_quay_living:animated-ai,s11_s2_panel:reconstruction-ai,h2c_cracks:reconstruction", labelled);
            Assert.AreEqual(MediaLabel.None, MediaLabelRule.Of(LabMediaFixture.Get(records, "h3_palace_layers")), "H3: the depths only, no pixel made by AI");
            Assert.AreEqual(MediaLabel.None, MediaLabelRule.Of(LabMediaFixture.Get(records, "h7_act4_today")), "a photo of today: no label");
        }
    }
}
