// The mascot's contract (DC-198): the fixed pose list, only idle required, each fallback, the poses played once, what is missing.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    // MascotContract: 15 poses in the dc3 DC6 §8 order; idle the only required one; every fallback chain ends on a pose the mascot has
    // or on idle (its still stands in), or skips a gesture; point falls back to look, then idle; Missing lists the rest with their words.
    [Category("Guide")]
    public class MascotContractTests
    {
        private static readonly string[] Order =
            { "idle", "talk", "look", "point", "walk", "hop", "sit_edge", "sit_on", "listen", "think", "wave", "celebrate", "shrug", "whisper", "knock" };

        [Test]
        public void ThePoses_InTheContractsOrder_OnlyIdleRequired_NamesUnique()
        {
            CollectionAssert.AreEqual(Order, MascotContract.Poses.Select(p => p.Name));
            CollectionAssert.AreEqual(new[] { "idle" }, MascotContract.Poses.Where(p => p.Required).Select(p => p.Name), "only idle is required");
            CollectionAssert.AreEquivalent(new[] { "talk", "look", "point", "walk" },
                MascotContract.Poses.Where(p => p.Need == PoseNeed.Recommended).Select(p => p.Name), "the recommended ones (9.7 warns)");
            foreach (var p in MascotContract.Poses)
            {
                Assert.IsNotEmpty(p.Label, p.Name + ": a name for people");
                Assert.IsNotEmpty(p.Usage, p.Name + ": who uses it");
                Assert.IsNotEmpty(p.FallbackWords, p.Name + ": what the visitor sees instead");
                Assert.IsTrue(p.Fallback == "" || MascotContract.Find(p.Fallback) != null, p.Name + ": its fallback is a pose");
            }
            Assert.IsTrue(MascotContract.Find("look").Bones, "look turns the head and body bones");
            CollectionAssert.Contains(MascotContract.Find("sit_edge").Aliases.ToList(), "sit", "the Lab's models call it sit");
        }

        [Test]
        public void Once_AndStills_AsTheLabPlaysThem()
        {
            CollectionAssert.AreEquivalent(new[] { "point", "celebrate", "shrug", "knock" }, MascotContract.Poses.Where(p => p.Once).Select(p => p.Name),
                "played once, holding the last frame (AZ3D_ONCE)");
            var still = MascotContract.Poses.ToDictionary(p => p.Name, p => p.StillT);
            Assert.AreEqual(0.7f, still["celebrate"]);
            Assert.AreEqual(0.5f, still["shrug"]);
            Assert.AreEqual(0.25f, still["whisper"]);
            Assert.AreEqual(0.42f, still["knock"]);
            Assert.AreEqual(1f, still["point"], "point's still is its end (the arm out)");
            Assert.AreEqual(0f, still["idle"], "else its first frame");
        }

        [Test]
        public void Resolve_ThePoseItself_ElseDownItsFallbacks_IdleAtTheEnd_AGestureSkipped()
        {
            var full = new HashSet<string>(Order);
            foreach (string p in Order) Assert.AreEqual(p, MascotContract.Resolve(full, p), p + ": a full mascot plays it");

            var onlyIdle = new HashSet<string> { "idle" };
            Assert.AreEqual("idle", MascotContract.Resolve(onlyIdle, "point"), "point -> look -> idle");
            Assert.AreEqual("look", MascotContract.Resolve(new HashSet<string> { "idle", "look" }, "point"), "point -> look");
            Assert.AreEqual("idle", MascotContract.Resolve(onlyIdle, "sit_on"), "sit_on stands (idle) at the screen edge");
            Assert.AreEqual("", MascotContract.Resolve(onlyIdle, "wave"), "a gesture is skipped");
            Assert.AreEqual("idle", MascotContract.Resolve(new HashSet<string>(), "talk"), "no idle either: idle, its still stands in");
            Assert.AreEqual("", MascotContract.Resolve(full, "dance"), "not a pose: nothing");

            // - every chain, for every subset with idle, ends on a pose the mascot has, or on idle, or skips
            foreach (string p in Order)
            {
                string r = MascotContract.Resolve(onlyIdle, p);
                Assert.IsTrue(r == "" || onlyIdle.Contains(r), p + " -> " + r);
            }
        }

        [Test]
        public void Missing_TheRestInOrder_WithTheirWords_Accepts_OnlyWithIdle()
        {
            var onlyIdle = new HashSet<string> { "idle" };
            CollectionAssert.AreEqual(Order.Skip(1), MascotContract.Missing(onlyIdle).Select(p => p.Name));
            CollectionAssert.IsEmpty(MascotContract.Missing(new HashSet<string>(Order)));
            CollectionAssert.DoesNotContain(MascotContract.Missing(new HashSet<string>()).Select(p => p.Name).ToList(), "idle", "idle is never a warning: its still");
            Assert.AreEqual("The explorer has no Point pose: it will look instead", MascotContract.Warning(MascotContract.Find("point"), "The explorer"));
            Assert.AreEqual("The mascot has no Sit on a picture pose: it stands at the screen edge", MascotContract.Warning(MascotContract.Find("sit_on")));
            Assert.IsTrue(MascotContract.Accepts(onlyIdle));
            Assert.IsFalse(MascotContract.Accepts(new HashSet<string> { "talk" }));
        }
    }
}
