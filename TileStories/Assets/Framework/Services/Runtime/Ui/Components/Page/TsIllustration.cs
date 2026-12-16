// The empty state's picture: the azulejo grid with its flying missing tile.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The empty state's illustration (AT-175; md-17, MD-489, V1), for TsEmptyState's slot: a 3 x 3 grid of azulejos on a glass plate,
    // its middle tile missing (the wall's gold outline) and the missing tile flying in from the top right -- it lands for its flight
    // (--ts-duration-blink) every LoopS and lifts away again; Reduce motion: it stays where it waits. Each tile is drawn (quarter
    // circles at its corners, a dot in its middle, in the accent) so it reads in every look. Its host ticks it (Tick). Page.uss.
    public sealed class TsIllustration : VisualElement
    {
        public const string Block = "ts-illustration";
        public const float LoopS = 6f;
        // The tile's drawing: its line, its corner arcs' radius and its dot's radius, shares of its width
        public const float Line = 0.06f, Corner = 0.32f, Dot = 0.09f;

        public VisualElement Grid { get; }
        public VisualElement Hole { get; }
        public VisualElement Flying { get; }
        public bool Landed { get; private set; }

        private float _t;

        public TsIllustration()
        {
            name = Block;
            pickingMode = PickingMode.Ignore;
            AddToClassList(Block);
            Grid = new VisualElement { name = "grid", pickingMode = PickingMode.Ignore };
            Grid.AddToClassList(Block + "__grid");
            for (int i = 0; i < 9; i++)
            {
                if (i == 4)
                {
                    Hole = new VisualElement { name = "hole", pickingMode = PickingMode.Ignore };
                    Hole.AddToClassList(Block + "__hole");
                    Grid.Add(Hole);
                    continue;
                }
                Grid.Add(Tile("tile-" + i));
            }
            Add(Grid);
            Flying = Tile("flying");
            Flying.AddToClassList(Block + "__flying");
            Add(Flying);
        }

        // The loop's clock (seconds since the last call); Reduce motion: still
        public void Tick(float seconds)
        {
            if (ThemeController.Motion == MotionLevel.Reduced) { Land(false); return; }
            _t = (_t + seconds) % LoopS;
            Land(_t >= LoopS - FlySeconds());
        }

        private float FlySeconds()
        {
            foreach (var d in Flying.resolvedStyle.transitionDuration)
                return d.unit == TimeUnit.Millisecond ? d.value / 1000f : d.value;
            return 0f;
        }

        private void Land(bool landed)
        {
            if (landed == Landed) return;
            Landed = landed;
            Flying.EnableInClassList(Block + "__flying--landed", landed);
        }

        private static VisualElement Tile(string name)
        {
            var tile = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            tile.AddToClassList(Block + "__tile");
            tile.generateVisualContent += Draw;
            return tile;
        }

        private static void Draw(MeshGenerationContext ctx)
        {
            var e = ctx.visualElement;
            float w = e.contentRect.width, h = e.contentRect.height;
            if (w <= 0f || h <= 0f) return;
            var p = ctx.painter2D;
            p.strokeColor = e.resolvedStyle.color;
            p.fillColor = e.resolvedStyle.color;
            p.lineWidth = w * Line;
            float r = w * Corner;
            var corners = new[] { new Vector2(0f, 0f), new Vector2(w, 0f), new Vector2(w, h), new Vector2(0f, h) };
            float[] from = { 0f, 90f, 180f, 270f };
            for (int i = 0; i < 4; i++)
            {
                p.BeginPath();
                p.Arc(corners[i], r, Angle.Degrees(from[i]), Angle.Degrees(from[i] + 90f));
                p.Stroke();
            }
            p.BeginPath();
            p.Arc(new Vector2(w / 2f, h / 2f), w * Dot, Angle.Degrees(0f), Angle.Degrees(360f));
            p.Fill();
        }
    }
}
