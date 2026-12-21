// On tap's composer: 12 parts, recipes, needs, the plan and its warnings
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class OnTapComposeRule
    {
        public const string Body = "body", Layers = "layers", Tint = "tint", Picture = "picture", Place = "place", Look = "look", Line = "line",
            Marker = "marker", Sub = "sub", Lift = "lift", Entrance = "entrance", Idle = "idle";
        public const string Facing = "facing";

        public const string FromRecipe = "recipe";

        public static readonly IReadOnlyList<string> Order = new[] { Body, Layers, Tint, Picture, Place, Look, Line, Marker, Sub, Lift, Entrance, Idle };

        public static readonly IReadOnlyList<string> AllUses = Order.Where(k => k != Body).ToArray();

        private static readonly TapNeed Plates = TapNeed.PartIn(Body, "needs a Plaque, Bubble or Card body (flat plates)", "plaque", "bubble", "card");
        private static readonly TapNeed NotBalloon = TapNeed.PartNot(Body, "a balloon holds only its words", "balloon");
        private static readonly TapNeed HasBody = TapNeed.PartNot(Body, "needs a body", "none");

        private static readonly (string key, string name)[] Roles =
            { ("story", "Story (sky)"), ("guide", "Guide (sun)"), ("save", "Save (coral)"), ("media", "Media (mint)"), ("play", "Play (grape)") };

        private static TapPartDef[] TintOptions() =>
            new[] { new TapPartDef("look", "The look's", "the body's own face token (--ts-ontap-face, the balloon's)", "none") }
                .Concat(Roles.Select(r => new TapPartDef(r.key, r.name,
                    "the body's tint the role's token --ts-el-role-" + r.key + " (its ink --ts-el-role-" + r.key + "-ink): a USS class on OnTapView / the balloon sprite's tint", "none",
                    TapNeed.PartIn(Body, "only a Balloon, Bubble or Card takes a colour", "balloon", "bubble", "card"),
                    TapNeed.EnvEq("roles", true, "the look draws every role alike (Button colours: Accent)")))).ToArray();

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
            new TapPart(Marker, "Marker with a model or region", "The place's marker while On tap is open, when the place has a model or a region (the model or region itself is then the tap target). Shown, it takes its selected state.",
                new TapPartDef("show", "Show", "the marker in its selected state", "light"),
                new TapPartDef("dot", "Small dot", "a 14 pt dot inside the line's 24 pt ring", "none"),
                new TapPartDef("hide", "Hide", "only the line's ring while On tap is open", "none", TapNeed.PartNot(Place, "the arc stands round the marker", "arc"))),
            new TapPart(Sub, "Sub-buttons open", "How Media opens its kinds (Then & now, Gallery, 3D, 360): the App tab's Sub-row (V2b2 B), or round the marker with the Arc.",
                new TapPartDef("radial", "Radial (App tab Sub-row)", "SubRowView, layout Radial: the open button's kinds on an arc beside it", "light"),
                new TapPartDef("subrow", "Sub-row (App tab)", "SubRowView (App › 1.2.4): the row's open button raised with its short line, the second row under the row on its long line", "light"),
                new TapPartDef("ringturn", "Ring turn", "the kinds take the arc's slots, the close on the marker", "light",
                    TapNeed.PartIn(Place, "needs the buttons round the marker (Arc)", "arc"))),
            new TapPart(Lift, "Lift", "How far the panel stands off the wall: flat on it; lifted in front (TAP_DECL.lift_cm, capped); or layered, each piece its own plane at its own depth (the picture behind, the words, the buttons in front), so they part as the phone moves (real parallax: the camera's own projection).",
                new TapPartDef("flat", "Flat on the wall", "the panel's plane at z 0", "none"),
                new TapPartDef("lifted", "Lifted in front", "the panel's World Space UIDocument at z = TAP_DECL.lift_cm (capped), a ContactShadow quad at z 0, the line's end at the panel's z", "light"),
                new TapPartDef("layered", "Layered pieces", "each piece its own World Space UIDocument at its depth (TAP_DECL.layer_k of the lift), the AR camera's parallax; the line a world-space LineRenderer to the piece it meets", "medium",
                    TapNeed.AnyOf("needs pieces apart: Fan-out or Constellation, buttons beside or on strings, or a picture piece",
                        TapNeed.PartNot(Layers, null, "single"), TapNeed.PartIn(Place, null, "beside", "strings"), TapNeed.PartIn(Picture, null, "piece")))),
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
            string tint, string marker, string sub, string lift, string entrance, string idle) =>
            new TapRecipe(key, name, new Dictionary<string, string>
            {
                [Body] = body, [Layers] = layers, [Tint] = tint, [Picture] = picture, [Place] = place, [Look] = look, [Line] = line,
                [Marker] = marker, [Sub] = sub, [Lift] = lift, [Entrance] = entrance, [Idle] = idle,
            }, focus);

        public static readonly IReadOnlyList<TapRecipe> Recipes = new[]
        {
            R("plaque", "Plaque", "spotlight", "single", "plaque", "arch", "inbody", "pill", "straight", "look", "show", "subrow", "flat", "grow", "none"),
            R("balloon", "Balloon bunch", "none", "single", "balloon", "piece", "strings", "minis", "string", "look", "show", "subrow", "flat", "inflate", "bob"),
            R("bubble", "Bubble", "ring", "single", "bubble", "none", "inbody", "roles", "string", "look", "show", "subrow", "flat", "pop", "none"),
            R("fan", "Fan-out (Floating panels)", "pulse", "fan", "card", "bleed", "inbody", "pill", "string", "look", "show", "subrow", "layered", "fly", "none"),
            R("ring", "Panel + ring (Radial)", "ring", "single", "card", "round", "arc", "roles", "straight", "look", "show", "ringturn", "flat", "pop", "none"),
            R("constellation", "Constellation", "pulse", "constellation", "card", "strip", "inbody", "chips", "straight", "look", "show", "subrow", "flat", "fly", "none"),
            R("signpost", "Signpost", "none", "single", "signpost", "none", "inbody", "roles", "post", "look", "show", "subrow", "flat", "swing", "sway"),
            R("note", "Pinned note", "none", "single", "note", "none", "inbody", "roles", "pencil", "look", "show", "subrow", "flat", "slap", "none"),
            R("lectern", "Lectern", "none", "single", "lectern", "strip", "inbody", "pill", "rod", "look", "show", "subrow", "flat", "grow", "none"),
            R("minimal", "Minimal", "ring", "single", "card", "none", "inbody", "chips", "straight", "look", "show", "subrow", "flat", "pop", "none"),
            R("sheet", "Sheet with tiles", "ring", "single", "sheet", "strip", "inbody", "roles", "none", "look", "show", "subrow", "flat", "pop", "none"),
            R("cardonly", "Card only", "ring", "single", "cardonly", "none", "inbody", "pill", "none", "look", "show", "subrow", "flat", "pop", "none"),
        };

        public static readonly TapComposeRegistry Registry = new TapComposeRegistry(Parts, Recipes);

        public const string StyleRecipeKey = "onTapRecipe";

        public static IReadOnlyDictionary<string, string> StyleRecipeOf(ThemeTable table) =>
            table == null ? new Dictionary<string, string>()
            : table.Themes.ToDictionary(t => t, t => table.StyleOfTheme(t)?.Own.TryGetValue(StyleRecipeKey, out var v) == true ? v : "");

        public static KnobDef RecipeDef(IReadOnlyDictionary<string, string> styleRecipe) =>
            new KnobDef("recipe", "app.onTap.recipe", "Recipe", Recipes.Select(r => r.Key), styleRecipe);

        public static KnobDef ComposeDef(string part, IReadOnlyDictionary<string, string> styleRecipe)
        {
            var p = Registry.Part(part);
            return new KnobDef(part, "app.onTap.compose." + part, p?.Name ?? part,
                new[] { FromRecipe }.Concat(p?.Options.Select(o => o.Key) ?? Enumerable.Empty<string>()),
                styleRecipe.Keys.ToDictionary(s => s, s => FromRecipe));
        }

        public static TapRecipe Recipe(string key) => Registry.Recipe(key);
        public static TapPartDef Def(string part, string key) => Registry.Part(part)?.Def(key);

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

        public static TapPlan Resolve(string recipe, IReadOnlyDictionary<string, string> over, TapEnv env, TapComposeRegistry registry = null,
            WorldClassEntry turnClass = null)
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
            plan[Facing] = FacingOf(turnClass ?? WorldClasses.Of(WorldClasses.Panel));
            return new TapPlan(r.Key, plan, warns, unused);
        }

        public static string FacingOf(WorldClassEntry cls) =>
            cls != null && (cls.TurnMode == WorldTurnMode.Face || (cls.TurnCap ?? 0) >= 90) ? "phone" : "wall";

        public static string OptionWhy(string part, string key, IReadOnlyDictionary<string, string> plan, TapEnv env, TapComposeRegistry registry = null) =>
            NeedFail((registry ?? Registry).Part(part)?.Def(key), plan, env, true)?.Why ?? "";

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

        public static string RecipeOf(OnTapSettings settings, IReadOnlyDictionary<string, string> styleRecipe, string style, string mode,
            string placeTap = "", string levelTap = "") =>
            Recipe(placeTap) != null ? placeTap
            : Recipe(levelTap) != null ? levelTap
            : ThemeCellRule.Resolve(RecipeDef(styleRecipe), settings?.recipe, null, style, mode).Value;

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

        public static TapPlan PlanFor(OnTapSettings settings, IReadOnlyDictionary<string, string> styleRecipe, string style, string mode,
            string placeTapMarker, TapEnv env, string placeTap = "", string levelTap = "") =>
            Resolve(RecipeOf(settings, styleRecipe, style, mode, placeTap, levelTap), OverridesOf(settings, styleRecipe, style, mode, placeTapMarker), env);

        public static string MarkerOf(TapPlan plan, bool open, bool docked, bool hasModelOrRegion) =>
            open && !docked && hasModelOrRegion && plan != null ? plan[Marker] : "show";

        public static string EntranceOf(string entrance, EffectForm form) =>
            form == EffectForm.Reduced ? "fade" : form == EffectForm.Still ? "" : entrance ?? "";

        public static bool EntranceAfterLine(string entrance) => entrance != "fly";

        public static string ArcLook(string look) => look == "chips" ? "roles" : look ?? "";
    }

    public static class OnTapDecl
    {
        public const double HaloPt = 2;
        public const double WavePt = 36;
        public const double WaveShare = 0.15;
        public const double RingPt = 24;
        public const double IdleMaxPt = 4;
        public const double IdleMaxDeg = 3;
        public const double IdleHoldS = 1;

        public const double BalloonBand = 0.79;

        public const double LiftCm = 10;
        public const double LiftMaxCm = 12;

        public const double LandPt = 330;

        public static readonly IReadOnlyDictionary<string, double> LinePt = new Dictionary<string, double>
        {
            ["straight"] = 3, ["string"] = 3, ["spring"] = 2.5, ["rod"] = 4, ["post"] = 11, ["pencil"] = 3,
        };

        public static readonly TapLayerK LayerK = new TapLayerK();
        public static readonly TapScrimDecl Scrim = new TapScrimDecl();
        public static readonly TapRampDecl Ramp = new TapRampDecl();
        public static readonly TapBunchDecl Bunch = new TapBunchDecl();
        public static readonly TapRowDecl Row = new TapRowDecl();

        public static bool Landscape(double bandHeightPt) => bandHeightPt < LandPt;
    }
}
