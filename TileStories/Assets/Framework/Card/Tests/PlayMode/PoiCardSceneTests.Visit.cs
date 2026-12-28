using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    // Phase B of the visit family on the real LivingRoomScene.
    public partial class PoiCardSceneTests
    {
        [UnityTest]
        public IEnumerator TheLamp_WallLocator_LaysOutTheRunningWall_WithTheCamera_AndARealTapOnANeighbourOpensItsCard()
        {
            yield return OpenFull("lamp");
            var locators = Sheet.Stack.BoundViews.OfType<WallLocatorBlockView>().ToList();
            Assert.AreEqual(2, locators.Count, "strip and neighbours");
            var strip = locators[0];
            var places = WallAxisRule.Places(FindHost.Of(Session).SearchPois);
            Assert.AreEqual(FindHost.Of(Session).SearchPois.Count - 1, strip.Dots.Count, "a dot per other running POI");
            Assert.AreEqual("On this wall", Sheet.Stack.HeadingOf(strip).Words, "no heading written: the default");
            float min = places.Along.Min(), max = places.Along.Max();
            Assert.AreEqual((places.Along[places.IndexOf("lamp")] - min) / (max - min), strip.SelfShare, 1e-4f, "The Lamp at its place by the one rule");
            var viewer = Session.MarkerSpawnRoot.InverseTransformPoint(Camera.main.transform.position);
            Assert.AreEqual(Mathf.Clamp01((places.Axis.Along(viewer) - min) / (max - min)), strip.YouShare, 1e-4f, "the scene camera is the visitor");
            Assert.IsTrue(CardTestInput.IsShown(strip.You, strip.Root), "'You are here' shows in the app");
            Sheet.Stack.Scroll.ScrollTo(strip.Root);
            yield return CardTestInput.UntilSettled(Sheet, 0.2f);
            yield return Capture("Card_Lamp_WallLocator_Strip");

            var neighbours = locators[1];
            Assert.AreEqual("Next to it on the wall", Sheet.Stack.HeadingOf(neighbours).Words);
            var (left, right) = places.NeighboursOf("lamp");
            Assert.IsNotNull(left, "precondition: The Lamp has a place on its left");
            Assert.AreEqual(left.id, neighbours.LeftPoiId, "the nearest place on the left along the room's wall");
            Assert.AreEqual(right?.id, neighbours.RightPoiId, "...and on the right");
            Assert.AreEqual(BlockStackBuilder.CardTitleOf(left, new WordAt("en", "expert")), neighbours.LeftTitle.text, "named by its card title");
            yield return CardTestInput.IntoReach(Sheet, neighbours.Left);

            var raised = new System.Collections.Generic.List<string>();
            System.Action<string> probe = raised.Add;
            SelectionEventBus.OnMarkerSelected += probe;
            try
            {
                yield return CardTestInput.Tap(neighbours.Root.panel, neighbours.Left.worldBound.center);
                yield return CardTestInput.UntilSettled(Sheet);
            }
            finally { SelectionEventBus.OnMarkerSelected -= probe; }
            CollectionAssert.AreEqual(new[] { left.id }, raised, "one OnMarkerSelected, the event a marker tap raises");
            Assert.AreEqual(left.id, SelectionEventBus.CurrentPoiId);
            Assert.AreEqual(left.id, Card.ShownPoiId, "the card rebound to the neighbour");
            Assert.IsTrue(Sheet.IsOpen);
            Assert.AreEqual(BlockStackBuilder.CardTitleOf(left, new WordAt("en", "expert")), Header.TitleText, "its own header");
        }

        private sealed class RecordingOpener : IUrlOpener
        {
            public readonly System.Collections.Generic.List<string> Opened = new();
            public void Open(string url) => Opened.Add(url);
        }

        [UnityTest]
        public IEnumerator TheLamp_TodayMap_ARealTapOnDirectionsOpensTheAuthoredLink_TheBridgeShowsTheHeadersPicture()
        {
            yield return OpenFull("lamp");
            var opener = new RecordingOpener();
            Sheet.UrlOpener = opener;
            var maps = Sheet.Stack.BoundViews.OfType<TodayMapBlockView>().ToList();
            Assert.AreEqual(2, maps.Count, "static and bridge");
            var map = maps[0];
            Assert.AreEqual("castle_map", map.Map.Texture?.name, "the street map from the wall's media folder");
            Assert.AreEqual("38.71390, -9.13340", map.Coordinates.text, "the castle's coordinates");
            Assert.AreEqual(BackgroundSizeType.Contain, map.Map.Picture.resolvedStyle.backgroundSize.sizeType, "the map shows whole (a crop could hide the pin)");
            Assert.AreEqual("Where it is today", Sheet.Stack.HeadingOf(map).Words);
            yield return CardTestInput.TapInReach(Sheet, map.Directions);
            yield return null;
            var authored = FindHost.Of(Session).SearchPois.First(p => p.id == "lamp").card.blocks.First(b => b.kind == BuiltInBlocks.TodayMapKind)
                .fields.First(f => f.key == BuiltInBlocks.TodayMapUrlField).value;
            CollectionAssert.AreEqual(new[] { authored }, opener.Opened, "a real tap handed the authored Maps Link to the device, once");
            Assert.IsTrue(Sheet.IsOpen, "the card stays as it was");
            yield return Capture("Card_Lamp_TodayMap_Static");

            var bridge = maps[1];
            Assert.AreEqual("castle_hero", bridge.ThenPicture.Texture?.name, "the wall's side: The Lamp's own header picture");
            Assert.AreEqual("castle_map", bridge.NowMap.Texture?.name, "today's side: the map");
            Assert.AreEqual(Header.TitleText, bridge.ThenTitle.text);
            Sheet.Stack.Scroll.ScrollTo(bridge.Root);
            yield return CardTestInput.UntilSettled(Sheet, 0.2f);
            yield return Capture("Card_Lamp_TodayMap_Bridge");

            Session.Config.langs = WallLanguageRule.Of("pt", "en");
            SelectionEventBus.Clear();
            yield return OpenFull("lamp");
            bridge = Sheet.Stack.BoundViews.OfType<TodayMapBlockView>().Last();
            Assert.AreEqual("Como chegar", bridge.Directions.Words);
            Assert.AreEqual("Na parede", bridge.ThenLabel.text);
            Assert.AreEqual("Hoje", bridge.NowLabel.text);
            Assert.AreEqual("Do painel a hoje", Sheet.Stack.HeadingOf(bridge).Words, "the wall's Portuguese heading");
        }

        private IEnumerator TapAndCollectSelections(VisualElement target, System.Collections.Generic.List<string> raised)
        {
            System.Action<string> probe = raised.Add;
            SelectionEventBus.OnMarkerSelected += probe;
            try
            {
                yield return CardTestInput.TapInReach(Sheet, target);
                yield return CardTestInput.UntilSettled(Sheet);
            }
            finally { SelectionEventBus.OnMarkerSelected -= probe; }
        }

        [UnityTest]
        public IEnumerator TheLamp_RelatedCarousel_ARealTapOnACardSelectsThatPoiThroughTheBus_AndTheCardRebinds()
        {
            yield return OpenFull("lamp");
            var blocks = Sheet.Stack.BoundViews.OfType<RelatedBlockView>().ToList();
            Assert.AreEqual(2, blocks.Count, "carousel and next_along_wall");
            var carousel = blocks[0];
            Assert.AreEqual("Also worth seeing", Sheet.Stack.HeadingOf(carousel).Words, "the heading written for it");
            CollectionAssert.AreEqual(new[] { "lamp_military", "lamp_religious", "lamp_residential" }, carousel.Cards.Select(c => c.PoiId).ToList(),
                "the Points, in the order written");
            var military = FindHost.Of(Session).SearchPois.First(p => p.id == "lamp_military");
            Assert.AreEqual(PlaceText.EditorName(ConfigCopy().pois.Single(p => p.id == "lamp_military")), PlaceText.EditorName(military), "the point's own name is untouched");
            Assert.AreEqual(BlockStackBuilder.CardTitleOf(military, new WordAt("en", "expert")), carousel.Cards[0].Title.text, "named by its card title");
            foreach (var card in carousel.Cards)
                Assert.IsTrue(CardTestInput.IsShown(card.Box, carousel.Root), "every picked card can be seen in the strip");
            yield return ScrollTo(carousel);
            yield return Capture("Card_Lamp_Related_Carousel");

            var raised = new System.Collections.Generic.List<string>();
            yield return TapAndCollectSelections(carousel.Cards[0].Box, raised);
            CollectionAssert.AreEqual(new[] { "lamp_military" }, raised, "one OnMarkerSelected");
            Assert.AreEqual("lamp_military", SelectionEventBus.CurrentPoiId);
            Assert.AreEqual("lamp_military", Card.ShownPoiId, "the card rebound to the tapped POI");
            Assert.IsTrue(Sheet.IsOpen);
            Assert.AreEqual(BlockStackBuilder.CardTitleOf(military, new WordAt("en", "expert")), Header.TitleText, "its own header");
            CollectionAssert.IsEmpty(Sheet.Stack.BoundViews.OfType<RelatedBlockView>().ToList(), "Lamp - Military's short card has no related block");
        }

        [UnityTest]
        public IEnumerator TheLamp_NextAlongWall_GoesToTheNeighbourTheWallAxisSays_ARealTapSelectsIt()
        {
            yield return OpenFull("lamp");
            var next = Sheet.Stack.BoundViews.OfType<RelatedBlockView>().Last();
            Assert.AreEqual("Related", Sheet.Stack.HeadingOf(next).Words, "no heading written: the default");
            var wall = FindHost.Of(Session).SearchPois;
            var lamp = wall.First(p => p.id == "lamp");
            var places = WallAxisRule.Places(wall);
            var block = lamp.card.blocks.Last(b => b.kind == BuiltInBlocks.RelatedKind);
            var picked = RelatedPoisRule.Of(lamp, block, wall);
            Assert.AreEqual(RelatedPoisRule.MaxAutomatic, picked.Count, "nearest: the wall's six nearest other points");
            float self = places.Along[places.IndexOf("lamp")];
            float expected = picked.Select(p => places.Along[places.IndexOf(p.id)]).Where(a => a > self).Min();
            Assert.AreEqual(expected, places.Along[places.IndexOf(next.NextPoiId)], 1e-5f, "the nearest picked point to the right along the wall");
            Assert.Greater(places.Along[places.IndexOf(next.NextPoiId)], self, "to the right, not the left");
            Assert.AreEqual(BlockStackBuilder.CardTitleOf(wall.First(p => p.id == next.NextPoiId), new WordAt("en", "expert")), next.NextTitle.text);
            Assert.AreEqual(TsChevron.Right, next.NextChevron.Direction, "not a wrap: the chevron points on along the wall");
            yield return ScrollTo(next);
            yield return Capture("Card_Lamp_Related_NextAlongWall");

            string target = next.NextPoiId;
            var raised = new System.Collections.Generic.List<string>();
            yield return TapAndCollectSelections(next.Next, raised);
            CollectionAssert.AreEqual(new[] { target }, raised, "one OnMarkerSelected");
            Assert.AreEqual(target, Card.ShownPoiId, "the card rebound to the neighbour");
        }

        [UnityTest]
        public IEnumerator NextAlongWall_AtTheWallsRightEnd_WrapsLeftOnTheRunningWall_ARealTapSelectsThatPoint()
        {
            var wall = FindHost.Of(Session).SearchPois;
            var places = WallAxisRule.Places(wall);
            int last = places.Along.IndexOf(places.Along.Max());
            var rightmost = places.Pois[last];
            var block = new BlockInstanceData { key = "block_wrap", kind = BuiltInBlocks.RelatedKind, variant = BuiltInBlocks.RelatedNextAlongWall };
            block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.RelatedSourceField, value = RelatedPoisRule.SourceNearest });
            rightmost.card = new POICardData { blocks = new System.Collections.Generic.List<BlockInstanceData> { block } };
            yield return OpenFull(rightmost.id);
            var next = Sheet.Stack.BoundViews.OfType<RelatedBlockView>().Single();
            var picked = RelatedPoisRule.Of(rightmost, block, wall);
            float expected = picked.Select(p => places.Along[places.IndexOf(p.id)]).Where(a => a < places.Along[last]).Max();
            Assert.AreEqual(expected, places.Along[places.IndexOf(next.NextPoiId)], 1e-5f, "the nearest picked point on the LEFT");
            Assert.AreEqual(TsChevron.Left, next.NextChevron.Direction, "shown as a wrap: the chevron points back");
            string target = next.NextPoiId;
            yield return ScrollTo(next);
            var raised = new System.Collections.Generic.List<string>();
            yield return TapAndCollectSelections(next.Next, raised);
            CollectionAssert.AreEqual(new[] { target }, raised);
            Assert.AreEqual(target, Card.ShownPoiId);
        }

        [UnityTest]
        public IEnumerator TheLamp_PracticalInfo_EveryRowWithItsIcon()
        {
            yield return OpenFull("lamp");
            var info = Sheet.Stack.BoundViews.OfType<PracticalInfoBlockView>().Single();
            CollectionAssert.AreEqual(new[] { "time", "ticket", "access", "location", "light", "info" }, info.Rows.Select(r => r.Key));
            CollectionAssert.AreEqual(new[] { "Open", "Tickets", "Getting in", "Where", "Best light", "Good to know" }, info.Rows.Select(r => r.Label.text));
            Sheet.Stack.Scroll.ScrollTo(info.Root);
            yield return CardTestInput.UntilSettled(Sheet, 0.2f);
            yield return Capture("Card_Lamp_PracticalInfo");
        }
    }
}
