using UnityEngine;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's visit pack, composed at boot with its source and free space.
    // The app's visit pack: composed at boot over the device's free space, its source picked, the policy's inputs handed in.
    // The visit pack's composition (as AppNetworkHost): PackService over the visitor's packs slice, the device's free space (StatFs on
    // Android, the drive in the Editor) and its source: every medium installed (the January build: the pack on the phone, nothing
    // offered), or the stand-in download while the dev panel's switch is on in a development build (Debug.isDebugBuild; the Editor counts
    // as one). The switch is the running app's, never stored in data. AppNetworkHost ticks the service each frame.
    public static class AppPacksHost
    {
        private static DeviceFreeSpace _space;

        // The device's free space (the dev panel sets its stand-in)
        public static DeviceFreeSpace Space => _space;

        // The dev panel's stand-in download is on
        public static bool StandInOn => AppPacks.Service != null && AppPacks.Service.Source is StandInPackSource;

        // Compose the app's visit pack (AppBoot): installed, the policy's inputs applied
        public static void Compose()
        {
            _space = new DeviceFreeSpace(() => DeviceStateStore.Root);
            AppPacks.Service = new PackService(new InstalledPackSource(), null, _space);
            AppPolicyHost.Apply();
        }

        // The dev panel's switch: the stand-in download (a development build only; a release build keeps every medium installed)
        public static void StandIn(bool on)
        {
            var service = AppPacks.Service;
            if (service == null || on == StandInOn) return;
            service.Source = on && Debug.isDebugBuild ? new StandInPackSource() : (IPackSource)new InstalledPackSource();
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => _space = null;
    }
}
