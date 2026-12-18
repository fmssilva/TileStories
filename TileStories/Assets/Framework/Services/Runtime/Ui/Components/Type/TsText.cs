using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A line of words in one type role, on its size token.
    // A line of words in one type role (the Lab's components/type.js "type"): Display XL, Display, Title, Heading, Body, Open (the open
    // reading size), Label, Chip, Caption, Small (the eyebrow's size, never in caps), Tab (the bars' fixed kind-word size), Eyebrow,
    // Stat, Ornament. Type.uss gives each its size token, weight and ink; the display roles take the theme's display face through the
    // generated sheet (the theme's display selectors); every size but Tab follows the text step. Options (AT-146): Weight (the role's, bold or regular), Italic, Ellipsis (one line, cut with an
    // ellipsis), Align (start, center, end), On (scrim: the light ink over a dark plate; picture: that ink with the text halo, words
    // straight on a picture, U-CL A5 defect 17). USS has no text-transform: an eyebrow in caps
    // (Premium's eyebrow option, --type-caps: 1 on it) is upper-cased here. A display role shrinks until its longest word fits its
    // column (DisplayFitRule, AT-118). Writing `text` writes the words. Strong marks a piece of words inside a line (rich text).
    // LeadRule (U-CL A5, D-14): a short accent rule before the words, the words in the accent's ink and bold (a section's overline,
    // «— MEDIA», md-01 / md-25). WallDot (U-CH M2): a ● in the words wears the wall's gold (--ts-wall-mark, the tiles' dot; TsField's too).
    // A text is flush (no margin, no padding, wrapping); UnityBox keeps the box a Unity Label draws (its margins, padding, one line, the
    // parent's ink): the kit's words that were a raw Label before K3a keep it, so their place is unchanged until their round decides.
    [UxmlElement]
    public partial class TsText : Label
    {
        public const string Block = "ts-type";
        public static readonly string[] Roles = { "display-xl", "display", "title", "heading", "body", "open", "label", "lead", "chip", "caption", "small", "tab", "eyebrow", "stat", "ornament", "key" };
        public static readonly string[] Weights = { "role", "bold", "regular" };
        public static readonly string[] Aligns = { "", "start", "center", "end" };
        public static readonly string[] Ons = { "", "scrim", "picture" };
        private static readonly CustomStyleProperty<float> CapsProperty = new("--type-caps");
        public const string CapsClass = Block + "--caps";
        public const string FlushClass = Block + "--flush";
        public const string LeadRuleClass = Block + "--lead-rule";
        public const char WallDotGlyph = '\u25cf';
        public const string WallDotToken = "--ts-wall-mark";

        private string _role = "body", _words = "", _fitLook = "";
        private bool _caps, _fitted, _wallDot;
        private bool _leadRule;
        private float _fitWidth = -1f;

        public TsText() : this("", "body") { }

        [UxmlAttribute] public bool Caps { get => ClassListContains(CapsClass); set => EnableInClassList(CapsClass, value); }
        // Gold (AT-247 = V11): the words in the look's gold ink (--ts-gold-ink, 7:1 in the light looks), the Guide's own labels
        public const string GoldClass = Block + "--gold";
        [UxmlAttribute] public bool Gold { get => ClassListContains(GoldClass); set => EnableInClassList(GoldClass, value); }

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
                // - the wall's gold is the look's: read once the text has its theme root, and again at each mode change
                WatchDot();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                parent?.UnregisterCallback<GeometryChangedEvent>(Moved);
                ThemeController.ModeChanged -= ShowDot;
            });
        }

        private bool Fits => Array.IndexOf(DisplayFitRule.Roles, _role) >= 0;

        private void Moved(GeometryChangedEvent e)
        {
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

        // The words as written (the label shows them upper-cased when the look's eyebrow is caps)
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
            set { _role = Array.IndexOf(Roles, value) >= 0 ? value : "body"; TsParts.Modifier(this, Block, Roles, _role); if (Fits || _fitted) Refit(); }
        }

        private string _weight = "role", _align = "", _on = "";

        // The role's weight, or bold / regular over it
        [UxmlAttribute]
        public string Weight
        {
            get => _weight;
            set { _weight = Array.IndexOf(Weights, value) >= 0 ? value : "role"; TsParts.Option(this, Block, "weight", Weights, _weight); }
        }

        [UxmlAttribute] public bool UnityBox { get => !ClassListContains(FlushClass); set => EnableInClassList(FlushClass, !value); }

        [UxmlAttribute] public bool Italic { get => ClassListContains(Block + "--italic"); set => EnableInClassList(Block + "--italic", value); }

        // One line, cut with an ellipsis where it does not fit
        [UxmlAttribute] public bool Ellipsis { get => ClassListContains(Block + "--ellipsis"); set => EnableInClassList(Block + "--ellipsis", value); }

        // Where the words sit on their box's line: start, center or end (vertically centred); "" = the label's own
        [UxmlAttribute]
        public string Align
        {
            get => _align;
            set { _align = Array.IndexOf(Aligns, value) >= 0 ? value : ""; TsParts.Option(this, Block, "align", Aligns, _align); }
        }

        // What the words lie on: "" (the page's inks) or scrim (the light ink over a dark plate)
        [UxmlAttribute]
        public string On
        {
            get => _on;
            set { _on = Array.IndexOf(Ons, value) >= 0 ? value : ""; TsParts.Option(this, Block, "on", Ons, _on); }
        }

        // A short accent rule before the words, the words in the accent's ink and bold (a section's overline). The rule is drawn on the
        // text's own mesh (a text element lays out with no child: a child would cost it its measured height), --ts-space-5 long and
        // --ts-chosen-border thick, round-ended, in --ts-accent, centred on the words' height; the words start --ts-space-6 in (Type.uss)
        public const string RuleLengthToken = "--ts-space-5", RuleWidthToken = "--ts-chosen-border", RuleInkToken = "--ts-accent";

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

        // A ● in the words wears the wall's gold (the place's spots on the wall)
        [UxmlAttribute] public bool WallDot { get => _wallDot; set { _wallDot = value; WatchDot(); Show(); } }

        // Only a text with the dot listens to the mode (most texts never do)
        private void WatchDot()
        {
            ThemeController.ModeChanged -= ShowDot;
            if (!_wallDot || panel == null) return;
            ThemeController.ModeChanged += ShowDot;
            Show();
        }

        // `words` (already escaped) with each ● in `hex` (RRGGBB); null hex: the words' own ink. The ● is drawn the wall dot's size
        // (TsStatusDot's wall xs, --ts-space-3; U-CL A5 defect 1), whatever the words' size: the glyph's font size is that size over
        // the glyph's ink share, lowered so its middle stays on the words' middle
        public static string DotMarkup(string words, string hex) =>
            hex == null || words == null ? words : words.Replace(WallDotGlyph.ToString(),
                "<color=#" + hex + "><size=" + DotFontPixels().ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "px><voffset=-0.12em>"
                + WallDotGlyph + "</voffset></size></color>");

        // The ● glyph's ink is about this share of its font size (Atkinson Hyperlegible Next and Fredoka alike): shape, not look
        private const float DotInk = 0.54f;

        private static float DotFontPixels() => KitTheme.Number("--ts-space-3") / DotInk;

        // Writing the label's text writes its words (so a caps look keeps them)
        public override string text
        {
            get => base.text;
            set { if (_words != (value ?? "")) Words = value; }
        }

        // A piece of words in bold inside a line (rich text: the one place the kit writes marks). No underline mark: an underline is a
        // link's (AT-161), and the word being said lights through TsReadAlong (DC-176)
        public static string Strong(string words) => "<b>" + words + "</b>";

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
