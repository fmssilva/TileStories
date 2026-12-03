using System;
using UnityEngine;

namespace TileStories.Services
{
    // The camera's permission as the phone holds it (Android's Permission.Camera; iOS's AVAuthorizationStatus): not asked yet, allowed, refused
    public enum CameraPermission
    {
        Ask,
        Allowed,
        Denied,
    }

    // The phone's camera permission, one port: its state now, its own request, the app's page in the phone's Settings.
    // Android asks through UnityEngine.Android.Permission and opens the app's details page by an intent (AndroidCameraPermission);
    // the Editor and the tests use the stand-in (Allowed in the Editor's own Play Mode; a test or the dev panel sets what it answers).
    // The camera's page asks only after its Allow (the flow is AppShell's AppLaunchHost); back from Settings arrives as the app's focus.
    public interface ICameraPermission
    {
        CameraPermission State { get; }
        // The phone's own request; answered: true when allowed (Android's "don't ask again" answers refused at once)
        void Ask(Action<bool> answered);
        // The phone's Settings, on this app's page
        void OpenSettings();
        // The phone stopped asking (Android's "don't ask again"): Try again opens the Settings instead
        bool StopsAsking { get; }
    }

    // Plain values: the Editor's and the tests' phone. Ask answers Answer (the request's stand-in); OpenSettings counts and does nothing
    public sealed class StandInCameraPermission : ICameraPermission
    {
        public CameraPermission State { get; set; } = CameraPermission.Allowed;
        // What the stand-in's request answers
        public bool Answer { get; set; } = true;
        // Asked and Settings opened, for a test
        public int Asked { get; private set; }
        public int SettingsOpened { get; private set; }
        public bool StopsAsking { get; set; }

        public void Ask(Action<bool> answered)
        {
            Asked++;
            State = Answer ? CameraPermission.Allowed : CameraPermission.Denied;
            answered?.Invoke(Answer);
        }

        public void OpenSettings() => SettingsOpened++;
    }

    // Android: the runtime permission (never asked: Ask; refused: Denied) and the app's details page in Settings
    public sealed class AndroidCameraPermission : ICameraPermission
    {
        private bool _refused;

        // Refused once and the phone gives no reason to ask again: it would answer refused at once
        public bool StopsAsking
        {
            get
            {
#if UNITY_ANDROID
                return _refused && !UnityEngine.Android.Permission.ShouldShowRequestPermissionRationale(UnityEngine.Android.Permission.Camera);
#else
                return false;
#endif
            }
        }

        public CameraPermission State
        {
            get
            {
#if UNITY_ANDROID
                if (UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera)) return CameraPermission.Allowed;
#endif
                return _refused ? CameraPermission.Denied : CameraPermission.Ask;
            }
        }

        public void Ask(Action<bool> answered)
        {
#if UNITY_ANDROID
            var callbacks = new UnityEngine.Android.PermissionCallbacks();
            callbacks.PermissionGranted += _ => { _refused = false; answered?.Invoke(true); };
            callbacks.PermissionDenied += _ => { _refused = true; answered?.Invoke(false); };
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Camera, callbacks);
#else
            answered?.Invoke(false);
#endif
        }

        public void OpenSettings()
        {
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var uri = new AndroidJavaClass("android.net.Uri"))
                using (var package = uri.CallStatic<AndroidJavaObject>("fromParts", "package", activity.Call<string>("getPackageName"), null))
                using (var intent = new AndroidJavaObject("android.content.Intent", "android.settings.APPLICATION_DETAILS_SETTINGS", package))
                    activity.Call("startActivity", intent);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Camera] the phone's Settings did not open: " + e.Message);
            }
        }
    }

    // The app's camera permission port (composed at boot; the stand-in until then)
    public static class CameraAccess
    {
        private static ICameraPermission _port;

        public static ICameraPermission Port
        {
            get => _port ?? (_port = Application.platform == RuntimePlatform.Android ? new AndroidCameraPermission() : (ICameraPermission)new StandInCameraPermission());
            set => _port = value;
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => _port = null;
    }
}
