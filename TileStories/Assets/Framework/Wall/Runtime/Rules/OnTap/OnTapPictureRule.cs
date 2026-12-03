// On tap's picture crop from the place's box on the wall
using System;

namespace TileStories.Wall
{
    // The place's picture covering a frame (the Lab's on-tap.js tapPictureCrop, round L3b; Compose › Picture: "it always covers its frame,
    // cover, centred on the place"): the wall's crop round the place's box (at least 40 x 30 units, and at least UnitsPerPx units a frame
    // px: never blown up past the picture's own detail), grown by 1.36, matched to the frame's shape, kept inside the picture, at one scale
    // (never stretched). Unity: TsMaskedImage's uv rect (TapCrop).
    public static class OnTapPictureRule
    {
        public const double UnitsPerPx = 0.4;
        public const double Grow = 1.36;

        public static TapCrop Crop(WallBox place, double frameW, double frameH, double planeW, double planeH, double unitsPerPx = UnitsPerPx)
        {
            double bw = Math.Max(Math.Max(40, place.X1 - place.X0), frameW * unitsPerPx) * Grow, bh = Math.Max(Math.Max(30, place.Y1 - place.Y0), frameH * unitsPerPx) * Grow;
            double cx = (place.X0 + place.X1) / 2, cy = (place.Y0 + place.Y1) / 2, k = frameW / frameH, cw, ch;
            if (bw / bh > k)
            {
                cw = bw;
                ch = bw / k;
            }
            else
            {
                ch = bh;
                cw = bh * k;
            }
            if (cw > planeW)
            {
                cw = planeW;
                ch = cw / k;
            }
            if (ch > planeH)
            {
                ch = planeH;
                cw = ch * k;
            }
            return new TapCrop(Math.Max(0, Math.Min(planeW - cw, cx - cw / 2)), Math.Max(0, Math.Min(planeH - ch, cy - ch / 2)), cw, ch, frameW / cw);
        }
    }
}
