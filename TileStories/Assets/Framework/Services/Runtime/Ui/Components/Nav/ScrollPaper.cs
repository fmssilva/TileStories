using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Sub-row's Scroll layout's paper: a parchment sheet between two wooden rollers, drawn for any height.
    // OT-76 (the OT4 board's O.parch): the rollers RollerH high and fixed, KnobRoom wider each side for their turned knobs; the sheet between
    // them with torn long edges (a seeded jag every 5 px), its shaded rims and the rollers' shadows on it; colours the board's wood and
    // paper (a drawn object's own, like a photo: the same in light and dark). Fills its parent; never takes a tap.
    public sealed class ScrollPaper : VisualElement
    {
        public const string Block = "ts-subrow__paper";
        public static float RollerH => KitTheme.Number("--ts-scroll-roller-h");
        public static float KnobRoom => KitTheme.Number("--ts-scroll-knob-room");

        // The drawn object's colours: the --ts-scroll-* tokens (the same in every look and mode), read at each paint
        private readonly struct Inks
        {
            public readonly Color WoodLight, WoodMid, WoodDeep, WoodEdge, Knob, Handle, PaperRim, PaperMid, PaperSide, PaperEdge, ShadowTop, ShadowBottom, Sheen, Clear;

            public Inks(ThemeResolver theme)
            {
                Color Of(string token) => theme.TryColour(token, out var c) ? c : default;
                WoodLight = Of("--ts-scroll-wood-light");
                WoodMid = Of("--ts-scroll-wood-mid");
                WoodDeep = Of("--ts-scroll-wood-deep");
                WoodEdge = Of("--ts-scroll-wood-edge");
                Knob = Of("--ts-scroll-wood-knob");
                Handle = Of("--ts-scroll-wood-handle");
                PaperRim = Of("--ts-scroll-paper-rim");
                PaperMid = Of("--ts-scroll-paper-mid");
                PaperSide = Of("--ts-scroll-paper-side");
                PaperEdge = Of("--ts-scroll-paper-edge");
                ShadowTop = Of("--ts-scroll-shadow-top");
                ShadowBottom = Of("--ts-scroll-shadow-bottom");
                Sheen = Of("--ts-scroll-sheen");
                Clear = Of("--ts-clear");
            }
        }

        public ScrollPaper()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
        }

        private static float Seeded(ref int n)
        {
            n = (n * 9301 + 49297) % 233280;
            return n / 233280f;
        }

        private void Paint(MeshGenerationContext mgc)
        {
            float W = contentRect.width, h = contentRect.height, kx = KnobRoom, w = W - 2 * kx, rh = RollerH;
            if (w < 8 || h < 2 * rh + 4) return;
            if (!ThemeController.TryResolverFor(this, out var theme)) return;
            var ink = new Inks(theme);
            var p = mgc.painter2D;
            p.lineJoin = LineJoin.Round;

            // - the sheet: torn long edges, a paper ramp across (rim, side, middle) laid as three insets
            int seed = 7;
            float top = rh - 5, bot = h - rh + 5;
            var left = new System.Collections.Generic.List<Vector2>();
            var right = new System.Collections.Generic.List<Vector2>();
            for (float y = top; y <= bot; y += 5)
            {
                left.Add(new Vector2(kx + 3 + Seeded(ref seed) * 4.5f, y));
                right.Add(new Vector2(kx + w - 3 - Seeded(ref seed) * 4.5f, y));
            }
            void Sheet(float inset, Color fill, bool edge)
            {
                p.BeginPath();
                p.MoveTo(left[0] + new Vector2(inset, 0));
                for (int i = 1; i < left.Count; i++) p.LineTo(left[i] + new Vector2(inset, 0));
                for (int i = right.Count - 1; i >= 0; i--) p.LineTo(right[i] - new Vector2(inset, 0));
                p.ClosePath();
                p.fillColor = fill;
                p.Fill();
                if (!edge) return;
                p.strokeColor = ink.PaperEdge;
                p.lineWidth = KitTheme.Number("--ts-scroll-roller-line");
                p.Stroke();
            }
            Sheet(0, ink.PaperRim, true);
            Sheet(w * 0.06f, ink.PaperSide, false);
            Sheet(w * 0.18f, ink.PaperMid, false);
            // - the rollers' shadows on the sheet
            Rect(p, kx + 4, rh - 3, w - 8, 7, ink.ShadowTop);
            Rect(p, kx + 4, h - rh - 4, w - 8, 7, ink.ShadowBottom);
            Roller(p, ink, 0, kx, w, rh);
            Roller(p, ink, h - rh, kx, w, rh);
        }

        // A wooden roller at y0: the turned rod (light top, deep foot), its shine, the handles and knobs at both ends
        private static void Roller(Painter2D p, in Inks ink, float y0, float kx, float w, float rh)
        {
            foreach (var (x, s) in new[] { (kx - 5f, -1f), (kx + w + 5f, 1f) })
            {
                Round(p, x - (s < 0 ? 4 : 0), y0 - 2, 4, rh + 4, 1.6f, ink.Handle, ink.WoodEdge, 0.8f);
                p.BeginPath();
                p.Arc(new Vector2(x + s * 10, y0 + rh / 2), 5.2f, 0, 360);
                p.fillColor = ink.Knob;
                p.Fill();
                p.strokeColor = ink.WoodEdge;
                p.lineWidth = KitTheme.Number("--ts-scroll-knob-line");
                p.Stroke();
                p.BeginPath();
                p.Arc(new Vector2(x + s * 10 - 1.4f, y0 + rh / 2 - 1.8f), 1.8f, 0, 360);
                p.fillColor = ink.WoodLight;
                p.Fill();
            }
            float rx = kx - 5, rw = w + 10, r = (rh - 2) / 2;
            Round(p, rx, y0 + 1, rw, rh - 2, r, ink.WoodDeep, ink.WoodEdge, 1.1f);
            Round(p, rx + 1, y0 + 1.6f, rw - 2, (rh - 2) * 0.62f, r * 0.8f, ink.WoodMid, ink.Clear, 0);
            Round(p, rx + 2, y0 + 2.2f, rw - 4, (rh - 2) * 0.3f, r * 0.5f, ink.WoodLight, ink.Clear, 0);
            Rect(p, kx - 1, y0 + 3.2f, w + 2, 2.2f, ink.Sheen);
        }

        private static void Rect(Painter2D p, float x, float y, float w, float h, Color c)
        {
            p.BeginPath();
            p.MoveTo(new Vector2(x, y));
            p.LineTo(new Vector2(x + w, y));
            p.LineTo(new Vector2(x + w, y + h));
            p.LineTo(new Vector2(x, y + h));
            p.ClosePath();
            p.fillColor = c;
            p.Fill();
        }

        private static void Round(Painter2D p, float x, float y, float w, float h, float r, Color fill, Color edge, float lw)
        {
            r = Mathf.Min(r, h / 2, w / 2);
            p.BeginPath();
            p.MoveTo(new Vector2(x + r, y));
            p.ArcTo(new Vector2(x + w, y), new Vector2(x + w, y + h), r);
            p.ArcTo(new Vector2(x + w, y + h), new Vector2(x, y + h), r);
            p.ArcTo(new Vector2(x, y + h), new Vector2(x, y), r);
            p.ArcTo(new Vector2(x, y), new Vector2(x + w, y), r);
            p.ClosePath();
            p.fillColor = fill;
            p.Fill();
            if (lw <= 0) return;
            p.strokeColor = edge;
            p.lineWidth = lw;
            p.Stroke();
        }
    }
}
