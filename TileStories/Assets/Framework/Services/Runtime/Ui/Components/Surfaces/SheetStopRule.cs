using UnityEngine;

namespace TileStories.Services
{
    // The App tab's sheet stops: TsSheet's and the card's (its own options: CardSheetOptions, in Card). Where a sheet rests (_3.1 section 4):
    // peek (the compact header, or the dock's floor), half (<= the ratio the caller gives of the available height) and full (the
    // available height minus the top gap the caller leaves), and where a released drag goes: Snap to a stop (a flick, or the card's
    // stops) or SnapFree on the dock's free height (MD-191, MD-400).
    // Heights are in the sheet panel's own units; the view measures its container and hands them in. Pure: no Data, no Card.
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

        // A release faster than this many available-heights per second is a flick: it goes one stop further
        // in its direction even when the finger stopped closer to the old stop (a quick swipe, not a slow drag)
        public const float FlickHeightsPerSecond = 1.2f;

        // Released below this share of the peek height (not a flick): the visitor pulled it away -> close
        public const float DismissBelowPeekRatio = 0.6f;

        // The three stop heights. Half is `halfRatio` of the available height (the caller clamps it to its own range; here only 0..1),
        // never under peek; full never under half; nothing above the available height.
        public static Stops Compute(float availableHeight, float peekHeight, float halfRatio, float fullTopGap)
        {
            float available = Mathf.Max(0f, availableHeight);
            float ratio = Mathf.Clamp01(halfRatio);
            float full = Mathf.Max(0f, available - Mathf.Max(0f, fullTopGap));
            float peek = Mathf.Clamp(peekHeight, 0f, full);
            float half = Mathf.Clamp(available * ratio, peek, full);
            return new Stops(peek, half, full);
        }

        // Whether the sheet resting at `stop` covers the top of the screen, where the search bar sits (_3.1 step 6C): only
        // full does -- half is capped at 40% of the height. What sits there steps aside (SearchPanelsRule's topCovered).
        public static bool CoversScreenTop(Stop stop) => stop == Stop.Full;

        // Whether the sheet resting at `stop` shows anything below the header's top part: half and full do, peek (the compact
        // header only) and dismissed do not. A block's stage sits under the sheet there, still "inside" the scroll viewport's own
        // rectangle, so a live preview asks the stop (IBlockHost.Stop), not just the viewport (_3.1 10A.3-fix.1).
        public static bool RevealsBlocks(Stop stop) => stop == Stop.Half || stop == Stop.Full;

        // Where a released drag goes. `velocity` is the height's rate of change (+ = growing), in panel units per second.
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

        // Where a released drag goes on the dock's FREE height (MD-191, MD-400). A flick is the Snap of today, returned as its stop's
        // height. A slow release stays where it is between the floor (the dock's 3 cm, `floor`, in panel units) and Half; above Half
        // it goes to the nearer of Half and Full; below the floor it springs back to it, and well below (DismissBelowPeekRatio of the
        // floor) it closes. A floor above Half (a short screen) is Half.
        // A magnet (the client's one fitting height, e.g. Media's one row of tiles, MD-700): a slow release under `magnetBelow` rests at
        // `magnet` (Magnetise), and the floor is never above it.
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

        // A resting height under `magnetBelow` drawn to `magnet` (a dock opened or toggled low fits its one row); no magnet: as it is
        public static float Magnetise(float height, float magnet, float magnetBelow) => magnet > 0f && height < magnetBelow ? magnet : height;
    }
}
