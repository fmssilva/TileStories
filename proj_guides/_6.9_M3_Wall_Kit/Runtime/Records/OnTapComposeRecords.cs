using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    // One need of a part's option (the Lab's TAP_PARTS needs: data, never code): a part resolved before it is in (or not in) a set of
    // keys, or the phone's env value (its width in pt) is at least Min. Why is the Editor's words when it fails ("A balloon has no
    // window"); the warning is Why + ": using " + the option taken
    public sealed class TapNeed
    {
        public readonly string Part;
        public readonly IReadOnlyList<string> In;
        public readonly IReadOnlyList<string> Not;
        public readonly string Env;
        public readonly double Min;
        public readonly string Why;

        private TapNeed(string part, IReadOnlyList<string> inKeys, IReadOnlyList<string> notKeys, string env, double min, string why)
        {
            Part = part;
            In = inKeys;
            Not = notKeys;
            Env = env;
            Min = min;
            Why = why ?? "";
        }

        public static TapNeed PartIn(string part, string why, params string[] keys) => new TapNeed(part, keys, null, null, 0, why);
        public static TapNeed PartNot(string part, string why, params string[] keys) => new TapNeed(part, null, keys, null, 0, why);
        public static TapNeed EnvMin(string env, double min, string why) => new TapNeed(null, null, null, env, min, why);

        // The need written as the Lab writes it, for the parity test: "body!none,balloon", "place=arc", "width>=600"
        public override string ToString() =>
            Env != null ? Env + ">=" + Min : Part + (Not != null ? "!" + string.Join(",", Not) : "=" + string.Join(",", In ?? new string[0]));
    }

    // One option of a part (the Lab's Def): its key, its Editor name, its Unity path (the view's: OnTapView, OnTapLine, a sprite...),
    // its cost class (EffectKinds.CostPoints), its needs and where it falls back when one fails ("" = the part's first that passes)
    public sealed class TapPartDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string UnityPath;
        public readonly string Cost;
        public readonly IReadOnlyList<TapNeed> Needs;
        public readonly string Fallback;

        public TapPartDef(string key, string name, string unityPath, string cost, string fallback = "", params TapNeed[] needs)
        {
            Key = key ?? "";
            Name = name ?? "";
            UnityPath = unityPath ?? "";
            Cost = cost ?? "";
            Fallback = fallback ?? "";
            Needs = needs ?? new TapNeed[0];
        }
    }

    // One part of the float and its registry of options (the Lab's TAP_PARTS[part]): the Editor's row name and help
    public sealed class TapPart
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Help;
        public readonly IReadOnlyList<TapPartDef> Options;

        public TapPart(string key, string name, string help, params TapPartDef[] options)
        {
            Key = key ?? "";
            Name = name ?? "";
            Help = help ?? "";
            Options = options ?? new TapPartDef[0];
        }

        public TapPartDef Def(string key) => Options.FirstOrDefault(o => o.Key == key);
    }

    // A recipe: one pick sets every part (the Lab's TAP_RECIPES record; a new recipe is one record)
    public sealed class TapRecipe
    {
        public readonly string Key;
        public readonly string Name;
        public readonly IReadOnlyDictionary<string, string> Parts;

        public TapRecipe(string key, string name, IReadOnlyDictionary<string, string> parts)
        {
            Key = key ?? "";
            Name = name ?? "";
            Parts = parts ?? new Dictionary<string, string>();
        }
    }

    // The registries the resolver reads: the parts in the order they resolve (a part's needs read only the parts before it), each part's
    // options and the recipes (the first is the fallback recipe). OnTapComposeRule.Registry is the app's; a test may pass its own
    public sealed class TapComposeRegistry
    {
        public readonly IReadOnlyList<TapPart> Parts;
        public readonly IReadOnlyList<TapRecipe> Recipes;

        public TapComposeRegistry(IReadOnlyList<TapPart> parts, IReadOnlyList<TapRecipe> recipes)
        {
            Parts = parts ?? new TapPart[0];
            Recipes = recipes ?? new TapRecipe[0];
            if (Recipes.Count == 0) throw new ArgumentException("On tap's composer: no recipe");
        }

        public TapPart Part(string key) => Parts.FirstOrDefault(p => p.Key == key);
        public TapRecipe Recipe(string key) => Recipes.FirstOrDefault(r => r.Key == key);
    }

    // What the phone is now, the needs' env (the Lab's env {width}): its width in pt
    public readonly struct TapEnv
    {
        public readonly double WidthPt;

        public TapEnv(double widthPt)
        {
            WidthPt = widthPt;
        }

        // An env value by its need's name; an unknown name is NaN, so its need fails (the Lab's +env[n.env] >= min on undefined)
        public double Get(string name) => name == "width" ? WidthPt : double.NaN;
    }

    // A pick the resolver changed, named (never a silent change): the part, what was asked, what it took, and the Editor's line
    public sealed class TapComposeWarning
    {
        public readonly string Part;
        public readonly string Want;
        public readonly string Got;
        public readonly string Text;

        public TapComposeWarning(string part, string want, string got, string text)
        {
            Part = part ?? "";
            Want = want ?? "";
            Got = got ?? "";
            Text = text ?? "";
        }

        public override string ToString() => Text;
    }

    // The plan: the recipe taken, every part's option, and the warnings (the Lab's {recipe, plan, warns})
    public sealed class TapPlan
    {
        public readonly string Recipe;
        public readonly IReadOnlyDictionary<string, string> Parts;
        public readonly IReadOnlyList<TapComposeWarning> Warnings;

        public TapPlan(string recipe, IReadOnlyDictionary<string, string> parts, IReadOnlyList<TapComposeWarning> warnings)
        {
            Recipe = recipe ?? "";
            Parts = parts ?? new Dictionary<string, string>();
            Warnings = warnings ?? new TapComposeWarning[0];
        }

        public string this[string part] => Parts.TryGetValue(part, out var v) ? v : "";
    }

    // The idle loop of an open float, resolved for its form (the Lab's tcpIdle): its travel (Bob, pt up), its turn (Sway, degrees each
    // way about its centre), its period (s; 0 = no loop), the form, and how far any point moves (the hit area's pad at rest)
    public readonly struct TapIdle
    {
        public readonly string Key;
        public readonly EffectForm Form;
        public readonly double AmpPt;
        public readonly double TiltDeg;
        public readonly double PeriodS;
        public readonly double MaxMovePt;

        public TapIdle(string key, EffectForm form, double ampPt, double tiltDeg, double periodS, double maxMovePt)
        {
            Key = key ?? "";
            Form = form;
            AmpPt = ampPt;
            TiltDeg = tiltDeg;
            PeriodS = periodS;
            MaxMovePt = maxMovePt;
        }

        // It plays, so it takes one of the policy's loops in view (the Lab's effects.loopsTaken)
        public bool Loops => PeriodS > 0;
    }

    // The float facing the wall as the phone turns (the Lab's tapDepth): the hinge on its near edge past the hinge angle (degrees,
    // signed as the yaw), which edge it turns on, the angle it is then seen at, and the lectern's lean toward the phone
    public readonly struct TapFacing
    {
        public readonly double HingeDeg;
        public readonly bool PivotRight;
        public readonly double SeenDeg;
        public readonly double TiltDeg;

        public TapFacing(double hingeDeg, bool pivotRight, double seenDeg, double tiltDeg)
        {
            HingeDeg = hingeDeg;
            PivotRight = pivotRight;
            SeenDeg = seenDeg;
            TiltDeg = tiltDeg;
        }
    }

    // The buttons on an arc round the marker (the Lab's tcpArc): each disc's centre, the arc's box (an obstacle of the solver) and
    // whether it hangs under the marker (else over it, the screen's foot being near)
    public sealed class TapArc
    {
        public readonly IReadOnlyList<SpotPoint> Centres;
        public readonly SpotBox Box;
        public readonly bool Down;

        public TapArc(IReadOnlyList<SpotPoint> centres, SpotBox box, bool down)
        {
            Centres = centres;
            Box = box;
            Down = down;
        }
    }

    // The frame guard's memory (the Lab's EFFECT_GUARD {steps, over, under}): the steps dropped, and the seconds over and under budget
    public readonly struct EffectGuardState
    {
        public readonly int Steps;
        public readonly double OverS;
        public readonly double UnderS;

        public EffectGuardState(int steps, double overS, double underS)
        {
            Steps = steps;
            OverS = overS;
            UnderS = underS;
        }
    }
}
