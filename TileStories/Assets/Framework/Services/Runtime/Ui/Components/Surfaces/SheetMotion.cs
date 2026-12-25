// A sheet's height, stops and drag: the dock's and the card's engine.
// The item panel's too (U-KIT-ITEM): a client Snap decides the release, else the stops do.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class SheetMotion
    {
        public VisualElement Surface { get; }
        public SheetDrag Drag { get; }
        public SheetStopRule.Stops Stops { get; private set; }
        public SheetStopRule.Stop Stop { get; private set; } = SheetStopRule.Stop.Dismissed;
        public float TargetHeight { get; private set; }
        public bool FreeHeight { get; set; }
        public float Floor { get; set; }
        public Func<float> Available { get; set; } = () => 0f;
        public Func<(float Height, float Below)> Magnet { get; set; }
        public Func<float, float, (SheetStopRule.Stop Stop, float Height)> Snap { get; set; }

        public event Action<SheetStopRule.Stop, float> Released;
        public event Action<SheetStopRule.Stop> StopChanged;
        public event Action<float> HeightChanged;
        public event Action Tapped;

        public SheetMotion(VisualElement surface, string draggingClass)
        {
            Surface = surface;
            Drag = new SheetDrag(this, draggingClass);
        }

        public void SetStops(SheetStopRule.Stops stops) => Stops = stops;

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
            if (Snap != null) (stop, height) = Snap(TargetHeight, velocity);
            else if (FreeHeight) (stop, height) = SheetStopRule.SnapFree(Stops, TargetHeight, velocity, available, Floor, magnet.Height, magnet.Below);
            else
            {
                stop = SheetStopRule.Snap(Stops, TargetHeight, velocity, available);
                height = Stops.HeightOf(stop);
            }
            Released?.Invoke(stop, height);
        }
    }
}
