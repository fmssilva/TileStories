using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Services;
using TileStories.Wall;
using TileStories.Media;

namespace TileStories.Tests
{
    // The wiring of _3.1 step 10A.2b.2.
    // PoiCardHost owns one MediaPreviewService over the real MediaPreviewStage, and BlockBindContext.Preview reaches it. The Lamp itself gained two real model_3d blocks in 10A.2b.3, so this proves
    // the OWNERSHIP half: opening and closing a real card several times never grows leftover preview GameObjects.
    [Category("Card")]
    public class PoiCardPreviewWiringTests : SearchSceneFixture
    {
        [UnityTest]
        public IEnumerator TheCardHost_OwnsOnePreviewServiceOverTheRealStage()
        {
            Assert.IsInstanceOf<MediaPreviewService>(Card.PreviewService, "the app's preview owner");
            Assert.AreSame(Card.Preview, Card.PreviewService);
            yield break;
        }

        [UnityTest]
        public IEnumerator OpeningAndClosingTheLampThreeTimes_LeavesNoLeftoverPreviewObjects()
        {
            SelectionEventBus.Select("lamp");
            yield return CardTestInput.Settle();
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();

            int baseline = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length;

            for (int i = 0; i < 3; i++)
            {
                SelectionEventBus.Select("lamp");
                yield return CardTestInput.Settle();
                SelectionEventBus.Clear();
                yield return CardTestInput.Settle();
            }

            int after = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None).Length;
            Assert.AreEqual(baseline, after,
                "closing the card releases every preview slot (ReleaseAll): three open/close cycles must not grow the scene");
        }

        [UnityTest]
        public IEnumerator ClosingTheCard_CallsReleaseAllOnThePreviewService()
        {
            var stage = new ManualPreviewStage();
            var service = new MediaPreviewService(stage, () => Card.Media);
            Card.UsePreviewService(service);
            service.Request("probe", MediaKind.Model, "default:azulejo_arch");
            Assert.AreEqual(1, stage.AliveHandles);

            SelectionEventBus.Select("lamp");
            yield return CardTestInput.Settle();
            SelectionEventBus.Clear();
            yield return CardTestInput.Settle();

            Assert.AreEqual(0, stage.AliveHandles, "the card closing released the probe slot too");
        }
    }
}
