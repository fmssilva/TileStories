// The Badge: a picture's tag, or a caption on its ink plate. Level 3 (KIT-U3): the strong badge (selo) wears --ts-el-badge.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsBadge : VisualElement
    {
        public const string Block = "ts-badge";
        public static readonly string[] Forms = { "tag", "soon", "caption", "wall", "strong" };
        public const string Pill = "ts-pill";
        public static readonly string[] PillShapes = { "round", "tag" };
        private static readonly CustomStyleProperty<Color> SoonToken = new("--ts-badge-soon-face");
        private static readonly CustomStyleProperty<float> WashToken = new("--ts-badge-soon-wash");

        private readonly TsText _words = new("", "small") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsIcon _check = new("check") { name = "check" };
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
            KitPaint.Face(this, _form == "soon" ? face : KitPaint.Sheet);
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
                Wash();
                WearStrong();
            }
        }

        public const string StrongPick = ButtonStateRule.PickPrefix + "badge";

        private void WearStrong()
        {
            if (_form == "strong") ButtonStates.Wear(this, this, StrongPick, null, null, LineMark.None, "round");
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
            _words.Role = caption ? "caption" : "small";
            _words.Weight = caption ? "role" : "bold";
            _words.On = caption ? "scrim" : "";
            _words.UnityBox = !caption;
        }

        private void Glyph() => _check.Key = _icon.Length > 0 ? _icon : _form == "soon" ? "sparkles" : "check";

        [UxmlAttribute] public bool Glass { get => ClassListContains(Block + "--glass"); set => EnableInClassList(Block + "--glass", value); }
    }
}
