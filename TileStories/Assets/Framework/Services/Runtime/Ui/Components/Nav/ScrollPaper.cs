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
        public const float RollerH = 17f, KnobRoom = 12f;

        private static readonly Color WoodLight = new Color32(0xd9, 0xa8, 0x68, 0xff), WoodMid = new Color32(0xb0, 0x7a, 0x3c, 0xff),
            WoodDeep = new Color32(0x7a, 0x4a, 0x1e, 0xff), WoodEdge = new Color32(0x4a, 0x2b, 0x10, 0xff), Knob = new Color32(0x8a, 0x58, 0x28, 0xff),
            Handle = new Color32(0x5a, 0x34, 0x14, 0xff), PaperRim = new Color32(0xc9, 0x9a, 0x5c, 0xff), PaperMid = new Color32(0xef, 0xd8, 0xa8, 0xff),
            PaperSide = new Color32(0xe3, 0xc4, 0x8f, 0xff), PaperEdge = new Color32(0x9a, 0x6a, 0x2e, 0xff);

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
                p.strokeColor = PaperEdge;
                p.lineWidth = 1f;
                p.Stroke();
            }
            Sheet(0, PaperRim, true);
            Sheet(w * 0.06f, PaperSide, false);
            Sheet(w * 0.18f, PaperMid, false);
            // - the rollers' shadows on the sheet
            Rect(p, kx + 4, rh - 3, w - 8, 7, new Color(90 / 255f, 52 / 255f, 20 / 255f, 0.22f));
            Rect(p, kx + 4, h - rh - 4, w - 8, 7, new Color(90 / 255f, 52 / 255f, 20 / 255f, 0.18f));
            Roller(p, 0, kx, w, rh);
            Roller(p, h - rh, kx, w, rh);
        }

        // A wooden roller at y0: the turned rod (light top, deep foot), its shine, the handles and knobs at both ends
        private static void Roller(Painter2D p, float y0, float kx, float w, float rh)
        {
            foreach (var (x, s) in new[] { (kx - 5f, -1f), (kx + w + 5f, 1f) })
            {
                Round(p, x - (s < 0 ? 4 : 0), y0 - 2, 4, rh + 4, 1.6f, Handle, WoodEdge, 0.8f);
                p.BeginPath();
                p.Arc(new Vector2(x + s * 10, y0 + rh / 2), 5.2f, 0, 360);
                p.fillColor = Knob;
                p.Fill();
                p.strokeColor = WoodEdge;
                p.lineWidth = 0.8f;
                p.Stroke();
                p.BeginPath();
                p.Arc(new Vector2(x + s * 10 - 1.4f, y0 + rh / 2 - 1.8f), 1.8f, 0, 360);
                p.fillColor = WoodLight;
                p.Fill();
            }
            float rx = kx - 5, rw = w + 10, r = (rh - 2) / 2;
            Round(p, rx, y0 + 1, rw, rh - 2, r, WoodDeep, WoodEdge, 1.1f);
            Round(p, rx + 1, y0 + 1.6f, rw - 2, (rh - 2) * 0.62f, r * 0.8f, WoodMid, Color.clear, 0);
            Round(p, rx + 2, y0 + 2.2f, rw - 4, (rh - 2) * 0.3f, r * 0.5f, WoodLight, Color.clear, 0);
            Rect(p, kx - 1, y0 + 3.2f, w + 2, 2.2f, new Color(1f, 236 / 255f, 200 / 255f, 0.55f));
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
