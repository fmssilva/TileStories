// The Choice: a list or grid of options, the picked one marked.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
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

        public Button AddOption(string words, string line = "", string icon = "") => AddOption(words, line, icon, false);

        public Button AddOption(string words, string line, string icon, bool guide)
        {
            int index = _options.Count;
            var opt = new TsPressable(Block + "__opt", () => Select(index, true));
            opt.Presses(opt, UiCueRule.Select);
            TsParts.AddFrameAndRing(opt);
            ButtonStates.Hook(opt, () => WearOption(opt));
            if (icon != "" || guide)
            {
                VisualElement disc;
                if (guide) disc = new TsAvatarButton(AvatarBadgeRule.S) { BadgeShown = false };
                else disc = new TsIconButton(icon, "glass", "m");
                disc.name = "icon";
                disc.AddToClassList(Block + "__icon");
                disc.Query<VisualElement>().ForEach(e => e.pickingMode = PickingMode.Ignore);
                disc.focusable = false;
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
            mark.Add(new TsIcon(TsIcons.Check) { Bold = true });
            ButtonStates.Hook(mark, () => ButtonStates.Wear(mark, mark, ButtonStateRule.PickPrefix + "badge", size: "round"));
            opt.Add(mark);
            _options.Add(opt);
            Add(opt);
            return opt;
        }

        private void WearOption(Button opt) =>
            TsSurface.Wear(opt, ComponentPicks.Of(opt, _options.IndexOf(opt) == _selected ? ComponentPicks.ChoiceOn : ComponentPicks.Choice), "m");

        public int Selected => _selected;

        public void Select(int index, bool raise = false)
        {
            _selected = index;
            for (int i = 0; i < _options.Count; i++) _options[i].EnableInClassList(Block + "__opt--on", i == index);
            foreach (var o in _options) WearOption(o);
            if (raise) Picked?.Invoke(index);
        }
    }
}
