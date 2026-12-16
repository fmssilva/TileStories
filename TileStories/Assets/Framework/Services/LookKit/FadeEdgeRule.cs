using System.Collections.Generic;
using UnityEngine;

namespace TileStories.LookKit
{
    // Which edges of a scroller fade.
    public enum FadeEdges { None = 0, Start = 1, End = 2, Both = 3 }

    // How a fade is drawn: Ink = a band of the real ground colour, Mask = the content's own alpha.
    public enum FadeMode { Ink, Mask }

    // One fade owner: every scroller asks here; FadePainter draws Ink; Mask = per-child opacity (U-MD2b).
    // Which edges have more content (with 1 pt of slack), how wide the fade is (the strip's, the theme's --ts-fade-strip its client passes,
    // else the component's own), and the two ways
    // to draw it: Ink = the real ground colour at its own alpha (never denser than the ground; FadeOptions for FadePainter) over a plain
    // ground, Mask = the content's alpha (AlphaAt) over glass or the camera, where a painted band would show as a white strip (MD-65, 170, 306,
    // 382). Pure.
    public static class FadeEdgeRule
    {
        // Start when content hides before the viewport, End when it hides after it
        public static FadeEdges Edges(float scroll, float viewport, float content, float slack = 1f)
        {
            var e = FadeEdges.None;
            if (scroll > slack) e |= FadeEdges.Start;
            if (scroll + viewport < content - slack) e |= FadeEdges.End;
            return e;
        }

        // The component's own width, else the strip's (`strip`: the theme's --ts-fade-strip, read by the kit part that fades)
        public static float Width(float own, float strip) => own > 0f ? own : strip;

        // Over glass or the camera the content fades (Mask); over a plain ground a band of its colour does (Ink)
        public static FadeMode ModeOver(bool overGlassOrCamera) => overGlassOrCamera ? FadeMode.Mask : FadeMode.Ink;

        // The ground at its own alpha at each fading edge, clear inward; hard clear on the far side of each band. No fading edge: no stops
        public static FadeOptions Ink(Color ground, FadeEdges edges, float length, float width, bool across)
        {
            var stops = new List<FadeStop>();
            if (edges == FadeEdges.None || length <= 0f) return new FadeOptions(stops, across);
            float w = Mathf.Clamp(width, 0f, length * 0.5f);
            var clear = ground;
            clear.a = 0f;
            bool start = (edges & FadeEdges.Start) != 0, end = (edges & FadeEdges.End) != 0;
            stops.Add(new FadeStop(0f, start ? ground : clear));
            if (start) stops.Add(new FadeStop(w, clear));
            if (end) stops.Add(new FadeStop(length - w, clear));
            stops.Add(new FadeStop(length, end ? ground : clear));
            return new FadeOptions(stops, across);
        }

        // The content's alpha at x of a `length` scroller: 1 inside, linear to 0 at a fading edge
        public static float AlphaAt(float x, float length, FadeEdges edges, float width)
        {
            float w = Mathf.Max(0.0001f, Mathf.Min(width, length * 0.5f));
            float a = 1f;
            if ((edges & FadeEdges.Start) != 0) a = Mathf.Min(a, x / w);
            if ((edges & FadeEdges.End) != 0) a = Mathf.Min(a, (length - x) / w);
            return Mathf.Clamp01(a);
        }
    }
}
