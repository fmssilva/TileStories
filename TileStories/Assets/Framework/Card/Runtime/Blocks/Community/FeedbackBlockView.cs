// The feedback block (_3.1 Tier 3): one question, answered once.
// Thumbs (two tonal TsButtons with words) or stars (five plain TsIconButtons, filled up to the vote) in a TsButtonStack; the question
// is the block's, else the card's words; the vote is remembered (CardLocalState) and reported (CardEvent).
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class FeedbackBlockView : IBlockView
    {
        public sealed class Vote
        {
            public VisualElement Button;
            public TsButton Thumb;
            public TsIcon Glyph;
            public Label Text;
            public int Value;
        }

        public VisualElement Root { get; }
        public Label Question { get; }
        public VisualElement Row { get; }
        public Label Thanks { get; }
        public IReadOnlyList<Vote> Votes => _shown;

        public int Voted { get; private set; } = -1;

        private readonly ElementPool<Vote> _thumbs, _stars;
        private readonly List<Vote> _shown = new();
        private CardStrings _strings;
        private CardLocalState _state;
        private ICardEvents _events;
        private string _wallId = "";
        private string _poiId = "";
        private string _blockKey = "";
        private string _variant = "";
        private string _variantClass;

        public FeedbackBlockView()
        {
            Root = new VisualElement { name = "card-feedback" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-feedback");
            _thumbs = new ElementPool<Vote>(_ => NewThumb(), vote => vote.Button.RemoveFromHierarchy());
            _stars = new ElementPool<Vote>(_ => NewStar(), vote => vote.Button.RemoveFromHierarchy());
            Question = new TsText("", "heading");
            Row = new TsButtonStack();
            Thanks = new TsText("", "body");
            Root.Add(Question);
            Root.Add(Row);
            Root.Add(Thanks);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variant = context.Variant;
            _variantClass = "card-feedback--" + _variant;
            Root.AddToClassList(_variantClass);
            _strings = context.Strings;
            _state = context.State;
            _events = context.Events;
            _wallId = context.State?.WallId ?? context.Taxonomy?.wall_id ?? "";
            _poiId = context.Poi?.id ?? "";
            _blockKey = instance.key ?? "";
            bool stars = _variant == BuiltInBlocks.FeedbackStars;
            var read = new BlockFieldReader(instance, context.At);
            string own = read.Text(BuiltInBlocks.FeedbackQuestionField);
            Question.text = own.Length > 0 ? own : _strings?.Get(stars ? CardStrings.Keys.FeedbackStarsQuestion : CardStrings.Keys.FeedbackThumbsQuestion) ?? "";
            Question.style.display = Question.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Thanks.text = _strings?.Get(CardStrings.Keys.FeedbackThanks) ?? "";

            if (stars)
                for (int star = 1; star <= FeedbackRule.StarCount; star++) Add(star, TsIcons.Rating);
            else
            {
                Add(FeedbackRule.ThumbUp, TsIcons.ThumbUp);
                Add(FeedbackRule.ThumbDown, TsIcons.ThumbDown);
            }
            Voted = FeedbackRule.Stored(_variant, _state?.Vote(_poiId, _blockKey) ?? -1);
            ShowVoted();
        }

        public void Unbind()
        {
            _thumbs.ReleaseAll();
            _stars.ReleaseAll();
            _shown.Clear();
            Voted = -1;
            _state = null;
            _events = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void Cast(int value)
        {
            if (Voted >= 0 || !FeedbackRule.IsValid(_variant, value)) return;
            Voted = value;
            _state?.SetVote(_poiId, _blockKey, value);
            _events?.Raise(new CardEvent(CardEventKinds.Feedback, _wallId, _poiId, _blockKey, _variant, FeedbackRule.EventValue(_variant, value)));
            ShowVoted();
        }

        private void ShowVoted()
        {
            bool voted = Voted >= 0;
            Root.EnableInClassList("card-feedback--voted", voted);
            bool stars = _variant == BuiltInBlocks.FeedbackStars;
            foreach (var vote in _shown)
            {
                bool on = voted && (stars ? vote.Value <= Voted : vote.Value == Voted);
                if (vote.Thumb != null) vote.Thumb.Strong = on;
                vote.Glyph.Filled = on;
            }
            Thanks.style.display = voted ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Add(int value, string shape)
        {
            bool stars = shape == TsIcons.Rating;
            var vote = stars ? _stars.Take() : _thumbs.Take();
            vote.Value = value;
            if (vote.Thumb != null)
            {
                vote.Thumb.Icon = shape;
                vote.Text.text = _strings?.Get(value == FeedbackRule.ThumbUp ? CardStrings.Keys.FeedbackThumbUp : CardStrings.Keys.FeedbackThumbDown) ?? "";
            }
            vote.Glyph = vote.Button.Q<TsIcon>();
            vote.Button.tooltip = stars
                ? string.Format(System.Globalization.CultureInfo.InvariantCulture, _strings?.Get(CardStrings.Keys.FeedbackStar) ?? "", value, FeedbackRule.StarCount)
                : vote.Text.text;
            Row.Add(vote.Button);
            _shown.Add(vote);
        }

        private Vote NewThumb()
        {
            var button = new TsButton { Act = TsButton.SecondaryAct };
            var vote = new Vote { Button = button, Thumb = button, Text = button.Q<Label>(className: TsButton.Block + "__words") };
            button.clicked += () => Cast(vote.Value);
            return vote;
        }

        private Vote NewStar()
        {
            Vote vote = null;
            var button = new TsIconButton(TsIcons.Rating, clicked: () => Cast(vote.Value)) { Act = TsIconButton.QuietAct };
            vote = new Vote { Button = button, Text = new TsText("", "caption") };
            return vote;
        }
    }
}
