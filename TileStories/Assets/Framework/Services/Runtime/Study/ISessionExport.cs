using System.Collections.Generic;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace TileStories.Services
{
    // How the study's session files leave the device without a cable: the export port and its implementations.
    // The researcher's Export sessions hands the port the folder and the session files (SessionExportRule.Files). The Editor and
    // desktop implementation logs where the files are and opens no window. The device's implementation opens Android's share sheet
    // (ACTION_SEND_MULTIPLE through a read-only content provider of the app's own: Plugins/Android/SessionShare.java and
    // SessionFileProvider.java), checked on the device session.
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

#if UNITY_ANDROID && !UNITY_EDITOR
    // Android: the share sheet. The Java plugin finds the files itself in the app's sessions folder (the folder is the one the
    // provider serves), so only the names go over.
    public sealed class AndroidSessionExport : ISessionExport
    {
        private const string PluginClass = "pt.tilestories.sessions.SessionShare";

        public bool Share(string folder, IReadOnlyList<string> fileNames)
        {
            try
            {
                var names = new string[fileNames.Count];
                for (int i = 0; i < names.Length; i++) names[i] = fileNames[i];
                using (var plugin = new AndroidJavaClass(PluginClass))
                    return plugin.CallStatic<bool>("share", AndroidApplication.currentActivity, names);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[Study] the share sheet did not open: " + e.Message);
                return false;
            }
        }
    }
#endif

    public static class SessionExports
    {
        // The export of this device: the share sheet on an Android build, the logging one in the Editor and on desktop
        public static ISessionExport Open() =>
#if UNITY_ANDROID && !UNITY_EDITOR
            new AndroidSessionExport();
#else
            new LogSessionExport();
#endif
    }
}
