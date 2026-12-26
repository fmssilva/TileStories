// The demo camera frames a box on the free area.
// DemoViewRule.Frame (U-WC2-7b skin stages): the fill by the free area's width, held to its height for a tall box; the raise that sets the box on the free area's centre; Within, the distance near enough to keep a wall's top out of the view.
using NUnit.Framework;
using UnityEngine;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class DemoViewRuleTests
    {
        [Test]
        public void AWideBox_FillsItsShareOfTheFreeAreasWidth_OnTheAreasCentre()
        {
            var (fill, raise) = DemoViewRule.Frame(new Rect(0f, 0.1f, 1f, 0.5f), 0.5f, 0.6f, 390f / 844f);
            Assert.AreEqual(0.5f, fill, 1e-5f, "half the free area's width");
            Assert.AreEqual(0.15f, raise, 1e-5f, "the free area's centre sits 0.35 from the top: 0.15 above the screen's centre");
        }

        [Test]
        public void ATallBox_IsHeldToItsShareOfTheFreeAreasHeight()
        {
            float aspect = 390f / 844f;
            var (fill, _) = DemoViewRule.Frame(new Rect(0f, 0.1f, 1f, 0.3f), 0.8f, 2f, aspect);
            Assert.AreEqual(0.8f * 0.3f / (2f * aspect), fill, 1e-5f);
            Assert.LessOrEqual(fill * 2f * aspect, 0.8f * 0.3f + 1e-5f, "its height on screen within its share of the free area");
        }

        [Test]
        public void AFreeAreaBelowTheCentre_RaisesBelowZero()
        {
            var (_, raise) = DemoViewRule.Frame(new Rect(0f, 0.5f, 1f, 0.4f), 0.5f, 0.6f, 0.5f);
            Assert.AreEqual(-0.2f, raise, 1e-5f);
        }

        [Test]
        public void AWallTopInsideTheView_BringsTheCameraNearer_UntilTheTopIsAtTheScreensEdge()
        {
            float tan = Mathf.Tan(30f * Mathf.Deg2Rad);
            float d = DemoViewRule.Within(2f, 0.2f, 0.6f, 10f, 60f);
            Assert.AreEqual(0.6f / (0.6f * tan), d, 1e-4f, "the view's top, d tan (1 - 2 raise) above the centre, meets the wall's top");
            Assert.AreEqual(2f, DemoViewRule.Within(2f, 0.1f, 10f, 10f, 60f), 1e-5f, "a wall taller than the view keeps the distance");
        }
    }
}
