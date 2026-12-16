using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Dialog: a question over a scrim, its words and one or two buttons.
    // The Dialog (the Lab's components/surfaces.js "dialog"): the scrim over the screen, then a panel centred on it (the drawer's max
    // width) holding its title, one or two lines and its one or two buttons (Actions: Side by side at the end, or Stacked full width;
    // the main one is the safe one, last). The panel wears the glass surface, size l (TsSurface: the extra-large radius).
    [UxmlElement]
    public partial class TsDialog : VisualElement
    {
        public const string Block = "ts-dialog";

        private readonly VisualElement _panel = new() { name = "panel" };
        private readonly TsText _title = new("", "heading") { UnityBox = true, name = "title", pickingMode = PickingMode.Ignore };
        private readonly TsText _body = new("", "body") { UnityBox = true, name = "body", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _actions = new() { name = "actions" };

        public TsDialog() : this("", "") { }

        public TsDialog(string title, string body)
        {
            AddToClassList(Block + "__scrim");
            var scrim = new TsVeil("scrim") { name = "scrim" };
            scrim.AddToClassList(TsRoughFrame.SeedSkip);
            Add(scrim);
            _panel.AddToClassList(Block);
            TsParts.AddFrameAndRing(_panel);
            TsSurface.Wear(_panel, "glass", "l");
            _title.AddToClassList(Block + "__title");
            _body.AddToClassList(Block + "__body");
            _actions.AddToClassList(Block + "__actions");
            _panel.Add(_title);
            _panel.Add(_body);
            _panel.Add(_actions);
            Add(_panel);
            Title = title;
            Body = body;
        }

        public VisualElement Panel => _panel;

        [UxmlAttribute] public string Title { get => _title.text; set => _title.text = value ?? ""; }
        [UxmlAttribute] public string Body { get => _body.text; set => _body.text = value ?? ""; }

        // Its buttons stacked full width (long words, a large text step)
        [UxmlAttribute] public bool Stacked { get => ClassListContains(Block + "--stacked"); set { EnableInClassList(Block + "--stacked", value); foreach (var b in _actions.Query<TsButton>().ToList()) b.Full = value; } }

        // Add a button (the safe one last: the main kind)
        public TsButton Action(string words, string kind = "main", Action clicked = null)
        {
            var button = new TsButton(words, kind, "m", clicked) { Full = Stacked };
            _actions.Add(button);
            return button;
        }
    }
}
