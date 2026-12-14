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
    // MediaRecordsMove (MD-303, 580): a place's Audio Guide and Before / after become records (the clip with its captions as the transcript;
    // the before with then_now on the after's record), only for the kinds asked; Plan writes nothing, Apply never writes the place's list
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
            Assert.IsEmpty(plan.Changed);
            MediaRecordsMove.Apply(documents, plans);
            Assert.IsTrue(plan.Place.media == null || plan.Place.media.items.Count == 0,
                "the place's list is never written (MD-580): its implicit set finds the records by file");
            Assert.AreEqual(3, documents.Items(WallRegistrations.Media).Count, "the records join the wall's");
        }

        [Test]
        public void Plan_MovesOnlyTheKindsAsked()
        {
            var plan = MediaRecordsMove.Plan(Documents(), MediaRecordsMove.Moves.BeforeAfter).Single();
            Assert.IsTrue(plan.Added.All(r => r.kind == MediaRecordKinds.Picture), "no audio record: the Audio Guide waits for U-MD7b");
            Assert.AreEqual(2, plan.Added.Count);
            Assert.IsEmpty(MediaRecordsMove.Plan(Documents(), MediaRecordsMove.Moves.StartHeading), "no 360 here");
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

        // U-MD7b (Q11): the record's name is the block's English title; a later place with the same clip fills in what the first lacked
        [Test]
        public void AudioGuide_NamesTheRecordFromTheEnglishTitle_AndALaterPlaceWithTheSameClipKeepsItsLine()
        {
            var first = new POIData { id = "fair" };
            var bare = Block("block_1", BuiltInBlocks.AudioGuideKind, (BuiltInBlocks.AudioGuideClipField, "audio/paco_en.mp3"));
            bare.fields.Add(new BlockFieldValue { key = BuiltInBlocks.AudioGuideTitleField,
                text = new List<ScopeCell> { new ScopeCell("pt|expert", "O pa\u00e7o"), new ScopeCell("en|expert", "The palace") } });
            first.card.blocks.Add(bare);
            var second = new POIData { id = "palace" };
            second.card.blocks.Add(Block("block_1", BuiltInBlocks.AudioGuideKind,
                (BuiltInBlocks.AudioGuideClipField, "audio/paco_en.mp3"), (BuiltInBlocks.AudioGuideCaptionsField, "audio/paco_en.vtt")));
            var documents = new WallDocumentSet { Config = new WallConfigData { pois = new List<POIData> { first, second } } };

            var plans = MediaRecordsMove.Plan(documents, MediaRecordsMove.Moves.AudioGuide);
            Assert.AreEqual(2, plans.Count, "the second place keeps its line though the record is the first's");
            var record = plans[0].Added.Single();
            Assert.AreEqual(("The palace", "audio/paco_en.vtt"), (record.name, record.transcript), "the English title (any of its profiles), the later captions");
            Assert.IsEmpty(plans[1].Added);
            StringAssert.Contains("(its record), transcript audio/paco_en.vtt", plans[1].Lines.Single());
            MediaRecordsMove.Apply(documents, plans);
            Assert.AreEqual(1, documents.Items(WallRegistrations.Media).Count, "one record for the one clip");
        }
    }
}
