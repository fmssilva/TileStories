using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Media
{
    // Coming soon's picture (md-17; MD-489, V1): a 3 x 3 grid of azulejos with its middle tile missing (a dashed gold outline) and the
    // missing tile flying in from the top right -- it lands for its flight (--ts-duration-blink) every LoopS and lifts away again;
    // under Reduce motion it stays where it waits. Each tile is drawn (quarter circles at its corners, a dot in its middle, in the
    // accent) so it reads in every look.
    // Plain C#: the page adds Root.
    public sealed class ComingSoonPiece
    {
        public const string Block = "md-soon";
        public const float LoopS = 6f;

        public VisualElement Root { get; }
        public VisualElement Grid { get; }
        public VisualElement Hole { get; }
        public VisualElement Flying { get; }
        public bool Landed { get; private set; }

        private float _t;

        public ComingSoonPiece()
        {
            Root = new VisualElement { name = "md-soon", pickingMode = PickingMode.Ignore };
            Root.AddToClassList(Block);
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
            Root.Add(Grid);
            Flying = Tile("flying");
            Flying.AddToClassList(Block + "__flying");
            Root.Add(Flying);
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
            p.lineWidth = w * 0.06f;
            float r = w * 0.32f;
            var corners = new[] { new Vector2(0f, 0f), new Vector2(w, 0f), new Vector2(w, h), new Vector2(0f, h) };
            float[] from = { 0f, 90f, 180f, 270f };
            for (int i = 0; i < 4; i++)
            {
                p.BeginPath();
                p.Arc(corners[i], r, Angle.Degrees(from[i]), Angle.Degrees(from[i] + 90f));
                p.Stroke();
            }
            p.BeginPath();
            p.Arc(new Vector2(w / 2f, h / 2f), w * 0.09f, Angle.Degrees(0f), Angle.Degrees(360f));
            p.Fill();
        }
    }
}
