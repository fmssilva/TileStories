using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Services;

namespace TileStories.Editor
{
    // The scope bar (Editor tools > 0.2), "Edit as": the window's one scope, under the tools line and above the line of folds.
    //   - A fold, open by default and remembered (ScopeBarPrefs.EditAsOpen); folded, its header names the picks and the empty count.
    //   - Five groups, fixed and in the cells' order: Style, Mode, Language, Audience, Depth. Each lists its owner's options (the
    //     theme's styles and modes, the wall's languages, the record's audiences and depths); a pick writes the window's scope
    //     (IEditorPartHost.Scope), which every cell row shows and edits. A dot marks the option a new visitor starts on.
    //   - "(!) n empty": every empty cell of the declared fields that are set (ProfileValues.EmptyAll over FieldSources); its list
    //     names each by its row and options, and a line puts the bar on those options and opens the row.
    //   - Preview only, set apart: Text size and Reduce motion. Never an edit target: no value is written per text size or motion.
    //   - The Editor's two preferences (ScopeBarPrefs) are drawn by 0.10 Editor preferences (EditorPreferencesPart).
    //   - While the app runs (Play Mode) a pick previews in it (the visitor's profile, source "bar"); a pick made in the app moves
    //     the bar, unless "Only previews": the bar then keeps its options and a line says so, with Back to the bar.
    // The bar is Editor state, never saved; it opens on the visitor's defaults (ScopeBarRule.Defaults). The groups' names and (i)
    // are the index rows'; a pick never changes another row.
    public static class ScopeBar
    {
        public const string PartId = "tools:scope";
        public const string NodeId = "tools.the-scope-bar";
        public const string PrefsNodeId = "tools.editor-preferences";
        public const string DefaultTip = "The visitor's default (App > 1.1 Profiles)";
        public const string PreviewOnly = "Preview only";
        public const string PreviewOnlyTip = "Not dimensions: no value is ever written per text size or motion; they only change what the running app shows";
        public const string HoldLine = "The phone previews a pick in its Settings: the bar keeps its options, and edits land in them";
        public const string BackToTheBar = "Back to the bar";
        public const string EmptyListLine = "Empty cells: a design cell shows its style's own value. Open one to fill it, or leave it empty on purpose.";
        public const string MotionOn = "reduced";
        public const string EditAs = "Edit as";
        public const string EditAsOpenLine = "the options an edit lands in, and what the phone shows";
        // The probe key of a control's rect: "scope:<group>|<option>" (TableCellRectProbe, row 0)
        public const string ProbePrefix = "scope:";

        private const float GroupGap = 10f, LabelGap = 3f, SegPad = 0f, RightMargin = 12f, DotSize = 3f, IndentStep = 15f;

        // One group: its index row, its dimension and the profile field a pick previews as
        private static readonly (string Row, ScopeDimension Dim, string Field)[] Dims =
        {
            ("style", ScopeDimension.Theme, ProfileService.Theme),
            ("mode", ScopeDimension.Mode, ProfileService.Mode),
            ("language", ScopeDimension.Lang, ProfileService.Lang),
            ("audience", ScopeDimension.Audience, ProfileService.Audience),
            ("depth", ScopeDimension.Length, ProfileService.Length),
        };

        // The declared fields that hold cells, each owner's provider (the theme's knobs: DesignRows): what "(!) n empty" counts
        public static readonly List<Func<EditorPartContext, IEnumerable<ScopeFieldValue>>> FieldSources =
            new List<Func<EditorPartContext, IEnumerable<ScopeFieldValue>>>();

        // Whether the list of empty cells is open, and whether the bar holds its options while the app previews a Settings pick
        internal static bool EmptyOpen;
        internal static bool Holding;
        // The preview-only picks (the running app's own while it runs)
        internal static string PreviewText = VisitorProfile.Phone;
        internal static string PreviewMotion = VisitorProfile.Phone;
        // Whether a pick previews in a running app (a test's own answer)
        internal static Func<bool> Previews = () => Application.isPlaying;
        // A test's probe: each control drawn, on Repaint: (key, name shown, on, the visitor's default, tooltip)
        internal static Action<string, string, bool, bool, string> DrawnProbe;

        private static bool _applying, _appMoved;
        private static ProfileService _heard;
        private static string _appSeen;
        private static Dictionary<string, EditorIndex.Row> _rows;
        private static GUIStyle _label, _apart, _line, _editAs, _editAsSub;

        private static GUIStyle LabelStyle => _label ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft };
        private static GUIStyle ApartStyle => _apart ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Italic };
        private static GUIStyle LineStyle => _line ??= new GUIStyle(EditorStyles.miniLabel) { wordWrap = true };
        private static GUIStyle EditAsStyle => _editAs ??= new GUIStyle(EditorStyles.foldout) { fontStyle = FontStyle.Bold };
        private static GUIStyle EditAsSubStyle => _editAsSub ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };

        // The bar's index row by its last id part ("style", "n-empty")
        public static EditorIndex.Row Row(string key)
        {
            if (_rows == null)
            {
                _rows = new Dictionary<string, EditorIndex.Row>();
                foreach (string id in new[] { NodeId, PrefsNodeId })
                {
                    var node = EditorIndex.Shared.Find(id).Node;
                    if (node != null)
                        foreach (var row in EditorIndex.AllRows(node.Rows))
                            if (row.Id.StartsWith(NodeId + ".", StringComparison.Ordinal)) _rows[row.Id.Substring(NodeId.Length + 1)] = row;
                }
            }
            return _rows.TryGetValue(key, out var found) ? found : null;
        }

        // An option's name on the bar: a language its code in capitals, any other its key as words
        public static string OptionName(ScopeDimension dimension, string option) =>
            dimension == ScopeDimension.Lang ? (option ?? "").ToUpperInvariant() : EditorRowDrawers.NameOf(option);

        // The options a new visitor starts on, from the wall's documents as they are now
        public static ScopeOptions DefaultsOf(EditorPartContext ctx) => ScopeBarRule.Defaults(ctx.Dimensions,
            ctx.Record(AppShellRegistrations.Design), ctx.Record(AppShellRegistrations.Profiles), AppProfile.Device?.Mode);

        // Every empty cell of the declared fields that are set
        public static List<ScopeEmptyCell> Empties(EditorPartContext ctx) =>
            ProfileValues.EmptyAll(FieldSources.SelectMany(source => source(ctx)).ToList(), ctx.Dimensions);

        // The index row that edits a declared field (its data path), with its node; nulls when the index has none
        public static (EditorIndex.Node Node, EditorIndex.Row Row) RowOf(string path)
        {
            foreach (var node in EditorIndex.Shared.AllNodes())
                foreach (var row in EditorIndex.AllRows(node.Rows))
                    if (row.HasCell && row.Data == "D." + path) return (node, row);
            return (null, null);
        }

        [EditorPart(PartId)]
        private static void Draw(EditorPartContext ctx)
        {
            Listen();
            if (Event.current.type == EventType.Layout) FollowTheApp(ctx);
            var dimensions = ctx.Dimensions;
            var defaults = DefaultsOf(ctx);
            var at = Valid(ctx.Scope, dimensions, defaults);
            if (at.ToString() != ctx.Scope.ToString()) ctx.Scope = at;
            var empties = Empties(ctx);

            if (!DrawEditAsHead(Summary(at, empties.Count)))
            {
                DrawHoldLine(ctx);
                return;
            }

            var flow = new Flow();
            flow.Begin();
            foreach (var d in Dims)
            {
                var row = Row(d.Row);
                var segs = dimensions.Options(d.Dim).Select(o => new Seg(d.Row + "|" + o, OptionName(d.Dim, o), o == at.Get(d.Dim), o == defaults.Get(d.Dim))).ToList();
                string picked = flow.Group(row?.Name ?? d.Row, row?.Help ?? "", segs);
                if (picked != null) Pick(ctx, d.Dim, picked.Substring(d.Row.Length + 1));
            }
            if (empties.Count > 0)
            {
                var emptyRow = Row("n-empty");
                var content = new GUIContent("(!) " + empties.Count + " empty", emptyRow?.Help ?? "");
                flow.Room(EditorStyles.miniButton.CalcSize(content).x);
                bool open = GUILayout.Toggle(EmptyOpen, content, EditorStyles.miniButton, GUILayout.ExpandWidth(false));
                Report("n-empty", content.text, EmptyOpen, false, content.tooltip);
                if (open != EmptyOpen) EmptyOpen = open;
            }
            flow.End();
            if (EmptyOpen && empties.Count > 0) DrawEmptyList(ctx, empties);

            // - set apart: a rule, then what only previews and the Editor's own preferences
            Rect rule = EditorGUILayout.GetControlRect(false, 1f);
            EditorGUI.DrawRect(rule, new Color(0.5f, 0.5f, 0.5f, 0.35f));
            flow.Begin();
            var lead = new GUIContent(PreviewOnly, PreviewOnlyTip);
            float leadWidth = ApartStyle.CalcSize(lead).x;
            flow.Room(leadWidth + LabelGap);
            GUILayout.Label(lead, ApartStyle, GUILayout.Width(leadWidth), GUILayout.Height(EditorGUIUtility.singleLineHeight));
            Report("label|" + PreviewOnly, PreviewOnly, false, false, PreviewOnlyTip);
            GUILayout.Space(LabelGap);

            string text = ShownPick(ProfileService.Text, PreviewText), motion = ShownPick(ProfileService.Motion, PreviewMotion);
            var textRow = Row("text-size");
            var texts = new[] { VisitorProfile.Phone }.Concat(TextStepRule.Steps.Select(s => s.Key)).ToList();
            string pickedText = flow.Group(textRow?.Name ?? "Text size", textRow?.Help ?? "",
                texts.Select(t => new Seg("text|" + t, t == VisitorProfile.Phone ? "Phone" : t.ToUpperInvariant(), t == text, false)).ToList());
            if (pickedText != null) PickPreview(ctx, ProfileService.Text, pickedText.Substring(5));
            var motionRow = Row("reduce-motion");
            string pickedMotion = flow.Group(motionRow?.Name ?? "Reduce motion", motionRow?.Help ?? "", new List<Seg>
            {
                new Seg("motion|" + VisitorProfile.Phone, "Phone", motion != MotionOn, false),
                new Seg("motion|" + MotionOn, "On", motion == MotionOn, false),
            });
            if (pickedMotion != null) PickPreview(ctx, ProfileService.Motion, pickedMotion.Substring(7));
            flow.End();
            DrawHoldLine(ctx);
        }

        private static bool DrawEditAsHead(string summary)
        {
            bool open = ScopeBarPrefs.EditAsOpen;
            var lead = new GUIContent(EditAs, EditorIndex.Shared.Find(NodeId).Node?.Sub ?? "");
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(4f);
                float width = EditAsStyle.CalcSize(lead).x + 2f;
                Rect r = GUILayoutUtility.GetRect(lead, EditAsStyle, GUILayout.Width(width), GUILayout.ExpandWidth(false));
                bool now = EditorGUI.Foldout(r, open, lead, true, EditAsStyle);
                if (Event.current.type == EventType.Repaint)
                {
                    POIEditorToolWindow.TableCellRectProbe?.Invoke(ProbePrefix + "edit-as", 0, r);
                    DrawnProbe?.Invoke("edit-as", open ? EditAsOpenLine : summary, open, false, lead.tooltip);
                }
                GUILayout.Label("\u00b7 " + (open ? EditAsOpenLine : summary), EditAsSubStyle, GUILayout.Height(EditorGUIUtility.singleLineHeight), GUILayout.MinWidth(0f));
                if (now != open) ScopeBarPrefs.EditAsOpen = now;
                return now;
            }
        }

        internal static string Summary(ScopeOptions at, int empties)
        {
            var words = Dims.Select(d => OptionName(d.Dim, at.Get(d.Dim))).Where(w => w != "").ToList();
            string text = ShownPick(ProfileService.Text, PreviewText), motion = ShownPick(ProfileService.Motion, PreviewMotion);
            if (!string.IsNullOrEmpty(text) && text != VisitorProfile.Phone) words.Add("Text " + text.ToUpperInvariant());
            if (motion == MotionOn) words.Add("Reduce motion");
            if (empties > 0) words.Add("(!) " + empties + " empty");
            return string.Join(" \u00b7 ", words);
        }

        internal static void SettingsPicked(EditorPartContext ctx, string value)
        {
            ScopeBarPrefs.Settings = value;
            if (value == ScopeBarPrefs.SettingsMove && Holding) BackToBar(ctx);
        }

        private static void DrawHoldLine(EditorPartContext ctx)
        {
            if (Holding)
            {
                using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
                {
                    GUILayout.Label(HoldLine, LineStyle);
                    bool back = GUILayout.Button(BackToTheBar, EditorStyles.miniButton, GUILayout.ExpandWidth(false));
                    Report("hold|back", BackToTheBar, false, false, "");
                    if (back) BackToBar(ctx);
                }
            }
        }

        // The list of empty cells: each by its row's name and its options; a click puts the bar there and opens the row
        private static void DrawEmptyList(EditorPartContext ctx, List<ScopeEmptyCell> empties)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Label(EmptyListLine, LineStyle);
                for (int i = 0; i < empties.Count; i++)
                {
                    var cell = empties[i];
                    var (node, row) = RowOf(cell.Path);
                    var field = FieldSources.SelectMany(source => source(ctx)).FirstOrDefault(v => v.Path == cell.Path)?.Field;
                    string name = (row != null ? row.Name : cell.Path) + "   " + (field != null ? EditorRowDrawers.ScopeName(field, cell.Options) : cell.Key);
                    bool go = GUILayout.Button(name, EditorStyles.linkLabel, GUILayout.ExpandWidth(false));
                    Report("empty|" + i, name, false, false, "");
                    if (!go) continue;
                    EmptyOpen = false;
                    Holding = false;
                    ctx.Scope = ctx.Scope.Over(cell.Options);
                    PushToApp(ctx.Scope);
                    if (node != null)
                    {
                        EditorPartContext.SetOpen(row.Part, null, true);
                        ctx.SelectNode(node.Id);
                    }
                    ctx.Repaint();
                    GUIUtility.ExitGUI();
                }
            }
        }

        // A pick on one of the five groups: the window's scope, and the running app's preview (the hold is left)
        private static void Pick(EditorPartContext ctx, ScopeDimension dimension, string option)
        {
            Holding = false;
            ctx.Scope = ctx.Scope.With(dimension, option);
            PushToApp(ctx.Scope);
            ctx.Repaint();
        }

        // A preview-only pick: kept by the bar, shown by the running app
        private static void PickPreview(EditorPartContext ctx, string field, string value)
        {
            if (field == ProfileService.Text) PreviewText = value;
            else PreviewMotion = value;
            var service = AppProfile.Service;
            if (Previews() && service != null) Apply(() => service.Set(field, value == VisitorProfile.Phone ? "" : value, ProfileService.BarSource));
            ctx.Repaint();
        }

        // Leave the hold: the running app back on the bar's options
        private static void BackToBar(EditorPartContext ctx)
        {
            Holding = false;
            PushToApp(ctx.Scope);
            ctx.Repaint();
        }

        // The bar's five options into the running app's profile (only the ones that differ), as the bar's picks
        private static void PushToApp(ScopeOptions at)
        {
            var service = AppProfile.Service;
            if (!Previews() || service == null) return;
            Apply(() =>
            {
                foreach (var d in Dims)
                    if (AppOption(service, d.Dim) != at.Get(d.Dim)) service.Set(d.Field, at.Get(d.Dim), ProfileService.BarSource);
            });
            _appSeen = AppOptions(service, at).ToString();
        }

        private static void Apply(Action picks)
        {
            _applying = true;
            try { picks(); }
            finally { _applying = false; }
        }

        // What the running app shows for a dimension (the language: the visitor's pick, "" while it follows the phone)
        private static string AppOption(ProfileService service, ScopeDimension dimension)
        {
            var options = service.Resolved.Options;
            switch (dimension)
            {
                case ScopeDimension.Theme: return options.Theme;
                case ScopeDimension.Mode: return options.Mode;
                case ScopeDimension.Lang: return service.Profile.lang == LanguageRule.FollowPhone ? "" : service.Profile.lang ?? "";
                case ScopeDimension.Audience: return options.Audience;
                default: return options.Length;
            }
        }

        // The running app's five options; a dimension it gives no option of (a language that follows the phone) keeps the bar's
        private static ScopeOptions AppOptions(ProfileService service, ScopeOptions bar)
        {
            var app = bar;
            foreach (var d in Dims)
            {
                string option = AppOption(service, d.Dim);
                if (option != "") app = app.With(d.Dim, option);
            }
            return app;
        }

        // The preview-only pick shown: the running app's own while it runs, else the bar's
        private static string ShownPick(string field, string kept)
        {
            var service = AppProfile.Service;
            if (!Previews() || service == null) return kept;
            return field == ProfileService.Text ? service.Profile.text : service.Profile.motion;
        }

        // Hear the app's profile service (the one composed now)
        private static void Listen()
        {
            var service = AppProfile.Service;
            if (ReferenceEquals(service, _heard)) return;
            if (_heard != null) _heard.Changed -= OnAppChanged;
            _heard = service;
            if (service != null) service.Changed += OnAppChanged;
        }

        private static void OnAppChanged()
        {
            if (_applying) return;
            _appMoved = true;
            foreach (var window in Resources.FindObjectsOfTypeAll<POIEditorToolWindow>()) window.Repaint();
        }

        // The app's profile changed outside the bar (a pick in its Settings): the bar moves onto it, or holds its own options
        private static void FollowTheApp(EditorPartContext ctx)
        {
            var service = AppProfile.Service;
            if (!Previews() || service == null)
            {
                _appSeen = null;
                _appMoved = false;
                Holding = false;
                return;
            }
            string before = _appSeen;
            var app = Valid(AppOptions(service, ctx.Scope), ctx.Dimensions, ctx.Scope);
            _appSeen = app.ToString();
            // - the first look at a running app is no pick: the bar keeps its options
            if (!_appMoved || before == null || before == _appSeen) { _appMoved = false; return; }
            _appMoved = false;
            if (_appSeen == ctx.Scope.ToString()) Holding = false;
            else if (ScopeBarPrefs.Settings == ScopeBarPrefs.SettingsMove) ctx.Scope = app;
            else Holding = true;
        }

        // The options with every one that is no option of its dimension replaced by the fallback's
        private static ScopeOptions Valid(ScopeOptions at, ScopeDimensions dimensions, ScopeOptions fallback)
        {
            foreach (ScopeDimension d in ScopeDimensions.Order)
            {
                var options = dimensions.Options(d);
                if (options.Count > 0 && !options.Contains(at.Get(d))) at = at.With(d, options.Contains(fallback.Get(d)) ? fallback.Get(d) : options[0]);
            }
            return at;
        }

        internal static void Report(string key, string name, bool on, bool isDefault, string tip)
        {
            if (Event.current.type != EventType.Repaint) return;
            POIEditorToolWindow.TableCellRectProbe?.Invoke(ProbePrefix + key, 0, GUILayoutUtility.GetLastRect());
            DrawnProbe?.Invoke(key, name, on, isDefault, tip);
        }

        // One option of a group
        internal readonly struct Seg
        {
            public readonly string Key, Name;
            public readonly bool On, IsDefault;

            public Seg(string key, string name, bool on, bool isDefault)
            {
                Key = key;
                Name = name;
                On = on;
                IsDefault = isDefault;
            }
        }

        // Rows of whole groups: a group that does not fit the window's width starts the next row
        internal sealed class Flow
        {
            private readonly float _width = EditorGUIUtility.currentViewWidth - RightMargin;
            private float _used;
            private static GUIStyle _on;

            // The selected option reads without colour alone: pressed and bold
            private static GUIStyle OnStyle(GUIStyle from) => new GUIStyle(from) { fontStyle = FontStyle.Bold };
            private static GUIStyle Bold => _on ??= OnStyle(EditorStyles.miniButton);

            public void Begin()
            {
                EditorGUILayout.BeginHorizontal();
                _used = EditorGUI.indentLevel * IndentStep;
                if (_used > 0f) GUILayout.Space(_used);
            }

            public void End()
            {
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndHorizontal();
            }

            // Make room for `width` on this row, or start the next one
            public void Room(float width)
            {
                if (_used > 0f && _used + width > _width)
                {
                    End();
                    Begin();
                }
                _used += width;
            }

            // A labelled group of options; returns the key picked, or null
            public string Group(string name, string help, List<Seg> segs)
            {
                var label = new GUIContent(name, help);
                float labelWidth = LabelStyle.CalcSize(label).x;
                var widths = segs.Select(s => Bold.CalcSize(new GUIContent(s.Name)).x + SegPad).ToList();
                Room(labelWidth + LabelGap + widths.Sum() + GroupGap);
                GUILayout.Label(label, LabelStyle, GUILayout.Width(labelWidth), GUILayout.Height(EditorGUIUtility.singleLineHeight));
                Report("label|" + name, name, false, false, help);
                GUILayout.Space(LabelGap);
                string picked = null;
                for (int i = 0; i < segs.Count; i++)
                {
                    var seg = segs[i];
                    var shape = segs.Count == 1 ? EditorStyles.miniButton : i == 0 ? EditorStyles.miniButtonLeft
                        : i == segs.Count - 1 ? EditorStyles.miniButtonRight : EditorStyles.miniButtonMid;
                    string tip = seg.IsDefault ? DefaultTip : "";
                    bool now = GUILayout.Toggle(seg.On, new GUIContent(seg.Name, tip), seg.On ? OnStyle(shape) : shape, GUILayout.Width(widths[i]));
                    if (Event.current.type == EventType.Repaint && seg.IsDefault)
                    {
                        Rect r = GUILayoutUtility.GetLastRect();
                        Color dot = EditorStyles.label.normal.textColor;
                        // - under the option's name, centred: the visitor's default
                        EditorGUI.DrawRect(new Rect(Mathf.Round(r.center.x - DotSize / 2f), r.yMax - DotSize - 1f, DotSize, DotSize), dot);
                    }
                    Report(seg.Key, seg.Name, seg.On, seg.IsDefault, tip);
                    if (now && !seg.On) picked = seg.Key;
                }
                GUILayout.Space(GroupGap);
                return picked;
            }
        }
    }

    // The scope bar's rule: the options the bar opens on. Pure: every input is an argument.
    public static class ScopeBarRule
    {
        // The options a new visitor starts on: the theme's start style and mode (Follow the phone = the device's), the wall's
        // first language, App > 1.1's default audience and Depth; each only when it is an option, else the first
        public static ScopeOptions Defaults(ScopeDimensions dimensions, AppDesignSettings design, ProfilesDefinition profiles, string phoneMode)
        {
            return new ScopeOptions(
                ProfileRule.One(dimensions.Options(ScopeDimension.Theme), design?.theme?.theme, ""),
                ProfileRule.Mode(dimensions.Options(ScopeDimension.Mode), "", design?.theme?.mode ?? "", "", phoneMode ?? ""),
                ProfileRule.One(dimensions.Options(ScopeDimension.Lang), "", ""),
                ProfileRule.One(dimensions.Options(ScopeDimension.Audience), profiles?.default_audience, ""),
                ProfileRule.One(dimensions.Options(ScopeDimension.Length), profiles?.default_length, ""));
        }
    }

    // The scope bar's two preferences: the Editor's own, in EditorPrefs, never with the wall.
    public static class ScopeBarPrefs
    {
        public const string FillEveryone = "everyone", FillOne = "one", SettingsMove = "move", SettingsPreview = "preview";
        private const string FillKey = "TileStories.ScopeBar.Fill", SettingsKey = "TileStories.ScopeBar.Settings";

        // Filling an empty field: For everyone (a value written for one option also fills the field's other empty cells) or
        // Only this option
        public static string Fill
        {
            get => EditorPrefs.GetString(FillKey, FillEveryone) == FillOne ? FillOne : FillEveryone;
            set => EditorPrefs.SetString(FillKey, value == FillOne ? FillOne : FillEveryone);
        }

        // A pick in the phone's Settings: Moves the bar, or Only previews (the bar keeps its options)
        public static string Settings
        {
            get => EditorPrefs.GetString(SettingsKey, SettingsMove) == SettingsPreview ? SettingsPreview : SettingsMove;
            set => EditorPrefs.SetString(SettingsKey, value == SettingsPreview ? SettingsPreview : SettingsMove);
        }

        public static bool FillsEveryone => Fill == FillEveryone;

        private const string EditAsKey = "TileStories.ScopeBar.EditAs";

        public static bool EditAsOpen
        {
            get => EditorPrefs.GetBool(EditAsKey, true);
            set
            {
                if (value) EditorPrefs.DeleteKey(EditAsKey);
                else EditorPrefs.SetBool(EditAsKey, false);
            }
        }
    }
}
