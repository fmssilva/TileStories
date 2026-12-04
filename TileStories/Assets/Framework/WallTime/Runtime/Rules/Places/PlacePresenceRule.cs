using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;

namespace TileStories.WallTime
{
    // Which year tag a lost place's marker shows by its name (TimeMarkersSettings.tag): none, the short "-1755", the full "until 1755";
    // the full form always on focus
    public enum LostTagForm
    {
        None,
        Short,
        Full
    }

    // A place's marker at the wall's time (Lab twlPlace's return without its motion: {a, state, gone, ghost, tag}): how visible, the
    // hollow Lost look, the ghost before it was built, the year tag. The pop and the fade between two states are the marker view's
    public readonly struct PlacePresence
    {
        public readonly PlaceTimeState State;

        // Its opacity (0 hidden, 1 shown)
        public readonly double Alpha;

        // A ghost: not built yet, shown faintly (mode Ghost)
        public readonly bool Ghost;

        // The hollow Lost look (gone, after Hollow)
        public readonly bool Hollow;

        // Its year tag by the name (Fun: none) and the year it names
        public readonly LostTagForm Tag;
        public readonly double? LostIn;

        public PlacePresence(PlaceTimeState state, double alpha, bool ghost, bool hollow, LostTagForm tag, double? lostIn)
        {
            State = state;
            Alpha = alpha;
            Ghost = ghost;
            Hollow = hollow;
            Tag = tag;
            LostIn = lostIn;
        }
    }

    // A place's presence across the dates (_6.0 M4 "presence"; Lab src/world/time-wall.js twlAlpha, twlPlace, TWL_RULES): its state at
    // the wall's year (PlaceTimeRule.At) read through the wall's marker mode. Pure.
    public static class PlacePresenceRule
    {
        // A ghost's and a faded Lost marker's opacity (Lab TWL_RULES.ghost, .faded)
        public const double GhostAlpha = 0.3;
        public const double FadedAlpha = 0.45;

        // The opacity of a state under the wall's mode (Lab twlAlpha)
        public static double Alpha(PlaceTimeState state, TimeMarkersSettings mode)
        {
            mode ??= new TimeMarkersSettings();
            if (state == PlaceTimeState.Before)
                return mode.mode == TimeMarkerModes.Always ? 1 : mode.mode == TimeMarkerModes.Ghost ? GhostAlpha : 0;
            return state == PlaceTimeState.Gone && mode.after == TimeMarkerModes.Faded ? FadedAlpha : 1;
        }

        // The place at a year for its marker; audience: the visitor's (Fun shows no year tag) (Lab twlPlace)
        public static PlacePresence At(TimeRule time, PlaceTimeFacts place, double? year, TimeMarkersSettings mode, string audience)
        {
            mode ??= new TimeMarkersSettings();
            var at = PlaceTimeRule.At(time, place, year);
            double alpha = Alpha(at.State, mode);
            bool gone = at.State == PlaceTimeState.Gone;
            var tag = !gone || at.LostIn == null || audience == TimeFixedRules.AudienceFun ? LostTagForm.None
                : mode.tag == TimeMarkerModes.Full ? LostTagForm.Full : mode.tag == TimeMarkerModes.Short ? LostTagForm.Short : LostTagForm.None;
            return new PlacePresence(at.State, alpha, at.State == PlaceTimeState.Before && alpha > 0, gone && mode.after == TimeMarkerModes.Hollow,
                tag, at.LostIn);
        }

        // Why a Wall Life use waits for the wall's time now ("" = it does not) (Lab life.timeWait): while a highlight's zoom is open the
        // city holds still, a use playing only at a zoom stop whose life is on or when its own When names a zoom; while the time is live
        // (the control open, or away from home) a place's own use waits before its place was built and once it is gone.
        // zoomStop: the zoom stop playing now (null: no zoom); placeState: its place's state at the wall's year (null: the wall's own use)
        public static string LifeWait(TimeZoomStop zoomStop, string zoomName, IReadOnlyList<TimeTag> when, bool live, PlaceTimeState? placeState)
        {
            bool namesZoom = when != null && when.Any(t => t != null && !string.IsNullOrEmpty(t.zoom));
            if (zoomStop != null && zoomStop.life != "on" && !namesZoom) return "the zoom's " + (zoomName ?? "").ToLowerInvariant() + ": the city holds still";
            if (!live || placeState == null) return "";
            return placeState == PlaceTimeState.Before ? "its place is not built yet" : placeState == PlaceTimeState.Gone ? "its place is gone" : "";
        }
    }
}
