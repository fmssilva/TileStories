// The show highlight's other screen forms: bar, ring, guide's zoom.
// Bar: the gold bar at a marked block's left (ShowFrameRule.Bar, clipped to the view the client names), fading in then breathing (the motion door's Cue holds it whole); Ring: the CTA light (TsHalo Box) round
// an element or a part of it; both re-seat every frame while shown. HelperZoom: the guide's move of a picture (eased, a fade under Reduce motion) and the visitor's pinch or Ctrl + wheel handed back (U-CL-CARD-WORLD).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class HelperBar : VisualElement
    {
        public const string Block = "ts-helper-bar";

        private readonly VisualElement _on;
        private readonly Func<(float Top, float Bottom, float Band)> _clip;
        private readonly float _since = Time.unscaledTime;

        public HelperBar(VisualElement on, Func<(float Top, float Bottom, float Band)> clip)
        {
            _on = on;
            _clip = clip;
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.opacity = 0f;
            generateVisualContent += Paint;
            RegisterCallback<AttachToPanelEvent>(_ => { ReadInk(); Seat(); });
            schedule.Execute(Seat).Every(0);
        }

        public VisualElement On => _on;
        public Color Ink { get; private set; }
        public bool Still => UiMotion.Of(this, MotionRule.Cue) != MotionForm.Play;

        public static float Opacity(float t, bool still)
        {
            if (still) return 1f;
            if (t < ShowFrameRule.BarFadeS) return Mathf.Clamp01(t / ShowFrameRule.BarFadeS);
            if (t < ShowFrameRule.BarBreathAfterS) return 1f;
            float u = (t - ShowFrameRule.BarBreathAfterS) / ShowFrameRule.BarBreathS;
            return Mathf.Lerp(1f, ShowFrameRule.BarBreathLow, 0.5f - 0.5f * Mathf.Cos(u * 2f * Mathf.PI));
        }

        private void ReadInk()
        {
            if (ThemeController.TryResolverFor(this, out var theme) && theme.TryColour(TsShowFrame.GoldToken, out var gold)) Ink = gold;
            MarkDirtyRepaint();
        }

        private void Seat()
        {
            if (parent == null || _on?.panel == null) return;
            var block = _on.worldBound;
            var view = _clip?.Invoke() ?? (float.MinValue / 4f, float.MaxValue / 4f, float.MinValue / 4f);
            var bar = float.IsNaN(block.width) ? null : ShowFrameRule.Bar(block, view.Top, view.Bottom, view.Band);
            style.display = bar.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!bar.HasValue) return;
            var at = parent.WorldToLocal(bar.Value.position);
            style.left = at.x;
            style.top = at.y;
            style.width = bar.Value.width;
            style.height = bar.Value.height;
            style.opacity = Opacity(Time.unscaledTime - _since, Still);
        }

        private void Paint(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width <= 0f || r.height <= 0f) return;
            var p = mgc.painter2D;
            p.fillColor = Ink;
            float round = Mathf.Min(r.width, r.height) / 2f;
            p.BeginPath();
            p.MoveTo(new Vector2(r.xMin + round, r.yMin));
            p.ArcTo(new Vector2(r.xMax, r.yMin), new Vector2(r.xMax, r.yMax), round);
            p.ArcTo(new Vector2(r.xMax, r.yMax), new Vector2(r.xMin, r.yMax), round);
            p.ArcTo(new Vector2(r.xMin, r.yMax), new Vector2(r.xMin, r.yMin), round);
            p.ArcTo(new Vector2(r.xMin, r.yMin), new Vector2(r.xMax, r.yMin), round);
            p.ClosePath();
            p.Fill();
        }
    }

    public static class HelperRing
    {
        public static TsHalo Make(VisualElement on, Rect? part)
        {
            var halo = new TsHalo { Shape = TsHalo.Box, pickingMode = PickingMode.Ignore, Radius = on != null ? Mathf.Max(on.resolvedStyle.borderTopLeftRadius, 0f) : 0f };
            halo.style.position = Position.Absolute;
            void Seat()
            {
                if (halo.parent == null || on?.panel == null) return;
                var r = on.worldBound;
                if (part.HasValue)
                {
                    var a = on.LocalToWorld(part.Value.position);
                    var b = on.LocalToWorld(part.Value.max);
                    r = Rect.MinMaxRect(a.x, a.y, b.x, b.y);
                }
                var at = halo.parent.WorldToLocal(r.position);
                halo.style.left = at.x;
                halo.style.top = at.y;
                halo.style.width = r.width;
                halo.style.height = r.height;
            }
            halo.RegisterCallback<AttachToPanelEvent>(_ => Seat());
            halo.schedule.Execute(Seat).Every(0);
            return halo;
        }
    }

    public sealed class HelperZoom : IDisposable
    {
        public const float WheelStep = 12f;

        private readonly VisualElement _frame, _picture, _driver;
        private readonly TwoFingerPinch _pinch = new();
        private readonly Dictionary<int, Vector2> _fingers = new();
        private float _last = 1f;

        public HelperZoom(VisualElement frame, VisualElement picture, VisualElement driver)
        {
            (_frame, _picture, _driver) = (frame, picture, driver);
            _frame.AddManipulator(_pinch);
            _pinch.Began += () => _last = 1f;
            _pinch.Changed += Spread;
            _frame.RegisterCallback<PointerDownEvent>(Track, TrickleDown.TrickleDown);
            _frame.RegisterCallback<PointerMoveEvent>(Track, TrickleDown.TrickleDown);
            _frame.RegisterCallback<PointerUpEvent>(Lift, TrickleDown.TrickleDown);
            _frame.RegisterCallback<WheelEvent>(Wheel, TrickleDown.TrickleDown);
        }

        public event Action<float, Vector2> Pinched;
        public bool Gliding { get; private set; }

        public void Glide(float seconds, Action<float> drive, Action done = null)
        {
            bool plays = UiMotion.Plays(_frame, MotionRule.Cue);
            float s = plays ? seconds : ShowFrameRule.ReducedFadeS;
            Gliding = true;
            UiEffects.Driver.Play(_driver, EffectSlot.Motion, s, 0, _ => EffectPose.Rest,
                extra: t =>
                {
                    if (plays) { drive((float)EffectCurveRule.Ease(TsScroll.GlideEase, t)); return; }
                    if (_picture != null) _picture.style.opacity = Mathf.Abs(1f - 2f * (float)t);
                    drive(t >= 0.5 ? 1f : 0f);
                },
                finish: () =>
                {
                    Gliding = false;
                    if (_picture != null) _picture.style.opacity = StyleKeyword.Null;
                },
                done: done);
        }

        public void Stop()
        {
            if (Gliding) UiEffects.Driver.Cancel(_driver, EffectSlot.Motion);
            Gliding = false;
            if (_picture != null) _picture.style.opacity = StyleKeyword.Null;
        }

        public void Spread(float scale)
        {
            float factor = _last > 0f ? scale / _last : 1f;
            _last = scale;
            Pinched?.Invoke(factor, _frame.WorldToLocal(Mid()));
        }

        private void Track(PointerDownEvent e) => _fingers[e.pointerId] = e.position;

        private void Track(PointerMoveEvent e)
        {
            if (_fingers.ContainsKey(e.pointerId)) _fingers[e.pointerId] = e.position;
        }

        private void Lift(PointerUpEvent e) => _fingers.Remove(e.pointerId);

        private void Wheel(WheelEvent e)
        {
            if (!e.ctrlKey && !e.commandKey) return;
            Pinched?.Invoke(Mathf.Pow(2f, -e.delta.y / WheelStep), _frame.WorldToLocal(e.mousePosition));
            e.StopPropagation();
        }

        private Vector2 Mid()
        {
            Vector2 sum = Vector2.zero;
            int n = 0;
            foreach (var p in _fingers.Values)
            {
                sum += p;
                if (++n == 2) break;
            }
            return n > 0 ? sum / n : _frame.worldBound.center;
        }

        public void Dispose()
        {
            Stop();
            _frame.RemoveManipulator(_pinch);
            _frame.UnregisterCallback<PointerDownEvent>(Track, TrickleDown.TrickleDown);
            _frame.UnregisterCallback<PointerMoveEvent>(Track, TrickleDown.TrickleDown);
            _frame.UnregisterCallback<PointerUpEvent>(Lift, TrickleDown.TrickleDown);
            _frame.UnregisterCallback<WheelEvent>(Wheel, TrickleDown.TrickleDown);
            _fingers.Clear();
        }
    }
}
