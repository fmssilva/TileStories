using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The effects' player: pose functions on UI Toolkit elements, on its own clock.
    // Native, no tween library: each play is a time window and a pose function (EffectCurveRule, OriginZoomRule, CarouselTurnRule
    // give them); every tick writes only opacity, translate, scale and rotate (never a layout property: the AR camera runs beside the
    // UI), plus, through a play's Extra, one clip box's height and corners (OpenFromOrigin). The slots of one element compose. A newer
    // play in a slot cancels the older where it stands: its pose stays, its done never fires, only its cleanup runs. A play that ends
    // at rest hands the element back to its USS (inline values cleared); one that ends elsewhere (an exit's opacity 0) holds its pose
    // until the slot plays again or Forget. Clock: real time unless injected (tests hand their own and call Tick). AutoTick schedules
    // each play on its element's panel (Edit Mode too, while that panel updates); handles are pooled.
    public sealed class UiEffectDriver
    {
        public Func<double> Clock { get; set; }
        public bool AutoTick { get; }

        private readonly Dictionary<(VisualElement, EffectSlot), EffectHandle> _active = new Dictionary<(VisualElement, EffectSlot), EffectHandle>();
        private readonly Dictionary<(VisualElement, EffectSlot), EffectPose> _held = new Dictionary<(VisualElement, EffectSlot), EffectPose>();
        private readonly Stack<EffectHandle> _pool = new Stack<EffectHandle>();
        private readonly List<EffectHandle> _ticking = new List<EffectHandle>();

        private static readonly List<TimeValue> NoTransition = new List<TimeValue> { new TimeValue(0f, TimeUnit.Second) };

        public UiEffectDriver(Func<double> clock = null, bool autoTick = true)
        {
            Clock = clock ?? (() => Time.realtimeSinceStartupAsDouble);
            AutoTick = autoTick;
        }

        // How many plays run now, and how many handles wait in the pool
        public int Playing => _active.Count;
        public int Pooled => _pool.Count;

        // Play `pose` (t 0..1 -> the element's pose) on `el` in `slot` over durationS after delayS; extra = other writes per tick (the
        // clip box), finish = cleanup that always runs (ended or cancelled), done = called once when it ends (never when cancelled);
        // pivot = where a scale and a tilt turn (0..1 of the element's box). A duration of 0 ends at once.
        public EffectHandle Play(VisualElement el, EffectSlot slot, double durationS, double delayS, Func<double, EffectPose> pose,
            Action<double> extra = null, Action finish = null, Action done = null, Vector2? pivot = null)
        {
            if (el == null) throw new ArgumentNullException(nameof(el));
            if (pose == null) throw new ArgumentNullException(nameof(pose));
            Cancel(el, slot);
            _held.Remove((el, slot));
            var h = _pool.Count > 0 ? _pool.Pop() : new EffectHandle();
            h.Begin(el, slot, Clock(), durationS, delayS, pose, extra, finish, done, pivot ?? new Vector2(0.5f, 0.5f));
            _active[(el, slot)] = h;
            el.style.transitionDuration = NoTransition;
            el.style.transformOrigin = new TransformOrigin(Length.Percent(h.Pivot.x * 100f), Length.Percent(h.Pivot.y * 100f));
            Step(h, Clock());
            if (h.Playing && AutoTick) h.Ticker = el.schedule.Execute(() => Step(h, Clock())).Every(0);
            return h;
        }

        // Advance every play to the clock's time now (a test's injected clock; AutoTick does it per play)
        public void Tick()
        {
            _ticking.Clear();
            _ticking.AddRange(_active.Values);
            double now = Clock();
            foreach (var h in _ticking)
                if (h.Playing) Step(h, now);
        }

        // Stop the play in `slot` where it stands: its pose stays written, its done is dropped, its cleanup runs
        public void Cancel(VisualElement el, EffectSlot slot)
        {
            if (!_active.TryGetValue((el, slot), out var old)) return;
            _active.Remove((el, slot));
            if (!old.Current.AtRest()) _held[(el, slot)] = old.Current;
            var finish = old.Finish;
            Recycle(old);
            finish?.Invoke();
        }

        // The handle playing in a slot (null: none)
        public EffectHandle HandleOf(VisualElement el, EffectSlot slot) => _active.TryGetValue((el, slot), out var h) ? h : null;

        // The element's pose now: every playing and held slot composed
        public EffectPose PoseOf(VisualElement el)
        {
            var pose = EffectPose.Rest;
            foreach (EffectSlot s in Slots)
            {
                if (_active.TryGetValue((el, s), out var h)) pose = pose.Then(h.Current);
                else if (_held.TryGetValue((el, s), out var held)) pose = pose.Then(held);
            }
            return pose;
        }

        // Drop everything the driver knows of `el` (it left the screen): plays cancelled, held poses gone, inline values cleared
        public void Forget(VisualElement el)
        {
            foreach (EffectSlot s in Slots) Cancel(el, s);
            foreach (EffectSlot s in Slots) _held.Remove((el, s));
            Clear(el);
        }

        private static readonly EffectSlot[] Slots = (EffectSlot[])Enum.GetValues(typeof(EffectSlot));

        private void Step(EffectHandle h, double now)
        {
            if (!h.Playing) return;
            double t = h.ProgressAt(now);
            var el = h.Element;
            h.Current = h.Pose(t);
            h.Extra?.Invoke(t);
            if (t < 1)
            {
                Write(el);
                return;
            }
            // - ended: the slot lets go, held if it ends away from rest; done once, after the cleanup
            _active.Remove((el, h.Slot));
            if (!h.Current.AtRest()) _held[(el, h.Slot)] = h.Current;
            var finish = h.Finish;
            var done = h.Done;
            Recycle(h);
            Write(el);
            finish?.Invoke();
            done?.Invoke();
        }

        private void Recycle(EffectHandle h)
        {
            h.Stop();
            _pool.Push(h);
        }

        // The composed pose on the element; nothing playing or held -> back to its USS
        private void Write(VisualElement el)
        {
            bool any = false;
            foreach (EffectSlot s in Slots)
                if (_active.ContainsKey((el, s)) || _held.ContainsKey((el, s))) any = true;
            if (!any)
            {
                Clear(el);
                return;
            }
            var p = PoseOf(el);
            el.style.opacity = (float)p.Opacity;
            el.style.translate = new Translate((float)p.X, (float)p.Y);
            el.style.scale = new Scale(new Vector2((float)p.ScaleX, (float)p.ScaleY));
            el.style.rotate = new Rotate(new Angle((float)p.RotateDeg, AngleUnit.Degree));
        }

        private static void Clear(VisualElement el)
        {
            el.style.opacity = StyleKeyword.Null;
            el.style.translate = StyleKeyword.Null;
            el.style.scale = StyleKeyword.Null;
            el.style.rotate = StyleKeyword.Null;
            el.style.transformOrigin = StyleKeyword.Null;
            el.style.transitionDuration = StyleKeyword.Null;
        }
    }
}
