using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The pure kernels of test11s [tags] / [edit] and test13p (the Lab's core/scope.js scopeImp, depthLevelOf, depthTh, scopeTagsOff,
    // scopeShown, scopeShownSome, stepShown, scopeTagSet): what shows is a tag set, read by one reader, written by one write
    [Category("Services")]
    public class ServicesShownRuleTests
    {
        private static readonly IReadOnlyList<string> Audiences = new[] { "expert", "fun" };

        private static ScopeOptions At(string audience, string length) => new ScopeOptions(audience: audience, length: length);

        [Test]
        public void Importance_ItsOwn_ElseOne_AndTheDepthThatTellsIt()
        {
            Assert.AreEqual(1, ShownRule.Importance(null));
            Assert.AreEqual(1, ShownRule.Importance(new ShownTags()));
            Assert.AreEqual(7, ShownRule.Importance(new ShownTags { imp = 7 }));
            Assert.AreEqual(1, ShownRule.Importance(new ShownTags { imp = 11 }), "outside 1-10: none");
            Assert.AreEqual("quick,quick,normal,normal,deep,deep",
                string.Join(",", ShownRule.DepthLevelOf(1), ShownRule.DepthLevelOf(3), ShownRule.DepthLevelOf(4), ShownRule.DepthLevelOf(6), ShownRule.DepthLevelOf(7), ShownRule.DepthLevelOf(10)));
            Assert.AreEqual(10, ShownRule.Threshold("someday"), "an unknown Depth tells everything");
            Assert.AreEqual((6, "normal", "quick"), (ShownRule.Threshold(ProfileValues.FromLab("classic")), ProfileValues.FromLab("classic"), ProfileValues.FromLab("quick")),
                "K3 gap 6: Unity's Normal is \"normal\"; a Lab \"classic\" maps once");
            Assert.AreEqual("normal", new ProfilesDefinition().default_length, "the default Depth is one ShownRule knows");
        }

        [Test]
        public void Shown_NoTagsIsForEveryone()
        {
            foreach (var a in Audiences)
            foreach (var l in new[] { "quick", "normal", "deep" })
            {
                Assert.IsTrue(ShownRule.IsShown(null, At(a, l)));
                Assert.IsTrue(ShownRule.IsShown(new ShownTags { aud = new List<string>() }, At(a, l)), "an empty list (JsonUtility's absent list) is everyone");
            }
        }

        [Test]
        public void Shown_TheImportanceAgainstTheDepth()
        {
            var deepOnly = new ShownTags { imp = 7 };
            Assert.IsFalse(ShownRule.IsShown(deepOnly, At("expert", "normal")));
            Assert.AreEqual(ShownOff.Length, ShownRule.Off(deepOnly, At("expert", "quick")));
            Assert.IsTrue(ShownRule.IsShown(deepOnly, At("expert", "deep")));
            var normal = new ShownTags { imp = 4 };
            Assert.IsFalse(ShownRule.IsShown(normal, At("fun", "quick")));
            Assert.IsTrue(ShownRule.IsShown(normal, At("fun", "normal")));
            Assert.IsTrue(ShownRule.IsShown(normal, At("fun", "")), "no Depth given: not restricted by it");
        }

        [Test]
        public void Shown_TheAudiencesTagAndNever()
        {
            var expertOnly = new ShownTags { aud = new List<string> { "expert" } };
            Assert.IsTrue(ShownRule.IsShown(expertOnly, At("expert", "quick")));
            Assert.AreEqual(ShownOff.Audience, ShownRule.Off(expertOnly, At("fun", "quick")));
            var never = new ShownTags { len = ShownRule.Never, aud = new List<string> { "expert" } };
            Assert.AreEqual(ShownOff.Length | ShownOff.Audience, ShownRule.Off(never, At("fun", "deep")), "both reasons");
            Assert.IsFalse(ShownRule.ShownForSome(new ShownTags { len = ShownRule.Never }, LabScopeFixture.Dimensions()));
            Assert.IsTrue(ShownRule.ShownForSome(new ShownTags { imp = 9, aud = new List<string> { "fun" } }, LabScopeFixture.Dimensions()));
        }

        [Test]
        public void Step_ItsOwnImportanceElseItsItems_AndItsItemsAudienceAndNever()
        {
            var item = new ShownTags { imp = 7 };
            Assert.IsFalse(ShownRule.StepShown(new ShownTags(), item, At("expert", "normal")), "a step that reads takes its item's importance");
            Assert.IsTrue(ShownRule.StepShown(new ShownTags { imp = 2 }, item, At("expert", "quick")), "a step with its own number");
            Assert.IsFalse(ShownRule.StepShown(new ShownTags { imp = 2 }, new ShownTags { aud = new List<string> { "fun" } }, At("expert", "deep")), "its item's audience");
            Assert.IsFalse(ShownRule.StepShown(new ShownTags { imp = 2 }, new ShownTags { len = ShownRule.Never }, At("expert", "deep")), "its item's Never");
            Assert.IsTrue(ShownRule.StepShown(null, null, At("fun", "quick")));
        }

        [Test]
        public void Set_ImportanceNeverAndClear()
        {
            ShownTags t = null;
            Assert.IsTrue(ShownRule.Set(ref t, ShownTag.Importance, "4", Audiences));
            Assert.AreEqual(4, t.imp);
            ShownRule.Set(ref t, ShownTag.Never, ShownRule.Never, Audiences);
            Assert.AreEqual(ShownRule.Never, t.len);
            ShownRule.Set(ref t, ShownTag.Never, "", Audiences);
            ShownRule.Set(ref t, ShownTag.Importance, "", Audiences);
            Assert.IsNull(t, "tags left empty: no key, for everyone");
            ShownRule.Set(ref t, ShownTag.MoreImportance, "12", Audiences);
            Assert.IsNull(t, "outside 1-10 clears");
            ShownRule.Set(ref t, ShownTag.MoreImportance, "7.6", Audiences);
            Assert.AreEqual(8, t.more, "rounded");
        }

        [Test]
        public void Set_AnAudienceToggled_TheLastOneKept_EveryAudienceStoredAsNone()
        {
            ShownTags t = null;
            Assert.IsTrue(ShownRule.Set(ref t, ShownTag.Audience, "fun", Audiences));
            Assert.AreEqual("expert", string.Join(",", t.aud), "Fun let go: Expert only");
            Assert.IsFalse(ShownRule.Set(ref t, ShownTag.Audience, "expert", Audiences), "the last one left is kept");
            Assert.AreEqual("expert", string.Join(",", t.aud));
            ShownRule.Set(ref t, ShownTag.Audience, "fun", Audiences);
            Assert.IsNull(t, "every audience again: no key");
        }
    }
}
