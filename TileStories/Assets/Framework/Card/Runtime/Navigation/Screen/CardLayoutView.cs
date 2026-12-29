using System;
using System.Collections.Generic;
using TileStories.Data;

namespace TileStories.Card
{
    // The card's layout applied to its stack: tabs and pages park the sections not shown.
    // A jump first shows its block's section, from the new section's top; the accordion closes the other rows (One At A Time).
    // CardLayoutRule decides; this class only moves the same bound slots, and a kind's view never learns the layout.
    public sealed class CardLayoutView
    {
        private readonly BlockStackView _stack;
        private CardNavModel _model;
        private CardNavigationSettings _settings;
        private string _shownKey;
        private string _poi;

        public string Effective { get; private set; } = CardOptions.LayoutScroll;

        public int ShownSection { get; private set; } = -1;

        public CardLayoutView(BlockStackView stack)
        {
            _stack = stack;
            _stack.ExpandedChanged += OnExpandedChanged;
        }

        public Func<string, bool> ParkedAtBind(CardNavModel model, BlockBindContext context)
        {
            string effective = CardLayoutRule.Effective(context?.Settings?.navigation, model);
            if (!CardLayoutRule.ParksSections(effective)) return null;
            int shown = SectionToShow(model, context?.Poi?.id);
            return key => !CardLayoutRule.ShowsWith(SectionOf(model, key), shown);
        }

        public void Bind(CardNavModel model, BlockBindContext context)
        {
            string poi = context?.Poi?.id;
            int shown = SectionToShow(model, poi);
            _model = model;
            _settings = context?.Settings?.navigation;
            _poi = poi;
            Effective = CardLayoutRule.Effective(_settings, model);
            _stack.Sheets.OpenerWords = CardLayoutRule.OpenerShowsWords(Effective);
            if (CardLayoutRule.ParksSections(Effective) && shown >= 0) Show(shown);
            else
            {
                ShownSection = -1;
                _shownKey = null;
                _stack.SetParked(null);
            }
        }

        public void Unbind()
        {
            _model = null;
            _settings = null;
            _poi = null;
            _shownKey = null;
            ShownSection = -1;
            Effective = CardOptions.LayoutScroll;
            _stack.Sheets.OpenerWords = true;
        }

        public void Show(int index)
        {
            if (_model == null || index < 0 || index >= _model.Sections.Count) return;
            ShownSection = index;
            _shownKey = _model.Sections[index].Key;
            var model = _model;
            _stack.SetParked(key => !CardLayoutRule.ShowsWith(SectionOf(model, key), index));
        }

        public void PrepareJump(string blockKey, int section)
        {
            if (_model == null) return;
            if (CardLayoutRule.ShowsSectionBeforeJump(Effective) && section >= 0 && section != ShownSection)
            {
                TileStories.Services.TsScroll.Place(_stack.Scroll, 0f);
                Show(section);
            }
            bool closedRow = _stack.CompactRowOf(blockKey) != null && !_stack.IsExpanded(blockKey);
            if (CardLayoutRule.OpensRowBeforeJump(closedRow)) _stack.Expand(blockKey);
        }

        public int SpySection(int measured) => CardLayoutRule.SpySection(Effective, ShownSection, measured);

        public string SpyBlock(string measured)
        {
            bool shownValid = _model != null && ShownSection >= 0 && ShownSection < _model.Sections.Count;
            string first = shownValid ? _model.Sections[ShownSection].Targets[0] : null;
            bool onShown = shownValid && measured != null && SectionOf(_model, measured) == ShownSection;
            return CardLayoutRule.SpyBlock(Effective, measured, onShown, first);
        }

        public IEnumerable<ContentSeenRule.Section> Reading(Func<string, bool> viewed)
        {
            if (_model == null) yield break;
            var seen = new List<bool>();
            var closedRow = new List<bool>();
            foreach (var section in _model.Sections)
            {
                if (!_stack.IsParked(section.Targets[0]))
                {
                    yield return new ContentSeenRule.Section(shownNow: true, readToItsEnd: false);
                    continue;
                }
                seen.Clear();
                closedRow.Clear();
                foreach (string target in section.Targets)
                {
                    seen.Add(viewed(target));
                    closedRow.Add(_stack.CompactRowOf(target) != null && !_stack.IsExpanded(target));
                }
                yield return new ContentSeenRule.Section(shownNow: false, ContentSeenRule.ReadToItsEnd(seen, closedRow));
            }
        }

        private void OnExpandedChanged(string key)
        {
            if (!_stack.IsExpanded(key)) return;
            var open = new List<string>(_stack.OpenRows);
            foreach (string other in AccordionRule.ClosedByOpening(open, key, CardLayoutRule.OneOpenAtATime(_settings)))
                _stack.CollapseFor(other, key);
        }

        private int SectionToShow(CardNavModel model, string poi)
        {
            if (model == null || model.Sections.Count == 0) return -1;
            if (poi != null && poi == _poi && _shownKey != null)
                for (int i = 0; i < model.Sections.Count; i++)
                    if (model.Sections[i].Key == _shownKey) return i;
            return 0;
        }

        private static int SectionOf(CardNavModel model, string blockKey)
        {
            for (int i = 0; i < model.Sections.Count; i++)
                foreach (string target in model.Sections[i].Targets)
                    if (target == blockKey) return i;
            return -1;
        }
    }
}
