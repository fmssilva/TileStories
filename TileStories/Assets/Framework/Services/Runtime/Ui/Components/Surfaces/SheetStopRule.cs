// The App tab's sheet stops, for TsSheet and the card.
// One Back on a stops sheet: Full -> Half -> Peek; from Peek the sheet asks to close.
using UnityEngine;

namespace TileStories.Services
{
    public static class SheetStopRule
    {
        public enum Stop { Dismissed, Peek, Half, Full }

        public readonly struct Stops
        {
            public readonly float Peek;
            public readonly float Half;
            public readonly float Full;

            public Stops(float peek, float half, float full)
            {
                Peek = peek;
                Half = half;
                Full = full;
            }

            public float HeightOf(Stop stop) => stop switch
            {
                Stop.Peek => Peek,
                Stop.Half => Half,
                Stop.Full => Full,
                _ => 0f,
            };
        }

        public const float FlickHeightsPerSecond = 1.2f;

        public const float DismissBelowPeekRatio = 0.6f;

        public static Stops Compute(float availableHeight, float peekHeight, float halfRatio, float fullTopGap)
        {
            float available = Mathf.Max(0f, availableHeight);
            float ratio = Mathf.Clamp01(halfRatio);
            float full = Mathf.Max(0f, available - Mathf.Max(0f, fullTopGap));
            float peek = Mathf.Clamp(peekHeight, 0f, full);
            float half = Mathf.Clamp(available * ratio, peek, full);
            return new Stops(peek, half, full);
        }

        public static bool CoversScreenTop(Stop stop) => stop == Stop.Full;

        public static Stop BackFrom(Stop stop, bool oneStop) =>
            stop == Stop.Full ? (oneStop ? Stop.Peek : Stop.Half) : stop == Stop.Half ? Stop.Peek : Stop.Dismissed;

        public static bool RevealsBlocks(Stop stop) => stop == Stop.Half || stop == Stop.Full;

        public static Stop Snap(Stops stops, float height, float velocity, float availableHeight)
        {
            bool flick = availableHeight > 0f && Mathf.Abs(velocity) >= FlickHeightsPerSecond * availableHeight;
            if (flick)
            {
                if (velocity > 0f)
                    return height < stops.Peek ? Stop.Peek : height < stops.Half ? Stop.Half : Stop.Full;
                return height > stops.Half ? Stop.Half : height > stops.Peek ? Stop.Peek : Stop.Dismissed;
            }

            if (height < stops.Peek * DismissBelowPeekRatio) return Stop.Dismissed;
            Stop nearest = Stop.Peek;
            float best = Mathf.Abs(height - stops.Peek);
            if (Mathf.Abs(height - stops.Half) < best) { nearest = Stop.Half; best = Mathf.Abs(height - stops.Half); }
            if (Mathf.Abs(height - stops.Full) < best) nearest = Stop.Full;
            return nearest;
        }

        public static (Stop Stop, float Height) SnapFree(Stops stops, float height, float velocity, float availableHeight, float floor,
            float magnet = 0f, float magnetBelow = 0f)
        {
            if (magnet > 0f) floor = Mathf.Min(floor, magnet);
            floor = Mathf.Min(Mathf.Max(0f, floor), stops.Half);
            bool flick = availableHeight > 0f && Mathf.Abs(velocity) >= FlickHeightsPerSecond * availableHeight;
            if (flick)
            {
                var stop = Snap(stops, height, velocity, availableHeight);
                return (stop, stops.HeightOf(stop));
            }

            if (height < floor * DismissBelowPeekRatio) return (Stop.Dismissed, 0f);
            if (magnet > 0f && height < magnetBelow) return (Stop.Peek, Mathf.Min(magnet, stops.Half));
            if (height < floor) return (Stop.Peek, floor);
            if (height < stops.Half) return (Stop.Peek, height);
            if (Mathf.Approximately(height, stops.Half)) return (Stop.Half, stops.Half);
            return Mathf.Abs(height - stops.Half) <= Mathf.Abs(height - stops.Full) ? (Stop.Half, stops.Half) : (Stop.Full, stops.Full);
        }

        public static float Magnetise(float height, float magnet, float magnetBelow) => magnet > 0f && height < magnetBelow ? magnet : height;
    }
}
