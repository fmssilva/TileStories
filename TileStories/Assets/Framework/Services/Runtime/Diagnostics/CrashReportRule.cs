using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace TileStories.Services
{
    // What the device's crash report keeps (the device build's crash reports, _6.8 kit decision 3): which log lines count, how one
    // is written, the session file's name, the cap per session and which old files go. Pure: every input is an argument.
    public static class CrashReportRule
    {
        // The folder under Application.persistentDataPath (pulled with adb from Android/data/<bundle id>/files/)
        public const string FolderName = "crash_reports";
        // A session that loops on one error never fills the phone
        public const int MaxEntriesPerSession = 200;
        // The newest session files kept; older ones are deleted at start
        public const int SessionsKept = 10;

        private const string FilePrefix = "crash_";
        private const string FileExtension = ".log";

        // Only what a crash report is for: exceptions, errors and failed asserts (a warning or a log line is not a crash)
        public static bool Records(LogType type) =>
            type == LogType.Exception || type == LogType.Error || type == LogType.Assert;

        // May one more entry be written this session?
        public static bool HasRoom(int writtenSoFar) => writtenSoFar < MaxEntriesPerSession;

        // One entry: "2026-12-01T00:00:00Z [Exception] message", then the stack indented, then a blank line
        public static string Entry(DateTime utc, LogType type, string condition, string stackTrace)
        {
            string head = utc.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture) + " [" + type + "] " + (condition ?? "").Trim();
            if (string.IsNullOrWhiteSpace(stackTrace)) return head + "\n\n";
            var stack = stackTrace.Trim().Split('\n').Select(line => "  " + line.TrimEnd('\r'));
            return head + "\n" + string.Join("\n", stack) + "\n\n";
        }

        // The session file's name: one file per app start, sortable by name
        public static string FileName(DateTime sessionStartUtc) =>
            FilePrefix + sessionStartUtc.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + FileExtension;

        // The session files to delete so that, with the new one, only SessionsKept remain (oldest first; other files are left alone)
        public static IReadOnlyList<string> FilesToDelete(IEnumerable<string> fileNames)
        {
            var sessions = (fileNames ?? Enumerable.Empty<string>())
                .Where(n => n != null && n.StartsWith(FilePrefix, StringComparison.Ordinal) && n.EndsWith(FileExtension, StringComparison.Ordinal))
                .OrderBy(n => n, StringComparer.Ordinal)
                .ToList();
            int excess = sessions.Count - (SessionsKept - 1);
            return excess > 0 ? sessions.Take(excess).ToList() : new List<string>();
        }
    }
}
