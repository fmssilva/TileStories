// The wall's plane record: its photo size and cm per wall unit
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // wall.json's plane (Editor node 3.1.2, places.the-wall.tracking; row the-wall-s-scale): the wall's developed length and height
    // in wall units, and how many cm one unit is. Every position on the wall (a place, a region's knots, a zone's shape, a use's
    // box) is in these units, x to the right along the developed wall from its left end, y down from its top edge.
    //   - the Panorama: units are cm (cm_per_unit 1), the panel frame of _6.5 (w 2393.4, h 114);
    //   - the Lab's wall: units are its photo's half-px, 3.8 of them a cm (cm_per_unit 1 / 3.8).
    // Lab origin: D.wall.plane {w, h, pxcm} (src/world/places.js) and D.wall.scaleOk (src/world/route-way.js rtScaleOk). The Lab's
    // pxcm is 1 / cm_per_unit. Inert: JsonUtility reads it; WallUnits is the rule. Named WallPlaneData beside M2's Services.WallPlane
    // (the media rules' plain {W, H} input, which WallUnits.MediaPlane builds from this record).
    [Serializable]
    public class WallPlaneData
    {
        public float w;
        public float h;
        public float cm_per_unit = 1f;

        // The wall's length measured on site (Not verified / Verified, places.the-wall.tracking.the-wall-s-scale). Until it is
        // verified no distance is shown and walks are timed by the visit length (the Lab's rtWall: "a wrong scale never says a
        // wrong distance"). 0 = not measured: the length is the plane's own (w x cm_per_unit)
        public bool scale_verified;
        public float measured_m;

        // The wall's faces (WallFace): the dev wall's prints, the U's three arms; empty = one flat wall
        public List<WallFace> faces = new();
    }

    // One face of the wall (wall.json faces[], 3.1.2; _6.0 decision 6: "one wall with a developed x and faces[]"). A face is one flat
    // stretch: the U's three arms at the museum, or one printed zone on the dev wall. Positions stay on the developed x; a face maps
    // its stretch [x0_cm, x0_cm + w_cm] to its own plane in the world (WallFaceRule).
    //   - joins = "": the face stands on its own (a print on its own wall, placed by its own tracking map);
    //   - joins = <id>: it continues that face, its left edge at that face's right edge, turned turn_deg about the vertical
    //     (+ toward the viewer: the U's inside corners are +90).
    // The Panorama kit's faces[].frame.panel_x0_cm is x0_cm here; its on_the_u (unknown until the museum's measurements) becomes
    // joins and turn_deg once measured (M3's 22 m fixture). Lab origin: none (the Lab's wall is one flat plane).
    [Serializable]
    public class WallFace
    {
        public string id = "";
        [Scoped(ScopeKind.Words)]
        public List<ScopeCell> name = new();
        public float x0_cm;
        public float w_cm;
        public float h_cm;

        // The section this face shows (the dev wall: one print zone is one section); "" = several or none
        public string section = "";

        public string joins = "";
        public float turn_deg;

        // Its tracking map (an Immersal map id as text; 3.1.2's "The Immersal map ..." row, Unity-only); "" = none yet
        public string map = "";
    }
}
