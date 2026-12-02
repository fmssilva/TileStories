using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // How the study's session files leave the device without a cable: the export port and its implementations.
    // The researcher's Export sessions hands the port the folder and the session files (SessionExportRule.Files). The Editor and
    // desktop implementation logs where the files are and opens no window. The device's share sheet (Android's ACTION_SEND_MULTIPLE
    // through a read-only content provider of the app's own) joins with the device session that checks it.
    public interface ISessionExport
    {
        // Share these files of the folder; false when nothing could be shared
        bool Share(string folder, IReadOnlyList<string> fileNames);
    }

    // Says where the session files are: the Editor's and the desktop's export
    public sealed class LogSessionExport : ISessionExport
    {
        public bool Share(string folder, IReadOnlyList<string> fileNames)
        {
            Debug.Log("[Study] " + fileNames.Count + " session file(s) in " + folder);
            return true;
        }
    }

    public static class SessionExports
    {
        // The export of this device
        public static ISessionExport Open() => new LogSessionExport();
    }
}
