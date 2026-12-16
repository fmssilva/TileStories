// The kit's pictures: the empty state's azulejo grid, an audio's effect disc and rings, the camera-off disc.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The empty state's illustration (AT-175; md-17, MD-489, V1), for TsEmptyState's slot: a 3 x 3 grid of azulejos on a glass plate,
    // its middle tile missing (the wall's gold outline) and the missing tile flying in from the top right -- it lands for its flight
    // (--ts-duration-blink) every LoopS and lifts away again; Reduce motion: it stays where it waits. Each tile is drawn (quarter
    // circles at its corners, a dot in its middle, in the accent) so it reads in every look. Its host ticks it (Tick). Page.uss.
    // Kinds (K8, AT-184): azulejo (the above); effect -- an audio's disc (Cover: its picture, else the theme's material) in three rings
    // (md-04, MD-102), the rings its host scales with the voice (Rings); camera-off -- the camera-off pictogram on a rounded disc of
    // the page's ground (the refused camera page).
    public sealed class TsIllustration : VisualElement
    {
        public const string Block = "ts-illustration";
        public static readonly string[] Kinds = { "azulejo", "effect", "camera-off" };
        public static float LoopS => KitTheme.Number("--ts-duration-illustration-loop");
        // The tile's drawing: its line, its corner arcs' radius and its dot's radius, shares of its width
        public static float Line => KitTheme.Number("--ts-illustration-line-share");
        public static float Corner => KitTheme.Number("--ts-illustration-corner-share");
        public static float Dot => KitTheme.Number("--ts-illustration-dot-share");

        public VisualElement Grid { get; }
        public VisualElement Hole { get; }
        public VisualElement Flying { get; }
        public bool Landed { get; private set; }
        public string Kind { get; }
        // Effect: the disc and the rings, the innermost first
        public VisualElement Disc { get; }
        public List<VisualElement> Rings { get; } = new();

        private float _t;

        public TsIllustration() : this("azulejo") { }

        public TsIllustration(string kind)
        {
            name = Block;
            pickingMode = PickingMode.Ignore;
            AddToClassList(Block);
            Kind = System.Array.IndexOf(Kinds, kind) >= 0 ? kind : Kinds[0];
            TsParts.Modifier(this, Block, Kinds, Kind);
            if (Kind == "effect")
            {
                // - three rings (md-04), the outermost added first
                for (int i = 3; i >= 1; i--)
                {
                    var ring = new VisualElement { name = "ring-" + i, pickingMode = PickingMode.Ignore };
                    ring.AddToClassList(Block + "__ring");
                    ring.AddToClassList(Block + "__ring--" + i);
                    Add(ring);
                    Rings.Insert(0, ring);
                }
                Disc = new VisualElement { name = "disc", pickingMode = PickingMode.Ignore };
                Disc.AddToClassList(Block + "__disc");
                Add(Disc);
                Cover(null);
                return;
            }
            if (Kind == "camera-off")
            {
                Add(new TsIcon("cameraOff"));
                return;
            }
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

        // Effect: the disc's picture (null: the theme's material)
        public void Cover(Texture2D picture)
        {
            if (Disc == null) return;
            Disc.style.backgroundImage = picture != null ? new StyleBackground(picture) : new StyleBackground(StyleKeyword.Null);
            Disc.EnableInClassList(Block + "__disc--material", picture == null);
        }

        // The loop's clock (seconds since the last call); Reduce motion: still
        public void Tick(float seconds)
        {
            if (Flying == null) return;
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
