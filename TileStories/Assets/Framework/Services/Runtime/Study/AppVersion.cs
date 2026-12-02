using UnityEngine;

namespace TileStories.Services
{
    // The app's version and build number, as every event and the dev panel carry them.
    // The version is Application.version; the build is Android's versionCode (set by the device build), 0 in the Editor and elsewhere.
    public static class AppVersion
    {
        public static string Version => Application.version;

        // The package's versionCode on Android; 0 where there is none
        public static int Build()
        {
            if (Application.platform != RuntimePlatform.Android) return 0;
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var packages = activity.Call<AndroidJavaObject>("getPackageManager"))
                using (var info = packages.Call<AndroidJavaObject>("getPackageInfo", activity.Call<string>("getPackageName"), 0))
                    return info.Get<int>("versionCode");
            }
            catch (AndroidJavaException)
            {
                return 0;
            }
        }
    }
}
