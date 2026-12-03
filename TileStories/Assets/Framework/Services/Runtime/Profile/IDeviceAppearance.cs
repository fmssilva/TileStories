using System;
using UnityEngine;

namespace TileStories.Services
{
    // The device's own appearance, one port: light or dark, Reduce Motion, its text size as a text step, its language.
    // Android reads the system (AndroidDeviceAppearance); the Editor and the tests use the stand-in (a light, moving, medium
    // device with no language unless a test sets it: Play Mode opens in the wall's fallback). The profile's "phone" options resolve
    // through it (ProfileContext.PhoneMode, PhoneReduce, LanguageContext.Phone).
    public interface IDeviceAppearance
    {
        // "light" | "dark"
        string Mode { get; }
        bool ReduceMotion { get; }
        // The nearest text step to the device's font scale (s, m, l, xl)
        string TextStep { get; }
        // The phone's language as a BCP-47 tag ("pt-PT"); "" = none known
        string Language { get; }
    }

    // Plain values: the Editor's and the tests' device
    public sealed class StandInDeviceAppearance : IDeviceAppearance
    {
        public string Mode { get; set; } = DeviceAppearanceRule.Light;
        public bool ReduceMotion { get; set; }
        public string TextStep { get; set; } = TextStepRule.Medium;
        public string Language { get; set; } = "";
    }

    // Android: the configuration's night mode and font scale, and the system's animator scale (0 = "Remove animations").
    // A failed read is the light, moving, medium default: the app never stops for it.
    public sealed class AndroidDeviceAppearance : IDeviceAppearance
    {
        public string Mode => Read(config => DeviceAppearanceRule.ModeOf(config.Get<int>("uiMode")), DeviceAppearanceRule.Light);
        public string TextStep => Read(config => DeviceAppearanceRule.TextStepOf(config.Get<float>("fontScale")), TextStepRule.Medium);

        // java.util.Locale.getDefault().toLanguageTag(), read once per launch (the profile asks it at each resolve); a failed read is ""
        public string Language
        {
            get
            {
                if (_language != null) return _language;
                try
                {
                    using (var locale = new AndroidJavaClass("java.util.Locale"))
                    using (var current = locale.CallStatic<AndroidJavaObject>("getDefault"))
                        _language = current.Call<string>("toLanguageTag") ?? "";
                }
                catch (Exception)
                {
                    _language = "";
                }
                return _language;
            }
        }

        private string _language;

        public bool ReduceMotion
        {
            get
            {
                try
                {
                    using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                    using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                    using (var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
                    using (var global = new AndroidJavaClass("android.provider.Settings$Global"))
                        return DeviceAppearanceRule.ReducedAt(global.CallStatic<float>("getFloat", resolver, "animator_duration_scale", 1f));
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        // One value of the activity's configuration
        private static T Read<T>(Func<AndroidJavaObject, T> read, T fallback)
        {
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var resources = activity.Call<AndroidJavaObject>("getResources"))
                using (var config = resources.Call<AndroidJavaObject>("getConfiguration"))
                    return read(config);
            }
            catch (Exception)
            {
                return fallback;
            }
        }
    }
}
