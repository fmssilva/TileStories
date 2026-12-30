// The dialogue block: a told conversation in TsBubbles, answered by choice.
// Continue / Start again TsButtons; up to three replies in a TsChoice (DialogueRule); progress is view state, never stored.
// The buttons are revealed in the card's scroll (TsScroll.Reveal).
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
            public TsBubble Box;
            public Label Speaker;
            public TextElement Text;
        }

        public sealed class ChoiceButton
        {
            public Button Button;
            public Label Label;
        }

        public VisualElement Root { get; }
        public VisualElement Thread { get; }
        public VisualElement Actions { get; }
        public TsChoice ChoicesColumn { get; }
        public TsButton Continue { get; }
        public TsButton Again { get; }
        public IReadOnlyList<Bubble> Bubbles => _bubbles.Shown;
        public IReadOnlyList<ChoiceButton> Choices => _choices;
        public int Reached { get; private set; }
        public int Count => _lines.Count;
        public bool AwaitsChoice => _awaiting != null;

        private readonly List<DialogueRule.Line> _lines = new();
        private readonly ElementPool<Bubble> _bubbles = new(_ => NewBubble(), bubble => bubble.Box.RemoveFromHierarchy());
        private readonly List<ChoiceButton> _choices = new();
        private CardStrings _strings;
        private string _variantClass;
        private DialogueRule.Line _awaiting;

        public DialogueBlockView()
        {
            Root = new VisualElement { name = "card-dialogue" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-dialogue");
            Thread = new VisualElement();
            Thread.AddToClassList(TsBubble.ThreadClass);
            Actions = new VisualElement();
            ChoicesColumn = new TsChoice("list");
            ChoicesColumn.Picked += Pick;
            Continue = new TsButton("", clicked: ContinueTapped);
            Again = new TsButton("", clicked: Restart) { Act = TsButton.SecondaryAct };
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
            Continue.Words = _strings?.Get(CardStrings.Keys.DialogueContinue) ?? "";
            Again.Words = _strings?.Get(CardStrings.Keys.DialogueAgain) ?? "";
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
            ClearChoices();
            if (_awaiting != null)
                foreach (var reply in _awaiting.Choices)
                {
                    var button = ChoicesColumn.AddOption(reply.Label);
                    button.tooltip = reply.Label;
                    _choices.Add(new ChoiceButton { Button = button, Label = button.Q<Label>(className: TsChoice.Block + "__words") });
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
            ClearChoices();
        }

        private void ClearChoices()
        {
            ChoicesColumn.ClearOptions();
            _choices.Clear();
        }

        private void AddBubble(string speaker, string words, bool visitor)
        {
            var bubble = _bubbles.Take();
            bubble.Box.Who = speaker;
            bubble.Box.Words = words;
            bubble.Box.Unsigned = speaker.Length == 0;
            bubble.Box.Mine = visitor;
            Thread.Add(bubble.Box);
        }

        private static Bubble NewBubble()
        {
            var box = new TsBubble("", "none", "") { Plain = true };
            return new Bubble { Box = box, Speaker = box.WhoText, Text = box.WordsText };
        }
    }
}
