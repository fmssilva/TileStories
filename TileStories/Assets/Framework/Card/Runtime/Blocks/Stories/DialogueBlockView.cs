// The dialogue block: a conversation told one line at a time.
// Chat bubbles; Continue shows the next line, a line may offer up to three replies (DialogueRule), Start again begins it over;
// how far the visitor got is view state, never stored; the buttons are revealed in the card's scroll (TsScroll.Reveal).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class DialogueBlockView : IBlockView
    {
        public sealed class Bubble
        {
            public VisualElement Box;
            public Label Speaker;
            public Label Text;
        }

        public sealed class ChoiceButton
        {
            public Button Button;
            public Label Label;
        }

        public VisualElement Root { get; }
        public VisualElement Thread { get; }
        public VisualElement Actions { get; }
        public VisualElement ChoicesColumn { get; }
        public Button Continue { get; }
        public Button Again { get; }
        public IReadOnlyList<Bubble> Bubbles => _bubbles.Shown;
        public IReadOnlyList<ChoiceButton> Choices => _choices.Shown;

        public int Reached { get; private set; }

        public int Count => _lines.Count;

        public bool AwaitsChoice => _awaiting != null;

        private readonly List<DialogueRule.Line> _lines = new();
        private readonly ElementPool<Bubble> _bubbles = new(_ => NewBubble(), bubble => bubble.Box.RemoveFromHierarchy());
        private readonly ElementPool<ChoiceButton> _choices;
        private readonly Label _continueLabel;
        private readonly Label _againLabel;
        private CardStrings _strings;
        private string _variantClass;
        private DialogueRule.Line _awaiting;

        public DialogueBlockView()
        {
            Root = new VisualElement { name = "card-dialogue" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-dialogue");
            _choices = new ElementPool<ChoiceButton>(NewChoice, choice => choice.Button.RemoveFromHierarchy());
            Thread = new VisualElement();
            Thread.AddToClassList("card-dialogue__thread");
            Actions = new VisualElement();
            Actions.AddToClassList("card-dialogue__actions");
            ChoicesColumn = new VisualElement();
            ChoicesColumn.AddToClassList("card-dialogue__choices");
            (Continue, _continueLabel) = PillButton("card-dialogue__continue", ContinueTapped);
            (Again, _againLabel) = PillButton("card-dialogue__again", Restart);
            Actions.Add(ChoicesColumn);
            Actions.Add(Continue);
            Actions.Add(Again);
            Root.Add(Thread);
            Root.Add(Actions);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variantClass = "card-dialogue--" + context.Variant;
            Root.AddToClassList(_variantClass);
            _strings = context.Strings;
            _continueLabel.text = _strings?.Get(CardStrings.Keys.DialogueContinue) ?? "";
            _againLabel.text = _strings?.Get(CardStrings.Keys.DialogueAgain) ?? "";
            _lines.AddRange(DialogueRule.Lines(new BlockFieldReader(instance, context.At)));
            Restart();
        }

        public void Unbind()
        {
            ClearThread();
            _lines.Clear();
            _awaiting = null;
            Reached = 0;
            _strings = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void Restart()
        {
            ClearThread();
            _awaiting = null;
            Reached = 0;
            if (_lines.Count > 0) Say(_lines[Reached++], visitor: false);
            Refresh();
        }

        public void ContinueTapped()
        {
            if (_awaiting != null || Reached >= _lines.Count) return;
            Say(_lines[Reached++], visitor: false);
            Refresh();
            KeepActionsInView();
        }

        public void Pick(int index)
        {
            var line = _awaiting;
            if (line == null || index < 0 || index >= line.Choices.Count) return;
            _awaiting = null;
            var choice = line.Choices[index];
            AddBubble(_strings?.Get(CardStrings.Keys.DialogueYou) ?? "", choice.Label, visitor: true);
            if (choice.Reply.Length > 0) AddBubble(line.Speaker, choice.Reply, visitor: false);
            Refresh();
            KeepActionsInView();
        }

        private void Say(DialogueRule.Line line, bool visitor)
        {
            AddBubble(line.Speaker, line.Text, visitor);
            _awaiting = line.Choices.Count > 0 ? line : null;
        }

        private void Refresh()
        {
            _choices.ReleaseAll();
            if (_awaiting != null)
                for (int i = 0; i < _awaiting.Choices.Count; i++)
                {
                    var choice = _choices.Take();
                    choice.Label.text = _awaiting.Choices[i].Label;
                    choice.Button.tooltip = _awaiting.Choices[i].Label;
                    ChoicesColumn.Add(choice.Button);
                }
            bool ended = _awaiting == null && Reached >= _lines.Count;
            ChoicesColumn.style.display = _awaiting != null ? DisplayStyle.Flex : DisplayStyle.None;
            Continue.style.display = _awaiting == null && !ended ? DisplayStyle.Flex : DisplayStyle.None;
            Again.style.display = ended && _lines.Count > 1 ? DisplayStyle.Flex : DisplayStyle.None;
            Actions.style.display = _awaiting != null || !ended || _lines.Count > 1 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void KeepActionsInView()
        {
            Root.schedule.Execute(() => { if (Root.GetFirstAncestorOfType<ScrollView>() is { } scroll) TsScroll.Reveal(scroll, Actions); });
        }

        private void ClearThread()
        {
            _bubbles.ReleaseAll();
            _choices.ReleaseAll();
        }

        private void AddBubble(string speaker, string words, bool visitor)
        {
            var bubble = _bubbles.Take();
            bubble.Speaker.text = speaker;
            bubble.Speaker.style.display = speaker.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            bubble.Text.text = words;
            bubble.Box.EnableInClassList("card-dialogue__bubble--visitor", visitor);
            Thread.Add(bubble.Box);
        }

        private static Bubble NewBubble()
        {
            var bubble = new Bubble { Box = new VisualElement(), Speaker = new Label(), Text = new Label() };
            bubble.Box.AddToClassList("card-dialogue__bubble");
            bubble.Speaker.AddToClassList("card-dialogue__speaker");
            bubble.Text.AddToClassList("card-dialogue__text");
            bubble.Box.Add(bubble.Speaker);
            bubble.Box.Add(bubble.Text);
            return bubble;
        }

        private ChoiceButton NewChoice(int slot)
        {
            var choice = new ChoiceButton { Button = new Button(), Label = new Label { pickingMode = PickingMode.Ignore } };
            choice.Button.AddToClassList("card-dialogue__choice");
            choice.Button.AddToClassList("card-tap");
            choice.Label.AddToClassList("card-dialogue__choice-label");
            choice.Button.Add(choice.Label);
            choice.Button.clicked += () => Pick(slot);
            return choice;
        }

        private static (Button, Label) PillButton(string className, System.Action onClick)
        {
            var button = new Button(onClick);
            button.AddToClassList("card-pill");
            button.AddToClassList("card-tap");
            button.AddToClassList("card-dialogue__button");
            button.AddToClassList(className);
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("card-dialogue__button-label");
            button.Add(label);
            return (button, label);
        }
    }
}
