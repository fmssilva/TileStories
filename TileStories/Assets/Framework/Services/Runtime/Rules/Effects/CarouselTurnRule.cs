using System;

namespace TileStories.Services
{
    // A carousel's turn, pure: the leaving and coming slides' poses over time.
    // Swipe: the next slides in as the current slides out (one width each way); Card deck: the top card flies off, tilting, as the
    // next rises from just under it; Cross-fade: one dissolves into the other. dir = +1 to the next, -1 back. Forms (MotionRule's
    // "transition"): Fade = a crossfade with zero travel; Cut / Still / Off = the next at once. Card deck's numbers are V7e's
    // (provisional).
    public static class CarouselTurnRule
    {
        // Card deck: how far past its width the top card flies, its tilt (degrees), the scale the next card rises from
        private const double DeckFly = 1.1;
        private const double DeckTiltDeg = 8;
        private const double DeckUnder = 0.94;

        // The leaving and coming slides' poses for preset `key` at time t (0..1), width = the slide's width in px
        public static (EffectPose leaving, EffectPose coming) At(string key, MotionForm form, double t, string ease, double width, int dir = 1)
        {
            t = Math.Max(0, Math.Min(1, t));
            double d = dir < 0 ? -1 : 1;
            switch (form)
            {
                case MotionForm.Play:
                    break;
                case MotionForm.Fade:
                case MotionForm.Hold:
                    return (new EffectPose(1 - t, 0, 0, 1, 1, 0), new EffectPose(t, 0, 0, 1, 1, 0));
                default:
                    return (new EffectPose(0, 0, 0, 1, 1, 0), EffectPose.Rest);
            }
            double p = EffectCurveRule.Ease(ease, t);
            switch (key)
            {
                case "swipe":
                    return (new EffectPose(1, -d * width * p, 0, 1, 1, 0), new EffectPose(1, d * width * (1 - p), 0, 1, 1, 0));
                case "card_deck":
                {
                    double under = EffectCurveRule.Lerp(DeckUnder, 1, p);
                    return (new EffectPose(1 - p, -d * width * DeckFly * p, 0, 1, 1, -d * DeckTiltDeg * p), new EffectPose(1, 0, 0, under, under, 0));
                }
                case "cross_fade":
                    return (new EffectPose(1 - p, 0, 0, 1, 1, 0), new EffectPose(p, 0, 0, 1, 1, 0));
                default:
                    throw new ArgumentException("effects: \"" + key + "\" is no carousel turn (swipe, card_deck, cross_fade)");
            }
        }
    }
}
