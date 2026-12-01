using UnityEngine;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's composition at start, before the first scene: the haptics port (Nice Vibrations on a device, the null port in the
    // Editor, so no Play Mode session or test buzzes) and the app's one action registry (AppActions.Boot).
    public static class AppBoot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Start()
        {
            UiCueService.Haptics = Application.isEditor ? new NullHaptics() : (IHaptics)new NiceVibrationsHaptics();
            AppActions.Boot();
        }
    }
}
