// The poll block: one question, two to six TsListRow options, one vote.
// The vote is kept (CardLocalState) and reported once (ICardEvents); after it, the visitor's choice (a tick, «Your choice»)
// and a thank-you. No backend: other visitors' shares come only from an IPollResults, as the row's TsProgress and percent.
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class PollBlockView : IBlockView
    {
        public sealed class OptionRow
        {
            public TsListRow Button;
            public VisualElement Fill => Button.Q(className: TsProgress.Block + "__fill");
            public Label Text;
            public TsIcon Mark;
            public Label Caption => Button.Q<Label>(className: TsListRow.Block + "__line");
            public TsText Percent;
            public int Row;
        }

        public VisualElement Root { get; }
        public TsText Question { get; }
        public VisualElement OptionsColumn { get; }
        public TsText Thanks { get; }
        public IReadOnlyList<OptionRow> Options => _rows.Shown;

        public int Voted { get; private set; } = -1;

        public bool ResultsShown { get; private set; }

        private readonly ElementPool<OptionRow> _rows;
        private readonly List<PollRule.Option> _options = new();
        private CardStrings _strings;
        private CardLocalState _state;
        private ICardEvents _events;
        private IPollResults _results;
        private string _wallId = "";
        private string _poiId = "";
        private string _blockKey = "";
        private string _variant = "";
        private string _variantClass;

        public PollBlockView()
        {
            Root = new VisualElement { name = "card-poll" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-poll");
            Question = new TsText("", "heading");
            OptionsColumn = new TsList();
            Thanks = new TsText("", "caption") { Quiet = true };
            Root.Add(Question);
            Root.Add(OptionsColumn);
            Root.Add(Thanks);
            _rows = new ElementPool<OptionRow>(_ => NewOptionRow(), row => row.Button.RemoveFromHierarchy());
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _variant = context.Variant;
            _variantClass = "card-poll--" + _variant;
            Root.AddToClassList(_variantClass);
            _strings = context.Strings;
            _state = context.State;
            _events = context.Events;
            _results = context.Service<IPollResults>();
            _wallId = context.State?.WallId ?? context.Taxonomy?.wall_id ?? "";
            _poiId = context.Poi?.id ?? "";
            _blockKey = instance.key ?? "";
            var read = new BlockFieldReader(instance, context.At);
            Question.Words = read.Text(BuiltInBlocks.PollQuestionField);
            Thanks.Words = _strings?.Get(CardStrings.Keys.PollThanks) ?? "";
            _options.AddRange(PollRule.Options(read));
            foreach (var option in _options)
            {
                var row = _rows.Take();
                row.Row = option.Row;
                row.Button.Words = option.Text;
                row.Button.tooltip = option.Text;
                OptionsColumn.Add(row.Button);
            }
            int stored = _state?.PollVote(_poiId, _blockKey) ?? -1;
            Voted = stored >= 0 && PollRule.IsShownRow(_options, stored) ? stored : -1;
            ShowVoted();
        }

        public void Unbind()
        {
            _rows.ReleaseAll();
            _options.Clear();
            Voted = -1;
            ResultsShown = false;
            _state = null;
            _events = null;
            _results = null;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
        }

        public void Vote(int row)
        {
            if (Voted >= 0 || !PollRule.IsShownRow(_options, row)) return;
            Voted = row;
            _state?.SetPollVote(_poiId, _blockKey, row);
            _events?.Raise(new CardEvent(CardEventKinds.Poll, _wallId, _poiId, _blockKey, _variant, PollRule.EventValue(row)));
            ShowVoted();
        }

        private void ShowVoted()
        {
            bool voted = Voted >= 0;
            Thanks.style.display = voted ? DisplayStyle.Flex : DisplayStyle.None;
            int[] shares = null;
            if (voted && _results != null && _results.TryGet(_wallId, _poiId, _blockKey, out var counts))
                shares = PollRule.Percentages(_options, counts);
            ResultsShown = shares != null;
            string percentFormat = _strings?.Get(CardStrings.Keys.PollPercent) ?? "";
            string yours = _strings?.Get(CardStrings.Keys.PollYourChoice) ?? "";
            var shown = _rows.Shown;
            for (int i = 0; i < shown.Count; i++)
            {
                var row = shown[i];
                bool mine = voted && row.Row == Voted;
                row.Button.Chosen = mine;
                row.Button.Line = mine ? yours : "";
                row.Mark.style.visibility = mine ? Visibility.Visible : Visibility.Hidden;
                row.Percent.style.display = ResultsShown ? DisplayStyle.Flex : DisplayStyle.None;
                row.Button.Progress = ResultsShown ? shares[i] / 100f : -1f;
                if (ResultsShown) row.Percent.Words = string.Format(System.Globalization.CultureInfo.InvariantCulture, percentFormat, shares[i]);
            }
        }

        private OptionRow NewOptionRow()
        {
            var button = new TsListRow("");
            var row = new OptionRow
            {
                Button = button,
                Text = button.WordsPart,
                Mark = new TsIcon(TsIcons.Check) { Bold = true },
                Percent = new TsText("", "label") { Weight = "bold" },
            };
            row.Mark.style.visibility = Visibility.Hidden;
            var end = new TsBeside(row.Mark, centred: true);
            end.Add(row.Percent);
            button.Trailing = end;
            button.Tapped += () => Vote(row.Row);
            return row;
        }
    }
}
