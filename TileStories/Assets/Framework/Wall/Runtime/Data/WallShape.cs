// A wall shape record: an outline in wall units for zones and places
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // One knot of a shape, in wall units (place.schema.json regions[].knots; Lab {x, y, corner, radius}). corner "" = the shape's
    // default_corner; radius is in cm (a rounded corner's arc).
    [Serializable]
    public class WallKnot
    {
        public float x;
        public float y;
        public string corner = "";
        public float radius;

        public WallKnot() { }

        public WallKnot(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    // A shape on the wall: a place's region or named part (place.schema.json regions[], 3.3.2 places.a-poi.position-and-shape
    // .region-shapes-and-knots) and a zone's shape (ZoneData.shape, 3.2). One record for both, so JsonUtility reads both alike.
    //   type: "polygon" (closed), "path" (open), "points" (marks), "point" (one spot: at), "rect" (two knots: opposite corners).
    // Lab origin: a shape {type, knots, default_corner} (src/world/geometry.js); a named part {key, name, at, role} (src/world/places.js
    // world.parts). Unity: each shape a SplineContainer child of its POI (sharp = tangent Linear, smooth = Auto, rounded = a radius per
    // knot) when drawn; WallShapeRule is the pure outline.
    [Serializable]
    public class WallShape
    {
        public string key = "";
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new();
        public string type = "polygon";
        public List<WallKnot> knots = new();
        public string default_corner = "sharp";

        // A point's spot (type "point"); a region's label spot otherwise
        public WallKnot at = new WallKnot();

        // What the shape is (outline, tile, roofline, river, ...): the stage's and the uses' anchors name it by key
        public string role = "";

        // Its own region look (2.4), "" = the place's, then its level's, then the wall's default
        public string look = "";

        // Placed by eye and not yet checked on the wall (the Paco's parts, _6.5 section 4)
        public bool verified;
    }
}
