// Tests for the wall panel's content adapter: the body the line runs to, the design size the panel scales
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The content adapter (WP-69: IWallPanelContent, UiDocumentContent; WallPanelView.BodySeen): the container gives the box, the client
    // fills it; the line runs to the content's body (the whole content by default, Playful's main balloon in the bunch), scaled with the
    // box, squeezed with it; a content that grows (D4) changes its design size and its element's layout at once.
    [Category("Wall")]
    public class WallPanelContentTests
    {
        [Test]
        public void TheBody_IsTheWholeContent_ByDefault_AndScalesWithTheShownBox()
        {
            var c = new UiDocumentContent(new VisualElement(), new Vector2(390, 560));
            Assert.AreEqual(new Rect(0, 0, 390, 560), c.Body);
            var seen = WallPanelView.BodySeen(new SpotBox(100, 200, 195, 280), c.DesignSize, c.Body);
            Assert.AreEqual((100.0, 200.0, 195.0, 280.0), (seen.X, seen.Y, seen.W, seen.H), "the whole box");
        }

        [Test]
        public void ABodyInside_IsSeenAtItsShare_OfTheBox_SqueezedToo()
        {
            var c = new UiDocumentContent(new VisualElement(), new Vector2(400, 300));
            c.SetBody(new Rect(40, 30, 200, 150));
            var seen = WallPanelView.BodySeen(new SpotBox(0, 0, 200, 150), c.DesignSize, c.Body);
            Assert.AreEqual((20.0, 15.0, 100.0, 75.0), (seen.X, seen.Y, seen.W, seen.H), "the main balloon's box at half scale");
            // - squeezed across (the edge guide: the box half as wide): the body half as wide, at its share
            var squeezed = WallPanelView.BodySeen(new SpotBox(0, 0, 100, 150), c.DesignSize, c.Body);
            Assert.AreEqual((10.0, 50.0), (squeezed.X, squeezed.W));
        }

        [Test]
        public void Resize_GrowsTheDesignSize_AndTheElement_TheBodyBackToTheWhole()
        {
            var el = new VisualElement();
            var c = new UiDocumentContent(el, new Vector2(300, 260));
            c.SetBody(new Rect(0, 0, 300, 200));
            c.Resize(new Vector2(300, 340));
            Assert.AreEqual(new Vector2(300, 340), c.DesignSize, "Media open: taller");
            Assert.AreEqual(340f, el.style.height.value.value, "the element laid out at the new size");
            Assert.AreEqual(new Rect(0, 0, 300, 340), c.Body, "no body given: the whole");
        }
    }
}
