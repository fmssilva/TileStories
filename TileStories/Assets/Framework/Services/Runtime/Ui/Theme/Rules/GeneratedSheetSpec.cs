using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // One declaration of a generated rule: the token's name, its value as USS writes it, its value as the Lab's CSS writes it (the
    // parity check), its kind (null: a font key or the text step), and whether the sheet writes it at all
    public readonly struct SheetDeclaration
    {
        public readonly string Name;
        public readonly string Uss;
        public readonly string Css;
        public readonly TokenKind? Kind;
        public readonly bool InUss;

        public SheetDeclaration(string name, string uss, string css, TokenKind? kind, bool inUss)
        {
            Name = name;
            Uss = uss;
            Css = css;
            Kind = kind;
            InUss = inUss;
        }
    }

    // One rule of the generated sheet: its selector (root classes only) and its declarations in order
    public sealed class SheetRule
    {
        public readonly string Selector;
        public readonly List<SheetDeclaration> Declarations = new List<SheetDeclaration>();

        public SheetRule(string selector) => Selector = selector;
    }

    // The ONE generated sheet (M2 step 0 #2, decision 1: one sheet, the looks are root classes, so knob combinations never multiply
    // sheets and no PanelSettings swap rebuilds the UI). Which root classes it writes, in which order, with which tokens: the Lab's
    // core/theme.js applyTokens, themeTextRules and themeClasses, and services/motion.js's cut rule. ThemeUssGenerator writes these
    // rules (its value forms, notes and font urls are its own); ThemeController sets RootClasses on every app root. In order:
    //   0. .ts-app.ts-theme-<key> {every style's palette} (a role names its own style's colours, whatever the style shown);
    //   1. each mode: .ts-app.ts-theme-<key>.ts-mode-<m> {the shared values}, then the same selector {the mode's values};
    //   2. .ts-app.ts-theme-<key> {the card-level metrics}, then its font rule (the type's keys);
    //   3. each knob in ThemeTable.KnobOrder, then each light state (StateOrder: sun), each option: .ts-<knob>-<option> {its shared values}, .ts-<knob>-<option>.ts-mode-<m>
    //      {its mode's}, and its font rule when it lays a face (Balloons' Fredoka); the "style" knob's options are the catalogue's styles
    //      (.ts-style-glass); an option of one style adds .ts-style-<s>;
    //   3b. each style that draws glass, each mode: .ts-style-<s>.ts-mode-<m> {--ts-glass-over, --ts-glass-read, --ts-glass-tab}, then the same
    //      .ts-sun-bright {Bright light's floor} (GlassRule);
    //   4. the cut set: .ts-motion-reduced.ts-reduce-cut {every duration 0 s} (Unity: always written, the root carries ts-reduce-cut
    //      when Under Reduce Motion is Cuts; the Lab writes it only then);
    //   5. each text step: .ts-text-<t> {--ts-text-step}, and when the step is not 1 every --ts-size-* of the shared values times it,
    //      then .ts-style-<s>.ts-text-<t> {each style's own sizes times it} (USS has no calc(): precomputed);
    //   5b. per step, each format whose title / body factors are not 1: .ts-fmt-<id>.ts-text-<t> {every --ts-size-* x step x its factor},
    //      then the same per style (LY-03);
    //   6. each format (FormatRules; a table with formats: the ThemeAsset's): .ts-fmt-<id> {its lengths, --ts-fmt-type}, then per style,
    //      display voice and text step the entry pages' sizes (--ts-entry-title, -display, -lede, -caption: the Lab's
    //      calc(size * --ts-fmt-type), precomputed).
    // An empty rule is not written. Lab-only tokens (a shadow's geometry, the layers), the shadows and the gradient are declared
    // (InUss false) so the parity check sees them, but the sheet never writes them: Unity builds those as tinted sprites and C#.
    public static class GeneratedSheetSpec
    {
        public const string ReduceCutClass = "ts-reduce-cut";

        // UI Toolkit's easing keywords as the Lab's CSS curves (the Lab's THEME_EASE): USS writes the keyword itself
        public static readonly IReadOnlyDictionary<string, string> EaseCurves = new Dictionary<string, string>
        {
            ["ease-out-cubic"] = "cubic-bezier(.33,1,.68,1)",
            ["ease-in-out-cubic"] = "cubic-bezier(.65,0,.35,1)",
            ["ease-out-back"] = "cubic-bezier(.34,1.56,.64,1)",
            ["ease-out-circ"] = "cubic-bezier(0,.55,.45,1)",
            ["ease-in-cubic"] = "cubic-bezier(.32,0,.67,0)",
            ["ease-out-elastic"] = "linear(0,.22 6%,.73 13%,1.12 21%,1.18 25%,1.1 31%,.97 39%,.95 44%,1 55%,1.01 65%,1)",
            ["ease-out-bounce"] = "linear(0,.06 4%,.25 9%,.56 14%,1 20%,.81 26%,.75 29%,.81 32%,1 38%,.94 43%,.92 45%,.94 48%,1 53%,.98 60%,1)",
            ["linear"] = "linear",
            ["ease"] = "ease",
            ["ease-in"] = "ease-in",
            ["ease-out"] = "ease-out",
            ["ease-in-out"] = "ease-in-out",
        };

        // The font tokens a font rule writes from a type's keys (body first, then display), each a font key the generator turns into
        // its asset's url (the halo twins: the outlined atlases)
        public static readonly string[] BodyFontTokens = { "--ts-font-body", "--ts-font-body-halo" };
        public const string BodyMediumFontToken = "--ts-font-body-medium";
        public const string MediumClass = "ts-type--medium";
        // Declarations only Unity writes, for good: USS picks a weight by its font asset, where the Lab's CSS sets font-weight 500 on the
        // body face (AT-87, the bar's Medium labels); the Lab's sheet never holds them
        public static readonly string[] UnityOnlyDeclarations = { BodyMediumFontToken };
        public static readonly string[] DisplayFontTokens = { "--ts-font-display", "--ts-font-display-halo", "--ts-font-numerals" };

        public static string Root(ThemeTable table) => ".ts-app.ts-theme-" + table.Key;

        // Every rule of the sheet, in order. fontKnown: a font key the font library holds (an unknown key writes no font token)
        public static List<SheetRule> Rules(ThemeTable table, Func<string, bool> fontKnown = null)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            fontKnown = fontKnown ?? (k => !string.IsNullOrEmpty(k));
            string root = Root(table);
            var rules = new List<SheetRule>();
            void Add(SheetRule r)
            {
                if (r.Declarations.Count > 0) rules.Add(r);
            }
            var palette = new TokenSet();
            foreach (var st in table.StyleDefs) foreach (var t in st.Palette.All) palette.Add(t);
            Add(Tokens(root, palette));
            foreach (var m in table.Modes)
            {
                Add(Tokens(root + ".ts-mode-" + m.Key, table.Shared));
                Add(Tokens(root + ".ts-mode-" + m.Key, m.Tokens));
            }
            Add(Tokens(root, table.Card));
            Add(Font(root, table.Type, fontKnown));
            foreach (var k in ThemeTable.KnobOrder.Concat(ThemeTable.StateOrder))
                foreach (var o in table.Options(k))
                {
                    string s = root + ".ts-" + k + "-" + o.Option + (o.Style != "" ? ".ts-style-" + o.Style : "");
                    Add(Tokens(s, o.Shared));
                    foreach (var m in o.Modes) Add(Tokens(s + ".ts-mode-" + m.Key, m.Tokens));
                    if (o.Type != null) Add(Font(s, o.Type, fontKnown));
                }
            foreach (var st in table.StyleDefs)
                foreach (var m in table.Modes)
                {
                    var g = GlassRule.At(table, st.Option, m.Key);
                    if (g == null) continue;
                    string sel = root + ".ts-style-" + st.Option + ".ts-mode-" + m.Key;
                    Add(Glass(sel, g.Css));
                    Add(Glass(sel + ".ts-sun-bright", g.Bright));
                }
            var cut = table.Option("motion", "reduced")?.Cut;
            if (cut != null) Add(Tokens(root + ".ts-motion-reduced." + ReduceCutClass, cut));
            foreach (var step in TextStepRule.Steps)
            {
                string sel = root + ".ts-text-" + step.Key;
                var r = new SheetRule(sel);
                string f = ThemeTableRule.Number(step.Value);
                r.Declarations.Add(new SheetDeclaration("--ts-text-step", f, f, null, true));
                Add(r);
                if (step.Value != 1)
                {
                    Add(Sizes(sel, table.Shared, step.Value));
                    foreach (var o in table.Options("style"))
                        Add(Sizes(root + ".ts-style-" + o.Option + ".ts-text-" + step.Key, o.Shared, step.Value));
                }
                // - LY-03 (the Lab's themeTextRules, round L3e): a format's title and body factors over the step, app-wide (a phone's are 1:
                //   no rule)
                foreach (var fmt in table.Formats)
                {
                    if (!ScreenFormatRule.ScalesSizes(fmt)) continue;
                    string fs = FormatClassPrefix + fmt.format + ".ts-text-" + step.Key;
                    Add(Sizes(root + fs, table.Shared, step.Value, fmt));
                    foreach (var o in table.Options("style"))
                        Add(Sizes(root + ".ts-style-" + o.Option + fs, o.Shared, step.Value, fmt));
                }
            }
            rules.AddRange(FormatRules(table));
            return rules;
        }

        public const string FormatClassPrefix = ".ts-fmt-";
        public const string DisplayRole = "--ts-display-size";
        public const string EntryTitle = "--ts-entry-title", EntryDisplay = "--ts-entry-display", EntryLede = "--ts-entry-lede", EntryCaption = "--ts-entry-caption";
        // Start's title on a landscape phone (the Lab's start.css: the display size x .85, the height is the scarce side)
        public const double EntryTitleCompact = 0.85;
        // The first pages and the consent (the Lab's present.css, feedback.css): a page's lines and marks (body, note, eyebrow, each x
        // --ts-fmt-type), Hello's title (40 px x the text step x the type) and its line (the lede, half the step), the figure's box
        // (180 px x the type; a landscape phone: 1.5 thumbs)
        public const string EntryBody = "--ts-entry-body", EntryNote = "--ts-entry-note", EntryEyebrow = "--ts-entry-eyebrow";
        public const string EntryHello = "--ts-entry-hello", EntryLine = "--ts-entry-line", EntryFigure = "--ts-entry-figure";
        public const double EntryHelloSize = 40, EntryFigureSize = 180, EntryFigureCompactThumbs = 1.5;

        // The formats' rules (the Lab's core/theme.js formatClasses and D.theme.formats; screen/start.css's calc(size * --ts-fmt-type)):
        // each format's tokens on its class, then the entry pages' four sizes for every style, display voice (the knob options that
        // set --ts-display-size), format and text step, each resolved as the look resolves it and scaled by the format
        public static List<SheetRule> FormatRules(ThemeTable table)
        {
            var rules = new List<SheetRule>();
            if (table.Formats.Count == 0) return rules;
            string root = Root(table);
            foreach (var f in table.Formats)
            {
                var r = new SheetRule(root + FormatClassPrefix + f.format);
                foreach (var t in f.lengths) r.Declarations.Add(new SheetDeclaration(t.name, t.value, t.value, TokenKind.Lengths, true));
                foreach (var t in f.numbers) r.Declarations.Add(new SheetDeclaration(t.name, t.value, t.value, TokenKind.Numbers, true));
                rules.Add(r);
            }
            string voiceKnob = ThemeTable.KnobOrder.FirstOrDefault(k => k != "style" && table.Options(k).Any(o => o.Shared.Find(DisplayRole) != null));
            var voices = voiceKnob != null ? table.Options(voiceKnob).Select(o => o.Option).ToList() : new List<string> { "" };
            foreach (string style in table.Styles)
            foreach (string voice in voices)
            foreach (var f in table.Formats)
            foreach (var step in TextStepRule.Steps)
            {
                var picks = new Dictionary<string, string> { ["style"] = style };
                if (voice != "") picks[voiceKnob] = voice;
                var look = ThemeTableRule.Resolve(table, table.DefaultMode, picks, step.Key);
                string sel = root + ".ts-style-" + style + (voice != "" ? ".ts-" + voiceKnob + "-" + voice : "") + FormatClassPrefix + f.format + ".ts-text-" + step.Key;
                var r = new SheetRule(sel);
                void Size(string name, string from, double times)
                {
                    string v = look[from];
                    if (string.IsNullOrEmpty(v)) return;
                    string px = ThemeTableRule.Number(Math.Floor(ThemeTableRule.Leading(v) * times * 10 + 0.5) / 10) + "px";
                    r.Declarations.Add(new SheetDeclaration(name, px, px, TokenKind.Lengths, true));
                }
                void Px(string name, double value)
                {
                    string px = ThemeTableRule.Number(Math.Floor(value * 10 + 0.5) / 10) + "px";
                    r.Declarations.Add(new SheetDeclaration(name, px, px, TokenKind.Lengths, true));
                }
                double k = ScreenFormatRule.TypeScale(f);
                Size(EntryTitle, DisplayRole, f.land && !f.wide ? EntryTitleCompact : k);
                Size(EntryDisplay, "--ts-size-display", k);
                Size(EntryLede, "--ts-size-lede", k);
                Size(EntryCaption, "--ts-size-caption", (1 + k) / 2);
                Size(EntryBody, "--ts-size-body", k);
                Size(EntryNote, "--ts-size-caption", k);
                Size(EntryEyebrow, "--ts-size-eyebrow", k);
                Px(EntryHello, EntryHelloSize * step.Value * k);
                Size(EntryLine, "--ts-size-lede", (1 + k) / 2);
                if (f.land && !f.wide) Size(EntryFigure, "--ts-thumb-size", EntryFigureCompactThumbs);
                else Px(EntryFigure, EntryFigureSize * k);
                if (r.Declarations.Count > 0) rules.Add(r);
            }
            return rules;
        }

        // The classes one app root carries (the Lab's themeClasses; ThemeController.Apply): the app, the theme, the mode, one per
        // knob (the motion's is the resolved level, never the pick alone), the light state (sun: normal or bright), the text step, and ts-reduce-cut when Under Reduce Motion
        // is Cuts; the screen's format classes (ScreenFormatRule.Classes) when a format is set. A mode, knob or step change swaps one class;
        // nothing is rebuilt.
        public static List<string> RootClasses(ThemeTable table, string mode, IReadOnlyDictionary<string, string> picks, MotionLevel motion,
            string text, bool reduceCut, string sun = "normal", IReadOnlyList<string> format = null)
        {
            var c = new List<string> { "ts-app", "ts-theme-" + table.Key, "ts-mode-" + mode };
            foreach (var k in ThemeTable.KnobOrder)
            {
                string v = k == "motion" ? LevelName(motion) : picks != null && picks.TryGetValue(k, out var p) ? p : "";
                c.Add("ts-" + k + "-" + v);
            }
            foreach (var s in ThemeTable.StateOrder) c.Add("ts-" + s + "-" + (sun == "bright" ? "bright" : "normal"));
            c.Add("ts-text-" + TextStepRule.TextOf(text));
            if (format != null) c.AddRange(format);
            c.AddRange(MaterialClasses(table, picks != null && picks.TryGetValue("style", out var style) ? style : "", mode));
            if (reduceCut) c.Add(ReduceCutClass);
            return c;
        }

        // The families of the material classes: a root drops them all before laying the new style's (a style may carry none)
        public static readonly string[] MaterialClassPrefixes = { "ts-glass-", "ts-touch-", "ts-frames-" };

        // The classes of the material a style wears (the Lab's themeGlassClasses and themeTouchClasses): Glass's options where the style
        // draws glass (ts-glass-vol, -cloud, -drift), Balloon's fun touches (ts-touch-tape, -post, -catdot) and its drawn frames
        // (ts-frames-gen: any outline but W's pieces); none for another material
        public static List<string> MaterialClasses(ThemeTable table, string style, string mode)
        {
            var c = new List<string>();
            var m = table?.MaterialOf(style);
            if (m == null) return c;
            if (m.Glass && GlassRule.Own(table, style, mode) != null)
            {
                if (m.Opt("volume") == "on") c.Add("ts-glass-vol");
                if (m.Opt("cloud") == "on") c.Add("ts-glass-cloud");
                if (m.Opt("cloud") == "on" && m.Opt("drift") == "on") c.Add("ts-glass-drift");
            }
            if (m.Opt("outline") != "" && m.Opt("outline") != "w") c.Add("ts-frames-gen");
            if (m.Opt("tape") == "on") c.Add("ts-touch-tape");
            if (m.Opt("post") == "selected") c.Add("ts-touch-post");
            if (m.Opt("catdot") == "on") c.Add("ts-touch-catdot");
            return c;
        }

        public static string LevelName(MotionLevel level) => level == MotionLevel.Calm ? "calm" : level == MotionLevel.Reduced ? "reduced" : "follow";

        // A value as USS writes it: a role as var(), a colour as rgb() / rgba(), an easing as its keyword, anything else as it is
        public static string Uss(string value, TokenKind kind)
        {
            if (ThemeTableRule.RefOf(value) != null) return "var(" + value + ")";
            if (kind == TokenKind.Colours) return ColourText(value);
            return value ?? "";
        }

        // A value as the Lab's CSS writes it (themeCss): the same, an easing as its curve
        public static string Css(string value, TokenKind kind)
        {
            if (ThemeTableRule.RefOf(value) != null) return "var(" + value + ")";
            if (kind == TokenKind.Colours) return ColourText(value);
            if (kind == TokenKind.Easings) return EaseCurves.TryGetValue(value ?? "", out var c) ? c : value ?? "";
            return value ?? "";
        }

        // What the sheet writes of a token: the ThemeAsset's kinds and the tints; never a Lab-only token, a shadow or a gradient
        public static bool InUss(TokenDef t) => !t.LabOnly && t.Kind != TokenKind.Shadows && t.Kind != TokenKind.Gradients;

        private static string ColourText(string value)
        {
            var c = ThemeTableRule.Rgba(value);
            if (c == null) return value ?? "";
            string rgb = (int)c[0] + ", " + (int)c[1] + ", " + (int)c[2];
            return c[3] >= 1 ? "rgb(" + rgb + ")" : "rgba(" + rgb + ", " + ThemeTableRule.Number(c[3]) + ")";
        }

        private static SheetRule Tokens(string selector, TokenSet set)
        {
            var r = new SheetRule(selector);
            if (set == null) return r;
            foreach (var t in set.InOrder())
                r.Declarations.Add(new SheetDeclaration(t.Name, Uss(t.Value, t.Kind), Css(t.Value, t.Kind), t.Kind, InUss(t)));
            return r;
        }

        // The derived glass's rule: the over-the-camera glass, the reading glass and the button tab's glass at one density
        private static SheetRule Glass(string selector, string css)
        {
            var r = new SheetRule(selector);
            foreach (var n in new[] { GlassRule.Over, GlassRule.Read, GlassRule.Tab })
                r.Declarations.Add(new SheetDeclaration(n, Uss(css, TokenKind.Colours), Css(css, TokenKind.Colours), TokenKind.Colours, true));
            return r;
        }

        // Every --ts-size-* of the set times the step (and, on a format, its title or body factor: ScreenFormatRule.SizeFactor)
        private static SheetRule Sizes(string selector, TokenSet set, double step, ScreenFormat format = null)
        {
            var r = new SheetRule(selector);
            foreach (var t in set.All.Where(t => t.Kind == TokenKind.Lengths && t.Name.StartsWith("--ts-size-")))
            {
                string v = ThemeTableRule.Stepped(t.Value, step * ScreenFormatRule.SizeFactor(format, t.Name));
                r.Declarations.Add(new SheetDeclaration(t.Name, v, v, TokenKind.Lengths, true));
            }
            return r;
        }

        private static SheetRule Font(string selector, ThemeTypeDef type, Func<string, bool> known)
        {
            var r = new SheetRule(selector);
            if (type == null) return r;
            if (type.BodyFont != "" && known(type.BodyFont))
                foreach (var n in BodyFontTokens) r.Declarations.Add(new SheetDeclaration(n, type.BodyFont, type.BodyFont, null, true));
            if (type.BodyMediumFont != "" && known(type.BodyMediumFont))
                r.Declarations.Add(new SheetDeclaration(BodyMediumFontToken, type.BodyMediumFont, type.BodyMediumFont, null, true));
            if (type.DisplayFont != "" && known(type.DisplayFont))
                foreach (var n in DisplayFontTokens) r.Declarations.Add(new SheetDeclaration(n, type.DisplayFont, type.DisplayFont, null, true));
            return r;
        }
    }
}
