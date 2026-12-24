// U-KIT-SEP-1: the Separators demo page, the five TsDivider levels.
// Each row one level (and its kept variants: the fine light line, the fine mosaic) on a glass sheet over the wall and on the open ground,
// like separators.html; the print walk sets Progress on the moving ones for the motion strips.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGallerySeparators
    {
        public const float RowHeight = 118f, Top = 6f, Side = 10f, GlassHeight = 54f, OpenHeight = 56f, Gap = 4f, LineAt = 36f;

        public static readonly (string name, string label, string form, bool fine, string pattern)[] Rows =
        {
            ("track", "1 · Base line", TsDivider.Track, false, null),
            ("light", "2 · Light line", TsDivider.Light, false, null),
            ("light-fine", "2 · Light line, fine (top-bar seam)", TsDivider.Light, true, null),
            ("symbol", "3 · Line with symbol", TsDivider.Symbol, false, null),
            ("tiles", "4 · Tile line", TsDivider.Tiles, false, TsDivider.TileRow),
            ("mosaic-fine", "4 · Fine mosaic", TsDivider.Tiles, false, TsDivider.MosaicFine),
            ("flourish", "5 · Important line", TsDivider.Flourish, false, null),
        };

        public static string NameOf(string row, bool open) => "sep-" + row + (open ? "-open" : "-glass");

        public static VisualElement Build(VisualElement screen)
        {
            float width = ComponentGalleryLevels.Width - 2f * Side;
            for (int i = 0; i < Rows.Length; i++)
            {
                var r = Rows[i];
                float y = Top + i * RowHeight;
                var glass = Surface("glass-" + r.name, SurfaceStep.N1);
                Place(glass, Side, y, width, GlassHeight);
                glass.Add(At(new TsText(r.label, "caption") { name = "label-" + r.name }, 14f, 4f, width - 28f, 16f));
                glass.Add(Centred(Line(r, false), 14f, LineAt, width - 28f));
                screen.Add(glass);
                var open = Surface("open-" + r.name, SurfaceStep.N3);
                Place(open, Side, y + GlassHeight + Gap, width, OpenHeight);
                open.Add(At(new TsText("Stories", "eyebrow"), 14f, 4f, width - 28f, 14f));
                open.Add(Centred(Line(r, true), 14f, LineAt, width - 28f));
                screen.Add(open);
            }
            return screen;
        }

        private static VisualElement Surface(string name, SurfaceStep step)
        {
            var box = new VisualElement { name = name };
            TsSurface.Wear(box, SurfaceDepth.Raised, SurfaceTone.Normal, step, "l");
            return box;
        }

        private static TsDivider Line((string name, string label, string form, bool fine, string pattern) r, bool open)
        {
            var line = new TsDivider(r.form) { name = NameOf(r.name, open), Fine = r.fine };
            if (r.pattern != null) line.Pattern = r.pattern;
            return line;
        }

        private static VisualElement At(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute;
            e.style.left = x;
            e.style.top = y;
            e.style.width = w;
            if (h > 0f) e.style.height = h;
            return e;
        }

        private static VisualElement Centred(VisualElement e, float x, float y, float w)
        {
            At(e, x, y, w, 0f);
            e.style.translate = new Translate(0f, Length.Percent(-50f));
            return e;
        }

        private static void Place(VisualElement e, float x, float y, float w, float h) => At(e, x, y, w, h);
    }
}
