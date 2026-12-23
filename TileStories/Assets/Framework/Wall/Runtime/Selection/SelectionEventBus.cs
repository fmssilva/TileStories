// The one selection state of the app and its events
// Every input surface (marker, minimap dot, results row, cluster) goes through here and every reaction
// (highlight dim, detail card, list and minimap highlight) listens here. Static: one app, one selection.
using System;
using System.Collections.Generic;

namespace TileStories.Wall
{
    public static class SelectionEventBus
    {
        public static event Action<string> OnMarkerSelected;

        public static event Action OnSelectionCleared;

        public static event Action<IReadOnlyList<string>> OnClusterSelected;

        public static string CurrentPoiId { get; private set; }

        public static void Select(string poiId)
        {
            if (string.IsNullOrEmpty(poiId))
                return;
            if (poiId == CurrentPoiId)
            {
                Clear();
                return;
            }
            CurrentPoiId = poiId;
            OnMarkerSelected?.Invoke(poiId);
        }

        public static void Clear()
        {
            if (CurrentPoiId == null)
                return;
            CurrentPoiId = null;
            OnSelectionCleared?.Invoke();
        }

        public static void SelectCluster(IReadOnlyList<string> memberPoiIds)
        {
            if (memberPoiIds != null && memberPoiIds.Count > 0)
                OnClusterSelected?.Invoke(memberPoiIds);
        }

        public static void ResetState() => CurrentPoiId = null;

        public static void ResetStaticState()
        {
            CurrentPoiId = null;
            OnMarkerSelected = null;
            OnSelectionCleared = null;
            OnClusterSelected = null;
        }
    }
}
