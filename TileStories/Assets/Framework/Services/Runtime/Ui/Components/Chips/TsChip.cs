using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Chip: a filter or a suggestion, with an icon, dot or value.
    // The Chip (the Lab's components/chips.js "chip"): a filter (on or off, a check when on) or a suggestion, with an icon or a dot, a
    // value after its words, over a picture. Premium: a tinted pill; Playful: its hand-drawn frame (chip-up / chip-on-up, Chips.uss).
    // Its finger target is at least TouchFloor high (_30 accessibility, WP7 check 10): a clear hit strip above and below a shorter pill,
    // the drawing unchanged (a parent that clips its children clips the strip: give the row the room).
    [UxmlElement]
    public partial class TsChip : TsPressable
    {
        public const string Block = "ts-chip";
        public static readonly string[] Kinds = { "filter", "suggestion" };

        private readonly TsText _words = new("", "chip") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _check = new("check") { name = "check" };
        private TsIcon _icon;
        private TsStatusDot _dot;
        private TsText _value;
        private string _kind = "filter";
        private readonly VisualElement _hit = new() { name = "hit" };
        private float _slop, _slopX;

        // The least finger target, in points (_30: 44 pt; UIAccessibility owns it)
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
        }

        // The extra reach above and below the pill (0 when the pill is already TouchFloor high), and beside it (0 when TouchFloor wide)
        public float Slop => _slop;
        public float SlopX => _slopX;

        // The finger target: the pill's box and its hit strip (the drawing and its layout never change for it)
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
        [UxmlAttribute] public bool On { get => ClassListContains(Block + "--on"); set { EnableInClassList(Block + "--on", value); _words.Weight = value ? "bold" : "role"; } }
        [UxmlAttribute] public bool OverMedia { get => ClassListContains(Block + "--over-media"); set => EnableInClassList(Block + "--over-media", value); }

        // The icon sits in its own small disc at the pill's start (the V11 chat's «Show me on the wall», G-A)
        [UxmlAttribute] public bool IconDisc { get => ClassListContains(Block + "--icon-disc"); set => EnableInClassList(Block + "--icon-disc", value); }

        // The icon before the words (a UiIcons key), "" for none
        [UxmlAttribute]
        public string Icon
        {
            get => _icon?.Key ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _icon?.RemoveFromHierarchy(); _icon = null; return; }
                _icon ??= new TsIcon();
                _icon.Key = value;
                if (_icon.parent != this) Insert(IndexOf(_words), _icon);
            }
        }

        // A family's dot before the words (TsStatusDot family; familyClass "ts-dot--<family>", "" for the accent)
        public void Dot(bool shown, string familyClass = "")
        {
            if (!shown) { _dot?.RemoveFromHierarchy(); _dot = null; return; }
            if (_dot == null) { _dot = new TsStatusDot("family") { name = "dot" }; _dot.AddToClassList(Block + "__dot"); }
            _dot.Tone = familyClass.StartsWith(FamilyPrefix) ? familyClass.Substring(FamilyPrefix.Length) : "";
            Insert(IndexOf(_words), _dot);
        }

        public const string FamilyPrefix = "ts-dot--";

        // Its value after the words ("1x"), "" for none
        [UxmlAttribute]
        public string Value
        {
            get => _value?.Words ?? "";
            set
            {
                if (string.IsNullOrEmpty(value)) { _value?.RemoveFromHierarchy(); _value = null; return; }
                if (_value == null) { _value = new TsText("", "chip") { UnityBox = true, pickingMode = PickingMode.Ignore, Weight = "bold" }; _value.AddToClassList(Block + "__value"); Add(_value); }
                _value.Words = value;
            }
        }
    }
}
