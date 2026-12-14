using System;

namespace TileStories.Services
{
    // The timing of an animated icon (MD-137, 341, 386): which frame shows at time t.
    // Frames per cycle, the cycle's length, how many loops, and the frame it rests on. Reduce Motion shows the rest frame at once. On the
    // wall and Compose move like the Animate (MD-626) and rest on their still glyph (frame 0). Pure.
    public readonly struct AnimatedIcon
    {
        public readonly int Frames;
        public readonly float Cycle;
        public readonly int Loops;
        public readonly int Rest;

        public AnimatedIcon(int frames, float cycle, int loops, int rest)
        {
            Frames = frames;
            Cycle = cycle;
            Loops = loops;
            Rest = rest;
        }
    }

    public static class AnimatedIconRule
    {
        // The Animate icon: a ball bouncing in a film frame, 6 frames, 0.9 s, 2 loops, resting on the 3rd
        public static readonly AnimatedIcon Animate = new AnimatedIcon(6, 0.9f, 2, 2);
        public static readonly AnimatedIcon OnTheWall = new AnimatedIcon(6, 0.9f, 2, 0);
        public static readonly AnimatedIcon Compose = new AnimatedIcon(6, 0.9f, 2, 0);

        // When the icon stops moving
        public static float Ends(AnimatedIcon icon) => icon.Cycle * icon.Loops;

        // The frame at t seconds from the start
        public static int FrameAt(float t, AnimatedIcon icon, bool reduceMotion)
        {
            if (reduceMotion || icon.Frames <= 0 || icon.Cycle <= 0f || t >= Ends(icon)) return icon.Rest;
            int frame = (int)Math.Floor(Math.Max(0f, t) / icon.Cycle * icon.Frames);
            return frame % icon.Frames;
        }
    }
}
