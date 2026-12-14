using System.Collections.Generic;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Media;

namespace TileStories.Editor.Tests
{
    // The panorama_360 block's start view (MD-350, 468, 493): the record's entry view when the author set one (yaw 0 included), else the
    // block's own Start Heading, as before
    [Category("Card")]
    public class PanoramaEntryViewTests
    {
        private CardPreviewService _service;
        private PanoramaBlockView _view;
        private static readonly string File = MediaPathRule.PathForDefaultKey("tiled_room_360");

        [SetUp]
        public void SetUp()
        {
            _service = new CardPreviewService(new ManualPreviewStage(), () => null);
            _view = new PanoramaBlockView();
        }

        [TearDown]
        public void TearDown()
        {
            _view.Unbind();
            _service.ReleaseAll();
        }

        private static MediaRecord Record(MediaView entry, string file = null) =>
            new MediaRecord { id = "m_x", kind = MediaRecordKinds.Panorama, file = file ?? File, panorama = new MediaPanorama { entry_view = entry } };

        private void Bind(IReadOnlyList<MediaRecord> records, float startHeading)
        {
            var instance = new BlockInstanceData { key = "block_1", kind = BuiltInBlocks.Panorama360Kind, variant = BuiltInBlocks.Panorama360Drag };
            instance.fields.Add(new BlockFieldValue { key = BuiltInBlocks.Panorama360PanoramaField, asset = File });
            instance.fields.Add(new BlockFieldValue { key = BuiltInBlocks.Panorama360StartHeadingField, number = startHeading });
            _view.Bind(instance, new BlockBindContext
            {
                Poi = new POIData { id = "p" }, Language = "en", Variant = BuiltInBlocks.Panorama360Drag, Preview = _service,
                Strings = new CardStrings(WordKeyChecks.Framework, "en"), MediaRecords = records,
            });
        }

        [Test]
        public void ASetEntryView_Wins_AtYawZeroToo()
        {
            Bind(new[] { Record(new MediaView { has_view = true, yaw = 0f, pitch = 5f, zoom = 1.4f }) }, startHeading: 90f);
            Assert.AreEqual((0f, 5f), (_view.State.Yaw, _view.State.Pitch), "yaw 0 is a choice: the Start Heading does not apply");
            Assert.AreEqual(PanoramaViewState.DefaultFov / 1.4f, _view.State.Fov, 1e-4f);
            Assert.AreEqual(0f, _view.StartHeading, "the gyro anchors on the entry view");
            Bind(new[] { Record(new MediaView { has_view = true, yaw = 40f }) }, startHeading: 90f);
            Assert.AreEqual(40f, _view.State.Yaw);
        }

        [Test]
        public void WithNoSetEntryView_TheViewOpensAtThePicturesMiddle_AnOldStartHeadingIsNotRead()
        {
            // - the block's Start Heading left it (MD-494, U-MD8b): an old instance's value moved to the record (MediaRecordsMove)
            Bind(new[] { Record(new MediaView { yaw = 40f }) }, startHeading: 90f);
            Assert.AreEqual(0f, _view.State.Yaw, "numbers without the flag: not set");
            Assert.AreEqual(PanoramaViewState.DefaultFov, _view.State.Fov);
            Bind(new List<MediaRecord>(), startHeading: 90f);
            Assert.AreEqual(0f, _view.State.Yaw, "no record for the file");
            Bind(new[] { Record(new MediaView { has_view = true, yaw = 10f }, file: "images/other.jpg") }, startHeading: 90f);
            Assert.AreEqual(0f, _view.State.Yaw, "another file's record");
            Bind(null, startHeading: 90f);
            Assert.AreEqual(0f, _view.State.Yaw, "a host with no records");
        }
    }
}
