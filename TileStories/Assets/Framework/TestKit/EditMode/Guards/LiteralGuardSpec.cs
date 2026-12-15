using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TileStories.Editor.Tests
{
    // What a file of the UI is checked as
    public enum GuardFileKind
    {
        Uss,
        CSharpView,
    }

    // One literal found: its line (1-based), the rule it broke and the text that broke it
    public sealed class LiteralHit
    {
        public readonly int Line;
        public readonly string Rule;
        public readonly string Text;

        public LiteralHit(int line, string rule, string text)
        {
            Line = line;
            Rule = rule;
            Text = text;
        }

        public override string ToString() => "line " + Line + ": " + Rule + " (" + Text + ")";
    }

    // A file's verdict against the ratchet: its hits, its allowance (legacy files only), and the result
    public enum RatchetVerdict
    {
        // no more literals than allowed (none for a new file)
        Pass,
        // more than allowed: the guard fails, naming each hit
        Fail,
        // fewer than allowed: passes, and the allowlist's number must come down to the new count
        Lower,
    }

    // UiKitGuardTests' rules (M2 step 0 #8; _6.0 §1 guards: "no literal colour, px or style.* in UI"): what a UI file must not hold.
    // A screen is built from kit views and .ts- classes; every colour, length and duration is a token.
    //   - USS (the kit's family sheets, every screen's): no hex, rgb(), rgba(), hsl() or named colour; no px but 0 and the 1 px hairline.
    //     The generated theme sheet is where the tokens are written: never scanned.
    //   - C# views: no `new Color(...)` / `Color32`, no `Color.white`-style constant, no ColorUtility parse, no `.style.x = <literal>`
    //     (a number, a string, a new Color or Length); a style set from a token or a computed value passes (UiMotion's stagger).
    //   - Comments never count; a C# string counts only through the rules above.
    // A ratchet allowlist holds today's legacy (197 hits at U-AT1, +160 from the files U-AT2's computed roots added: the card's
    // element sheet, the media page's tokens, the On tap panel, ...): a file may only go down. Plain C# (Regex): EditMode, no scene.
    public static class LiteralGuardSpec
    {
        public sealed class Pattern
        {
            public readonly string Rule;
            public readonly Regex Regex;

            public Pattern(string rule, string regex)
            {
                Rule = rule;
                Regex = new Regex(regex, RegexOptions.CultureInvariant);
            }
        }

        private const string NamedColours = "white|black|red|green|blue|yellow|cyan|magenta|gray|grey|orange|purple|pink|brown|navy|teal|gold|silver|transparent";

        public static readonly IReadOnlyList<Pattern> Uss = new[]
        {
            // in a declaration's value only (after its colon): a selector's #name is no colour
            new Pattern("a literal colour", @"(?<=:[^;{}]*)#(?:[0-9a-fA-F]{8}|[0-9a-fA-F]{6}|[0-9a-fA-F]{3,4})\b"),
            new Pattern("a literal colour", @"\b(?:rgba?|hsla?)\s*\("),
            new Pattern("a named colour", @"(?<![-\w])(?:color|background-color|border(?:-(?:top|right|bottom|left))?-color|-unity-background-image-tint-color|-unity-text-outline-color)\s*:\s*(?:" + NamedColours + @")\b"),
            new Pattern("a literal px", @"(?<![\w.])(?!(?:0|1)px\b)-?(?:\d+\.?\d*|\.\d+)px\b"),
        };

        public static readonly IReadOnlyList<Pattern> CSharp = new[]
        {
            new Pattern("a literal colour", @"\bnew\s+Color(?:32)?\s*\("),
            new Pattern("a literal colour", @"\bColor\.(?:" + NamedColours + @"|clear)\b(?!\s*\()"),
            new Pattern("a literal colour", @"\bColorUtility\.TryParseHtmlString\b"),
            new Pattern("a literal style value", @"\.style\.\w+\s*=(?!=)\s*(?:-?\d|""|new\s+(?:StyleColor|StyleLength|StyleFloat|Length|Color|Color32|StyleTranslate|StyleScale|Translate|Scale|Rotate)\b)"),
        };

        // The files the guard reads (paths with forward slashes, from Assets/), computed from the disk (GG5; source roots are never
        // hand-listed): every runtime sheet of the Framework and the apps, and every runtime C# file that builds UI (it uses
        // UnityEngine.UIElements) or sits in a UI folder (the kit's, a screen's); never the generated theme sheet, the tests, the Editor,
        // the dev harnesses or the Lab
        public static bool Scanned(string path, string text, out GuardFileKind kind)
        {
            kind = GuardFileKind.Uss;
            string p = (path ?? "").Replace('\\', '/');
            if (p.Contains("/Generated/") || p.Contains("/Tests/") || p.Contains("/Editor/") || p.Contains("/TestKit/") || p.Contains("/DevTools/") || p.Contains("/Dev/")) return false;
            bool runtime = p.Contains("/Runtime/") || p.StartsWith("Apps/") || p.Contains("/Apps/");
            if (!runtime) return false;
            if (p.EndsWith(".uss")) return true;
            if (!p.EndsWith(".cs")) return false;
            kind = GuardFileKind.CSharpView;
            return p.Contains("/Runtime/Ui/") || p.Contains("/Screen/") || (text ?? "").Contains("UnityEngine.UIElements");
        }

        // Every literal in a file's text, comments stripped (their lines kept, so line numbers stay true)
        public static List<LiteralHit> Check(string text, GuardFileKind kind)
        {
            var hits = new List<LiteralHit>();
            string clean = StripComments(text ?? "", kind == GuardFileKind.CSharpView);
            var lines = clean.Split('\n');
            var patterns = kind == GuardFileKind.Uss ? Uss : CSharp;
            for (int i = 0; i < lines.Length; i++)
                foreach (var pt in patterns)
                    foreach (Match m in pt.Regex.Matches(lines[i]))
                        hits.Add(new LiteralHit(i + 1, pt.Rule, m.Value.Trim()));
            return hits;
        }

        // The ratchet: a file's hits against its allowance (0 for a file not on the list)
        public static RatchetVerdict Verdict(int hits, int allowance) =>
            hits > allowance ? RatchetVerdict.Fail : hits < allowance ? RatchetVerdict.Lower : RatchetVerdict.Pass;

        // Comments blanked out with their newlines kept: /* */ in both, // in C# (a "//" inside a C# string is kept)
        public static string StripComments(string text, bool csharp)
        {
            var sb = new System.Text.StringBuilder(text.Length);
            bool block = false, line = false, str = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i], n = i + 1 < text.Length ? text[i + 1] : '\0';
                if (block)
                {
                    if (c == '*' && n == '/') { block = false; i++; sb.Append("  "); continue; }
                    sb.Append(c == '\n' ? '\n' : ' ');
                    continue;
                }
                if (line)
                {
                    if (c == '\n') { line = false; sb.Append('\n'); } else sb.Append(' ');
                    continue;
                }
                if (csharp && str)
                {
                    sb.Append(c);
                    if (c == '\\' && n != '\0') { sb.Append(n); i++; }
                    else if (c == '"') str = false;
                    continue;
                }
                if (c == '/' && n == '*') { block = true; i++; sb.Append("  "); continue; }
                if (csharp && c == '/' && n == '/') { line = true; i++; sb.Append("  "); continue; }
                if (csharp && c == '"') str = true;
                sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
