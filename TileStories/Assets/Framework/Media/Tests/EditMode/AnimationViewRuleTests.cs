using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Data;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // AnimationViewRule (MD-116, 139, 140, 153, 559): Animate plays the first in the author's order, swaps the kind row, scrolls the panel to
    // the list and shows Animate Selected, each as the kit says; the record's loops win, else the look's, else it repeats; a one-shot that
    // ended shows Again.
    [Category("Media")]
    public class AnimationViewRuleTests
    {
        private static List<MediaRecord> Three() => new List<MediaRecord>
        {
            new MediaRecord { id = "rp-anim-1", kind = MediaRecordKinds.Animation },
            new MediaRecord { id = "rp-anim-2", kind = MediaRecordKinds.Animation },
            new MediaRecord { id = "rp-anim-3", kind = MediaRecordKinds.Animation },
        };

        [Test]
        public void Animate_PlaysTheFirst_SwapsTheKindRow_ScrollsToTheList_AndIsSelected()
        {
            var o = AnimationViewRule.OnAnimate(Three(), true, true);
            Assert.AreEqual(("rp-anim-1", true, true, true), (o.Playing, o.KindRowAnimation, o.ScrollToList, o.AnimateSelected));
        }

        [Test]
        public void TheKitsTwoSwitches_EachChangeOnlyItsOwnPart()
        {
            var still = AnimationViewRule.OnAnimate(Three(), false, true);
            Assert.AreEqual(("", true, true), (still.Playing, still.KindRowAnimation, still.ScrollToList), "plays_first off: nothing plays yet");
            var stay = AnimationViewRule.OnAnimate(Three(), true, false);
            Assert.AreEqual(("rp-anim-1", false), (stay.Playing, stay.ScrollToList), "scroll_to_list off: the panel stays");
            var none = AnimationViewRule.OnAnimate(new List<MediaRecord>(), true, true);
            Assert.AreEqual(("", false, false, false), (none.Playing, none.KindRowAnimation, none.ScrollToList, none.AnimateSelected), "no animations");
            Assert.AreEqual("", AnimationViewRule.OnAnimate(null, true, true).Playing);
        }

        [Test]
        public void Loops_TheRecordWins_ElseTheLook_ElseRepeats_AndAOneShotEndsOnAgain()
        {
            Assert.IsTrue(AnimationViewRule.Loops("", null), "the brief's example: nothing said = repeats");
            Assert.IsFalse(AnimationViewRule.Loops("off", true), "the brief's example: the record wins");
            Assert.IsTrue(AnimationViewRule.Loops("on", false));
            Assert.IsFalse(AnimationViewRule.Loops("", false), "the look's one-shot");
            Assert.IsTrue(AnimationViewRule.Loops(null, true));
            Assert.IsTrue(AnimationViewRule.ShowsAgain(false, true));
            Assert.IsFalse(AnimationViewRule.ShowsAgain(true, true), "a loop never ends");
            Assert.IsFalse(AnimationViewRule.ShowsAgain(false, false), "still playing");
        }
    }
}
