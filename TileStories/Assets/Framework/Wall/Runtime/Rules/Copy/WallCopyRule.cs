// Cut a wall section into tiles under the texture cap; a point's tile and uv
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // One tile of the wall copy: a stretch [X0, X1] (wall units) of one section, CorePx wide at the copy's density, with BleedPx of
    // its neighbours' pixels on each side (bilinear filtering and mipmaps never sample past a tile's edge into nothing). Its address
    // is "<section>/<index>" (the Addressables key the bake writes, Content/<Wall>/WallCopy/).
    public sealed class WallTile
    {
        public readonly string Section;
        public readonly int Index;
        public readonly double X0;
        public readonly double X1;
        public readonly int CorePx;
        public readonly int HeightPx;
        public readonly int BleedPx;

        public WallTile(string section, int index, double x0, double x1, int corePx, int heightPx, int bleedPx)
        {
            Section = section;
            Index = index;
            X0 = x0;
            X1 = x1;
            CorePx = corePx;
            HeightPx = heightPx;
            BleedPx = bleedPx;
        }

        public int TexturePx => CorePx + 2 * BleedPx;
        public string Address => Section + "/" + Index;
    }

    // The tiled wall copy's pure decisions (_6.0 M3 "the tiled wall copy"; plan.md 2.3's texture trap: "Unity textures cap at 16384
    // px; at readable density a 22 m panel is far wider, so the wall copy must be tiled per section"). The copy is the wall's own
    // picture in the app: under the night floor's max() shader, the TimePatch stencil, the map drapes, the puzzle, the acts, the
    // On-tap picture and the rest view. Lab origin: the Lab draws one canvas; its long wall tiles one picture at run time
    // (src/world/long-wall.js lwPicture) and its crops read a box of it (src/world/on-tap.js tapPicture).
    //   - a section is cut into the fewest equal tiles that each fit the texture cap with their bleed;
    //   - a phone tier's lower cap lowers the density only when the panel's height would not fit (Density);
    //   - a box on the wall reads the tiles it overlaps (Over), a point its tile and uv (TileAt, Uv).
    public static class WallCopyRule
    {
        // Unity's texture cap (inferred, plan.md 2.3) and the bleed each side (PROPOSED: two pixels hold through bilinear filtering
        // and the first mip)
        public const int MaxTexturePx = 16384;
        public const int DefaultBleedPx = 2;

        // The On-tap picture's smallest box and its margin (the Lab's tapPicture: 40 x 30 units of its 3.8-a-cm photo, 18 % a side)
        public const double MinCropWidthCm = 40 / 3.8;
        public const double MinCropHeightCm = 30 / 3.8;
        public const double CropPad = 0.18;

        // Pixels for a length in cm (half up)
        public static int Px(double cm, double pxPerCm) => (int)Math.Floor(cm * pxPerCm + 0.5);

        // The density a copy can use under a texture cap: the authored density, lowered only when the panel's height would not fit
        public static double Density(double pxPerCm, double heightCm, int maxPx = MaxTexturePx) =>
            heightCm <= 0 ? pxPerCm : Math.Min(pxPerCm, maxPx / heightCm);

        // A section's tiles: the fewest equal stretches whose pixels, with their bleed, fit the cap. The tiles' core pixels add up to
        // the section's exactly (each edge rounded once)
        public static List<WallTile> Tiles(WallSection section, WallUnits units, double pxPerCm, int maxPx = MaxTexturePx, int bleedPx = DefaultBleedPx)
        {
            double x0cm = units.ToCm(section.X0), wcm = units.ToCm(section.X1) - x0cm;
            int widthPx = Px(wcm, pxPerCm), core = Math.Max(1, maxPx - 2 * bleedPx);
            int n = Math.Max(1, (int)Math.Ceiling(widthPx / (double)core));
            int heightPx = Px(units.HeightCm, pxPerCm);
            var result = new List<WallTile>(n);
            for (int k = 0; k < n; k++)
            {
                double e0 = wcm * k / n, e1 = k == n - 1 ? wcm : wcm * (k + 1) / n;
                result.Add(new WallTile(section.Id, k, units.ToUnits(x0cm + e0), units.ToUnits(x0cm + e1), Px(e1, pxPerCm) - Px(e0, pxPerCm), heightPx, bleedPx));
            }
            return result;
        }

        // The tile a wall x lies on (a tile holds its left edge; the last one its right end too), or null
        public static WallTile TileAt(IReadOnlyList<WallTile> tiles, double x)
        {
            if (tiles == null) return null;
            for (int i = 0; i < tiles.Count; i++)
            {
                var t = tiles[i];
                if (x >= t.X0 && (x < t.X1 || (i == tiles.Count - 1 && x <= t.X1))) return t;
            }
            return null;
        }

        // A wall point's uv on its tile's texture (Unity's: u right, v up from the foot), its bleed counted
        public static (double U, double V) Uv(WallTile tile, double x, double y, WallUnits units, double pxPerCm)
        {
            double px = tile.BleedPx + units.ToCm(x - tile.X0) * pxPerCm;
            double py = units.ToCm(y) * pxPerCm;
            return (px / tile.TexturePx, 1 - py / tile.HeightPx);
        }

        // The tiles a box [x0, x1] reads (a night patch, a map drape, a crop)
        public static List<WallTile> Over(IReadOnlyList<WallTile> tiles, double x0, double x1) =>
            (tiles ?? new List<WallTile>()).Where(t => t.X1 > x0 && t.X0 < x1 || (x0 == x1 && TileAt(tiles, x0) == t)).ToList();

        // The place's own picture cut from the copy (the Lab's tapPicture): its box with an 18 % margin, at least 40 x 30 of the Lab's
        // units; an exact box (Compare's tiles on the wall, so the cut lies on the real tiles) is cut as it is
        public static WallBox CropOf(WallBox box, WallUnits units, bool exact = false)
        {
            if (exact) return box;
            double w = Math.Max(units.ToUnits(MinCropWidthCm), box.Width), h = Math.Max(units.ToUnits(MinCropHeightCm), box.Height);
            double x0 = box.X0 - w * CropPad, y0 = box.Y0 - h * CropPad;
            return new WallBox(x0, y0, x0 + w * (1 + 2 * CropPad), y0 + h * (1 + 2 * CropPad));
        }
    }
}
