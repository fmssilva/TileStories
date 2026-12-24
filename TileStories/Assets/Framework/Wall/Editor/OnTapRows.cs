// Marker Config > 2.7 On tap rows, edited in place on app/on-tap.json
// Recipe (a design cell, empty = the style's own), Compose (Body first, one row per part; an option the parts above rule out shows why and is refused; only a Recipe or Body pick moves other cells, OnTapComposeRule.Cascade, one Undo step), the declarations line (OnTapDecl, the lift: the panel's number, WorldClassResolver.PanelCmOf), Buttons and From the search (the kit's items, a label per language).
// A row drawn inside another has its own [EditorRow] that draws nothing; row ids are literals (render_index.py reads them); every edit is made while drawing, one Undo step, pushed live (LivePlayModeOnTapApplier); OT-126: no Arc round the marker nor its Ring turn offered.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class OnTapRows
    {
        public const string Prefix = "global.on-tap.";
        public const string RecipeRow = Prefix + "recipe", CategoriesRow = Prefix + "its-categories", ComposeRow = Prefix + "compose",
            WidthsRow = Prefix + "hinge-and-line-widths", ButtonsRow = Prefix + "buttons", SavedRow = Prefix + "saved-label", MediaRow = Prefix + "media",
            FoundRow = Prefix + "found", CloseRow = Prefix + "close-label", SoonRow = Prefix + "coming-soon-on-the-wall";
        public static string PartRow(string part) => ComposeRow + "." + part;

        public const string WordsOwner = "Marker Config > On tap";
        private static readonly TapEnv EditorEnv = new TapEnv(390, true);

        internal static readonly HashSet<string> PilotLater = new() { OnTapComposeRule.Place + ".arc", OnTapComposeRule.Sub + ".ringturn" };
        internal const string LaterRecipe = "ring";
        internal static IReadOnlyList<TapPartDef> Offered(TapPart part) => part.Options.Where(o => !PilotLater.Contains(part.Key + "." + o.Key)).ToList();
        internal static IReadOnlyList<TapRecipe> OfferedRecipes => OnTapComposeRule.Recipes.Where(r => r.Key != LaterRecipe).ToList();

        internal static Func<string, string> WordPickForTest;
        internal static string CascadeNote;

        private static bool _composeOpen;
        private static Action _pending;
        private static ActionRegistry _registry;
        private static IReadOnlyDictionary<string, string> _styleRecipe;

        private static ActionRegistry Registry => _registry ??= TileStories.AppShell.AppActions.Build();
        private static IReadOnlyDictionary<string, string> StyleRecipe =>
            _styleRecipe ??= OnTapComposeRule.StyleRecipeOf(ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey)));

        private static OnTapSettings Settings(EditorPartContext ctx) => ctx.Record(WallRegistrations.OnTap);
        private static ScopeField RecipeField => new ScopeField("app.onTap.recipe", ScopeKind.Design, ScopeField.OwnByStyle(StyleRecipe));
        private static ScopeField PartField(string part) => new ScopeField("app.onTap.compose." + part, ScopeKind.Design);
        private static string Style(ScopeOptions at) => at.Get(ScopeDimension.Theme);
        private static string Mode(ScopeOptions at) => at.Get(ScopeDimension.Mode);

        [EditorRow("global.on-tap.recipe")]
        private static void DrawRecipe(EditorPartContext ctx, EditorIndex.Row row)
        {
            ApplyPending();
            var s = Settings(ctx);
            var at = ctx.Scope;
            var field = RecipeField;
            string own = field.Own(at);
            string cell = ProfileValues.Cell(s.recipe, field, at);
            string shown = OnTapComposeRule.Recipe(cell) != null ? cell : "";
            var keys = new[] { "" }.Concat(OfferedRecipes.Select(r => r.Key)).ToArray();
            var labels = new[] { (OnTapComposeRule.Recipe(own)?.Name ?? own) + EditorRowDrawers.StyleOwnMark }.Concat(OfferedRecipes.Select(r => r.Name)).ToArray();
            var options = OfferedRecipes.Select(r => new EditorIndex.Option(r.Key, r.Name)).ToList();
            string varies = EditorRowDrawers.VariesLine(s.recipe, field, ctx.Dimensions, options);
            string picked = POIEditorToolWindow.DrawPopupField(row.Name + (varies != null ? EditorRowDrawers.VariesMark : ""), shown, keys, labels, row.Help, helpTitle: row.Name);
            if (picked != shown)
                Later(ctx, () =>
                {
                    var t = Settings(ctx);
                    t.recipe = ProfileValues.Set(t.recipe, field, ctx.Dimensions, at, picked, picked != "" && ScopeBarPrefs.FillsEveryone);
                    Cascade(ctx, t, at, "Recipe " + OnTapComposeRule.Recipe(OnTapComposeRule.RecipeOf(t, StyleRecipe, Style(at), Mode(at)))?.Name);
                });
            if (!string.IsNullOrEmpty(CascadeNote)) EditorGUILayout.HelpBox(CascadeNote, MessageType.Info);
        }

        private static void Later(EditorPartContext ctx, Action edit)
        {
            _pending = () => ctx.Edit(edit);
            ctx.Repaint();
        }

        private static void ApplyPending()
        {
            if (_pending == null || Event.current == null || Event.current.type != EventType.Layout) return;
            var edit = _pending;
            _pending = null;
            edit();
        }

        private static void Cascade(EditorPartContext ctx, OnTapSettings s, ScopeOptions at, string what)
        {
            var over = OnTapComposeRule.OverridesOf(s, StyleRecipe, Style(at), Mode(at));
            var res = OnTapComposeRule.Cascade(OnTapComposeRule.RecipeOf(s, StyleRecipe, Style(at), Mode(at)), over, EditorEnv);
            foreach (var c in res.Changes)
                if (over.ContainsKey(c.Part)) WritePart(ctx, s, at, c.Part, res.Over.TryGetValue(c.Part, out var v) ? v : OnTapComposeRule.FromRecipe, false);
            var named = res.Changes.Where(c => over.ContainsKey(c.Part)).ToList();
            CascadeNote = named.Count == 0 ? null : what + ": " + string.Join(", ", named.Select(c =>
                OnTapComposeRule.Registry.Part(c.Part)?.Name + " became " + OnTapComposeRule.Def(c.Part, c.To)?.Name + " (was " + OnTapComposeRule.Def(c.Part, c.From)?.Name + ")"));
        }

        private static void WritePart(EditorPartContext ctx, OnTapSettings s, ScopeOptions at, string part, string value, bool fill)
        {
            s.compose ??= new List<TapComposeCells>();
            var holder = s.compose.FirstOrDefault(c => c != null && c.part == part);
            if (holder == null) s.compose.Add(holder = new TapComposeCells { part = part });
            holder.cells = ProfileValues.Set(holder.cells, PartField(part), ctx.Dimensions, at, value, fill);
        }

        [EditorRow("global.on-tap.its-categories")]
        private static void DrawCategories(EditorPartContext ctx, EditorIndex.Row row) => EditorRowDrawers.Reference(ctx, row);

        [EditorRow("global.on-tap.compose")]
        private static void DrawCompose(EditorPartContext ctx, EditorIndex.Row row)
        {
            var s = Settings(ctx);
            var at = ctx.Scope;
            string recipe = OnTapComposeRule.RecipeOf(s, StyleRecipe, Style(at), Mode(at));
            int n = OnTapComposeRule.OverridesOf(s, StyleRecipe, Style(at), Mode(at)).Count;
            _composeOpen = ctx.Foldout("compose", "Compose  ·  " + OnTapComposeRule.Recipe(recipe)?.Name
                + (n > 0 ? ": " + n + " part" + (n > 1 ? "s" : "") + " overridden" : ": every part from the recipe"));
            foreach (var w in OnTapComposeRule.Resolve(recipe, OnTapComposeRule.OverridesOf(s, StyleRecipe, Style(at), Mode(at)), EditorEnv).Warnings)
                EditorGUILayout.HelpBox(w.Text, MessageType.Warning);
        }

        [EditorRow("global.on-tap.compose.body")] private static void Body(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Body);
        [EditorRow("global.on-tap.compose.layers")] private static void Layers(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Layers);
        [EditorRow("global.on-tap.compose.tint")] private static void Tint(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Tint);
        [EditorRow("global.on-tap.compose.picture")] private static void Picture(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Picture);
        [EditorRow("global.on-tap.compose.place")] private static void Place(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Place);
        [EditorRow("global.on-tap.compose.look")] private static void Look(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Look);
        [EditorRow("global.on-tap.compose.line")] private static void Line(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Line);
        [EditorRow("global.on-tap.compose.marker")] private static void Marker(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Marker);
        [EditorRow("global.on-tap.compose.sub")] private static void Sub(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Sub);
        [EditorRow("global.on-tap.compose.lift")] private static void Lift(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Lift);
        [EditorRow("global.on-tap.compose.entrance")] private static void Entrance(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Entrance);
        [EditorRow("global.on-tap.compose.idle")] private static void Idle(EditorPartContext c, EditorIndex.Row r) => Part(c, r, OnTapComposeRule.Idle);

        [EditorRow("global.on-tap.compose.route")]
        private static void Route(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!_composeOpen) return;
            using (new EditorGUI.IndentLevelScope())
                POIEditorToolWindow.DrawReadOnlyField("Line route", "Around the model (each Line's own route; not a part to pick)", row.Help);
        }

        private static void Part(EditorPartContext ctx, EditorIndex.Row row, string part)
        {
            if (!_composeOpen) return;
            var p = OnTapComposeRule.Registry.Part(part);
            if (p == null) return;
            var s = Settings(ctx);
            var at = ctx.Scope;
            string recipeKey = OnTapComposeRule.RecipeOf(s, StyleRecipe, Style(at), Mode(at));
            var recipe = OnTapComposeRule.Recipe(recipeKey);
            var over = OnTapComposeRule.OverridesOf(s, StyleRecipe, Style(at), Mode(at));
            var plan = OnTapComposeRule.Resolve(recipeKey, over, EditorEnv);
            var cells = s.compose?.FirstOrDefault(c => c != null && c.part == part)?.cells;
            string cell = ProfileValues.Cell(cells, PartField(part), at);
            bool own = cell != "" && cell != OnTapComposeRule.FromRecipe;
            var offered = Offered(p);
            string help = p.Help + " Each option's Unity path: " + string.Join("; ", offered.Select(o => o.Name + ": " + o.UnityPath)) + ".";
            using (new EditorGUI.IndentLevelScope())
            {
                bool isBody = part == OnTapComposeRule.Body;
                if (!isBody && plan.IsUnused(part) && !own)
                {
                    var body = OnTapComposeRule.Def(OnTapComposeRule.Body, plan[OnTapComposeRule.Body]);
                    POIEditorToolWindow.DrawReadOnlyField(p.Name, "Not used (" + (body != null && body.Unused != "" ? body.Name + ": " + body.Unused : "no option works with the parts above") + ")", help);
                    return;
                }
                string Why(string key) => isBody ? "" : OnTapComposeRule.OptionWhy(part, key, plan.Parts, EditorEnv);
                var live = offered.Where(o => Why(o.Key) == "").ToList();
                if (!isBody && live.Count == 1 && !own)
                {
                    POIEditorToolWindow.DrawReadOnlyField(p.Name, live[0].Name + " (the only one here)", help);
                    return;
                }
                string rk = null;
                if (recipe != null) recipe.Parts.TryGetValue(part, out rk);
                string rWhy = rk != null ? Why(rk) : "";
                var keys = new[] { OnTapComposeRule.FromRecipe }.Concat(offered.Select(o => o.Key)).ToArray();
                var labels = new[] { "From the recipe: " + (OnTapComposeRule.Def(part, rk)?.Name ?? "-") + (rWhy != "" ? "  ·  " + rWhy : "") }
                    .Concat(offered.Select(o => o.Name + (Why(o.Key) != "" ? "  ·  " + Why(o.Key) : ""))).ToArray();
                string shown = own && p.Def(cell) != null ? cell : OnTapComposeRule.FromRecipe;
                string picked = POIEditorToolWindow.DrawPopupField(p.Name + (own ? "  ●" : ""), shown, keys, labels, help, helpTitle: p.Name);
                if (picked != shown && (picked == OnTapComposeRule.FromRecipe || Why(picked) == ""))
                    Later(ctx, () =>
                    {
                        var t = Settings(ctx);
                        WritePart(ctx, t, at, part, picked, picked != OnTapComposeRule.FromRecipe && ScopeBarPrefs.FillsEveryone);
                        if (isBody) Cascade(ctx, t, at, "Body " + (OnTapComposeRule.Def(part, picked)?.Name ?? "from the recipe"));
                    });
                if (own && (BackButton() || WordPick(p.Name + " back") != null))
                    Later(ctx, () =>
                    {
                        var t = Settings(ctx);
                        WritePart(ctx, t, at, part, OnTapComposeRule.FromRecipe, false);
                        if (isBody) Cascade(ctx, t, at, "Body from the recipe");
                    });
                if (isBody)
                {
                    WordRow(ctx, "Coming soon badge", "tap_soon", "On a place whose story is not written yet: the badge on the body, in every language of the wall.");
                    WordRow(ctx, "Coming soon line", "tap_soon_line", "The line under a Coming soon place's name, in every language of the wall.");
                }
            }
        }

        private static bool BackButton()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(EditorGUIUtility.labelWidth);
            bool back = GUILayout.Button(new GUIContent("Back to the recipe", "Empties this cell: the part follows the recipe again"), EditorStyles.miniButton, GUILayout.ExpandWidth(false));
            EditorGUILayout.EndHorizontal();
            return back;
        }

        [EditorRow("global.on-tap.coming-soon-on-the-wall")] private static void Soon(EditorPartContext ctx, EditorIndex.Row row) { }

        [EditorRow("global.on-tap.hinge-and-line-widths")]
        private static void DrawWidths(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!_composeOpen) return;
            using (new EditorGUI.IndentLevelScope())
                EditorRowDrawers.Passive(row, WidthsLine(WorldClassResolver.PanelCmOf(ctx.Record(WallRegistrations.World), ctx.Record(WallRegistrations.AppWorld))));
        }

        public static string WidthsLine(float panelCm)
        {
            var b = OnTapDecl.Bunch;
            var k = OnTapDecl.LayerK;
            return N(OnTapDecl.LinePt["straight"]) + " pt line + " + N(OnTapDecl.HaloPt) + " pt halo · ring " + N(OnTapDecl.RingPt) + " pt · bunch: "
                + b.Slots.Length + " places, split " + N(b.KnotPt) + " pt under the knot, turned at most " + N(b.TurnDeg) + "° · lift " + N(panelCm)
                + " cm (at most " + N(OnTapDecl.LiftMaxCm) + "); layered: picture " + N(k.Pic) + ", words " + N(k.Words) + ", buttons " + N(k.Btns);
        }

        private static string N(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

        [EditorRow("global.on-tap.buttons")]
        private static void DrawButtons(EditorPartContext ctx, EditorIndex.Row row)
        {
            var s = Settings(ctx);
            ListTitle(row, "the row a tap on a place shows, left to right; at most " + OnTapRule.RowMax + " shown");
            POIEditorToolWindow.DrawItemListField(s.buttons ??= new List<ItemRef>(), OnTapRule.ButtonsSpec, Registry, item =>
            {
                Label(ctx, item);
                if (item.action == "save")
                    WordRow(ctx, "Label when saved", "tap_saved", "In the Save button's item: its words once the place is in My list, in every language.");
                if (item.action == OnTapRule.MediaSlotKey)
                {
                    EditorGUILayout.LabelField(new GUIContent("Its sub-buttons", "What Media offers: a place with one of them shows that medium's own button; with several, Media opens them (Compose > Sub-buttons open)."), EditorStyles.miniBoldLabel);
                    POIEditorToolWindow.DrawItemListField(s.media ??= new List<ItemRef>(), OnTapRule.MediaSpec, Registry, sub => Label(ctx, sub));
                }
            });
        }

        [EditorRow("global.on-tap.saved-label")] private static void Saved(EditorPartContext ctx, EditorIndex.Row row) { }
        [EditorRow("global.on-tap.media")] private static void Media(EditorPartContext ctx, EditorIndex.Row row) { }

        [EditorRow("global.on-tap.found")]
        private static void DrawFound(EditorPartContext ctx, EditorIndex.Row row)
        {
            var s = Settings(ctx);
            ListTitle(row, "the summary card's row when a place picked in the search is off the screen");
            POIEditorToolWindow.DrawItemListField(s.found ??= new List<ItemRef>(), OnTapRule.FoundSpec, Registry, item => Label(ctx, item));
            WordRow(ctx, "Close (✕)", "tap_close", "The summary card's ✕ (its name for a screen reader), in every language of the wall.");
        }

        [EditorRow("global.on-tap.close-label")] private static void Close(EditorPartContext ctx, EditorIndex.Row row) { }

        private static void ListTitle(EditorIndex.Row row, string sub) =>
            EditorGUILayout.LabelField(new GUIContent(row.Name + "  ·  " + sub, row.Help), EditorStyles.boldLabel);

        private static void Label(EditorPartContext ctx, ItemRef item)
        {
            if (item == null || string.IsNullOrEmpty(item.word)) return;
            WordRow(ctx, "Label", item.word, "The button's words, in the scope bar's language; empty = the framework's.");
        }

        public static void WordRow(EditorPartContext ctx, string label, string key, string help)
        {
            var config = ctx.Documents?.Config;
            if (config == null) return;
            string lang = ctx.Scope.Get(ScopeDimension.Lang);
            var list = (config.card_settings ??= new CardSettings()).strings ??= new List<WordEntry>();
            string own = OwnWord(list, key, lang);
            string framework = TileStories.AppShell.AppWordsHost.Framework.Get(key, lang, "");
            string shown = own != "" ? own : framework;
            string full = label + " (" + lang.ToUpperInvariant() + ")";
            string edited = POIEditorToolWindow.DrawTextField(full + (own != "" ? "  ●" : ""), shown, help);
            edited = WordPick(full) ?? edited;
            if (edited == shown) return;
            SetWord(list, key, lang, edited == framework ? "" : edited ?? "");
        }

        public static string OwnWord(IReadOnlyList<WordEntry> list, string key, string lang) =>
            list?.FirstOrDefault(w => w != null && w.key == key)?.cells?.FirstOrDefault(c => c != null && c.key == lang)?.value ?? "";

        public static void SetWord(List<WordEntry> list, string key, string lang, string text)
        {
            var entry = list.FirstOrDefault(w => w != null && w.key == key);
            if (entry == null)
            {
                if (text == "") return;
                list.Add(entry = new WordEntry { key = key, owner = WordsOwner });
            }
            entry.cells ??= new List<ScopeCell>();
            entry.cells.RemoveAll(c => c == null || c.key == lang);
            if (text != "") entry.cells.Add(new ScopeCell(lang, text));
            if (entry.cells.Count == 0) list.Remove(entry);
        }

        private static string WordPick(string label)
        {
            var e = Event.current;
            if (WordPickForTest == null || e == null || e.type == EventType.Layout || e.type == EventType.Repaint) return null;
            return WordPickForTest(label);
        }

        internal static void Forget()
        {
            _registry = null;
            _styleRecipe = null;
            _pending = null;
            CascadeNote = null;
        }
    }
}
