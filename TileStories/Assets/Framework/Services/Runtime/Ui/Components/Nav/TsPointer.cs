using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Pointer: a place's tag at the screen's edge (chip, dot or arrow), tinted by its kind.
    // The Pointer (the Lab's components/nav.js "pointer"): a button that points at a place off screen -- a chip (arrow, dot, name, distance),
    // a dot or an arrow alone -- with a ringed target form. Premium: the app glass; Playful: a hand pill on the kind's role tint (Nav.uss),
    // resting a touch tilted (--ts-tilt, alternate pieces the other way: a loose sticker).
    [UxmlElement]
    public partial class TsPointer : Button
    {
        public const string Block = "ts-pointer";
        public static readonly string[] Looks = { "chip", "dot", "arrow" };
        public const int Kinds = 5;
        // Each kind's action role (its Playful tint: Buttons' role tokens, ButtonStateRule.Roles)
        public static readonly string[] KindRoles = { ButtonStateRule.Story, ButtonStateRule.Save, ButtonStateRule.Guide, ButtonStateRule.Media, ButtonStateRule.Play };
        private static float OddTilt => KitTheme.Number("--ts-pointer-odd-tilt");
        private static float EvenTilt => KitTheme.Number("--ts-pointer-even-tilt");
        public const string TiltToken = "--ts-tilt";

        private readonly TsText _name = new("", "chip") { UnityBox = true, name = "name", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsText _far = new("", "caption") { UnityBox = true, name = "far", pickingMode = PickingMode.Ignore, Weight = "bold" };
        // its dot: the kit's round mark in the place's colour (a family dot: the accent unless DotColour gives the place's)
        private readonly TsStatusDot _dot = new("family") { name = "dot" };
        private readonly TsIcon _arrow = TsChevron.Glyph(TsChevron.Right);
        private string _look = "chip";
        private bool _right;
        private int _kind = -1;

        public TsPointer() : this("") { }

        public TsPointer(string name, string far = "", Action clicked = null) : base(clicked)
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            TsBadge.Wear(this, "round", true);
            TsParts.AddFrameAndRing(this);
            TsParts.Volume(this);
            _dot.AddToClassList(Block + "__dot");
            _arrow.name = "arrow";
            _arrow.AddToClassList(Block + "__arrow");
            _name.AddToClassList(Block + "__name");
            _far.AddToClassList(Block + "__far");
            Name = name;
            Far = far;
            Rebuild();
            RegisterCallback<CustomStyleResolvedEvent>(_ => Tilt());
            RegisterCallback<GeometryChangedEvent>(_ => Tilt());
        }

        [UxmlAttribute] public string Name { get => _name.text; set => _name.text = value ?? ""; }

        [UxmlAttribute]
        public string Far
        {
            get => _far.text;
            set { _far.text = value ?? ""; _far.EnableInClassList(Block + "__far--none", string.IsNullOrEmpty(value)); }
        }

        [UxmlAttribute] public string Look { get => _look; set { _look = Array.IndexOf(Looks, value) >= 0 ? value : "chip"; TsParts.Modifier(this, Block, new[] { "look-chip", "look-dot", "look-arrow" }, "look-" + _look); Rebuild(); } }
        [UxmlAttribute] public bool Right { get => _right; set { _right = value; Rebuild(); } }
        [UxmlAttribute] public bool Target { get => ClassListContains(Block + "--target"); set => EnableInClassList(Block + "--target", value); }
        [UxmlAttribute] public bool ShowPressed { get => ClassListContains(TsParts.PressedClass); set => EnableInClassList(TsParts.PressedClass, value); }

        // The place's kind, 0-4 (the role tints in Playful); -1 none
        [UxmlAttribute]
        public int Kind
        {
            get => _kind;
            set
            {
                _kind = value >= 0 && value < Kinds ? value : -1;
                for (int k = 0; k < Kinds; k++) EnableInClassList(Block + "--role-" + KindRoles[k], k == _kind);
            }
        }

        // The arrow's turn in degrees (0 points right) and the dot's colour
        public float Angle { get => _arrow.resolvedStyle.rotate.angle.value; set { var turn = new Rotate(UnityEngine.UIElements.Angle.Degrees(value)); _arrow.style.rotate = turn; } }
        public Color DotColour { set => _dot.style.backgroundColor = value; }

        private void Rebuild()
        {
            _arrow.RemoveFromHierarchy();
            _dot.RemoveFromHierarchy();
            _name.RemoveFromHierarchy();
            _far.RemoveFromHierarchy();
            if (_look == "dot") { Add(_dot); return; }
            if (_look == "arrow") { Add(_arrow); return; }
            if (!_right) Add(_arrow);
            Add(_dot);
            Add(_name);
            Add(_far);
            if (_right) Add(_arrow);
        }

        // Rest tilted by the look's token: the odd pieces one way, the even the other
        private void Tilt()
        {
            float tilt = 0f;
            if (ThemeController.TryResolverFor(this, out var theme)) theme.TryNumber(TiltToken, out tilt);
            int at = parent?.IndexOf(this) ?? 0;
            style.rotate = new Rotate(UnityEngine.UIElements.Angle.Degrees(tilt * (at % 2 == 0 ? OddTilt : EvenTilt)));
        }
    }
}
