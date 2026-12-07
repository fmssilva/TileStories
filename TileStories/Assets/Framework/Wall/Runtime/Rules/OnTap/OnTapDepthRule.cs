// On tap's depth: each piece's z by layer, refits and the joint
using System;

namespace TileStories.Wall
{
    // How far the float stands off the wall (the Lab's on-tap.js tapDepth, rounds L3b-L3c; Compose › Lift; TAP_DECL.lift_cm, lift_max_cm,
    // layer_k). Flat: z 0. Lifted: one plane at LiftCm (capped at LiftMaxCm) of the wall's px per cm. Layered: each piece its own World
    // Space UIDocument at its share of the lift (the picture, the words, the buttons), the AR camera's own parallax. A lift whose seen box
    // leaves the screen's band is lowered (x 0.6, at most 4 times, while over 0.5 px); the line meets the words' plane (layered) or the
    // panel's. The lean toward the phone (LeanToCameraRule's: --ts-lean x yaw, clamped to --ts-lean-max) is off while layered or hinged.
    public static class OnTapDepthRule
    {
        public const int MaxRefits = 4;
        public const double RefitK = 0.6;

        // lift the plan's Lift; facing the turn now (its HingeDeg: WallPanelTurnRule.Turn for the Wall panel class, OT-90); leanK and leanMaxDeg the theme's lean; pxPerCm the flat frame's
        // px per real cm; fits(z): the float's seen box at z inside the band (the host measures)
        public static TapDepth Of(string lift, TapFacing facing, double yawDeg, double leanK, double leanMaxDeg, double pxPerCm, Func<double, bool> fits, TapLayerK layerK = null)
        {
            var K = layerK ?? OnTapDecl.LayerK;
            double cm = lift == "flat" ? 0 : Math.Min(OnTapDecl.LiftCm, OnTapDecl.LiftMaxCm), px = cm * pxPerCm;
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
