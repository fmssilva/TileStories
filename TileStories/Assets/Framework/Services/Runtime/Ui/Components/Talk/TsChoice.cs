using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Choice: a list or grid of options, the picked one marked.
    // The Choice (the Lab's components/talk.js "choice"): a list or a grid of options, each its icon, words and a line under them, the
    // picked one ringed in the accent with a check (Premium) or on the accent frame (Playful's chip-on-up). Picking calls Picked with its
    // index; the host decides what it means (a style, an audience, an answer).
    [UxmlElement]
    public partial class TsChoice : VisualElement
    {
        public const string Block = "ts-choice";
        public static readonly string[] Layouts = { "list", "grid" };

        public event Action<int> Picked;

        private readonly List<Button> _options = new();
        private string _layout = "list";
        private int _selected = -1;

        public TsChoice() : this("list") { }

        public TsChoice(string layout)
        {
            AddToClassList(Block);
            Layout = layout;
        }

        [UxmlAttribute] public string Layout { get => _layout; set { _layout = Array.IndexOf(Layouts, value) >= 0 ? value : "list"; TsParts.Modifier(this, Block, Layouts, _layout); } }

        // Add one option: its words, a line under them ("" for none), an icon (a UiIcons key, "" for none)
        public Button AddOption(string words, string line = "", string icon = "")
        {
            int index = _options.Count;
            var opt = new Button(() => Select(index, true));
            opt.RemoveFromClassList(Button.ussClassName);
            opt.AddToClassList(Block + "__opt");
            TsParts.AddFrameAndRing(opt);
            TsSurface.Wear(opt, "card", "s");
            if (icon != "")
            {
                var disc = new VisualElement { pickingMode = PickingMode.Ignore };
                disc.AddToClassList(Block + "__icon");
                disc.Add(new TsIcon(icon));
                opt.Add(disc);
            }
            var text = new VisualElement { pickingMode = PickingMode.Ignore };
            text.AddToClassList(Block + "__text");
            var w = new TsText(words, "label") { UnityBox = true, pickingMode = PickingMode.Ignore };
            w.AddToClassList(Block + "__words");
            text.Add(w);
            if (line != "")
            {
                var l = new TsText(line, "caption") { UnityBox = true, pickingMode = PickingMode.Ignore };
                l.AddToClassList(Block + "__sub");
                text.Add(l);
            }
            opt.Add(text);
            var mark = new VisualElement { pickingMode = PickingMode.Ignore };
            mark.AddToClassList(Block + "__mark");
            mark.Add(new TsIcon("check"));
            opt.Add(mark);
            _options.Add(opt);
            Add(opt);
            return opt;
        }

        // The picked option (-1 for none)
        public int Selected => _selected;

        // Pick option `index` (-1 clears); `raise` tells the host
        public void Select(int index, bool raise = false)
        {
            _selected = index;
            for (int i = 0; i < _options.Count; i++) _options[i].EnableInClassList(Block + "__opt--on", i == index);
            if (raise) Picked?.Invoke(index);
        }
    }
}
