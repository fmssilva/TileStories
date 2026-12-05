using System;

namespace TileStories.Services
{
    // Parallax, pure: a picture moves by a share of the scroll, inside its frame.
    // The shared kernel of the library's Parallax presets (0.18, soft 0.10): displacement = how far its row has scrolled (or its
    // distance to the view's centre), factor = the preset's share, room = how far the picture overhangs its frame (it never shows an
    // edge). MotionRule's "scroll effect": Calm plays it, Reduce Motion stills it at rest. The card's own parallax rules
    // (ElementMotionRule.ParallaxOffset, HeroMotionRule.Parallax) are the same shape and fold onto it later.
    public static class ParallaxRule
    {
        // The picture's offset (+ down, px) for a displacement under a form: Play moves it, every other form keeps it at rest
        public static double Offset(double displacement, double factor, double room, MotionForm form = MotionForm.Play)
        {
            if (form != MotionForm.Play || double.IsNaN(displacement)) return 0;
            double limit = Math.Max(0, room);
            return Math.Max(-limit, Math.Min(limit, displacement * factor));
        }
    }
}
