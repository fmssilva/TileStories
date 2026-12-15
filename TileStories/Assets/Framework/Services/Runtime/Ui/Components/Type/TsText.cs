using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A line of words in one type role, on its size token.
    // A line of words in one type role (the Lab's components/type.js "type"): Display XL, Display, Title, Heading, Body, Label, Chip,
    // Caption, Eyebrow, Stat, Ornament. Type.uss gives each its size token, weight and ink; the display roles take the theme's display
    // face through the generated sheet (the theme's display selectors), every size follows the text step. USS has no text-transform:
    // an eyebrow in caps (Premium's eyebrow option, --ts-type-caps: 1 on it) is upper-cased here. A display role shrinks until its longest word
    // fits its column (DisplayFitRule, AT-118).
    [UxmlElement]
    public partial class TsText : Label
    {
        public const string Block = "ts-type";
        public static readonly string[] Roles = { "display-xl", "display", "title", "heading", "body", "label", "chip", "caption", "eyebrow", "stat", "ornament" };
        private static readonly CustomStyleProperty<float> CapsProperty = new("--ts-type-caps");
        public const string CapsClass = Block + "--caps";

        private string _role = "body", _words = "", _fitLook = "";
        private bool _caps, _fitted;
        private float _fitWidth = -1f;

        public TsText() : this("", "body") { }

        [UxmlAttribute] public bool Caps { get => ClassListContains(CapsClass); set => EnableInClassList(CapsClass, value); }

        public TsText(string words, string role = "body")
        {
            AddToClassList(Block);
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

        private void Show() => text = _caps ? _words.ToUpperInvariant() : _words;
    }
}
