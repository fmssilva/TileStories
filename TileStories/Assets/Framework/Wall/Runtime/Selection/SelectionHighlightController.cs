using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // The only writer of the markers' selection channel (MarkerView.SetSelectionAlpha, spec _2.6
    // sections 7 and 11). It keeps two pieces of state -- the selected POI (from SelectionEventBus) and
    // the active result set (from ResultSetCoordinator, null = no search / filter active) -- and applies
    public sealed class SelectionHighlightController : IDisposable
    {
        private const string FadeToken = "--ts-duration-fade";
        private static float DefaultFade => KitTheme.Number(FadeToken);

        private readonly WallSession _wallSession;
        private string _selectedId;
        private HashSet<string> _resultSet;
        private bool _disposed;

        public SelectionHighlightController(WallSession wallSession)
        {
            _wallSession = wallSession ?? throw new ArgumentNullException(nameof(wallSession));
            _selectedId = SelectionEventBus.CurrentPoiId;
            SelectionEventBus.OnMarkerSelected += OnSelected;
            SelectionEventBus.OnSelectionCleared += OnCleared;
        }

        public string SelectedId => _selectedId;

        public IReadOnlyCollection<string> ResultSet => _resultSet;

        private void OnSelected(string poiId)
        {
            _selectedId = poiId;
            Apply(FadeFor(poiId));
        }

        private void OnCleared()
        {
            string previous = _selectedId;
            _selectedId = null;
            Apply(FadeFor(previous));
        }

        public void SetResultSet(ICollection<string> poiIds)
        {
            _resultSet = poiIds == null ? null : new HashSet<string>(poiIds);
            Apply(DefaultFade);
        }

        public void Refresh() => Apply(0f);

        private void Apply(float fade)
        {
            if (_disposed)
                return;
            var markers = _wallSession.SpawnedMarkers;
            if (markers == null)
                return;

            var settings = _wallSession.SelectFilterSearch;
            bool highlight = settings?.selection?.highlight_enabled ?? true;
            float dim = settings?.selection?.dim_alpha ?? 0.3f;
            float mismatch = SelectFilterSearchOptions.MismatchAlpha(settings?.filter);
            bool anySelected = _selectedId != null;

            for (int i = 0; i < markers.Count; i++)
            {
                var m = markers[i];
                if (m == null) continue;
                float alpha = SelectionAlphaRule.AlphaFor(
                    m.PoiId == _selectedId, anySelected,
                    _resultSet != null, _resultSet != null && _resultSet.Contains(m.PoiId),
                    highlight, dim, mismatch);
                m.SetSelectionAlpha(alpha, fade);
            }
        }

        private float FadeFor(string poiId)
        {
            var markers = _wallSession.SpawnedMarkers;
            if (poiId == null || markers == null)
                return DefaultFade;
            for (int i = 0; i < markers.Count; i++)
                if (markers[i] != null && markers[i].PoiId == poiId)
                    return markers[i].RevealDurationSeconds;
            return DefaultFade;
        }

        public void Dispose()
        {
            if (_disposed) return;
            SelectionEventBus.OnMarkerSelected -= OnSelected;
            SelectionEventBus.OnSelectionCleared -= OnCleared;
            _selectedId = null;
            _resultSet = null;
            Apply(0f);
            _disposed = true;
        }
    }
}
