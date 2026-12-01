using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Editor
{
    // The POI Editor's App > 1.2 Design system and 1.3.1 Actions drawers.
    // App > 1.2 Design system and 1.3.1 Actions (EditorIndex parts ap:look, ap:tok, ap:fonts, ap:type, ap:icons, ap:frames, ap:surf,
    // ap:comp, ap:motion, ap:uicues, ap:acts): the Services domain's own POI Editor drawers.
    // Editable rows write the wall's app/design.json (WallConfigData.app_design) inside the window's mutation scope, so each edit is
    // one Undo step, saved with the wall and pushed live to Play Mode (LivePlayModeDesignApplier). The Mode a visitor starts on stays
    // CardSettings.default_mode until M2 moves it. Tokens, primitives, components, presets and actions are read from their one owner
    // (the theme asset's table, the kit, EnterExitPresetRule, AppActions) and shown read only: the author changes the look through the
    // knobs (E_config Q5). Until the scope bar (0.2) is built in Unity, a knob's edit lands in the start look's cell and fills the
    // empty cells for everyone (the cell model's default).
    public partial class POIEditorToolWindow
    {
        [SerializeField] private bool _showLooks, _showTokens, _showFonts, _showTypeRoles, _showUiIcons, _showFrames, _showSurfaces;
        [SerializeField] private bool _showComponents, _showMotion, _showCues, _showActions;
        private readonly Dictionary<string, bool> _designFoldouts = new Dictionary<string, bool>();

        private const float LooksRowGap = 4f;
        private const float TokenNameWidth = 260f;

        // The index's row names of the knobs (1.2.1), by knob
        private static readonly Dictionary<string, string> KnobNames = new Dictionary<string, string>
        {
            ["accent"] = "Accent", ["roundness"] = "Roundness", ["cards"] = "Block cards", ["density"] = "Density",
            ["edges"] = "Control edges", ["focus"] = "Focus ring", ["shadows"] = "Shadows", ["depth"] = "World depth",
            ["voice"] = "Type voice", ["motif"] = "Shape motif", ["buttons"] = "Button colours", ["wobble"] = "Wobble",
            ["glass"] = "Glass", ["motion"] = "Motion level",
        };

        private static ThemeTable DesignTable => ThemeController.TableOf(ThemeController.Load(ThemeController.DefaultThemeKey));
        private AppDesignSettings Design => _config.app_design ??= new AppDesignSettings();

        // "cobalt" -> "Cobalt"
        private static string Title(string key) =>
            string.IsNullOrEmpty(key) ? "" : CultureInfo.InvariantCulture.TextInfo.ToTitleCase(key.Replace('_', ' ').Replace('-', ' '));

        private bool DesignFoldout(string id, string title)
        {
            _designFoldouts.TryGetValue(id, out bool open);
            open = EditorGUILayout.Foldout(open, title, true);
            _designFoldouts[id] = open;
            return open;
        }

        // ---- 1.2.1 Looks ----

        [EditorPart("ap:look")]
        private void DrawLooksPart() => _showLooks = DrawFramedFoldout(ref _showLooks, DrawLooksSection, "Looks", FoldoutDefaultColor);

        private void DrawLooksSection()
        {
            var table = DesignTable;
            if (table == null || _config == null)
            {
                EditorGUILayout.HelpBox("No theme asset or no wall loaded: the looks cannot be shown.", MessageType.Info);
                return;
            }
            var design = Design;
            var styles = table.Styles.ToArray();
            string style = string.IsNullOrEmpty(design.theme.style) ? styles.FirstOrDefault() ?? "" : design.theme.style;
            string mode = string.IsNullOrEmpty(_config.card_settings?.default_mode) ? table.DefaultMode : _config.card_settings.default_mode;

            if (DesignFoldout("look.styles", "Styles (" + styles.Length + ")"))
                using (new EditorGUI.IndentLevelScope())
                    foreach (var s in table.Options("style"))
                        EditorGUILayout.LabelField(Title(s.Option), string.Join(" . ", ThemeTable.KnobOrder.Where(k => s.Own.ContainsKey(k))
                            .Select(k => (KnobNames.TryGetValue(k, out var n) ? n : k) + " " + Title(s.Own[k]))), EditorStyles.wordWrappedMiniLabel);

            // - written only when picked: an empty start style shows the first and drawing never writes
            string startStyle = DrawPopupField("Style a visitor starts on", style, styles, styles.Select(Title).ToArray(),
                "The style a new visitor sees until they pick their own in Settings. Every style keeps its own option of each knob below.");
            if (startStyle != style) design.theme.style = startStyle;
            if (_config.card_settings != null)
            {
                string startMode = DrawPopupField("Mode a visitor starts on", mode, CardOptions.Modes, CardOptions.ModeLabels,
                    "Light or dark for a new visitor; the visitor's own pick wins. Also shown on 4.1.");
                if (startMode != mode) _config.card_settings.default_mode = startMode;
            }
            design.bright_light.mode = DrawPopupField("Bright light", design.bright_light.mode, new[] { BrightLightRule.Auto, BrightLightRule.Off },
                new[] { "Auto", "Off" }, "Auto: in strong light (the camera's light estimate) glass turns near solid, chips on a picture denser and labels get a stronger shadow. Off never.");
            using (new EditorGUI.DisabledScope(design.bright_light.mode != BrightLightRule.Auto))
                design.bright_light.threshold = DrawSliderField("Bright light from", design.bright_light.threshold, 0f, 1f,
                    "The camera's brightness (0 dark, 1 full sun) at which bright light starts. 0.8 is a sunlit wall.");

            EditorGUILayout.Space(LooksRowGap);
            EditorGUILayout.LabelField("Knobs: edits land in " + Title(style) + " . " + Title(mode)
                + " (the start look) and fill every empty cell; a cell left empty shows its style's own option.", EditorStyles.wordWrappedMiniLabel);
            var dims = new ScopeDimensions(styles, table.ModeKeys, null, null, null);
            var at = new ScopeOptions(style, mode);
            // - in the index's order (KnobNames), any knob it lacks after them
            var knobs = ThemeCellRule.KnobsOf(table);
            int Rank(KnobDef k) { int i = KnobNames.Keys.ToList().IndexOf(k.Key); return i < 0 ? int.MaxValue : i; }
            foreach (var knob in knobs.OrderBy(Rank))
            {
                var entry = design.theme.knobs.FirstOrDefault(k => k.knob == knob.Key);
                var value = ThemeCellRule.Resolve(knob, entry?.cells, null, style, mode);
                string label = KnobNames.TryGetValue(knob.Key, out var n) ? n : Title(knob.Key);
                var options = knob.Options.ToArray();
                string picked = DrawPopupField(label, value.Value, options, options.Select(o => Title(o) + (knob.OwnByStyle.TryGetValue(style, out var own) && own == o ? " (style's own)" : "")).ToArray(),
                    label + ": a closed choice of the theme, per style and mode. Its looks are the theme's; the phone shows it at once.");
                if (picked != value.Value)
                {
                    if (entry == null) design.theme.knobs.Add(entry = new KnobCells { knob = knob.Key });
                    entry.cells = ProfileValues.Set(entry.cells, ThemeCellRule.Field(knob), dims, at, picked, true);
                }
                if (entry != null)
                    foreach (string problem in ThemeCellRule.Problems(knob, entry.cells, dims))
                        EditorGUILayout.HelpBox(problem, MessageType.Warning);
            }
            DrawPlannedLine("Formats . the tablet layout  --  planned, M15");
        }

        // ---- 1.2.2 Tokens (DEV, read only) ----

        [EditorPart("ap:tok")]
        private void DrawTokensPart() => _showTokens = DrawFramedFoldout(ref _showTokens, DrawTokensSection, "Tokens (DEV)", FoldoutDefaultColor);

        // A token's family as the index lists them (1.2.2's rows)
        internal static string TokenFamily(TokenDef t)
        {
            string n = t.Name;
            if (t.Kind == TokenKind.Tints || t.Kind == TokenKind.Gradients) return "Tints . Gradient";
            if (t.Kind == TokenKind.Shadows || n.Contains("shadow") || n.Contains("elevation")) return "Shadows and elevation";
            if (t.Kind == TokenKind.Durations || t.Kind == TokenKind.Easings || n.Contains("stagger") || n.Contains("spring")) return "Motion";
            if (n.Contains("glass")) return "Glass";
            if (t.Kind == TokenKind.Colours) return "Colour roles";
            if (n.StartsWith("--ts-size-") || n.StartsWith("--ts-font")) return "Type sizes";
            if (n.StartsWith("--ts-space-")) return "Space";
            if (n.StartsWith("--ts-radius")) return "Radius";
            if (n.Contains("line") || n.Contains("outline") || n.Contains("hair") || n.Contains("focus")) return "Lines and outlines";
            if (n.Contains("alpha")) return "Alphas";
            return "Sizes";
        }

        private static readonly string[] TokenFamilies =
            { "Colour roles", "Tints . Gradient", "Type sizes", "Space", "Radius", "Lines and outlines", "Shadows and elevation", "Glass", "Motion", "Alphas", "Sizes" };

        private void DrawTokensSection()
        {
            var table = DesignTable;
            if (table == null) return;
            EditorGUILayout.LabelField("Read only, from the theme asset: each token's value in Premium and Playful, light and dark. Tokens are "
                + "pinned by tests; the author changes the look through the knobs.", EditorStyles.wordWrappedMiniLabel);
            var looks = new List<(string Name, ResolvedTheme Values)>();
            foreach (string s in table.Styles)
                foreach (string m in table.ModeKeys)
                {
                    var picks = ThemeController.OwnPicks(ThemeController.Load(ThemeController.DefaultThemeKey), s);
                    picks["style"] = s;
                    looks.Add((Title(s) + " . " + Title(m), ThemeTableRule.Resolve(table, m, picks)));
                }
            var all = table.Shared.All.Concat(table.Modes.SelectMany(m => m.Tokens.All)).Where(t => !t.LabOnly)
                .GroupBy(t => t.Name).Select(g => g.First()).ToList();
            float labelWidth = EditorGUIUtility.labelWidth;
            // - a token's name is long: its own wider column, the four looks in a header over the values
            EditorGUIUtility.labelWidth = TokenNameWidth;
            try
            {
                EditorGUILayout.LabelField(" ", string.Join("  |  ", looks.Select(l => l.Name)), EditorStyles.miniBoldLabel);
                foreach (string family in TokenFamilies)
                {
                    var tokens = all.Where(t => TokenFamily(t) == family).ToList();
                    if (!DesignFoldout("tok." + family, family + " (" + tokens.Count + ")")) continue;
                    using (new EditorGUI.IndentLevelScope())
                        foreach (var t in tokens)
                            EditorGUILayout.LabelField(t.Name + (t.State == TokenState.Awaiting ? "  (Addition)" : ""),
                                string.Join("  |  ", looks.Select(l => l.Values[t.Name] ?? "-")), EditorStyles.wordWrappedMiniLabel);
                }
            }
            finally { EditorGUIUtility.labelWidth = labelWidth; }
        }

        // ---- 1.2.3 Primitives (read only) ----

        [EditorPart("ap:fonts")]
        private void DrawFontsPart() => _showFonts = DrawFramedFoldout(ref _showFonts, () =>
        {
            var type = DesignTable?.Type;
            if (type == null) return;
            EditorGUILayout.LabelField("Display", type.DisplayFont + (type.DisplayWeight > 0 ? "  (" + type.DisplayWeight + ")" : ""));
            EditorGUILayout.LabelField("Body", string.Join(" . ", new[] { type.BodyFont, type.BodyMediumFont, type.BodyBoldFont }.Where(f => !string.IsNullOrEmpty(f))));
            foreach (var o in DesignTable.Options("style").Where(o => o.Type != null && !string.IsNullOrEmpty(o.Type.DisplayFont)))
                EditorGUILayout.LabelField(Title(o.Option) + " display", o.Type.DisplayFont);
            EditorGUILayout.LabelField("The app's faces as static font atlases (FontAtlasBuilder); a face is added with its licence.", EditorStyles.wordWrappedMiniLabel);
        }, "Fonts", FoldoutDefaultColor);

        [EditorPart("ap:type")]
        private void DrawTypePart() => _showTypeRoles = DrawFramedFoldout(ref _showTypeRoles, () =>
        {
            EditorGUILayout.LabelField("Text steps", string.Join(" . ", TextStepRule.Steps.Select(s => s.Key.ToUpperInvariant() + " x" + s.Value.ToString("0.##", CultureInfo.InvariantCulture)))
                + "  (never under " + TextStepRule.Floor + " pt)", EditorStyles.wordWrappedMiniLabel);
            EditorGUILayout.LabelField("Type roles", string.Join(" . ", TsText.Roles.Select(Title)), EditorStyles.wordWrappedMiniLabel);
        }, "Type", FoldoutDefaultColor);

        [EditorPart("ap:icons")]
        private void DrawIconsPart() => _showUiIcons = DrawFramedFoldout(ref _showUiIcons, () =>
        {
            EditorGUILayout.LabelField(UiIcons.All.Count + " line icons, drawn at the look's stroke", string.Join(" . ", UiIcons.All.Keys), EditorStyles.wordWrappedMiniLabel);
            DrawPlannedLine("Playful's doodles in UI icons  --  planned, M15");
        }, "UI icons", FoldoutDefaultColor);

        [EditorPart("ap:frames")]
        private void DrawFramesPart() => _showFrames = DrawFramedFoldout(ref _showFrames, () =>
        {
            var motif = DesignTable?.Options("motif").Select(o => Title(o.Option)) ?? Enumerable.Empty<string>();
            EditorGUILayout.LabelField("Shapes", "The content motif: " + string.Join(" . ", motif) + " (Shape motif, 1.2.1); Playful's drawn frame: Wobble.",
                EditorStyles.wordWrappedMiniLabel);
            var frames = AssetDatabase.FindAssets("t:Texture2D", new[] { FrameworkPaths.UiFrames })
                .Select(g => System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g))).OrderBy(n => n).ToList();
            EditorGUILayout.LabelField("Playful frames (" + frames.Count + ")", string.Join(" . ", frames), EditorStyles.wordWrappedMiniLabel);
        }, "Shapes and frames", FoldoutDefaultColor);

        [EditorPart("ap:surf")]
        private void DrawSurfacesPart() => _showSurfaces = DrawFramedFoldout(ref _showSurfaces, () =>
            EditorGUILayout.LabelField("Surfaces", string.Join(" . ", TsPanel.Kinds.Select(Title)) + "; elevation 1-3 from the Shadows knob; glass is the dense tint.",
                EditorStyles.wordWrappedMiniLabel), "Surfaces", FoldoutDefaultColor);

        // ---- 1.2.4 Components (read only) ----

        [EditorPart("ap:comp")]
        private void DrawComponentsPart() => _showComponents = DrawFramedFoldout(ref _showComponents, () =>
        {
            void Line(string name, string variants) => EditorGUILayout.LabelField(name, variants, EditorStyles.wordWrappedMiniLabel);
            Line("Button", string.Join(" . ", TsButton.Kinds.Select(Title)) + "; sizes " + string.Join(" . ", TsButton.Sizes).ToUpperInvariant() + "; roles " + string.Join(" . ", TsButton.Roles.Select(Title)));
            Line("Icon button", string.Join(" . ", TsIconButton.Kinds.Select(Title)));
            Line("Chip", string.Join(" . ", TsChip.Kinds.Select(Title)));
            Line("Notice", string.Join(" . ", TsNotice.Kinds.Select(Title)) + "; " + string.Join(" . ", TsNotice.Statuses.Select(Title)));
            Line("Panel", string.Join(" . ", TsPanel.Kinds.Select(Title)));
            Line("Choice", string.Join(" . ", TsChoice.Layouts.Select(Title)));
            Line("Also", "Switch . List row . Text . Tiles loader . Dots . Icon: each in the component gallery in the four looks");
            EditorGUILayout.LabelField("A component's enter and exit is a 1.2.5 preset; its options are on the screen that uses it.", EditorStyles.wordWrappedMiniLabel);
            DrawPlannedLine("Navigation bar . Pointer . Card  --  planned, with the card restyle (M2) and On tap (M3)");
            DrawPlannedLine("The card-only parts  --  in 4.6 Card Controls");
            DrawPlannedLine("Map  --  planned, M9");
        }, "Components", FoldoutDefaultColor);

        // ---- 1.2.5 Motion and cues ----

        [EditorPart("ap:motion")]
        private void DrawMotionPart() => _showMotion = DrawFramedFoldout(ref _showMotion, DrawMotionSection, "Motion", FoldoutDefaultColor);

        private void DrawMotionSection()
        {
            string style = _config != null && !string.IsNullOrEmpty(Design.theme.style) ? Design.theme.style : DesignTable?.Styles.FirstOrDefault() ?? "";
            if (DesignFoldout("motion.presets", "Enter and exit presets (" + EnterExitPresetRule.Presets.Count + "), as " + Title(style) + " plays them"))
                using (new EditorGUI.IndentLevelScope())
                {
                    var read = TokenReaderFor(style);
                    foreach (var p in EnterExitPresetRule.Presets)
                        EditorGUILayout.LabelField(p.Name + ": " + PresetLine(p, read), EditorStyles.wordWrappedMiniLabel);
                }
            if (_config == null) return;
            var design = Design;
            design.motion_reduced = DrawPopupField("Under Reduce Motion", design.motion_reduced, new[] { "fade", AppDesignHost.Cut },
                new[] { "Fades", "Cuts" }, "What a transition does when the phone, the visitor or the wall reduces motion: a 0.2 s fade, or a cut. Nothing travels either way.");
        }

        // The theme's values as a style shows them (its own knob options) in the theme's default mode, read the way UiMotion reads them
        internal static System.Func<string, string> TokenReaderFor(string style)
        {
            var theme = ThemeController.Load(ThemeController.DefaultThemeKey);
            if (theme == null) return n => "";
            var classes = ThemeController.Classes(theme, style, theme.DefaultMode, ThemeController.OwnPicks(theme, style), MotionLevel.Follow,
                TextStepRule.Medium, false, false);
            var resolver = theme.ResolverFor(theme.DefaultMode, classes.Where(c => c.StartsWith("ts-")).Select(c => c.Substring(3)));
            return n =>
            {
                if (resolver.TryPixels(n, out float px)) return px.ToString("0.##", CultureInfo.InvariantCulture) + " px";
                if (resolver.TryEasing(n, out var e)) return System.Text.RegularExpressions.Regex.Replace(e.ToString(), "(?<=[a-z])(?=[A-Z])", " ").ToLowerInvariant();
                return resolver.TryNumber(n, out float v) ? v.ToString("0.###", CultureInfo.InvariantCulture) : "";
            };
        }

        // "rise 12 px . 0.36 s . ease out cubic; Calm the same; Reduced a 0.2 s fade (or a cut)"
        // Between a preset's values: the middle dot (the Editor font has it)
        internal const string ValueGap = " \u00b7 ";

        internal static string PresetLine(EnterExitPreset p, System.Func<string, string> read)
        {
            string move = p.Move == PresetMove.None ? "opacity only"
                : p.Move == PresetMove.Scale ? "grows from " + p.FromScale.ToString("0.##", CultureInfo.InvariantCulture) + (p.AtAnchor ? " at its anchor" : "")
                : p.Move.ToString().ToLowerInvariant() + (p.DistanceToken != "" ? " " + read(p.DistanceToken) : "");
            return move + ValueGap + read(p.DurationToken) + " s" + ValueGap + read(p.EaseToken) + (p.StaggerToken != "" ? ValueGap + "a row staggered by " + read(p.StaggerToken) + " s" : "")
                + "; Calm the same; Reduced a " + read(EnterExitPresetRule.FadeDuration) + " s fade (or a cut)";
        }

        [EditorPart("ap:uicues")]
        private void DrawCuesPart() => _showCues = DrawFramedFoldout(ref _showCues, DrawCuesSection, "Cues", FoldoutDefaultColor);

        private void DrawCuesSection()
        {
            if (_config == null) return;
            var settings = Design.cues ??= new UiCueSettings();
            EditorGUILayout.LabelField("Quiet by default: the phone's silent switch and the visitor's Sounds and Vibration keep them quiet; Reduce Motion keeps them. "
                + "Haptics, their strength and Sounds: 1.4 Sound and haptics (M2). Sounds now: " + (settings.sound ? "on" : "off") + ", haptics " + (settings.haptics ? "on" : "off") + ".",
                EditorStyles.wordWrappedMiniLabel);
            var haps = UiCueRule.HapticNames;
            var sounds = new[] { UiCueRule.NoSound }.Concat(UiCueRule.Ids.Select(id => UiCue.Defaults().First(c => c.id == id).snd)).Distinct().ToArray();
            float level = UiCueRule.LevelOf(settings.haptics_strength);
            foreach (string id in UiCueRule.Ids)
            {
                var cue = UiCueRule.Find(settings, id);
                if (cue == null) settings.cues.Add(cue = UiCue.Defaults().First(c => c.id == id));
                var about = UiCueRule.About[id];
                if (!DesignFoldout("cue." + id, about.Name + (cue.on ? "" : "  (off)"))) continue;
                using (new EditorGUI.IndentLevelScope())
                {
                    EditorGUILayout.LabelField("Played by: " + about.PlayedBy, EditorStyles.wordWrappedMiniLabel);
                    cue.on = DrawToggleField("On", cue.on, "Off: this moment plays no sound and no haptic.");
                    cue.vol = DrawSliderField("Volume", cue.vol, 0f, 1f, "Its sound's volume under the cues' volume.");
                    cue.hap = DrawPopupField("Haptic", cue.hap, haps.Select(h => h.Key).ToArray(), haps.Select(h => h.Name).ToArray(),
                        "The vibration it plays: " + UiCueRule.PatternLine(UiCueRule.KindOf(cue.hap), level) + " at this strength.");
                    cue.snd = DrawPopupField("Sound", cue.snd, sounds, sounds.Select(Title).ToArray(), "A short UI sound (a draft file until the final sounds).");
                    // - under the value column, with the row it demonstrates
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        GUILayout.Space(EditorGUIUtility.labelWidth);
                        if (GUILayout.Button(new GUIContent("Try it", "Plays its sound (and its haptic on a phone)"), GUILayout.ExpandWidth(false)))
                            TryCue(cue);
                    }
                }
            }
        }

        // The cue's demo: in Play Mode through the app's own service; in Edit Mode its clip through the Editor's preview player
        private static void TryCue(UiCue cue)
        {
            if (Application.isPlaying)
            {
                UiCueService.Play(cue.id);
                return;
            }
            var clip = cue.snd == UiCueRule.NoSound ? null : UiCueService.ClipOf(cue.snd);
            if (clip == null) return;
            var play = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil")?.GetMethod("PlayPreviewClip",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public, null, new[] { typeof(AudioClip), typeof(int), typeof(bool) }, null);
            play?.Invoke(null, new object[] { clip, 0, false });
        }

        // ---- 1.3.1 Actions (a view) ----

        [EditorPart("ap:acts")]
        private void DrawActionsPart() => _showActions = DrawFramedFoldout(ref _showActions, () =>
        {
            var registry = AppActions.Build();
            EditorGUILayout.LabelField("Every action the app's lists can offer, registered by its feature at start. Read only: a list picks from them.",
                EditorStyles.wordWrappedMiniLabel);
            foreach (var a in registry.All)
                EditorGUILayout.LabelField(a.Name, "icon " + a.Icon + " . fits " + (a.Scopes.Count == 0 ? "every list" : string.Join(", ", a.Scopes))
                    + (a.Role != ActionRole.None ? " . " + a.Role : "") + " . used in: no list yet", EditorStyles.wordWrappedMiniLabel);
            foreach (string problem in registry.Problems()) EditorGUILayout.HelpBox(problem, MessageType.Warning);
        }, "Actions", FoldoutDefaultColor);
    }
}
