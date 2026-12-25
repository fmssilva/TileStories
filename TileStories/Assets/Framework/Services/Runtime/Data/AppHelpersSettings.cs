// The wall's app/helpers.json: the helpers' author choices (1.2.5 Helpers, 1.2.7 Celebration).
// run_length: chevrons in the light run, 1-5 (0 or out of range clamps; default 2); edge_light: "ellipse" (default) or "rim"; figure_size: "s", "m" (default) or "l";
// celebrate.snap: rim (default), seal, burst or off; celebrate.goal: stars (default), medal or confetti. No file = every default; an unknown form is its default.
using System;

namespace TileStories.Services
{
    [Serializable]
    public class AppHelpersSettings
    {
        public int run_length = HelperLookRule.RunDefault;
        public string edge_light = HelperLookRule.Ellipse;
        public string figure_size = HelperArrowRule.Medium;
        public AppCelebrateSettings celebrate = new();

        public int RunLength => HelperLookRule.Run(run_length);
        public string EdgeLight => HelperLookRule.EdgeLight(edge_light);
        public string FigureSize => HelperArrowRule.Size(figure_size);
        public string Snap => CelebrateRule.SnapForm(celebrate?.snap);
        public string Goal => CelebrateRule.GoalForm(celebrate?.goal);
    }

    [Serializable]
    public class AppCelebrateSettings
    {
        public string snap = CelebrateRule.Rim;
        public string goal = CelebrateRule.Stars;
    }
}
