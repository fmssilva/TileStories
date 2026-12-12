using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // MediaRecordsMove's dry run (MD-303): a place's Audio Guide and Before / after become records (the clip with its captions as the
    // transcript; the before with then_now on the after's record) and the place's list in the card's order; Plan writes nothing
    [Category("Media")]
    public class MediaRecordsMoveTests
    {
        private static BlockInstanceData Block(string key, string kind, params (string Key, string Asset)[] fields) =>
            new BlockInstanceData { key = key, kind = kind, fields = fields.Select(f => new BlockFieldValue { key = f.Key, asset = f.Asset }).ToList() };

        private static WallDocumentSet Documents()
        {
            var place = new POIData { id = "quay" };
            place.card.blocks.Add(Block("block_1", BuiltInBlocks.AudioGuideKind,
                (BuiltInBlocks.AudioGuideClipField, "audio/quay_en.mp3"), (BuiltInBlocks.AudioGuideCaptionsField, "audio/quay_en.vtt")));
            place.card.blocks.Add(Block("block_2", BuiltInBlocks.BeforeAfterKind,
                (BuiltInBlocks.BeforeAfterBeforeField, "images/quay_1750.jpg"), (BuiltInBlocks.BeforeAfterAfterField, "images/quay_today.jpg")));
            var plain = new POIData { id = "tower" };
            var config = new WallConfigData { pois = new List<POIData> { place, plain } };
            return new WallDocumentSet { Config = config };
        }

        private static string Text(WallDocumentSet d) =>
            JsonUtility.ToJson(d.Config) + string.Join("|", d.Items(WallRegistrations.Media).Select(r => JsonUtility.ToJson(r)));

        [Test]
        public void Plan_GivesTheRecordsAndTheList_AndWritesNothing()
        {
            var documents = Documents();
            string before = Text(documents);
            var plans = MediaRecordsMove.Plan(documents);

            Assert.AreEqual(before, Text(documents), "a dry run: the documents are untouched");
            var plan = plans.Single();
            Assert.AreEqual("quay", plan.Place.id, "only the place with the blocks");
            var audio = plan.Added.Single(r => r.kind == MediaRecordKinds.Audio);
            Assert.AreEqual(("audio/quay_en.mp3", "audio/quay_en.vtt"), (audio.file, audio.transcript), "the clip, its captions as the transcript");
            var after = plan.Added.Single(r => r.file == "images/quay_today.jpg");
            var then = plan.Added.Single(r => r.file == "images/quay_1750.jpg");
            Assert.AreEqual(after.id, then.then_now.now, "the before shows the after as its now");
            Assert.AreEqual(3, plan.Added.Count);
            Assert.IsTrue(plan.Added.All(r => r.id.StartsWith("m_quay_")), "the place's new ids");
            var shown = CardMediaFilesRule.Files(plan.Place, documents.Config.card_settings, BlockRegistry.Shared).Select(f => f.File).ToList();
            CollectionAssert.AreEquivalent(new[] { "audio/quay_en.mp3", "images/quay_1750.jpg" }, shown, "precondition: the card shows the clip and the before");
            CollectionAssert.AreEqual(shown.Select(f => f == audio.file ? audio.id : then.id).ToList(), plan.Items,
                "the card's shown order; the after is reached through the before");
            Assert.IsEmpty(plan.Changed);
        }

        [Test]
        public void Plan_KeepsARecordThatExists_AndListsItAsChanged()
        {
            var documents = Documents();
            documents.Items(WallRegistrations.Media).Add(new MediaRecord { id = "m_quay_1", kind = MediaRecordKinds.Picture, file = "images/quay_1750.jpg" });
            var plan = MediaRecordsMove.Plan(documents).Single();
            var then = plan.Changed.Single();
            Assert.AreEqual("m_quay_1", then.id, "its own record, not a new one");
            Assert.AreEqual(plan.Added.Single(r => r.file == "images/quay_today.jpg").id, then.then_now.now);
            Assert.AreEqual("", documents.Items(WallRegistrations.Media)[0].then_now.now, "the wall's record itself is untouched");
            Assert.IsFalse(plan.Added.Any(r => r.id == "m_quay_1"), "a new id never repeats one");
        }
    }
}
