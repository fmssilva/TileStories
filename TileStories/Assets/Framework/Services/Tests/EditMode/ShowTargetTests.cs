using System.Globalization;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // ShowTarget (DC-211): the path grammar of anything showable — parse/format round-trip, the old refs of a guide step as full
    // paths, "@x,y,w,h" in invariant numbers, ids kept as keys.
    [Category("Services")]
    public class ShowTargetTests
    {
        [Test]
        public void APath_ParsesIntoItsSegments_AndFormatsBackTheSame()
        {
            const string path = "poi:paco/s:media/b:b_gal/m:2/d:torreao";
            var segments = ShowTarget.Parse(path);
            Assert.AreEqual(5, segments.Count);
            Assert.AreEqual("poi", segments[0].Prefix);
            Assert.AreEqual("paco", segments[0].Id);
            Assert.AreEqual("d", segments[4].Prefix);
            Assert.AreEqual("torreao", segments[4].Id);
            Assert.AreEqual(path, ShowTarget.Format(segments));
        }

        [Test]
        public void IdsAreKeys_NeverNames_AKeyWithSpacesOrCaseStaysAsWritten()
        {
            var segments = ShowTarget.Parse("poi:paco/b:block_12");
            Assert.AreEqual("block_12", segments[1].Id, "the block's key, never its heading");
            Assert.AreEqual("poi:paco/b:block_12", ShowTarget.Child(ShowTarget.Child("", ShowTarget.Place, "paco"), ShowTarget.Block, "block_12"));
        }

        [TestCase("")]
        [TestCase("paco")]
        [TestCase("poi:")]
        [TestCase(":x")]
        [TestCase("Poi:paco")]
        [TestCase("poi:paco/@0.1,0.2,0.3")]
        [TestCase("poi:paco/@0.1,0.2,0.3,0.4/b:x")]
        [TestCase("poi:paco/@0.1,0.2,0,0.4")]
        [TestCase("poi:paco/@1.2,0.2,0.3,0.4")]
        public void NotAPath_IsNull_WithItsReason(string path)
        {
            Assert.IsNull(ShowTarget.Parse(path, out string error));
            Assert.IsNotEmpty(error, path);
        }

        [Test]
        public void AnArea_IsInvariantNumbers_EvenOnAPortugueseDevice()
        {
            var was = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("pt-PT");
                string text = ShowTarget.AreaText(new Rect(0.25f, 0.2f, 0.06f, 0.5f));
                Assert.AreEqual("@0.25,0.2,0.06,0.5", text, "a dot, never a comma, inside the numbers");
                var segments = ShowTarget.Parse("poi:paco/b:b_gal/m:1/" + text);
                Assert.IsTrue(segments[3].IsArea);
                Assert.AreEqual(0.25f, segments[3].Rect.x, 1e-5f);
                Assert.AreEqual(0.5f, segments[3].Rect.height, 1e-5f);
                Assert.AreEqual("poi:paco/b:b_gal/m:1/" + text, ShowTarget.Format(segments));
            }
            finally { Thread.CurrentThread.CurrentCulture = was; }
        }

        [Test]
        public void AGuideStepsOldRef_IsItsFullPath()
        {
            Assert.AreEqual("poi:paco", ShowTarget.Relative("hero", "paco"), "the hero = the place");
            Assert.AreEqual("poi:paco", ShowTarget.Relative("", "paco"));
            Assert.AreEqual("poi:paco/b:b_gal", ShowTarget.Relative("b:b_gal", "paco"));
            Assert.AreEqual("poi:paco/r:row_3", ShowTarget.Relative("r:row_3", "paco"));
            Assert.AreEqual("poi:paco/s:stories", ShowTarget.Relative("story", "paco"));
            Assert.AreEqual("poi:other/b:x", ShowTarget.Relative("poi:other/b:x", "paco"), "a full path stays");
            Assert.AreEqual(ShowTarget.Parse("poi:paco/b:b_gal").Count, ShowTarget.Parse(ShowTarget.Relative("b:b_gal", "paco")).Count);
        }
    }
}
