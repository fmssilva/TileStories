// On tap's depth: each piece's z by layer, refits and the joint.
// The Lab's on-tap.js tapDepth (L3b-L3c; Compose › Lift): flat z 0; lifted one plane at panelCm (the Wall panel class's In front of the wall, WorldDepth.PanelCm when empty) capped at LiftMaxCm, in the flat frame's px per cm; layered: each piece its own World Space UIDocument at its share (layer_k), the camera's own parallax.
// A lift whose seen box (fits, the host measures) leaves the band is lowered (x 0.6, at most 4 times, while over 0.5 px); the line meets the words' plane (layered) or the panel's; the lean (--ts-lean x yaw, clamped) is off while layered or hinged (facing.HingeDeg, OT-90).
using System;

namespace TileStories.Wall
{
    public static class OnTapDepthRule
    {
        public const int MaxRefits = 4;
        public const double RefitK = 0.6;

        public static TapDepth Of(string lift, TapFacing facing, double yawDeg, double leanK, double leanMaxDeg, double pxPerCm, Func<double, bool> fits, TapLayerK layerK = null, double panelCm = WorldDepth.PanelCm)
        {
            var K = layerK ?? OnTapDecl.LayerK;
            double cm = lift == "flat" ? 0 : Math.Min(panelCm, OnTapDecl.LiftMaxCm), px = cm * pxPerCm;
            bool layered = lift == "layered";
            double lean = Math.Max(-1, Math.Min(1, leanK)) * yawDeg;
            lean = layered ? 0 : Math.Max(-leanMaxDeg, Math.Min(leanMaxDeg, lean));
            if (facing.HingeDeg != 0) lean = 0;
            double z = px;
            int refits = 0;
            for (int i = 0; i < MaxRefits && z > 0.5 && fits != null && !fits(z); i++)
            {
                z *= RefitK;
                refits++;
            }
            return new TapDepth(px, z, layered ? z * K.Pic : z, layered ? z * K.Words : z, layered ? z * K.Btns : z, z != 0 ? z * (layered ? K.Words : 1) : 0, lean, layered, refits);
        }
    }
}
