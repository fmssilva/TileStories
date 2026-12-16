using System;
using System.Collections.Generic;
using TileStories.Card;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;
using TileStories.Media;

namespace TileStories.AppShell
{
    // The runtime's mutable statics and the one call that returns them to what a fresh domain holds (_6.0 section 6, the red team's P6).
    // The project enters Play Mode without a domain reload (Enter Play Mode Options), so a static outlives the Play Mode session -- and
    // the test -- that set it. Each owner keeps its own reset (it knows its fresh value); this table only lists them, with the members
    // each one resets, and StaticStateGuardTests fails on a mutable static that is neither listed here nor allow-listed there.
    // ResetAll drops event subscribers and session state: call it with no wall scene loaded (before a load), never
    // under a running wall. Nothing in the app calls it yet: the test fixtures that load the scene once per fixture will.
    public static class StaticState
    {
        // One owner's mutable statics (as its source declares them) and the call that returns them to a fresh start
        public readonly struct Entry
        {
            public readonly Type Owner;
            public readonly IReadOnlyList<string> Members;
            public readonly Action Reset;

            public Entry(Type owner, Action reset, params string[] members)
            {
                Owner = owner;
                Reset = reset;
                Members = members;
            }
        }

        // Every owner of visit or session state, with its reset
        public static readonly IReadOnlyList<Entry> Entries = new[]
        {
            // - a warn-once flag of the marker overlap resolver
            new Entry(typeof(MarkerOverlapResolver), MarkerOverlapResolver.ResetWarnings, "_warnedOnce"),
            // - what the visitor did: the selection, the zoom, the light / dark pick, a panorama following the sensor
            new Entry(typeof(SelectionEventBus), SelectionEventBus.ResetStaticState,
                "CurrentPoiId", "OnMarkerSelected", "OnSelectionCleared", "OnClusterSelected"),
            new Entry(typeof(ARZoomState), ARZoomState.ResetStaticState, "ZoomFactor"),
            new Entry(typeof(ThemeController), ThemeController.ResetStaticState, "Mode", "Theme", "Picks", "AppCells", "ThemeStyles", "Text", "Motion", "ReduceCut", "SunBright", "Format", "FormatChanged", "ModeChanged", "Marked", "Tables"),
            new Entry(typeof(DeviceAttitude), DeviceAttitude.ResetStaticState, "_users"),
            // - the app's design picks and cues, the action registry: applied from the wall's app/design.json, built at boot
            new Entry(typeof(UiCueService), UiCueService.ResetStaticState, "Settings", "Haptics", "Last", "_lastAt", "_source", "Clips"),
            // - the UI's motion player: the effects' driver and library (UiMotion plays through it)
            new Entry(typeof(UiEffects), UiEffects.ResetStaticState, "Driver", "_library"),
            new Entry(typeof(AppActions), AppActions.ResetStaticState, "Current"),
            new Entry(typeof(AppShowTargets), AppShowTargets.ResetStaticState, "Current"),
            new Entry(typeof(BrightLightReader), BrightLightReader.ResetStaticState, "_settings"),
            new Entry(typeof(TsNotice), TsNotice.ResetStaticState, "AppLook", "AppLookChanged"),
            new Entry(typeof(SubRowView), SubRowView.ResetStaticState, "AppLines", "AppWellLook", "AppPeriodLook", "AppEdgeLook"),
            new Entry(typeof(TsNavBar), TsNavBar.ResetStaticState, "AppHighlight", "AppHiLook", "AppDepth"),
            // - the kit options the App tab's look study sets (U-AT5; one theme-option mechanism in U-CL K10) and the keyboard-or-pointer
            //   reading of the focus ring (U-AT4: a ring for keys only)
            new Entry(typeof(TsTopBar), TsTopBar.ResetStaticState, "AppTitleWeight"),
            new Entry(typeof(TsChevron), TsChevron.ResetStaticState, "AppLook"),
            new Entry(typeof(TsParts), TsParts.ResetStaticState, "_keys"),
            // - the Live light's app picks (Live light, Aurora) and the Live surfaces' readings of Saving and Reduce Motion (a test may pin them)
            new Entry(typeof(TsLight), TsLight.ResetStaticState, "LiveLight", "Aurora", "Reduced", "Saving"),
            new Entry(typeof(TsVoiceRecorder), TsVoiceRecorder.ResetStaticState, "Saving"),
            // - the boxes the world's panels claim on the screen (their touches are theirs)
            new Entry(typeof(ScreenUIHit), ScreenUIHit.ResetStaticState, "Claims"),
            // - the screens' registries, the router and its port, the launch (its preset, its state, the screens' host)
            new Entry(typeof(AppScreens), AppScreens.ResetStaticState, "Current", "Router", "Views"),
            new Entry(typeof(ScreenRouter), ScreenRouter.ResetStaticState, "Current"),
            new Entry(typeof(AppLaunch), AppLaunch.ResetStaticState, "Preset"),
            // - the guide's voice: its notices' one listener (AppUnprompted)
            new Entry(typeof(TileStories.Guide.GuideVoiceService), TileStories.Guide.GuideVoiceService.ResetStaticState, "Notice"),
            new Entry(typeof(TileStories.Guide.GuideOptionsSheet), TileStories.Guide.GuideOptionsSheet.ResetStaticState, "KeyboardHeight"),
            new Entry(typeof(AppConsent), AppConsent.ResetStaticState, "MetricsOn", "StudyOn", "StudyAge", "MetricsAge", "AdaptationAuto"),
            new Entry(typeof(AppLaunchHost), AppLaunchHost.ResetStaticState, "_state", "_config", "_host", "_launched", "_settings", "_wall", "_hold", "_wasChild", "_privacy", "_asking", "_shown", "Finding", "OwnPhoto"),
            new Entry(typeof(CameraAccess), CameraAccess.ResetStaticState, "_port"),
            // - the study's session (composed at boot) and New visitor's listeners
            new Entry(typeof(AppMetrics), AppMetrics.ResetStaticState, "Session"),
            new Entry(typeof(TileStories.Feedback.AppFeedback), TileStories.Feedback.AppFeedback.ResetStaticState, "Surveys"),
            new Entry(typeof(AppFeedbackHost), AppFeedbackHost.ResetStaticState, "_app", "_wall", "_tours"),
            new Entry(typeof(VisitorReset), VisitorReset.ResetStaticState, "Done"),
            // - the visitor's profile service and the device's appearance port (composed at boot), the data it resolves from
            new Entry(typeof(AppProfile), AppProfile.ResetStaticState, "Service", "Device"),
            new Entry(typeof(AppProfileHost), AppProfileHost.ResetStaticState, "_design", "_profiles", "_langs"),
            // - the app's word table (composed at boot, the wall's wording at each scene load) and the framework's word files, read once
            new Entry(typeof(AppWords), AppWords.ResetStaticState, "_table", "_language", "_audience", "Changed"),
            new Entry(typeof(AppWordsHost), AppWordsHost.ResetStaticState, "_framework"),
            // - the network, the outbox, the visit pack, the phone's tier, the offline forms, the policy's record, the visit's clock and the unprompted slot host (composed at boot)
            new Entry(typeof(AppNetwork), AppNetwork.ResetStaticState, "Service", "Outbox", "LastSent"),
            new Entry(typeof(AppPacks), AppPacks.ResetStaticState, "Service"),
            new Entry(typeof(AppPacksHost), AppPacksHost.ResetStaticState, "_space"),
            new Entry(typeof(AppDevice), AppDevice.ResetStaticState, "_policy", "_hint", "_warmup", "_warmS", "State", "Warming", "WarmupMedianMs", "WarmupFrames", "Thermal", "LastFrameMs", "GuardSteps", "Changed"),
            new Entry(typeof(AppOfflineForms), AppOfflineForms.ResetStaticState, "Current"),
            new Entry(typeof(AppPolicyHost), AppPolicyHost.ResetStaticState, "_policy"),
            new Entry(typeof(AppVisit), AppVisit.ResetStaticState, "Clock"),
            // - Media's composition (AppMediaHost): the port's resolver, the card's files of a place and the show targets for links
            new Entry(typeof(MediaPort), MediaPort.ResetStaticState, "Resolve"),
            new Entry(typeof(TileStories.Media.MediaService), TileStories.Media.MediaService.ResetStaticState, "FilesOf", "Targets"),
            new Entry(typeof(AppUnprompted), AppUnprompted.ResetStaticState, "Host"),
            // - the item page's mount, the main screen's "a page covers it" read and the floating video (one per visit, set when they open)
            new Entry(typeof(MediaPageMount), MediaPageMount.ResetStaticState, "Current"),
            new Entry(typeof(MediaGalleryMount), MediaGalleryMount.ResetStaticState, "Current"),
            new Entry(typeof(MainScreenHost), MainScreenHost.ResetStaticState, "PageOver"),
            new Entry(typeof(TileStories.Media.FloatingVideo), TileStories.Media.FloatingVideo.ResetStaticState, "Current"),
            // - the Editor's voice stand-in and a warn-once flag
            new Entry(typeof(DebugTranscriber), DebugTranscriber.ResetStaticState, "EditorPhrase"),
            new Entry(typeof(VoiceActivityIndicatorView), VoiceActivityIndicatorView.ResetStaticState, "s_unknownStyleLogged"),
        };

        // Return every listed static to what a fresh domain holds
        public static void ResetAll()
        {
            foreach (var entry in Entries) entry.Reset();
        }
    }
}
