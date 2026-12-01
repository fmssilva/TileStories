using System.IO;
using UnityEngine;
using UnityEngine.CrashReportHandler;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Starts the app's crash reports on a device, once per process, before the first scene (the device build, _6.8 kit decision 3):
    // one consent covers metrics and crash reports, and a development build on the developer's own device always reports.
    // The consent itself is M2's (Feedback); until it exists no visitor has said Yes, so a release build reports nothing.
    // Never in the Editor: a Play Mode session or a test run writes no report file.
    public static class AppDiagnosticsBoot
    {
        // The build's crash-report switch: a build made with the TILESTORIES_NO_CRASH_REPORTS define turns them off
#if TILESTORIES_NO_CRASH_REPORTS
        private const bool CrashReportsOn = false;
#else
        private const bool CrashReportsOn = true;
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void StartOnDevice()
        {
            if (Application.isEditor) return;

            bool allowed = ConsentRule.MaySend(SendKind.CrashReport, ConsentAnswer.Unasked, metricsOn: true,
                crashReportsOn: CrashReportsOn, developmentBuild: Debug.isDebugBuild);
            // - Unity's own capture uploads only once the project is linked to Unity Cloud Diagnostics; the local file works today
            CrashReportHandler.enableCaptureExceptions = allowed;
            if (!allowed) return;

            var host = new GameObject("AppDiagnostics");
            Object.DontDestroyOnLoad(host);
            var recorder = host.AddComponent<CrashReportRecorder>();
            recorder.Begin(Path.Combine(Application.persistentDataPath, CrashReportRule.FolderName));
            Debug.Log("[Diagnostics] crash reports on -> " + recorder.FilePath);
        }
    }
}
