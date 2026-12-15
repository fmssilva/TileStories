using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A sheet's height, stops and drag: the engine of the dock and the card.
    // The surface the host hands in is sized by its height (style.height, a USS transition animates a rest); the stops are SheetStopRule's
    // for the height the host measures; a drag (SheetDrag) holds it at the finger and a release snaps to a stop (SheetStopRule.Snap) or, with
    // FreeHeight on (the dock, MD-191, MD-400), rests where it is between the floor and Half, or at the client's Magnet
    // (SheetStopRule.SnapFree). The host decides what a stop means (Released): the card hides at Dismissed and keeps its own stop rules;
    // the dock rests. Plain C#, no look of its own.
    public sealed class SheetMotion
    {
        public VisualElement Surface { get; }
        public SheetDrag Drag { get; }
        public SheetStopRule.Stops Stops { get; private set; }
        public SheetStopRule.Stop Stop { get; private set; } = SheetStopRule.Stop.Dismissed;
        // The height the surface is set to (it animates there); a drag writes it directly
        public float TargetHeight { get; private set; }
        // Free height (the dock): a slow release rests anywhere between Floor and Half; off (the card): it snaps to a stop
        public bool FreeHeight { get; set; }
        // The free height's floor, in panel units (the dock's Peek 3 cm)
        public float Floor { get; set; }
        // The height the stops divide (the layer's), measured by the host
        public Func<float> Available { get; set; } = () => 0f;
        // The free height's magnet (SheetStopRule.SnapFree): the client's fitting height and the height under which it draws; null = none
        public Func<(float Height, float Below)> Magnet { get; set; }

        // A release found its rest: the stop and the height it rests at (Dismissed: pulled away)
        public event Action<SheetStopRule.Stop, float> Released;
        // The rest stop changed (SetStop)
        public event Action<SheetStopRule.Stop> StopChanged;
        // The height changed: a rest, a drag step (the grid listens, U-MD4b)
        public event Action<float> HeightChanged;
        // A press on a drag area that was a tap (TapRule), not a drag; with no listener the press settles like any release
        public event Action Tapped;

        // `draggingClass` sits on the surface while a finger holds it (the host's USS zeroes the transition)
        public SheetMotion(VisualElement surface, string draggingClass)
        {
            Surface = surface;
            Drag = new SheetDrag(this, draggingClass);
        }

        public void SetStops(SheetStopRule.Stops stops) => Stops = stops;

        // Rest at `stop` (no height written for Dismissed: the host hides)
        public void SetStop(SheetStopRule.Stop stop)
        {
            if (stop == Stop) return;
            Stop = stop;
            StopChanged?.Invoke(stop);
        }

        public void ApplyHeight(float height)
        {
            TargetHeight = height;
            Surface.style.height = height;
            HeightChanged?.Invoke(height);
        }

        // Where the finger let go: the stop and height the drag and its speed point at
        internal void Release(float velocity, bool tap)
        {
            if (tap && Tapped != null)
            {
                Tapped();
                return;
            }
            float available = Available();
            SheetStopRule.Stop stop;
            float height;
            var magnet = Magnet?.Invoke() ?? (0f, 0f);
            if (FreeHeight) (stop, height) = SheetStopRule.SnapFree(Stops, TargetHeight, velocity, available, Floor, magnet.Height, magnet.Below);
            else
            {
                stop = SheetStopRule.Snap(Stops, TargetHeight, velocity, available);
                height = Stops.HeightOf(stop);
            }
            Released?.Invoke(stop, height);
        }
    }
}
