namespace TileStories.Media
{
    // When the mini-player on the wall is drawn (_3.1 step 9A, spec section 2 point 5): an audio started in the card keeps playing after
    // the card closes ("Keep Audio Playing", card_settings.container.keep_audio_on_close) and a small player stays on the wall until it
    // ends or another audio replaces it. Pure.
    public static class MiniPlayerRule
    {
        // Drawn while an audio is active (playing or paused), the wall keeps it, and no card is open to hold its own player
        public static bool IsVisible(bool audioActive, bool keepAudioOnClose, bool cardOpen) => audioActive && keepAudioOnClose && !cardOpen;

        // What closing (or switching away from) a card does to the audio that belongs to it: with Keep Audio Playing off the card's audio
        // stops with the card; audio that belongs to the card now being shown is never stopped
        public static bool StopsWithCard(bool keepAudioOnClose, string audioPoiId, string cardPoiIdNowShown) =>
            !keepAudioOnClose && audioPoiId != null && audioPoiId != cardPoiIdNowShown;

        // A Media item's sound left playing (MD-274, 287, 389): the Mini shows it while no item page and no card is open (under the card it
        // plays on with no Mini, MD-491)
        public static bool MediaShows(bool mediaActive, bool pageOpen, bool cardOpen) => mediaActive && !pageOpen && !cardOpen;

        // The Mini's line for a Media item: «2 of 3 · 1:28» (the item's place in its list, `ofFormat` = "{0} of {1}"), only the time for
        // an item alone or out of its list
        public static string MediaLine(int index, int count, float position, string ofFormat)
        {
            string time = Services.AudioTimeRule.Format(position);
            if (count < 2 || index < 0 || index >= count || string.IsNullOrEmpty(ofFormat)) return time;
            return string.Format(ofFormat, index + 1, count) + " \u00b7 " + time;
        }
    }
}
