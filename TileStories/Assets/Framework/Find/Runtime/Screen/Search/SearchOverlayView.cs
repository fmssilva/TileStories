using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Find
{
    // The search field: the kit's search box, its in-field tools (voice, Filters), the suggestions.
    // Spec _2.6 sections 5, 12, 13. It reports what the visitor does and decides nothing about results. "dynamic" search reports the query after a short pause in
    // typing, "explicit" only on Enter. Plain C#: built into the parent the search UI hands it.
    public sealed class SearchOverlayView
    {
        public const long DebounceMs = 150;
        public const string FieldName = "search-field", MicName = "search-mic", FiltersName = "search-filters";

        public VisualElement Root => Field;
        public TsField Field { get; }
        public VisualElement Suggestions { get; }

        public event Action<string> QueryChanged;
        public event Action<string> Submitted;
        public event Action FiltersPressed;
        public event Action MicPressed;

        private readonly TextField _input;
        private readonly TsIconButton _mic;
        private readonly TsIconButton _filters;
        private readonly TsProgress _listenBar;
        private IVisualElementScheduledItem _pending;
        private bool _dynamic = true;

        public SearchOverlayView(VisualElement parent)
        {
            Field = new TsField("search", AppWords.Get("main_search_ph")) { name = "search-bar", Context = "chrome", Material = "glass" };
            Field.AddToClassList("search-bar");
            _input = Field.Input;
            _input.name = FieldName;
            _input.RegisterValueChangedCallback(evt => OnTyped(evt.newValue));
            _input.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode != KeyCode.Return && evt.keyCode != KeyCode.KeypadEnter) return;
                string typed = _input.text ?? "";
                RunNow(typed);
                if (!string.IsNullOrWhiteSpace(typed)) Submitted?.Invoke(typed.Trim());
            }, TrickleDown.TrickleDown);
            _input.RegisterCallback<FocusInEvent>(_ => ShowSuggestionsIfEmpty());
            _input.RegisterCallback<FocusOutEvent>(_ => Suggestions.schedule.Execute(() => Suggestions.style.display = DisplayStyle.None).ExecuteLater(200));

            _mic = Field.AddTool("mic", AppWords.Get("find_mic"), () => MicPressed?.Invoke());
            _mic.name = MicName;
            _filters = Field.AddTool("sliders", AppWords.Get("find_filters"), () => FiltersPressed?.Invoke());
            _filters.name = FiltersName;
            parent.Add(Field);

            // - the kit's thin line lit whole while the app listens (FIND-8)
            _listenBar = new TsProgress("bar", 1f) { name = "search-listen-bar", tooltip = VoiceActivityIndicatorView.ListenBarLabel, Listening = true };
            _listenBar.AddToClassList("listen-bar");
            _listenBar.style.display = DisplayStyle.None;
            var below = parent.parent ?? parent;
            below.Add(_listenBar);

            Suggestions = new VisualElement { name = "search-suggestions" };
            Suggestions.AddToClassList("search-panel");
            Suggestions.AddToClassList("search-suggestions");
            Suggestions.style.display = DisplayStyle.None;
            below.Add(Suggestions);
        }

        public string Query => _input.value ?? "";
        public bool MicShown => _mic.style.display != DisplayStyle.None;
        public TsIconButton FiltersButton => _filters;
        public bool FiltersOn => _filters.Selected;
        public int FilterCount { get; private set; }
        public bool IsDelayed => _input.isDelayed;

        private List<string> _suggestions = new();
        public IReadOnlyList<string> SuggestionTerms => _suggestions;

        public void Configure(SearchSettings search, bool voiceAvailable)
        {
            _dynamic = (search?.mode ?? SelectFilterSearchOptions.ModeDynamic) != SelectFilterSearchOptions.ModeExplicit;
            _input.isDelayed = !_dynamic;
            _mic.style.display = voiceAvailable ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void SetQuery(string query)
        {
            _input.SetValueWithoutNotify(query ?? "");
            RunNow(_input.value);
        }

        public void SetFilterCount(int count)
        {
            FilterCount = count;
            _filters.Selected = count > 0;
        }

        public void ShowVoiceState(VoiceActivityIndicatorView indicator, VoiceSearchState state)
        {
            if (indicator.Style == VoiceActivityIndicatorView.IndicatorStyle.MicText)
            {
                MicText = indicator.MicLabelForState(state);
                _mic.Selected = indicator.IsBarVisible(state);
            }
            else
                _listenBar.style.display = indicator.IsBarVisible(state) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public string MicText { get; private set; } = "Mic";
        public bool ListenBarShown => _listenBar.style.display != DisplayStyle.None;

        public void SetSuggestions(List<string> terms)
        {
            _suggestions = terms ?? new List<string>();
            Suggestions.Clear();
            foreach (var term in _suggestions)
            {
                var t = term;
                var b = new Button(() =>
                {
                    SetQuery(t);
                    Submitted?.Invoke(t);
                }) { name = "suggestion-" + t, text = t, tooltip = $"Search for {t}" };
                b.AddToClassList("suggestion");
                Suggestions.Add(b);
            }
        }

        private void OnTyped(string text)
        {
            Suggestions.style.display = DisplayStyle.None;
            if (!_dynamic)
            {
                RunNow(text);
                return;
            }
            _pending?.Pause();
            _pending = _input.schedule.Execute(() => RunNow(_input.value));
            _pending.ExecuteLater(DebounceMs);
            if (string.IsNullOrEmpty(text)) RunNow(text);
        }

        private void RunNow(string text)
        {
            _pending?.Pause();
            QueryChanged?.Invoke((text ?? "").Trim());
        }

        private void ShowSuggestionsIfEmpty() =>
            Suggestions.style.display = string.IsNullOrEmpty(_input.value) && _suggestions.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
