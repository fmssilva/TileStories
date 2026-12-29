// Lays the Lab's theme table (LabExport/theme.json) into the ThemeAsset.
// Every token, knob option, cut set, style and material.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Editor
{
    public static class ThemeTableImport
    {
        public const string AssetPath = "Assets/Framework/Services/Runtime/Resources/TileStories/Themes/Theme.default.asset";

        [MenuItem("TileStories/Theme/Import the Lab's theme")]
        public static void ImportShipped()
        {
            var asset = AssetDatabase.LoadAssetAtPath<ThemeAsset>(AssetPath) ?? throw new InvalidOperationException("no theme asset at " + AssetPath);
            Apply(asset, LabThemeJson.Load().Table);
            AssetDatabase.SaveAssetIfDirty(asset);
            ThemeUssGenerator.Write(asset);
            TsLog.Info("[Theme] imported " + LabThemeJson.ThemePath + " into " + AssetPath + " and regenerated its stylesheet");
        }

        public static readonly (string mode, string token, string value, string reason)[] UnityKeeps =
        {
            ("dark", "--ts-surface-2", "#26231F", "the Lab's #302D28 fails Unity's linear-light contrast audit (ThemeContrastTests): --ts-line 4.40, " +
                "status-3 4.47, status-4 4.18 under 4.5; --ts-wrong 6.80 under 7; --ts-ink-2 APCA 74.6 under 75"),
            ("light", "--ts-family-about-text", "#013A3D", GroupColours),
            ("light", "--ts-family-about-light", "#0FB8C7@0.549019635", GroupColours),
            ("light", "--ts-family-about-light-2", "#8ADAFF@0.4509804", GroupColours),
            ("dark", "--ts-family-about-text", "#AFDFE1", GroupColours),
            ("dark", "--ts-family-about-light", "#0FB8C7@0.419607848", GroupColours),
            ("dark", "--ts-family-about-light-2", "#8ADAFF@0.298039228", GroupColours),
            ("light", "--ts-family-media-text", "#00336A", GroupColours),
            ("light", "--ts-family-media-light", "#427EDC@0.549019635", GroupColours),
            ("light", "--ts-family-media-light-2", "#6DC8E5@0.4509804", GroupColours),
            ("dark", "--ts-family-media-text", "#C3D9F5", GroupColours),
            ("dark", "--ts-family-media-light", "#427EDC@0.419607848", GroupColours),
            ("dark", "--ts-family-media-light-2", "#6DC8E5@0.298039228", GroupColours),
            ("light", "--ts-family-stories-text", "#4A2C18", GroupColours),
            ("light", "--ts-family-stories-light", "#D14F45@0.549019635", GroupColours),
            ("light", "--ts-family-stories-light-2", "#DF9E53@0.4509804", GroupColours),
            ("dark", "--ts-family-stories-text", "#DDD6C5", GroupColours),
            ("dark", "--ts-family-stories-light", "#D14F45@0.419607848", GroupColours),
            ("dark", "--ts-family-stories-light-2", "#DF9E53@0.298039228", GroupColours),
            ("light", "--ts-family-play-text", "#691109", GroupColours),
            ("light", "--ts-family-play-light", "#DE5E49@0.549019635", GroupColours),
            ("light", "--ts-family-play-light-2", "#F1A95B@0.4509804", GroupColours),
            ("dark", "--ts-family-play-text", "#F7CDCD", GroupColours),
            ("dark", "--ts-family-play-light", "#DE5E49@0.419607848", GroupColours),
            ("dark", "--ts-family-play-light-2", "#F1A95B@0.298039228", GroupColours),
            ("light", "--ts-family-visit-text", "#033D0C", GroupColours),
            ("light", "--ts-family-visit-light", "#3F9332@0.549019635", GroupColours),
            ("light", "--ts-family-visit-light-2", "#68BF80@0.4509804", GroupColours),
            ("dark", "--ts-family-visit-text", "#B6E2B6", GroupColours),
            ("dark", "--ts-family-visit-light", "#3F9332@0.419607848", GroupColours),
            ("dark", "--ts-family-visit-light-2", "#68BF80@0.298039228", GroupColours),
            ("light", "--ts-family-guides", "#0B539F", GroupColours),
            ("light", "--ts-family-guides-text", "#00336A", GroupColours),
            ("light", "--ts-family-guides-light", "#427EDC@0.549019635", GroupColours),
            ("light", "--ts-family-guides-light-2", "#6DC8E5@0.4509804", GroupColours),
            ("dark", "--ts-family-guides", "#9BC6FD", GroupColours),
            ("dark", "--ts-family-guides-text", "#C3D9F5", GroupColours),
            ("dark", "--ts-family-guides-light", "#427EDC@0.419607848", GroupColours),
            ("dark", "--ts-family-guides-light-2", "#6DC8E5@0.298039228", GroupColours),
            ("light", "--ts-family-ar", "#0B539F", GroupColours),
            ("light", "--ts-family-ar-text", "#00336A", GroupColours),
            ("light", "--ts-family-ar-light", "#427EDC@0.549019635", GroupColours),
            ("light", "--ts-family-ar-light-2", "#6DC8E5@0.4509804", GroupColours),
            ("dark", "--ts-family-ar", "#9BC6FD", GroupColours),
            ("dark", "--ts-family-ar-text", "#C3D9F5", GroupColours),
            ("dark", "--ts-family-ar-light", "#427EDC@0.419607848", GroupColours),
            ("dark", "--ts-family-ar-light-2", "#6DC8E5@0.298039228", GroupColours),
            ("light", "--ts-family-community", "#A31E12", GroupColours),
            ("light", "--ts-family-community-text", "#691109", GroupColours),
            ("light", "--ts-family-community-light", "#DE5E49@0.549019635", GroupColours),
            ("light", "--ts-family-community-light-2", "#F1A95B@0.4509804", GroupColours),
            ("dark", "--ts-family-community", "#FEADAE", GroupColours),
            ("dark", "--ts-family-community-text", "#F7CDCD", GroupColours),
            ("dark", "--ts-family-community-light", "#DE5E49@0.419607848", GroupColours),
            ("dark", "--ts-family-community-light-2", "#F1A95B@0.298039228", GroupColours),
            ("", "--ts-subrow-close", "26px", "AT-79 (DC-94) the Sub-row close at 26 pt (d06), over the Lab's 28"),
        };

        private const string CardSheetGlass = "the card's closed section sheets are their family's glass (SectionSheets, D8); the Lab retired the family " +
            "glass with V7a: out when the card's restyle moves the sheets onto a material";
        private const string AnimateFamily = "MD-623 + AT-66: the Animate family in its group colour (magenta); its variants by the rule of GroupColours";
        private const string GroupColours = "AT-66 (AT-63, the AT2 study): the bar groups' colours; ar and guides take media's, community play's; -text same hue at today's "
            + "contrast (12.45:1 light, 10.77:1 dark), -light/-light-2/-glass keep their offset from the base's hue";
        private const string OnWallMark = "U-AT5 study input: the words on the wall's gold (the In place chip): 9:1 in every look; gold on gold was 1:1 in the dark looks";
        private const string MinimapDotEdge = "U-AT2 (AT-51) the minimap dot's dark edge, the search sheet's last literal colour (SearchUI.uss): the same in every look";
        private const string MediaStage = "MD-679 the 3D and 360 tiles' stage: light beige in every look, as the mockup (md-01, ly_gal_s_pd/yd)";
        public static readonly (string style, string knob, string option, string reason)[] UnityPicks =
        {
            ("balloons", "wobble", "neat", "AT-113 (AT-64/72): Playful's line is one smooth closed line, only its width varies; the Lab still picks sketchy"),
        };
        public static IEnumerable<KeyValuePair<string, string>> OwnPicks(string style, IReadOnlyDictionary<string, string> own) =>
            own.Select(kv => UnityPicks.FirstOrDefault(p => p.style == style && p.knob == kv.Key) is var pick && pick.knob != null ? new KeyValuePair<string, string>(kv.Key, pick.option) : kv);
        public static TokenKind KindOf(string value) => value != null && value.EndsWith("px") ? TokenKind.Lengths : TokenKind.Colours;
        public static readonly (string mode, string token, string value, string reason)[] UnityAdds =
        {
            ("light", "--ts-family-meta-glass", "#DFDAD0@0.55", CardSheetGlass),
            ("dark", "--ts-family-meta-glass", "#282621@0.7", CardSheetGlass),
            ("light", "--ts-family-about-glass", "#BFE6F0@0.55", CardSheetGlass),
            ("dark", "--ts-family-about-glass", "#0E2F30@0.7", CardSheetGlass),
            ("light", "--ts-family-media-glass", "#CED7E5@0.55", CardSheetGlass),
            ("dark", "--ts-family-media-glass", "#1B2332@0.7", CardSheetGlass),
            ("light", "--ts-family-guides-glass", "#CED7E5@0.55", CardSheetGlass),
            ("dark", "--ts-family-guides-glass", "#1B2332@0.7", CardSheetGlass),
            ("light", "--ts-family-stories-glass", "#EAD0C6@0.55", CardSheetGlass),
            ("dark", "--ts-family-stories-glass", "#2E1F0C@0.7", CardSheetGlass),
            ("light", "--ts-family-ar-glass", "#CED7E5@0.55", CardSheetGlass),
            ("dark", "--ts-family-ar-glass", "#1B2332@0.7", CardSheetGlass),
            ("light", "--ts-family-play-glass", "#EFD0C5@0.55", CardSheetGlass),
            ("dark", "--ts-family-play-glass", "#351C1D@0.7", CardSheetGlass),
            ("light", "--ts-family-visit-glass", "#C9DBD0@0.55", CardSheetGlass),
            ("dark", "--ts-family-visit-glass", "#182719@0.7", CardSheetGlass),
            ("light", "--ts-family-community-glass", "#EFD0C5@0.55", CardSheetGlass),
            ("dark", "--ts-family-community-glass", "#351C1D@0.7", CardSheetGlass),
            ("light", "--ts-family-navigation-glass", "#DDDEC2@0.55", CardSheetGlass),
            ("dark", "--ts-family-navigation-glass", "#262915@0.7", CardSheetGlass),
            ("light", "--ts-family-animate", "#8C2B7C", AnimateFamily),
            ("dark", "--ts-family-animate", "#FFA6EB", AnimateFamily),
            ("light", "--ts-family-animate-ink", "#FFFFFF", AnimateFamily),
            ("dark", "--ts-family-animate-ink", "#14110D", AnimateFamily),
            ("light", "--ts-family-animate-text", "#581A4E", AnimateFamily),
            ("dark", "--ts-family-animate-text", "#F3CBE8", AnimateFamily),
            ("light", "--ts-family-animate-light", "#C261AB@0.549019635", AnimateFamily),
            ("dark", "--ts-family-animate-light", "#C261AB@0.419607848", AnimateFamily),
            ("light", "--ts-family-animate-light-2", "#FA989F@0.4509804", AnimateFamily),
            ("dark", "--ts-family-animate-light-2", "#FA989F@0.298039228", AnimateFamily),
            ("light", "--ts-family-animate-sweep", "#FFFFFF", AnimateFamily),
            ("dark", "--ts-family-animate-sweep", "#E7AB5D@0.4509804", AnimateFamily),
            ("light", "--ts-family-animate-glass", "#E5CED6@0.55", AnimateFamily),
            ("dark", "--ts-family-animate-glass", "#2B1D27@0.7", AnimateFamily),
            ("light", "--ts-media-stage", "#E2DACD", MediaStage),
            ("dark", "--ts-media-stage", "#CEC6B9", MediaStage),
            ("light", "--ts-on-wall-mark", "#2A1800", OnWallMark),
            ("dark", "--ts-on-wall-mark", "#2A1800", OnWallMark),
            ("light", "--ts-minimap-dot-edge", "#000000@0.6", MinimapDotEdge),
            ("dark", "--ts-minimap-dot-edge", "#000000@0.6", MinimapDotEdge),
            ("", "--ts-best-of-height", "212px", "MD-676 the card's Best of mosaic (md-25): its height, the big tile beside two of 102 pt and a gap of 8"),
            ("", "--ts-wow-height", "150px", "MD-142 the wow block's one wide tile (ly_best_c2)"),
            ("", "--ts-subrow-dot-chosen", "30px", "MD-680 the chosen point disc of the periods (md-22: ~30 pt, print over MD-185's 22)"),
            ("", "--ts-field-open-halo", "4px", "AT-100 the open Field button's halo (md-22): a crisp band this wide in --ts-accent-ring, no blur, no drop"),
            ("", "--ts-button-pad", "20px", "AT-106 the M pill's sides (md-17: See the palace's N + Back on one 390 pt row)"),
        };

        public static readonly string[] KitTokens =
        {
            "--ts-scrub-band", "--ts-scrub-clear", "--ts-progress-time-names", "--ts-progress-time-knob", "--ts-progress-time-mark",
            "--ts-media-tile-wide-row", "--ts-media-tile-wide-cover", "--ts-compare-line", "--ts-navbar-pad", "--ts-navbar-icon",
            "--ts-navbar-disc-icon-raised", "--ts-navbar-disc-icon-filled", "--ts-subrow-close-lift", "--ts-scroll-close-lift",
            "--ts-subrow-kind-gap", "--ts-subrow-kind-side", "--ts-subrow-head-halo-room", "--ts-subrow-head-halo-pull",
            "--ts-navbar-height-compact", "--ts-navbar-inset", "--ts-navbar-float-gap", "--ts-navbar-room", "--ts-navbar-bump-half",
            "--ts-navbar-raised-radius", "--ts-navbar-cradle-gap", "--ts-navbar-disc-filled", "--ts-navbar-stroke", "--ts-icon-stroke-bold",
            "--ts-navbar-disc-stroke", "--ts-subrow-close-alpha", "--ts-illustration-tile", "--ts-illustration-gap", "--ts-illustration-grid",
            "--ts-illustration-hole-at", "--ts-illustration-disc", "--ts-illustration-ring-1", "--ts-illustration-ring-2",
            "--ts-illustration-ring-3", "--ts-illustration-ring-1-line", "--ts-illustration-ring-line", "--ts-itembar-thumb",
            "--ts-itembar-thumb-radius", "--ts-itembar-gap", "--ts-itembar-ring", "--ts-itembar-ring-gap", "--ts-point-marker",
            "--ts-point-marker-radius", "--ts-point-marker-ring", "--ts-point-marker-badge", "--ts-point-marker-badge-radius",
            "--ts-point-marker-badge-icon", "--ts-point-marker-badge-shift", "--ts-itembar-thumb-step", "--ts-itembar-swipe",
            "--ts-chevron-secondary-alpha", "--ts-chevron-breath", "--ts-chevron-stroke-bold", "--ts-chevron-light-alpha", "--ts-dock-grab-zone", "--ts-dock-head-gap", "--ts-dock-grabber-height", "--ts-dock-progress",
            "--ts-timeline-now", "--ts-timeline-cell", "--ts-timeline-rail", "--ts-timeline-marker", "--ts-timeline-ring-top",
            "--ts-timeline-rail-left", "--ts-timeline-tag", "--ts-timeline-now-at", "--ts-timeline-dash-step",
            "--ts-timeline-dash-gap-step", "--ts-timeline-dash-width", "--ts-demo-arc-line", "--ts-demo-arc-dash", "--ts-demo-arc-gap",
            "--ts-navbar-hi-grow", "--ts-panelbar-fade-from", "--ts-itembar-inset", "--ts-itembar-float-gap", "--ts-chevron-tab-alpha",
            "--ts-eyebrow-caps", "--ts-press-scale", "--ts-press-scale-avatar", "--ts-press-scale-soft", "--ts-press-scale-tile", "--ts-cta-scale",
            "--ts-cta-scale-disc", "--ts-cta-lift", "--ts-dot-beat-scale", "--ts-backdrop-far-scale", "--ts-tilt-celebrate", "--ts-tilt-frame",
            "--ts-tilt-tape", "--ts-tape-stretch", "--ts-tilt-hill", "--ts-tilt-tile-odd", "--ts-tilt-tile-even", "--ts-illustration-fly-x",
            "--ts-illustration-fly-y", "--ts-illustration-fly-turn", "--ts-illustration-ring-1-alpha", "--ts-illustration-ring-2-alpha",
            "--ts-illustration-ring-3-alpha", "--ts-media-fill-blur", "--ts-text-halo-drop", "--ts-text-halo-blur", "--ts-text-halo-close-width",
            "--ts-avatar-icon-ink", "--ts-size-row-thumb"
        };

        public static readonly string[] K9bTokens =
        {
            "--ts-chosen-blur-alpha", "--ts-chosen-blur-size", "--ts-chosen-blur-down",
            "--ts-glow-rim", "--ts-glow-rim-a", "--ts-glow-drop-1", "--ts-glow-drop-1-a", "--ts-glow-drop-2", "--ts-glow-drop-2-a",
            "--ts-avatar-badge-face-voice", "--ts-avatar-badge-min", "--ts-avatar-badge-out", "--ts-avatar-badge-out-ink", "--ts-avatar-badge-out-star-share",
            "--ts-avatar-badge-ring-rest", "--ts-avatar-badge-ring-voice", "--ts-avatar-badge-share", "--ts-avatar-badge-think-arc", "--ts-avatar-l",
            "--ts-avatar-m", "--ts-avatar-paused-face", "--ts-avatar-ring-gap", "--ts-avatar-ripple-far-alpha", "--ts-avatar-ripple-in",
            "--ts-avatar-ripple-near-alpha", "--ts-avatar-ripple-out", "--ts-avatar-s", "--ts-avatar-track-alpha", "--ts-avatar-voice-halo",
            "--ts-balloon-band-stroke", "--ts-balloon-halo", "--ts-balloon-tail-deep", "--ts-balloon-tail-stroke", "--ts-balloon-tape-along",
            "--ts-balloon-tape-h", "--ts-balloon-tape-min-w", "--ts-balloon-tape-pad", "--ts-balloon-tape-tail", "--ts-balloon-tape-tilt-share",
            "--ts-balloon-tape-wave", "--ts-comet-glow-alpha", "--ts-comet-glow-width", "--ts-comet-head-soft",
            "--ts-comet-tail-share", "--ts-comet-tail-thin", "--ts-demo-hand-edge-share", "--ts-demo-hand-lift", "--ts-demo-hand-opacity",
            "--ts-demo-hand-pill-bob", "--ts-demo-hand-pill-h", "--ts-demo-hand-pill-high", "--ts-demo-hand-pill-line", "--ts-demo-hand-pill-low",
            "--ts-demo-hand-pill-w", "--ts-demo-hand-press-scale", "--ts-demo-hand-ring", "--ts-demo-hand-ring-opacity", "--ts-demo-hand-ripple",
            "--ts-demo-hand-ripple-edge-share", "--ts-demo-hand-ripple-from", "--ts-demo-hand-ripple-line", "--ts-demo-hand-scroll-base-ms",
            "--ts-demo-hand-scroll-max-ms", "--ts-demo-hand-scroll-min-ms", "--ts-demo-hand-scroll-ms-per-pt", "--ts-demo-hand-trail-share",
            "--ts-demo-hand-trail-width", "--ts-demo-hand-veil-share", "--ts-duration-avatar-think-turn", "--ts-duration-demo-hand-between",
            "--ts-duration-demo-hand-drag", "--ts-duration-demo-hand-glide", "--ts-duration-demo-hand-lift", "--ts-duration-demo-hand-off",
            "--ts-duration-demo-hand-pill-bob", "--ts-duration-demo-hand-press", "--ts-duration-demo-hand-ripple", "--ts-duration-demo-hand-trail",
            "--ts-duration-demo-hand-up", "--ts-duration-demo-hand-wait", "--ts-duration-illustration-loop", "--ts-duration-light-sweep",
            "--ts-duration-live-lights", "--ts-duration-live-rest", "--ts-duration-live-think", "--ts-duration-navbar-slide", "--ts-duration-show-bar-breath",
            "--ts-duration-show-bar-breath-after", "--ts-duration-show-bar-fade", "--ts-duration-show-frame-back", "--ts-duration-show-frame-close-after",
            "--ts-duration-show-frame-hold", "--ts-duration-show-frame-reduced-fade", "--ts-duration-show-frame-zoom", "--ts-edge-chevron-inset",
            "--ts-edge-chevron-room-gap", "--ts-edge-glow-along", "--ts-edge-plate-rim", "--ts-edge-plate-share",
            "--ts-fade-strip", "--ts-line-halo-rim", "--ts-halo-spark-edge-alpha", "--ts-halo-spark-edge-width", "--ts-halo-spark-width", "--ts-halo-thin-share",
            "--ts-hand-dash-off", "--ts-hand-dash-on", "--ts-hand-tail-half-share", "--ts-hand-tall-pill", "--ts-illustration-corner-share",
            "--ts-illustration-dot-share", "--ts-illustration-line-share", "--ts-light-birth-share", "--ts-light-star", "--ts-live-speak-glow-max",
            "--ts-live-speak-glow-min", "--ts-live-speak-width-max", "--ts-navbar-edge-step", "--ts-navbar-hair-width",
            "--ts-navbar-hi-over", "--ts-path-bottom-room", "--ts-readalong-fade-ms",
            "--ts-readalong-glide-share", "--ts-readalong-head-dark", "--ts-readalong-head-light", "--ts-readalong-newline-share", "--ts-readalong-pad-x",
            "--ts-readalong-pad-y", "--ts-readalong-sentence-share", "--ts-readalong-sliver", "--ts-readalong-tail", "--ts-readalong-underline",
            "--ts-recorder-blur", "--ts-recorder-glow-loud", "--ts-recorder-glow-quiet",
            "--ts-el-role-hue-guide", "--ts-el-role-hue-media", "--ts-el-role-hue-play", "--ts-el-role-hue-save", "--ts-el-role-hue-saved", "--ts-el-role-hue-story",
            "--ts-scroll-knob-line", "--ts-scroll-knob-room", "--ts-scroll-roller-h", "--ts-scroll-roller-line", "--ts-cmp-show-bar-breath-low", "--ts-cmp-show-bar-gap",
            "--ts-cmp-show-bar-inset", "--ts-cmp-show-bar-width", "--ts-cmp-show-frame-close", "--ts-cmp-show-frame-corner-max", "--ts-cmp-show-frame-corner-min",
            "--ts-cmp-show-frame-corner-share", "--ts-cmp-show-frame-point", "--ts-cmp-show-frame-stroke", "--ts-cmp-show-frame-under",
            "--ts-state-ink-on-strong-above", "--ts-state-light-lightness", "--ts-state-light-saturation",
            "--ts-state-strong-lightness", "--ts-state-strong-saturation", "--ts-subrow-cut-floor", "--ts-subrow-mist", "--ts-subrow-mist-peak",
            "--ts-tile-corner-alpha", "--ts-tile-ground-alpha", "--ts-tile-petal-alpha",
            "--ts-wave-bar-share", "--ts-wave-pace-1", "--ts-wave-pace-2", "--ts-wave-pace-3", "--ts-wave-pace-4",
            "--ts-wave-pace-5", "--ts-wave-pace-6", "--ts-wave-pace-7", "--ts-wave-pace-8", "--ts-wave-pace-9", "--ts-wave-rest-1", "--ts-wave-rest-2",
            "--ts-wave-rest-3", "--ts-wave-rest-4", "--ts-wave-rest-5", "--ts-wave-rest-6", "--ts-wave-rest-7", "--ts-wave-rest-8", "--ts-wave-rest-9",
            "--ts-wave-still-share",
            "--ts-navbar-wash", "--ts-navbar-wash-over",
        };

        public static readonly string[] A5Tokens =
        {
            "--ts-media-side", "--ts-media-row", "--ts-media-thumb", "--ts-media-invite-thumb", "--ts-media-column",
            "--ts-media-full-commands-at", "--ts-media-bar-lift", "--ts-media-wave-w", "--ts-media-wave-h", "--ts-media-float-w",
            "--ts-media-float-h", "--ts-media-float-top", "--ts-media-full-bar-at", "--ts-media-full-caption-at", "--ts-media-strip-tile",
            "--ts-media-plan-size", "--ts-media-plan-ring", "--ts-media-plan-dot-size", "--ts-media-stage-tallest",
            "--ts-media-pano-aspect", "--ts-media-plan-cone-alpha", "--ts-media-model-aspect", "--ts-media-plan-line",
            "--ts-media-plan-cone", "--ts-media-plan-dot", "--ts-media-part-1", "--ts-media-part-2", "--ts-media-part-3",
            "--ts-media-part-4", "--ts-media-part-5", "--ts-media-part-6", "--ts-media-part-fade",
        };

        public static readonly string[] WorldHelperTokens =
        {
            "--ts-cmp-arrow-cm", "--ts-cmp-arrow-echo", "--ts-cmp-arrow-face-shine", "--ts-cmp-arrow-glass", "--ts-cmp-arrow-lean", "--ts-cmp-arrow-shadow",
            "--ts-cmp-arrow-shadow-drop", "--ts-cmp-celebrate-halo", "--ts-cmp-celebrate-halo-a", "--ts-cmp-celebrate-medal", "--ts-cmp-celebrate-rays",
            "--ts-cmp-celebrate-run", "--ts-cmp-celebrate-spark", "--ts-cmp-celebrate-spark-goal", "--ts-cmp-comet-puff-dot", "--ts-cmp-comet-puff-dust-alpha",
            "--ts-cmp-comet-puff-gap", "--ts-cmp-comet-puff-line", "--ts-cmp-comet-puff-line-alpha", "--ts-cmp-comet-puff-spread", "--ts-cmp-comet-puff-stroke",
            "--ts-cmp-edge-chevron-bar-room", "--ts-cmp-edge-chevron-rest", "--ts-cmp-edge-glow-light", "--ts-cmp-edge-glow-peak", "--ts-cmp-edge-glow-toward",
            "--ts-cmp-edge-rim-reach", "--ts-cmp-edge-rim-spread", "--ts-cmp-edge-rim-width", "--ts-cmp-edge-squeeze-min", "--ts-cmp-full-ground-blur",
            "--ts-cmp-gizmo-alpha", "--ts-cmp-gizmo-back-alpha", "--ts-cmp-gizmo-len", "--ts-cmp-gizmo-min-seen", "--ts-cmp-gizmo-snap", "--ts-cmp-gizmo-tube",
            "--ts-cmp-helper-beacon", "--ts-cmp-helper-chevron", "--ts-cmp-helper-gap", "--ts-cmp-helper-glow-low", "--ts-cmp-helper-light", "--ts-cmp-helper-outline",
            "--ts-cmp-helper-pop", "--ts-cmp-helper-rest", "--ts-cmp-helper-rim", "--ts-cmp-helper-ripple", "--ts-cmp-helper-ripples", "--ts-cmp-helper-run-length",
            "--ts-cmp-helper-shine", "--ts-cmp-helper-still", "--ts-cmp-helper-stroke", "--ts-cmp-helper-toward-low", "--ts-cmp-item-block-min-cm",
            "--ts-cmp-item-magnet-cm", "--ts-cmp-item-panel-hide-cm", "--ts-cmp-mini-plan-wall-size", "--ts-cmp-model-ring-line", "--ts-cmp-model-ring-shade",
            "--ts-cmp-model-ring-share", "--ts-cmp-model-ring-squash", "--ts-cmp-panel-edge-keep", "--ts-cmp-piece-frame-halo", "--ts-cmp-piece-frame-rim",
            "--ts-cmp-piece-frame-rim-gold", "--ts-cmp-piece-frame-run-alpha", "--ts-cmp-piece-frame-run-alpha-chosen", "--ts-cmp-piece-frame-under",
            "--ts-cmp-piece-ghost", "--ts-cmp-piece-shadow-grow", "--ts-cmp-see-through", "--ts-cmp-show-frame-breath-low", "--ts-cmp-show-frame-fly-from",
            "--ts-cmp-show-frame-glow", "--ts-cmp-show-frame-glow-width", "--ts-cmp-show-frame-run", "--ts-cmp-show-frame-wall-breath-low",
            "--ts-cmp-show-frame-wall-glow-width", "--ts-cmp-show-frame-wall-stroke", "--ts-cmp-show-frame-wall-under", "--ts-cmp-standing-alpha",
            "--ts-cmp-standing-check-rise", "--ts-cmp-standing-size", "--ts-cmp-standing-size-l", "--ts-cmp-standing-size-s", "--ts-duration-helper-step",
            "--ts-duration-model-lap", "--ts-duration-piece-frame-lap", "--ts-duration-piece-frame-lap-chosen", "--ts-duration-show-frame-breath",
            "--ts-duration-show-frame-fly", "--ts-duration-show-frame-run", "--ts-duration-trail-fade", "--ts-size-caption-world",
        };

        private static readonly (string token, string reason) IconStroke = ("--ts-icon-stroke", "U-ICONS-2: Premium 1.5, Playful 2 (valores.md)");

        private static readonly string[] CardD1Tokens = { "--ts-cmp-card-bar-clear", "--ts-cmp-card-bar-clearance", "--ts-cmp-card-bar-hero-margin", "--ts-cmp-card-dropcap-lift", "--ts-cmp-card-dropcap-pitch", "--ts-cmp-card-fab-gap", "--ts-cmp-card-frame-bleed", "--ts-cmp-card-frame-groove-radius", "--ts-cmp-card-frame-inner-radius", "--ts-cmp-card-frame-shadow-out", "--ts-cmp-card-frame-shadow-slice", "--ts-cmp-card-header-end", "--ts-cmp-card-hero-line-size", "--ts-cmp-card-hero-min-height", "--ts-cmp-card-hero-piece-full", "--ts-cmp-card-hero-piece-over", "--ts-cmp-card-hero-piece-room", "--ts-cmp-card-hero-words-inset", "--ts-cmp-card-mini-bottom", "--ts-cmp-card-mini-max-width", "--ts-cmp-card-open-bleed", "--ts-cmp-card-open-block-gap", "--ts-cmp-card-open-divider-gap", "--ts-cmp-card-open-gutter", "--ts-cmp-card-open-section-foot", "--ts-cmp-card-open-section-top", "--ts-cmp-card-open-section-top-first", "--ts-cmp-card-open-tile", "--ts-cmp-card-open-tile-radius", "--ts-cmp-card-open-wave", "--ts-cmp-card-page-peek", "--ts-cmp-card-page-room", "--ts-cmp-card-preview-fade", "--ts-cmp-card-quote-bar", "--ts-cmp-card-quote-mark-height", "--ts-cmp-card-quote-mark-width", "--ts-cmp-card-related", "--ts-cmp-card-section-line", "--ts-cmp-card-section-overlap", "--ts-cmp-card-sheet-top-gap", "--ts-cmp-card-slider-line", "--ts-cmp-card-spotlight-ring", "--ts-cmp-card-spotlight-ring-radius", "--ts-cmp-card-spotlight-ring-width", "--ts-cmp-card-today-thumb", "--ts-cmp-card-track-peek", "--ts-cmp-divider-strong", "--ts-cmp-list-bullet", "--ts-cmp-list-bullet-top", "--ts-cmp-list-number", "--ts-cmp-page-link-min", "--ts-cmp-plink-picture-stacked", "--ts-el-postcard-tilt", "--ts-el-ring-mark-m", "--ts-el-ring-mark-reach", "--ts-el-ring-mark-s", "--ts-el-ring-mark-stroke", "--ts-el-step-number", "--ts-el-swatch", "--ts-grid-cell-height", "--ts-size-body-small", "--ts-size-dropcap-large", "--ts-size-dropcap-medium", "--ts-size-dropcap-small", "--ts-size-lede-large", "--ts-surf-tone-wash-alpha", "--ts-text-halo-wide-blur", "--ts-text-halo-wide-width" };
        private static readonly string[] V11Shared = { "--ts-live-ground", "--ts-live-glow-blur", "--ts-hand-nested" };
        private static readonly string[] GAShared = { "--ts-chip-height", "--ts-chip-pad-x", "--ts-size-chip", "--ts-size-lead", "--ts-size-button", "--ts-size-field",
            "--ts-light-star", "--ts-live-star", "--ts-halo-spark-width", "--ts-halo-spark-edge-alpha", "--ts-avatar-m", "--ts-button-pad", "--ts-link-line", "--ts-dot-ok", "--ts-dot-ring",
            "--ts-chip-disc", "--ts-chip-disc-pad", "--ts-chip-disc-inset", "--ts-chip-disc-face", "--ts-cta-star", "--ts-guide-star", "--ts-avatar-l", "--ts-chip-radius", "--ts-live-comet-reach" };

        public static readonly IReadOnlyCollection<string> UnityAhead = new[] { "--ts-backdrop-veil-figure", "--ts-backdrop-veil-figure-land", "--ts-backdrop-veil-words", "--ts-backdrop-veil-words-land", "--ts-start-ramp", "--ts-start-ramp-body", "--ts-navbar-cta-ink", "--ts-gold-ink", "--ts-veil", "--ts-field-raised", "--ts-surf-glass-volume", "--ts-surf-glass-drop", "--ts-el-role-guide", "--ts-el-role-guide-lip", "--ts-el-role-guide-ink", "--ts-mat-balloon-lip", "--ts-el-role-saved", "--ts-el-role-saved-lip", "--ts-el-role-saved-ink", "--ts-surf-glass-bar", "--ts-surf-glass-panel", "--ts-glass-sheet", "--ts-glass-opacity", "--ts-glass-stack", "--ts-glass-media", "--ts-glass-stage", "--ts-duration-page-open", "--ts-frame-under", "--ts-read-head", "--ts-read-tail", "--ts-live-light-1", "--ts-live-light-2", "--ts-live-light-3", "--ts-live-comet-width", "--ts-veil-glass", "--ts-surf-raised-volume", "--ts-surf-raised-drop", "--ts-family-about", "--ts-family-stories", "--ts-family-media", "--ts-family-play", "--ts-family-visit", "--ts-family-animate", "--ts-family-animate-ink", "--ts-family-animate-text", "--ts-family-animate-light", "--ts-family-animate-light-2", "--ts-family-animate-sweep", "--ts-family-animate-glass", "--ts-topbar-alpha", "--ts-topbar-fade", "--ts-topbar-under", "--ts-topbar-veil", "--ts-topbar-over-media", "--ts-topbar-sheen", "--ts-hand-normal", "--ts-line-hand-bold", "--ts-guide-label", "--ts-path-ink", "--ts-navbar-main-chosen", "--ts-navbar-main-chosen-ink", "--ts-shine-disc", "--ts-wobble-round", "--ts-surf-picture-volume", "--ts-surf-well-volume", "--ts-surf-well-drop", "--ts-tilt", "--ts-tilt-picture", "--ts-tilt-badge", "--ts-ink-3", "--ts-line", "--ts-accent-shine", "--ts-chrome-glass-hero", "--ts-press-opacity", "--ts-gone-dot", "--ts-demo-ring", "--ts-demo-veil", "--ts-demo-trail", "--ts-demo-ripple-edge", "--ts-demo-edge", "--ts-subrow-arc-fade", "--ts-button-glass-edge", "--ts-dot-wall", "--ts-dot-wall-s", "--ts-dot-wall-ring", "--ts-dot-event", "--ts-navbar-pill-inset", "--ts-top-fade", "--ts-topbar-gradient-ramp", "--ts-topbar-line", "--ts-topbar-line-width", "--ts-topbar-title-medium", "--ts-size-page-title", "--ts-line-cta-halo", "--ts-cta-gold", "--ts-line-cta-ink", "--ts-hand-cta", "--ts-surf-control-drop", "--ts-subrow-line", "--ts-subrow-arc-sweep", "--ts-commands-rule", "--ts-commands-rule-lit", "--ts-commands-item-inset", "--ts-commands-all-inset", "--ts-commands-item-radius", "--ts-commands-all-radius", "--ts-commands-rule-lit-width", "--ts-commands-gap", "--ts-period-face", "--ts-period-edge", "--ts-period-rule", "--ts-period-key-edge", "--ts-period-lit-face", "--ts-period-pad-x", "--ts-period-pad-y", "--ts-period-radius", "--ts-period-key-pad", "--ts-period-key-shift", "--ts-period-key-height", "--ts-period-rule-width", "--ts-surf-nested-volume", "--ts-surf-nested-drop",
            "--ts-track-floor", "--ts-surf-track-floor-volume", "--ts-surf-track-floor-drop", "--ts-chevron-light-edge", "--ts-notice-light-info", "--ts-notice-light-warn", "--ts-notice-light-ok", "--ts-notice-light-width", "--ts-notice-light-inset", "--ts-notice-light-glow", "--ts-notice-light-spread", "--ts-notice-light-pool", "--ts-notice-light-pool-alpha", "--ts-surf-notice-volume", "--ts-surf-notice-drop", "--ts-balloon-tape-face", "--ts-balloon-tape-ink", "--ts-track-face", "--ts-surf-track-volume", "--ts-surf-track-drop", "--ts-control-inset", "--ts-seg-height", "--ts-track-floor-height", "--ts-choice-disc", "--ts-notice-radius", "--ts-notice-pad-y", "--ts-notice-pad-x", "--ts-notice-below-pad-y", "--ts-notice-below-pad-x", "--ts-notice-disc", "--ts-notice-gap", "--ts-notice-acts-gap", "--ts-notice-acts-inset", "--ts-notice-acts-between", "--ts-notice-close", "--ts-notice-close-glyph", "--ts-notice-button", "--ts-notice-light-offset", "--ts-notice-button-pad", "--ts-notice-light-info-drop", "--ts-notice-light-warn-drop", "--ts-notice-light-ok-drop", "--ts-notice-main-face", "--ts-notice-main-ink", "--ts-head-bar-radius", "--ts-head-bar-inset-x", "--ts-head-bar-inset-y", "--ts-media-bleed-under", "--ts-media-progress-inset", "--ts-media-progress-foot", "--ts-media-progress-height", "--ts-media-progress-track", "--ts-commands-item-height", "--ts-commands-item-pad", "--ts-commands-key", "--ts-commands-key-main", "--ts-commands-key-glyph", "--ts-commands-key-main-glyph", "--ts-commands-key-gap", "--ts-commands-rule-above", "--ts-commands-all-pad", "--ts-commands-all-height", "--ts-commands-slot", "--ts-commands-slot-cta", "--ts-commands-slot-glyph", "--ts-subrow-v12-inset", "--ts-subrow-v12-subs-in", "--ts-subrow-v12-disc", "--ts-subrow-v12-gap", "--ts-subrow-v12-kind-top", "--ts-subrow-v12-close-in", "--ts-subrow-v12-well-gap", "--ts-subrow-v12-well-foot", "--ts-subrow-v12-close-top", "--ts-subrow-v12-well-pad", "--ts-seg-pad-x", "--ts-seg-check", "--ts-seg-check-gap", "--ts-era-key-gap", "--ts-era-key-gap-back", "--ts-era-key-height", "--ts-textpanel-pad-top", "--ts-textpanel-pad-x", "--ts-textpanel-chevron-top", "--ts-textpanel-chevron-in", "--ts-textpanel-clear", "--ts-textpanel-title-gap", "--ts-textpanel-body-gap", "--ts-navbar-face", "--ts-navbar-face-lift", "--ts-size-key", "--ts-subrow-inner-gap", "--ts-subrow-head-disc", "--ts-subrow-head-gap", "--ts-subrow-inner-up", "--ts-statusrow-pad", "--ts-statusrow-gap", "--ts-subrow-stop-cell", "--ts-subrow-stop-half", "--ts-balloon-tag-gap", "--ts-balloon-tag-tilt", "--ts-balloon-tag-drop", "--ts-fullballoon-w", "--ts-fullballoon-h", "--ts-fullballoon-big-w", "--ts-fullballoon-mid-w", "--ts-fullballoon-mid-h", "--ts-fullballoon-big-h", "--ts-fullballoon-big-foot", "--ts-fullballoon-thumb", "--ts-fullballoon-thumb-in", "--ts-fullballoon-anchor", "--ts-mat-paper-tape", "--ts-hand-radial-rim", "--ts-hand-radial-light",
            "--ts-size-title", "--ts-size-heading", "--ts-navbar-label",
            "--ts-tag", "--ts-wall-label", "--ts-bar", "--ts-world-edge", "--ts-balloon-string",
            "--ts-line-frame-dash", "--ts-line-frame-gap", "--ts-line-ribbon-alpha", "--ts-line-halo-edge", "--ts-line-halo-edge-ink", "--ts-line-ribbon-bend", "--ts-cmp-placing-rest-share", "--ts-cmp-place-float-body-cap", "--ts-cmp-place-float-body-h", "--ts-cmp-place-float-body-pad-foot", "--ts-cmp-place-float-body-pad-top", "--ts-cmp-place-float-body-pad-x", "--ts-cmp-place-float-bunch-w", "--ts-cmp-place-float-centre-x", "--ts-cmp-place-float-centre-y", "--ts-cmp-place-float-closed-h", "--ts-cmp-place-float-closed-w", "--ts-cmp-place-float-eyebrow-lines", "--ts-cmp-place-float-eyebrow-share", "--ts-cmp-place-float-height", "--ts-cmp-place-float-key-pad-x", "--ts-cmp-place-float-key-pad-y", "--ts-cmp-place-float-kinds-in", "--ts-cmp-place-float-knot", "--ts-cmp-place-float-knot-edge", "--ts-cmp-place-float-pad-foot", "--ts-cmp-place-float-pad-x", "--ts-cmp-place-float-picture-top", "--ts-cmp-place-float-portrait", "--ts-cmp-place-float-row-foot", "--ts-cmp-place-float-row-side", "--ts-cmp-place-float-row-top", "--ts-cmp-place-float-scroll-left", "--ts-cmp-place-float-scroll-over", "--ts-cmp-place-float-scroll-w", "--ts-cmp-place-float-sub-gap", "--ts-cmp-place-float-sub-in", "--ts-cmp-place-float-tie-foot", "--ts-duration-piece-fly", "--ts-duration-piece-settle", "--ts-duration-bar-hold", "--ts-duration-bar-fold", "--ts-duration-piece-fly-item", "--ts-duration-piece-print", "--ts-cmp-print-tilt", "--ts-cmp-commands-world-max" }
            .Concat(KitTokens).Concat(K9bTokens).Concat(A5Tokens).Concat(WorldHelperTokens).Concat(V11Shared).Concat(GAShared).Concat(CardD1Tokens).Append(IconStroke.token).ToHashSet();

        public static readonly IReadOnlyDictionary<string, (string font, string reason)> UnityDisplayFaces = new Dictionary<string, (string, string)>
        {
            ["balloons"] = ("fredoka_medium", "AT-122 Playful titles one step lighter (Fredoka Medium 500, not SemiBold 600): the dev found its bolds too heavy (c-openrow, M14)"),
        };

        public static readonly IReadOnlyCollection<string> Retired = new[]
        {
            "--ts-glass-narrow", "--ts-glass-plate", "--ts-navbar-glass", "--ts-app-glass", "--ts-chevron-face", "--ts-glass-tab", "--ts-glass-over",
            "--ts-glass-read", "--ts-chrome-glass", "--ts-glass-firm", "--ts-subrow-key-face", "--ts-subrow-key-edge", "--ts-era-key-edge",
            "--ts-commands-item-face", "--ts-commands-all-face", "--ts-chip-face", "--ts-chrome-band", "--ts-topbar-glow-drop", "--ts-knob-drop",
            "--ts-world-volume", "--ts-world-drop", "--ts-stack-1-face", "--ts-stack-1-volume", "--ts-stack-1-drop",
            "--ts-stack-2-face", "--ts-stack-2-volume", "--ts-stack-2-drop", "--ts-stack-2-accent", "--ts-stack-well-face", "--ts-stack-well-volume",
            "--ts-stack-well-drop", "--ts-commands-item-volume", "--ts-commands-item-drop", "--ts-commands-all-volume", "--ts-commands-all-drop",
            "--ts-c3-ring", "--ts-pointer-odd-tilt", "--ts-pointer-even-tilt", "--ts-stamp-small-thumbs", "--ts-stamp-large-thumbs", "--ts-chevron-breath",
            "--ts-media-arch-rise-frame", "--ts-frame-close", "--ts-recorder-glow-size", "--ts-recorder-glow-band",
            "--ts-glass-bar", "--ts-glass-panel", "--ts-glass-nested", "--ts-button-glass", "--ts-period-key-face", "--ts-chevron-light-face",
            "--ts-well-face", "--ts-nested-line", "--ts-chosen-border", "--ts-cta-halo", "--ts-cta-line", "--ts-outline", "--ts-glint",
            "--ts-halo-rim", "--ts-hand-bold", "--ts-panel", "--ts-ontap-recess",
        }.ToHashSet();

        public static readonly IReadOnlyDictionary<string, string> LabRenamed = new Dictionary<string, string>
        {
            ["--ts-glass-bar"] = "--ts-surf-glass-bar", ["--ts-glass-panel"] = "--ts-surf-glass-panel", ["--ts-panel"] = "--ts-surf-panel",
            ["--ts-chosen-border"] = "--ts-line-mark-width", ["--ts-cta-halo"] = "--ts-line-cta-halo", ["--ts-cta-line"] = "--ts-line-cta-ink",
            ["--ts-outline"] = "--ts-line-ink", ["--ts-glint"] = "--ts-line-glint", ["--ts-halo-rim"] = "--ts-line-halo-rim", ["--ts-hand-bold"] = "--ts-line-hand-bold",
        };
        private static readonly string[] LabRenamedKinds = { "chosen", "control", "cta", "glass", "live", "nested", "notice", "picture", "raised", "solid", "track", "track-floor", "well" };
        private static readonly Regex LabName = new(@"(?<![a-z0-9-])--ts-[a-z0-9-]+");

        public static string AssetName(string lab)
        {
            if (LabRenamed.TryGetValue(lab, out var renamed)) return renamed;
            if (lab.StartsWith("--ts-role-")) return "--ts-el-role-" + lab.Substring("--ts-role-".Length);
            foreach (string k in LabRenamedKinds)
                if (lab == "--ts-" + k + "-volume" || lab == "--ts-" + k + "-drop") return "--ts-surf-" + lab.Substring("--ts-".Length);
            return lab;
        }

        public static string ToAssetNames(string labText) => LabName.Replace(labText, m => AssetName(m.Value));

        private static void DropRetired(IEnumerable<(string place, ThemeTokenSet set)> sets)
        {
            foreach (var (_, s) in sets)
            {
                if (s == null) continue;
                s.colours.RemoveAll(t => Retired.Contains(t.name)); s.lengths.RemoveAll(t => Retired.Contains(t.name));
                s.numbers.RemoveAll(t => Retired.Contains(t.name)); s.tints.RemoveAll(t => Retired.Contains(t.name));
                s.shadows.RemoveAll(t => Retired.Contains(t.name)); s.fadeStops.RemoveAll(t => Retired.Contains(t.name));
                s.gradients.RemoveAll(t => Retired.Contains(t.name));
            }
        }

        public static IEnumerable<(string place, ThemeTokenSet set)> SetsOf(ThemeTokenSet shared, ThemeTokenSet card, IEnumerable<ThemeMode> modes,
            IEnumerable<ThemeKnobOption> knobs, IEnumerable<ThemeStyle> styles)
        {
            yield return ("shared", shared);
            yield return ("card", card);
            foreach (var m in modes) yield return ("mode:" + m.key, m.tokens);
            foreach (var k in knobs)
            {
                string at = "knob:" + k.knob + "/" + k.option + (string.IsNullOrEmpty(k.style) ? "" : "@" + k.style) + "/";
                yield return (at + "shared", k.shared);
                foreach (var m in k.modes) yield return (at + "mode:" + m.key, m.tokens);
                yield return (at + "cut", k.cut);
            }
            foreach (var st in styles)
            {
                string at = "style:" + st.key + "/";
                yield return (at + "palette", st.palette);
                yield return (at + "shared", st.shared);
                foreach (var m in st.modes) yield return (at + "mode:" + m.key, m.tokens);
            }
        }

        public static IEnumerable<(string place, ThemeTokenSet set)> SetsOf(ThemeAsset asset) =>
            SetsOf(asset.Shared, asset.Card, asset.Modes, asset.Knobs, asset.Styles);

        public readonly struct AheadRow
        {
            public readonly string Place, Kind, Name, Text;
            public readonly object Token;
            public AheadRow(string place, string kind, string name, object token)
            {
                Place = place; Kind = kind; Name = name; Token = token;
                Text = token switch
                {
                    ThemeToken<Color> c => c.role + "|" + c.state + "|" + c.value.ToString("F6"),
                    ThemeToken<ThemeLength> l => l.role + "|" + l.state + "|" + l.value.value.ToString(CultureInfo.InvariantCulture) + l.value.unit,
                    ThemeToken<float> f => f.role + "|" + f.state + "|" + f.value.ToString(CultureInfo.InvariantCulture),
                    ThemeToken<EasingMode> e => e.role + "|" + e.state + "|" + e.value,
                    ThemeToken<FontStyle> s => s.role + "|" + s.state + "|" + s.value,
                    ThemeToken<string> s => s.role + "|" + s.state + "|" + s.value,
                    ThemeToken<ThemeShadow> s => s.role + "|" + s.state + "|" + ThemeShadowText.Write(s.value),
                    ThemeToken<ThemeFadeStops> s => s.role + "|" + s.state + "|" + ThemeShadowText.WriteStops(s.value),
                    _ => token.ToString(),
                };
            }
        }

        private const string C1Pen = "AT-210 (U-CL C1): Playful's pen and its numbers", C1Glass = "AT-211/213 (U-CL C1): Playful's glass by context";
        private const string C4B = "AT-224 (U-CL C4 p2): Premium panels B, each level read by its lit edge";
        private static readonly string[] C4Edge = { "--ts-surf-glass-volume", "--ts-surf-solid-volume", "--ts-app-glass-edge" };
        private const string V8 = "AT-238/240 (U-CL VOL): the decided V8 glass, its rim, drop, faces and glints in the four looks";
        private static readonly string[] V8Glass = { "--ts-surf-glass-volume", "--ts-surf-glass-drop", "--ts-surf-solid-volume", "--ts-surf-solid-drop", "--ts-surf-control-volume", "--ts-surf-control-drop",
            "--ts-surf-nested-volume", "--ts-surf-nested-drop", "--ts-surf-glass-panel",
            "--ts-line-glint", "--ts-glint-halo", "--ts-glint-stroke", "--ts-glint-buttons", "--ts-glint-halo-size", "--ts-glint-line", "--ts-glint-line-inset", "--ts-glint-line-y",
            "--ts-glint-low-top", "--ts-glint-points", "--ts-glint-star", "--ts-glint-streak" };
        private const string V11 = "AT-245/247 (U-CL GUIDE): the decided V11 Guide panel and CTA, its faces, Live ground, frost, rims and glows in the four looks";
        private static readonly string[] Pen = { "--ts-hand-amp", "--ts-hand-corner-thin", "--ts-hand-hi", "--ts-hand-ink-share", "--ts-hand-lo", "--ts-hand-seam", "--ts-hand-swell" };

        private static readonly string[] AT258Glint = { "--ts-glint-points", "--ts-glint-line", "--ts-glint-line-width", "--ts-glint-line-inset", "--ts-glint-line-y" };
        private static readonly string[] V12 = { "--ts-surf-well-volume", "--ts-surf-well-drop", "--ts-system-bg", "--ts-system-info", "--ts-system-warn", "--ts-system-ok", "--ts-period-rule" };
        private const string CtaGoldHome = "AT-269 (U-CL KIT-U5): the CTA ring reads the CTA gold, its one home (same colour as the Lab's)";
        private static readonly string[] BarSizes = { "--ts-commands-cta", "--ts-commands-disc", "--ts-commands-play", "--ts-commands-row2", "--ts-commands-well",
            "--ts-navbar-guide", "--ts-topbar-fade-tail", "--ts-navbar-chosen", "--ts-navbar-height", "--ts-navbar-hi-rise", "--ts-navbar-hi-size" };
        private const string InkFloor = "U-CL KIT-FIX / U-CL-PROP-MEDIA: the dark looks' second ink lifted to the 5:1 text floor on the deep base, Unity ahead of the Lab";
        private const string DividerNote = "U-KIT-SEP-1: the Divider's light, symbol, tiles and flourish tokens, from valores.md";
        private static readonly string[] IconColours = IconColourRule.TintFamilies.Select(f => IconColourRule.FamilyPrefix + f + IconColourRule.TintSuffix)
            .Concat(new[] { "warn", "offline", "error" }.Select(m => IconColourRule.MoodPrefix + m))
            .Concat(new[] { IconColourRule.ChosenTint, IconColourRule.CtaTint, IconColourRule.Offset }).ToArray();
        private const string IconColoursNote = "U-ICONS-PLAYFUL-B: the icons' family tints, moods, chosen/CTA tints and fill offset, Unity ahead of the Lab";
        private const string RimLightNote = "U-CL-CARD-3-D: the reading light's rim, one sweep alpha 0.7 in both modes, band 6 light / 3 dark, Unity ahead of the Lab";
        private static readonly string[] RimLight = { "--ts-family-about-sweep", "--ts-family-ar-sweep", "--ts-family-community-sweep", "--ts-family-guides-sweep", "--ts-family-media-sweep", "--ts-family-meta-sweep", "--ts-family-navigation-sweep", "--ts-family-play-sweep", "--ts-family-stories-sweep", "--ts-family-visit-sweep", "--ts-rim-band", "--ts-rim-sweep-arc" };
        private const string BarSizesNote = "U-CL KIT-U4A / KIT-FIX: the bars' sizes per look, Unity ahead of the Lab";
        public static readonly (string place, string[] tokens, string reason)[] UnityAheadAt =
        {
            ("mode:light", RimLight, RimLightNote),
            ("mode:dark", RimLight, RimLightNote),
            ("style:balloons/mode:light", Pen, C1Pen),
            ("style:balloons/mode:dark", Pen, C1Pen),
            ("style:balloons/mode:light", new[] { "--ts-surf-panel", "--ts-glass-stage", "--ts-surf-glass-panel", "--ts-glow-halo-a" }, C1Glass),
            ("style:balloons/mode:dark", new[] { "--ts-surf-panel", "--ts-glass-stage", "--ts-surf-glass-panel", "--ts-glow-halo-a", "--ts-tonal", "--ts-action-button" }, C1Glass),
            ("style:balloons/mode:dark", new[] { "--ts-chevron-stroke-bold" }, "AT-212 (U-CL C1): Playful dark's strokes one lighter step"),
            ("mode:dark", new[] { "--ts-accent", "--ts-accent-text", "--ts-accent-ring", "--ts-result-fill", "--ts-wall-string", "--ts-wall-route" },
                "AT-221/227 (U-CL C5 p2): the dark looks' non-gold accent, Premium ivory, Playful sky"),
            ("mode:light", new[] { "--ts-wall-mark" }, CtaGoldHome),
            ("mode:dark", new[] { "--ts-wall-mark" }, CtaGoldHome),
            ("style:glass/mode:light", C4Edge, C4B),
            ("style:glass/mode:dark", C4Edge, C4B),
            ("style:balloons/mode:light", new[] { "--ts-surf-glass-drop" }, "AT-224 (U-CL C4 p2): Playful's glass panels wear a lit ring"),
            ("style:balloons/mode:dark", new[] { "--ts-surf-glass-drop" }, "AT-224 (U-CL C4 p2): Playful's glass panels wear a lit ring"),
            ("style:glass/mode:light", V8Glass, V8),
            ("style:glass/mode:dark", V8Glass, V8),
            ("style:balloons/mode:light", V8Glass, V8),
            ("style:balloons/mode:dark", V8Glass, V8),
            ("style:balloons/mode:light", new[] { "--ts-bg", "--ts-ink", "--ts-ink-2", "--ts-ink-3", "--ts-tonal" }, "AT-237/240 (U-CL VOL): Playful light takes the V8 mockup's colours"),
            ("knob:accent/marigold/mode:light", new[] { "--ts-accent", "--ts-accent-text", "--ts-on-accent" }, "AT-237/240 (U-CL VOL): Playful light takes the V8 mockup's colours"),
            ("style:glass/mode:light", new[] { "--ts-surf-glass-panel", "--ts-surf-live-volume", "--ts-surf-live-drop", "--ts-surf-cta-volume", "--ts-surf-cta-drop", "--ts-glow-ring-a", "--ts-glow-halo-a", "--ts-glow-halo-blur", "--ts-glow-halo-spread", "--ts-gold-ink" }, V11),
            ("style:balloons/mode:light", new[] { "--ts-surf-glass-panel", "--ts-surf-live-volume", "--ts-surf-live-drop", "--ts-surf-cta-volume", "--ts-surf-cta-drop", "--ts-glow-rim-a", "--ts-glow-drop-1-a", "--ts-glow-drop-2", "--ts-glow-drop-2-a", "--ts-gold-ink" }, V11),
            ("style:glass/mode:dark", new[] { "--ts-surf-glass-panel", "--ts-live-frost", "--ts-live-light-1", "--ts-live-light-2", "--ts-live-light-3", "--ts-live-glow", "--ts-surf-live-volume", "--ts-surf-live-drop", "--ts-surf-cta-volume", "--ts-surf-cta-drop", "--ts-glow-ring-a", "--ts-glow-halo-a", "--ts-glow-halo-blur", "--ts-glow-halo-spread", "--ts-live-seen" }, V11),
            ("style:balloons/mode:dark", new[] { "--ts-surf-glass-panel", "--ts-live-frost", "--ts-live-ground", "--ts-live-cloud-1a", "--ts-live-cloud-1b", "--ts-live-cloud-1c", "--ts-live-cloud-2a", "--ts-live-cloud-2b", "--ts-live-cloud-3a", "--ts-live-cloud-3b", "--ts-live-cloud-4", "--ts-live-cloud-5", "--ts-live-glow", "--ts-surf-live-volume", "--ts-surf-live-drop", "--ts-surf-cta-volume", "--ts-surf-cta-drop", "--ts-glow-rim-a", "--ts-glow-drop-1-a", "--ts-glow-drop-2", "--ts-glow-drop-2-a", "--ts-line-cta-halo", "--ts-guide-label", "--ts-talk-guide", "--ts-live-seen" }, V11),
            ("mode:light", new[] { "--ts-live-frost", "--ts-live-light-1", "--ts-live-light-2", "--ts-live-light-3", "--ts-live-glow", "--ts-live-comet-width", "--ts-talk-guide", "--ts-live-seen" }, V11),
            ("mode:dark", new[] { "--ts-live-frost", "--ts-live-glow", "--ts-live-comet-width", "--ts-talk-guide", "--ts-live-seen" }, V11),
            ("style:glass/mode:light", AT258Glint, AT258), ("style:glass/mode:dark", AT258Glint, AT258),
            ("style:balloons/mode:light", AT258Glint, AT258), ("style:balloons/mode:dark", AT258Glint, AT258),
            ("style:balloons/mode:dark", new[] { "--ts-line-ink" }, "NIGHT-18DEC G-A (U-CL GUIDE): Playful dark's hand line = the V11 mock's ivory at .88"),
            ("style:glass/mode:light", V12, AT255), ("style:glass/mode:dark", V12, AT255),
            ("style:balloons/mode:light", V12, AT255), ("style:balloons/mode:dark", V12, AT255),
            ("style:glass/mode:light", SurfaceRule.Tokens, SurfaceTokenImport.Note), ("style:glass/mode:dark", SurfaceRule.Tokens, SurfaceTokenImport.Note),
            ("style:balloons/mode:light", SurfaceRule.Tokens, SurfaceTokenImport.Note), ("style:balloons/mode:dark", SurfaceRule.Tokens, SurfaceTokenImport.Note),
            ("style:glass/mode:light", LineRule.Tokens, SurfaceTokenImport.LineNote), ("style:glass/mode:dark", LineRule.Tokens, SurfaceTokenImport.LineNote),
            ("style:balloons/mode:light", LineRule.Tokens, SurfaceTokenImport.LineNote), ("style:balloons/mode:dark", LineRule.Tokens, SurfaceTokenImport.LineNote),
            ("style:glass/mode:light", TsDivider.Tokens, DividerNote), ("style:glass/mode:dark", TsDivider.Tokens, DividerNote),
            ("style:balloons/mode:light", TsDivider.Tokens, DividerNote), ("style:balloons/mode:dark", TsDivider.Tokens, DividerNote),
            ("style:glass/mode:light", IconColours, IconColoursNote), ("style:glass/mode:dark", IconColours, IconColoursNote),
            ("style:balloons/mode:light", IconColours, IconColoursNote), ("style:balloons/mode:dark", IconColours, IconColoursNote),
            ("style:glass/mode:light", ButtonStateRule.Tokens, SurfaceTokenImport.ElementNote), ("style:glass/mode:dark", ButtonStateRule.Tokens, SurfaceTokenImport.ElementNote),
            ("style:balloons/mode:light", ButtonStateRule.Tokens, SurfaceTokenImport.ElementNote), ("style:balloons/mode:dark", ButtonStateRule.Tokens, SurfaceTokenImport.ElementNote),
            ("knob:accent/marigold/mode:dark", new[] { "--ts-on-accent" }, "AT-253/255 (U-CL V12): Playful dark's ink on the sky accent = the V12d mock's navy"),
            ("mode:light", new[] { "--ts-chevron-light-alpha" }, AT255), ("mode:dark", new[] { "--ts-chevron-light-alpha" }, AT255),
            ("style:balloons/mode:dark", new[] { "--ts-accent", "--ts-on-accent" }, "AT-253/261 (U-CL KIT-AUDIT): Playful dark's Selected = the V12d sky #93B5EE, its ink the navy #10173A"),
            ("style:glass/mode:light", BarSizes, BarSizesNote), ("style:glass/mode:dark", BarSizes, BarSizesNote),
            ("style:balloons/mode:light", BarSizes, BarSizesNote), ("style:balloons/mode:dark", BarSizes, BarSizesNote),
            ("style:glass/mode:dark", new[] { "--ts-ink-2" }, InkFloor), ("style:balloons/mode:dark", new[] { "--ts-ink-2" }, InkFloor),
        };
        private const string AT255 = "AT-255 (U-CL V12): the V12d final mock (at1/v12/v12_mock.html?final=1)";
        private const string AT258 = "AT-254/258 (U-CL GUIDE): glints option A, no points, one soft band of light along the top edge, in the four looks";

        public static bool AheadAt(string place, string token) => UnityAheadAt.Any(a => (a.place == place || (a.place.IndexOf('/') < 0 && place.EndsWith("/" + a.place)))
            && Array.IndexOf(a.tokens, token) >= 0);

        public static bool AheadIn(string selector, string token) => UnityAheadAt.Any(a => Array.IndexOf(a.tokens, token) >= 0
            && PlaceClasses(a.place).All(selector.Contains));

        private static IEnumerable<string> PlaceClasses(string place)
        {
            var parts = place.Split('/');
            for (int i = 0; i < parts.Length; i++)
                if (parts[i].StartsWith("knob:") && i + 1 < parts.Length) yield return ".ts-" + parts[i].Substring(5) + "-" + parts[++i];
                else yield return ".ts-" + parts[i].Replace(':', '-');
        }

        public static List<AheadRow> AheadRows(IEnumerable<(string place, ThemeTokenSet set)> sets)
        {
            var adds = new HashSet<string>(UnityAdds.Select(a => a.token));
            bool Ahead(string place, string name) => (UnityAhead.Contains(name) || AheadAt(place, name)) && !adds.Contains(name);
            var rows = new List<AheadRow>();
            foreach (var (place, s) in sets)
            {
                if (s == null) continue;
                rows.AddRange(s.colours.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.colours), t.name, t)));
                rows.AddRange(s.lengths.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.lengths), t.name, t)));
                rows.AddRange(s.numbers.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.numbers), t.name, t)));
                rows.AddRange(s.durations.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.durations), t.name, t)));
                rows.AddRange(s.easings.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.easings), t.name, t)));
                rows.AddRange(s.fontStyles.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.fontStyles), t.name, t)));
                rows.AddRange(s.tints.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.tints), t.name, t)));
                rows.AddRange(s.shadows.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.shadows), t.name, t)));
                rows.AddRange(s.fadeStops.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.fadeStops), t.name, t)));
                rows.AddRange(s.gradients.Where(t => Ahead(place, t.name)).Select(t => new AheadRow(place, nameof(s.gradients), t.name, t)));
            }
            return rows;
        }

        private static void KeepAhead(List<AheadRow> rows, IEnumerable<(string place, ThemeTokenSet set)> sets)
        {
            var byPlace = sets.Where(p => p.set != null).GroupBy(p => p.place).ToDictionary(g => g.Key, g => g.First().set);
            foreach (var row in rows)
            {
                if (!byPlace.TryGetValue(row.Place, out var s))
                    throw new ArgumentException("Unity keeps " + row.Name + " in " + row.Place + ", a set the table no longer has");
                switch (row.Token)
                {
                    case ThemeToken<Color> c: Put(s, s.colours, c); break;
                    case ThemeToken<ThemeLength> l: Put(s, s.lengths, l); break;
                    case ThemeToken<float> f when row.Kind == nameof(s.numbers): Put(s, s.numbers, f); break;
                    case ThemeToken<float> f when row.Kind == nameof(s.durations): Put(s, s.durations, f); break;
                    case ThemeToken<float> f: Put(s, s.tints, f); break;
                    case ThemeToken<EasingMode> e: Put(s, s.easings, e); break;
                    case ThemeToken<FontStyle> fs: Put(s, s.fontStyles, fs); break;
                    case ThemeToken<ThemeShadow> t: Put(s, s.shadows, t); break;
                    case ThemeToken<ThemeFadeStops> t: Put(s, s.fadeStops, t); break;
                    case ThemeToken<string> t: Put(s, s.gradients, t); break;
                }
            }
        }

        private static void Put<T>(ThemeTokenSet s, List<ThemeToken<T>> list, ThemeToken<T> row)
        {
            int at = list.FindIndex(t => t.name == row.name);
            if (at >= 0) { list[at] = row; return; }
            string name = row.name;
            s.colours.RemoveAll(t => t.name == name); s.lengths.RemoveAll(t => t.name == name); s.numbers.RemoveAll(t => t.name == name);
            s.durations.RemoveAll(t => t.name == name); s.easings.RemoveAll(t => t.name == name); s.fontStyles.RemoveAll(t => t.name == name);
            s.tints.RemoveAll(t => t.name == name); s.shadows.RemoveAll(t => t.name == name); s.fadeStops.RemoveAll(t => t.name == name); s.gradients.RemoveAll(t => t.name == name);
            list.Add(row);
        }

        public static void Apply(ThemeAsset asset, ThemeTable table)
        {
            if (asset == null || table == null) throw new ArgumentNullException(asset == null ? nameof(asset) : nameof(table));
            var ahead = AheadRows(SetsOf(asset));
            var notes = NotesOf(asset);
            var shared = SetOf(table.Shared, notes);
            var card = SetOf(table.Card, notes);
            var modes = table.Modes.Select(m => new ThemeMode { key = m.Key, tokens = SetOf(m.Tokens, notes) }).ToList();
            foreach (var keep in UnityKeeps)
            {
                var set = keep.mode == "" ? shared : keep.mode == "card" ? card : modes.First(m => m.key == keep.mode).tokens;
                if (!Keep(set, keep.token, keep.value)) throw new ArgumentException("Unity keeps " + keep.token + " in " + keep.mode + ", which the table lacks");
            }
            foreach (var add in UnityAdds)
            {
                var set = add.mode == "" ? shared : modes.First(m => m.key == add.mode).tokens;
                if (set.colours.Any(t => t.name == add.token) || set.lengths.Any(t => t.name == add.token))
                    throw new ArgumentException("Unity adds " + add.token + ", which the table now holds: drop it from UnityAdds");
                var def = new TokenDef(add.token, KindOf(add.value), add.value);
                if (def.Kind == TokenKind.Lengths) set.lengths.Add(new ThemeToken<ThemeLength> { name = add.token, value = Length(def), note = add.reason });
                else set.colours.Add(new ThemeToken<Color> { name = add.token, value = Colour(def), note = add.reason });
            }
            var knobs = table.Knobs.Where(o => o.Knob != "style").Select(o => new ThemeKnobOption
            {
                knob = o.Knob,
                option = o.Option,
                style = o.Style,
                state = o.State,
                shared = SetOf(o.Shared, notes),
                modes = o.Modes.Select(m => new ThemeMode { key = m.Key, tokens = SetOf(m.Tokens, notes) }).ToList(),
                cut = o.Cut != null ? SetOf(o.Cut, notes) : new ThemeTokenSet(),
                displayFont = o.Type?.DisplayFont ?? "",
            }).ToList();
            var styles = table.StyleDefs.Select(st => new ThemeStyle
            {
                key = st.Option,
                name = st.Name,
                @base = st.Base,
                material = st.Material,
                state = st.State,
                own = OwnPicks(st.Option, st.Own).Select(kv => new ThemeKnobOwn { knob = kv.Key, option = kv.Value }).Concat(OwnBeyondTheKnobs(asset, table, st)).ToList(),
                displayFont = UnityDisplayFaces.TryGetValue(st.Option, out var face) ? face.font : st.Type?.DisplayFont ?? "",
                palette = SetOf(st.Palette, notes),
                shared = SetOf(st.Shared, notes),
                modes = st.Modes.Select(m => new ThemeMode { key = m.Key, tokens = SetOf(m.Tokens, notes) }).ToList(),
                effects = EffectsOf(asset, st.Option),
            }).ToList();
            var themes = table.ThemeStyles.Select(kv => new ThemeOfStyle { theme = kv.Key, style = kv.Value }).ToList();
            var materials = table.Materials.Select(m => new ThemeMaterial
            {
                key = m.Key,
                name = m.Name,
                cls = m.Class,
                glass = m.Glass,
                options = m.Options.Select(o => new ThemeMaterialOption { key = o.Key, name = o.Name, values = o.Values.ToList(), value = o.Value }).ToList(),
            }).ToList();
            KeepAhead(ahead, SetsOf(shared, card, modes, knobs, styles));
            DropRetired(SetsOf(shared, card, modes, knobs, styles));
            Undo.RecordObject(asset, "Import the Lab's theme");
            asset.ReplaceValues(shared, card, modes, knobs, styles, themes, materials,
                table.HandLines.Select(h => new ThemeHandLine { key = h.key, lo = h.lo, hi = h.hi, breaks = h.breaks }).ToList());
            EditorUtility.SetDirty(asset);
        }

        private static IEnumerable<ThemeKnobOwn> OwnBeyondTheKnobs(ThemeAsset asset, ThemeTable table, StyleDef style) =>
            (asset.Styles.FirstOrDefault(s => s.key == style.Option)?.own
                ?? asset.Knobs.FirstOrDefault(k => k.knob == "style" && table.StyleOf(k.option) == style.Option)?.own ?? new List<ThemeKnobOwn>())
            .Where(own => !ThemeTable.KnobOrder.Contains(own.knob) && !RetiredKnobs.Contains(own.knob) && !style.Own.ContainsKey(own.knob));

        private static List<ThemeEffectRole> EffectsOf(ThemeAsset asset, string style) =>
            new(asset.Styles.FirstOrDefault(s => s.key == style)?.effects ?? new List<ThemeEffectRole>());

        private static readonly string[] RetiredKnobs = { "glass", "cards" };

        private static bool Keep(ThemeTokenSet set, string name, string value)
        {
            var def = new TokenDef(name, TokenKind.Colours, value);
            int i;
            if ((i = set.colours.FindIndex(t => t.name == name)) >= 0) { var t = set.colours[i]; t.value = Colour(def); set.colours[i] = t; return true; }
            if ((i = set.lengths.FindIndex(t => t.name == name)) >= 0) { var t = set.lengths[i]; t.value = Length(def); set.lengths[i] = t; return true; }
            if ((i = set.numbers.FindIndex(t => t.name == name)) >= 0) { var t = set.numbers[i]; t.value = Float(def, value); set.numbers[i] = t; return true; }
            return false;
        }

        private static Dictionary<string, string> NotesOf(ThemeAsset asset)
        {
            var notes = new Dictionary<string, string>();
            void Take(ThemeTokenSet s)
            {
                if (s == null) return;
                foreach (var t in s.colours) Keep(t.name, t.note);
                foreach (var t in s.lengths) Keep(t.name, t.note);
                foreach (var t in s.numbers) Keep(t.name, t.note);
                foreach (var t in s.durations) Keep(t.name, t.note);
                foreach (var t in s.easings) Keep(t.name, t.note);
            }
            void Keep(string name, string note)
            {
                if (!string.IsNullOrWhiteSpace(note) && !notes.ContainsKey(name)) notes[name] = note;
            }
            Take(asset.Shared);
            foreach (var m in asset.Modes) Take(m.tokens);
            return notes;
        }

        private static ThemeTokenSet SetOf(TokenSet from, IReadOnlyDictionary<string, string> notes)
        {
            var s = new ThemeTokenSet();
            foreach (var t in from.InOrder())
            {
                if (t.LabOnly && t.Kind != TokenKind.Shadows) continue;
                string role = ThemeTableRule.RefOf(t.Value) ?? "";
                string note = notes.TryGetValue(t.Name, out var n) ? n : "";
                bool r = role != "";
                switch (t.Kind)
                {
                    case TokenKind.Colours: s.colours.Add(Tok(t, r ? default : Colour(t), role, note)); break;
                    case TokenKind.Lengths: s.lengths.Add(Tok(t, r ? default : Length(t), role, note)); break;
                    case TokenKind.Numbers: s.numbers.Add(Tok(t, r ? 0f : Float(t, t.Value), role, note)); break;
                    case TokenKind.Durations: s.durations.Add(Tok(t, r ? 0f : Float(t, t.Value.TrimEnd('s')), role, note)); break;
                    case TokenKind.Easings: s.easings.Add(Tok(t, r ? default : Ease(t), role, note)); break;
                    case TokenKind.Tints: s.tints.Add(Tok(t, r ? 0f : Float(t, t.Value), role, note)); break;
                    case TokenKind.Shadows when ThemeShadowText.IsStops(t.Value): s.fadeStops.Add(Tok(t, ThemeShadowText.ParseStops(t.Value), "", note)); break;
                    case TokenKind.Shadows: s.shadows.Add(Tok(t, ThemeShadowText.Parse(t.Value), "", note)); break;
                    case TokenKind.Gradients: s.gradients.Add(Tok(t, t.Value, "", note)); break;
                }
            }
            return s;
        }

        private static ThemeToken<T> Tok<T>(TokenDef t, T value, string role, string note) =>
            new ThemeToken<T> { name = t.Name, value = value, role = role, state = t.State, note = note };

        private static Color Colour(TokenDef t) =>
            ThemeTableRule.Rgba(t.Value) != null ? ThemeAsset.ColourOf(t.Value) : throw new ArgumentException(t.Name + ": '" + t.Value + "' is not a colour");

        public static ThemeLength Length(TokenDef t)
        {
            string v = t.Value.Trim();
            var unit = v.EndsWith("%") ? ThemeLengthUnit.Percent : v.EndsWith("em") ? ThemeLengthUnit.Em : v.EndsWith("deg") ? ThemeLengthUnit.Deg : ThemeLengthUnit.Px;
            string num = v.EndsWith("%") ? v.TrimEnd('%') : v.EndsWith("em") ? v.Substring(0, v.Length - 2) : v.EndsWith("deg") ? v.Substring(0, v.Length - 3)
                : v.EndsWith("px") ? v.Substring(0, v.Length - 2) : v;
            return new ThemeLength { value = Float(t, num), unit = unit };
        }

        private static float Float(TokenDef t, string text)
        {
            if (!float.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
                throw new ArgumentException(t.Name + ": '" + t.Value + "' is not a number");
            return f;
        }

        private static EasingMode Ease(TokenDef t)
        {
            string name = string.Concat(t.Value.Split('-').Select(w => w.Length == 0 ? "" : char.ToUpperInvariant(w[0]) + w.Substring(1)));
            if (!Enum.TryParse(name, out EasingMode e)) throw new ArgumentException(t.Name + ": '" + t.Value + "' is no UI Toolkit easing");
            return e;
        }
    }
}
