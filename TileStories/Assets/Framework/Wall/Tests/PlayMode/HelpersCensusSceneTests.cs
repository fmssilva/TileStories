// The container's edge helpers on LivingRoom, each listed in the Helpers census.
// Helpers.Live lists a laid piece's aids, the panel's guide and the chosen place's frame and chevron, each under its client;
// reset, the piece's and the panel's are gone.
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class HelpersCensusSceneTests : SearchSceneFixture
    {
        private const string Place = "painting";

        [UnityTearDown]
        public IEnumerator Leave()
        {
            WorldLayer.Of(Session)?.Chosen.Clear();
            WorldStatesDemo.Reset(Session);
            yield return null;
        }

        private static HelperKind[] KindsOf<T>() => Helpers.Live.Where(h => h.Owner is T).Select(h => h.Kind).OrderBy(k => k).ToArray();

        private static IEnumerator Until(System.Func<bool> done, float seconds = 4f)
        {
            float end = Time.realtimeSinceStartup + seconds;
            while (!done() && Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator EveryContainerClient_AsksHelpers_TheCensusListsIt()
        {
            var piece = WorldStatesDemo.Placing(Session, Place);
            Assert.IsNotNull(piece, "precondition: a piece laid for " + Place);
            yield return Until(() => KindsOf<PlacingAidsView>().Length >= 5);
            CollectionAssert.AreEqual(new[] { HelperKind.Turn, HelperKind.Walk, HelperKind.Target, HelperKind.CarryArrow, HelperKind.Trail }.OrderBy(k => k),
                KindsOf<PlacingAidsView>(), "the laid piece's aids: phone, person, target, carry arrow, trail");

            var group = WorldStatesDemo.Show(Session, PlaceState.Inside, Place);
            yield return Until(() => group.Panel != null && KindsOf<WallPanelView>().Length > 0);
            Assert.IsNotNull(group.Panel, "precondition: the card on the wall");
            CollectionAssert.AreEqual(new[] { HelperKind.Toward }, KindsOf<WallPanelView>(), "the panel's guide toward its place");

            WorldStatesDemo.Reset(Session);
            var chosen = WorldLayer.Of(Session).Chosen;
            var marker = Marker(Place);
            chosen.Show(Place, () => ChosenPlaceGuide.MarkerBox(marker, Session.MarkerSpawnRoot));
            yield return Until(() => KindsOf<ChosenPlaceGuide>().Length >= 2);
            CollectionAssert.AreEqual(new[] { HelperKind.Toward, HelperKind.Highlight }.OrderBy(k => k), KindsOf<ChosenPlaceGuide>(),
                "the chosen place: its Show frame and its chevron");
            Assert.AreEqual(0, KindsOf<WallPanelView>().Length, "reset: the panel's guide gone with it");
            Assert.AreEqual(0, KindsOf<PlacingAidsView>().Length, "and the piece's aids");
            Assert.IsTrue(Helpers.Live.All(h => h.View.panel != null && !h.Disposed), "the census holds only helpers on a panel");
        }
    }
}
