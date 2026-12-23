// A marker's tap: On tap, else the selection; nothing while inert.
// A marker's tap (uGUI click on POI_Marker.prefab): opens the place's On tap when composed, else selects it (SelectionEventBus). Nothing while the wall is inert (WorldLayer.Hold: a piece is handled or placed).
// Nor where a laid piece claims the touch (ScreenUIHit; U-WC2-8a: a tap on a snapped piece opens its bar). Highlight, zoom and the card listen to the bus.
using UnityEngine;
using UnityEngine.EventSystems;

namespace TileStories.Wall
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MarkerView))]
    public sealed class MarkerSelectable : MonoBehaviour, IPointerClickHandler
    {
        private MarkerView _markerView;

        private void Awake()
        {
            _markerView = GetComponent<MarkerView>();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            var mv = _markerView != null ? _markerView : GetComponent<MarkerView>();
            if (mv == null) return;
            var session = GetComponentInParent<WallSession>() ?? FindFirstObjectByType<WallSession>();
            if (WorldLayer.InertOf(session) || TileStories.Services.ScreenUIHit.IsClaimed(eventData.pressPosition)) return;
            TileStories.Services.AppMetrics.Log("place", "tap", mv.PoiId);
            if (OnTapHost.Tap(session, mv.PoiId)) return;
            SelectionEventBus.Select(mv.PoiId);
        }
    }
}
