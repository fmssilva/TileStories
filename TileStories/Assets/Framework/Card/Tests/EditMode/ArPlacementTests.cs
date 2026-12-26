// place_in_ar without a world: scale words, removal, and every refusal.
// Where the model stands is the world container's since U-MD-3D-WORLD; PoiCardPlaceInArSceneTests proves the laid piece in LivingRoom.
// Over a ManualArWall and the real Framework model `default:azulejo_arch`, counted by a ScopedMediaSource.
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.DevTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    public class ArPlacementTests
    {
        private const string Arch = "default:azulejo_arch";

        private ManualArWall _wall;
        private ScopedMediaSource _media;
        private ArPlacementService _service;
        private int _changes;

        [SetUp]
        public void SetUp()
        {
            _wall = new ManualArWall { Viewer = new Vector3(0f, 0f, -2f), MarkerDiameter = 0.1f };
            _media = new ScopedMediaSource(new ResourcesMediaSource("") { FrameworkDefaults = CardMediaLibraryLookup.Framework });
            _service = new ArPlacementService(_wall, () => _media, _ => null);
            _changes = 0;
            _service.Changed += () => _changes++;
        }

        [TearDown]
        public void TearDown()
        {
            _service.Dispose();
            _wall.Dispose();
        }

        private static ArPlacementRequest Request(string blockKey, string scale = ArPlacementRule.ScaleRealSize) => new()
        {
            Poi = new POIData { id = "lamp", position = new PositionData { x = 0.4f, y = 1.2f, z = 0f }, editor_rotation_deg = 20f },
            BlockKey = blockKey, ModelPath = Arch, OffsetCm = 15f, ScaleMode = scale, HeightCm = 50f, MarkerMultiple = 4f,
        };

        [Test]
        public void SizeOf_TheBlocksScaleWords_BecomeTheContainersModelSize()
        {
            var real = ArPlacementService.SizeOf(Request("b", ArPlacementRule.ScaleRealSize));
            Assert.AreEqual(ModelSizeKind.Largest, real.Kind);
            Assert.AreEqual(0f, real.Value, "real_size: the model's own units are metres");
            var height = ArPlacementService.SizeOf(Request("b", ArPlacementRule.ScaleHeightCm));
            Assert.AreEqual(ModelSizeKind.Height, height.Kind);
            Assert.AreEqual(0.5f, height.Value, 1e-5f, "height_cm 50: 0.5 m tall");
            var markers = ArPlacementService.SizeOf(Request("b", ArPlacementRule.ScaleMarkerMultiple));
            Assert.AreEqual(ModelSizeKind.Markers, markers.Kind);
            Assert.AreEqual(4f, markers.Value, 1e-5f, "4 markers tall");
            Assert.AreEqual(ModelSizeKind.Largest, ArPlacementService.SizeOf(Request("b", "not_a_mode")).Kind, "an unknown mode reads as real_size");
        }

        [Test]
        public void Place_WithNoWorldToLayIn_PlacesNothing_AndLoadsNothing()
        {
            Assert.IsFalse(_service.Place(Request("block_1")), "no place group: nothing laid");
            Assert.IsNull(_service.Placed);
            Assert.AreEqual(0, _media.HeldCount, "nothing loaded");
            var gallery = new ArPlacementService(_wall, () => _media, null);
            Assert.IsTrue(gallery.CanPlace, "the card gallery has no world: the button still follows the wall");
            Assert.IsFalse(gallery.Place(Request("block_1")), "...but a tap lays nothing");
            Assert.AreEqual(0, _media.HeldCount);
            gallery.Dispose();
        }

        [Test]
        public void Place_WhileTheWallIsNotLocalised_PlacesNothing_AndLosingOrFindingTheWallTellsTheBlocks()
        {
            _wall.IsLocalised = false;
            Assert.AreEqual(1, _changes, "losing the wall is a change the blocks redraw for");
            Assert.IsFalse(_service.CanPlace);
            Assert.IsFalse(_service.Place(Request("block_1")));
            Assert.AreEqual(0, _media.HeldCount, "nothing loaded");
            _wall.IsLocalised = true;
            Assert.IsTrue(_service.CanPlace);
            Assert.AreEqual(2, _changes);
        }

        [Test]
        public void RemoveAndSelection_WithNothingPlaced_ChangeNothing()
        {
            _service.Remove();
            _service.SelectionChanged("painting");
            _service.SelectionChanged(null);
            Assert.AreEqual(0, _changes);
            Assert.IsFalse(_service.IsPlaced("lamp", "block_1"));
        }

        [Test]
        public void RemovesOnSelection_IsOneRule_ForBothValuesOfKeepOnSwitch()
        {
            Assert.IsFalse(ArPlacementRule.RemovesOnSelection(null, "painting", keepOnSwitch: false), "nothing placed: nothing to remove");
            Assert.IsFalse(ArPlacementRule.RemovesOnSelection("lamp", "lamp", keepOnSwitch: false), "the same point shown again (a live edit): it stays");
            Assert.IsTrue(ArPlacementRule.RemovesOnSelection("lamp", "painting", keepOnSwitch: false), "another point selected: it goes");
            Assert.IsTrue(ArPlacementRule.RemovesOnSelection("lamp", null, keepOnSwitch: false), "the card closed: it goes");
            Assert.IsFalse(ArPlacementRule.RemovesOnSelection("lamp", "lamp", keepOnSwitch: true));
            Assert.IsFalse(ArPlacementRule.RemovesOnSelection("lamp", "painting", keepOnSwitch: true), "another point selected: it stays");
            Assert.IsFalse(ArPlacementRule.RemovesOnSelection("lamp", null, keepOnSwitch: true), "the card closed: it stays");
        }
    }
}
