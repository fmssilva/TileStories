// U-MD-B1 option sheets, test-only: (a) item block a1 bare commands + sunk item tier, a2 + divider, a3 both floors bare; (b) points coloured
// per number ("family" = --ts-media-part-N, "strong" = its strong tone), chosen effect frame/outline on the photo, tint/frame on the 3D;
// (c) stop 2: the category colours, B = the theme (SurfaceRule.Category), A softer / C more vivid (chroma .10/.16). Out: TestEvidence/U-MD-B1/options/.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Tests
{
    public static class MediaB1Options
    {
        public const string Folder = "U-MD-B1/options";
        public const string PartToken = "--ts-media-part-", FadeToken = "--ts-media-part-fade";

        public static readonly string[] Blocks = { "a1_proposal", "a2_divider", "a3_flat" };

        public static IEnumerator Block(MediaItemPage page, string option)
        {
            var rows = page.Commands;
            TsSurface.Bare(rows);
            if (option == "a2_divider" && rows.Q<TsDivider>("b1-divider") == null)
            {
                var line = new TsDivider { name = "b1-divider" };
                rows.Insert(rows.IndexOf(rows.AllFloor), line);
            }
            for (int i = 0; i < 6; i++)
            {
                TsSurface.Bare(rows);
                if (option == "a3_flat") TsSurface.Bare(rows.ItemFloor);
                yield return null;
            }
        }

        public static string Palette = "strong";

        public static Color PartColour(VisualElement host, int number)
        {
            int slot = (number - 1) % 6 + 1;
            var c = ThemeController.TryResolverFor(host, out var theme) && theme.TryColour(PartToken + slot, out var f) ? f : Color.clear;
            return Palette == "strong" && c.a > 0f ? ButtonStateRule.StrongOf(ButtonStateRule.Hue(c)) : c;
        }

        public static Color Fade(VisualElement host) =>
            ThemeController.TryResolverFor(host, out var theme) && theme.TryColour(FadeToken, out var c) ? c : Color.clear;

        public static void Colour(IEnumerable<TsPointMarker> markers)
        {
            foreach (var m in markers)
            {
                var disc = m.Q("disc");
                if (disc != null) disc.style.backgroundColor = PartColour(m, m.Number);
            }
        }

        public static readonly string[] Effects = { "frame", "outline" };

        public static void PhotoEffect(PicturePiece picture, float[] box, string effect)
        {
            Colour(picture.Markers);
            picture.Points.Q("b1-outline")?.RemoveFromHierarchy();
            var chosen = picture.Markers.FirstOrDefault(m => m.Chosen);
            picture.Chosen.style.display = effect == "frame" ? DisplayStyle.Flex : DisplayStyle.None;
            if (chosen == null) return;
            var colour = PartColour(chosen, chosen.Number);
            picture.Chosen.Tint = colour;
            if (effect != "outline") return;
            var s = picture.Shape;
            var origin = (s.Size - s.Picture) / 2f;
            Outline(picture.Points, new Rect(origin.x + box[0] * s.Picture.x, origin.y + box[1] * s.Picture.y, box[2] * s.Picture.x, box[3] * s.Picture.y), colour);
        }

        private static void Outline(VisualElement layer, Rect r, Color colour)
        {
            const float line = 3.5f, halo = 2f;
            var halo_ = new VisualElement { name = "b1-outline", pickingMode = PickingMode.Ignore };
            halo_.style.position = Position.Absolute;
            halo_.style.left = r.x - halo; halo_.style.top = r.y - halo;
            halo_.style.width = r.width + 2 * halo; halo_.style.height = r.height + 2 * halo;
            Border(halo_, Color.white, halo, 10f);
            var ring = new VisualElement { pickingMode = PickingMode.Ignore };
            ring.style.flexGrow = 1;
            Border(ring, colour, line, 8f);
            halo_.Add(ring);
            layer.Insert(0, halo_);
        }

        private static void Border(VisualElement e, Color c, float w, float radius)
        {
            e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = w;
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = c;
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = radius;
        }

        public static readonly string[] ModelEffects = { "tint", "frame" };

        public static void ModelEffect(ModelPiece model, int number, string part, Vector3 centre, Vector3 size, string effect)
        {
            Colour(model.Markers);
            for (int i = 0; i < model.Markers.Count; i++) model.Markers[i].Chosen = i + 1 == number;
            var colour = PartColour(model.Root, number);
            var fade = Fade(model.Root);
            model.Points.Q("b1-frame")?.RemoveFromHierarchy();
            var parts = model.Slot.Parts;
            parts.Paint(path =>
            {
                if (effect != "tint") return null;
                return PartsOverlayRule.PartOf(model.Parts, path)?.id == part ? colour : fade;
            });
            model.Slot.RenderNow(model.State, default);
            model.Surface.MarkDirtyRepaint();
            if (effect != "frame") return;
            var box = model.Root.contentRect.size;
            float minX = 1f, minY = 1f, maxX = 0f, maxY = 0f;
            for (int c = 0; c < 8; c++)
            {
                var corner = centre + Vector3.Scale(size * 0.5f, new Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1));
                var at = parts.PlaceAt(model.State, corner);
                if (at == null) continue;
                minX = Mathf.Min(minX, at.Value.x); maxX = Mathf.Max(maxX, at.Value.x);
                minY = Mathf.Min(minY, at.Value.y); maxY = Mathf.Max(maxY, at.Value.y);
            }
            const float pad = 10f;
            var frame = new TsShowFrame { name = "b1-frame", pickingMode = PickingMode.Ignore };
            frame.style.position = Position.Absolute;
            frame.style.left = frame.style.top = frame.style.right = frame.style.bottom = 0f;
            model.Points.Insert(0, frame);
            frame.SetRect(new Rect(minX * box.x - pad, minY * box.y - pad, (maxX - minX) * box.x + 2 * pad, (maxY - minY) * box.y + 2 * pad));
            frame.Tint = colour;
        }

        public static readonly string[] Softer = { "#A45955", "#357C51", "#3074A3", "#9A5983", "#936531", "#71722F", "#6E66A8", "#32797B" };
        public static readonly string[] Vivid = { "#BE4827", "#307B62", "#336CCC", "#B7447F", "#90662E", "#68742F", "#8657C0", "#307788" };

        public static Color Category(VisualElement host, string palette, int number)
        {
            int i = (number - 1) % SurfaceRule.CategoryTokens.Length;
            if (palette == "B") return ThemeController.TryResolverFor(host, out var theme) && theme.TryColour(SurfaceRule.Category(number), out var c) ? c : Color.magenta;
            return ColorUtility.TryParseHtmlString((palette == "A" ? Softer : Vivid)[i], out var hex) ? hex : Color.magenta;
        }

        private static TsPointMarker Disc(VisualElement host, string palette, int number, bool chosen)
        {
            var m = new TsPointMarker(number) { Chosen = chosen, pickingMode = PickingMode.Ignore };
            var disc = m.Q("disc");
            disc.style.backgroundColor = Category(host, palette, number);
            disc.style.color = Color.white;
            return m;
        }

        private static VisualElement Row(VisualElement host, string palette, string name)
        {
            var row = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.SpaceAround;
            for (int n = 1; n <= SurfaceRule.CategoryTokens.Length; n++) row.Add(Disc(host, palette, n, n == 2));
            return row;
        }

        public static void Palette8(MediaItemPage page)
        {
            foreach (var m in page.Picture.Markers)
            {
                var disc = m.Q("disc");
                disc.style.backgroundColor = Category(m, "B", m.Number);
                disc.style.color = Color.white;
            }
            page.Picture.Points.Q("b1-photo-row")?.RemoveFromHierarchy();
            var over = Row(page.Picture.Points, "B", "b1-photo-row");
            over.style.position = Position.Absolute;
            over.style.left = over.style.right = 0f;
            over.style.bottom = Length.Percent(6f);
            page.Picture.Points.Add(over);
            page.Plate.Q("b1-glass-rows")?.RemoveFromHierarchy();
            var rows = new VisualElement { name = "b1-glass-rows", pickingMode = PickingMode.Ignore };
            foreach (string p in new[] { "A", "B", "C" }) rows.Add(Row(page.Plate, p, "b1-row-" + p));
            var host = page.Commands.hierarchy.parent;
            host.hierarchy.Insert(host.hierarchy.IndexOf(page.Commands), rows);
        }

        public static IEnumerator Shot(string name, string pair)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            try { File.WriteAllBytes(TestEvidence.PathFor(Folder, name + "_" + pair + ".png"), tex.EncodeToPNG()); }
            finally { Object.Destroy(tex); }
        }
    }
}
