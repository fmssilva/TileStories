// The kit's clock parts (U-KIT-LAYERS-2): a part that ticks, steps through a demo or tweens a value asks one of these, never its own
// schedule period. The periods are UiMotion's two clocks; the motion gate (UiMotion.Plays) decides what plays.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public static class TsClock
    {
        public static IVisualElementScheduledItem Tick(VisualElement el, Action tick, bool paint = false) =>
            el.schedule.Execute(tick).Every(paint ? UiMotion.PaintMs : UiMotion.FrameMs);

        public const string BeatToken = "--ts-duration-demo-beat", HoldToken = "--ts-duration-demo-hold";
        public static long BeatMs => (long)Mathf.Round(KitTheme.Number(BeatToken) * 1000f);
        public static long HoldMs => (long)Mathf.Round(KitTheme.Number(HoldToken) * 1000f);

        public static Stepper Steps(VisualElement el, int last, Action<int> show) => new(el, last, show);

        public sealed class Stepper
        {
            private readonly VisualElement _el;
            private readonly int _last;
            private readonly Action<int> _show;
            private IVisualElementScheduledItem _beat;
            private int _at;

            public Stepper(VisualElement el, int last, Action<int> show)
            {
                _el = el;
                _last = Mathf.Max(0, last);
                _show = show;
            }

            public int At => Mathf.Min(_at, _last);
            public bool Running => _beat != null && _beat.isActive;

            public void Start()
            {
                Stop();
                if (!UiMotion.Plays(_el, MotionRule.AmbientLoop))
                {
                    _at = _last;
                    _show?.Invoke(_last);
                    return;
                }
                _at = 0;
                _show?.Invoke(0);
                _beat = _el.schedule.Execute(Step).Every(BeatMs);
            }

            public void Stop() => _beat?.Pause();

            private void Step()
            {
                _at++;
                if (_at > _last + HoldMs / BeatMs) _at = 0;
                _show?.Invoke(At);
            }
        }

        public static IVisualElementScheduledItem Tween(VisualElement el, float seconds, Action<float> apply, Action done = null, Func<float> clock = null)
        {
            clock ??= () => Time.unscaledTime;
            if (seconds <= 0f)
            {
                apply?.Invoke(1f);
                done?.Invoke();
                return null;
            }
            float start = clock();
            IVisualElementScheduledItem item = null;
            item = el.schedule.Execute(() =>
            {
                float u = Mathf.Clamp01((clock() - start) / seconds);
                apply?.Invoke(u);
                if (u < 1f) return;
                item?.Pause();
                done?.Invoke();
            }).Every(UiMotion.FrameMs);
            return item;
        }
    }
}
