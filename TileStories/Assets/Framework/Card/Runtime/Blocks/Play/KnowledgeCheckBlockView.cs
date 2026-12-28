// The knowledge_check block (_3.1 Tier 3): questions one at a time, unscored.
// The answer is kept (CardLocalState) and never retried. multiple_choice: a TsChoice list; image_choice: a TsChoice grid, a
// picture in each; true_false_swipe: the statement on a TsPanel the visitor swipes (right True, left False) or answers by choice.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class KnowledgeCheckBlockView : IBlockView
    {
        public sealed class Choice
        {
            public Button Button;
            public Label Text;
            public CardImage Image;
            public TsIcon Mark;
            public int Index;
        }

        public VisualElement Root { get; }
        public TsText Counter { get; }
        public VisualElement Stage { get; }
        public TsPanel Card { get; }
        public TsText Prompt { get; }
        public TsText SwipeHint { get; }
        public TsChoice ChoicesRow { get; }
        public TsPanel Result { get; }
        public TsBeside VerdictRow { get; }
        public TsIcon VerdictMark { get; }
        public TsText Verdict { get; }
        public TsText Explanation { get; }
        public TsPager Nav { get; }
        public TsButton Previous => Nav.Previous;
        public TsButton Next => Nav.Next;
        public IReadOnlyList<Choice> Choices => _choices;

        public int Index { get; private set; }
        public int Count => _questions.Count;
        public int Chosen => Index >= 0 && Index < _chosen.Count ? _chosen[Index] : -1;
        public bool Answered => Chosen >= 0;
        public bool IsSwiping => _swipe.IsClaimed;

        private readonly List<KnowledgeCheckRule.Question> _questions = new();
        private readonly List<int> _chosen = new();
        private readonly List<Choice> _choices = new();
        private readonly List<CardImage> _images = new();
        private CardStrings _strings;
        private CardLocalState _state;
        private IMediaSource _media;
        private string _poiId = "";
        private string _blockKey = "";
        private string _variant = "";
        private string _variantClass;
        private bool _swipes;
        private readonly SwipeGrab _swipe;

        public KnowledgeCheckBlockView()
        {
            Root = new VisualElement { name = "card-quiz" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-quiz");
            Counter = new TsText("", "caption") { Quiet = true };
            Stage = new VisualElement { name = "card-quiz-stage" };
            Card = new TsPanel("solid") { pickingMode = PickingMode.Ignore };
            Prompt = new TsText("", "heading") { pickingMode = PickingMode.Ignore };
            SwipeHint = new TsText("", "caption") { Quiet = true, pickingMode = PickingMode.Ignore };
            ChoicesRow = new TsChoice("list");
            ChoicesRow.Picked += Answer;
            VerdictMark = new TsIcon(TsIcons.Check) { Bold = true };
            Verdict = new TsText("", "heading");
            Explanation = new TsText("", "body");
            VerdictRow = new TsBeside(VerdictMark, centred: true);
            VerdictRow.Add(Verdict);
            Result = new TsPanel("nested");
            Result.Add(VerdictRow);
            Result.Add(Explanation);
            Nav = new TsPager();
            Nav.Turned += Show;
            Root.Add(Counter);
            Root.Add(Stage);
            Root.Add(ChoicesRow);
            Root.Add(Result);
            Root.Add(Nav);
            _swipe = new SwipeGrab(Stage, travel => _swipes && !Answered && _questions.Count > 0 && SwipeGrabRule.ClaimsPointer(travel));
            _swipe.Moved += OnSwipeMoved;
            _swipe.Released += OnSwipeReleased;
            _swipe.Cancelled += EndSwipe;
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variant = context.Variant;
            _variantClass = "card-quiz--" + _variant;
            Root.AddToClassList(_variantClass);
            _swipes = _variant == BuiltInBlocks.KnowledgeCheckTrueFalseSwipe;
            _strings = context.Strings;
            _state = context.State;
            _media = context.Media;
            _poiId = context.Poi?.id ?? "";
            _blockKey = instance.key ?? "";
            _questions.AddRange(KnowledgeCheckRule.Questions(instance, _variant, context.At));
            int firstOpen = -1;
            for (int i = 0; i < _questions.Count; i++)
            {
                int stored = _state?.Answer(_poiId, _blockKey, _questions[i].Row) ?? -1;
                _chosen.Add(stored >= 0 && stored < _questions[i].Options.Count ? stored : -1);
                if (firstOpen < 0 && _chosen[i] < 0) firstOpen = i;
            }
            SwipeHint.Words = _strings?.Get(CardStrings.Keys.KnowledgeSwipeHint) ?? "";
            Previous.Words = _strings?.Get(CardStrings.Keys.KnowledgePrevious) ?? "";
            Next.Words = _strings?.Get(CardStrings.Keys.KnowledgeNext) ?? "";
            VisualElement holder = _swipes ? Card : Stage;
            if (_swipes) Stage.Add(Card);
            else Card.RemoveFromHierarchy();
            holder.Add(Prompt);
            holder.Add(SwipeHint);
            ChoicesRow.Layout = _swipes || _variant == BuiltInBlocks.KnowledgeCheckImageChoice ? "grid" : "list";
            Show(firstOpen >= 0 ? firstOpen : 0);
        }

        public void Unbind()
        {
            EndSwipe();
            foreach (var image in _images) image.Clear(null);
            ClearChoices();
            _questions.Clear();
            _chosen.Clear();
            Index = 0;
            _state = null;
            _media = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void Show(int index)
        {
            if (_questions.Count == 0) return;
            Index = Mathf.Clamp(index, 0, _questions.Count - 1);
            var question = _questions[Index];
            Prompt.Words = question.Text;
            string format = _strings?.Get(CardStrings.Keys.KnowledgeQuestionOf) ?? "";
            Counter.Words = string.Format(System.Globalization.CultureInfo.InvariantCulture, format, Index + 1, _questions.Count);
            Counter.style.display = _questions.Count > 1 ? DisplayStyle.Flex : DisplayStyle.None;
            ClearChoices();
            for (int i = 0; i < question.Options.Count; i++) AddChoice(i, question.Options[i]);
            Nav.ShowNav(Index, _questions.Count);
            ShowVerdict(question, Chosen);
        }

        public void Answer(int choice)
        {
            if (_questions.Count == 0) return;
            if (Answered) { ChoicesRow.Select(-1); return; }
            var question = _questions[Index];
            if (choice < 0 || choice >= question.Options.Count) return;
            _chosen[Index] = choice;
            _state?.SetAnswer(_poiId, _blockKey, question.Row, choice);
            ShowVerdict(question, choice);
        }

        private void ShowVerdict(KnowledgeCheckRule.Question question, int chosen)
        {
            bool answered = chosen >= 0;
            bool right = answered && KnowledgeCheckRule.IsCorrect(question, chosen);
            ChoicesRow.Select(-1);
            ChoicesRow.Verdict(answered ? question.Correct : -1, answered && !right ? chosen : -1);
            VerdictMark.Function = right ? TsIcons.Check : TsIcons.Close;
            Result.style.display = answered ? DisplayStyle.Flex : DisplayStyle.None;
            SwipeHint.style.display = _swipes && !answered ? DisplayStyle.Flex : DisplayStyle.None;
            Verdict.Words = _strings?.Get(right ? CardStrings.Keys.KnowledgeCorrect : CardStrings.Keys.KnowledgeWrong) ?? "";
            Explanation.Words = answered ? question.Explanation : "";
        }

        private void AddChoice(int index, KnowledgeCheckRule.Option option)
        {
            bool pictures = _variant == BuiltInBlocks.KnowledgeCheckImageChoice;
            string words = option.Text;
            if (_swipes) words = _strings?.Get(index == KnowledgeCheckRule.ChoiceTrue ? CardStrings.Keys.KnowledgeTrue : CardStrings.Keys.KnowledgeFalse) ?? "";
            var button = ChoicesRow.AddOption(words);
            button.tooltip = words;
            var choice = new Choice
            {
                Index = index,
                Button = button,
                Text = button.Q<Label>(className: TsChoice.Block + "__words"),
                Mark = button.Q(className: TsChoice.Block + "__mark")?.Q<TsIcon>(),
            };
            choice.Text.style.display = words.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            while (_images.Count <= index) _images.Add(new CardImage(TsChoice.PictureClass));
            choice.Image = _images[index];
            choice.Image.Root.pickingMode = PickingMode.Ignore;
            choice.Image.Root.style.display = pictures ? DisplayStyle.Flex : DisplayStyle.None;
            if (pictures)
            {
                button.Insert(0, choice.Image.Root);
                choice.Image.Show(_media, option.Image, _strings);
            }
            _choices.Add(choice);
        }

        private void ClearChoices()
        {
            foreach (var choice in _choices) choice.Image.Root.RemoveFromHierarchy();
            ChoicesRow.ClearOptions();
            _choices.Clear();
        }

        private void OnSwipeMoved(Vector2 travel) => Stage.style.translate = new Translate(travel.x, 0f);

        private void OnSwipeReleased(Vector2 travel)
        {
            EndSwipe();
            int choice = KnowledgeCheckRule.SwipeChoice(travel, Stage.layout.width);
            if (choice >= 0) Answer(choice);
        }

        private void EndSwipe() => Stage.style.translate = StyleKeyword.Null;
    }
}
