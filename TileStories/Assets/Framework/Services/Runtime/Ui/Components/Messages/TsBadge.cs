using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Badge: a state in small words, a count dot, a picture's tag, or a caption on its ink plate.
    // The Badge and tag (the Lab's components/messages.js "badge"): a badge counts or names a state (accent, soft, and correct for
    // answers only: its wash, its ring and a check, F18); a count dot on the notify colour; a tag names a picture (Tags on a picture:
    // the Plate, which follows the mode, or the Dark glass; a tag on the hero's shade always takes the dark glass); Coming soon, the wall's
    // gold at the tint wash with its sparkle (MD-489). Icon: a glyph before the words (a media tile's kind, MD-676). Caption: words that
    // wrap on the dark media glass, in the caption's white (a video's caption, the tour's line; AT-147, D-4). Messages.uss.
    [UxmlElement]
    public partial class TsBadge : VisualElement
    {
        public const string Block = "ts-badge";
        public static readonly string[] Forms = { "accent", "soft", "correct", "dot", "tag", "soon", "caption" };
        private static readonly CustomStyleProperty<Color> SoonToken = new("--ts-badge-soon-face");
        private static readonly CustomStyleProperty<float> WashToken = new("--ts-badge-soon-wash");

        private readonly TsText _words = new("", "small") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsIcon _check = new("check") { name = "check" };
        private string _form = "accent";
        private string _icon = "";

        public TsBadge() : this("") { }

        public TsBadge(string words, string form = "accent")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Add(TsParts.Frame());
            _check.AddToClassList(Block + "__check");
            Add(_check);
            _words.AddToClassList(Block + "__words");
            Add(_words);
            Words = words;
            Form = form;
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _soon = e.customStyle.TryGetValue(SoonToken, out var c) ? c : default;
                _wash = e.customStyle.TryGetValue(WashToken, out float w) ? Mathf.Clamp01(w / 100f) : 0f;
                Wash();
            });
        }

        private Color _soon;
        private float _wash;

        private void Wash()
        {
            var face = _soon;
            face.a *= _wash;
            style.backgroundColor = _form == "soon" ? face : new StyleColor(StyleKeyword.Null);
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
        public TsText Text => _words;
        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : "accent"; TsParts.Modifier(this, Block, Forms, _form); ShowWords(); Glyph(); Wash(); } }

        [UxmlAttribute] public string Icon { get => _icon; set { _icon = value ?? ""; EnableInClassList(Block + "--icon", _icon.Length > 0); Glyph(); } }

        private void ShowWords()
        {
            bool caption = _form == "caption";
            _words.Role = caption ? "caption" : "small";
            _words.Weight = caption ? "role" : "bold";
            _words.On = caption ? "scrim" : "";
            _words.UnityBox = !caption;
        }

        private void Glyph() => _check.Key = _icon.Length > 0 ? _icon : _form == "soon" ? "sparkles" : "check";

        // A tag on the dark glass (the Dark glass option, or a tag on the hero's shade)
        [UxmlAttribute] public bool Glass { get => ClassListContains(Block + "--glass"); set => EnableInClassList(Block + "--glass", value); }
    }
}
