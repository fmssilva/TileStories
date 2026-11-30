using System;
using TileStories.Data;

namespace TileStories.Wall
{
    // The wall's units, cm and metres (Editor node 3.1.2 places.the-wall.tracking.the-wall-s-scale): the one place a wall unit becomes a
    // cm or a metre. Lab origin: D.wall.plane's pxcm read inline everywhere (a region's offset `3*pl.pxcm`, a radius in cm), rtWall
    // (src/world/route-way.js: the wall's length, from its photo or measured, and whether it is verified), routeMetres
    // (src/world/route-plan.js), zoneMetres (src/world/zones.js) and ssUnitsPerM (src/world/standing-spots.js).
    // Two lengths:
    //   - the photo's: w x cm_per_unit (the Lab's w / pxcm / 100). Every position and every cm drawn on the wall uses it;
    //   - the walking length: the measured one once verified (the Lab's Real length 22.5 m), else the photo's. Routes, the pointer's
    //     distance and a section's metres read it, and show a distance only when Verified.
    public sealed class WallUnits
    {
        public readonly double Width;
        public readonly double Height;
        public readonly double CmPerUnit;
        public readonly bool Verified;
        private readonly double _measuredM;

        public WallUnits(WallPlaneData plane)
        {
            plane = plane ?? new WallPlaneData();
            Width = plane.w;
            Height = plane.h;
            CmPerUnit = plane.cm_per_unit > 0 ? plane.cm_per_unit : 1;
            Verified = plane.scale_verified;
            _measuredM = plane.measured_m;
        }

        // The Lab's plane {w, h, pxcm}: pxcm units a cm
        public static WallPlaneData FromLab(double w, double h, double pxcm, bool verified = false, double measuredM = 0) =>
            new WallPlaneData { w = (float)w, h = (float)h, cm_per_unit = (float)(1 / pxcm), scale_verified = verified, measured_m = (float)measuredM };

        // The plane as M2's media rules read it (MediaReadyRule's plain input: a box outside the wall is a problem)
        public TileStories.Services.WallPlane MediaPlane => new TileStories.Services.WallPlane((float)Width, (float)Height);

        public double UnitsPerCm => 1 / CmPerUnit;
        public double ToCm(double units) => units * CmPerUnit;
        public double ToUnits(double cm) => cm / CmPerUnit;

        // The photo's length and height in cm, and its length in metres
        public double WidthCm => ToCm(Width);
        public double HeightCm => ToCm(Height);
        public double PhotoLengthM => WidthCm / 100;

        // The walking length (m): the measured length once verified and set, else the photo's (Lab rtWall.lengthM)
        public double LengthM => Verified && _measuredM > 0 ? _measuredM : PhotoLengthM;

        // Metres between two wall x (Lab zoneMetres), and from the wall's left end (Lab routeMetres)
        public double Metres(double x0, double x1) => Width > 0 ? (x1 - x0) / Width * LengthM : 0;
        public double MetresAt(double x) => Metres(0, x);

        // Wall units per walking metre (Lab ssUnitsPerM; the standing spots' "Along the wall")
        public double UnitsPerM => Width / Math.Max(0.01, LengthM);

        // A distance shown to the visitor: only once the scale is verified (Lab: "a wrong scale never says a wrong distance")
        public double? ShownMetres(double x0, double x1) => Verified ? Math.Abs(Metres(x0, x1)) : (double?)null;
    }
}
