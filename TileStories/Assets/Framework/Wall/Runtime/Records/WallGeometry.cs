// Plain wall geometry records: points, boxes and segments in wall units
using System;
using System.Collections.Generic;

namespace TileStories.Wall
{
    // A point on the wall, in wall units (x right along the developed wall, y down from its top). Plain doubles, no engine type, so
    // the rules compile and run outside Unity; a view turns it into a Vector3 through WallFaceRule.
    public readonly struct WallPoint : IEquatable<WallPoint>
    {
        public readonly double X;
        public readonly double Y;

        public WallPoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        public bool Equals(WallPoint other) => X.Equals(other.X) && Y.Equals(other.Y);
        public override bool Equals(object obj) => obj is WallPoint other && Equals(other);
        public override int GetHashCode() => X.GetHashCode() ^ (Y.GetHashCode() * 397);
        public override string ToString() => "(" + X.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + ", "
            + Y.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + ")";
    }

    // An axis-aligned box on the wall (the Lab's wallBox {x0, x1, y0, y1})
    public readonly struct WallBox
    {
        public readonly double X0;
        public readonly double Y0;
        public readonly double X1;
        public readonly double Y1;

        public WallBox(double x0, double y0, double x1, double y1)
        {
            X0 = x0;
            Y0 = y0;
            X1 = x1;
            Y1 = y1;
        }

        public double Width => X1 - X0;
        public double Height => Y1 - Y0;
        public double Area => Width * Height;
        public WallPoint Mid => new WallPoint((X0 + X1) / 2, (Y0 + Y1) / 2);
        public bool Contains(double x, double y) => x >= X0 && x <= X1 && y >= Y0 && y <= Y1;
    }

    // A shape's outline as points (the Lab's wallShape result {pts, closed, seg, mids}): Seg is each knot's index into Points (the
    // Editor's handles), Mids each segment's middle (the Editor's + handles)
    public sealed class WallOutline
    {
        public readonly List<WallPoint> Points = new List<WallPoint>();
        public bool Closed;
        public readonly List<int> Seg = new List<int>();
        public readonly List<(int Seg, WallPoint At)> Mids = new List<(int, WallPoint)>();
    }

    // The point and the unit tangent at a length along a polyline (the Lab's wallPointAt {x, y, tx, ty})
    public readonly struct WallPointAt
    {
        public readonly double X;
        public readonly double Y;
        public readonly double Tx;
        public readonly double Ty;

        public WallPointAt(double x, double y, double tx, double ty)
        {
            X = x;
            Y = y;
            Tx = tx;
            Ty = ty;
        }
    }
}
