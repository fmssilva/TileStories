// The world's one draw order: wall marks under pieces, controls on top.
// Each world renderer's sortingOrder by band (U-WC2-MARK): the flat wall's photo < the lines < the wall's marks (markers, clusters, labels, leader lines; their prefabs at Marks) < laid pieces < floating pieces < the wall panel (On tap, the card) < the piece's controls; inside a piece band by Order, the held one last, a shadow just under its own body.
// The screen documents (the bar, the piece's buttons, Azu) draw over every world renderer anyway. Tuck: the piece's own place medallion pushed to the piece's nearest edge, Peek of it showing (the tab), never on the edge its bar sits on (BarEdge; no bar: any edge); Inside is the one point-in-piece test (WorldPiece.Holds); a sixth piece in a band shares the top rank (Ranks).
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    public readonly struct StackPiece
    {
        public readonly int Order;
        public readonly bool Laid, Held;

        public StackPiece(int order, bool laid, bool held) => (Order, Laid, Held) = (order, laid, held);
    }

    public enum TabEdge { None, Left, Right, Top, Bottom }

    public static class WorldStackRule
    {
        public const int Wall = -100, LineHalo = -20, LineCore = -19, Marks = 0, Laid = 10, Floating = 20, Panel = 50, Controls = 60;
        public const int Ranks = 5;
        public const float Peek = 0.5f;

        public static int Body(bool laid, int rank) => (laid ? Laid : Floating) + 2 * Mathf.Clamp(rank, 0, Ranks - 1) + 1;

        public static int Shadow(bool laid, int rank) => Body(laid, rank) - 1;

        public static int Rank(IReadOnlyList<StackPiece> pieces, int i)
        {
            var me = pieces[i];
            int rank = 0;
            for (int j = 0; j < pieces.Count; j++)
            {
                if (j == i || pieces[j].Laid != me.Laid) continue;
                var o = pieces[j];
                bool under = o.Held != me.Held ? me.Held : o.Order < me.Order;
                if (under) rank++;
            }
            return rank;
        }

        public static int[] Bodies(IReadOnlyList<StackPiece> pieces)
        {
            var o = new int[pieces.Count];
            for (int i = 0; i < o.Length; i++) o[i] = Body(pieces[i].Laid, Rank(pieces, i));
            return o;
        }

        public static bool Inside(IReadOnlyList<Vector2> quad, Vector2 p)
        {
            bool inside = false;
            for (int i = 0, j = quad.Count - 1; i < quad.Count; j = i++)
                if ((quad[i].y > p.y) != (quad[j].y > p.y) && p.x < (quad[j].x - quad[i].x) * (p.y - quad[i].y) / (quad[j].y - quad[i].y) + quad[i].x) inside = !inside;
            return inside;
        }

        public static bool Covered(IReadOnlyList<Vector2> quad, Vector2 p, float radiusPx, bool wasTucked)
        {
            if (quad == null || quad.Count < 3) return false;
            bool inside = Inside(quad, p);
            return inside || wasTucked && EdgeDistance(quad, p) < radiusPx;
        }

        public static TabEdge BarEdge(Rect seen, Rect? bar) => bar is Rect b ? b.center.y < seen.center.y ? TabEdge.Top : TabEdge.Bottom : TabEdge.None;

        public static TabEdge Edge(Rect box, Vector2 p, Rect screen, TabEdge bar)
        {
            var best = TabEdge.None;
            float bestD = float.MaxValue;
            void Try(TabEdge e, float d, bool seen)
            {
                if (e == bar || !seen || d >= bestD) return;
                best = e;
                bestD = d;
            }
            Try(TabEdge.Left, p.x - box.xMin, box.xMin > screen.xMin);
            Try(TabEdge.Right, box.xMax - p.x, box.xMax < screen.xMax);
            Try(TabEdge.Top, box.yMax - p.y, box.yMax < screen.yMax);
            Try(TabEdge.Bottom, p.y - box.yMin, box.yMin > screen.yMin);
            return best;
        }

        public static Vector2 Tuck(Rect box, Vector2 p, float radiusPx, Rect screen, TabEdge bar)
        {
            float out_ = (2f * Peek - 1f) * radiusPx;
            switch (Edge(box, p, screen, bar))
            {
                case TabEdge.Left: return new Vector2(box.xMin - out_ - p.x, Mathf.Clamp(p.y, box.yMin, box.yMax) - p.y);
                case TabEdge.Right: return new Vector2(box.xMax + out_ - p.x, Mathf.Clamp(p.y, box.yMin, box.yMax) - p.y);
                case TabEdge.Top: return new Vector2(Mathf.Clamp(p.x, box.xMin, box.xMax) - p.x, box.yMax + out_ - p.y);
                case TabEdge.Bottom: return new Vector2(Mathf.Clamp(p.x, box.xMin, box.xMax) - p.x, box.yMin - out_ - p.y);
                default: return Vector2.zero;
            }
        }

        private static float EdgeDistance(IReadOnlyList<Vector2> q, Vector2 p)
        {
            float best = float.MaxValue;
            for (int i = 0, j = q.Count - 1; i < q.Count; j = i++)
            {
                Vector2 a = q[j], b = q[i], ab = b - a;
                float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                best = Mathf.Min(best, Vector2.Distance(p, a + t * ab));
            }
            return best;
        }
    }
}
