// New look (MD-357, MD-362): the new look starts from the animation's look, or a quiet one; a free id, the next name
using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Media")]
    public class NewLookRuleTests
    {
        [Test]
        public void FromTheLookItHad_ACopyWithAFreeIdAndTheNextName()
        {
            var own = new List<EffectDefinition> { new EffectDefinition { id = "wl_abc123", name = "Mine", kind = WallLifeLookRule.Kind } };
            var hex = new Queue<string>(new[] { "abc123ff", "def456ff" });
            var look = NewLookRule.Make(own, "wl_curtain", () => hex.Dequeue());
            Assert.AreEqual(("wall life", "light", "view"), (look.kind, look.cost, look.cue), "the seed's Curtain in the wind, copied");
            Assert.AreEqual(LookForms.Still, look.calm.kind);
            Assert.IsNotEmpty(look.knobs, "its knobs too");
            Assert.AreEqual("Look 2", look.name);
            Assert.AreEqual("wl_def456", look.id, "a free id: the wall's own wl_abc123 is taken");
            Assert.AreNotEqual("wl_curtain", look.id, "a new look, never the seed's own");
        }

        [Test]
        public void WithNoLook_AQuietWallLifeLook_StillUnderCalmAndReduceMotion()
        {
            var look = NewLookRule.Make(null, "", () => "0a0b0c0d");
            Assert.AreEqual(("wl_0a0b0c", "Look 1", WallLifeLookRule.Kind), (look.id, look.name, look.kind));
            Assert.AreEqual((LookForms.Still, LookForms.Still), (look.calm.kind, look.reduced.kind), "M2 decision 11: a loop stills");
        }
    }
}
