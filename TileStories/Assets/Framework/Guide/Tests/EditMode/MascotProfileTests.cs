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
        }

        [Test]
        public void Current_WithOneMascotInTheStock_TheDefault()
        {
            Assert.AreSame(MascotProfile.Default, MascotProfile.Current, "with one mascot in the stock, it is the one on the phone");
        }
    }
}
