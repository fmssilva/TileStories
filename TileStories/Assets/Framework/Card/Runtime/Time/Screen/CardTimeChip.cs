// The card's time chip: "In 1758 ×" under the hero while the wall is away.
// A kit TsChip in a TsChipRow; it reads the wall's one TimeState, and its tap takes the wall home (TimeMover.Card).
// Hidden at home; placed after the stack's first slot (the hero) each time the card shows.
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Card
{
    public sealed class CardTimeChip
    {
        public const string ChipName = "ts-card-time-chip";

        private readonly TsChipRow _row;
        private readonly TsChip _chip;
        private TimeState _state;
        private CardStrings _strings;

        public VisualElement Root => _row;
        public TsChip Chip => _chip;
        public bool IsShown => _row.style.display == DisplayStyle.Flex;
        public string Text => _chip.Words;

        public CardTimeChip()
        {
            _chip = new TsChip("", "suggestion", clicked: GoHome) { name = ChipName, Icon = TsIcons.Close, IconAtEnd = true };
            _row = new TsChipRow(true) { name = ChipName + "-row" };
            _row.Add(_chip);
            _row.style.display = DisplayStyle.None;
        }

        public void Bind(BlockStackView stack, TimeState state, CardStrings strings)
        {
            if (_state != state)
            {
                if (_state != null) _state.Changed -= OnChanged;
                _state = state;
                if (_state != null) _state.Changed += OnChanged;
            }
            _strings = strings;
            var content = stack.Scroll.contentContainer;
            _row.RemoveFromHierarchy();
            content.Insert(System.Math.Min(1, content.childCount), _row);
            Refresh();
        }

        public void GoHome() => _state?.Home(TimeMover.Card);

        private void OnChanged(TimeMoved moved)
        {
            if (moved.Axis == _state?.Rule.YearsId) Refresh();
        }

        private void Refresh()
        {
            var axis = _state?.Rule.YearsAxis;
            bool away = axis != null && _state.Away();
            _row.style.display = away ? DisplayStyle.Flex : DisplayStyle.None;
            if (!away || _strings == null) return;
            string year = TimeControlRule.TickWord(_state.Rule, axis.stops[TimeRule.StopAt(axis, _state.ValueOf(axis.id))], _strings.Language, AppWords.Audience);
            _chip.Words = string.Format(_strings.Get(CardStrings.Keys.TimeChip), year);
            _chip.tooltip = _strings.Get(CardStrings.Keys.TimeChipBack);
        }
    }
}
