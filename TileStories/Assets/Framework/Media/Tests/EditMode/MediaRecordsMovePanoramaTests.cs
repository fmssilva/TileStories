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
    // The dry run of the 360 block's Start Heading move (MD-350, 468): an authored heading (0 included) becomes the record's entry view in
    // the plan, said in words with the place's name; the documents are never touched; a record that already has a set view keeps it
    [Category("Media")]
    public class MediaRecordsMovePanoramaTests
    {
        private const string File = "panoramas/lamp_room.jpg";

        private static POIData Place(float? heading, string file = File)
        {
            var place = new POIData { id = "lamp", name = new List<ScopeCell> { new ScopeCell("en", "The lamp") } };
            var block = new BlockInstanceData { key = "block_1", kind = BuiltInBlocks.Panorama360Kind };
            block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.Panorama360PanoramaField, asset = file });
            if (heading.HasValue) block.fields.Add(new BlockFieldValue { key = BuiltInBlocks.Panorama360StartHeadingField, number = heading.Value });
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
            var plan = MediaRecordsMove.Plan(docs).Single();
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
            var plan = MediaRecordsMove.Plan(Documents(Place(0f))).Single();
            Assert.AreEqual("The lamp · 360 view: entry view yaw 0 (new record)", plan.Lines.Single());
            Assert.IsTrue(plan.Added.Single().panorama.entry_view.has_view, "yaw 0 is set, not «nothing»");
            Assert.IsEmpty(MediaRecordsMove.Plan(Documents(Place(null))), "the block has no Start Heading of its own: nothing to move");
        }

        [Test]
        public void ARecordThatHasASetEntryView_KeepsIt_AndAnUnsetOneTakesTheHeading()
        {
            var docs = Documents(Place(90f));
            docs.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_lamp_1", kind = MediaRecordKinds.Panorama, file = File,
                panorama = new MediaPanorama { entry_view = new MediaView { has_view = true, yaw = 10f } } });
            Assert.IsEmpty(MediaRecordsMove.Plan(docs), "its view stands; the heading is not applied over it");

            docs.Items(WallRegistrations.Media)[0].panorama.entry_view = new MediaView { yaw = 10f };
            var plan = MediaRecordsMove.Plan(docs).Single();
            Assert.AreEqual("The lamp · 360 view: entry view yaw 90 (its record)", plan.Lines.Single());
            Assert.AreEqual(90f, plan.Changed.Single().panorama.entry_view.yaw);
            Assert.IsFalse(MediaViewRule.IsSet(docs.Items(WallRegistrations.Media)[0].panorama.entry_view), "the plan changed a copy");
        }

        [Test]
        public void TheLivingRoom_PlansItsLampHeading_AndItsDataStaysAsItIs()
        {
            var config = TestWall.Load();
            var docs = new WallDocumentSet { Config = config };
            string before = Text(docs);
            var plans = MediaRecordsMove.Plan(docs, MediaRecordsMove.Moves.StartHeading);
            Assert.AreEqual(before, Text(docs), "the LivingRoom's data is untouched by the dry run");
            var lines = plans.SelectMany(p => p.Lines).ToList();
            Assert.AreEqual(1, lines.Count, string.Join(" | ", lines));
            StringAssert.Contains("360 view: entry view yaw 90 (new record)", lines[0]);
        }
    }
}
