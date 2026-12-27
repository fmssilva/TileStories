// The runtime's mutable statics and the one call that resets them all.
// What a fresh domain holds (_6.0 section 6, the red team's P6): Play Mode starts without a domain reload, so a static outlives the
// test that set it. Each owner keeps its own reset (it knows its fresh value); this table only lists them, with the members
using System;
using System.Collections.Generic;
using TileStories.Card;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;
using TileStories.Media;

namespace TileStories.AppShell
{
    public static class StaticState
    {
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

        public static readonly IReadOnlyList<Entry> Entries = new[]
        {
            new Entry(typeof(MarkerOverlapResolver), MarkerOverlapResolver.ResetWarnings, "_warnedOnce"),
            new Entry(typeof(SelectionEventBus), SelectionEventBus.ResetStaticState,
                "CurrentPoiId", "OnMarkerSelected", "OnSelectionCleared", "OnClusterSelected"),
            new Entry(typeof(ThemeController), ThemeController.ResetStaticState, "Mode", "Theme", "Picks", "AppCells", "ThemeStyles", "Text", "Motion", "ReduceCut", "SunBright", "Format", "PartPicks", "PartOptionsChanged", "FormatChanged", "ModeChanged", "MotionChanged", "Marked", "Tables", "IconColours", "_iconDefaults", "IconColourChanged", "IconLabels", "IconLabelsOn", "IconLabelsChanged"),
            new Entry(typeof(DeviceAttitude), DeviceAttitude.ResetStaticState, "_users"),
            new Entry(typeof(ButtonStates), ButtonStates.ResetStaticState, "Restyled"),
            new Entry(typeof(UiCueService), UiCueService.ResetStaticState, "Settings", "Haptics", "Last", "_lastAt", "_source", "Clips"),
            new Entry(typeof(UiEffects), UiEffects.ResetStaticState, "Driver", "_library", "ByTheme"),
            new Entry(typeof(AppActions), AppActions.ResetStaticState, "Current"),
            new Entry(typeof(AppShowTargets), AppShowTargets.ResetStaticState, "Current"),
            new Entry(typeof(BrightLightReader), BrightLightReader.ResetStaticState, "_settings"),
            new Entry(typeof(TsParts), TsParts.ResetStaticState, "_keys"),
            new Entry(typeof(TsLight), TsLight.ResetStaticState, "Reduced", "Saving"),
            new Entry(typeof(TsVoiceRecorder), TsVoiceRecorder.ResetStaticState, "Saving"),
            new Entry(typeof(ScreenUIHit), ScreenUIHit.ResetStaticState, "Claims"),
            new Entry(typeof(AppScreens), AppScreens.ResetStaticState, "Current", "Router", "Views"),
            new Entry(typeof(ScreenRouter), ScreenRouter.ResetStaticState, "Current"),
            new Entry(typeof(WorldStage), WorldStage.ResetStaticState, "Current"),
            new Entry(typeof(PathPage), PathPage.ResetStaticState, "_live", "Replaying", "_attached"),
            new Entry(typeof(CardPath), CardPath.ResetStaticState, "_attached"),
            new Entry(typeof(AppLaunch), AppLaunch.ResetStaticState, "Preset"),
            new Entry(typeof(TileStories.Guide.GuideVoiceService), TileStories.Guide.GuideVoiceService.ResetStaticState, "Notice"),
            new Entry(typeof(TileStories.Guide.GuideOptionsSheet), TileStories.Guide.GuideOptionsSheet.ResetStaticState, "KeyboardHeight"),
            new Entry(typeof(AppConsent), AppConsent.ResetStaticState, "MetricsOn", "StudyOn", "StudyAge", "MetricsAge", "AdaptationAuto"),
            new Entry(typeof(AppLaunchHost), AppLaunchHost.ResetStaticState, "_state", "_config", "_host", "_launched", "_settings", "_wall", "_hold", "_wasChild", "_privacy", "_asking", "_shown", "Finding", "OwnPhoto"),
            new Entry(typeof(CameraAccess), CameraAccess.ResetStaticState, "_port"),
            new Entry(typeof(AppMetrics), AppMetrics.ResetStaticState, "Session"),
            new Entry(typeof(TileStories.Feedback.AppFeedback), TileStories.Feedback.AppFeedback.ResetStaticState, "Surveys"),
            new Entry(typeof(AppFeedbackHost), AppFeedbackHost.ResetStaticState, "_app", "_wall", "_tours"),
            new Entry(typeof(VisitorReset), VisitorReset.ResetStaticState, "Done"),
            new Entry(typeof(AppSettings), AppSettingsKeys.Compose, "_service"),
            new Entry(typeof(AppProfile), AppProfile.ResetStaticState, "Service", "Device"),
            new Entry(typeof(AppProfileHost), AppProfileHost.ResetStaticState, "_design", "_profiles", "_langs"),
            new Entry(typeof(AppWords), AppWords.ResetStaticState, "_table", "_language", "_audience", "Changed"),
            new Entry(typeof(AppWordsHost), AppWordsHost.ResetStaticState, "_framework"),
            new Entry(typeof(AppNetwork), AppNetwork.ResetStaticState, "Service", "Outbox", "LastSent"),
            new Entry(typeof(AppPacks), AppPacks.ResetStaticState, "Service"),
            new Entry(typeof(AppPacksHost), AppPacksHost.ResetStaticState, "_space"),
            new Entry(typeof(AppDevice), AppDevice.ResetStaticState, "_policy", "_hint", "_warmup", "_warmS", "State", "Warming", "WarmupMedianMs", "WarmupFrames", "Thermal", "LastFrameMs", "GuardSteps", "Changed"),
            new Entry(typeof(AppOfflineForms), AppOfflineForms.ResetStaticState, "Current"),
            new Entry(typeof(AppPolicyHost), AppPolicyHost.ResetStaticState, "_policy"),
            new Entry(typeof(AppVisit), AppVisit.ResetStaticState, "Clock"),
            new Entry(typeof(MediaPort), MediaPort.ResetStaticState, "Resolve"),
            new Entry(typeof(TileStories.Media.MediaService), TileStories.Media.MediaService.ResetStaticState, "FilesOf", "Targets"),
            new Entry(typeof(AppUnprompted), AppUnprompted.ResetStaticState, "Host", "GuideSpeaking"),
            new Entry(typeof(MediaPageMount), MediaPageMount.ResetStaticState, "Current"),
            new Entry(typeof(MediaGalleryMount), MediaGalleryMount.ResetStaticState, "Current"),
            new Entry(typeof(MainScreenHost), MainScreenHost.ResetStaticState, "PageOver"),
            new Entry(typeof(TileStories.Media.FloatingVideo), TileStories.Media.FloatingVideo.ResetStaticState, "Current"),
            new Entry(typeof(DebugTranscriber), DebugTranscriber.ResetStaticState, "EditorPhrase"),
            new Entry(typeof(VoiceActivityIndicatorView), VoiceActivityIndicatorView.ResetStaticState, "s_unknownStyleLogged"),
            new Entry(typeof(AppGlassHost), AppGlassHost.ResetStaticState, "Source", "LastRenderMs", "Renders", "_flat", "_frames", "_grade", "_world"),
            new Entry(typeof(TsGlassSource), TsGlassSource.ResetStaticState, "_app", "AppChanged"),
            new Entry(typeof(Helpers), Helpers.ResetStaticState, "Shown", "RunLength", "EdgeLight", "FigureSize", "SnapForm", "GoalForm"),
            new Entry(typeof(WorldPiece), WorldPiece.ResetStaticState, "_open", "ScreenReader"),
        };

        public static void ResetAll()
        {
            foreach (var entry in Entries) entry.Reset();
        }
    }
}
