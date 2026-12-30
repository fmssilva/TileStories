using UnityEngine;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Find
{
    // Policy + presentation-decisions for the voice-search "listening/processing" indicator
    // (spec _2.6 section 12). Decouples the indicator STYLE (config-driven via
    // select_filter_search.voice.indicator_style) from the search bar: the view owns the
    public sealed class VoiceActivityIndicatorView
    {
        public enum IndicatorStyle { MicText, ListenBar }

        public const string MicTextStyleName = SelectFilterSearchOptions.IndicatorMicText;
        public const string ListenBarStyleName = SelectFilterSearchOptions.IndicatorListenBar;

        public static string ListenBarLabel => AppWords.Get("find_listening");

        private static bool s_unknownStyleLogged;

        public static void ResetStaticState() => s_unknownStyleLogged = false;

        private readonly IndicatorStyle _style;

        public static IndicatorStyle ParseStyle(string raw)
        {
            if (string.IsNullOrEmpty(raw) || raw == MicTextStyleName)
                return IndicatorStyle.MicText;
            if (raw == ListenBarStyleName)
                return IndicatorStyle.ListenBar;

            if (!s_unknownStyleLogged)
            {
                s_unknownStyleLogged = true;
                Debug.LogWarning($"[VoiceIndicator] unknown voice indicator_style \"{raw}\"; defaulting to {MicTextStyleName}.");
            }
            return IndicatorStyle.MicText;
        }

        public VoiceActivityIndicatorView(string style)
        {
            _style = ParseStyle(style);
        }

        public IndicatorStyle Style => _style;

        public static bool IsVoiceActive(VoiceSearchState state) =>
            state == VoiceSearchState.Listening || state == VoiceSearchState.Processing;

        public string MicLabelForState(VoiceSearchState state) => IsVoiceActive(state) ? "..." : "Mic";

        public bool IsBarVisible(VoiceSearchState state) => IsVoiceActive(state);
    }
}
