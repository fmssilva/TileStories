using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace TileStories.Services
{
    // The study's local sink: each event appended as one JSON line to its session's file under <root>/sessions/.
    // SessionLineRule writes the line and names the file; every line is on disk before the call returns, so an app kill loses at
    // most the line being written. An IO failure is one warning, never a throw: the app goes on without the line.
    public sealed class SessionFileSink
    {
        public const string FolderName = "sessions";

        private readonly Func<string> _root;
        private readonly object _writeLock = new object();
        private bool _warned;

        // root: the device's folder now (persistentDataPath; a test run's temp folder)
        public SessionFileSink(Func<string> root) => _root = root ?? throw new ArgumentNullException(nameof(root));

        public string Folder => Path.Combine(_root() ?? "", FolderName);

        // The file of one session
        public string PathOf(string sessionId) => Path.Combine(Folder, SessionLineRule.FileName(sessionId));

        // Append one event to its session's file; false when nothing was written
        public bool Append(MetricsEvent e)
        {
            if (e == null || string.IsNullOrEmpty(e.Session)) return false;
            lock (_writeLock)
            {
                try
                {
                    Directory.CreateDirectory(Folder);
                    File.AppendAllText(PathOf(e.Session), SessionLineRule.Line(e) + "\n");
                    return true;
                }
                catch (Exception x) when (x is IOException || x is UnauthorizedAccessException)
                {
                    if (!_warned) TsLog.Warn("[Study] a session line was not written (" + x.GetType().Name + ")");
                    _warned = true;
                    return false;
                }
            }
        }

        // One session's file as written so far; "" when it has none or it cannot be read
        public string ReadAll(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return "";
            lock (_writeLock)
            {
                try
                {
                    string path = PathOf(sessionId);
                    return File.Exists(path) ? File.ReadAllText(path) : "";
                }
                catch (Exception x) when (x is IOException || x is UnauthorizedAccessException)
                {
                    return "";
                }
            }
        }

        // Every file name in the sessions folder with its last write time (the export's listing)
        public List<(string Name, DateTime WrittenUtc)> Listing()
        {
            if (!Directory.Exists(Folder)) return new List<(string, DateTime)>();
            return Directory.GetFiles(Folder).Select(p => (Path.GetFileName(p), File.GetLastWriteTimeUtc(p))).ToList();
        }
    }
}
