# H8 · Today's city from the painter's eye (a $0 draft)

The plain massing of today's city in the Lab's section of the panel (the riverfront round the Igreja de São Paulo, Santos to the Corpo
Santo), seen from the painter's own eye: the wall's strip camera (`lab_src/src/world/geo-plan.js`). White glaze, cobalt edges, like a
ceramic model. One pre-rendered image, transparent where nothing stands; the Lab reveals it out of the tiles along the tile grid
(`lab_src/src/world/geo-rise.js`, the look `ml_city3d`) and as act 4's today's city (the wipe). No `.glb` in the Lab.

## The steps

| Step | Script | What it makes |
|---|---|---|
| 1 | `h8_fetch.py [endpoint]` | `source/osm_buildings.json`: the section's building footprints, one Overpass API query (heights: OSM `height`, else `building:levels` × 3.2 m, else 12 m) |
| 2 | `h8_mesh.py` | `source/massing_geo.json`: the massing as one height-field mesh on a 4 m grid (from the footprints; without them, a fallback from the streets alone: a 22 m band of each block along its streets, at 14 m) |
| 3 | `node h8_project.js` | `source/massing_wall.json`: every corner through the wall's georeference (the along-river line, the strip camera, the warp) into the wall's units, with its distance inland as the depth |
| 4 | Blender 5.2 `h8_blender.py -- <take>` | `takes/city3d_take<take>.png`: an orthographic render of the projected mesh (the strip camera as a vertex transform), Cycles on the CPU, 24 samples, Freestyle cobalt lines, 2560 × 1766 (4 px a wall unit), RGBA |

The command, from this folder:

```
python h8_fetch.py
python h8_mesh.py
node h8_project.js
"C:/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup -t 2 -P h8_blender.py -- 1
copy takes\city3d_take1.png city3d_take1.png
```

Then `python ../scripts/m13_static_maps.py` draws the static maps again (they add the footprints when `source/osm_buildings.json` exists).

## The draft now

- **Take 2 is picked** (rendered from the buildings' footprints on 2026-11-29, by the Architect; copied over `city3d_take1.png`, the file the
  record `h8_city3d` in `lab_src/src/core/media.js` names): about 90 s on two threads. The footprints' query answered on its fifth try
  that day (the main server had given 502 three times, a mirror twice timed out): 3366 footprints, heights from `height` (52),
  `building:levels` (839) or 12 m (2475). Take 1 (`takes/city3d_take1.png`, the streets-only fallback blocks at 14 m) is kept beside
  it for comparison. The static maps were drawn again with the footprints.
- **Unity:** the massing built in the Editor from the footprints and the DGT LiDAR heights, drawn by `StripCameraProjection` (the same
  projection as a Shader Graph custom function), 0-4 cm proud of the wall plane; the rise a per-cell threshold in its shader.

## Sources and credits

- Streets, coastline: © OpenStreetMap contributors, ODbL 1.0 (openstreetmap.org/copyright), the Lab's fixture `world/geo-osm-lab.js`.
- Footprints (when fetched): © OpenStreetMap contributors, ODbL 1.0.
- Heights: estimated (OSM tags or a default); the DGT LiDAR (CC BY 4.0) is the Unity path.
- Shown on the wall with its credit: "City in 3D: © OpenStreetMap contributors, heights estimated".
- No key, no account, no paid service, no map tiles; Google's content is never an input.
