// The actions block: buttons that do something for the visitor (ActionsRule).
// circles: a TsGrid of named TsIconButtons; pill_row: wrapped secondary-act TsButtons; sticky_cta: one full-width TsButton on the CTA act (the decided lit gold),
// pinned to the footer. A button with no words reads its action's card text; an unknown action is left out.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class ActionsBlockView : IBlockView
    {
        public sealed class Action
        {
            public Button Button;
            public VisualElement Icon;
            public Label Label;
            public string Kind;
            public string Target = "";
        }

        public VisualElement Root { get; }
        public IReadOnlyList<Action> Actions => _actions;

        private readonly List<Action> _actions = new();
        private VisualElement _box;
        private string _variantClass;
        private IBlockHost _host;

        public ActionsBlockView()
        {
            Root = new VisualElement { name = "card-actions" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-actions");
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _host = context.Host;
            string variant = context.Variant;
            _variantClass = "card-actions--" + variant;
            Root.AddToClassList(_variantClass);
            _box = variant == BuiltInBlocks.ActionsCircles ? new TsGrid(4)
                : variant == BuiltInBlocks.ActionsPillRow ? new TsChipRow(true)
                : new VisualElement();
            Root.Add(_box);
            var read = new BlockFieldReader(instance, context.At);
            foreach (var button in ActionsRule.Buttons(read, variant, context.JumpTargets))
            {
                var action = new Action { Kind = button.Action, Target = button.Target };
                string words = ActionsRule.Words(button, context.Poi, context.At, context.Strings);
                string icon = CardIconKeys.KitKeyOf(button.Action);
                if (variant == BuiltInBlocks.ActionsCircles)
                {
                    var disc = new TsIconButton(icon, clicked: () => Run(action)) { Label = words, Named = true };
                    ((TsGrid)_box).Put(disc);
                    (action.Button, action.Icon, action.Label) = (disc, disc.Q<TsIcon>(), disc.Q<TsText>(className: TsIconButton.Block + "__label"));
                }
                else
                {
                    bool cta = variant != BuiltInBlocks.ActionsPillRow;
                    var pill = cta ? new TsButton(words, clicked: () => Run(action)) { Act = TsButton.CtaAct, Icon = icon, Full = true }
                        : new TsButton(words, clicked: () => Run(action)) { Icon = icon, Act = TsButton.SecondaryAct };
                    _box.Add(pill);
                    (action.Button, action.Icon, action.Label) = (pill, pill.Q<TsIcon>(), pill.Q<TsText>(className: TsButton.Block + "__words"));
                }
                _actions.Add(action);
            }
        }

        public void Unbind()
        {
            _actions.Clear();
            _box?.RemoveFromHierarchy();
            _box = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
            _host = null;
        }

        public void Run(Action action)
        {
            if (action.Kind == BuiltInBlocks.ActionShowOnWall) _host?.ShowOnWall();
            else if (action.Kind == BuiltInBlocks.ActionOpenBlock) _host?.ScrollToBlock(action.Target, BuiltInBlocks.ActionsKind);
        }
    }
}
