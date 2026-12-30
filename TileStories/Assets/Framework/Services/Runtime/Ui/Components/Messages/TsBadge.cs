// The Badge: a tag, a photo caption, or a count disc. A tag is the one glass (TsSurface.Glass).
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsBadge : VisualElement
    {
        public const string Block = "ts-badge";
        public static readonly string[] Forms = { "tag", "soon", "caption", "wall", "strong", "count" };
        public const string Pill = "ts-pill";
        public static readonly string[] PillShapes = { "round", "tag" };

        private readonly TsText _words = new("", "small-label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _check = new(TsIcons.Check) { name = "check" };
        private string _form = "tag";
        private string _icon = "";

        public TsBadge() : this("") { }

        public TsBadge(string words, string form = "tag")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Add(TsParts.Frame());
            _check.AddToClassList(Block + "__check");
            Add(_check);
            _words.AddToClassList(Block + "__words");
            Add(_words);
            foreach (var part in Children()) part.pickingMode = PickingMode.Ignore;
            Words = words;
            Form = form;
            ButtonStates.Hook(this, WearStrong);
            RegisterCallback<AttachToPanelEvent>(_ => { if (_fill == null) return; ThemeController.ModeChanged -= PaintFill; ThemeController.ModeChanged += PaintFill; PaintFill(); });
            RegisterCallback<DetachFromPanelEvent>(_ => ThemeController.ModeChanged -= PaintFill);
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
        public TsText Text => _words;
        [UxmlAttribute]
        public string Form
        {
            get => _form;
            set
            {
                _form = Array.IndexOf(Forms, value) >= 0 ? value : "tag";
                TsParts.Modifier(this, Block, Forms, _form);
                if (_form == "caption") Wear(this, "");
                else Wear(this, _form == "tag" ? "tag" : "round", Tight);
                ShowWords();
                Glyph();
                TsSurface.Glass(this, _form == "tag" && _fill == null);
                WearStrong();
            }
        }

        public const string StrongPick = ButtonStateRule.PickPrefix + "badge";
        public const string SoonPick = ButtonStateRule.PickPrefix + "chip";

        private void WearStrong()
        {
            if (_form == "strong") ButtonStates.Wear(this, this, StrongPick, null, null, LineMark.None, "round");
            else if (_form == "soon") ButtonStates.Wear(this, this, SoonPick, null, null, LineMark.None, "round");
            else if (TsSurface.Worn(this)) TsSurface.Bare(this);
        }

        [UxmlAttribute] public bool Tight { get => ClassListContains(Pill + "--tight"); set { EnableInClassList(Pill + "--tight", value); Form = _form; } }

        public static void Wear(VisualElement el, string shape, bool tight = false)
        {
            bool on = Array.IndexOf(PillShapes, shape) >= 0;
            el.EnableInClassList(Pill, on);
            TsParts.Modifier(el, Pill, PillShapes, on ? shape : "");
            el.EnableInClassList(Pill + "--tight", on && tight);
            if (on) TsParts.Pill(el);
        }

        [UxmlAttribute] public string Icon { get => _icon; set { _icon = value ?? ""; EnableInClassList(Block + "--icon", _icon.Length > 0); Glyph(); } }

        private void ShowWords()
        {
            bool caption = _form == "caption";
            _words.Role = caption ? "caption" : "small-label";
            _words.On = "";
            _words.UnityBox = !caption;
        }

        // Its roles (THE look rule): Verified = a checked source (the strong badge), else the tag; Fill = the content's colour token
        // (a block's family, as TsText.Ink): the badge's face in it, its words and icon in the token's "-ink" pair, again on a mode switch.
        public bool Verified { get => _form == "strong"; set => Form = value ? "strong" : "tag"; }
        public string Fill
        {
            get => _fill;
            set
            {
                _fill = string.IsNullOrEmpty(value) ? null : value;
                _words.Ink = _fill == null ? null : _fill + InkSuffix;
                _check.Ink = _words.Ink;
                TsSurface.Glass(this, _form == "tag" && _fill == null);
                ThemeController.ModeChanged -= PaintFill;
                if (_fill != null && panel != null) ThemeController.ModeChanged += PaintFill;
                PaintFill();
            }
        }
        public const string InkSuffix = "-ink";
        private string _fill;

        private void PaintFill() =>
            TsSurface.RoleFace(this, _fill != null && ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(_fill, out Color face) ? face : null);

        private void Glyph() => _check.Function = _icon.Length > 0 ? _icon : _form == "soon" ? TsIcons.Sparkles : TsIcons.Check;

    }
}
