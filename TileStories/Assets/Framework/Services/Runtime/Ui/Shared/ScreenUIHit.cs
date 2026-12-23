// Whether a screen point lands on screen UI or a claimed box.
// A UI Toolkit panel's pickable element (the card, the search, a world piece's own buttons); world-space markers never count. A wall panel or the laid pieces claim their boxes (Claim):
// a touch that starts there is theirs, never the flat wall's pan. Points in pixels, origin bottom-left. IsOverPanel: the panels alone, without the claims; Picked: the element there.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class ScreenUIHit
    {
        private static readonly List<RaycastResult> Hits = new();
        private static readonly List<System.Func<Vector2, bool>> Claims = new();

        public static void Claim(System.Func<Vector2, bool> owns)
        {
            if (owns != null && !Claims.Contains(owns)) Claims.Add(owns);
        }

        public static void Unclaim(System.Func<Vector2, bool> owns) => Claims.Remove(owns);

        public static bool IsClaimed(Vector2 screenPoint)
        {
            foreach (var c in Claims)
                if (c(screenPoint)) return true;
            return false;
        }

        public static void ResetStaticState() => Claims.Clear();

        private static bool Raycast(Vector2 screenPoint)
        {
            var eventSystem = EventSystem.current;
            Hits.Clear();
            if (eventSystem == null) return false;
            eventSystem.RaycastAll(new PointerEventData(eventSystem) { position = screenPoint }, Hits);
            return true;
        }

        public static bool IsOverScreenUI(Vector2 screenPoint) => IsClaimed(screenPoint) || IsOverPanel(screenPoint);

        public static bool IsOverPanel(Vector2 screenPoint)
        {
            if (!Raycast(screenPoint)) return false;
            foreach (var hit in Hits)
                if (hit.module is PanelRaycaster) return true;
            return false;
        }

        public static VisualElement Picked(Vector2 screenPoint)
        {
            if (!Raycast(screenPoint)) return null;
            foreach (var hit in Hits)
                if (hit.module is PanelRaycaster r && r.panel != null)
                {
                    var at = RuntimePanelUtils.ScreenToPanel(r.panel, new Vector2(screenPoint.x, Screen.height - screenPoint.y));
                    var e = r.panel.Pick(at);
                    if (e != null) return e;
                }
            return null;
        }

        public static bool IsOverAnything(Vector2 screenPoint) => Raycast(screenPoint) && Hits.Count > 0;
    }
}
