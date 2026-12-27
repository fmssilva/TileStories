// The feedback block (_3.1 Tier 3): one question, answered once.
// Thumbs (up and down, each with its words) or stars (one to five, filled up to the vote); the question is the block's, else the card's
// words; the vote is remembered (CardLocalState) and reported (CardEvent); icons by function (Rating, ThumbUp, ThumbDown).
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
            public TsButton Button;
            public TsIcon Glyph;
            public Label Text;
            public int Value;
        }

        public VisualElement Root { get; }
        public Label Question { get; }
        public VisualElement Row { get; }
        public Label Thanks { get; }
        public IReadOnlyList<Vote> Votes => _votes.Shown;

        public int Voted { get; private set; } = -1;

        private readonly ElementPool<Vote> _votes;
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
            _votes = new ElementPool<Vote>(_ => NewVote(), vote => vote.Button.RemoveFromHierarchy());
            Question = new Label();
            Question.AddToClassList("card-feedback__question");
            Row = new VisualElement();
            Row.AddToClassList("card-feedback__row");
            Thanks = new Label();
            Thanks.AddToClassList("card-feedback__thanks");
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
            _votes.ReleaseAll();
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
            foreach (var vote in _votes.Shown)
            {
                bool on = voted && (stars ? vote.Value <= Voted : vote.Value == Voted);
                vote.Button.Strong = on && !stars;
                vote.Glyph.Filled = on;
            }
            Thanks.style.display = voted ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Add(int value, string shape)
        {
            var vote = _votes.Take();
            vote.Value = value;
            vote.Glyph.Key = shape;
            bool stars = shape == TsIcons.Rating;
            vote.Button.Kind = stars ? "text" : "tonal";
            vote.Button.Icon = stars ? "" : value == FeedbackRule.ThumbUp ? TsIcons.ThumbUp : TsIcons.ThumbDown;
            vote.Glyph.style.display = stars ? DisplayStyle.Flex : DisplayStyle.None;
            vote.Text.text = stars ? "" : _strings?.Get(value == FeedbackRule.ThumbUp ? CardStrings.Keys.FeedbackThumbUp : CardStrings.Keys.FeedbackThumbDown) ?? "";
            vote.Text.style.display = stars ? DisplayStyle.None : DisplayStyle.Flex;
            string named = stars
                ? string.Format(System.Globalization.CultureInfo.InvariantCulture, _strings?.Get(CardStrings.Keys.FeedbackStar) ?? "", value, FeedbackRule.StarCount)
                : vote.Text.text;
            vote.Button.tooltip = named;
            Row.Add(vote.Button);
        }

        private Vote NewVote()
        {
            var button = new TsButton("", "tonal", "m");
            var vote = new Vote { Button = button, Glyph = CardIconKeys.Glyph(TsIcons.Rating), Text = button.Q<Label>(className: TsButton.Block + "__words") };
            button.AddToClassList("card-feedback__vote");
            button.AddToClassList("card-tap");
            vote.Glyph.AddToClassList("card-feedback__glyph");
            button.Insert(0, vote.Glyph);
            button.clicked += () => Cast(vote.Value);
            return vote;
        }
    }
}
