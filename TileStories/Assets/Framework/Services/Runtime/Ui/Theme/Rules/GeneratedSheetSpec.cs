// One declaration of a generated rule: the token's name, its value as USS writes it, its value as the Lab's CSS writes it (the
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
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

    public sealed class SheetRule
    {
        public readonly string Selector;
        public readonly List<SheetDeclaration> Declarations = new List<SheetDeclaration>();

        public SheetRule(string selector) => Selector = selector;
    }

    public static class GeneratedSheetSpec
    {
        public const string ReduceCutClass = "ts-reduce-cut";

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

        public static readonly string[] BodyFontTokens = { "--ts-font-body", "--ts-font-body-halo" };
        public const string BodyMediumFontToken = "--ts-font-body-medium";
        public const string MediumClass = "ts-type--medium";
        public static readonly string[] UnityOnlyDeclarations = { BodyMediumFontToken };
        public static readonly string[] DisplayFontTokens = { "--ts-font-display", "--ts-font-display-halo", "--ts-font-numerals" };

        public static string Root(ThemeTable table) => ".ts-app.ts-theme-" + table.Key;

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
        public const double EntryTitleCompact = 0.85;
        public const string EntryBody = "--ts-entry-body", EntryNote = "--ts-entry-note", EntryEyebrow = "--ts-entry-eyebrow";
        public const string EntryHello = "--ts-entry-hello", EntryLine = "--ts-entry-line", EntryFigure = "--ts-entry-figure";
        public const double EntryHelloSize = 40, EntryFigureSize = 180, EntryFigureCompactThumbs = 1.5;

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

        public static readonly string[] MaterialClassPrefixes = { "ts-glass-", "ts-touch-", "ts-frames-" };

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

        public static string Uss(string value, TokenKind kind)
        {
            if (ThemeTableRule.RefOf(value) != null) return "var(" + value + ")";
            if (kind == TokenKind.Colours) return ColourText(value);
            return value ?? "";
        }

        public static string Css(string value, TokenKind kind)
        {
            if (ThemeTableRule.RefOf(value) != null) return "var(" + value + ")";
            if (kind == TokenKind.Colours) return ColourText(value);
            if (kind == TokenKind.Easings) return EaseCurves.TryGetValue(value ?? "", out var c) ? c : value ?? "";
            return value ?? "";
        }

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
