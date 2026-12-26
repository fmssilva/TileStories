// Kit-use guards per runtime file, held to KitUseAllowances.
// G-T look number in kit C#; type lines, K3a) per runtime file, held to KitUseAllowances; level owners and the demo: no face literal and G-W
// no line/rim/glint/halo literal (KIT-U2); element and component owners G-E no face or edge colour of their own (KIT-U3/U4A; U4B: a component's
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
            @"\bnew\s+(?:UnityEngine\.UIElements\.)?(?:Label|TextField)\s*[({]|(?<![\w.])(?:Label|TextField)\s+_?\w+\s*=\s*new\s*\(");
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

        public static bool Scanned(string path)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (!p.EndsWith(".cs")) return false;
            if (p.Contains("/Generated/") || p.Contains("/Tests/") || p.Contains("/Editor/") || p.Contains("/TestKit/") || p.Contains("/DevTools/") || p.Contains("/Dev/")) return false;
            return p.Contains("/Runtime/") || p.StartsWith("Assets/Apps/") || p.StartsWith(LookKit);
        }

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
                    + IconName.Matches(code).Cast<Match>().Count(m => !TsIcons.Resolves(m.Groups[1].Value));
                case "G-K": return ui ? KitColour.Matches(code).Count : 0;
                case "G-T": return ui || p.StartsWith(LookKit) ? LookNumbers(p, code) : 0;
                default: throw new KeyNotFoundException(guard);
            }
        }

        public static readonly string[] FaceOwners =
        {
            Kit + "Surfaces/SurfaceRule.cs", Kit + "Surfaces/TsSurface.cs", Kit + "Surfaces/TsVolume.cs", Kit + "Surfaces/Glass/TsGlassSource.cs",
            Kit + "Surfaces/Glass/GlassBlurRule.cs", Kit + "Surfaces/Light/TsLiveGround.cs", "Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryLevels.cs",
        };
        private static readonly Regex CssColour = new(@"""[^""]*(?:rgba?\(|#[0-9a-fA-F]{3,8}\b)[^""]*""");
        private static readonly Regex NumberedColour = new(@"\bnew\s+Color(?:32)?\s*\(\s*-?(?:\d|\.\d)");
        private static readonly Regex FaceNumber = new(@"\b(?:const|static\s+readonly)\s+[^;={}]*?\b\w*(?:[Aa]lpha|[Oo]pacity|[Bb]lur|[Ss]aturat|[Ff]ace|[Tt]int|[Cc]olou?r)\w*\s*=\s*[^;]*?(?<![\w.])(?:\d|\.\d)");
        private static readonly Regex StyleFace = new(@"\.style\.(?:backgroundColor|opacity|unityBackgroundImageTintColor)\s*=(?!=)\s*(?:-?\d|\.\d|Color\.(?!clear\b))");

        public static List<string> FaceLiterals(string path, string text)
        {
            string code = LiteralGuardSpec.StripComments(text ?? "", true);
            string bare = StringLiteral.Replace(code, "\"\"");
            var hits = CssColour.Matches(code).Cast<Match>().Concat(NumberedColour.Matches(bare).Cast<Match>()).Concat(FaceNumber.Matches(bare).Cast<Match>())
                .Concat(StyleFace.Matches(bare).Cast<Match>());
            return hits.Select(m => (path ?? "") + ": " + m.Value.Trim()).ToList();
        }

        public static readonly Dictionary<string, string> ComponentLinePainters = new()
        {
            [Kit + "Balloon/FullBalloonView.cs"] = "the string in the hand ink, the anchor in the place's category colour (data)",
            [Kit + "Talk/TsBubble.cs"] = "the tail in the bubble's own face",
            [Kit + "Show/TsDemoArc.cs"] = "the demo arc's dash in its ink token",
            [Kit + "Show/TsShowFrame.cs"] = "the show frame's corners in the CTA line or the point's colour (MD-667)",
            [Kit + "Timeline/TsTimeline.cs"] = "the lanes' dash in its element's ink",
            [Kit + "Edge/EdgeIndicatorView.cs"] = "the edge glow and chevron in the path gold (AT-217)",
            [Kit + "Balloon/TsPlaceFloat.cs"] = "the place float's knot in the balloon material and the ink line (U-CL-WALL)",
        };

        public static readonly string[] LineOwners = new[]
        {
            Kit + "Surfaces/LineRule.cs", Kit + "Surfaces/TsVolume.cs", Kit + "Surfaces/TsGlint.cs", Kit + "Surfaces/GlintRule.cs",
            Kit + "Surfaces/HandPenRule.cs", Kit + "Surfaces/HandShapeRule.cs", Kit + "Surfaces/TsRoughFrame.cs", Kit + "Surfaces/TsHalo.cs",
            Kit + "Lists/TsDivider.cs", "Assets/Framework/Services/Dev/ComponentGallery/ComponentGalleryLevels.cs",
        }.Concat(ComponentLinePainters.Keys).ToArray();

        private static readonly Regex LineNumber = new(
            @"\b(?:const|static\s+readonly)\s+[^;={}]*?\b(\w*(?:Width|Line|Rim|Glint|Halo|Ring|Outline|Ink|Arc|Fade|Glow|Pool|Brush|Taper|Wobble|Gap|Stroke|Tick)\w*)\s*=\s*[^;]*?(?<![\w.])(?:\d|\.\d)");
        private static readonly Regex LineStyle = new(@"\.lineWidth\s*=(?!=)\s*(?:-?\d|\.\d)|\.(?:strokeColor|fillColor)\s*=(?!=)\s*Color\.(?!clear\b|white\b|black\b)\w+");

        public static List<string> LineLiterals(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            var kept = KitUseAllowances.KeptNumbers.TryGetValue(p, out var names) ? names : null;
            string code = LiteralGuardSpec.StripComments(text ?? "", true);
            if (kept != null) code = Declaration.Replace(code, m => kept.ContainsKey(m.Groups[1].Value) ? "" : m.Value);
            string bare = StringLiteral.Replace(code, "\"\"");
            var hits = CssColour.Matches(code).Cast<Match>().Concat(NumberedColour.Matches(bare).Cast<Match>()).Concat(NamedColour.Matches(bare).Cast<Match>())
                .Concat(LineStyle.Matches(bare).Cast<Match>()).Concat(LineNumber.Matches(bare).Cast<Match>());
            return hits.Select(m => p + ": " + m.Value.Trim()).ToList();
        }

        public static readonly string[] ElementOwners =
        {
            Kit + "Buttons/TsButton.cs", Kit + "Buttons/TsIconButton.cs", Kit + "Buttons/TsStatusDot.cs", Kit + "Fields/TsField.cs",
            Kit + "Controls/TsSegmented.cs", Kit + "Controls/TsSwitch.cs", Kit + "Controls/TsSlider.cs", Kit + "Chips/TsChip.cs",
            Kit + "Timeline/TsPeriodKey.cs", Kit + "Messages/TsProgress.cs",
            Kit + "Buttons/Buttons.uss", Kit + "Fields/Fields.uss", Kit + "Controls/Controls.uss", Kit + "Chips/Chips.uss",
        };
        public static readonly string[] ElementKeptRules =
        {
            "tone-system", "focus", "--error", "seg--list", "icon-disc",
        };
        private static readonly Regex ElementClass = new(@"\.ts-(?:btn|ibtn|field|seg|switch|slider|chip(?!row))(?:\b|__|--)");
        private static readonly Regex ElementColourLine = new(@"(?:^|;|\{)\s*(background-color|border(?:-(?:top|right|bottom|left))?-color):(?!\s*var\(--ts-clear\))\s*[^;}]+");
        private static readonly Regex ElementPaint = new(@"\bKitPaint\.Face\s*\(|\bstyle\.(?:backgroundColor|border(?:Top|Right|Bottom|Left)Color)\s*=(?!=)");

        public static List<string> ElementLooks(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (p.EndsWith(".uss"))
            {
                string sheet = Regex.Replace(text ?? "", @"/\*.*?\*/", "", RegexOptions.Singleline);
                return Rule.Matches(sheet).Cast<Match>()
                    .Where(r => r.Groups[1].Value.Split(',').Any(s => ElementClass.IsMatch(s) && !ElementKeptRules.Any(s.Contains)))
                    .SelectMany(r => ElementColourLine.Matches("{" + r.Groups[2].Value).Cast<Match>()
                        .Select(m => p + ": " + r.Groups[1].Value.Trim() + " { " + m.Value.Trim(' ', ';', '{', '\n', '\r', '\t') + " }"))
                    .ToList();
            }
            string code = StringLiteral.Replace(LiteralGuardSpec.StripComments(text ?? "", true), "\"\"");
            return ElementPaint.Matches(code).Cast<Match>().Select(m => p + ": " + m.Value.Trim()).ToList();
        }

        public static readonly string[] ComponentOwners =
        {
            Kit + "Page/TsTopBar.cs", Kit + "Nav/TsFilterPanel.cs", Kit + "Nav/SubRowView.cs",
            Kit + "Page/TsCommandRows.cs", Kit + "Mini/TsTransport.cs", Kit + "Nav/TsNavBar.cs",
            Kit + "Page/Page.uss", Kit + "Nav/Nav.uss", Kit + "Mini/Mini.uss",
            Kit + "Messages/TsNotice.cs", Kit + "Talk/TsBubble.cs", Kit + "Talk/TsChoice.cs", Kit + "Mini/TsMini.cs",
            Kit + "Balloon/FullBalloonView.cs", Kit + "Balloon/FullBalloonRule.cs", Kit + "Edge/EdgeIndicatorView.cs", Kit + "Icons/TsAnimatedIcon.cs",
            Kit + "Lists/TsOpenRow.cs", Kit + "Show/TsDemoArc.cs", Kit + "Show/TsShowFrame.cs", Kit + "Timeline/TsTimeline.cs",
            Kit + "Messages/Messages.uss", Kit + "Talk/Talk.uss", Kit + "Balloon/Balloon.uss", Kit + "Show/Show.uss",
            Kit + "Lists/Lists.uss", Kit + "Timeline/Timeline.uss", Kit + "Edge/Edge.uss",
            Kit + "Balloon/TsPlaceFloat.cs", Kit + "Balloon/PlaceFloatRule.cs", Kit + "Balloon/PlaceFloat.uss",
        };
        private static readonly Regex ComponentClass = new(
            @"\.ts-(topbar|filters|subrow|commands|transport|navbar|message|transfer|bubble|choice|mini|full-balloon|edge-indicator|animated-icon|open-row|demo-arc|show-frame|timeline|place-float)(?:\b|__|--)");
        private static readonly Dictionary<string, string[]> OwnMeasures = new()
        {
            ["message"] = new[] { "message", "notice" },
            ["full-balloon"] = new[] { "full-balloon", "fullballoon", "balloon" },
            ["edge-indicator"] = new[] { "edge-indicator", "edge" },
            ["open-row"] = new[] { "open-row", "open" },
            ["place-float"] = new[] { "place-float", "cmp-place-float" },
        };
        private static readonly Regex MeasureToken = new(@"^--ts-(?:space-|radius-|size-|icon|hand-|[a-z0-9-]*-(?:width|size)$)");
        private static readonly Regex TokenRead = new(@"^var\(\s*(--[a-z0-9-]+)\s*\)$");
        private const string DisabledAlpha = "--ts-surf-disabled-alpha";
        private const string MaterialPrefix = "--ts-mat-";
        public static readonly Dictionary<string, string> ComponentKeptTokens = new()
        {
            ["--ts-avatar-"] = "Q4 (KIT-U4B): TsAvatarButton's ripple and voice-halo alphas are motion, not a face; retire in U6 if level 2 grows a ripple",
        };
        private static readonly Regex ComponentLookLine = new(
            @"(?:^|;|\{)\s*(background-color|border(?:-(?:top|right|bottom|left))?-color|-unity-background-image-tint-color|opacity|border(?:-(?:top|right|bottom|left))?-width)\s*:\s*([^;}]+)");
        private static readonly Regex ComponentFreeValue = new(@"^(?:var\(--ts-clear\)|0(?:px)?|1)$");
        private static readonly Regex ComponentPaint = new(
            @"\bKitPaint\.Face\s*\(|\bstyle\.(?:backgroundColor|border(?:Top|Right|Bottom|Left)?Color|unityBackgroundImageTintColor)\s*=(?!=)"
            + @"|\bstyle\.opacity\s*=(?!=)\s*(?!(?:0|1)[fF]?\s*;)(?:-?\d|\.\d)|\.(?:fillColor|strokeColor)\s*=(?!=)");

        public static List<string> ComponentLooks(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (p.EndsWith(".uss"))
            {
                string sheet = Regex.Replace(text ?? "", @"/\*.*?\*/", "", RegexOptions.Singleline);
                return Rule.Matches(sheet).Cast<Match>()
                    .Where(r => r.Groups[1].Value.Split(',').Any(s => ComponentClass.IsMatch(s)))
                    .SelectMany(r => ComponentLookLine.Matches("{" + r.Groups[2].Value).Cast<Match>()
                        .Where(m => !IsComponentFree(m.Groups[1].Value, m.Groups[2].Value.Trim(), Own(r.Groups[1].Value)))
                        .Select(m => p + ": " + r.Groups[1].Value.Trim() + " { " + m.Value.Trim(' ', ';', '{', '\n', '\r', '\t') + " }"))
                    .ToList();
            }
            string code = LiteralGuardSpec.StripComments(text ?? "", true);
            string bare = StringLiteral.Replace(code, "\"\"");
            var paints = ComponentPaint.Matches(bare).Cast<Match>().Where(m => !(ComponentLinePainters.ContainsKey(p) && Regex.IsMatch(m.Value, @"^\.(?:fillColor|strokeColor)")));
            var hits = paints.Concat(CssColour.Matches(code).Cast<Match>()).Concat(OwnInk.Matches(code).Cast<Match>())
                .Concat(NumberedColour.Matches(bare).Cast<Match>()).Concat(NamedColour.Matches(bare).Cast<Match>()).Concat(FaceNumber.Matches(bare).Cast<Match>());
            return hits.Select(m => p + ": " + m.Value.Trim()).ToList();
        }

        public const string ClientRoot = "Assets/Framework/Media/Runtime";
        private static readonly Regex ClientInk = new(@"(?:^|;|\{)\s*(color)\s*:\s*([^;}]+)");
        private static readonly Regex ClientFreeInk = new(@"^(?:var\(--ts-clear\)|transparent|initial)$");

        public static List<string> ClientLooks(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (!p.EndsWith(".uss")) return ComponentLooks(p, text);
            string sheet = Regex.Replace(text ?? "", @"/\*.*?\*/", "", RegexOptions.Singleline);
            var none = new List<string>();
            return Rule.Matches(sheet).Cast<Match>()
                .SelectMany(r => ComponentLookLine.Matches("{" + r.Groups[2].Value).Cast<Match>()
                    .Where(m => !IsComponentFree(m.Groups[1].Value, m.Groups[2].Value.Trim(), none))
                    .Concat(ClientInk.Matches("{" + r.Groups[2].Value).Cast<Match>().Where(m => !ClientFreeInk.IsMatch(m.Groups[2].Value.Trim())))
                    .Select(m => p + ": " + r.Groups[1].Value.Trim() + " { " + m.Value.Trim(' ', ';', '{', '\n', '\r', '\t') + " }"))
                .ToList();
        }

        private static readonly Regex OwnInk = new(@"CustomStyleProperty<Color>[^;]*?new\s*\(\s*""--ts-[a-z0-9-]+""");

        private static List<string> Own(string selector) =>
            ComponentClass.Matches(selector).Cast<Match>().Select(c => c.Groups[1].Value)
                .SelectMany(b => OwnMeasures.TryGetValue(b, out var names) ? names : new[] { b }).Select(b => "--ts-" + b + "-").Distinct().ToList();

        private static bool IsComponentFree(string property, string value, List<string> own)
        {
            if (ComponentFreeValue.IsMatch(value) && (value.StartsWith("var(") || !property.EndsWith("color"))) return true;
            var read = TokenRead.Match(value);
            if (property.EndsWith("color")) return read.Success && read.Groups[1].Value.StartsWith(MaterialPrefix);
            if (!read.Success) return false;
            string token = read.Groups[1].Value;
            if (ComponentKeptTokens.Keys.Any(token.StartsWith)) return true;
            if (property == "opacity") return token == DisabledAlpha;
            return MeasureToken.IsMatch(token) || own.Any(token.StartsWith);
        }

        private static readonly Regex FacePaint = new(@"\bKitPaint\.Face\s*\(");

        public static List<string> KitPaintFaces(string path, string text)
        {
            string code = StringLiteral.Replace(LiteralGuardSpec.StripComments(text ?? "", true), "\"\"");
            return FacePaint.Matches(code).Cast<Match>().Select(m => (path ?? "") + ": " + m.Value.Trim()).ToList();
        }

        public static int IconPictureLines(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (!p.EndsWith(".uss") || p.StartsWith(IconsOwner)) return 0;
            string sheet = Regex.Replace(text ?? "", @"/\*.*?\*/", "", RegexOptions.Singleline);
            return Rule.Matches(sheet).Cast<Match>().Where(r => IconSelector.IsMatch(r.Groups[1].Value)).Sum(r => PictureLine.Matches(r.Groups[2].Value).Count);
        }

        public static int TypeLines(string path, string text)
        {
            string p = (path ?? "").Replace('\\', '/');
            if (!p.StartsWith(Ui) || !p.EndsWith(".uss") || p == TypeOwner || p.StartsWith(Ui + "Theme/")) return 0;
            string sheet = Regex.Replace(text ?? "", @"/\*.*?\*/", "", RegexOptions.Singleline);
            return Rule.Matches(sheet).Cast<Match>().Where(r => !r.Groups[1].Value.Contains(".unity-")).Sum(r => TypeLine.Matches(r.Groups[2].Value).Count);
        }
    }
}
