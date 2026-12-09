using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.AppShell;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Guide button's question (U-DC10; DC-48): its record in the one slot, the 7.4 pace through the host (the first minutes, not
    // while something else shows, three "Not now" stop it) and the rule's gates: never while the guide speaks, never with the panel
    // open or folded, never twice in a section of a visit; the lead-in's words warm in English and Portuguese.
    [Category("AppShell")]
    public class CardAskOfferTests
    {
        private double _now;

        private AppUnpromptedHost Host() => new AppUnpromptedHost(AppUnprompted.Build(), () => _now, () => "v1");

        [SetUp]
        public void SetUp() => _now = 0;

        [Test]
        public void TheRecord_IsAnAskOffer_OnTheOfferPace_HeldWhileDrawn_AndComposedByTheApp()
        {
            var d = AppUnprompted.Build().Of(GuideAskOfferRule.Id);
            Assert.IsNotNull(d, "composed by AppUnprompted.Build through GuideRegistrations");
            Assert.AreEqual((UnpromptedClass.Offer, UnpromptedPace.Offer, (OfferKind?)OfferKind.Ask, true, false), (d.Class, d.Pace, d.Kind, d.HoldsWhileDrawn, d.Once),
                "an Ask offer on the offer pace, holding the slot while drawn, not once a visit (the section rule is its own)");
            Assert.AreEqual("card.ask", GuideAskOfferRule.Id);
        }

        [Test]
        public void ThePace_HoldsItBackInTheFirstMinutes_ThenLetsItShow_OneAtATime()
        {
            var host = Host();
            _now = 60;
            Assert.IsFalse(host.May(GuideAskOfferRule.Id), "DC-48: the first three minutes of a visit");
            _now = 200;
            Assert.IsTrue(host.May(GuideAskOfferRule.Id), "after them");
            host.Show(GuideAskOfferRule.Id);
            host.Drawing(GuideAskOfferRule.Id, () => true);
            Assert.AreEqual("one at a time: card.ask shows", host.Why("time.offer").Why, "another offer waits while it is drawn");
        }

        [Test]
        public void ThreeNotNows_StopIt_ForTheVisit()
        {
            var host = Host();
            _now = 200;
            for (int i = 0; i < 3; i++)
            {
                _now += 600;
                Assert.IsTrue(host.May(GuideAskOfferRule.Id), "ask " + (i + 1));
                host.Show(GuideAskOfferRule.Id);
                host.Answer(GuideAskOfferRule.Id, UnpromptedOutcome.NotNow);
            }
            _now += 600;
            var why = host.Why(GuideAskOfferRule.Id);
            Assert.IsFalse(why.Ok, "three asks or three Not nows end the offers for the visit: " + why.Why);
        }

        [Test]
        public void TheGuideSpeaking_ThePanelOpen_OrItsMini_NeverGetTheOffer()
        {
            var once = new HashSet<string>();
            Assert.AreEqual("", GuideAskOfferRule.Why(true, false, false, false, "story", once), "the baseline: it may show");
            Assert.AreEqual("the guide speaks", GuideAskOfferRule.Why(true, true, false, false, "story", once));
            Assert.AreEqual("the guide's panel is open", GuideAskOfferRule.Why(true, false, true, false, "story", once));
            Assert.AreEqual("the guide's panel is open", GuideAskOfferRule.Why(true, false, false, true, "story", once), "folded into the Mini is open too");
            Assert.AreEqual("no card up", GuideAskOfferRule.Why(false, false, false, false, "story", once));
            Assert.AreEqual("no section in view", GuideAskOfferRule.Why(true, false, false, false, "", once));
        }

        [Test]
        public void ASectionOffered_IsNeverOfferedTwiceInTheVisit_AnotherSectionIs()
        {
            var once = new HashSet<string> { "story" };
            Assert.AreEqual("once a section", GuideAskOfferRule.Why(true, false, false, false, "story", once));
            Assert.AreEqual("", GuideAskOfferRule.Why(true, false, false, false, "media", once));
        }

        [Test]
        public void TheSlotsMemory_ForgetsTheSectionsWithTheVisit()
        {
            var host = Host();
            host.State.Done.Add(GuideAskOfferRule.Memory("story"));
            Assert.AreEqual("once a section", GuideAskOfferRule.Why(true, false, false, false, "story", host.State.Done, GuideAskOfferRule.Memory("story")));
            host.NewVisitor();
            host.Why(GuideAskOfferRule.Id);
            Assert.AreEqual("", GuideAskOfferRule.Why(true, false, false, false, "story", host.State.Done, GuideAskOfferRule.Memory("story")), "a new visitor starts again");
        }

        [Test]
        public void TheLeadIn_IsOneOfTwoWarmLines_TheSameForASection_WarmInBothLanguages()
        {
            Assert.AreEqual(GuideAskOfferRule.LeadKey("story"), GuideAskOfferRule.LeadKey("story"), "the same section, the same line");
            Assert.AreEqual(2, new[] { "a", "b", "story", "media", "about" }.Select(GuideAskOfferRule.LeadKey).Distinct().Count(), "both lines are used");
            foreach (string lang in new[] { "en", "pt" })
            {
                var strings = new CardStrings(WordKeyChecks.Framework, lang, "expert");
                foreach (string key in new[] { GuideAskOfferRule.LeadKey1, GuideAskOfferRule.LeadKey2, GuideAskOfferRule.NotNowKey })
                    Assert.AreNotEqual(key, strings.Get(key), lang + ": " + key + " has words");
                foreach (string key in new[] { GuideAskOfferRule.LeadKey1, GuideAskOfferRule.LeadKey2 })
                {
                    string line = strings.Get(key);
                    Assert.IsTrue(line.EndsWith("."), lang + ": a sentence, not a label: " + line);
                    StringAssert.DoesNotContain("{", line, lang + ": no placeholder left");
                }
            }
        }
    }
}
