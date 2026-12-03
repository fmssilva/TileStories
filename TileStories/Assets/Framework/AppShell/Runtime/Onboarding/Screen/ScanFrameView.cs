using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Finding the wall after the Allow: four breathing corners, then Wall found's lock.
    // The Lab's world/ar-states.js arStartSession, arFrameHtml and ar-states.css (round L3f/L3g): at the camera's Allow the session
    // starts; Finding the wall shows a light shade and four corners in the middle of the screen (between the search and the bar, a wall's
    // shape), breathing out along their diagonals; no words (they would join after 3 s). The Lab stands in for the device with
    // FindingMs of finding, then the lock: the corners open out and fade (LockMs), and the view leaves. Under Calm and Reduce Motion the
    // corners stand still and the lock is a cut. Here until M3c: its WallArSessionHost drives the same view from ArSessionRule.Step
    // (Localising -> Tracking) over ARSession's states, and hides the markers while finding (ArSessionStep.ContentShown).
    public sealed class ScanFrameView : VisualElement
    {
        public const string Block = "scan-frame";
        public const string LockClass = Block + "--lock", OutClass = Block + "--out";
        // The Lab's AR_RULES start_ms (the device's stand-in: finding, then the lock) and lock_ms (Wall found)
        public const long FindingMs = 1800, LockMs = 700;
        // The frame in the screen (the Lab's arFrameBox): the search's share above, the bar's below, a wall's shape
        public const float TopShare = 0.24f, BottomShare = 0.2f, WidthShare = 0.78f, Aspect = 1.7f, HeightOfWidth = 0.62f;

        private readonly VisualElement _box;
        private IVisualElementScheduledItem _lock;

        public VisualElement Box => _box;
        // Finding (true) or found (false; the view then leaves)
        public bool Finding { get; private set; } = true;
        // The corners breathe now (false under Calm and Reduce Motion)
        public bool Breathing { get; private set; }

        public ScanFrameView()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            var dim = new VisualElement { pickingMode = PickingMode.Ignore };
            dim.AddToClassList(Block + "__dim");
            Add(dim);
            _box = new VisualElement { pickingMode = PickingMode.Ignore };
            _box.AddToClassList(Block + "__box");
            VisualElement first = null;
            foreach (string c in new[] { "tl", "tr", "bl", "br" })
            {
                var corner = new VisualElement { pickingMode = PickingMode.Ignore };
                corner.AddToClassList(Block + "__c");
                corner.AddToClassList(Block + "__c--" + c);
                _box.Add(corner);
                if (first == null) first = corner;
            }
            Add(_box);
            RegisterCallback<GeometryChangedEvent>(e => Place(e.newRect.size));
            // - one corner's move ends the breath's leg (the four end together; each property and corner sends its own event)
            var move = new StylePropertyName("translate");
            first.RegisterCallback<TransitionEndEvent>(e => { if (e.target == first && e.stylePropertyNames.Contains(move)) Breathe(); });
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                schedule.Execute(Breathe).StartingIn(EntryBackdrop.FirstLegAfterMs);
                _lock = schedule.Execute(Found).StartingIn(FindingMs);
            });
        }

        // Show it over `layer` (the screens' layer, under the chrome): finding, then found, then gone
        public static ScanFrameView Play(VisualElement layer)
        {
            if (layer == null) return null;
            layer.Query<ScanFrameView>().ForEach(old => old.RemoveFromHierarchy());
            var view = new ScanFrameView();
            layer.Add(view);
            return view;
        }

        // The wall is found: the corners open out and fade, then the view leaves (at once under Calm and Reduce Motion)
        public void Found()
        {
            if (!Finding) return;
            Finding = false;
            _lock?.Pause();
            bool still = ThemeController.Motion != MotionLevel.Follow;
            AddToClassList(LockClass);
            if (still) RemoveFromHierarchy();
            else schedule.Execute(RemoveFromHierarchy).StartingIn(LockMs);
        }

        // The breath's next leg (out along the diagonals, or back), none once found or under Calm and Reduce Motion
        private void Breathe()
        {
            Breathing = Finding && ThemeController.Motion == MotionLevel.Follow;
            if (!Breathing)
            {
                RemoveFromClassList(OutClass);
                return;
            }
            ToggleInClassList(OutClass);
        }

        // The frame's box in this screen (the Lab's arFrameBox)
        private void Place(Vector2 screen)
        {
            if (screen.x <= 0 || screen.y <= 0) return;
            float top = screen.y * TopShare, bottom = screen.y * BottomShare, room = screen.y - top - bottom;
            float w = Mathf.Min(screen.x * WidthShare, room * Aspect), h = Mathf.Min(w * HeightOfWidth, room);
            _box.style.left = (screen.x - w) / 2f;
            _box.style.top = top + (room - h) / 2f;
            _box.style.width = w;
            _box.style.height = h;
        }
    }
}
