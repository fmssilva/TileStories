// The Point marker: a numbered disc in its number's category colour.
// SurfaceRule.Category, white number and rim in every look; chosen = a blue line round the rim (--ts-surf-category-chosen, the same in the 4 looks) over a white glow (U-MD-B1-FIX, 21 Dec).
// A path marker shows its words instead of the disc.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPointMarker : Button
    {
        public const string Block = "ts-pointmarker", CategoryClass = Block + "--category-";

        private readonly VisualElement _chosen = new() { name = "chosen", pickingMode = PickingMode.Ignore };
        private readonly TsText _disc = new("", "caption") { UnityBox = true, name = "disc", pickingMode = PickingMode.Ignore, Weight = "bold", Align = "center" };
        private readonly TsHalo _blur = new() { Soft = true, name = "chosen-blur", SoftBlurFamily = SurfaceRule.CategoryGlow };
        private readonly TsHalo _ring = new() { Soft = true, name = "chosen-ring" };
        private TsButton _path;
        private int _number;

        public TsTap Answer { get; }

        public TsPointMarker() : this(1) { }

        public TsPointMarker(int number, Action clicked = null) : base(clicked)
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            text = "";
            _chosen.AddToClassList(Block + "__chosen");
            _chosen.Add(_blur);
            _chosen.Add(_ring);
            Add(_chosen);
            _disc.AddToClassList(Block + "__disc");
            Add(_disc);
            _disc.RegisterCallback<GeometryChangedEvent>(_ => Light());
            RegisterCallback<CustomStyleResolvedEvent>(_ => Light());
            Number = number;
            Answer = TsTap.Hook(this, null, _disc);
        }

        [UxmlAttribute] public int Number
        {
            get => _number;
            set
            {
                _number = value;
                _disc.text = value > 0 ? value.ToString() : "";
                string category = SurfaceRule.Category(value);
                foreach (string token in SurfaceRule.CategoryTokens)
                    EnableInClassList(CategoryClass + token.Substring(token.LastIndexOf('-') + 1), token == category);
            }
        }

        [UxmlAttribute] public bool Chosen { get => ClassListContains(Block + "--chosen"); set => EnableInClassList(Block + "--chosen", value); }

        public Color Colour => _disc.resolvedStyle.backgroundColor;
        public float Line => Finite(_disc.resolvedStyle.borderTopWidth);
        public float Half => Finite(_disc.resolvedStyle.width) / 2f + Line;
        public float Reach => Mathf.Max(Half, Finite(resolvedStyle.width) / 2f, Finite(resolvedStyle.height) / 2f);
        public TsHalo Ring => _ring;
        public TsHalo GlowHalo => _blur;

        private static float Finite(float v) => float.IsNaN(v) ? 0f : v;

        private void Light()
        {
            var rim = _disc.resolvedStyle.borderTopColor;
            _ring.BandWidth = _disc.resolvedStyle.borderTopWidth;
            _ring.SoftColour = ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(SurfaceRule.CategoryChosen, out var line) ? line : rim;
            _blur.SoftColour = rim;
        }

        [UxmlAttribute]
        public string Path
        {
            get => _path?.Words ?? "";
            set
            {
                bool on = !string.IsNullOrEmpty(value);
                EnableInClassList(Block + "--path", on);
                if (!on) { _path?.RemoveFromHierarchy(); _path = null; return; }
                if (_path == null)
                {
                    _path = new TsButton("", "glass", "s") { name = "path", Icon = TsIcons.Forward, pickingMode = PickingMode.Ignore };
                    _path.AddToClassList(Block + "__path");
                    _path.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
                    Add(_path);
                }
                _path.Words = value;
            }
        }
    }
}
