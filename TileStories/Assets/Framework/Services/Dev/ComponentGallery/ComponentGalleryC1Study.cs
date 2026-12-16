// U-CL C1 option study: the Playful hand line, Playful glass and Playful dark's lighter strokes, as theme cells on the demo pages.
using System.Collections.Generic;
using System.Linq;

namespace TileStories.DevTools
{
    public static class ComponentGalleryC1Study
    {
        private const string Playful = ComponentGalleryStudy.Balloons, Light = ComponentGalleryStudy.Light, Dark = ComponentGalleryStudy.Dark;
        public const string LineFamily = "f23", GlassFamily = "f24", BoldFamily = "f25";

        public static readonly (string page, string ground)[] Pages = { ("guide", "camera"), ("item", "camera"), ("gallery", "camera"), ("settings", "plain") };
        public static readonly (string page, string ground)[] BoldPages = { ("guide", "camera"), ("item", "camera") };

        private static readonly Dictionary<string, string> Tokens = new()
        {
            ["normal"] = "--ts-hand-normal", ["bold"] = "--ts-hand-bold", ["ink"] = "--ts-hand-ink-share",
        };

        private static IEnumerable<ComponentGalleryStudy.Cell> Line(params (string key, string value)[] values)
        {
            foreach (var (key, value) in values)
            {
                string[] at = key.Split('@');
                string token = Tokens.TryGetValue(at[0], out string t) ? t : "--ts-hand-" + at[0];
                foreach (string mode in new[] { Light, Dark })
                {
                    if (at.Length > 1 && at[1] != mode) continue;
                    if (at.Length == 1 && values.Any(v => v.key == at[0] + "@" + mode)) continue;
                    yield return new ComponentGalleryStudy.Cell(Playful, mode, token, value);
                }
            }
        }

        private static IEnumerable<ComponentGalleryStudy.Cell> Mode(string mode, params (string token, string value)[] values) =>
            values.Select(v => new ComponentGalleryStudy.Cell(Playful, mode, v.token, v.value));

        private static IEnumerable<ComponentGalleryStudy.Cell> Glass(string light, string lightBar, string dark, string darkBar, string darkButton, string glowLight, string glowDark) =>
            Faces(Light, light, lightBar).Concat(Faces(Dark, dark, darkBar))
                .Concat(Mode(Dark, ("--ts-tonal", darkButton), ("--ts-chip-face", darkButton), ("--ts-action-button", darkButton)))
                .Concat(Mode(Light, ("--ts-glow-halo-a", glowLight))).Concat(Mode(Dark, ("--ts-glow-halo-a", glowDark)));

        private static IEnumerable<ComponentGalleryStudy.Cell> Faces(string mode, string face, string bar) =>
            Mode(mode, ("--ts-panel", face), ("--ts-glass-panel", face), ("--ts-app-glass", face), ("--ts-glass-over", face), ("--ts-glass-read", face),
                ("--ts-navbar-glass", bar));

        public static IEnumerable<ComponentGalleryStudy.Cell> LineA() => Line(("normal", "2px"), ("bold", "3px"), ("lo", "0.5"), ("hi", "1.5"),
            ("swell", "1.4"), ("corner-thin", "0.65"), ("seam", "8"), ("amp", "1.3"), ("ink@dark", "0.88"));

        public static IEnumerable<ComponentGalleryStudy.Cell> BoldB2() =>
            Mode(Dark, ("--ts-icon-stroke-scale", "0.6"), ("--ts-hand-bold", "2.6px"), ("--ts-chevron-stroke-bold", "2.4"));

        private static ComponentGalleryStudy.Variant V(string family, string key, string name, string page, IEnumerable<ComponentGalleryStudy.Cell> cells)
        {
            var v = new ComponentGalleryStudy.Variant { Family = family, Key = key, Name = name, Page = page, Looks = ComponentGalleryStudy.PlayfulLooks };
            v.Cells.AddRange(cells);
            return v;
        }

        public static List<ComponentGalleryStudy.Variant> Variants() => new()
        {
            V(LineFamily, "t", "Today (reference)", "guide", Enumerable.Empty<ComponentGalleryStudy.Cell>()),
            V(LineFamily, "a", "Fine-liner with pressure", "guide", LineA()),
            V(LineFamily, "b", "Crossed-corner sketch", "guide", Line(("normal", "1.9px"), ("bold", "2.8px"), ("lo", "0.5"), ("hi", "1.4"), ("swell", "1.8"),
                ("cross", "4.5"), ("amp", "0.7"))),
            V(LineFamily, "c", "Broad nib", "guide", Line(("normal", "2.2px"), ("bold", "3px"), ("nib", "0.3"), ("nib-angle", "30"), ("amp", "0.5"),
                ("ink@dark", "0.9"))),
            V(LineFamily, "d", "Brush with dry ends", "guide", Line(("normal", "2.1px"), ("bold", "3px"), ("lo", "0.45"), ("hi", "1.6"), ("swell", "2.6"),
                ("dry", "3"), ("amp", "1.4"))),
            V(LineFamily, "e", "Pencil grain", "guide", Line(("normal", "2px"), ("bold", "2.8px"), ("lo", "0.7"), ("hi", "1.3"), ("grain", "0.9"),
                ("amp", "1"), ("ink@dark", "0.9"))),
            V(LineFamily, "f", "Dip pen running dry", "guide", Line(("normal", "3px"), ("bold", "3.8px"), ("lo", "0.8"), ("hi", "1.25"), ("fade", "0.65"),
                ("seam", "5"), ("amp", "0.9"))),
            V(GlassFamily, "a", "Milk glass", "guide", LineA().Concat(BoldB2()).Concat(Glass("#FFF8EC@0.84", "#FFF8EC@0.78", "#262E6B@0.88", "#262E6B@0.86", "#262E6B@0.86", "0.4", "0.4"))),
            V(GlassFamily, "b", "Clear tint", "guide", LineA().Concat(BoldB2()).Concat(Glass("#FFF8EC@0.7", "#FFF8EC@0.7", "#262E6B@0.8", "#262E6B@0.8", "#262E6B@0.8", "0.4", "0.35"))),
            V(GlassFamily, "c", "Layered paper", "guide", LineA().Concat(BoldB2()).Concat(Glass("#FFF8EC@0.92", "#FFF8EC@0.86", "#182050@0.92", "#182050@0.88", "#182050@0.88", "0.4", "0.3"))
                .Concat(Mode(Light, ("--ts-sheet-open", "#FFFDF8@0.7"), ("--ts-surface-2", "#FFFDF8@0.7"), ("--ts-tonal", "#FFFDF8@0.7"), ("--ts-chip-face", "#FFFDF8@0.7")))
                .Concat(Mode(Dark, ("--ts-sheet-open", "#3A4590@0.7"), ("--ts-surface-2", "#3A4590@0.7")))),
            V(GlassFamily, "d", "Coloured glass", "guide", LineA().Concat(BoldB2()).Concat(Glass("#FFE9C8@0.8", "#FFE9C8@0.78", "#3B2F8F@0.84", "#3B2F8F@0.84", "#3B2F8F@0.84", "0.6", "0.45"))),
            V(BoldFamily, "t", "Today's strokes (line a)", "guide", LineA()),
            V(BoldFamily, "a", "Icons 2.0", "guide", LineA().Concat(Mode(Dark, ("--ts-icon-stroke-scale", "0.67")))),
            V(BoldFamily, "b", "Icons 1.8, bold line 2.6, chevron 2.4", "guide", LineA().Concat(BoldB2())),
            V(BoldFamily, "c", "Icons 1.6, line 1.6/2.2, chevron 2.0, ink 0.8", "guide", LineA().Concat(Mode(Dark, ("--ts-icon-stroke-scale", "0.53"),
                ("--ts-hand-normal", "1.6px"), ("--ts-hand-bold", "2.2px"), ("--ts-chevron-stroke-bold", "2"), ("--ts-hand-ink-share", "0.8")))),
        };

        public static List<(ComponentGalleryStudy.Variant variant, string page, string ground)> Plan(string family) =>
            Variants().Where(v => v.Family == family)
                .SelectMany(v => (family == BoldFamily ? BoldPages : Pages).Select(p => (v, p.page, p.ground))).ToList();
    }
}
