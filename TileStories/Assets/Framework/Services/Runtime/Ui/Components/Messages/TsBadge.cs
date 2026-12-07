using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Badge: a state in small words, a count dot, or a picture's tag.
    // The Badge and tag (the Lab's components/messages.js "badge"): a badge counts or names a state (accent, soft, and correct for
    // answers only: its wash, its ring and a check, F18); a count dot on the notify colour; a tag names a picture (Tags on a picture:
    // the Plate, which follows the mode, or the Dark glass; a tag on the hero's shade always takes the dark glass). Messages.uss.
    [UxmlElement]
    public partial class TsBadge : VisualElement
    {
        public const string Block = "ts-badge";
        public static readonly string[] Forms = { "accent", "soft", "correct", "dot", "tag" };

        private readonly Label _words = new() { name = "words", pickingMode = PickingMode.Ignore };
        private readonly TsIcon _check = new("check") { name = "check" };
        private string _form = "accent";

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
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }
        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : "accent"; TsParts.Modifier(this, Block, Forms, _form); } }

        // A tag on the dark glass (the Dark glass option, or a tag on the hero's shade)
        [UxmlAttribute] public bool Glass { get => ClassListContains(Block + "--glass"); set => EnableInClassList(Block + "--glass", value); }
    }
}
