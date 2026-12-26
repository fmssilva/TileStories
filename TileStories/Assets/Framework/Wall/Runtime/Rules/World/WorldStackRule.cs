// The world's one draw order: distance from the wall, then bands.
// U-WC2-DEPTH (§20g A), U-WORLD-LAYERS-1 (§20h): Layers is the typed list (WorldLayerId, = _app-tab 4b, read only in 1.2.8); Order and Range give each row's number (depth rows: 0.5 cm steps, a piece over a mark at the same step; bands only where depth ties or lies; Surface: a fixed inner order; Opaque and screen rows: none). WorldLayers.Seat is the one writer.
// Tuck: the piece's own place medallion pushed to the piece's nearest edge, Peek of it showing, never on its bar's edge (BarEdge); Inside is the one point-in-piece test (WorldPiece.Holds).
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

    public enum LayerBy { Screen, Band, Depth, Surface, Opaque }

    public enum WorldLayerId
    {
        DevOverlays, SystemNotices, Pages, ScreenUi, WorldScreen, PieceControls, Helpers3D, WallPanel, HeldPiece, FloatingPieces, LaidPiece,
        Markers, Lines, Surface, Ghost, WallPhoto, Opaque3D,
    }

    public enum WallSurfaceStep { Map, ThenAndNow, TimeOfDay, Repaint, Patch, FlatAnimation, Highlight, SeeThrough }

    public readonly struct WorldLayerRow
    {
        public readonly WorldLayerId Id;
        public readonly string Name, Draws, Who, Row, Setting, LostWall, GivesWay;
        public readonly LayerBy By;
        public readonly bool Reserved;

        public WorldLayerRow(WorldLayerId id, string name, LayerBy by, string draws, string who, string row = "", string setting = "", string lostWall = "", string givesWay = "", bool reserved = false) =>
            (Id, Name, By, Draws, Who, Row, Setting, LostWall, GivesWay, Reserved) = (id, name, by, draws, who, row, setting, lostWall, givesWay, reserved);
    }

    public static class WorldStackRule
    {
        public const int Wall = -100, Surface = -60, SurfaceStepBy = 4, LineHalo = -20, LineCore = -19, Marks = 0, Held = 7000, Panel = 7100, Helpers3D = 7150, Controls = 7200;
        public const int Ranks = 5, Step = 16, PieceAt = 4, MarkRank = 1, LeaderRank = 0;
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

        public static int DepthMax => Depth(DepthKind.Piece, WorldDepth.MaxCm, Ranks - 1);

        public static int Order(WorldLayerId id, float cm = 0f, int rank = 0)
        {
            switch (id)
            {
                case WorldLayerId.WallPhoto: return Wall;
                case WorldLayerId.Surface: return Surface + SurfaceStepBy * Mathf.Clamp(rank, 0, (int)WallSurfaceStep.SeeThrough);
                case WorldLayerId.Lines: return rank > 0 ? LineCore : LineHalo;
                case WorldLayerId.Markers: return Depth(DepthKind.Mark, cm, rank);
                case WorldLayerId.LaidPiece: return Depth(DepthKind.Piece, WorldDepth.SkinCm, rank);
                case WorldLayerId.FloatingPieces: return Depth(DepthKind.Piece, cm, rank);
                case WorldLayerId.HeldPiece: return Held + 2 * Mathf.Clamp(rank, 0, Ranks - 1) + 1;
                case WorldLayerId.WallPanel: return Panel;
                case WorldLayerId.Helpers3D: return Helpers3D;
                case WorldLayerId.PieceControls: return Controls;
                default: return 0;
            }
        }

        public static bool Numbered(WorldLayerId id)
        {
            var by = Row(id).By;
            return id != WorldLayerId.Ghost && (by == LayerBy.Band || by == LayerBy.Depth || by == LayerBy.Surface);
        }

        public static Vector2Int Range(WorldLayerId id)
        {
            switch (id)
            {
                case WorldLayerId.Surface: return new Vector2Int(Surface, Order(id, 0, (int)WallSurfaceStep.SeeThrough));
                case WorldLayerId.Lines: return new Vector2Int(LineHalo, LineCore);
                case WorldLayerId.Markers: case WorldLayerId.LaidPiece: case WorldLayerId.FloatingPieces: case WorldLayerId.Ghost: return new Vector2Int(Marks, DepthMax);
                case WorldLayerId.HeldPiece: return new Vector2Int(Held, Order(id, 0, Ranks - 1));
                default: { int o = Order(id); return new Vector2Int(o, o); }
            }
        }

        public static WorldLayerId LayerOf(StackPiece p) => p.Held ? WorldLayerId.HeldPiece : p.Laid ? WorldLayerId.LaidPiece : WorldLayerId.FloatingPieces;

        public static WorldLayerRow Row(WorldLayerId id)
        {
            foreach (var r in Layers) if (r.Id == id) return r;
            throw new System.ArgumentOutOfRangeException(nameof(id));
        }

        public static readonly IReadOnlyList<WorldLayerRow> Layers = new[]
        {
            new WorldLayerRow(WorldLayerId.DevOverlays, "Dev overlays", LayerBy.Screen, "over everything, dev builds only (ScreenStack.Dev)", "FrameTimeReadout"),
            new WorldLayerRow(WorldLayerId.SystemNotices, "System notices", LayerBy.Screen, "always on top of the app (a layer of the pages' document)", "TsNotice / ArPopHost", lostWall: "stay"),
            new WorldLayerRow(WorldLayerId.Pages, "Pages, takeovers, sheets", LayerBy.Screen, "over the screen UI (ScreenStack.Pages)", "AppScreensHost", lostWall: "stay"),
            new WorldLayerRow(WorldLayerId.ScreenUi, "Screen UI", LayerBy.Screen, "over every world thing (ScreenStack.Ui, Card)", "top bar, dock, nav bar, item bar, time control, tour step, Azu", lostWall: "stay"),
            new WorldLayerRow(WorldLayerId.WorldScreen, "World's screen layer", LayerBy.Screen, "under the screen UI (WorldRoot, ScreenStack.World)", "chevrons, edge glow, placing aids, piece controls, the chosen place's frame, the panel's guide chevron",
                setting: WallRegistrations.Pointers + ", " + WallRegistrations.Hints + ", " + WallRegistrations.Minimap, lostWall: "aids hide; scan corners show"),
            new WorldLayerRow(WorldLayerId.PieceControls, "Piece controls", LayerBy.Band, "over every world thing: the move arrows", "PieceGizmoView (Helpers Move)", lostWall: "hide"),
            new WorldLayerRow(WorldLayerId.Helpers3D, "3D helpers", LayerBy.Band, "under the controls, over the panel, never hidden", "Helpers: the 3D pointer arrow, the visitor figure (PlacingAidsView)", setting: WallRegistrations.Hints, lostWall: "hide"),
            new WorldLayerRow(WorldLayerId.WallPanel, "Wall panel", LayerBy.Band, "over every piece", "On tap, the card on the wall", "Classes › Wall panel › In front of the wall", lostWall: "freeze on the glass", givesWay: "step 0 (the focus)"),
            new WorldLayerRow(WorldLayerId.HeldPiece, "Held piece", LayerBy.Band, "over the other pieces while held", "WorldPiece", lostWall: "freeze"),
            new WorldLayerRow(WorldLayerId.FloatingPieces, "Floating pieces", LayerBy.Depth, "by distance from the wall", "WorldPiece", "At once › In front by", WallRegistrations.TileLife + " (Wall Life agents, to come)", "the others fade, the active freezes"),
            new WorldLayerRow(WorldLayerId.LaidPiece, "Laid piece (snapped)", LayerBy.Depth, "as at 5.5 cm: over the markers (the wall's skin)", "WorldPiece", lostWall: "fade (not the active)"),
            new WorldLayerRow(WorldLayerId.Markers, "Markers, clusters, labels", LayerBy.Depth, "by distance from the wall; a leader line just under its marker", "MarkerView, MarkerClusterView, MarkerLeaderLine",
                "Classes › Marker › In front of the wall", WallRegistrations.Labels + " (labels)", "fade", "steps 2-3"),
            new WorldLayerRow(WorldLayerId.Lines, "Lines", LayerBy.Band, "always behind the marks", "WorldLineView", lostWall: "fade", givesWay: "off the ladder"),
            new WorldLayerRow(WorldLayerId.Surface, "Surface (flush on the wall)", LayerBy.Surface, "a fixed inner order: map, then and now, time of day, repaint, patch, flat animation, highlight, See through", "SeeThroughView (PictureQuadContent); Wall Life repaint and flat animation, the wall highlight (to come)",
                setting: WallRegistrations.TileLife, lostWall: "fade", givesWay: "off the ladder", reserved: true),
            new WorldLayerRow(WorldLayerId.Ghost, "Ghost (behind the wall)", LayerBy.Band, "in its piece's own mesh, under the front part", "PictureQuadContent"),
            new WorldLayerRow(WorldLayerId.WallPhoto, "Wall photo (flat wall)", LayerBy.Band, "at the back", "FlatWallView", setting: WallRegistrations.Photo),
            new WorldLayerRow(WorldLayerId.Opaque3D, "Opaque 3D", LayerBy.Opaque, "by the depth buffer: hides what stands behind it", "Object3DContent (3D models); hinged pieces (to come)", setting: WallRegistrations.TileLife + " (hinged pieces)", lostWall: "fade", givesWay: "off the ladder"),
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
