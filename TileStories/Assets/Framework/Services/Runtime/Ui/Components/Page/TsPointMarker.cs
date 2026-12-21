// The Point marker: a numbered disc in its number's category colour (SurfaceRule.Category, white number and rim in every look); chosen = the
// accent ring round the rim and a soft glow behind (U-MD-B1, 21 Dec: no link badge). A path marker shows its words instead of the disc.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsPointMarker : Button
    {
        public const string Block = "ts-pointmarker", CategoryClass = Block + "--category-";
        public const string GlowAccent = "accent", GlowWhite = "white";

        private readonly VisualElement _chosen = new() { name = "chosen", pickingMode = PickingMode.Ignore };
        private readonly TsText _disc = new("", "caption") { UnityBox = true, name = "disc", pickingMode = PickingMode.Ignore, Weight = "bold", Align = "center" };
        private readonly TsHalo _blur = new() { Soft = true, name = "chosen-blur" };
        private readonly TsHalo _ring = new() { Soft = true, name = "chosen-ring" };
        private TsButton _path;
        private int _number;
        private string _glow = GlowAccent;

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

        [UxmlAttribute] public string Glow { get => _glow; set { _glow = value == GlowWhite ? GlowWhite : GlowAccent; Light(); } }

        public Color Colour => _disc.resolvedStyle.backgroundColor;
        public TsHalo Ring => _ring;
        public TsHalo GlowHalo => _blur;

        private void Light()
        {
            var rim = _disc.resolvedStyle.borderTopColor;
            var accent = ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(SurfaceRule.Accent, out var a) ? a : rim;
            _ring.BandWidth = _disc.resolvedStyle.borderTopWidth;
            _ring.SoftColour = accent;
            _blur.SoftColour = _glow == GlowWhite ? rim : accent;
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
                    _path = new TsButton("", "glass", "s") { name = "path", Icon = "chev", pickingMode = PickingMode.Ignore };
                    _path.AddToClassList(Block + "__path");
                    _path.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
                    Add(_path);
                }
                _path.Words = value;
            }
        }
    }
}
