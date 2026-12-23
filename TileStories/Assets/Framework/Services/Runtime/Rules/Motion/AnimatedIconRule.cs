// The timing of an animated icon: its frame at time t.
// A smooth endless loop (U-ICONS-1, 23 Dez; replaces MD-137/341/626's two plays): frames at a fixed step, an optional hold on the
// rest frame each cycle; Reduce Motion shows the rest frame at once.
using System;

namespace TileStories.Services
{
    public readonly struct AnimatedIcon
    {
        public readonly int Frames;
        public readonly float Step;
        public readonly int Rest;
        public readonly float Hold;

        public AnimatedIcon(int frames, float step, int rest, float hold = 0f)
        {
            Frames = frames;
            Step = step;
            Rest = rest;
            Hold = hold;
        }

        public float Cycle => Frames * Step + Hold;
    }

    public static class AnimatedIconRule
    {
        public static readonly AnimatedIcon OnTheWall = new AnimatedIcon(4, 0.22f, 3, 0.4f);
        public static readonly AnimatedIcon Compose = new AnimatedIcon(6, 0.18f, 0);
        public static readonly AnimatedIcon Animate = new AnimatedIcon(8, 0.15f, 0);
        public static readonly AnimatedIcon Searching = new AnimatedIcon(8, 0.16f, 2);

        public static int FrameAt(float t, AnimatedIcon icon, bool reduceMotion)
        {
            if (reduceMotion || icon.Frames <= 0 || icon.Step <= 0f) return icon.Rest;
            float into = (float)(Math.Max(0.0, t) % icon.Cycle);
            int frame = (int)Math.Floor(into / icon.Step);
            return frame >= icon.Frames ? icon.Rest : frame;
        }
    }
}
