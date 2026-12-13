using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A long press on a button (NB-70: on ‹, the path's list, iOS 14's Back menu): held Seconds without leaving it runs `held`. The click
    // that follows the release still arrives (the button's Clickable keeps its pointer capture whole): the button's own action asks the
    // returned Func first -- true = this press was a long one, skip the click (the page does not also go back). A tap stays the button's
    // (CardTapRule's taps are ≤ 0.35 s).
    public static class LongPress
    {
        public const float Seconds = 0.5f;
        // How far the finger may drift while it holds (a move past it is a drag or a scroll, not a hold)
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
                timer = target.schedule.Execute(() => { timer = null; fired = true; held(); }).StartingIn((long)(Seconds * 1000f));
            }, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerUpEvent>(_ => Stop(), TrickleDown.TrickleDown);
            target.RegisterCallback<PointerCancelEvent>(_ => Stop(), TrickleDown.TrickleDown);
            // - a drift, not a leave: a hover change (another pointer, a redraw under it) never cancels a finger that stays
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
