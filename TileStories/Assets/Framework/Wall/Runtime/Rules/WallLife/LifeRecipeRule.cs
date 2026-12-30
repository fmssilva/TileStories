// The Wall life kit's recipes, the gate's form and the timing curves.
// A recipe names its material, targets, roles and seed look; never a look value (those are the --ts-mat-life-* tokens, LifeLook).
// Gate (G13): Full plays; Calm stills loops; Reduced = still, the quake as 3 still frames, 1 haptic pulse; flashes at most 3 a second.
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    public enum LifeMaterial { Surface, Sway, Relief, Light, Crack, Particles }

    public enum LifeTargetKind { Wall, Zone, Place, Item, Photo }

    public enum LifeForm { Play, Still, Frames }

    public enum LifeSurfaceMode { Reveal = 0, Flow = 1, Plate = 2, Dusk = 3 }

    public sealed class LifeRecipe
    {
        public string Id = "", Code = "", Name = "", Seed = "", Cue = "", Still = "";
        public bool Loop;
        public bool Shakes;
        public bool Particles;
        public string[] Roles = new string[0];
        public LifeTargetKind[] Targets = new LifeTargetKind[0];
        public LifeMaterial[] Materials = new LifeMaterial[0];
        public string[] Then = new string[0];

        public bool On(LifeTargetKind kind) => Targets.Contains(kind);
        public bool Uses(LifeMaterial m) => Materials.Contains(m);
    }

    public static class LifeRecipeRule
    {
        public const string Colour = "colour", PaintVivid = "paint_vivid", PaintPhoto = "paint_photo", PaintArt = "paint_art", Wind = "wind",
            Lights = "lights", River = "river", Highlight = "highlight", Out = "out", Quake = "quake", Dusk = "dusk", Celebrate = "celebrate", Day = "day";

        public const string Window = "window", Lamp = "lamp", RiverRole = "river", Sky = "sky", Tree = "tree", Sail = "sail", Piece = "piece";
        public const int QuakeFrames = 3, ReducedPulses = 1, FullPulses = 3;
        public const double MaxFlashesPerSecond = WallLifeFlashRule.MaxPerSecond;

        private static readonly LifeTargetKind[] Surfaces = { LifeTargetKind.Wall, LifeTargetKind.Zone, LifeTargetKind.Place };
        private static readonly LifeTargetKind[] Pictures = { LifeTargetKind.Place, LifeTargetKind.Item, LifeTargetKind.Photo };

        public static readonly IReadOnlyList<LifeRecipe> All = new[]
        {
            R("R1", Colour, "A cor volta", "wl_colour", "", false, "the region in colour", new[] { LifeTargetKind.Wall, LifeTargetKind.Zone, LifeTargetKind.Place, LifeTargetKind.Photo },
                new[] { LifeMaterial.Surface, LifeMaterial.Light, LifeMaterial.Particles }, particles: true),
            R("R2", PaintVivid, "Pintar · cor viva", "", "", false, "the place in its colour plate", Pictures, new[] { LifeMaterial.Surface, LifeMaterial.Light }),
            R("R2", PaintPhoto, "Pintar · imagem real", "", "", false, "the place as today's photo", Pictures, new[] { LifeMaterial.Surface, LifeMaterial.Light }),
            R("R2", PaintArt, "Pintar · estilo artístico", "", "", false, "the place as a painting", Pictures, new[] { LifeMaterial.Surface, LifeMaterial.Light }),
            R("R3", Wind, "Vento", "wl_curtain", "", true, "the trees and sails still", new[] { LifeTargetKind.Wall, LifeTargetKind.Zone },
                new[] { LifeMaterial.Sway, LifeMaterial.Particles }, roles: new[] { Tree, Sail }, particles: true),
            R("R4", Lights, "Luzes acendem", "wl_lanterns", "", true, "the windows and lamps lit, steady", Surfaces,
                new[] { LifeMaterial.Light }, roles: new[] { Window, Lamp }),
            R("R5", River, "Rio e céu", "wl_flow_river", "", true, "the river and sky as they are", new[] { LifeTargetKind.Wall, LifeTargetKind.Zone },
                new[] { LifeMaterial.Surface, LifeMaterial.Light }, roles: new[] { RiverRole, Sky }),
            R("R6", Highlight, "Destaque", "wl_window", "", true, "the place lifted, lit, still", new[] { LifeTargetKind.Place, LifeTargetKind.Item },
                new[] { LifeMaterial.Relief, LifeMaterial.Light, LifeMaterial.Particles }, particles: true),
            R("R7", Out, "Sai da parede", "wl_window", "", false, "the piece standing off the wall", new[] { LifeTargetKind.Zone, LifeTargetKind.Place, LifeTargetKind.Item, LifeTargetKind.Photo },
                new[] { LifeMaterial.Relief, LifeMaterial.Sway, LifeMaterial.Particles }, roles: new[] { Piece }, particles: true),
            R("R9", Quake, "Sismo 1755", "", UiCueRule.Quake, false, "three still frames: before, cracked, after", new[] { LifeTargetKind.Wall, LifeTargetKind.Zone },
                new[] { LifeMaterial.Crack, LifeMaterial.Particles }, particles: true, shakes: true),
            R("R10", Dusk, "Entardecer", "wl_golden", "", false, "the wall at dusk", new[] { LifeTargetKind.Wall, LifeTargetKind.Zone, LifeTargetKind.Photo },
                new[] { LifeMaterial.Surface }),
            R("R11", Celebrate, "Celebrar", "", UiCueRule.Reward, false, "the photo as it is", new[] { LifeTargetKind.Photo, LifeTargetKind.Place },
                new[] { LifeMaterial.Particles }, particles: true),
            R("R10+R4", Day, "Um dia", "", "", false, "the wall at dusk, the lights lit", new[] { LifeTargetKind.Wall },
                new[] { LifeMaterial.Surface, LifeMaterial.Light }, then: new[] { Dusk, Lights }),
        };

        public static LifeRecipe Of(string id) => All.FirstOrDefault(r => r.Id == id);

        public static LifeRecipe OfSeed(string seedLook) => All.FirstOrDefault(r => r.Seed == seedLook);

        public static LifeForm Form(LifeRecipe recipe, MotionResolved motion)
        {
            if (recipe == null) return LifeForm.Still;
            if (motion.Reduce) return recipe.Shakes ? LifeForm.Frames : LifeForm.Still;
            if (motion.Calm && recipe.Loop) return LifeForm.Still;
            return LifeForm.Play;
        }

        public static bool Shakes(LifeRecipe recipe, LifeForm form) => recipe != null && recipe.Shakes && form == LifeForm.Play;

        public static bool Particles(LifeRecipe recipe, LifeForm form) => recipe != null && recipe.Particles && form == LifeForm.Play;

        public static int HapticPulses(LifeRecipe recipe, LifeForm form) =>
            recipe == null || !recipe.Shakes ? 0 : form == LifeForm.Play ? FullPulses : ReducedPulses;

        public static double StepS(double stepS) => Math.Max(stepS, 1 / MaxFlashesPerSecond);

        public static double Enter(double t, double enterS, double settle)
        {
            if (enterS <= 0) return 1;
            double x = Math.Max(0, Math.Min(1, t / enterS));
            double c = 1 + Math.Max(0, settle) * 4;
            double u = x - 1;
            return 1 + (c + 1) * u * u * u + c * u * u;
        }

        public static double Breath(double t, double breathS) => breathS <= 0 ? 0 : 0.5 - 0.5 * Math.Cos(2 * Math.PI * t / breathS);

        public static double Lit(double t, int index, double stepS, double enterS) => Math.Max(0, Math.Min(1, (t - index * StepS(stepS)) / Math.Max(1e-3, enterS)));

        public static double QuakeFrame(int frame) => frame <= 0 ? 0 : frame >= QuakeFrames - 1 ? 1 : 0.5;

        private static LifeRecipe R(string code, string id, string name, string seed, string cue, bool loop, string still, LifeTargetKind[] targets,
            LifeMaterial[] materials, string[] roles = null, bool particles = false, bool shakes = false, string[] then = null) => new LifeRecipe
        {
            Code = code, Id = id, Name = name, Seed = seed, Cue = cue, Loop = loop, Still = still, Targets = targets, Materials = materials,
            Roles = roles ?? new string[0], Particles = particles, Shakes = shakes, Then = then ?? new string[0],
        };
    }
}
