using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.WallTime;
using Stop = TileStories.Services.SheetStopRule.Stop;

namespace TileStories.Editor.Tests
{
    // The item page's first line per kind (MD-281, 554: the kind word, then the head's date) and the panel's stops (MD-475: Peek shows its
    // head and turns ⌄ into ⌃, anything else opens it at Half), its first line hidden when empty, its points list «In this picture · N».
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
        public void ThePanel_PeekShowsItsHead_AnythingElseOpensItAtHalf_AndItsFirstLineHidesWhenEmpty()
        {
            var panel = new MediaItemPanel();
            panel.UseStop(Stop.Peek);
            Assert.IsTrue(panel.Root.ClassListContains(MediaItemPanel.Block + "--peek"));
            Assert.AreEqual(TsChevron.Up, panel.Chevron.Direction, "lowered: \u2303 raises it");
            panel.UseStop(Stop.Dismissed);
            Assert.AreEqual(Stop.Peek, panel.Stop, "never dismissed: its head stays");
            panel.UseStop(Stop.Full);
            Assert.AreEqual((Stop.Half, TsChevron.Down), (panel.Stop, panel.Chevron.Direction));
            Assert.IsFalse(panel.Root.ClassListContains(MediaItemPanel.Block + "--peek"));

            var record = Record(MediaRecordKinds.Picture, "1662");
            record.regions = new List<MediaRegion> { new MediaRegion { id = "d1", rect = new[] { 0.1f, 0.1f, 0.2f, 0.2f } }, new MediaRegion { id = "d2", rect = new[] { 0.6f, 0.2f, 0.2f, 0.3f } } };
            panel.ShowWords(record, "");
            Assert.AreEqual(DisplayStyle.None, panel.FirstLine.style.display.value, "the head says it");
            panel.ShowWords(record, "Photo \u00b7 1662");
            Assert.AreEqual(DisplayStyle.Flex, panel.FirstLine.style.display.value);
            panel.ShowPoints(record, "d:d2", new List<string> { "d:d1", "d:d2" }, null, null);
            Assert.AreEqual(string.Format(AppWords.Get("md_in_this_picture"), 2), panel.PointsTitle.Words);
            Assert.AreEqual(2, panel.Entries.Count);
            Assert.IsTrue(panel.Entries[0].ClassListContains(MediaItemPanel.Block + "__entry--open") && panel.Entries[1].ClassListContains(MediaItemPanel.Block + "__entry--open"), "both rows open");
            Assert.AreEqual((false, true), (panel.Entries[0].Q("entry-highlight") != null, panel.Entries[1].Q("entry-highlight") != null), "the highlight only on the chosen (last tapped)");
            panel.ShowPoints(record, "", new List<string>(), null, null);
            Assert.IsFalse(panel.Entries[1].ClassListContains(MediaItemPanel.Block + "__entry--open"), "none open: the list closed");
        }
    }
}
