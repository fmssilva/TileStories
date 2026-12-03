using System;
using UnityEngine;

namespace TileStories.Services
{
    // Every TileStories log line, under one tag (_6.0 section 4.6; 20-code-quality 2.1).
    //   - Written through Debug.unityLogger with the tag "TileStories" (the Editor's console and Editor.log read "TileStories: ...").
    //   - On an Android player also through android.util.Log under the tag "TileStories", so `adb logcat -s TileStories` shows only
    //     ours (the line also appears under Unity's own tag). The Java class is looked up once (each line is one JNI call).
    //   - Info, Warn, Error: one-line summaries, always written. Detail: per-item lines behind their LogDomain (DevLog.Enabled, off by
    //     default: the Editor's TileStories > Detail Logs menu, the device's dev panel).
    // A raw Debug.Log( outside this file is counted by RawDebugLogRatchetTests (shrink-only).
    public static class TsLog
    {
        public const string Tag = "TileStories";

        // android.util.Log, looked up on the first line of an Android player (null when the lookup failed)
        private static readonly Lazy<AndroidJavaClass> Android = new Lazy<AndroidJavaClass>(Look);

        public static void Info(string message) => Write(LogType.Log, message);

        public static void Warn(string message) => Write(LogType.Warning, message);

        public static void Error(string message) => Write(LogType.Error, message);

        // A detail line when its domain is on (DevLog.Enabled); no stack trace, so a line stays one line in Editor.log
        public static void Detail(LogDomain domain, string message)
        {
            if (!DevLog.IsOn(domain)) return;
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}: {1}", Tag, message);
            ToAndroid(LogType.Log, message);
        }

        private static void Write(LogType type, string message)
        {
            Debug.unityLogger.Log(type, Tag, message);
            ToAndroid(type, message);
        }

        private static void ToAndroid(LogType type, string message)
        {
            if (Application.platform != RuntimePlatform.Android || Android.Value == null) return;
            string level = type == LogType.Error || type == LogType.Exception || type == LogType.Assert ? "e" : type == LogType.Warning ? "w" : "i";
            try { Android.Value.CallStatic<int>(level, Tag, message ?? ""); }
            catch (Exception) { }
        }

        private static AndroidJavaClass Look()
        {
            try { return new AndroidJavaClass("android.util.Log"); }
            catch (Exception) { return null; }
        }
    }
}
