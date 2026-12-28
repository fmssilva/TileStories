// The card's floating slot and the placed-model chip on a real sheet.
// The Lamp's real card and shipped words; the chip over the owner's door (StandingPlacement: the real owner lays through the world, PoiCardPlaceInArSceneTests).
// The layer's place, the Floating Button the wall picks, the dial's and radial's items through the overlay owner, every chip state; real fingers are PoiCardFloatingSceneTests'.
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Tests;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    public abstract class FloatingSlotFixture
    {
        protected const string Lamp = "lamp";

        protected const string LampMilitary = "lamp_military";

        protected StandingPlacement _placement;

        protected sealed class StandingPlacement : ICardArPlacement
        {
            private ArPlacementRequest _standing;
            public bool CanPlace => true;
            public bool IsPlaced(string poiId, string blockKey) => _standing != null && _standing.Poi.id == poiId && _standing.BlockKey == blockKey;
            public POIData PlacedPoi => _standing?.Poi;
            public event Action Changed;

            public bool Place(ArPlacementRequest request)
            {
                _standing = request;
                Changed?.Invoke();
                return true;
            }

            public void Remove()
            {
                if (_standing == null) return;
                _standing = null;
                Changed?.Invoke();
            }
        }

        protected static WallConfigData Shipped()
        {
            var config = TestWall.Load();
            config.card_settings.navigation.bar = new CardNavBarSettings();
            config.card_settings.navigation.placed_model_control = CardOptions.PlacedModelChip;
            return config;
        }

        protected static WallConfigData With(string floating, string menu = CardOptions.NavNone, int barSlots = 5)
        {
            var wall = Shipped();
            var nav = wall.card_settings.navigation;
            nav.menu = menu;
            nav.top = CardOptions.NavNone;
            nav.block_order = CardOptions.BlockOrderByFamily;
            nav.max_slots = barSlots;
            return wall;
        }

        protected static PoiCardSheetView Sheet() => new(new VisualElement(), BlockRegistry.Shared, Array.Empty<StyleSheet>());

        protected void ShowCard(PoiCardSheetView sheet, WallConfigData wall, string poiId = Lamp, string language = "en")
        {
            var poi = wall.pois.Single(p => p.id == poiId);
            var stack = BlockStackBuilder.Build(poi, wall.card_settings, BlockRegistry.Shared, wall.pois);
            var context = CardContextBuilder.Build(new BlockBindContext { ArPlacement = _placement }, poi, wall, wall.card_settings, language,
                WordKeyChecks.Framework);
            sheet.Show(stack.Entries, context, SheetStopRule.Stop.Full, wall.card_settings.container.half_max_ratio);
        }

        protected bool PlaceTheLampsArch(WallConfigData wall)
        {
            var lamp = wall.pois.Single(p => p.id == Lamp);
            Assert.IsTrue(lamp.card.blocks.Any(b => b.key == "block_62" && b.kind == "place_in_ar"), "precondition: The Lamp's block_62 is its place_in_ar");
            return _placement.Place(new ArPlacementRequest
            {
                Poi = lamp, BlockKey = "block_62", ModelPath = "default:azulejo_arch", OffsetCm = 10f, ScaleMode = ArPlacementRule.ScaleRealSize,
            });
        }

        protected static CardStrings Words(string language) =>
            new(WordKeyChecks.Framework, language);

        [OneTimeSetUp]
        public void TheAppsKindIsRegistered()
        {
            Assert.IsTrue(BlockRegistry.Shared.TryGet("size_comparison", out _), "precondition: the LivingRoom app's kind is registered in Edit Mode");
            Assert.IsTrue(WordKeyChecks.Framework.Has(CardStrings.Keys.Close), "precondition: the framework's words");
        }

        [SetUp]
        public void TheRealOwner()
        {
            _placement = new StandingPlacement();
        }

    }

    [Category("Card")]
    public class FloatingSlotTests : FloatingSlotFixture
    {
        [Test]
        public void TheFloatingLayer_SitsOverTheSheet_UnderTheMenuLayerAndTheFullView_AndIsHiddenWithNoCard()
        {
            var sheet = Sheet();
            int sheetAt = sheet.Layer.IndexOf(sheet.Root);
            int floatingAt = sheet.Layer.IndexOf(sheet.Floating.Root);
            int menuAt = sheet.Layer.IndexOf(sheet.Overlay.Root);
            int fullViewAt = sheet.Layer.IndexOf(sheet.Takeover.Root);
            Assert.GreaterOrEqual(sheetAt, 0, "precondition: the sheet is in the card layer");
            Assert.Greater(floatingAt, sheetAt, "over the sheet");
            Assert.AreEqual(menuAt - 1, floatingAt, "right under the menu layer");
            Assert.Greater(fullViewAt, menuAt, "and so under the full view");
            Assert.IsTrue(sheet.Floating.Root.ClassListContains("ts-card"), "it carries the card's tokens (its gap is read there)");
            Assert.IsFalse(sheet.Floating.IsShown, "no card: no slot");
            Assert.AreEqual(PickingMode.Ignore, sheet.Floating.Root.pickingMode, "the row never takes a finger itself: a tap beside it reaches the camera");
        }

        [Test]
        public void TheChip_DrawsTheOneOwner_ThisCardOffersRemove_AnotherNamesThePoint_NoneHidesIt_AndAClosedCardLetsGo()
        {
            var sheet = Sheet();
            var wall = With(CardOptions.NavNone);
            var chip = sheet.Floating.Chip;
            ShowCard(sheet, wall);
            Assert.AreEqual(PlacedModelChipRule.State.Hidden, chip.State, "nothing stands: no chip");
            Assert.IsFalse(sheet.Floating.IsShown, "and no Floating Button: no slot");

            Assert.IsTrue(PlaceTheLampsArch(wall), "precondition: the real arch is placed");
            Assert.AreEqual(PlacedModelChipRule.State.ThisCard, chip.State, "the chip redraws from the owner's Changed");
            Assert.AreEqual("Placed by the wall", chip.Text.text);
            Assert.AreEqual(DisplayStyle.Flex, chip.RemoveButton.style.display.value, "Remove on the card that placed it");
            Assert.AreEqual("Remove", chip.RemoveButton.tooltip, "Remove: the kit icon button, its word as the tooltip");
            Assert.AreEqual(PickingMode.Ignore, chip.Words.pickingMode, "its words are no link here");
            Assert.IsTrue(sheet.Floating.IsShown, "the chip alone shows the slot");

            chip.Remove();
            Assert.IsNull(_placement.PlacedPoi, "Remove takes the model away through the owner");
            Assert.IsNull(_placement.PlacedPoi, "nothing stands");
            Assert.AreEqual(PlacedModelChipRule.State.Hidden, chip.State, "and the chip goes");
            Assert.IsFalse(sheet.Floating.IsShown);

            Assert.IsTrue(PlaceTheLampsArch(wall));
            ShowCard(sheet, wall, LampMilitary);
            Assert.AreEqual(PlacedModelChipRule.State.OtherCard, chip.State, "another point's card (the model was kept)");
            Assert.AreEqual(PlaceText.EditorName(wall.pois.Single(poi => poi.id == Lamp)) + " is placed by the wall", chip.Text.text, "names the point by its name");
            Assert.AreEqual(DisplayStyle.None, chip.RemoveButton.style.display.value, "and offers NO Remove: only the first card does");
            Assert.AreEqual(PickingMode.Position, chip.Words.pickingMode, "its words lead to the card that placed it");
            chip.Remove();
            Assert.IsNotNull(_placement.PlacedPoi, "Remove does nothing from another card");

            ShowCard(sheet, wall, LampMilitary, "pt");
            StringAssert.Contains("à parede", chip.Text.text, "Portuguese keeps its accents");
            StringAssert.StartsWith(PlaceText.Editor(wall.pois.Single(poi => poi.id == Lamp).name), chip.Text.text, "the point's name");

            wall.card_settings.navigation.placed_model_control = CardOptions.PlacedModelNone;
            ShowCard(sheet, wall);
            Assert.AreEqual(PlacedModelChipRule.State.Hidden, chip.State, "Placed Model Control = None: no chip");
            wall.card_settings.navigation.placed_model_control = CardOptions.PlacedModelChip;
            ShowCard(sheet, wall);
            Assert.AreEqual(PlacedModelChipRule.State.ThisCard, chip.State, "Chip again: it shows");

            sheet.Hide();
            Assert.AreEqual(PlacedModelChipRule.State.Hidden, chip.State, "a closed card: no chip");
            _placement.Remove();
            Assert.IsTrue(PlaceTheLampsArch(wall));
            Assert.AreEqual(PlacedModelChipRule.State.Hidden, chip.State, "released: the closed card's chip no longer listens to the owner");
            Assert.IsFalse(sheet.Floating.IsShown);
        }
    }

}
