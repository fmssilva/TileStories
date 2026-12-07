// On tap's composer: 14 parts, recipes, needs, the plan and its warnings
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // On tap's composer (the Lab's src/world/on-tap-compose.js, rounds L2b, L3b-L3e; R3 On tap §0, §6; the developer, 2026-12-01: "the R3
    // defaults, every good option composable", 2026-12-02: "the body never yields"; Editor node 2.7 global.on-tap, its Recipe row and
    // Compose foldout; Places › a place › its marker look). The float a tap opens is built from 14 independent parts, each picked from its
    // own registry; a Recipe sets every part in one pick; each part may be overridden as a design cell of its own ("recipe" = the recipe's).
    //   - Resolve(recipe, over, env): the parts in Order, Body first, each the override, else the recipe's (an unknown key: named, the
    //     recipe's taken). A part the body does not draw keeps the recipe's and is unused; a part none of whose options works is unused. A
    //     value whose needs fail (data from outside a pick: the phone's width, a place's or a level's marker) yields to the recipe's when it
    //     works, else the part's first that works, named "<option> (<why>): using <got>". No fallback chain. Never a throw, never silent.
    //   - OptionWhy(part, key, plan, env): why the Editor greys an option ("" = it can be picked; the width ignored: it yields on its own).
    //   - Cascade(recipe, over, env): only a Body or Recipe pick moves other cells; each override that no longer works goes back to the
    //     recipe's (or the first that works), every move named.
    //   - PlanFor(settings, styleRecipe, style, mode, placeTapMarker, env, placeTap, levelTap): the cells read through ThemeCellRule; a place's recipe
    //     over its level's over the app's; a place's marker pick wins.
    // The drawing is OnTapView's and OnTapLine's; the line's path is WorldLineRule's, the arc OnTapArcRule's, the turn WallPanelTurnRule's,
    // the idle OnTapIdleRule's, the bunch OnTapBunchRule's, the ramp OnTapScrimRule's, the depth OnTapDepthRule's.
    public static class OnTapComposeRule
    {
        // The part keys, in the order they resolve (TAP_PART_ORDER)
        public const string Body = "body", Layers = "layers", Tint = "tint", Picture = "picture", Place = "place", Look = "look", Line = "line",
            Route = "route", Marker = "marker", Sub = "sub", Lift = "lift", Facing = "facing", Entrance = "entrance", Idle = "idle";

        // A compose cell's value for "the recipe's" (an empty or unknown cell shows it too)
        public const string FromRecipe = "recipe";

        public static readonly IReadOnlyList<string> Order = new[] { Body, Layers, Tint, Picture, Place, Look, Line, Route, Marker, Sub, Lift, Facing, Entrance, Idle };

        // What a panel body draws: every part but itself (TAP_ALL_USES)
        public static readonly IReadOnlyList<string> AllUses = Order.Where(k => k != Body).ToArray();

        private static readonly TapNeed Plates = TapNeed.PartIn(Body, "needs a Plaque, Bubble or Card body (flat plates)", "plaque", "bubble", "card");
        private static readonly TapNeed NotBalloon = TapNeed.PartNot(Body, "a balloon holds only its words", "balloon");
        private static readonly TapNeed HasBody = TapNeed.PartNot(Body, "needs a body", "none");

        private static readonly (string key, string name)[] Roles =
            { ("story", "Story (sky)"), ("guide", "Guide (sun)"), ("save", "Save (coral)"), ("media", "Media (mint)"), ("play", "Play (grape)") };

        private static TapPartDef[] TintOptions() =>
            new[] { new TapPartDef("look", "The look's", "the body's own face token (--ts-ontap-face, the balloon's)", "none") }
                .Concat(Roles.Select(r => new TapPartDef(r.key, r.name,
                    "the body's tint the role's token --ts-role-" + r.key + " (its ink --ts-role-" + r.key + "-ink): a USS class on OnTapView / the balloon sprite's tint", "none",
                    TapNeed.PartIn(Body, "only a Balloon, Bubble or Card takes a colour", "balloon", "bubble", "card"),
                    TapNeed.EnvEq("roles", true, "the look draws every role alike (Button colours: Accent)")))).ToArray();

        // The 14 registries (TAP_PARTS): 63 options
        public static readonly IReadOnlyList<TapPart> Parts = new[]
        {
            new TapPart(Body, "Body", "What holds the words and the buttons. The first row: every other part follows it, never the other way round.",
                TapPartDef.Body("plaque", "Plaque (shadow box)", "PanelView solid + a gold hairline; the picture a quad 1.6 cm behind its window", "light", AllUses),
                TapPartDef.Body("bubble", "Bubble", "RoughFrame (Playful) or PanelView's large radius, its tail toward the marker", "light", AllUses),
                TapPartDef.Body("card", "Card", "CardView (layout tag)", "light", AllUses),
                TapPartDef.Body("lectern", "Lectern", "PanelView on a brass rod, leaning 9 deg toward the phone", "light", AllUses),
                TapPartDef.Body("balloon", "Balloon", "a balloon sprite (tinted, its highlight), the words in its widest band", "medium", AllUses),
                TapPartDef.Body("signpost", "Signpost", "a plank sprite (9-slice) with two nails, on its post", "light", AllUses),
                TapPartDef.Body("note", "Pinned note", "a paper sprite and two tape sprites (dark: a chalk slate in a frame)", "light", AllUses),
                TapPartDef.Body("none", "None (buttons only)", "no panel: the buttons alone round the marker", "none", new[] { Place, Look, Marker, Sub }, "the buttons stand alone round the marker"),
                TapPartDef.Body("sheet", "Sheet with tiles", "the docked card at the screen's foot (CardView summary), the buttons as tiles under it (W's Sheet with tiles)", "light", new string[0],
                    "the sheet draws its own card and tiles at the foot"),
                TapPartDef.Body("cardonly", "Card only", "no float: the tap opens the place's card at Half (W's Card only)", "none", new string[0], "the tap opens the card itself")),
            new TapPart(Layers, "Layers", "How many planes the panel is: one; Fan-out, one piece on three planes (the picture, the words, the row of buttons on the same surface in front) that arrive one after another from the marker; or four plates floating at depths (Constellation: only where the screen is 600 pt wide).",
                new TapPartDef("single", "Single", "one World Space UIDocument (OnTapView)", "light"),
                new TapPartDef("fan", "Fan-out", "one piece on three World Space UIDocuments (the picture, the words, the row on the card's foot) at 1, 3.4 and 5.8 cm, arriving from the marker one after another", "medium", Plates),
                new TapPartDef("constellation", "Constellation", "four UIDocuments at depths, laid out for the screen's width", "heavy", Plates,
                    TapNeed.EnvMin("width", 600, "needs a tablet or a turned phone, 600 pt wide"))),
            new TapPart(Tint, "Body colour", "The body's ground: the look's own, or a role's colour (the kit's role tokens: Story sky, Guide sun, Save coral, Media mint, Play grape), its words in the role's ink (4.5:1). Only where the look tells the roles apart (Button colours: Soft by role).",
                TintOptions()),
            new TapPart(Picture, "Picture", "The place's picture: on the body, or as a piece of its own beside it. It always covers its frame (cover, centred on the place).",
                new TapPartDef("arch", "Arch window (recessed)", "TsMaskedImage (_Motif arch) on a quad 1.6 cm behind the panel: it shifts as the phone moves", "light", NotBalloon),
                new TapPartDef("bleed", "Bleed with scrim", "TsMaskedImage under the words (_ScrimStart, _ScrimAlpha, _ScrimTint), its ramp a 1 x 64 texture in the picture's own tone (OnTapScrimRule at import: paper under dark words in the light Mode, deep under light words in the dark)", "light",
                    TapNeed.PartIn(Body, "the picture bleeds only under a panel (Plaque, Bubble, Card, Lectern)", "plaque", "bubble", "card", "lectern")),
                new TapPartDef("round", "Round portrait", "TsMaskedImage, a circle with its outline", "light", NotBalloon),
                new TapPartDef("strip", "Top strip", "TsMaskedImage, a band at the panel's top", "light", NotBalloon),
                new TapPartDef("piece", "Picture piece", "a piece of its own: on a balloon one more balloon (TsMaskedImage circle) tied onto the main string, beside a panel a floating plate (OnTapView piece)", "light"),
                new TapPartDef("none", "None", "no picture: the words alone", "none")),
            new TapPart(Place, "Buttons place", "Where the buttons stand.",
                new TapPartDef("inbody", "In the body (one row)", "the row inside OnTapView", "light", HasBody),
                new TapPartDef("arc", "Arc round the marker", "OnTapArcRule: discs on an arc round the marker, facing the phone", "light"),
                new TapPartDef("beside", "Floating beside the body", "a column UIDocument beside the panel", "light", HasBody),
                new TapPartDef("strings", "On strings (balloons)", "each button a small UIDocument tied by a LineRenderer to the main string (OnTapBunchRule)", "medium", HasBody)),
            new TapPart(Look, "Button look", "How each button is drawn.",
                new TapPartDef("pill", "Pill + glass discs", "ButtonView (the main pill) + IconButtonView discs", "light"),
                new TapPartDef("roles", "Role discs with lips", "IconButtonView in its role's colour, with its lip", "light"),
                new TapPartDef("minis", "Mini balloons", "balloon sprites in the role colours, a label pill under each", "light",
                    TapNeed.PartNot(Place, "mini balloons need room to float (not in the body)", "inbody")),
                new TapPartDef("chips", "Chips", "ChipView rows, 44 pt tall", "light",
                    TapNeed.PartNot(Place, "the arc round the marker draws discs", "arc"), TapNeed.PartNot(Place, "chips are too wide to hang on strings", "strings"))),
            new TapPart(Line, "Line", "What ties the panel to its marker.",
                new TapPartDef("straight", "Straight", "LineRenderer, a three-band texture (halo, core, halo), alignment TransformZ", "light"),
                new TapPartDef("string", "String", "LineRenderer of 24 points: a soft S-curve", "light"),
                new TapPartDef("spring", "Spring", "LineRenderer coil (about 100 points, rebuilt on a change only)", "light"),
                new TapPartDef("rod", "Rod (brass)", "LineRenderer with the brass ramp", "light"),
                new TapPartDef("post", "Post (wood)", "LineRenderer 11 pt wide, the wood ramp", "light"),
                new TapPartDef("pencil", "Pencil", "LineRenderer with a tiled dash texture", "light"),
                new TapPartDef("none", "None", "no line", "none", TapNeed.PartNot(Place, "the buttons on strings tie onto the line", "strings"))),
            new TapPart(Route, "Line route", "How the line passes a model standing on the place.",
                new TapPartDef("around", "Around the model", "OnTapRouteRule: an elbow (16 pt) or an S-curve on the free side", "light",
                    TapNeed.PartNot(Line, "no line to route", "none"), TapNeed.PartNot(Line, "a rod or a post runs straight", "rod", "post")),
                new TapPartDef("direct", "Direct (x-ray)", "the line's ZTest LEqual pass hidden by the model, a ZTest Greater pass of dashes", "light",
                    TapNeed.PartNot(Line, "no line to route", "none"))),
            new TapPart(Marker, "Marker with a model or region", "The place's marker while On tap is open, when the place has a model or a region (the model or region itself is then the tap target). Shown, it takes its selected state.",
                new TapPartDef("show", "Show", "the marker in its selected state", "light"),
                new TapPartDef("dot", "Small dot", "a 14 pt dot inside the line's 24 pt ring", "none"),
                new TapPartDef("hide", "Hide", "only the line's ring while On tap is open", "none", TapNeed.PartNot(Place, "the arc stands round the marker", "arc"))),
            new TapPart(Sub, "Sub-buttons open", "How Media opens its kinds (Then & now, Gallery, 3D, 360).",
                new TapPartDef("inline", "Inline swap", "the body's line and row become a 2 x 2 grid and Back, in place", "light",
                    HasBody, TapNeed.PartNot(Body, "a balloon holds only its words (no grid in it)", "balloon")),
                new TapPartDef("arcfan", "Arc fan", "four small cards fanned out of Media", "light", HasBody),
                new TapPartDef("ringturn", "Ring turn", "the kinds take the arc's slots, the close on the marker", "light",
                    TapNeed.PartIn(Place, "needs the buttons round the marker (Arc)", "arc")),
                new TapPartDef("floatup", "Float up", "four small balloons rise over the body; with the buttons on strings they bloom round the Media balloon on an arc over free wall (OnTapBunchRule)", "light", HasBody)),
            new TapPart(Lift, "Lift", "How far the panel stands off the wall: flat on it; lifted in front (TAP_DECL.lift_cm, capped); or layered, each piece its own plane at its own depth (the picture behind, the words, the buttons in front), so they part as the phone moves (real parallax: the camera's own projection).",
                new TapPartDef("flat", "Flat on the wall", "the panel's plane at z 0", "none"),
                new TapPartDef("lifted", "Lifted in front", "the panel's World Space UIDocument at z = TAP_DECL.lift_cm (capped), a ContactShadow quad at z 0, the line's end at the panel's z", "light"),
                new TapPartDef("layered", "Layered pieces", "each piece its own World Space UIDocument at its depth (TAP_DECL.layer_k of the lift), the AR camera's parallax; the line a world-space LineRenderer to the piece it meets", "medium",
                    TapNeed.AnyOf("needs pieces apart: Fan-out or Constellation, buttons beside or on strings, or a picture piece",
                        TapNeed.PartNot(Layers, null, "single"), TapNeed.PartIn(Place, null, "beside", "strings"), TapNeed.PartIn(Picture, null, "piece")))),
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

        private static TapRecipe R(string key, string name, string focus, string layers, string body, string picture, string place, string look, string line,
            string route, string tint, string marker, string sub, string lift, string facing, string entrance, string idle) =>
            new TapRecipe(key, name, new Dictionary<string, string>
            {
                [Body] = body, [Layers] = layers, [Tint] = tint, [Picture] = picture, [Place] = place, [Look] = look, [Line] = line, [Route] = route,
                [Marker] = marker, [Sub] = sub, [Lift] = lift, [Facing] = facing, [Entrance] = entrance, [Idle] = idle,
            }, focus);

        // The 12 recipes (TAP_RECIPES), each a full set of parts and its focus; the first is the recipe an unknown key takes
        public static readonly IReadOnlyList<TapRecipe> Recipes = new[]
        {
            R("plaque", "Plaque", "spotlight", "single", "plaque", "arch", "inbody", "pill", "straight", "around", "look", "show", "inline", "flat", "wall", "grow", "none"),
            R("balloon", "Balloon bunch", "none", "single", "balloon", "piece", "strings", "minis", "string", "around", "look", "show", "floatup", "flat", "wall", "inflate", "bob"),
            R("bubble", "Bubble", "ring", "single", "bubble", "none", "inbody", "roles", "string", "around", "look", "show", "inline", "flat", "wall", "pop", "none"),
            R("fan", "Fan-out (Floating panels)", "pulse", "fan", "card", "bleed", "inbody", "pill", "string", "around", "look", "show", "inline", "layered", "wall", "fly", "none"),
            R("ring", "Panel + ring (Radial)", "ring", "single", "card", "round", "arc", "roles", "straight", "around", "look", "show", "ringturn", "flat", "wall", "pop", "none"),
            R("constellation", "Constellation", "pulse", "constellation", "card", "strip", "inbody", "chips", "straight", "around", "look", "show", "inline", "flat", "wall", "fly", "none"),
            R("signpost", "Signpost", "none", "single", "signpost", "none", "inbody", "roles", "post", "direct", "look", "show", "inline", "flat", "wall", "swing", "sway"),
            R("note", "Pinned note", "none", "single", "note", "none", "inbody", "roles", "pencil", "around", "look", "show", "inline", "flat", "wall", "slap", "none"),
            R("lectern", "Lectern", "none", "single", "lectern", "strip", "inbody", "pill", "rod", "direct", "look", "show", "inline", "flat", "wall", "grow", "none"),
            R("minimal", "Minimal", "ring", "single", "card", "none", "inbody", "chips", "straight", "around", "look", "show", "inline", "flat", "wall", "pop", "none"),
            R("sheet", "Sheet with tiles", "ring", "single", "sheet", "strip", "inbody", "roles", "none", "direct", "look", "show", "inline", "flat", "phone", "pop", "none"),
            R("cardonly", "Card only", "ring", "single", "cardonly", "none", "inbody", "pill", "none", "direct", "look", "show", "inline", "flat", "phone", "pop", "none"),
        };

        // The app's registries
        public static readonly TapComposeRegistry Registry = new TapComposeRegistry(Parts, Recipes);

        // Each Style's default recipe is data: the theme's style option declares it as its own pick under this key (TAP_STYLE_RECIPE,
        // R3 §0; round L3b: Premium opens Fan-out, Plaque stays a recipe), read like a theme knob's own (ThemeCellRule.KnobsOf)
        public const string StyleRecipeKey = "onTapRecipe";

        // Each Theme's own recipe, read from the style it wears (a style that declares none: "")
        public static IReadOnlyDictionary<string, string> StyleRecipeOf(ThemeTable table) =>
            table == null ? new Dictionary<string, string>()
            : table.Themes.ToDictionary(t => t, t => table.StyleOfTheme(t)?.Own.TryGetValue(StyleRecipeKey, out var v) == true ? v : "");

        // The Recipe row: a design cell per Style x Mode, each style's own recipe (D.app.onTap.recipe)
        public static KnobDef RecipeDef(IReadOnlyDictionary<string, string> styleRecipe) =>
            new KnobDef("recipe", "app.onTap.recipe", "Recipe", Recipes.Select(r => r.Key), styleRecipe);

        // A part's Compose row: a design cell per Style x Mode, "recipe" or one of its options (D.app.onTap.compose.<part>)
        public static KnobDef ComposeDef(string part, IReadOnlyDictionary<string, string> styleRecipe)
        {
            var p = Registry.Part(part);
            return new KnobDef(part, "app.onTap.compose." + part, p?.Name ?? part,
                new[] { FromRecipe }.Concat(p?.Options.Select(o => o.Key) ?? Enumerable.Empty<string>()),
                styleRecipe.Keys.ToDictionary(s => s, s => FromRecipe));
        }

        public static TapRecipe Recipe(string key) => Registry.Recipe(key);
        public static TapPartDef Def(string part, string key) => Registry.Part(part)?.Def(key);

        // One need met on the plan so far and the phone (tapNeedOk)
        public static bool NeedOk(TapNeed n, IReadOnlyDictionary<string, string> plan, TapEnv env)
        {
            if (n.Any != null)
            {
                foreach (var m in n.Any)
                    if (NeedOk(m, plan, env)) return true;
                return false;
            }
            if (n.Env != null)
            {
                if (n.Eq != null)
                {
                    var b = env.Flag(n.Env);
                    return b == null || b.Value == n.Eq.Value;
                }
                return env.Get(n.Env) >= n.Min;
            }
            plan.TryGetValue(n.Part, out var v);
            return !(n.Not != null && n.Not.Contains(v) || n.In != null && !n.In.Contains(v));
        }

        // The first need of an option that fails (null: every need met) (tapNeedFail); noEnv: the needs that yield on their own (the width)
        // are ignored, as when the Editor greys a pick
        public static TapNeed NeedFail(TapPartDef def, IReadOnlyDictionary<string, string> plan, TapEnv env, bool noEnv = false)
        {
            if (def == null) return null;
            foreach (var n in def.Needs)
            {
                if (noEnv && n.Yields) continue;
                if (!NeedOk(n, plan, env)) return n;
            }
            return null;
        }

        // Does the plan's body draw this part (tapUses): Body always; an unknown body or one with no list draws every part
        public static bool Uses(IReadOnlyDictionary<string, string> plan, string part, TapComposeRegistry registry = null)
        {
            if (part == Body) return true;
            plan.TryGetValue(Body, out var bk);
            var b = (registry ?? Registry).Part(Body)?.Def(bk);
            return b == null || b.Uses == null || b.Uses.Contains(part);
        }

        private static TapPartDef FirstWorking(TapPart part, IReadOnlyDictionary<string, string> plan, TapEnv env, bool noEnv)
        {
            foreach (var d in part.Options)
                if (NeedFail(d, plan, env, noEnv) == null) return d;
            return null;
        }

        // The plan (tapComposeResolve): recipe a key (unknown: the registry's first, as the Lab; the Editor names an unknown cell through
        // ThemeCellRule.Problems), over {part: key} (absent or "recipe" = the recipe's), env the phone now
        public static TapPlan Resolve(string recipe, IReadOnlyDictionary<string, string> over, TapEnv env, TapComposeRegistry registry = null)
        {
            registry = registry ?? Registry;
            var r = registry.Recipe(recipe) ?? registry.Recipes[0];
            var plan = new Dictionary<string, string>();
            var warns = new List<TapComposeWarning>();
            var unused = new List<string>();
            foreach (var part in registry.Parts)
            {
                r.Parts.TryGetValue(part.Key, out var own);
                string o = null;
                string want = over != null && over.TryGetValue(part.Key, out o) && !string.IsNullOrEmpty(o) && o != FromRecipe ? o : own;
                if (part.Def(want) == null)
                {
                    warns.Add(new TapComposeWarning(part.Key, want, own, part.Name + ": no option " + want + ": using the recipe's " + (part.Def(own)?.Name ?? own)));
                    want = own;
                }
                if (!Uses(plan, part.Key, registry))
                {
                    plan[part.Key] = own;
                    unused.Add(part.Key);
                    continue;
                }
                var f = NeedFail(part.Def(want), plan, env);
                if (f == null)
                {
                    plan[part.Key] = want;
                    continue;
                }
                var first = FirstWorking(part, plan, env, false);
                if (first == null)
                {
                    plan[part.Key] = want;
                    unused.Add(part.Key);
                    continue;
                }
                string got = NeedFail(part.Def(own), plan, env) == null ? own : first.Key;
                plan[part.Key] = got;
                warns.Add(new TapComposeWarning(part.Key, want, got, part.Def(want).Name + " (" + f.Why + "): using " + part.Def(got).Name));
            }
            return new TapPlan(r.Key, plan, warns, unused);
        }

        // Why an option cannot be picked on a plan (tapOptionWhy): its first failed need's words, the needs that yield ignored; "" when it can
        public static string OptionWhy(string part, string key, IReadOnlyDictionary<string, string> plan, TapEnv env, TapComposeRegistry registry = null) =>
            NeedFail((registry ?? Registry).Part(part)?.Def(key), plan, env, true)?.Why ?? "";

        // A Body or Recipe pick (tapCascade; the only picks that may move other cells): each override that no longer works goes back to the
        // recipe's (or to the part's first option that works when the recipe's does not); an unknown override is dropped. The needs that
        // yield are ignored (they yield at run time)
        public static TapCascade Cascade(string recipe, IReadOnlyDictionary<string, string> over, TapEnv env, TapComposeRegistry registry = null)
        {
            registry = registry ?? Registry;
            var r = registry.Recipe(recipe) ?? registry.Recipes[0];
            var plan = new Dictionary<string, string>();
            var kept = new Dictionary<string, string>();
            var changes = new List<TapCascadeChange>();
            foreach (var part in registry.Parts)
            {
                r.Parts.TryGetValue(part.Key, out var rk);
                string o = null;
                string own = over != null && over.TryGetValue(part.Key, out o) && !string.IsNullOrEmpty(o) && o != FromRecipe && part.Def(o) != null ? o : null;
                string want = own ?? rk;
                if (own != null) kept[part.Key] = own;
                if (!Uses(plan, part.Key, registry) || NeedFail(part.Def(want), plan, env, true) == null)
                {
                    plan[part.Key] = want;
                    continue;
                }
                var first = FirstWorking(part, plan, env, true);
                if (first == null)
                {
                    plan[part.Key] = want;
                    continue;
                }
                bool recipeOk = NeedFail(part.Def(rk), plan, env, true) == null;
                string to = recipeOk ? rk : first.Key;
                plan[part.Key] = to;
                if (recipeOk) kept.Remove(part.Key);
                else kept[part.Key] = to;
                changes.Add(new TapCascadeChange(part.Key, want, to));
            }
            return new TapCascade(kept, changes);
        }

        // The recipe for a place on the phone's style and mode (tapRecipeOf): the place's own pick, else its level's, else the app's design
        // cell (the cell, else the style's own: styleRecipe, StyleRecipeOf); an unknown place or level pick is passed over
        public static string RecipeOf(OnTapSettings settings, IReadOnlyDictionary<string, string> styleRecipe, string style, string mode,
            string placeTap = "", string levelTap = "") =>
            Recipe(placeTap) != null ? placeTap
            : Recipe(levelTap) != null ? levelTap
            : ThemeCellRule.Resolve(RecipeDef(styleRecipe), settings?.recipe, null, style, mode).Value;

        // The overrides now (tapOver): each part's cell other than "recipe" (an unknown option is passed on, so the resolver names it);
        // a place's own marker pick ("" = the wall's) wins over the cell
        public static Dictionary<string, string> OverridesOf(OnTapSettings settings, IReadOnlyDictionary<string, string> styleRecipe, string style,
            string mode, string placeTapMarker = "")
        {
            var over = new Dictionary<string, string>();
            foreach (var part in Order)
            {
                var cells = settings?.compose?.FirstOrDefault(c => c != null && c.part == part)?.cells;
                if (cells == null) continue;
                var v = ThemeCellRule.Resolve(ComposeDef(part, styleRecipe), cells, null, style, mode);
                if (v.Value != FromRecipe && v.Value != "") over[part] = v.Value;
                else if (v.Unknown != "") over[part] = v.Unknown;
            }
            if (!string.IsNullOrEmpty(placeTapMarker)) over[Marker] = placeTapMarker;
            return over;
        }

        // The plan for a place on this phone now (tapPlanFor)
        public static TapPlan PlanFor(OnTapSettings settings, IReadOnlyDictionary<string, string> styleRecipe, string style, string mode,
            string placeTapMarker, TapEnv env, string placeTap = "", string levelTap = "") =>
            Resolve(RecipeOf(settings, styleRecipe, style, mode, placeTap, levelTap), OverridesOf(settings, styleRecipe, style, mode, placeTapMarker), env);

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

    // The code declarations the Editor shows as passive rows on 2.7 (TAP_DECL, R3 §2-§3, rounds L3b-L3e): pt on the phone at the default zoom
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

        // The Lift part: lifted this far (cm on the real wall), capped
        public const double LiftCm = 10;
        public const double LiftMaxCm = 12;

        // A band shorter than this (pt) is a landscape band: Fan-out lays its picture left of its words, the bunch stands beside its marker
        public const double LandPt = 330;

        // Each line's core width (a line not listed: 3)
        public static readonly IReadOnlyDictionary<string, double> LinePt = new Dictionary<string, double>
        {
            ["straight"] = 3, ["string"] = 3, ["spring"] = 2.5, ["rod"] = 4, ["post"] = 11, ["pencil"] = 3,
        };

        public static readonly TapLayerK LayerK = new TapLayerK();
        public static readonly TapScrimDecl Scrim = new TapScrimDecl();
        public static readonly TapRampDecl Ramp = new TapRampDecl();
        public static readonly TapBunchDecl Bunch = new TapBunchDecl();

        // A band of this height (pt) is landscape (ui.tap.land)
        public static bool Landscape(double bandHeightPt) => bandHeightPt < LandPt;
    }
}
