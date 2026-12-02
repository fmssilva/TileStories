using System.IO;
using UnityEngine;
using UnityEngine.CrashReportHandler;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Starts the app's crash reports on a device, once per process (the device build, _6.8 kit decision 3).
    // One consent covers metrics and crash reports, and a development build on the developer's own device always reports. AppBoot
    // calls Start with the composed session: the stored answer decides now, and a Yes given later starts the recorder then.
    // Never in the Editor: a Play Mode session or a test run writes no report file.
    public static class AppDiagnosticsBoot
    {
        private const string HostName = "AppDiagnostics";

        // The build's crash-report switch: a build made with the TILESTORIES_NO_CRASH_REPORTS define turns them off
#if TILESTORIES_NO_CRASH_REPORTS
        private const bool CrashReportsOn = false;
#else
        private const bool CrashReportsOn = true;
#endif

        // Whether crash reports may be recorded: the build's switch, then a development build or the visitor's Yes
        public static bool Allowed(ConsentAnswer answer, bool developmentBuild) =>
            ConsentRule.MaySend(SendKind.CrashReport, answer, metricsOn: true, crashReportsOn: CrashReportsOn, developmentBuild: developmentBuild);

        // Start now when the stored answer allows it, else at the consent's Yes
        public static void Start(StudySession session)
        {
            if (Application.isEditor || session == null) return;
            if (TryStart(session.Consent)) return;
            session.Answered += answer => TryStart(answer);
        }

        private static bool TryStart(ConsentAnswer answer)
        {
            if (GameObject.Find(HostName) != null) return true;
            bool allowed = Allowed(answer, Debug.isDebugBuild);
            // - Unity's own capture uploads only once the project is linked to Unity Cloud Diagnostics; the local file works today
            CrashReportHandler.enableCaptureExceptions = allowed;
            if (!allowed) return false;

            var host = new GameObject(HostName);
            Object.DontDestroyOnLoad(host);
            var recorder = host.AddComponent<CrashReportRecorder>();
            recorder.Begin(Path.Combine(Application.persistentDataPath, CrashReportRule.FolderName));
            Debug.Log("[Diagnostics] crash reports on -> " + recorder.FilePath);
            return true;
        }
    }
}
