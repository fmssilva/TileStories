using System;
using System.IO;
using UnityEngine;

namespace TileStories.Services
{
    // The device's crash report: every exception, error and failed assert of this app session appended to one file under
    // persistentDataPath/crash_reports (CrashReportRule decides what and how much). Lives on the app's diagnostics object for the
    // whole process; the composition root adds it only when ConsentRule allows a crash report. A native crash (a signal, not a
    // managed exception) is Android's own tombstone: `adb logcat -b crash`.
    public class CrashReportRecorder : MonoBehaviour
    {
        private readonly object _writeLock = new object();
        private string _filePath;
        private int _written;

        // The session's report file (empty until enabled)
        public string FilePath => _filePath ?? "";

        // Open this session's file in folder (the newest sessions kept) and start listening
        public void Begin(string folder)
        {
            Directory.CreateDirectory(folder);
            foreach (string old in CrashReportRule.FilesToDelete(Array.ConvertAll(Directory.GetFiles(folder), Path.GetFileName)))
                File.Delete(Path.Combine(folder, old));

            _filePath = Path.Combine(folder, CrashReportRule.FileName(DateTime.UtcNow));
            File.AppendAllText(_filePath, "# " + Application.productName + " " + Application.version + " on " + SystemInfo.deviceModel
                + " (" + SystemInfo.operatingSystem + ")\n\n");
            Application.logMessageReceivedThreaded -= OnLog;
            Application.logMessageReceivedThreaded += OnLog;
        }

        // Stop listening when the object goes (the app quits)
        private void OnDestroy() => Application.logMessageReceivedThreaded -= OnLog;

        // Append one entry; the threaded callback can arrive from any thread, so writes are serialised
        private void OnLog(string condition, string stackTrace, LogType type)
        {
            if (!CrashReportRule.Records(type) || _filePath == null) return;
            lock (_writeLock)
            {
                if (!CrashReportRule.HasRoom(_written)) return;
                _written++;
                // - a failed write must never throw back into Unity's log callback
                try { File.AppendAllText(_filePath, CrashReportRule.Entry(DateTime.UtcNow, type, condition, stackTrace)); }
                catch (IOException) { }
            }
        }
    }
}
