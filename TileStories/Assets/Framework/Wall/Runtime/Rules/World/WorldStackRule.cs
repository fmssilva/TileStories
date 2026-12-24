// The world's one draw order: distance from the wall, then bands.
// U-WC2-DEPTH (§20g A): markers, clusters, labels and floating pieces sort by their real distance from the wall (Depth: 0.5 cm steps, a piece over a mark at the same step), right from any view for planes parallel to the wall; bands only where depth ties or lies: the flat wall's photo < the lines < (depth) < the held piece < the wall panel < the piece's controls; a snapped piece sorts as the wall's skin (SkinCm, over the marks). Inside a step by Order, a shadow just under its body; screen documents draw over every world renderer.
// Tuck: the piece's own place medallion pushed to the piece's nearest edge, Peek of it showing (the tab), never on the edge its bar sits on (BarEdge; no bar: any edge); Inside is the one point-in-piece test (WorldPiece.Holds); Layers is the read-only table 1.2.8 shows.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    public readonly struct StackPiece
    {
        public readonly int Order;
        public readonly bool Laid, Held;
        public readonly float Cm;

        public StackPiece(int order, bool laid, bool held, float cm = WorldDepth.FrontCm) => (Order, Laid, Held, Cm) = (order, laid, held, cm);
    }

    public enum TabEdge { None, Left, Right, Top, Bottom }

    public enum DepthKind { Mark, Piece }

    public enum LayerBy { Screen, Band, Depth }

    public readonly struct WorldLayerRow
    {
        public readonly string Name, Draws, Who, Row;
        public readonly LayerBy By;

        public WorldLayerRow(string name, LayerBy by, string draws, string who, string row = "") => (Name, By, Draws, Who, Row) = (name, by, draws, who, row);
    }

    public static class WorldStackRule
    {
        public const int Wall = -100, LineHalo = -20, LineCore = -19, Marks = 0, Held = 7000, Panel = 7100, Controls = 7200;
        public const int Ranks = 5, Step = 16, PieceAt = 4;
        public const float Peek = 0.5f;

        public static int Depth(DepthKind kind, float cm, int rank)
        {
            int step = Mathf.Clamp(Mathf.RoundToInt(cm * 2f), 0, Mathf.RoundToInt(WorldDepth.MaxCm * 2f));
            return Marks + step * Step + (kind == DepthKind.Piece ? PieceAt + 2 * Mathf.Clamp(rank, 0, Ranks - 1) + 1 : Mathf.Clamp(rank, 0, PieceAt - 1));
        }

        public static int Mark(float cm) => Depth(DepthKind.Mark, cm, 0);

        public static int Piece(StackPiece p, int rank) =>
            p.Held ? Held + 2 * Mathf.Clamp(rank, 0, Ranks - 1) + 1 : Depth(DepthKind.Piece, p.Laid ? WorldDepth.SkinCm : p.Cm, rank);

        public static int Body(bool laid, int rank) => Piece(new StackPiece(0, laid, false), rank);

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
            for (int i = 0; i < o.Length; i++) o[i] = Piece(pieces[i], Rank(pieces, i));
            return o;
        }

        public static readonly IReadOnlyList<WorldLayerRow> Layers = new[]
        {
            new WorldLayerRow("System notices", LayerBy.Screen, "always on top", "TsNotice / ArPopHost"),
            new WorldLayerRow("Screen UI", LayerBy.Screen, "over every world thing", "top bar, dock, nav bar, item bar"),
            new WorldLayerRow("World's screen layer", LayerBy.Screen, "under the screen UI (WorldRoot)", "chevrons, edge glow, visitor figure"),
            new WorldLayerRow("Piece controls", LayerBy.Band, "over every world thing", "PieceControlsView, PieceGizmoView"),
            new WorldLayerRow("Wall panel", LayerBy.Band, "over every piece", "On tap, the card on the wall"),
            new WorldLayerRow("Held piece", LayerBy.Band, "over the other pieces while held", "WorldPiece"),
            new WorldLayerRow("Floating pieces", LayerBy.Depth, "by distance from the wall", "WorldPiece", "At once › In front by"),
            new WorldLayerRow("Laid piece (snapped)", LayerBy.Depth, "as at 5.5 cm: over the markers (the wall's skin)", "WorldPiece"),
            new WorldLayerRow("Markers, clusters, labels", LayerBy.Depth, "by distance from the wall", "MarkerView, MarkerClusterView", "Classes › Marker › In front of the wall"),
            new WorldLayerRow("Lines", LayerBy.Band, "always behind the marks", "WorldLineView, MarkerLeaderLine"),
            new WorldLayerRow("Ghost (behind the wall)", LayerBy.Band, "in its piece's own mesh, under the front part", "PictureQuadContent"),
            new WorldLayerRow("Wall photo (flat wall)", LayerBy.Band, "at the back", "FlatWallView"),
        };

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
