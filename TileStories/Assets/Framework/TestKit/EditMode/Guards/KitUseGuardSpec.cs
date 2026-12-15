// The kit-use guards' rules: what runtime C# and the UI's sheets must not hold.
// Each guard counts its hits per file; KitUseGuardTests holds the counts to KitUseAllowances (a ratchet: a file may only go down).
//   G-L  raw Label / Button / Toggle / TextField built in place of the kit's parts (files that use UnityEngine.UIElements only); the
//        kit too (K3a: its words are TsText), except the Field's own TextField (TsField is the kit's one text input).
//   G-C  a look set from C# outside the kit (`.style.<colour, border, radius, font, opacity, scale, outline, shadow> =`) and
//        rich-text colour, alpha or bold built in a C# string.
//   G-P  a painter (generateVisualContent / Painter2D) outside the kit and LookKit.
//   G-H  a head built outside the Top bar (TsTopBar): in domain C#, a class name that ends in head, header, top, top-bar or band (a
//        heuristic); in the kit, a part with a head or top-row class that makes its own close, back or down control (TsTopBar owns them).
//   G-I  an icon outside TsIcon: CardIcons, VectorGlyph, or TsIcon("chev"|"up"|"next"|"back") used as a control.
//   G-T  a numeric look constant in the kit's C# (const / static readonly float, int or double).
// Read: every runtime C# file of the Framework and the apps; never tests, Editor code, Dev galleries or DevTools (D-1: dev-only
// tools are exempt from the kit rule).
// Type lines (K3a, AT-149): a sheet of the App tab's UI sets no size, weight, style, cut or spacing of text; Type.uss alone does
// (TsText roles and options). A rule on Unity's own inner parts (a .unity- selector, the Field's input) is outside the rule.
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TileStories.Editor.Tests
{
    public static class KitUseGuardSpec
    {
        public const string Ui = "Assets/Framework/Services/Runtime/Ui/";
        public const string Kit = Ui + "Components/";
        public const string LookKit = "Assets/Framework/Services/LookKit/";

        public static readonly string[] Guards = { "G-L", "G-C", "G-P", "G-H", "G-I", "G-T" };

        private static readonly Regex RawControl = new(
            @"\bnew\s+(?:UnityEngine\.UIElements\.)?(?:Label|Button|Toggle|TextField)\s*[({]|(?<![\w.])(?:Label|Button|Toggle|TextField)\s+_?\w+\s*=\s*new\s*\(");
        private static readonly Regex LookStyle = new(
            @"\.style\.(?:color|backgroundColor|backgroundImage|unityBackgroundImageTintColor|border(?:Top|Right|Bottom|Left)?(?:Color|Width)|border(?:Top|Bottom)(?:Left|Right)Radius|unityFont\w*|fontSize|unityFontStyleAndWeight|opacity|scale|unityTextOutline\w*|textShadow|letterSpacing)\s*=(?!=)");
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
        private static readonly Regex Icon = new(@"\bCardIcons\.|\bVectorGlyph\b|new\s+TsIcon\(\s*""(?:chev|up|next|back)""\s*\)");
        private static readonly Regex Constant = new(@"\b(?:const|static\s+readonly)\s+(?:float|int|double)\s+\w+\s*=\s*-?\d");

        // A runtime C# file the guards read (D-1: Dev and DevTools exempt)
        public static bool Scanned(string path)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (!p.EndsWith(".cs")) return false;
            if (p.Contains("/Generated/") || p.Contains("/Tests/") || p.Contains("/Editor/") || p.Contains("/TestKit/") || p.Contains("/DevTools/") || p.Contains("/Dev/")) return false;
            return p.Contains("/Runtime/") || p.StartsWith("Assets/Apps/");
        }

        // One guard's hits in one file (0 where the guard does not read that file); comments never count
        public static int Count(string guard, string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            string code = LiteralGuardSpec.StripComments(text ?? "", true);
            bool ui = p.StartsWith(Ui);
            switch (guard)
            {
                case "G-L": return code.Contains("UnityEngine.UIElements") ? RawControl.Matches(code).Cast<Match>().Count(m => p != FieldOwner || !m.Value.Contains("TextField")) : 0;
                case "G-C": return ui ? 0 : LookStyle.Matches(code).Count + RichText.Matches(code).Count;
                case "G-P": return ui || p.StartsWith(LookKit) ? 0 : Painter.Matches(code).Count;
                case "G-H": return !ui ? HeadClass.Matches(code).Count : p == TopBarOwner || !KitHeadClass.IsMatch(code) ? 0 : HeadControl.Matches(code).Count;
                case "G-I": return p.Contains("/Icons/") || p.EndsWith("/CardIcons.cs") ? 0 : Icon.Matches(code).Count;
                case "G-T": return ui ? Constant.Matches(code).Count : 0;
                default: throw new KeyNotFoundException(guard);
            }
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
