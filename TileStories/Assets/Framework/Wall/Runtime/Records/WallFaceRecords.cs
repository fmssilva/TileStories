// Wall face records: a face's frame, corners and positions
using TileStories.Data;

namespace TileStories.Wall
{
    // Where a wall point sits on its face: the face and the point in the face's own cm (u right from the face's left edge, v down
    // from its top edge: the print's frame on the dev wall)
    public readonly struct FaceSpot
    {
        public readonly WallFace Face;
        public readonly double U;
        public readonly double V;

        public FaceSpot(WallFace face, double u, double v)
        {
            Face = face;
            U = u;
            V = v;
        }
    }

    // A face's frame on the floor plane, in metres, in its chain's frame (Unity's axes: x right, y up, z forward, away from a viewer
    // facing the chain's first face). Origin is the face's top-left corner; Dir the unit direction along it; Normal the unit
    // direction its front faces (toward the viewer). Chain is the id of the free-standing face the chain starts at: positions of
    // faces in different chains are in different frames (each placed by its own tracking map).
    public readonly struct FaceFrame
    {
        public readonly string Chain;
        public readonly double OriginX;
        public readonly double OriginZ;
        public readonly double DirX;
        public readonly double DirZ;

        public FaceFrame(string chain, double originX, double originZ, double dirX, double dirZ)
        {
            Chain = chain;
            OriginX = originX;
            OriginZ = originZ;
            DirX = dirX;
            DirZ = dirZ;
        }

        // The front's direction: Dir turned +90 degrees about the vertical (Unity's yaw), so a face along +x faces -z
        public double NormalX => DirZ;
        public double NormalZ => -DirX;
    }

    // A wall point in its chain's frame, in metres (Unity's axes)
    public readonly struct WallSpot3
    {
        public readonly string Face;
        public readonly string Chain;
        public readonly double X;
        public readonly double Y;
        public readonly double Z;

        public WallSpot3(string face, string chain, double x, double y, double z)
        {
            Face = face;
            Chain = chain;
            X = x;
            Y = y;
            Z = z;
        }
    }

    // A corner between two joined faces (a marker or a camera near it sees both)
    public readonly struct FaceCorner
    {
        public readonly string Left;
        public readonly string Right;
        public readonly double XCm;
        public readonly double TurnDeg;

        public FaceCorner(string left, string right, double xCm, double turnDeg)
        {
            Left = left;
            Right = right;
            XCm = xCm;
            TurnDeg = turnDeg;
        }
    }
}
