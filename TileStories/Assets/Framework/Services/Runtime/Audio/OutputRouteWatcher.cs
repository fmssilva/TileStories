namespace TileStories.Services
{
    // The Android fallback for a missed Bluetooth disconnect, pure logic.
    // A poll (MediaAudioPlayer, behind audio_android_output_poll) reports A2DP on or off; true to false is a disconnect.
    public sealed class OutputRouteWatcher
    {
        public const float PollSeconds = 1.5f;

        private bool _known;
        private bool _last;

        public bool Observe(bool bluetoothOutputOn)
        {
            bool dropped = _known && _last && !bluetoothOutputOn;
            _known = true;
            _last = bluetoothOutputOn;
            return dropped;
        }

        public void Reset() => _known = false;
    }
}
