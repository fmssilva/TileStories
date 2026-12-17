using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The Sub-row's top line as pure geometry (DC-60/82, OT-77/127, A16, AT-219): one line on the row's top edge. Straight (the rule
    // edge, sweep 0) it runs between the two corner radii with round ends; on an arc edge it runs to the corners and turns down each one
    // by the sweep (90 = to the tips of the side), its ink fading along the turn by the fade share (0 = whole, 1 = clear at the end).
    public static class SubRowEdgeRule
    {
        public readonly struct Turn
        {
            public readonly float From, To, Alpha;
            public Turn(float from, float to, float alpha) { From = from; To = to; Alpha = alpha; }
        }

        public readonly struct Edge
        {
            public readonly float X0, X1, Y, Radius;
            public readonly Vector2 LeftCentre, RightCentre;
            public readonly List<Turn> Right, Left;
            public bool Drawn => X1 > X0;

            public Edge(float x0, float x1, float y, float radius, Vector2 left, Vector2 right, List<Turn> rightTurns, List<Turn> leftTurns)
            {
                X0 = x0; X1 = x1; Y = y; Radius = radius; LeftCentre = left; RightCentre = right; Right = rightTurns; Left = leftTurns;
            }
        }

        public const int StepsPerQuarter = 12;

        public static Edge Of(float w, float corner, float line, float sweep, float fade)
        {
            var none = new Edge(0f, 0f, 0f, 0f, default, default, new List<Turn>(), new List<Turn>());
            if (float.IsNaN(w) || w < 1f || line <= 0f) return none;
            float r = Mathf.Min(corner, w / 2f) - line / 2f;
            float y = line / 2f;
            sweep = Mathf.Clamp(sweep, 0f, 90f);
            fade = Mathf.Clamp01(fade);
            if (r <= 0f) return new Edge(line / 2f, w - line / 2f, y, 0f, default, default, new List<Turn>(), new List<Turn>());
            float x0 = line / 2f + r, x1 = w - line / 2f - r;
            if (sweep <= 0f) return new Edge(x0 + line / 2f, x1 - line / 2f, y, r, default, default, new List<Turn>(), new List<Turn>());
            var right = new List<Turn>();
            var left = new List<Turn>();
            int steps = Mathf.Max(1, Mathf.RoundToInt(StepsPerQuarter * sweep / 90f));
            for (int i = 0; i < steps; i++)
            {
                float a0 = sweep * i / steps, a1 = sweep * (i + 1) / steps;
                float alpha = Mathf.Lerp(1f, 1f - fade, (i + 0.5f) / steps);
                right.Add(new Turn(-90f + a0, -90f + a1, alpha));
                left.Add(new Turn(-90f - a1, -90f - a0, alpha));
            }
            return new Edge(x0, x1, y, r, new Vector2(x0, y + r), new Vector2(x1, y + r), right, left);
        }
    }
}
