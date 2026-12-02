using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The device's crash report: what it keeps, how an entry reads, the session file's name, the cap and the old files it deletes
    [Category("Services")]
    public class CrashReportRuleTests
    {
        [Test]
        public void Records_ExceptionsErrorsAndAsserts_NeverAWarningOrALog()
        {
            Assert.IsTrue(CrashReportRule.Records(LogType.Exception));
            Assert.IsTrue(CrashReportRule.Records(LogType.Error));
            Assert.IsTrue(CrashReportRule.Records(LogType.Assert));
            Assert.IsFalse(CrashReportRule.Records(LogType.Warning));
            Assert.IsFalse(CrashReportRule.Records(LogType.Log));
        }

        [Test]
        public void Entry_UtcStampTypeAndMessage_ThenTheStackIndented()
        {
            var at = new DateTime(2026, 12, 3, 14, 5, 9, DateTimeKind.Utc);
            string entry = CrashReportRule.Entry(at, LogType.Exception, " NullReferenceException: x ", "A.B ()\r\nC.D ()\n");
            Assert.AreEqual("2026-12-03T14:05:09Z [Exception] NullReferenceException: x\n  A.B ()\n  C.D ()\n\n", entry);
            Assert.AreEqual("2026-12-03T14:05:09Z [Error] boom\n\n", CrashReportRule.Entry(at, LogType.Error, "boom", ""));
        }

        [Test]
        public void FileName_OnePerSession_SortsByTime()
        {
            string early = CrashReportRule.FileName(new DateTime(2026, 12, 3, 9, 0, 0, DateTimeKind.Utc));
            string late = CrashReportRule.FileName(new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc));
            Assert.AreEqual("crash_20261203_090000.log", early);
            Assert.Less(string.CompareOrdinal(early, late), 0);
        }

        [Test]
        public void HasRoom_StopsAtTheSessionCap()
        {
            Assert.IsTrue(CrashReportRule.HasRoom(0));
            Assert.IsTrue(CrashReportRule.HasRoom(CrashReportRule.MaxEntriesPerSession - 1));
            Assert.IsFalse(CrashReportRule.HasRoom(CrashReportRule.MaxEntriesPerSession));
        }

        [Test]
        public void FilesToDelete_KeepsTheNewestSessionsWithRoomForTheNewOne_LeavesOtherFilesAlone()
        {
            var names = Enumerable.Range(1, 12).Select(i => "crash_202612" + i.ToString("00") + "_000000.log")
                .Concat(new[] { "notes.txt", "crash_partial.txt" }).Reverse().ToList();
            var gone = CrashReportRule.FilesToDelete(names);
            Assert.AreEqual(12 - (CrashReportRule.SessionsKept - 1), gone.Count, "with the new session, SessionsKept remain");
            CollectionAssert.AreEqual(new[] { "crash_20261201_000000.log", "crash_20261202_000000.log", "crash_20261203_000000.log" }, gone);
            Assert.IsEmpty(CrashReportRule.FilesToDelete(new[] { "crash_20261201_000000.log" }));
            Assert.IsEmpty(CrashReportRule.FilesToDelete(null));
        }
    }
}
