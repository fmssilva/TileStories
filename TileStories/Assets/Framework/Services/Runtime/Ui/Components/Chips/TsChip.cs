// The Chip: a filter or a suggestion, with icon, dot or value.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsChip : TsPressable
    {
        public const string Block = "ts-chip";
        public static readonly string[] Kinds = { "filter", "suggestion" };

        private readonly TsText _words = new("", "chip") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _check = new(TsIcons.Check) { name = "check", Bold = true };
        private TsIcon _icon;
        private TsStatusDot _dot;
        private TsText _value;
        private string _kind = "filter";
        private readonly VisualElement _hit = new() { name = "hit" };
        private float _slop, _slopX;

        public const float TouchFloor = UIAccessibility.MinTapTarget;

        public TsChip() : this("") { }

        public TsChip(string words, string kind = "filter", bool on = false, Action clicked = null) : base(Block, clicked)
        {
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            TsParts.Pill(this);
            _check.AddToClassList(Block + "__check");
            Add(_check);
            _words.AddToClassList(Block + "__words");
            Add(_words);
            Words = words;
            Kind = kind;
            On = on;
            _hit.AddToClassList(Block + "__hit");
            hierarchy.Add(_hit);
            RegisterCallback<GeometryChangedEvent>(_ => FitHit());
            ButtonStates.Hook(this, Wear);
        }

        public const string Pick = ButtonStateRule.PickPrefix + "chip", OnPick = Pick + "-on";

        private string _rest;
        public string RestPick { get => _rest ?? Pick; set { _rest = string.IsNullOrEmpty(value) ? null : value; Wear(); } }
        private void IconState()
        {
            if (_icon == null) return;
            var shown = On ? ButtonStateRule.State.Selected : ButtonStateRule.State.Normal;
            _icon.Bold = ButtonStateRule.Bold(shown, false);
            _icon.Face = IconColourRule.FaceOf(shown);
        }

        private void Wear() => ButtonStates.Wear(this, this, On ? OnPick : RestPick);

        public float Slop => _slop;
        public float SlopX => _slopX;

        public override Rect TouchBound => new(worldBound.x - _slopX, worldBound.y - _slop, worldBound.width + 2f * _slopX, worldBound.height + 2f * _slop);

        private void FitHit()
        {
            float h = layout.height, w = layout.width;
            _slop = float.IsNaN(h) ? 0f : Mathf.Max(0f, (TouchFloor - h) / 2f);
            _slopX = float.IsNaN(w) ? 0f : Mathf.Max(0f, (TouchFloor - w) / 2f);
            _hit.style.top = -_slop;
            _hit.style.bottom = -_slop;
            _hit.style.left = -_slopX;
            _hit.style.right = -_slopX;
        }

        public override bool ContainsPoint(Vector2 localPoint) =>
            localPoint.x >= -_slopX && localPoint.x <= layout.width + _slopX && localPoint.y >= -_slop && localPoint.y <= layout.height + _slop;

        [UxmlAttribute] public string Words { get => _words.Words; set => _words.Words = value ?? ""; }
        [UxmlAttribute] public string Kind { get => _kind; set { _kind = Array.IndexOf(Kinds, value) >= 0 ? value : "filter"; TsParts.Modifier(this, Block, Kinds, _kind); } }
        [UxmlAttribute] public bool On { get => ClassListContains(Block + "--on"); set { EnableInClassList(Block + "--on", value); _words.Weight = value ? "bold" : "role"; IconState(); Wear(); } }

        [UxmlAttribute] public bool IconDisc { get => ClassListContains(Block + "--icon-disc"); set { EnableInClassList(Block + "--icon-disc", value); Disc(); } }

        // The icon's disc is the one glass (TsSurface.GlassGround).
        private void Disc() { if (_icon != null) TsSurface.GlassGround(_icon, IconDisc); }

        [UxmlAttribute]
        public string Icon
        {
            get => _icon?.Function ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _icon?.RemoveFromHierarchy(); _icon = null; return; }
                _icon ??= new TsIcon();
                _icon.Function = value;
                IconState();
                Disc();
                if (_icon.parent != this) Insert(IndexOf(_words) + (IconAtEnd ? 1 : 0), _icon);
            }
        }

        [UxmlAttribute]
        public bool IconAtEnd
        {
            get => ClassListContains(Block + "--icon-end");
            set
            {
                EnableInClassList(Block + "--icon-end", value);
                if (_icon == null) return;
                _icon.RemoveFromHierarchy();
                Insert(IndexOf(_words) + (value ? 1 : 0), _icon);
            }
        }

        public void Dot(bool shown, string familyClass = "")
        {
            if (!shown) { _dot?.RemoveFromHierarchy(); _dot = null; return; }
            if (_dot == null) { _dot = new TsStatusDot("family") { name = "dot" }; _dot.AddToClassList(Block + "__dot"); }
            _dot.Tone = familyClass.StartsWith(FamilyPrefix) ? familyClass.Substring(FamilyPrefix.Length) : "";
            Insert(IndexOf(_words), _dot);
        }

        public const string FamilyPrefix = "ts-dot--";

        [UxmlAttribute]
        public string Value
        {
            get => _value?.Words ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _value?.RemoveFromHierarchy(); _value = null; return; }
                if (_value == null) { _value = new TsText("", "chip-label") { UnityBox = true, pickingMode = PickingMode.Ignore }; _value.AddToClassList(Block + "__value"); Add(_value); }
                _value.Words = value;
            }
        }
    }
}
