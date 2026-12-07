// On tap composer records: parts, options, needs, plans and the env
using System;
using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Wall
{
    // One need of a part's option (the Lab's TAP_PARTS needs: data, never code, on the dependent option): a part resolved before it is in
    // (or not in) a set of keys; any of several needs; the phone's env value at least Min (the width in pt: it yields on its own); or an env
    // flag equal to Eq (the roles told apart: it greys). Why is the Editor's words when it fails ("a balloon holds only its words"); the
    // warning is "<option> (<why>): using <option taken>"; a need inside Any has no words of its own
    public sealed class TapNeed
    {
        public readonly string Part;
        public readonly IReadOnlyList<string> In;
        public readonly IReadOnlyList<string> Not;
        public readonly IReadOnlyList<TapNeed> Any;
        public readonly string Env;
        public readonly double Min;
        public readonly bool? Eq;
        public readonly string Why;

        private TapNeed(string part, IReadOnlyList<string> inKeys, IReadOnlyList<string> notKeys, IReadOnlyList<TapNeed> any, string env, double min, bool? eq, string why)
        {
            Part = part;
            In = inKeys;
            Not = notKeys;
            Any = any;
            Env = env;
            Min = min;
            Eq = eq;
            Why = why ?? "";
        }

        public static TapNeed PartIn(string part, string why, params string[] keys) => new TapNeed(part, keys, null, null, null, 0, null, why);
        public static TapNeed PartNot(string part, string why, params string[] keys) => new TapNeed(part, null, keys, null, null, 0, null, why);
        public static TapNeed AnyOf(string why, params TapNeed[] needs) => new TapNeed(null, null, null, needs, null, 0, null, why);
        public static TapNeed EnvMin(string env, double min, string why) => new TapNeed(null, null, null, null, env, min, null, why);
        public static TapNeed EnvEq(string env, bool eq, string why) => new TapNeed(null, null, null, null, env, 0, eq, why);

        // A need the phone meets on its own, never a pick: it yields at run time and is ignored when the Editor greys a pick (tapNeedFail's noEnv)
        public bool Yields => Env != null && Eq == null;

        // The need written as the Lab writes it, for the parity test: "body!none,balloon", "place=arc", "width>=600", "roles=true",
        // "any(layers!single|picture=piece)"
        public override string ToString() =>
            Any != null ? "any(" + string.Join("|", Any.Select(a => a.ToString())) + ")"
            : Env != null ? (Eq != null ? Env + "=" + (Eq.Value ? "true" : "false") : Env + ">=" + Min.ToString(System.Globalization.CultureInfo.InvariantCulture))
            : Part + (Not != null ? "!" + string.Join(",", Not) : "=" + string.Join(",", In ?? new string[0]));
    }

    // One option of a part (the Lab's Def): its key, its Editor name, its Unity path (the view's: OnTapView, OnTapLine, a sprite...), its
    // cost class (EffectKinds.CostPoints) and its needs. A Body option names the parts it draws (Uses; null = every part) and, when it
    // draws only some, the Editor's words for the others (Unused: "the tap opens the card itself")
    public sealed class TapPartDef
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string UnityPath;
        public readonly string Cost;
        public readonly IReadOnlyList<TapNeed> Needs;
        public readonly IReadOnlyList<string> Uses;
        public readonly string Unused;

        public TapPartDef(string key, string name, string unityPath, string cost, params TapNeed[] needs) : this(key, name, unityPath, cost, needs, null, "") { }

        private TapPartDef(string key, string name, string unityPath, string cost, TapNeed[] needs, IReadOnlyList<string> uses, string unused)
        {
            Key = key ?? "";
            Name = name ?? "";
            UnityPath = unityPath ?? "";
            Cost = cost ?? "";
            Needs = needs ?? new TapNeed[0];
            Uses = uses;
            Unused = unused ?? "";
        }

        // A Body option: no needs (the body never yields), the parts it draws
        public static TapPartDef Body(string key, string name, string unityPath, string cost, IReadOnlyList<string> uses, string unused = "") =>
            new TapPartDef(key, name, unityPath, cost, new TapNeed[0], uses, unused);
    }

    // One part of the float and its registry of options (the Lab's TAP_PARTS[part]): the Editor's row name and help
    public sealed class TapPart
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Help;
        public readonly IReadOnlyList<TapPartDef> Options;
        private readonly Dictionary<string, TapPartDef> _byKey = new Dictionary<string, TapPartDef>();

        public TapPart(string key, string name, string help, params TapPartDef[] options)
        {
            Key = key ?? "";
            Name = name ?? "";
            Help = help ?? "";
            Options = options ?? new TapPartDef[0];
            foreach (var o in Options)
                if (!_byKey.ContainsKey(o.Key)) _byKey[o.Key] = o;
        }

        public TapPartDef Def(string key) => key != null && _byKey.TryGetValue(key, out var d) ? d : null;
    }

    // A recipe: one pick sets every part, and its focus on the place (ring, spotlight, pulse, none) (the Lab's TAP_RECIPES record; a new
    // recipe is one record)
    public sealed class TapRecipe
    {
        public readonly string Key;
        public readonly string Name;
        public readonly string Focus;
        public readonly IReadOnlyDictionary<string, string> Parts;

        public TapRecipe(string key, string name, IReadOnlyDictionary<string, string> parts, string focus = "none")
        {
            Key = key ?? "";
            Name = name ?? "";
            Focus = focus ?? "";
            Parts = parts ?? new Dictionary<string, string>();
        }
    }

    // The registries the resolver reads: the parts in the order they resolve (a part's needs read only the parts before it; Body first),
    // each part's options and the recipes (the first is the recipe an unknown key takes). OnTapComposeRule.Registry is the app's; a test may
    // pass its own
    public sealed class TapComposeRegistry
    {
        public readonly IReadOnlyList<TapPart> Parts;
        public readonly IReadOnlyList<TapRecipe> Recipes;
        private readonly Dictionary<string, TapPart> _parts = new Dictionary<string, TapPart>();
        private readonly Dictionary<string, TapRecipe> _recipes = new Dictionary<string, TapRecipe>();

        public TapComposeRegistry(IReadOnlyList<TapPart> parts, IReadOnlyList<TapRecipe> recipes)
        {
            Parts = parts ?? new TapPart[0];
            Recipes = recipes ?? new TapRecipe[0];
            if (Recipes.Count == 0) throw new ArgumentException("On tap's composer: no recipe");
            foreach (var p in Parts)
                if (!_parts.ContainsKey(p.Key)) _parts[p.Key] = p;
            foreach (var r in Recipes)
                if (!_recipes.ContainsKey(r.Key)) _recipes[r.Key] = r;
        }

        public TapPart Part(string key) => key != null && _parts.TryGetValue(key, out var p) ? p : null;
        public TapRecipe Recipe(string key) => key != null && _recipes.TryGetValue(key, out var r) ? r : null;
    }

    // What the phone is now, the needs' env (the Lab's tapEnv {width, roles}): its width in pt (the safe area's, re-read on a turn) and
    // whether the look tells Story's and Guide's role colours apart (null: unknown, the need passes, as the Lab's absent value)
    public readonly struct TapEnv
    {
        public readonly double WidthPt;
        public readonly bool? Roles;

        public TapEnv(double widthPt, bool? roles = null)
        {
            WidthPt = widthPt;
            Roles = roles;
        }

        // An env value by its need's name; an unknown name is NaN, so its need fails (the Lab's +env[n.env] >= min on undefined)
        public double Get(string name) => name == "width" ? WidthPt : double.NaN;

        // An env flag by its need's name; an unknown name is null, so its need passes (the Lab's env[n.env] == null)
        public bool? Flag(string name) => name == "roles" ? Roles : null;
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

    // The plan: the recipe taken, every part's option, the warnings, and the parts not used (the body does not draw them, or none of their
    // options can work; each keeps a value, the view ignores it) (the Lab's {recipe, plan, warns, unused})
    public sealed class TapPlan
    {
        public readonly string Recipe;
        public readonly IReadOnlyDictionary<string, string> Parts;
        public readonly IReadOnlyList<TapComposeWarning> Warnings;
        public readonly IReadOnlyList<string> Unused;

        public TapPlan(string recipe, IReadOnlyDictionary<string, string> parts, IReadOnlyList<TapComposeWarning> warnings, IReadOnlyList<string> unused = null)
        {
            Recipe = recipe ?? "";
            Parts = parts ?? new Dictionary<string, string>();
            Warnings = warnings ?? new TapComposeWarning[0];
            Unused = unused ?? new string[0];
        }

        public string this[string part] => Parts.TryGetValue(part, out var v) ? v : "";

        public bool IsUnused(string part) => Unused.Contains(part);
    }

    // One cell a Body or Recipe pick moved (the Lab's tapCascade change {part, from, to})
    public sealed class TapCascadeChange
    {
        public readonly string Part;
        public readonly string From;
        public readonly string To;

        public TapCascadeChange(string part, string from, string to)
        {
            Part = part ?? "";
            From = from ?? "";
            To = to ?? "";
        }

        public override string ToString() => Part + ":" + From + ">" + To;
    }

    // The overrides after a Body or Recipe pick, and the cells it moved (named in the drawer's note, one Undo group)
    public sealed class TapCascade
    {
        public readonly IReadOnlyDictionary<string, string> Over;
        public readonly IReadOnlyList<TapCascadeChange> Changes;

        public TapCascade(IReadOnlyDictionary<string, string> over, IReadOnlyList<TapCascadeChange> changes)
        {
            Over = over ?? new Dictionary<string, string>();
            Changes = changes ?? new TapCascadeChange[0];
        }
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

    // The float facing the wall as the phone turns (the Lab's tapDepth): its turn toward the camera (degrees, signed as the yaw: the Wall
    // panel class's, WallPanelTurnRule; OT-90 replaced the old hinge past 30), which edge it turns on, the angle it is then seen at, and the
    // lectern's lean toward the phone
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
