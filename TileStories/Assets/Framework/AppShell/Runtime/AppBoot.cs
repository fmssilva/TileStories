using UnityEngine;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The app's composition at start, before the first scene: the haptics port (Nice Vibrations on a device, the null port in the
    // Editor, so no Play Mode session or test buzzes), the app's one action registry (AppActions.Boot) and show-target registry (AppShowTargets.Boot), the screens' registries and the router (AppScreens.Boot), the launch (AppLaunchHost.Boot), the format host on the app's object and the visitor's store
    // (AppSaveSlices.ComposeStore: the slice files of every domain's registered slices), then the study's session (AppStudy.Compose),
    // the visitor's profile service (AppProfileHost.Compose), the app's words (AppWordsHost.Compose), the offline forms, the network
    // and its outbox, the visit pack, the policy's reader, the wall's site to its time (GeoSiteHost), the visit's clock and the unprompted slot host, its sampler, network host, the phone's tier and system notices' host on the app's own object (frame perf, app
    // error; the reachability) and the crash reports, which read the stored consent.
    public static class AppBoot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Start()
        {
            UiCueService.Haptics = Application.isEditor ? new NullHaptics() : (IHaptics)new NiceVibrationsHaptics();
            AppActions.Boot();
            AppShowTargets.Boot();
            AppScreens.Boot();
            AppLaunchHost.Boot();
            AppSaveSlices.ComposeStore();
            AppStudy.Compose();
            AppProfileHost.Compose();
            AppWordsHost.Compose();
            AppOfflineForms.Compose();
            AppNetworkHost.Compose();
            AppPacksHost.Compose();
            AppPolicyHost.Boot();
            TileStories.Geo.GeoSiteHost.Boot();
            AppVisitHost.Compose();
            AppMediaHost.Compose();
            AppUnprompted.Compose();
            var study = new GameObject("AppStudy");
            Object.DontDestroyOnLoad(study);
            study.AddComponent<StudySampler>();
            study.AddComponent<AppFormatHost>();
            study.AddComponent<AppNetworkHost>();
            study.AddComponent<AppDeviceHost>();
            study.AddComponent<AppNoticesHost>();
            study.AddComponent<MainScreenHost>();
            AppDiagnosticsBoot.Start(AppMetrics.Session);
        }
    }
}
