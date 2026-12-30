// A line of words in one type role, on its size token.
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsText : Label
    {
        public const string Block = "ts-type";
        public static readonly string[] Roles = { "display-xl", "display", "hero", "title", "heading", "body", "open", "label", "lead", "lede", "quote", "chip", "caption", "small", "tab", "eyebrow", "stat", "ornament", "key" };
        public static readonly string[] Weights = { "role", "bold", "regular" };
        // The strong roles (U-KIT-LAYERS W3): a base role's size, ink and rules, bold by the role itself, so no part sets a weight by argument.
        // "label" stays the bold body; "<role>-label" is the bold form of chip, small, caption, key, title, display and display-xl (the hero title).
        public static readonly string[] StrongRoles = { "chip-label", "small-label", "caption-label", "key-label", "title-label", "display-label", "display-xl-label", "hero-label" };
        public const string StrongClass = Block + "--strong";
        private const string StrongSuffix = "-label";
        // The marked roles (U-KIT-LAYERS-2): a base role with the kit's capitals, gold or accent lead rule, so no part sets them by argument.
        // overline = the eyebrow over a page or a panel (capitals, the lead rule); gold-eyebrow = the eyebrow naming the guide's offer
        // (capitals, gold); key-caps = the bold key in capitals (a sub-row's inner title). The reading paragraphs (U-KIT-LAYERS-2, Card):
        // fact = a fun fact's words (the lead's size, regular); quote-serif = the serif pull quote (the title's size, italic, regular);
        // quote-minimal = the minimal pull quote (body, italic).
        public static readonly string[] MarkedRoles = { "overline", "gold-eyebrow", "key-caps", "fact", "quote-serif", "quote-minimal" };
        private readonly struct Mark
        {
            public readonly string Base;
            public readonly bool Strong, Caps, Gold, Rule, Italic, Regular;
            public Mark(string baseRole, bool strong = false, bool caps = false, bool gold = false, bool rule = false, bool italic = false, bool regular = false)
            {
                Base = baseRole; Strong = strong; Caps = caps; Gold = gold; Rule = rule; Italic = italic; Regular = regular;
            }
        }
        private static readonly Mark[] Marks =
        {
            new("eyebrow", caps: true, rule: true), new("eyebrow", caps: true, gold: true), new("key", strong: true, caps: true),
            new("lead", regular: true), new("title", italic: true, regular: true), new("body", italic: true),
        };
        private static Mark MarkOf(string role) { int m = Array.IndexOf(MarkedRoles, role); return m >= 0 ? Marks[m] : default; }
        public static string BaseRole(string role) =>
            Array.IndexOf(MarkedRoles, role) >= 0 ? MarkOf(role).Base
            : Array.IndexOf(StrongRoles, role) >= 0 ? role.Substring(0, role.Length - StrongSuffix.Length) : role;
        private static bool StrongOf(string role) => Array.IndexOf(MarkedRoles, role) >= 0 ? MarkOf(role).Strong : Array.IndexOf(StrongRoles, role) >= 0;
        public static readonly string[] Aligns = { "", "start", "center", "end" };
        public static readonly string[] Ons = { "", "scrim", "picture" };
        public static readonly string[] Sizes = { "", "s", "m", "l" };
        private static readonly CustomStyleProperty<float> CapsProperty = new("--type-caps");
        public const string CapsClass = Block + "--caps";
        public const string FlushClass = Block + "--flush", ParagraphClass = Block + "--paragraph", BelowClass = Block + "--below";
        public const string LeadRuleClass = Block + "--lead-rule";
        public const string NarrowClass = Block + "--narrow"; // the hero on a narrow line (a phone): its narrow size (--ts-size-hero-narrow)
        public const char WallDotGlyph = '\u25cf';
        public const string WallDotToken = "--ts-wall-mark";

        private string _role = "body", _words = "", _fitLook = "";
        private bool _caps, _fitted, _wallDot;
        private bool _leadRule;
        private float _fitWidth = -1f;

        public TsText() : this("", "body") { }

        [UxmlAttribute] public bool Caps { get => ClassListContains(CapsClass); set => EnableInClassList(CapsClass, value); }
        public const string GoldClass = Block + "--gold", QuietClass = Block + "--quiet", LeadClass = Block + "--lead";
        [UxmlAttribute] public bool Gold { get => ClassListContains(GoldClass); set => EnableInClassList(GoldClass, value); }
        [UxmlAttribute] public bool Quiet { get => ClassListContains(QuietClass); set => EnableInClassList(QuietClass, value); }
        [UxmlAttribute] public bool Lead { get => ClassListContains(LeadClass); set => EnableInClassList(LeadClass, value); }
        [UxmlAttribute] public bool Paragraph { get => ClassListContains(ParagraphClass); set => EnableInClassList(ParagraphClass, value); }

        [UxmlAttribute] public bool Below { get => ClassListContains(BelowClass); set => EnableInClassList(BelowClass, value); }

        public TsText(string words, string role = "body")
        {
            AddToClassList(Block);
            AddToClassList(FlushClass);
            Role = role;
            Words = words;
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _caps = e.customStyle.TryGetValue(CapsProperty, out float c) && c > 0f;
                Show();
                if (_leadRule) MarkDirtyRepaint();
                if (Fits && LookNow() != _fitLook) Refit();
            });
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                parent?.RegisterCallback<GeometryChangedEvent>(Moved);
                WatchDot();
                WatchInk();
                if (_ink != null) ReadInk();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                parent?.UnregisterCallback<GeometryChangedEvent>(Moved);
                ThemeController.ModeChanged -= ShowDot;
                ThemeController.ModeChanged -= ReadInk;
            });
        }

        private bool Fits => Array.IndexOf(DisplayFitRule.Roles, BaseRole(_role)) >= 0;

        private void Moved(GeometryChangedEvent e)
        {
            if (BaseRole(_role) == "hero" && parent != null) EnableInClassList(NarrowClass, DisplayFitRule.Narrow(parent.layout.width));
            if (Fits && !Mathf.Approximately(e.newRect.width, _fitWidth)) Refit();
        }

        private void Refit()
        {
            _fitWidth = -1f;
            _fitted = false;
            style.fontSize = StyleKeyword.Null;
            schedule.Execute(Fit);
        }

        private void Fit()
        {
            if (panel == null || parent == null || !Fits) return;
            var b = resolvedStyle;
            float room = parent.contentRect.width - b.marginLeft - b.marginRight - b.paddingLeft - b.paddingRight;
            if (float.IsNaN(room) || room <= 0f) return;
            _fitWidth = parent.layout.width;
            _fitLook = LookNow();
            float size = b.fontSize;
            float fitted = DisplayFitRule.Size(size, room, (text ?? "").Split(' ').Where(w => w != "")
                .Select(w => MeasureTextSize(w, 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x));
            if (fitted < size) { style.fontSize = fitted; _fitted = true; }
        }

        private string LookNow()
        {
            for (VisualElement e = this; e != null; e = e.parent)
                if (e.ClassListContains(ThemeController.AppClass)) return string.Join(" ", e.GetClasses());
            return "";
        }

        [UxmlAttribute]
        public string Words
        {
            get => _words;
            set { _words = value ?? ""; Show(); if (Fits) Refit(); }
        }

        [UxmlAttribute]
        public string Role
        {
            get => _role;
            set
            {
                var before = MarkOf(_role);
                _role = Array.IndexOf(Roles, value) >= 0 || Array.IndexOf(StrongRoles, value) >= 0 || Array.IndexOf(MarkedRoles, value) >= 0 ? value : "body";
                var now = MarkOf(_role);
                TsParts.Modifier(this, Block, Roles, BaseRole(_role));
                EnableInClassList(StrongClass, StrongOf(_role));
                if (before.Caps != now.Caps) Caps = now.Caps;
                if (before.Gold != now.Gold) Gold = now.Gold;
                if (before.Rule != now.Rule) LeadRule = now.Rule;
                if (before.Italic != now.Italic) Italic = now.Italic;
                if (before.Regular != now.Regular) Weight = now.Regular ? "regular" : "role";
                Plate();
                if (Fits || _fitted) Refit();
            }
        }

        private string _weight = "role", _align = "", _on = "", _size = "";

        [UxmlAttribute]
        public string Size
        {
            get => _size;
            set { _size = Array.IndexOf(Sizes, value) >= 0 ? value : ""; TsParts.Option(this, Block, "size", Sizes, _size); if (Fits || _fitted) Refit(); }
        }

        public static string SizeClass(string size) => Array.IndexOf(Sizes, size) > 0 ? Block + "--size-" + size : null;

        [UxmlAttribute]
        public string Weight
        {
            get => _weight;
            set { _weight = Array.IndexOf(Weights, value) >= 0 ? value : "role"; TsParts.Option(this, Block, "weight", Weights, _weight); }
        }

        [UxmlAttribute] public bool UnityBox { get => !ClassListContains(FlushClass); set => EnableInClassList(FlushClass, !value); }

        [UxmlAttribute] public bool Italic { get => ClassListContains(Block + "--italic"); set => EnableInClassList(Block + "--italic", value); }

        [UxmlAttribute] public bool Ellipsis { get => ClassListContains(Block + "--ellipsis"); set => EnableInClassList(Block + "--ellipsis", value); }

        [UxmlAttribute]
        public string Align
        {
            get => _align;
            set { _align = Array.IndexOf(Aligns, value) >= 0 ? value : ""; TsParts.Option(this, Block, "align", Aligns, _align); }
        }

        [UxmlAttribute]
        public string On
        {
            get => _on;
            set { _on = Array.IndexOf(Ons, value) >= 0 ? value : ""; TsParts.Option(this, Block, "on", Ons, _on); Plate(); }
        }

        // An eyebrow on a picture sits on a plate of the one glass (TsSurface.GlassGround).
        private void Plate() => TsSurface.GlassGround(this, BaseRole(_role) == "eyebrow" && _on == "picture");

        public const string RuleLengthToken = "--ts-space-5", RuleWidthToken = "--ts-line-mark-width", RuleInkToken = "--ts-accent";

        [UxmlAttribute]
        public bool LeadRule
        {
            get => _leadRule;
            set
            {
                if (value == _leadRule) return;
                _leadRule = value;
                EnableInClassList(LeadRuleClass, value);
                if (value) generateVisualContent += DrawRule; else generateVisualContent -= DrawRule;
                MarkDirtyRepaint();
            }
        }

        private void DrawRule(MeshGenerationContext context)
        {
            float height = layout.height;
            if (float.IsNaN(height) || height <= 0f || !ThemeController.TryResolverFor(this, out var theme)
                || !theme.TryPixels(RuleLengthToken, out float length) || !theme.TryPixels(RuleWidthToken, out float width)
                || !theme.TryColour(RuleInkToken, out var ink) || length <= width) return;
            var paint = context.painter2D;
            paint.strokeColor = ink;
            paint.lineWidth = width;
            paint.lineCap = LineCap.Round;
            paint.BeginPath();
            paint.MoveTo(new Vector2(width * 0.5f, height * 0.5f));
            paint.LineTo(new Vector2(length - width * 0.5f, height * 0.5f));
            paint.Stroke();
        }

        // The words' colour token when it comes from the content (a block's family colour, the same contract as TsIcon.Ink, TsListPoint.Ink
        // and TsDivider.Ink): read under the part's theme, again on a mode switch; null = the role's own ink.
        public string Ink { get => _ink; set { _ink = string.IsNullOrEmpty(value) ? null : value; WatchInk(); ReadInk(); } }
        private string _ink;

        private void WatchInk()
        {
            ThemeController.ModeChanged -= ReadInk;
            if (_ink != null && panel != null) ThemeController.ModeChanged += ReadInk;
        }

        private void ReadInk() =>
            KitPaint.Ink(this, _ink != null && ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(_ink, out Color colour) ? colour : KitPaint.Sheet);

        [UxmlAttribute] public bool WallDot { get => _wallDot; set { _wallDot = value; WatchDot(); Show(); } }

        private void WatchDot()
        {
            ThemeController.ModeChanged -= ShowDot;
            if (!_wallDot || panel == null) return;
            ThemeController.ModeChanged += ShowDot;
            Show();
        }

        public static string DotMarkup(string words, string hex) =>
            hex == null || words == null ? words : words.Replace(WallDotGlyph.ToString(),
                "<color=#" + hex + "><size=" + DotFontPixels().ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "px><voffset=-0.12em>"
                + WallDotGlyph + "</voffset></size></color>");

        private static float DotInk => KitTheme.Number("--ts-line-wall-dot-ink");

        private static float DotFontPixels() => KitTheme.Number("--ts-space-3") / DotInk;

        public override string text
        {
            get => base.text;
            set { if (_words != (value ?? "")) Words = value; }
        }

        public static string Strong(string words) => "<b>" + words + "</b>";

        public const string LinkToken = "--ts-link-line";

        public static string LinkInk(VisualElement at) =>
            at != null && ThemeController.TryResolverFor(at, out var theme) && theme.TryColour(LinkToken, out var ink) ? ColorUtility.ToHtmlStringRGBA(ink) : null;

        public static string LinkMarkup(VisualElement at, string words) =>
            (LinkInk(at) is string ink ? "<u color=#" + ink + ">" : "<u>") + words + "</u>";

        private void ShowDot()
        {
            if (_wallDot) Show();
        }

        private void Show()
        {
            string shown = _caps ? _words.ToUpperInvariant() : _words;
            if (_wallDot && ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(WallDotToken, out var gold))
                shown = DotMarkup(shown.Replace("<", "<noparse><</noparse>"), ColorUtility.ToHtmlStringRGB(gold));
            base.text = shown;
        }
    }
}
