// How high the dock stands, in centimetres and panel units (MD-191, MD-400).
// Its room ends at the nav bar's top (U-KIT-DOCK-ROOM).
using UnityEngine;

namespace TileStories.Services
{
    public static class DockHeightRule
    {
        public const float FloorCm = 3f;

        public const float PtPerCm = 160f / 2.54f;

        public static float ToPt(float cm) => cm * PtPerCm;

        public static float Clamp(float cm, float availablePt)
        {
            float half = Mathf.Max(0f, availablePt) / 2f / PtPerCm;
            return Mathf.Clamp(cm, FloorCm, Mathf.Max(FloorCm, half));
        }

        public static float Inset(float layerTop, float layerBottom, float localHeight, float barTop)
        {
            float world = layerBottom - layerTop;
            if (float.IsNaN(barTop) || float.IsNaN(world) || world <= 0f || barTop <= layerTop || barTop >= layerBottom) return 0f;
            return (layerBottom - barTop) * (localHeight / world);
        }

        public static float Toggle(float currentCm, float blockCm, float halfCm) => Mathf.Abs(currentCm - blockCm) < 0.1f ? halfCm : blockCm;

        public static float DefaultCm(float own, float family, float framework) => own >= 0f ? own : family >= 0f ? family : framework;
    }
}
