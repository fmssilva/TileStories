using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    // The Before / after move on a copy of the LivingRoom (MD-303, 580): only before_after moves (the Audio Guide and the 360's heading
    // wait for their blocks); the before's file becomes a then and now record over the after's; the places and their media.items are never
    // written; a second run finds nothing to do. The copy is saved once first, so a file the editor would rewrite anyway (a field the
    // data lacks, written with its default) is not taken for the move's. The copy leaves out the wall's media records: the LivingRoom
    // carries the move's result already (run once, U-MD6b-2), and the copy is the wall as it was before it
    [Category("Media")]
    public class MediaRecordsMoveBeforeAfterTests
    {
        private string _dir;

        [SetUp]
        public void Make() => Directory.CreateDirectory(_dir = Path.Combine(Path.GetFullPath("Temp"), "__MediaMove_" + Guid.NewGuid().ToString("N")));

        [TearDown]
        public void Clean()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private string CopyOfTheLivingRoom()
        {
            string records = Path.Combine(TestPaths.WallData, "media") + Path.DirectorySeparatorChar;
            foreach (string path in Directory.GetFiles(TestPaths.WallData, "*.json", SearchOption.AllDirectories))
            {
                if (path.Replace('/', Path.DirectorySeparatorChar).StartsWith(records.Replace('/', Path.DirectorySeparatorChar))) continue;
                string target = Path.Combine(_dir, path.Substring(TestPaths.WallData.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(path, target);
            }
            return _dir;
        }

        [Test]
        public void TheLivingRoom_DryRun_ThenRun_OnlyBeforeAfter_RecordsOnly_AndASecondRunIsEmpty()
        {
            string copy = CopyOfTheLivingRoom();
            var first = WallDataStore.LoadAuthoring(copy, null);
            WallDataStore.Save(copy, first.Documents, first.SavedTexts, out _);
            var load = WallDataStore.LoadAuthoring(copy, null);
            CollectionAssert.IsEmpty(load.Refused);
            var places = load.Config.pois.Where(p => p.card.blocks.Any(b => b.kind == BuiltInBlocks.BeforeAfterKind)).Select(p => p.id).ToList();
            CollectionAssert.IsNotEmpty(places, "precondition: the LivingRoom has before/after blocks");

            int had = load.Documents.Items(WallRegistrations.Media).Count;
            var plans = MediaRecordsMove.Plan(load.Documents, MediaRecordsMove.Moves.BeforeAfter);
            Assert.AreEqual(had, load.Documents.Items(WallRegistrations.Media).Count, "a dry run changes nothing");
            var lines = plans.SelectMany(p => p.Lines).ToList();
            CollectionAssert.IsNotEmpty(lines);
            Assert.IsTrue(lines.All(l => l.Contains(" \u00b7 Before / after: ") && !l.Contains("360")), string.Join("\n", lines));
            Assert.IsTrue(plans.SelectMany(p => p.Added.Concat(p.Changed)).All(r => r.kind == MediaRecordKinds.Picture), "pictures only");

            MediaRecordsMove.Apply(load.Documents, plans);
            var saved = WallDataStore.Save(copy, load.Documents, load.SavedTexts, out _);
            CollectionAssert.IsNotEmpty(saved.Written);
            Assert.IsTrue(saved.Written.All(f => f.Replace('\\', '/').StartsWith("media/")), "only the records are written: " + string.Join(", ", saved.Written));

            var again = WallDataStore.LoadAuthoring(copy, null);
            var records = again.Documents.Items(WallRegistrations.Media);
            foreach (string id in places)
            {
                var place = again.Config.pois.First(p => p.id == id);
                Assert.IsTrue(place.media == null || place.media.items == null || place.media.items.Count == 0, id + ": media.items never written");
                string before = place.card.blocks.First(b => b.kind == BuiltInBlocks.BeforeAfterKind).fields.First(f => f.key == BuiltInBlocks.BeforeAfterBeforeField).asset;
                var then = RegionLookupRule.RecordOf(records, before);
                Assert.IsNotNull(then, id + ": the before has its record");
                Assert.AreEqual(MediaKindsRule.ThenNow, MediaKindsRule.KindOf(then), id + ": a then and now");
            }
            CollectionAssert.IsEmpty(MediaRecordsMove.Plan(again.Documents, MediaRecordsMove.Moves.BeforeAfter), "a second run: nothing to move");
        }
    }
}
