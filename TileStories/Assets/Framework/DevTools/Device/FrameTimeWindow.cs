using System;
using System.Globalization;

namespace TileStories.DevTools
{
    // The last N frame times and what the device read-out shows of them: the average in ms, the frames per second it means and the
    // worst frame of the window (a hitch the average hides). Plain C#: the read-out feeds it Time.unscaledDeltaTime each frame.
    public sealed class FrameTimeWindow
    {
        private readonly float[] _seconds;
        private int _count;
        private int _next;

        public FrameTimeWindow(int size)
        {
            if (size < 1) throw new ArgumentOutOfRangeException(nameof(size));
            _seconds = new float[size];
        }

        public int Count => _count;

        // Add one frame's time (seconds); the oldest drops out once the window is full
        public void Add(float seconds)
        {
            _seconds[_next] = Math.Max(0f, seconds);
            _next = (_next + 1) % _seconds.Length;
            if (_count < _seconds.Length) _count++;
        }

        // The window's average frame time in ms (0 when empty)
        public float AverageMs
        {
            get
            {
                if (_count == 0) return 0f;
                float sum = 0f;
                for (int i = 0; i < _count; i++) sum += _seconds[i];
                return sum / _count * 1000f;
            }
        }

        // The window's longest frame in ms
        public float WorstMs
        {
            get
            {
                float worst = 0f;
                for (int i = 0; i < _count; i++) worst = Math.Max(worst, _seconds[i]);
                return worst * 1000f;
            }
        }

        // The frames per second the average means (0 when empty)
        public float Fps => AverageMs > 0f ? 1000f / AverageMs : 0f;

        // The read-out's one line: "16.7 ms  60 fps  worst 33.4 ms"
        public string Text() => _count == 0
            ? "-- ms"
            : string.Format(CultureInfo.InvariantCulture, "{0:0.0} ms  {1:0} fps  worst {2:0.0} ms", AverageMs, Fps, WorstMs);
    }
}
