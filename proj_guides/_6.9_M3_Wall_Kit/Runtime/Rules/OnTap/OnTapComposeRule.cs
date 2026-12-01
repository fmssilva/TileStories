using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // On tap's composer (the Lab's src/world/on-tap-compose.js, round L2b; R3 On tap §0, §6; the developer, 2026-12-01: "the R3 defaults,
    // every good option composable"; Editor node 1.3.5 app.screens.on-tap, its Recipe row and Compose foldout; Places › a place › its
    // marker look). The float a tap opens is built from 12 independent parts, each picked from its own registry; a Recipe sets every part
    // in one pick; each part may be overridden as a design cell of its own ("recipe" = the recipe's).
    //   - Resolve(recipe, over, env): the parts in Order, each the override, else the recipe's (an unknown key: named, the recipe's
    //     taken); a pick whose needs fail falls back along its Def's fallback, then the part's first option not yet tried (a visited set:
    //     it always ends); the warning is the first failed need's why + ": using " + the option taken. Never a throw, never a silent change.
    //   - PlanFor(settings, style, mode, placeTapMarker, env): the cells read through ThemeCellRule; a place's marker pick wins.
    // The drawing (the bodies, pictures, buttons, layers, sub-buttons, the line, the arc) is OnTapView's and OnTapLine's; the line's path is
    // OnTapRouteRule's, the arc OnTapArcRule's, the hinge OnTapFacingRule's, the idle OnTapIdleRule's.
    public static class OnTapComposeRule
    {
        // The part keys, in the order they resolve (TAP_PART_ORDER)
        public const string Layers = "layers", Body = "body", Picture = "picture", Place = "place", Look = "look", Line = "line",
            Route = "route", Marker = "marker", Sub = "sub", Facing = "facing", Entrance = "entrance", Idle = "idle";

        // A compose cell's value for "the recipe's" (an empty or unknown cell shows it too)
        public const string FromRecipe = "recipe";

        public static readonly IReadOnlyList<string> Order = new[] { Layers, Body, Picture, Place, Look, Line, Route, Marker, Sub, Facing, Entrance, Idle };

        private static TapNeed One(string why) => TapNeed.PartIn(Layers, why, "single");
        private static TapNeed NoBody(string why) => TapNeed.PartNot(Body, why, "none");

        // The 12 registries (TAP_PARTS): 51 options
        public static readonly IReadOnlyList<TapPart> Parts = new[]
        {
            new TapPart(Layers, "Layers", "How many planes the panel is: one, three cards fanned out of the marker, or four plates floating at depths (Constellation: only where the screen is 600 pt wide).",
                new TapPartDef("single", "Single", "one World Space UIDocument (OnTapView)", "light"),
                new TapPartDef("fan", "Fan-out", "three UIDocuments at 1, 3.4 and 5.8 cm, fanned in from the marker", "medium"),
                new TapPartDef("constellation", "Constellation", "four UIDocuments at depths, laid out for the screen's width", "heavy", "single",
                    TapNeed.EnvMin("width", 600, "Constellation needs a tablet or a turned phone (600 pt wide)"))),
            new TapPart(Body, "Body", "What holds the words and the buttons.",
                new TapPartDef("plaque", "Plaque (shadow box)", "PanelView solid + a gold hairline; the picture a quad 1.6 cm behind its window", "light"),
                new TapPartDef("bubble", "Bubble", "RoughFrame (Playful) or PanelView's large radius, its tail toward the marker", "light"),
                new TapPartDef("card", "Card", "CardView (layout tag)", "light"),
                new TapPartDef("lectern", "Lectern", "PanelView on a brass rod, leaning 9 deg toward the phone", "light", "card", One("A lectern stands as one plate")),
                new TapPartDef("balloon", "Balloon", "a balloon sprite (tinted, its highlight), the words in its widest band", "medium", "bubble",
                    One("Fan-out and Constellation lay flat plates, not a balloon")),
                new TapPartDef("signpost", "Signpost", "a plank sprite (9-slice) with two nails, on its post", "light", "card", One("A signpost stands as one plank")),
                new TapPartDef("note", "Pinned note", "a paper sprite and two tape sprites (dark: a chalk slate in a frame)", "light", "card", One("A pinned note is one sheet")),
                new TapPartDef("none", "None (buttons only)", "no panel: the buttons alone round the marker", "none", "card", One("Buttons alone have no plates to lay out"))),
            new TapPart(Picture, "Picture", "The place's picture on the body.",
                new TapPartDef("arch", "Arch window (recessed)", "TsMaskedImage (_Motif arch) on a quad 1.6 cm behind the panel: it shifts as the phone moves", "light", "round",
                    NoBody("Buttons alone show no picture"), TapNeed.PartNot(Body, "A balloon has no window", "balloon")),
                new TapPartDef("bleed", "Bleed with scrim", "TsMaskedImage under the words (_ScrimStart, _ScrimAlpha, _ScrimTint)", "light", "round",
                    NoBody("Buttons alone show no picture"), TapNeed.PartIn(Body, "The picture bleeds only under a panel", "plaque", "bubble", "card", "lectern")),
                new TapPartDef("round", "Round portrait", "TsMaskedImage, a circle with its outline", "light", "none", NoBody("Buttons alone show no picture")),
                new TapPartDef("strip", "Top strip", "TsMaskedImage, a band at the panel's top", "light", "round",
                    NoBody("Buttons alone show no picture"), TapNeed.PartNot(Body, "A balloon has no top edge", "balloon")),
                new TapPartDef("none", "None", "no picture: the words alone", "none")),
            new TapPart(Place, "Buttons place", "Where the buttons stand.",
                new TapPartDef("inbody", "In the body (one row)", "the row inside OnTapView", "light", "arc", NoBody("Buttons alone have no body to sit in")),
                new TapPartDef("arc", "Arc round the marker", "OnTapArcRule: discs on an arc round the marker, facing the phone", "light"),
                new TapPartDef("beside", "Floating beside the body", "a column UIDocument beside the panel", "light", "arc", NoBody("Floating beside needs a body")),
                new TapPartDef("strings", "On strings (balloons)", "each button a small UIDocument tied by a LineRenderer string to one knot", "medium", "arc",
                    NoBody("Strings hang under a body"))),
            new TapPart(Look, "Button look", "How each button is drawn.",
                new TapPartDef("pill", "Pill + glass discs", "ButtonView (the main pill) + IconButtonView discs", "light"),
                new TapPartDef("roles", "Role discs with lips", "IconButtonView in its role's colour, with its lip", "light"),
                new TapPartDef("minis", "Mini balloons", "balloon sprites in the role colours, a label pill under each", "light", "roles",
                    TapNeed.PartNot(Place, "Mini balloons need room to float", "inbody")),
                new TapPartDef("chips", "Chips", "ChipView rows, 44 pt tall", "light")),
            new TapPart(Line, "Line", "What ties the panel to its marker.",
                new TapPartDef("straight", "Straight", "LineRenderer, a three-band texture (halo, core, halo), alignment TransformZ", "light"),
                new TapPartDef("string", "String", "LineRenderer of 24 points: a soft S-curve", "light"),
                new TapPartDef("spring", "Spring", "LineRenderer coil (about 100 points, rebuilt on a change only)", "light"),
                new TapPartDef("rod", "Rod (brass)", "LineRenderer with the brass ramp", "light"),
                new TapPartDef("post", "Post (wood)", "LineRenderer 11 pt wide, the wood ramp", "light"),
                new TapPartDef("pencil", "Pencil", "LineRenderer with a tiled dash texture", "light"),
                new TapPartDef("none", "None", "no line", "none", "string", TapNeed.PartNot(Place, "On strings needs a line", "strings"))),
            new TapPart(Route, "Line route", "How the line passes a model standing on the place.",
                new TapPartDef("around", "Around the model", "OnTapRouteRule: an elbow (16 pt) or an S-curve on the free side", "light", "direct",
                    TapNeed.PartNot(Line, "A rod or a post runs straight", "rod", "post")),
                new TapPartDef("direct", "Direct (x-ray)", "the line's ZTest LEqual pass hidden by the model, a ZTest Greater pass of dashes", "light")),
            new TapPart(Marker, "Marker with a model or region", "The place's marker while On tap is open, when the place has a model or a region (the model or region itself is then the tap target).",
                new TapPartDef("show", "Show", "the marker as it is", "light"),
                new TapPartDef("dot", "Small dot", "a 14 pt dot inside the line's 24 pt ring", "none"),
                new TapPartDef("hide", "Hide", "only the line's ring while On tap is open", "none", "dot", TapNeed.PartNot(Place, "Arc round the marker needs a marker", "arc"))),
            new TapPart(Sub, "Sub-buttons open", "How Media opens its kinds (Then & now, Gallery, 3D, 360).",
                new TapPartDef("inline", "Inline swap", "the body's line and row become a 2 x 2 grid and Back, in place", "light", "arcfan", NoBody("Inline swap needs a body")),
                new TapPartDef("arcfan", "Arc fan", "four small cards fanned out of Media", "light", "floatup", NoBody("Arc fan opens over a body")),
                new TapPartDef("ringturn", "Ring turn", "the kinds take the arc's slots, the close on the marker", "light", "inline",
                    TapNeed.PartIn(Place, "Ring turn needs the buttons round the marker", "arc")),
                new TapPartDef("floatup", "Float up", "four small balloons rise over the body", "light", "ringturn", NoBody("Float up rises over a body"))),
            new TapPart(Facing, "Facing", "Wall: the panel lies on the wall beside the place and stays there as the phone moves; past 30 deg it hinges on its near edge toward the phone. Phone: it always faces the screen.",
                new TapPartDef("wall", "Wall (sticky, hinge past 30 deg)", "OnTapFacingRule: on the wall's plane; past the hinge angle it turns on its near edge", "light"),
                new TapPartDef("phone", "Phone", "the panel's transform turned to the camera", "light")),
            new TapPart(Entrance, "Entrance", "How the panel arrives, after the line draws (Reduce Motion: a fade).",
                new TapPartDef("grow", "Grow from the line's end", "UiMotion Grow at the joint's pivot", "light"),
                new TapPartDef("inflate", "Inflate", "scale 0.08 to 1 with an overshoot, from its knot", "light"),
                new TapPartDef("pop", "Pop", "UiMotion Pop", "light"),
                new TapPartDef("swing", "Swing", "rotate -14 deg to 0, elastic, from its top", "light"),
                new TapPartDef("slap", "Slap", "scale 1.25 to 1 and rotate -9 deg to 0", "light"),
                new TapPartDef("fly", "Fly from the marker", "translate from the marker, scale 0.3 to 1", "light")),
            new TapPart(Idle, "Idle motion", "A small loop while the panel is open, through the effects (one of the at most 3 loops in view): every point moves at most 4 pt and 3 deg; Calm halves it, Reduce Motion keeps it still; it pauses while a finger is down and 1 s after.",
                new TapPartDef("none", "None", "no loop", "none"),
                new TapPartDef("bob", "Bob", "EffectDirector loop (look idle_bob): a translate of at most 4 pt", "light"),
                new TapPartDef("sway", "Sway", "EffectDirector loop (look idle_sway): a turn about its centre, every point at most 4 pt", "light")),
        };

        private static TapRecipe R(string key, string name, string layers, string body, string picture, string place, string look, string line,
            string route, string marker, string sub, string facing, string entrance, string idle) =>
            new TapRecipe(key, name, new Dictionary<string, string>
            {
                [Layers] = layers, [Body] = body, [Picture] = picture, [Place] = place, [Look] = look, [Line] = line, [Route] = route,
                [Marker] = marker, [Sub] = sub, [Facing] = facing, [Entrance] = entrance, [Idle] = idle,
            });

        // The 9 recipes (TAP_RECIPES), each a full set of parts; the first is the fallback for an unknown recipe key
        public static readonly IReadOnlyList<TapRecipe> Recipes = new[]
        {
            R("plaque", "Plaque", "single", "plaque", "arch", "inbody", "pill", "straight", "around", "dot", "inline", "wall", "grow", "none"),
            R("balloon", "Balloon bunch", "single", "balloon", "round", "strings", "minis", "string", "around", "dot", "floatup", "wall", "inflate", "bob"),
            R("bubble", "Bubble", "single", "bubble", "none", "inbody", "roles", "string", "around", "dot", "inline", "wall", "pop", "none"),
            R("fan", "Fan-out", "fan", "card", "strip", "inbody", "pill", "straight", "around", "dot", "arcfan", "wall", "fly", "none"),
            R("ring", "Panel + ring", "single", "card", "round", "arc", "roles", "straight", "around", "dot", "ringturn", "wall", "pop", "none"),
            R("constellation", "Constellation", "constellation", "card", "strip", "inbody", "chips", "straight", "around", "dot", "inline", "wall", "fly", "none"),
            R("signpost", "Signpost", "single", "signpost", "none", "inbody", "roles", "post", "direct", "dot", "inline", "wall", "swing", "sway"),
            R("note", "Pinned note", "single", "note", "none", "inbody", "roles", "pencil", "around", "dot", "inline", "wall", "slap", "none"),
            R("lectern", "Lectern", "single", "lectern", "strip", "inbody", "pill", "rod", "direct", "dot", "inline", "wall", "grow", "none"),
        };

        // The app's registries
        public static readonly TapComposeRegistry Registry = new TapComposeRegistry(Parts, Recipes);

        // Each Style's default recipe (TAP_STYLE_RECIPE, R3 §0)
        public static readonly IReadOnlyDictionary<string, string> StyleRecipe = new Dictionary<string, string> { ["premium"] = "plaque", ["playful"] = "balloon" };

        // The Recipe row: a design cell per Style x Mode, each style's own recipe (D.app.onTap.recipe)
        public static readonly KnobDef RecipeDef = new KnobDef("recipe", "app.onTap.recipe", "Recipe", Recipes.Select(r => r.Key), StyleRecipe);

        // A part's Compose row: a design cell per Style x Mode, "recipe" or one of its options (D.app.onTap.compose.<part>)
        public static KnobDef ComposeDef(string part)
        {
            var p = Registry.Part(part);
            return new KnobDef(part, "app.onTap.compose." + part, p?.Name ?? part,
                new[] { FromRecipe }.Concat(p?.Options.Select(o => o.Key) ?? Enumerable.Empty<string>()),
                StyleRecipe.Keys.ToDictionary(s => s, s => FromRecipe));
        }

        public static TapRecipe Recipe(string key) => Registry.Recipe(key);
        public static TapPartDef Def(string part, string key) => Registry.Part(part)?.Def(key);

        // The first need of an option that fails on the plan so far and the phone (null: every need met) (tapNeedFail)
        public static TapNeed NeedFail(TapPartDef def, IReadOnlyDictionary<string, string> plan, TapEnv env)
        {
            foreach (var n in def?.Needs ?? new TapNeed[0])
            {
                if (n.Env != null)
                {
                    if (!(env.Get(n.Env) >= n.Min)) return n;
                    continue;
                }
                plan.TryGetValue(n.Part, out var v);
                if (n.Not != null && n.Not.Contains(v) || n.In != null && !n.In.Contains(v)) return n;
            }
            return null;
        }

        // The plan (tapComposeResolve): recipe a key (unknown: the registry's first, as the Lab; the Editor names an unknown cell through
        // ThemeCellRule.Problems), over {part: key} (absent or "recipe" = the recipe's), env the phone now
        public static TapPlan Resolve(string recipe, IReadOnlyDictionary<string, string> over, TapEnv env, TapComposeRegistry registry = null)
        {
            registry = registry ?? Registry;
            var r = registry.Recipe(recipe) ?? registry.Recipes[0];
            over = over ?? new Dictionary<string, string>();
            var plan = new Dictionary<string, string>();
            var warns = new List<TapComposeWarning>();
            foreach (var part in registry.Parts)
            {
                r.Parts.TryGetValue(part.Key, out var own);
                string want = over.TryGetValue(part.Key, out var o) && !string.IsNullOrEmpty(o) && o != FromRecipe ? o : own, k = want;
                if (part.Def(k) == null)
                {
                    warns.Add(new TapComposeWarning(part.Key, want, own, part.Name + ": no option " + want + ": using the recipe's " + (part.Def(own)?.Name ?? own)));
                    k = want = own;
                }
                var seen = new HashSet<string>();
                TapNeed first = null;
                for (int guard = 0; guard <= part.Options.Count; guard++)
                {
                    var d = part.Def(k);
                    var f = NeedFail(d, plan, env);
                    if (f == null) break;
                    first = first ?? f;
                    seen.Add(k);
                    string nx = !string.IsNullOrEmpty(d.Fallback) && !seen.Contains(d.Fallback) ? d.Fallback : part.Options.FirstOrDefault(x => !seen.Contains(x.Key))?.Key;
                    if (nx == null) break;
                    k = nx;
                }
                plan[part.Key] = k;
                if (k != want) warns.Add(new TapComposeWarning(part.Key, want, k, first.Why + ": using " + (part.Def(k)?.Name ?? k)));
            }
            return new TapPlan(r.Key, plan, warns);
        }

        // The recipe for the phone's style and mode (a design cell: the cell, else the style's own)
        public static string RecipeOf(OnTapSettings settings, string style, string mode) =>
            ThemeCellRule.Resolve(RecipeDef, settings?.recipe, null, style, mode).Value;

        // The overrides now (tapOver): each part's cell other than "recipe" (an unknown option is passed on, so the resolver names it);
        // a place's own marker pick ("" = the wall's) wins over the cell
        public static Dictionary<string, string> OverridesOf(OnTapSettings settings, string style, string mode, string placeTapMarker = "")
        {
            var over = new Dictionary<string, string>();
            foreach (var part in Order)
            {
                var cells = settings?.compose?.FirstOrDefault(c => c != null && c.part == part)?.cells;
                if (cells == null) continue;
                var v = ThemeCellRule.Resolve(ComposeDef(part), cells, null, style, mode);
                if (v.Value != FromRecipe && v.Value != "") over[part] = v.Value;
                else if (v.Unknown != "") over[part] = v.Unknown;
            }
            if (!string.IsNullOrEmpty(placeTapMarker)) over[Marker] = placeTapMarker;
            return over;
        }

        // The plan for a place on this phone now (tapPlanFor)
        public static TapPlan PlanFor(OnTapSettings settings, string style, string mode, string placeTapMarker, TapEnv env) =>
            Resolve(RecipeOf(settings, style, mode), OverridesOf(settings, style, mode, placeTapMarker), env);

        // The place's marker while On tap is open (the Lab's world.placeMarker): the plan's Marker part applies only to a place with a model
        // or a region, while its float is open and not docked; else the marker shows as it is
        public static string MarkerOf(TapPlan plan, bool open, bool docked, bool hasModelOrRegion) =>
            open && !docked && hasModelOrRegion && plan != null ? plan[Marker] : "show";

        // How the float arrives for the look's form (on-tap-compose.css): Full and Calm its Entrance, Reduced a fade, Still at once ("")
        public static string EntranceOf(string entrance, EffectForm form) =>
            form == EffectForm.Reduced ? "fade" : form == EffectForm.Still ? "" : entrance ?? "";

        // The entrance waits for the line to draw (--ts-duration-draw), but Fly, which leaves from the marker itself
        public static bool EntranceAfterLine(string entrance) => entrance != "fly";

        // A button's look on the arc: Mini balloons stay, Chips become role discs, the rest their own (tcpArc)
        public static string ArcLook(string look) => look == "chips" ? "roles" : look ?? "";
    }

    // The code declarations the Editor shows as passive rows on 1.3.5 (TAP_DECL, R3 §2-§3): pt on the phone at the default zoom
    public static class OnTapDecl
    {
        public const double HingeDeg = 30;
        public const double HaloPt = 2;
        public const double RingPt = 24;
        public const double RingShowPt = 54;
        public const double RingDotPt = 6;
        public const double JointPt = 9;
        public const double XrayDashPt = 5;
        public const double XrayAlpha = 0.75;
        public const double ElbowPt = 16;
        public const double IdleMaxPt = 4;
        public const double IdleMaxDeg = 3;
        public const double IdleHoldS = 1;

        // Each line's core width (a line not listed: 3)
        public static readonly IReadOnlyDictionary<string, double> LinePt = new Dictionary<string, double>
        {
            ["straight"] = 3, ["string"] = 3, ["spring"] = 2.5, ["rod"] = 4, ["post"] = 11, ["pencil"] = 3,
        };
    }
}
