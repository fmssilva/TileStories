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
    // ellipsis), Align (start, center, end), On (scrim: the light ink over a dark plate). USS has no text-transform: an eyebrow in caps
    // (Premium's eyebrow option, --ts-type-caps: 1 on it) is upper-cased here. A display role shrinks until its longest word fits its
    // column (DisplayFitRule, AT-118). Writing `text` writes the words. Strong marks a piece of words inside a line (rich text).
    // A text is flush (no margin, no padding, wrapping); UnityBox keeps the box a Unity Label draws (its margins, padding, one line, the
    // parent's ink): the kit's words that were a raw Label before K3a keep it, so their place is unchanged until their round decides.
    [UxmlElement]
    public partial class TsText : Label
    {
        public const string Block = "ts-type";
        public static readonly string[] Roles = { "display-xl", "display", "title", "heading", "body", "open", "label", "chip", "caption", "small", "tab", "eyebrow", "stat", "ornament" };
        public static readonly string[] Weights = { "role", "bold", "regular" };
        public static readonly string[] Aligns = { "", "start", "center", "end" };
        public static readonly string[] Ons = { "", "scrim" };
        private static readonly CustomStyleProperty<float> CapsProperty = new("--ts-type-caps");
        public const string CapsClass = Block + "--caps";
        public const string FlushClass = Block + "--flush";

        private string _role = "body", _words = "", _fitLook = "";
        private bool _caps, _fitted;
        private float _fitWidth = -1f;

        public TsText() : this("", "body") { }

        [UxmlAttribute] public bool Caps { get => ClassListContains(CapsClass); set => EnableInClassList(CapsClass, value); }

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
                if (Fits && LookNow() != _fitLook) Refit();
            });
            RegisterCallback<AttachToPanelEvent>(_ => parent?.RegisterCallback<GeometryChangedEvent>(Moved));
            RegisterCallback<DetachFromPanelEvent>(_ => parent?.UnregisterCallback<GeometryChangedEvent>(Moved));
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

        // Writing the label's text writes its words (so a caps look keeps them)
        public override string text
        {
            get => base.text;
            set { if (_words != (value ?? "")) Words = value; }
        }

        // A piece of words in bold inside a line (rich text: the one place the kit writes marks). No underline mark: an underline is a
        // link's (AT-161), and the word being said lights through TsReadAlong (DC-176)
        public static string Strong(string words) => "<b>" + words + "</b>";

        private void Show() => base.text = _caps ? _words.ToUpperInvariant() : _words;
    }
}
