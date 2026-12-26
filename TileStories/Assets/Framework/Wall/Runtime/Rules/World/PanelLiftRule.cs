// A wall panel's distance off the wall and its layered parts' shift.
// Flat on the wall; Raised one plane at the Wall panel class's In front of the wall (empty: WorldDepth.PanelCm), never past the client's cap (On tap 12 cm, OT-36); Layered: the panel and its line at its base share of that plane,
// each part at its own share, slid across by the angle it is seen at (parallax), at most maxPx. Pure; the panel applies it every frame (WorldPanel); the panel's one depth owner (U-CL-WALL), PanelLiftRuleTests.
using System;

namespace TileStories.Wall
{
    public enum PanelLift { Flat, Raised, Layered }

    public static class PanelLiftRule
    {
        public static PanelLift Of(string pick) => pick == "flat" ? PanelLift.Flat : pick == "layered" ? PanelLift.Layered : PanelLift.Raised;

        public static double PlaneCm(PanelLift lift, double cellCm, double capCm) => lift == PanelLift.Flat ? 0 : Math.Max(0, Math.Min(cellCm, capCm));

        public static double PanelCm(PanelLift lift, double cellCm, double capCm, double baseShare)
        {
            double z = PlaneCm(lift, cellCm, capCm);
            return lift == PanelLift.Layered ? z * baseShare : z;
        }

        public static double ShiftPx(PanelLift lift, double cellCm, double capCm, double baseShare, double share, double pxPerCm, double seenDeg, double maxPx)
        {
            if (lift != PanelLift.Layered) return 0;
            double z = PlaneCm(lift, cellCm, capCm), k = pxPerCm * Math.Tan(seenDeg * Math.PI / 180);
            return Math.Max(-maxPx, Math.Min(maxPx, -(z * share - z * baseShare) * k));
        }
    }
}
