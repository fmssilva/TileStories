// The wall's app/helpers.json: the helpers' author choices (1.2.5 Helpers).
// run_length: chevrons in the light run, 1-5 (0 or out of range clamps; default 2, short so a piece can sit at the edge); edge_light:
// "ellipse" (default) or "rim"; figure_size: the visitor figure "s", "m" (default) or "l". No file = every default.
using System;

namespace TileStories.Services
{
    [Serializable]
    public class AppHelpersSettings
    {
        public int run_length = HelperLookRule.RunDefault;
        public string edge_light = HelperLookRule.Ellipse;
        public string figure_size = HelperArrowRule.Medium;

        public int RunLength => HelperLookRule.Run(run_length);
        public string EdgeLight => HelperLookRule.EdgeLight(edge_light);
        public string FigureSize => HelperArrowRule.Size(figure_size);
    }
}
