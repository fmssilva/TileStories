using NUnit.Framework;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // The view cone of a 360's mini-plan (MD-14, 472): two bearings from the wall's north
    [Category("Media")]
    public class PanoramaPlanRuleTests
    {
        [Test]
        public void TheCone_IsTheViewsBearingPlusOrMinusHalfTheFieldOfView()
        {
            Assert.AreEqual((125f, 195f), PanoramaPlanRule.Cone(120f, 40f, 70f));
            Assert.AreEqual((325f, 35f), PanoramaPlanRule.Cone(0f, 0f, 70f), "wraps through north");
        }

        [Test]
        public void TheCone_WrapsBothWays_AndANegativeFieldIsNone()
        {
            var back = PanoramaPlanRule.Cone(10f, -90f, 60f);
            Assert.AreEqual(250f, back.From, 1e-4f);
            Assert.AreEqual(310f, back.To, 1e-4f);
            var none = PanoramaPlanRule.Cone(100f, 0f, -20f);
            Assert.AreEqual(none.From, none.To, "no field of view: a line");
        }
    }
}
