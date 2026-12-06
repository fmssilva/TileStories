using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // test10i [expert], [band], [look], [mode], [order], [forget] and the kernel of test11n [indep] (the Lab's core/profile.js
    // profileDefaults, profileOptions, profileResolve), plus the text steps (core/theme.js themeStepped)
    [Category("Services")]
    public class ServicesProfileRuleTests
    {
        private static ResolvedProfile R(VisitorProfile p, ProfileContext c = null, string motion = "follow", string playfulRoundness = "round") =>
            ProfileRule.Resolve(p, c ?? LabScopeFixture.Context(), LabScopeFixture.Knobs(motion, playfulRoundness));

        [Test]
        public void Expert_TakesTheVisitorsDepth_NeverLocked()
        {
            var lengths = new[] { "quick", "normal", "deep" }.Select(t => R(LabScopeFixture.Profile("expert", t)).Options.Length);
            Assert.AreEqual("quick,normal,deep", string.Join(",", lengths), "call 36 c");
            Assert.AreEqual("quick", R(LabScopeFixture.Profile("fun", "quick")).Options.Length);
            Assert.AreEqual("deep", R(LabScopeFixture.Profile("fun", "deep")).Options.Length);
        }

        [Test]
        public void Expert_NoPick_TheDepthsOwnDefault_ForEveryAudience()
        {
            foreach (var a in new[] { "expert", "fun" })
                Assert.AreEqual("normal", R(LabScopeFixture.Profile(a, "")).Options.Length);
        }

        [Test]
        public void Band_FromTheAudience_AnUnknownAudienceIsTheDefault()
        {
            Assert.AreEqual("7-11", R(LabScopeFixture.Profile("fun")).Options.AgeBand);
            Assert.AreEqual("12+", R(LabScopeFixture.Profile("expert")).Options.AgeBand);
            foreach (var old in new[] { "nobody", "family", "explorer" })
            {
                Assert.AreEqual("expert", R(LabScopeFixture.Profile(old)).Options.Audience);
                Assert.AreEqual("12+", R(LabScopeFixture.Profile(old)).Options.AgeBand);
            }
        }

        [Test]
        public void Look_EveryAudienceOpensOnTheWallsStyle_TheVisitorsOwnWins()
        {
            foreach (var a in new[] { "expert", "fun" })
            {
                Assert.AreEqual("premium", R(LabScopeFixture.Profile(a, style: "")).Options.Theme, "Fun is not Playful of its own");
                Assert.AreEqual("playful", R(LabScopeFixture.Profile(a, style: ""), LabScopeFixture.Context(wallStyle: "playful")).Options.Theme);
            }
            Assert.AreEqual("premium", R(LabScopeFixture.Profile("fun", style: "premium")).Options.Theme);
            Assert.AreEqual("playful", R(LabScopeFixture.Profile("expert", style: "playful")).Options.Theme);
        }

        [Test]
        public void Mode_VisitorThenWallThenTheme_PhoneAndFollowAreThePhones()
        {
            Assert.AreEqual("dark", R(LabScopeFixture.Profile(mode: "dark")).Options.Mode);
            Assert.AreEqual("dark", R(LabScopeFixture.Profile(mode: "phone"), LabScopeFixture.Context(wallMode: "light", phoneMode: "dark")).Options.Mode);
            Assert.AreEqual("dark", R(LabScopeFixture.Profile(mode: ""), LabScopeFixture.Context(wallMode: "dark")).Options.Mode);
            Assert.AreEqual("dark", R(LabScopeFixture.Profile(mode: ""), LabScopeFixture.Context(wallMode: "follow", phoneMode: "dark")).Options.Mode);
            Assert.AreEqual("light", R(LabScopeFixture.Profile(mode: "phone")).Options.Mode);
            Assert.AreEqual("light", ProfileRule.Mode(new[] { "light", "dark" }, "sepia", "", "", ""), "a mode the theme lacks: its first");
        }

        [Test]
        public void Order_TheKnobsAreTheCellOfStyleAndMode_WhateverTheAudience()
        {
            var e = R(LabScopeFixture.Profile("expert"));
            var f = R(LabScopeFixture.Profile("fun"));
            Assert.AreEqual("soft,heritage", e.Picks["roundness"] + "," + e.Picks["accent"]);
            Assert.AreEqual(string.Join(";", e.Picks.Select(p => p.Key + "=" + p.Value)), string.Join(";", f.Picks.Select(p => p.Key + "=" + p.Value)), "call 37 a: the audience changes no design");
            var py = R(LabScopeFixture.Profile("fun", style: "playful"));
            var pyx = R(LabScopeFixture.Profile("expert", style: "playful"));
            Assert.AreEqual("round,cobalt", py.Picks["roundness"] + "," + py.Picks["accent"]);
            Assert.AreEqual(string.Join(";", py.Picks.Select(p => p.Key + "=" + p.Value)), string.Join(";", pyx.Picks.Select(p => p.Key + "=" + p.Value)));
            Assert.AreEqual("sharp", R(LabScopeFixture.Profile(style: "playful"), playfulRoundness: "sharp").Picks["roundness"], "a Playful cell written Sharp shows Sharp (call 33 h)");
            Assert.AreEqual("playful", py.Picks["theme"]);
            Assert.AreEqual(ScopeDeclarations.KnobSlots.Length + 1, py.Picks.Count, "the 12 knobs and the Theme");
            Assert.AreEqual(12, ScopeDeclarations.KnobSlots.Length, "precondition: the 12 knob slots (style, glass and cards left with the style catalogue)");
        }

        [Test]
        public void Order_ReduceMotion_TheVisitorsThePhonesOrTheWalls()
        {
            Assert.IsTrue(R(LabScopeFixture.Profile(motion: "reduced")).Motion.Reduce);
            Assert.IsFalse(R(LabScopeFixture.Profile(motion: "phone")).Motion.Reduce);
            Assert.IsTrue(R(LabScopeFixture.Profile(motion: "phone"), LabScopeFixture.Context(phoneReduce: true)).Motion.Reduce);
            Assert.IsTrue(R(LabScopeFixture.Profile(motion: "phone"), null, "reduced").Motion.Reduce, "the wall's Reduced stills every visitor");
            var calm = R(LabScopeFixture.Profile(motion: "phone"), LabScopeFixture.Context(phoneReduce: true), "calm").Motion;
            Assert.IsTrue(calm.Reduce && calm.Calm && calm.Why == MotionReason.Phone, "test10r [tokens]: the phone asking under Calm");
        }

        [Test]
        public void TextStep_PhonePreviewsAsM_EveryStepPrecomputed()
        {
            Assert.AreEqual(1, R(LabScopeFixture.Profile(text: "phone")).Options.Step);
            Assert.AreEqual("m", R(LabScopeFixture.Profile(text: "phone")).Options.Text);
            Assert.AreEqual("0.9,1,1.2,1.36", string.Join(",", new[] { "s", "m", "l", "xl" }.Select(t => R(LabScopeFixture.Profile(text: t)).Options.Step.ToString(System.Globalization.CultureInfo.InvariantCulture))));
        }

        [Test]
        public void TextStep_SizesAfterTheStyle_RoundedToATenth_NeverUnderTheFloor()
        {
            Assert.AreEqual(21.8, TextStepRule.Size(16, TextStepRule.Step("xl")), 1e-9, "Premium body 16 px at XL");
            Assert.AreEqual(14.4, TextStepRule.Size(16, TextStepRule.Step("s")), 1e-9, "at S");
            Assert.AreEqual(23.1, TextStepRule.Size(17, TextStepRule.Step("xl")), 1e-9, "Playful body 17 px at XL");
            Assert.AreEqual(17, TextStepRule.Size(17, TextStepRule.Step("m")), 1e-9);
            Assert.AreEqual(13, TextStepRule.Size(14, TextStepRule.Step("s")), 1e-9, "12.6 rises to the 13 px floor");
            Assert.AreEqual(12, TextStepRule.Size(12, 1), 1e-9, "step 1 changes nothing");
            Assert.AreEqual(19.8, TextStepRule.Size(16.5, 1.2), 1e-9, "19.8 stays 19.8");
            Assert.AreEqual(30.6, TextStepRule.Size(22.5, TextStepRule.Step("xl")), 1e-9, "30.6, a title at XL");
        }

        [Test]
        public void Forget_EveryFieldBackToANewVisitors()
        {
            var c = LabScopeFixture.Context();
            var d = ProfileRule.Defaults(c, OpensIn.Phone, "en");
            Assert.AreEqual("premium|light|phone|expert|normal|phone|phone|False|0",
                string.Join("|", d.theme, d.mode, d.lang, d.audience, d.length, d.text, d.motion, d.asked, d.interests.Count));
            var follow = ProfileRule.Defaults(LabScopeFixture.Context(wallStyle: "playful", wallMode: "follow"), OpensIn.Fallback, "en");
            Assert.AreEqual("playful|phone|en", follow.theme + "|" + follow.mode + "|" + follow.lang, "a follow mode is the phone's; Opens in the fallback");
        }

        [Test]
        public void Independent_ANewVisitorOpensOnPremiumNormal_AndTheAudienceChangesNeitherStyleNorDepth()
        {
            var c = LabScopeFixture.Context();
            var p = ProfileRule.Defaults(c, OpensIn.Phone, "en");
            var before = ProfileRule.Options(p, c);
            Assert.AreEqual("premium normal", before.Theme + " " + before.Length);
            var fun = p.Copy();
            fun.audience = "fun";
            var after = ProfileRule.Options(fun, c);
            Assert.AreEqual("fun", after.Audience);
            Assert.AreEqual(before.Theme + " " + before.Length + " " + before.Mode, after.Theme + " " + after.Length + " " + after.Mode);
        }

        [Test]
        public void Options_GiveTheScopesCellOptions()
        {
            var o = ProfileRule.Options(LabScopeFixture.Profile("fun", "deep", "playful", "dark"), LabScopeFixture.Context()).ToScope("pt");
            Assert.AreEqual("playful|dark|pt|fun|deep", string.Join("|", o.Theme, o.Mode, o.Lang, o.Audience, o.Length));
        }
    }
}
