// The kit-use guards' rules: what runtime C# and the UI's sheets must not hold.
// Each guard counts its hits per file; KitUseGuardTests holds the counts to KitUseAllowances (a ratchet: a file may only go down).
//   G-L  raw Label / Button / Toggle / TextField built in place of the kit's parts (files that use UnityEngine.UIElements only); the
//        kit too (K3a: its words are TsText), except the Field's own TextField (TsField is the kit's one text input).
//   G-C  a look set from C# outside the kit (`.style.<colour, border, radius, font, opacity, scale, outline, shadow> =`) and
//        rich-text colour, alpha or bold built in a C# string.
//   G-P  a painter (generateVisualContent / Painter2D) outside the kit and LookKit.
//   G-H  a head built outside the Top bar (TsTopBar): in domain C#, a class name that ends in head, header, top, top-bar or band (a
//        heuristic); in the kit, a part with a head or top-row class that makes its own close, back or down control (TsTopBar owns them).
//   G-I  an icon outside TsIcon (K8, AT-185): (a) the old card sets' names (CardIcons, VectorGlyph); (b) TsIcon("chev"|"up"|"down"|"next"|
//        "prev"|"back"), a control's chevron (TsChevron); (c) a string or char literal that is one symbol glyph (an arrow, a shape, a
//        dingbat, an emoji: words keep their glyphs, a lone one is an icon); (d) a picture set from C# on an icon-named element (TsIcon
//        Sprite holds author art); (f) a literal kit icon name UiIcons does not draw. Sheet side, (e): a background-image under an icon or
//        glyph selector outside the kit's Icons (IconPictureLines).
//   G-K  a colour the kit writes from C# (`style.<color, backgroundColor, tint, border colour> =` in Ui/, U-CL K10, KIT-20): a look is
//        a modifier class and a var() in the part's sheet; what stays (a colour computed per role, per data, an alpha USS cannot
//        multiply) is allowed by name with its reason, owned by the A5 design pass.
//   G-T  a look number in the kit's C# (the App tab's Ui/ and LookKit), v2 (U-CL K9b): every number literal in a const or static readonly
//        declaration (a value, an array, a table built with new), a painter's lineWidth set to a literal, a colour literal (new Color(..),
//        Color32, Color.white / black, in a declaration too) and a literal fallback after a theme read (TryPixels(..) ? v : 2f). A 0 fallback is
//        exempt (U-CL K9b Q1, accepted): it is C2-3's "draws nothing" path, not a look value. A number that is shape,
//        behaviour or a11y, not look (a curve's kappa, a tap's slop), is kept by name with its reason in KitUseAllowances.KeptNumbers.
// Read: every runtime C# file of the Framework and the apps (and LookKit, read by G-T alone); never tests, Editor code, Dev galleries or DevTools (D-1: dev-only
// tools are exempt from the kit rule).
// Type lines (K3a, AT-149): a sheet of the App tab's UI sets no size, weight, style, cut or spacing of text; Type.uss alone does
// (TsText roles and options). A rule on Unity's own inner parts (a .unity- selector, the Field's input) is outside the rule.
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    public static class KitUseGuardSpec
    {
        public const string Ui = "Assets/Framework/Services/Runtime/Ui/";
        public const string Kit = Ui + "Components/";
        public const string LookKit = "Assets/Framework/Services/LookKit/";

        public static readonly string[] Guards = { "G-L", "G-C", "G-P", "G-H", "G-I", "G-K", "G-T" };

        private static readonly Regex RawControl = new(
            @"\bnew\s+(?:UnityEngine\.UIElements\.)?(?:Label|Button|Toggle|TextField)\s*[({]|(?<![\w.])(?:Label|Button|Toggle|TextField)\s+_?\w+\s*=\s*new\s*\(");
        private static readonly Regex LookStyle = new(
            @"\.style\.(?:color|backgroundColor|backgroundImage|unityBackgroundImageTintColor|border(?:Top|Right|Bottom|Left)?(?:Color|Width)|border(?:Top|Bottom)(?:Left|Right)Radius|unityFont\w*|fontSize|unityFontStyleAndWeight|opacity|scale|unityTextOutline\w*|textShadow|letterSpacing)\s*=(?!=)");
        private static readonly Regex KitColour = new(
            @"(?<![\w])style\.(?:color|backgroundColor|unityBackgroundImageTintColor|border(?:Top|Right|Bottom|Left)?Color)\s*=(?!=)");
        private static readonly Regex RichText = new(@"<(?:color|alpha|b)[=>]");
        private static readonly Regex Painter = new(@"\bgenerateVisualContent\b|\bPainter2D\b");
        private static readonly Regex HeadClass = new(@"""[a-z0-9_-]*(?:__|-)(?:head|header|top|topbar|top-bar|band)""");
        private static readonly Regex KitHeadClass = new(@"""[a-z0-9_-]*(?:__|-)(?:head|header|top-row)""");
        private static readonly Regex HeadControl = new(@"new\s+TsIconButton\(\s*""(?:close|back|down)""|TsChevron\.(?:Left|Down)\s*,\s*TsChevron\.Primary");
        public const string TopBarOwner = Kit + "Page/TsTopBar.cs";
        public const string FieldOwner = Kit + "Fields/TsField.cs";
        public const string TypeOwner = Kit + "Type/Type.uss";
        private static readonly Regex TypeLine = new(@"(?<![\w-])(?:font-size|-unity-font-style|-unity-font|-unity-font-definition|text-overflow|letter-spacing)\s*:");
        private static readonly Regex Rule = new(@"([^{}]*)\{([^{}]*)\}");
        private static readonly Regex Icon = new(@"\bCardIcons\b|\bVectorGlyph\b|new\s+TsIcon\(\s*""(?:chev|up|down|next|prev|back)""\s*\)");
        private static readonly Regex LoneGlyph = new(
            @"""(?:[\u2190-\u21FF\u2300-\u23FF\u25A0-\u27BF\u2B00-\u2BFF\u2039\u203A]|\uD83C[\uDF00-\uDFFF]|\uD83D[\uDC00-\uDEFF]|\uD83E[\uDD00-\uDDFF])\uFE0F?""|'[\u2190-\u21FF\u2300-\u23FF\u25A0-\u27BF\u2B00-\u2BFF\u2039\u203A]'");
        private static readonly Regex IconPicture = new(@"\w*[Ii]con\w*\.style\.backgroundImage\s*=(?!=)");
        private static readonly Regex IconName = new(@"(?:new\s+TsIcon\(|new\s+TsIconButton\(|CardIconKeys\.Glyph\()\s*""([^""]+)""");
        private static readonly Regex PictureLine = new(@"(?<![\w-])background-image\s*:");
        private static readonly Regex IconSelector = new(@"(?:icon|glyph)", RegexOptions.IgnoreCase);
        public const string IconsOwner = Kit + "Icons/";
        private static readonly Regex Declaration = new(@"\b(?:const|static\s+readonly)\s+[^;={}]*?\b(\w+)\s*=[^;]*;");
        private static readonly Regex Number = new(@"(?<![\w.])(?:\d+\.?\d*|\.\d+)(?:[eE][+-]?\d+)?[fFdDmM]?(?![\w.])");
        private static readonly Regex StringLiteral = new(@"@""(?:[^""]|"""")*""|""(?:[^""\\\n]|\\.)*""|'(?:[^'\\\n]|\\u[0-9a-fA-F]{4}|\\.)'");
        private static readonly Regex LineWidth = new(@"\blineWidth\s*=\s*-?(?:\d|\.\d)");
        private static readonly Regex ColourLiteral = new(@"\bnew\s+Color(?:32)?\s*\(\s*-?(?:\d|\.\d)|\bColor\.(?:white|black)\b");
        private static readonly Regex NamedColour = new(@"\bColor\.(?:white|black)\b");
        private static readonly Regex ReadFallback = new(@"\bTry(?:Pixels|Number|Colour|Easing|Shadow|Stops|GetValue|Resolve\w*)\s*\([^;]*?\?[^;:]*:\s*-?(?!0*\.?0*[fFdD]?(?![\w.]))(?:\d|\.\d)");

        // G-T v2: one file's look numbers (comments and strings never count; a kept name's declaration never counts)
        public static int LookNumbers(string path, string code)
        {
            string p = (path ?? "").Replace('\\', '/');
            code = StringLiteral.Replace(code, "\"\"");
            var kept = KitUseAllowances.KeptNumbers.TryGetValue(p, out var names) ? names : null;
            int n = 0;
            code = Declaration.Replace(code, m =>
            {
                if (kept == null || !kept.ContainsKey(m.Groups[1].Value))
                {
                    string value = m.Value.Substring(m.Value.IndexOf('=') + 1);
                    n += Number.Matches(value).Count + NamedColour.Matches(value).Count;
                }
                return "";
            });
            return n + LineWidth.Matches(code).Count + ColourLiteral.Matches(code).Count + ReadFallback.Matches(code).Count;
        }

        // A runtime C# file the guards read (D-1: Dev and DevTools exempt)
        public static bool Scanned(string path)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (!p.EndsWith(".cs")) return false;
            if (p.Contains("/Generated/") || p.Contains("/Tests/") || p.Contains("/Editor/") || p.Contains("/TestKit/") || p.Contains("/DevTools/") || p.Contains("/Dev/")) return false;
            return p.Contains("/Runtime/") || p.StartsWith("Assets/Apps/") || p.StartsWith(LookKit);
        }

        // One guard's hits in one file (0 where the guard does not read that file); comments never count
        public static int Count(string guard, string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            string code = LiteralGuardSpec.StripComments(text ?? "", true);
            bool ui = p.StartsWith(Ui);
            if (p.StartsWith(LookKit) && guard != "G-T") return 0;
            switch (guard)
            {
                case "G-L": return code.Contains("UnityEngine.UIElements") ? RawControl.Matches(code).Cast<Match>().Count(m => p != FieldOwner || !m.Value.Contains("TextField")) : 0;
                case "G-C": return ui ? 0 : LookStyle.Matches(code).Count + RichText.Matches(code).Count;
                case "G-P": return ui || p.StartsWith(LookKit) ? 0 : Painter.Matches(code).Count;
                case "G-H": return !ui ? HeadClass.Matches(code).Count : p == TopBarOwner || !KitHeadClass.IsMatch(code) ? 0 : HeadControl.Matches(code).Count;
                case "G-I": return p.Contains("/Icons/") ? 0 : Icon.Matches(code).Count + LoneGlyph.Matches(code).Count + IconPicture.Matches(code).Count
                    + IconName.Matches(code).Cast<Match>().Count(m => UiIcons.Of(m.Groups[1].Value) == "");
                case "G-K": return ui ? KitColour.Matches(code).Count : 0;
                case "G-T": return ui || p.StartsWith(LookKit) ? LookNumbers(p, code) : 0;
                default: throw new KeyNotFoundException(guard);
            }
        }

        // G-I, sheet side (e): the pictures painted under an icon or glyph selector in one sheet (0 in the kit's Icons); comments never count
        public static int IconPictureLines(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (!p.EndsWith(".uss") || p.StartsWith(IconsOwner)) return 0;
            string sheet = Regex.Replace(text ?? "", @"/\*.*?\*/", "", RegexOptions.Singleline);
            return Rule.Matches(sheet).Cast<Match>().Where(r => IconSelector.IsMatch(r.Groups[1].Value)).Sum(r => PictureLine.Matches(r.Groups[2].Value).Count);
        }

        // The type lines in one UI sheet (0 for Type.uss, the theme's own sheets and a sheet outside the App tab's UI); comments never count
        public static int TypeLines(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (!p.StartsWith(Ui) || !p.EndsWith(".uss") || p == TypeOwner || p.StartsWith(Ui + "Theme/")) return 0;
            string sheet = Regex.Replace(text ?? "", @"/\*.*?\*/", "", RegexOptions.Singleline);
            return Rule.Matches(sheet).Cast<Match>().Where(r => !r.Groups[1].Value.Contains(".unity-")).Sum(r => TypeLine.Matches(r.Groups[2].Value).Count);
        }
    }
}
