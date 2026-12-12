using UnityEngine;

namespace TileStories.Services
{
    // How high the dock stands, in centimetres on the screen and in the sheet's panel units (MD-191, MD-400). The dock is free in height:
    // from its floor (3 cm) to half of what is available; a tap on its handle toggles between the block's own height and half the screen.
    // Pure: the caller hands in the numbers (the card's data gives the block's cm, CardDockRule).
    public static class DockHeightRule
    {
        // The dock's lowest height, in cm (the Peek 3 cm stop)
        public const float FloorCm = 3f;

        // Panel units (dp) per cm on the screen: 160 dp an inch
        public const float PtPerCm = 160f / 2.54f;

        public static float ToPt(float cm) => cm * PtPerCm;

        // A height in cm kept between the floor and half the available height (in panel units); on a screen too short for both, the floor wins
        public static float Clamp(float cm, float availablePt)
        {
            float half = Mathf.Max(0f, availablePt) / 2f / PtPerCm;
            return Mathf.Clamp(cm, FloorCm, Mathf.Max(FloorCm, half));
        }

        // A tap on the handle: at the block's height it opens to half the screen, anywhere else it goes to the block's height
        public static float Toggle(float currentCm, float blockCm, float halfCm) => Mathf.Abs(currentCm - blockCm) < 0.1f ? halfCm : blockCm;

        // A block's own height when it has one (>= 0), else its family's (>= 0), else the framework's
        public static float DefaultCm(float own, float family, float framework) => own >= 0f ? own : family >= 0f ? family : framework;
    }
}
