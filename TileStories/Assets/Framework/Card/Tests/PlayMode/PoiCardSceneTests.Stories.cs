using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Phase B of the stories family on the real LivingRoomScene: story_chapters in Portuguese, compare_points (the dialogue and the chapters'
    // fixed Previous / Next are CardGalleryTests').
    public partial class PoiCardSceneTests
    {
        [UnityTest]
        public IEnumerator InPortuguese_TheStoryTurnsOnARealTap_WithThePortugueseCounterAndButtons()
        {
            LiveSettings.languages = new System.Collections.Generic.List<string> { "pt", "en" };
            yield return OpenFull("lamp");
            var story = Sheet.Stack.BoundViews.OfType<StoryChaptersBlockView>().Single();
            Assert.AreEqual("Cap\u00edtulo 1 de 3", story.Counter.text, "the framework's Portuguese counter");
            Assert.AreEqual("O cerco", story.Title.text);
            Assert.AreEqual("Seguinte", story.Next.Q<Label>().text);
            yield return CardTestInput.TapInReach(Sheet, story.Next);
            yield return null;
            Assert.AreEqual("Cap\u00edtulo 2 de 3", story.Counter.text, "a real tap on Seguinte");
            Assert.AreEqual("O pal\u00e1cio", story.Title.text);
            Assert.AreEqual("Anterior", story.Previous.Q<Label>().text);
            yield return Capture("Card_Lamp_Story_pt");

            var person = Sheet.Stack.BoundViews.OfType<PersonBlockView>().Last();
            Assert.AreEqual("D. Manuel I", person.Name.text, "person texts in Portuguese too");
            var info = Sheet.Stack.BoundViews.OfType<PracticalInfoBlockView>().Single();
            Assert.AreEqual("Aberto", info.Rows[0].Label.text);
        }

        [UnityTest]
        public IEnumerator TheCompareBlock_WearsTheLampsAndLampMilitarysOwnMarkerRings()
        {
            yield return OpenFull("lamp");
            var compare = Sheet.Stack.BoundViews.OfType<ComparePointsBlockView>().Single();
            Assert.AreEqual("lamp", compare.Sides[0].PoiId);
            Assert.AreEqual("lamp_military", compare.Sides[1].PoiId);
            for (int i = 0; i < 2; i++)
            {
                var marker = MarkerRing(compare.Sides[i].PoiId);
                Assert.IsTrue(marker.Shown, "precondition: the marker draws its ring");
                Assert.AreEqual(marker.Color, compare.Sides[i].Ring.resolvedStyle.unityBackgroundImageTintColor, compare.Sides[i].PoiId + ": the running marker's ring colour");
                Assert.AreEqual(marker.Picture, CardTestInput.BackgroundPictureName(compare.Sides[i].Ring), compare.Sides[i].PoiId + ": and its picture");
            }
            CollectionAssert.AreEqual(new[] { "St George's Castle", "Castle Keep" }, compare.Sides.Select(s => s.Title.text), "each named by its card's title");
            CollectionAssert.AreEqual(new[] { "Intact", "Partial Damage" }, compare.Sides.Select(s => s.Level.text));
            Sheet.Stack.Scroll.ScrollTo(compare.Root);
            yield return CardTestInput.UntilSettled(Sheet, 0.2f);
            yield return Capture("Card_Lamp_Compare");

            // - the other point loses its status (a live marker push): no half pair on the card
            var copy = ConfigCopy();
            copy.pois.First(p => p.id == "lamp_military").has_status = false;
            Session.ApplyMarkerSettings(copy);
            yield return null;
            SelectionEventBus.Clear();
            yield return OpenFull("lamp");
            Assert.AreEqual(0, Sheet.Stack.BoundViews.OfType<ComparePointsBlockView>().Count(), "Lamp - Military without a status: the compare block is not shown");
            Assert.AreEqual(1, Sheet.Stack.BoundViews.OfType<SwatchesBlockView>().Count(), "the rest of the card still is");
        }
    }
}
