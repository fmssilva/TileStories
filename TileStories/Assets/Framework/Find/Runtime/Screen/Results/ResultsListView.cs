using System;
using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Find
{
    // The results list (spec _2.6 section 9): the kit's panel (TsPanel) holding a kit list (TsList) of kit rows (TsListRow: name, category -
    // level) in ranked order inside the kit scroller (TsScroll); a tap selects through SelectionEventBus; with none, the kit's empty answer (TsEmptyState, no pill): the wall's no-results
    // message (TsText) and a one-tap remove-filter button (TsButton).
    public sealed class ResultsListView : IDisposable
    {
        public sealed class Row
        {
            public string PoiId;
            public string Name;
            public string Subtitle;
        }

        public VisualElement Root { get; }
        private readonly TsScroll _scroll;
        private readonly TsList _list;
        private readonly TsEmptyState _empty;
        private readonly TsButton _relax;
        private readonly List<Row> _rows = new();
        private Action _relaxAction;

        public ResultsListView(VisualElement parent)
        {
            Root = new TsPanel { name = "results-panel" };

            _scroll = new TsScroll { name = "results-list" };
            _list = new TsList();
            _scroll.Add(_list);
            Root.Add(_scroll);

            // none: the kit's empty answer (TsEmptyState without its «soon» pill): the message as its title, the remove-filter way on
            _empty = new TsEmptyState("", "") { name = "results-empty", Soon = false };
            _relax = new TsButton("", clicked: () => _relaxAction?.Invoke()) { name = "results-relax" };
            _empty.Actions.Add(_relax);
            Root.Add(_empty);

            parent.Add(Root);
            SelectionEventBus.OnMarkerSelected += OnSelectionChanged;
            SelectionEventBus.OnSelectionCleared += OnSelectionCleared;
            ShowRows(new List<Row>(), "", null, null);
        }

        public IReadOnlyList<Row> Rows => _rows;
        public string EmptyMessage => _empty.Title.Words;
        public bool EmptyShown => _empty.style.display != DisplayStyle.None;
        public string RelaxText => _relax.style.display == DisplayStyle.None ? null : _relax.Words;

        public void SetShown(bool shown) => Root.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
        public bool IsShown => Root.style.display != DisplayStyle.None;

        public void ShowRows(IReadOnlyList<Row> rows, string emptyMessage, string relaxText, Action relaxAction)
        {
            _rows.Clear();
            _rows.AddRange(rows);
            foreach (var old in _list.Query<TsListRow>().ToList()) old.RemoveFromHierarchy();
            foreach (var row in _rows) _list.Add(MakeRow(row));

            bool empty = _rows.Count == 0;
            _scroll.style.display = empty ? DisplayStyle.None : DisplayStyle.Flex;
            _empty.style.display = empty ? DisplayStyle.Flex : DisplayStyle.None;
            _empty.Title.Words = emptyMessage ?? "";
            _relaxAction = relaxAction;
            _relax.Words = relaxText ?? "";
            _relax.style.display = empty && relaxText != null ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void TapRow(string poiId) => SelectionEventBus.Select(poiId);

        private TsListRow MakeRow(Row row)
        {
            var line = new TsListRow(row.Name, row.Subtitle) { name = "result-row-" + row.PoiId, tooltip = row.Name, userData = row.PoiId };
            line.Chosen = row.PoiId == SelectionEventBus.CurrentPoiId;
            line.Tapped += () => TapRow(row.PoiId);
            return line;
        }

        private void MarkChosen()
        {
            foreach (var line in _list.Query<TsListRow>().ToList())
                line.Chosen = line.userData is string id && id == SelectionEventBus.CurrentPoiId;
        }

        private void OnSelectionChanged(string _) => MarkChosen();
        private void OnSelectionCleared() => MarkChosen();

        public void Dispose()
        {
            SelectionEventBus.OnMarkerSelected -= OnSelectionChanged;
            SelectionEventBus.OnSelectionCleared -= OnSelectionCleared;
        }
    }
}
