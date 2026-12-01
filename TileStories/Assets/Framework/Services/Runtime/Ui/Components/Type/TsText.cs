using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A line of words in one type role, on its size token.
    // A line of words in one type role (the Lab's components/type.js "type"): Display XL, Display, Title, Heading, Body, Label, Chip,
    // Caption, Eyebrow, Stat, Ornament. Type.uss gives each its size token, weight and ink; the display roles take the theme's display
    // face through the generated sheet (the theme's display selectors), every size follows the text step. USS has no text-transform:
    // an eyebrow in caps (Premium's eyebrow option, --ts-type-caps: 1 on it) is upper-cased here.
    [UxmlElement]
    public partial class TsText : Label
    {
        public const string Block = "ts-type";
        public static readonly string[] Roles = { "display-xl", "display", "title", "heading", "body", "label", "chip", "caption", "eyebrow", "stat", "ornament" };
        private static readonly CustomStyleProperty<float> Caps = new("--ts-type-caps");

        private string _role = "body", _words = "";
        private bool _caps;

        public TsText() : this("", "body") { }

        public TsText(string words, string role = "body")
        {
            AddToClassList(Block);
            Role = role;
            Words = words;
            RegisterCallback<CustomStyleResolvedEvent>(e =>
            {
                _caps = e.customStyle.TryGetValue(Caps, out float c) && c > 0f;
                Show();
            });
        }

        // The words as written (the label shows them upper-cased when the look's eyebrow is caps)
        [UxmlAttribute]
        public string Words
        {
            get => _words;
            set { _words = value ?? ""; Show(); }
        }

        [UxmlAttribute]
        public string Role
        {
            get => _role;
            set { _role = Array.IndexOf(Roles, value) >= 0 ? value : "body"; TsParts.Modifier(this, Block, Roles, _role); }
        }

        private void Show() => text = _caps ? _words.ToUpperInvariant() : _words;
    }
}
