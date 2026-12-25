using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Editor.Tests
{
    // The item page's first line per kind, and the panel's words.
    // MD-281, 554: the kind word, then the head's date; the words in the kit panel (U-KIT-ITEM): the first line hidden when empty,
    // the points list «In this picture · N» in the kit's point list.
    [Category("Media")]
    public class MediaItemPanelTests
    {
        private WordTable _before;

        [SetUp]
        public void Words()
        {
            _before = AppWords.Table;
            AppWords.Use(new WordTable(null, WordFileSet.Load().Read()));
        }

        [TearDown]
        public void PutBack() => AppWords.Use(_before);

        private static TimeRule Time() => new TimeRule(new WallTimeDefinition(), 2026);

        private static MediaRecord Record(string kind, string year = "", string now = "") =>
            new MediaRecord
            {
                id = "m_a_1", kind = kind, then_now = new MediaThenNow { now = now },
                when = year == "" ? new List<TimeTag>() : new List<TimeTag> { new TimeTag { from = year, to = year } },
            };

        [Test]
        public void TheFirstLine_IsTheKindWord_ThenItsDate_PerKind()
        {
            var time = Time();
            string photo = AppWords.Get("md_kind_picture");
            Assert.AreNotEqual("md_kind_picture", photo, "precondition: the Media words are in the app's word set");
            Assert.AreEqual(string.Format(AppWords.Get("md_line"), photo, "1662"), MediaItemPage.FirstLine(Record(MediaRecordKinds.Picture, "1662"), time, null));
            Assert.AreEqual(photo, MediaItemPage.FirstLine(Record(MediaRecordKinds.Picture), time, null), "no date: the kind word alone");
            StringAssert.StartsWith(AppWords.Get("md_kind_then_now"), MediaItemPage.FirstLine(Record(MediaRecordKinds.Picture, "1750", "wall"), time, null),
                "a picture with a now is a then and now");
            foreach (string kind in new[] { MediaRecordKinds.Video, MediaRecordKinds.Audio, MediaRecordKinds.Model, MediaRecordKinds.Panorama, MediaRecordKinds.Animation })
                Assert.AreEqual(AppWords.Get("md_kind_" + kind), MediaItemPage.FirstLine(Record(kind), time, null), kind);
            Assert.AreEqual("", MediaItemPage.FirstLine(null, time, null));
        }

        [Test]
        public void ThePanel_WearsTheKitPanel_AndItsFirstLineHidesWhenEmpty()
        {
            var panel = new MediaItemPanel();
            Assert.IsTrue(panel.Root.ClassListContains(TsItemPanel.Block), "Media's words sit in the kit's item panel");
            Assert.IsTrue(panel.Points.ClassListContains(TsPointList.Block), "its points are the kit's point list");

            var record = Record(MediaRecordKinds.Picture, "1662");
            record.regions = new List<MediaRegion> { new MediaRegion { id = "d1", rect = new[] { 0.1f, 0.1f, 0.2f, 0.2f } }, new MediaRegion { id = "d2", rect = new[] { 0.6f, 0.2f, 0.2f, 0.3f } } };
            panel.ShowWords(record, "");
            Assert.AreEqual(DisplayStyle.None, panel.FirstLine.style.display.value, "the head says it");
            panel.ShowWords(record, "Photo \u00b7 1662");
            Assert.AreEqual(DisplayStyle.Flex, panel.FirstLine.style.display.value);
            panel.ShowPoints(record, "d:d2", new List<string> { "d:d1", "d:d2" }, null, null);
            Assert.AreEqual(string.Format(AppWords.Get("md_in_this_picture"), 2), panel.PointsTitle.Words);
            Assert.AreEqual(2, panel.Entries.Count);
            Assert.IsTrue(panel.Entries[0].ClassListContains(TsPointList.Block + "__entry--open") && panel.Entries[1].ClassListContains(TsPointList.Block + "__entry--open"), "both rows open");
            Assert.AreEqual((false, true), (panel.Entries[0].Q("entry-highlight") != null, panel.Entries[1].Q("entry-highlight") != null), "the highlight only on the chosen (last tapped)");
            panel.ShowPoints(record, "", new List<string>(), null, null);
            Assert.IsFalse(panel.Entries[1].ClassListContains(TsPointList.Block + "__entry--open"), "none open: the list closed");
        }
    }
}
