using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Card
{
    // The card's time chip (the Lab's world/time-card.js C3): while the wall shows another year than its home, a chip under the card's
    // hero says "In 1758" and its x takes the wall home (TimeMover.Card). It reads the wall's one TimeState and follows it; at home it
    // is hidden. Placed after the stack's first slot (the hero) each time the card shows.
    public sealed class CardTimeChip
    {
        public const string ChipName = "ts-card-time-chip";

        private readonly Button _chip;
        private TimeState _state;
        private CardStrings _strings;

        public VisualElement Root => _chip;
        public bool IsShown => _chip.style.display == DisplayStyle.Flex;
        public string Text => _chip.text;

        public CardTimeChip()
        {
            _chip = new Button(GoHome) { name = ChipName };
            _chip.AddToClassList("ts-card-time-chip");
            _chip.style.display = DisplayStyle.None;
        }

        // Put the chip under the hero of the card the stack holds now, reading this clock in these words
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
            _chip.RemoveFromHierarchy();
            content.Insert(System.Math.Min(1, content.childCount), _chip);
            Refresh();
        }

        // The x: the wall goes home
        public void GoHome() => _state?.Home(TimeMover.Card);

        private void OnChanged(TimeMoved moved)
        {
            if (moved.Axis == TimeRule.YearsAxisId) Refresh();
        }

        private void Refresh()
        {
            var axis = _state?.Rule.Axis(TimeRule.YearsAxisId);
            bool away = axis != null && _state.Away();
            _chip.style.display = away ? DisplayStyle.Flex : DisplayStyle.None;
            if (!away || _strings == null) return;
            string year = TimeControlRule.TickWord(_state.Rule, axis.stops[TimeRule.StopAt(axis, _state.ValueOf(TimeRule.YearsAxisId))], _strings.Language);
            _chip.text = string.Format(_strings.Get(CardStrings.Keys.TimeChip), year) + "   ×";
            _chip.tooltip = _strings.Get(CardStrings.Keys.TimeChipBack);
        }
    }
}
