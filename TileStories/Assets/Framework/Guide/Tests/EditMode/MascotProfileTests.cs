// The mascot's one reader: which mascot an audience meets, the visitor's pick, its face class on an element.
using System.Linq;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Guide;

namespace TileStories.Editor.Tests
{
    // DC-62, DC-73: MascotProfile answers who the mascot is (id, Editor name, face class, model); the visitor's pick wins only when the
    // wall lets visitors change it and the pick is in the stock; Dress puts one mascot's face on an element and takes any other off.
    [Category("Guide")]
    public class MascotProfileTests
    {
        [Test]
        public void TheStock_EachMascotWhole_IdsUnique_FaceClassFromItsId()
        {
            Assert.IsNotEmpty(MascotProfile.Stock, "the framework ships at least one mascot");
            Assert.AreEqual(MascotProfile.Stock.Count, MascotProfile.Stock.Select(m => m.Id).Distinct().Count(), "ids unique");
            foreach (var m in MascotProfile.Stock)
            {
                Assert.IsNotEmpty(m.Id);
                Assert.IsNotEmpty(m.EditorName, m.Id + ": its name in the Editor");
                Assert.IsNotEmpty(m.Model, m.Id + ": its 3D model");
                Assert.AreEqual(MascotProfile.FacePrefix + m.Id, m.FaceClass, m.Id + ": its face class");
            }
            Assert.AreSame(MascotProfile.Stock[0], MascotProfile.Default);
        }

        [Test]
        public void Pick_TheVisitorsPick_OnlyWhenAllowedAndInTheStock()
        {
            var first = new Mascot("first", "First", "first.glb");
            var second = new Mascot("second", "Second", "second.glb");
            var stock = new[] { first, second };
            Assert.AreSame(second, MascotProfile.Pick(stock, "second", true), "the visitor's pick, when allowed");
            Assert.AreSame(first, MascotProfile.Pick(stock, "second", false), "the wall forbids it: the audience's");
            Assert.AreSame(first, MascotProfile.Pick(stock, "no-such-mascot", true), "a pick out of the stock: the audience's");
            Assert.AreSame(first, MascotProfile.Pick(stock, "", true), "no pick: the audience's");
            Assert.AreSame(MascotProfile.Default, MascotProfile.For("fun", "no-such-mascot"), "For reads the framework's stock");
            Assert.IsNull(MascotProfile.Find("no-such-mascot"));
        }

        [Test]
        public void Dress_OneFaceClassOn_AnyOtherOff()
        {
            var face = new VisualElement();
            var m = MascotProfile.Default;
            MascotProfile.Dress(face, m);
            Assert.IsTrue(face.ClassListContains(MascotProfile.FaceBlock), "the face block");
            Assert.IsTrue(face.ClassListContains(m.FaceClass), "the mascot's face");
            foreach (var other in MascotProfile.Stock.Where(o => o != m))
                Assert.IsFalse(face.ClassListContains(other.FaceClass), other.Id + ": off");
            MascotProfile.Dress(face, m);
            Assert.AreEqual(1, face.GetClasses().Count(c => c == m.FaceClass), "dressing twice keeps one class");
            MascotProfile.Dress(face, MascotContract.Point, m);
            MascotProfile.Dress(face, m);
            Assert.IsFalse(face.GetClasses().Any(c => c.StartsWith(m.FaceClass + "--")), "the face alone takes any pose's still off");
        }

        // DC-198, DC-107: a pose's still is a class of Mascots.uss (ts-mascot--<id>--<pose>) put after the face; a missing pose shows its
        // fallback's still; dressing again takes the last pose's class off; every stock still has its class in the catalogue USS
        [Test]
        public void DressAPose_ItsStillOrItsFallbacks_OneStillClassAtATime()
        {
            var m = MascotProfile.Default;
            var figure = new VisualElement();
            var point = MascotProfile.Dress(figure, MascotContract.Point, m);
            Assert.AreEqual("point", point.Pose);
            Assert.IsTrue(figure.ClassListContains(MascotProfile.StillClass(m, "point")));
            Assert.IsTrue(figure.ClassListContains(m.FaceClass), "the face under it");

            var walk = MascotProfile.Dress(figure, MascotContract.Walk, m);
            Assert.AreEqual("idle", walk.Pose, "no walk still: idle's");
            Assert.IsTrue(walk.Fallback);
            Assert.IsFalse(figure.ClassListContains(MascotProfile.StillClass(m, "point")), "the last pose's still is off");
            Assert.IsTrue(figure.ClassListContains(MascotProfile.StillClass(m, "idle")));

            var entry = new TileStories.Data.MascotPoses { id = m.Id, poses = { new TileStories.Data.MascotPoseSource { pose = "point", picture = "none" } } };
            Assert.AreEqual("look", MascotProfile.Dress(figure, MascotContract.Point, m, entry).Pose, "the data says no point picture: look's");
            Assert.AreEqual("look", MascotProfile.Pose(MascotContract.Point, entry).Pose, "Pose reads the current mascot the same way");

            string uss = System.IO.File.ReadAllText(TileStories.Services.FrameworkPaths.GuideRoot + "/Runtime/Mascot/Screen/Mascots.uss");
            foreach (var mascot in MascotProfile.Stock)
            {
                CollectionAssert.Contains(mascot.Stills.ToList(), "idle", mascot.Id + ": an idle still (it stands in for every pose)");
                foreach (string still in mascot.Stills)
                    StringAssert.Contains("." + MascotProfile.StillClass(mascot, still) + " ", uss, mascot.Id + ": its " + still + " still in Mascots.uss");
            }
        }

        [Test]
        public void Current_WithOneMascotInTheStock_TheDefault()
        {
            Assert.AreSame(MascotProfile.Default, MascotProfile.Current, "with one mascot in the stock, it is the one on the phone");
        }
    }
}
