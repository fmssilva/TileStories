using UnityEngine;
using UnityEngine.EventSystems;

namespace TileStories.Wall
{
    // Thin tap target on POI_Marker.prefab: a uGUI pointer click (served by the prefab Canvas'
    // GraphicRaycaster, no Physics.Raycast) opens the place's On tap (OnTapHost, when the app composed it), else
    // selects this marker's POI through SelectionEventBus -- tapping the selected marker again deselects it (the
    // bus decides). Highlight, zoom and the detail card are listeners of the bus.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MarkerView))]
    public sealed class MarkerSelectable : MonoBehaviour, IPointerClickHandler
    {
        private MarkerView _markerView;

        private void Awake()
        {
            // MarkerView sits on the same GameObject as this component.
            _markerView = GetComponent<MarkerView>();
        }

        // Raised by uGUI's GraphicRaycaster when the marker is tapped
        public void OnPointerClick(PointerEventData eventData)
        {
            // - lazy resolve: in EditMode AddComponent tests Awake may not have run
            var mv = _markerView != null ? _markerView : GetComponent<MarkerView>();
            if (mv == null) return;
            // - the study's `place tap`: a tap on the place's marker (a result row or a minimap dot is not one)
            TileStories.Services.AppMetrics.Log("place", "tap", mv.PoiId);
            // - On tap takes the tap when the app composed it (OT-21: the place's float; About opens the card); else the selection
            if (OnTapHost.Tap(GetComponentInParent<WallSession>() ?? FindFirstObjectByType<WallSession>(), mv.PoiId)) return;
            SelectionEventBus.Select(mv.PoiId);
        }
    }
}
