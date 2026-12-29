// The 360 Start Heading move: dry run, run, second run (MD-350, 468).
// An authored heading (0 included) becomes the record's entry view, said in words with the place's name; a set view stands.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Media")]
    public class MediaRecordsMovePanoramaTests
    {
        private const string File = "panoramas/lamp_room.jpg";

        private static POIData Place(float? heading, string file = File)
        {
            var place = new POIData { id = "lamp", name = new List<ScopeCell> { new ScopeCell("en", "The lamp") } };
            var block = new BlockInstanceData { key = "block_1", kind = RetiredMediaBlocks.Panorama360Kind };
            block.fields.Add(new BlockFieldValue { key = RetiredMediaBlocks.Panorama360PanoramaField, asset = file });
            if (heading.HasValue) block.fields.Add(new BlockFieldValue { key = RetiredMediaBlocks.Panorama360StartHeadingField, number = heading.Value });
            place.card.blocks.Add(block);
            return place;
        }

        private static WallDocumentSet Documents(POIData place) => new WallDocumentSet { Config = new WallConfigData { pois = new List<POIData> { place } } };

        private static string Text(WallDocumentSet d) =>
            JsonUtility.ToJson(d.Config) + string.Join("|", d.Items(WallRegistrations.Media).Select(r => JsonUtility.ToJson(r)));

        [Test]
        public void AnAuthoredHeading_IsPlannedAsTheEntryView_InWords_AndNothingIsWritten()
        {
            var docs = Documents(Place(90f));
            string before = Text(docs);
            var plan = MediaRecordsMove.Plan(docs, MediaRecordsMove.Moves.StartHeading).Single();
            Assert.AreEqual(before, Text(docs), "a dry run: the documents are untouched");
            Assert.AreEqual("The lamp · 360 view: entry view yaw 90 (new record)", plan.Lines.Single(), "the place by its name, never its id");
            var record = plan.Added.Single();
            Assert.AreEqual((MediaRecordKinds.Panorama, File), (record.kind, record.file));
            Assert.IsTrue(MediaViewRule.IsSet(record.panorama.entry_view));
            Assert.AreEqual(90f, record.panorama.entry_view.yaw);
        }

        [Test]
        public void AHeadingOfZero_WhenAuthored_IsAViewToo_AndNoHeadingIsNothingToMove()
        {
            var plan = MediaRecordsMove.Plan(Documents(Place(0f)), MediaRecordsMove.Moves.StartHeading).Single();
            Assert.AreEqual("The lamp · 360 view: entry view yaw 0 (new record)", plan.Lines.Single());
            Assert.IsTrue(plan.Added.Single().panorama.entry_view.has_view, "yaw 0 is set, not «nothing»");
            Assert.IsEmpty(MediaRecordsMove.Plan(Documents(Place(null)), MediaRecordsMove.Moves.StartHeading), "the block has no Start Heading of its own: nothing to move");
        }

        [Test]
        public void ARecordThatHasASetEntryView_KeepsIt_AndAnUnsetOneTakesTheHeading()
        {
            var docs = Documents(Place(90f));
            docs.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_lamp_1", kind = MediaRecordKinds.Panorama, file = File,
                panorama = new MediaPanorama { entry_view = new MediaView { has_view = true, yaw = 10f } } });
            var stands = MediaRecordsMove.Plan(docs, MediaRecordsMove.Moves.StartHeading).Single();
            Assert.IsEmpty(stands.Changed, "its view stands; the heading is not applied over it");
            Assert.AreEqual("The lamp · 360 view: Start Heading leaves the block (its record's entry view stands)", stands.Lines.Single());

            docs.Items(WallRegistrations.Media)[0].panorama.entry_view = new MediaView { yaw = 10f };
            var plan = MediaRecordsMove.Plan(docs, MediaRecordsMove.Moves.StartHeading).Single();
            Assert.AreEqual("The lamp · 360 view: entry view yaw 90 (its record)", plan.Lines.Single());
            Assert.AreEqual(90f, plan.Changed.Single().panorama.entry_view.yaw);
            Assert.IsFalse(MediaViewRule.IsSet(docs.Items(WallRegistrations.Media)[0].panorama.entry_view), "the plan changed a copy");
        }

        [Test]
        public void TheRun_WritesTheEntryView_TheBlocksStartHeadingLeaves_AndASecondPlanIsEmpty()
        {
            var place = Place(90f);
            var docs = Documents(place);
            MediaRecordsMove.Apply(docs, MediaRecordsMove.Plan(docs, MediaRecordsMove.Moves.StartHeading));
            var record = docs.Items(WallRegistrations.Media).Single();
            Assert.AreEqual(90f, record.panorama.entry_view.yaw, "the record holds the view");
            Assert.IsFalse(place.card.blocks[0].fields.Any(f => f.key == RetiredMediaBlocks.Panorama360StartHeadingField), "the field left the block (MD-494)");
            Assert.IsEmpty(MediaRecordsMove.Plan(docs, MediaRecordsMove.Moves.StartHeading), "a second run: nothing to move");
        }

        [Test]
        public void TheLivingRoom_HasMovedItsLampHeading_NothingLeftToPlan()
        {
            var config = TestWall.Load();
            var docs = new WallDocumentSet { Config = config };
            Assert.IsEmpty(MediaRecordsMove.Plan(docs, MediaRecordsMove.Moves.StartHeading), "the run on the LivingRoom (U-MD8b) left no Start Heading");
            Assert.IsFalse(config.pois.SelectMany(p => p.card.blocks).Any(b => b.kind == RetiredMediaBlocks.Panorama360Kind
                && b.fields.Any(f => f.key == RetiredMediaBlocks.Panorama360StartHeadingField)), "no panorama_360 block keeps the field");
        }
    }
}
