using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Whether a screen point lands on the screen-space UI (a UI Toolkit panel's pickable element: the POI Detail Card,
    // the search UI, the zoom buttons). World-space markers do not count. The AR zoom gestures leave such touches to the
    // UI: a pinch on a card picture zooms the picture, not the camera (_3.1 step 7). A wall panel standing in the world claims its box
    // while it shows (Claim): a touch that starts there is the panel's (its pinch, its move), never the camera's or the flat wall's pan.
    public static class ScreenUIHit
    {
        private static readonly List<RaycastResult> Hits = new();
        // The boxes claimed by the world's panels: each answers whether a screen point (pixels, origin bottom-left) is its own
        private static readonly List<System.Func<Vector2, bool>> Claims = new();

        public static void Claim(System.Func<Vector2, bool> owns)
        {
            if (owns != null && !Claims.Contains(owns)) Claims.Add(owns);
        }

        public static void Unclaim(System.Func<Vector2, bool> owns) => Claims.Remove(owns);

        // True when a world panel claims this screen point
        public static bool IsClaimed(Vector2 screenPoint)
        {
            foreach (var c in Claims)
                if (c(screenPoint)) return true;
            return false;
        }

        public static void ResetStaticState() => Claims.Clear();

        // Runs the one EventSystem raycast at `screenPoint` into the shared hit list; false (list left empty) with no EventSystem
        private static bool Raycast(Vector2 screenPoint)
        {
            var eventSystem = EventSystem.current;
            Hits.Clear();
            if (eventSystem == null) return false;
            eventSystem.RaycastAll(new PointerEventData(eventSystem) { position = screenPoint }, Hits);
            return true;
        }

        // True when a UI Toolkit element under `screenPoint` (pixels, origin bottom-left) takes pointer input
        public static bool IsOverScreenUI(Vector2 screenPoint)
        {
            if (IsClaimed(screenPoint)) return true;
            if (!Raycast(screenPoint)) return false;
            foreach (var hit in Hits)
                if (hit.module is PanelRaycaster) return true;
            return false;
        }

        // True when ANYTHING the EventSystem raycasts (a marker, the card, the search UI) is under this screen point
        public static bool IsOverAnything(Vector2 screenPoint) => Raycast(screenPoint) && Hits.Count > 0;
    }
}
