using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Reconstruction label: a tag with an icon, its word and an optional AI mark, on a picture.
    // The Reconstruction label (the Lab's components/messages.js "recon"): a tag at a reconstruction's lower left on the dark glass in both
    // modes -- full (icon, word, the AI mark when asked), icon alone, or compact (smaller, icon alone); a tap opens How we know, inert
    // inside a control. Premium: the glass tag; Playful: its hand pill (Messages.uss).
    [UxmlElement]
    public partial class TsRecon : Button
    {
        public const string Block = "ts-recon";
        public static readonly string[] Forms = { "full", "icon", "compact" };

        private readonly TsText _words = new("", "small") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private readonly TsText _ai = new("", "small") { UnityBox = true, name = "ai", pickingMode = PickingMode.Ignore, Weight = "bold" };
        private string _form = "full";

        public TsRecon() : this("") { }

        public TsRecon(string words, string ai = "", Action clicked = null) : base(clicked)
        {
            RemoveFromClassList(ussClassName);
            AddToClassList(Block);
            TsBadge.Wear(this, "tag");
            Add(TsParts.Frame());
            var icon = new TsIcon("help") { name = "icon" };
            icon.pickingMode = PickingMode.Ignore;
            Add(icon);
            _words.AddToClassList(Block + "__w");
            Add(_words);
            _ai.AddToClassList(Block + "__ai");
            Add(_ai);
            Words = words;
            Ai = ai;
        }

        [UxmlAttribute] public string Words { get => _words.text; set => _words.text = value ?? ""; }

        [UxmlAttribute]
        public string Ai
        {
            get => _ai.text;
            set { _ai.text = value ?? ""; _ai.EnableInClassList(Block + "__ai--none", string.IsNullOrEmpty(value)); }
        }

        [UxmlAttribute] public string Form { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : "full"; TsParts.Modifier(this, Block, Forms, _form); } }

        // Inside a control (a quiz's answer): no tap of its own
        [UxmlAttribute] public bool Inert { get => ClassListContains(Block + "--inert"); set { EnableInClassList(Block + "--inert", value); pickingMode = value ? PickingMode.Ignore : PickingMode.Position; } }

        // The story's kind label (Imagined): the accent, in the caption's line
        [UxmlAttribute] public bool Imagined { get => ClassListContains(Block + "--kind-imagined"); set => EnableInClassList(Block + "--kind-imagined", value); }
    }
}
