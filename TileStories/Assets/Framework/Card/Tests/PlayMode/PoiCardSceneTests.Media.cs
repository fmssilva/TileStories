using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Phase B of the media family on the real LivingRoomScene: a Framework default picture loaded like an authored one. hotspot_image, the
    // gallery's full-screen view and before_after are CardGalleryTests'; the full-screen view on the real card is PoiCardModel3DSceneTests'.
    public partial class PoiCardSceneTests
    {
        // _3.1 step 13: the Lamp - Military zoom_image block picks a Framework default picture by key (no wall media
        // authored for it) and the real card loads it exactly like an authored one
        [UnityTest]
        public IEnumerator LampMilitary_ZoomImage_PicksAFrameworkDefaultPicture_AndLoadsItLikeAnyOther()
        {
            yield return OpenFull("lamp_military");
            var zoom = Sheet.Stack.BoundViews.OfType<ZoomImageBlockView>().Single();
            Assert.IsNotNull(zoom.Image.Texture, "the default:azulejo_detail key resolved to a real texture");
            StringAssert.Contains("framework's own default media", zoom.Caption.text);

            SelectionEventBus.Clear();
            LiveSettings.languages = new System.Collections.Generic.List<string> { "pt", "en" };
            yield return OpenFull("lamp_military");
            var zoomPt = Sheet.Stack.BoundViews.OfType<ZoomImageBlockView>().Single();
            StringAssert.Contains("própria desta parede", zoomPt.Caption.text, "the caption's own Portuguese, real accents");
        }
    }
}
