// A long press on a button: held Seconds, `held` runs.
// NB-70 (‹'s path list): the button's action asks the returned Func first, true = a hold, skip the click; a drift past Slop is a drag.
// Real press time: the hold fires one panel tick after Seconds, so a release from a slow frame lands first (U-ITEM-BACK).
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class LongPress
    {
        public const float Seconds = 0.5f;
        public const float Slop = 12f;

        public static Func<bool> On(VisualElement target, Action held)
        {
            bool fired = false;
            if (target == null || held == null) return () => false;
            IVisualElementScheduledItem timer = null;
            UnityEngine.Vector2 down = default;
            void Stop() { timer?.Pause(); timer = null; }
            target.RegisterCallback<PointerDownEvent>(e =>
            {
                fired = false;
                down = e.position;
                Stop();
                bool due = false;
                timer = target.schedule.Execute(() =>
                {
                    if (!due) { due = true; return; }
                    Stop();
                    fired = true;
                    held();
                }).StartingIn((long)(Seconds * 1000f)).Every(0);
            }, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerUpEvent>(_ => Stop(), TrickleDown.TrickleDown);
            target.RegisterCallback<PointerCancelEvent>(_ => Stop(), TrickleDown.TrickleDown);
            target.RegisterCallback<PointerMoveEvent>(e => { if (timer != null && ((UnityEngine.Vector2)e.position - down).magnitude > Slop) Stop(); }, TrickleDown.TrickleDown);
            return () =>
            {
                bool was = fired;
                fired = false;
                return was;
            };
        }
    }
}
