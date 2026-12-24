using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TileStories.Wall
{
    // A cluster's tap (POI_Cluster.prefab): reports its members (SelectionEventBus.SelectCluster; zoom-on-select breaks it apart).
    // A cluster is never the selection. Nothing while the wall is inert (WorldLayer.Hold), nor where a piece claims the touch (ScreenUIHit, as MarkerSelectable).
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MarkerClusterView))]
    public sealed class MarkerClusterSelectable : MonoBehaviour, IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData eventData)
        {
            if (WorldLayer.InertOf(GetComponentInParent<WallSession>() ?? FindFirstObjectByType<WallSession>())) return;
            if (eventData != null && TileStories.Services.ScreenUIHit.IsClaimed(eventData.pressPosition)) return;
            var view = GetComponent<MarkerClusterView>();
            if (view != null && view.MemberPoiIds != null)
                SelectionEventBus.SelectCluster(new List<string>(view.MemberPoiIds));
        }
    }
}
