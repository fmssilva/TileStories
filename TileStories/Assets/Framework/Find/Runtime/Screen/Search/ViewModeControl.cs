using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Find
{
    // The result view switch (spec _2.6 section 10): List | Map | Highlight. "Map" is offered only while
    // the minimap is enabled. The starting view is the wall's default_result_view, or -- when
    // remember_last_view is on -- the view this device chose last time (the device's store, DeviceStateStore: PlayerPrefs in the app).
    // Plain C#: built into the parent the search UI hands it; the App tab's Segmented control (TsSegmented), placed by SearchUI.uss.
    public sealed class ViewModeControl
    {
        public const string LastViewPrefsKey = "TileStories.last_result_view";

        public VisualElement Root { get; }
        public ViewMode Mode { get; private set; } = ViewMode.List;

        // Raised after the visitor chose another view
        public event Action<ViewMode> Changed;

        private static readonly ViewMode[] Order = { ViewMode.List, ViewMode.Minimap, ViewMode.CameraHighlight };
        private readonly TsSegmented _segments;
        private readonly Button _map;
        private ResultsSettings _results;

        public ViewModeControl(VisualElement parent)
        {
            Root = _segments = new TsSegmented(new[] { "List", "Map", "Highlight" }, 0, "auto") { name = "view-modes" };
            Root.AddToClassList("view-modes");
            for (int i = 0; i < Order.Length; i++)
            {
                var item = _segments.Items[i];
                item.name = "view-mode-" + Order[i];
                item.tooltip = _segments.Items[i].Q<Label>().text + " view";
            }
            _map = _segments.Items[1];
            _segments.Picked += i => Choose(Order[i]);
            parent.Add(Root);
        }

        public bool IsShown => Root.style.display != DisplayStyle.None;
        public void SetShown(bool shown) => Root.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
        public bool MapOffered => _map.style.display != DisplayStyle.None;

        // Apply the wall's settings and pick the starting view
        public void Configure(ResultsSettings results, bool minimapEnabled)
        {
            _results = results ?? new ResultsSettings();
            _map.style.display = minimapEnabled ? DisplayStyle.Flex : DisplayStyle.None;
            string start = _results.remember_last_view && DeviceStateStore.Current.TryGet(LastViewPrefsKey, out string last)
                ? last
                : _results.default_view;
            Mode = StartingView(ViewModeParser.Parse(start), minimapEnabled);
            RefreshSegments();
        }

        // The view to start in: the chosen one, or List when that is the map and the map is off
        public static ViewMode StartingView(ViewMode chosen, bool minimapEnabled) =>
            chosen == ViewMode.Minimap && !minimapEnabled ? ViewMode.List : chosen;

        // Switch view as if the visitor tapped its segment
        public void Choose(ViewMode mode)
        {
            if (mode == Mode) return;
            Mode = mode;
            if (_results != null && _results.remember_last_view)
                DeviceStateStore.Current.Set(LastViewPrefsKey, ViewModeParser.ToString(mode));
            RefreshSegments();
            Changed?.Invoke(mode);
        }

        private void RefreshSegments() => _segments.Choose(System.Array.IndexOf(Order, Mode));
    }
}
