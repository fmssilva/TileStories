// An asked wall panel: its coming, rest and going.
// Made by PlaceWorldGroup.Open(PanelAsk) only: the line draws in (--ts-duration-draw), the entrance waits for it, parts one by one; each frame (the panel's Laid) the lift and Layered parts (PanelLiftRule), the rest wave paused while touched and HoldS after;
// one of Wall Life's loops in view while it waves; Close plays the entrance back to the anchor (Reduce motion, unseen: at once; the content is given back whole, enabled and visible, on a new ask or a hand-over too, for a client that keeps it), takes the panel only while it still holds this content, and the place goes back to rest; HandOver (D8: another ask on the same place) lets the panel go to the next content as it stands: no leave, no destroy, the marker kept (Swapped). U-CL-WALL-WORLD, U-CL-CARD-WORLD.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class WorldPanel : IWorldPanel
    {
        public const string DrawToken = "--ts-duration-draw";

        private readonly WorldLayer _layer;
        private readonly PlaceWorldGroup _group;
        private readonly PanelAsk _ask;
        private readonly MarkerView _marker;
        private double _t, _upAt = -1e9;
        private bool _leaving;
        private readonly float[] _shifts;

        public WallPanelView Panel { get; private set; }
        public bool IsOpen => Panel != null && !_leaving;
        public bool Swapped { get; private set; }
        public PanelAsk Ask => _ask;
        public event Action SmallTapped;
        public event Action Closed;

        private VisualElement View => _ask.Content.Element;

        internal WorldPanel(WorldLayer layer, PlaceWorldGroup group, WallPanelView panel, PanelAsk ask)
        {
            (_layer, _group, Panel, _ask) = (layer, group, panel, ask);
            _shifts = new float[ask.PartShares.Count];
            if (!string.IsNullOrEmpty(ask.Line)) panel.LineKind = ask.Line;
            panel.LineCell = ask.LineCell;
            panel.HoldGuide(ask.GuidePhoto, ask.GuideName);
            Whole();
            panel.SmallTapped += OnSmall;
            panel.Laid += Tick;
            foreach (var m in layer.Session.SpawnedMarkers)
                if (m != null && m.PoiId == group.PoiId) { _marker = m; break; }
            if (ask.ChoosesMarker && _marker != null) _marker.SetSelected(true);
            Loops(ask.Idle.Loops);
            Lift(0);
            Come();
        }

        private void OnSmall() => SmallTapped?.Invoke();

        private void Come()
        {
            float draw = 0f;
            if (Panel.Line != null)
            {
                draw = UiMotion.Plays(View, MotionRule.Entrance) && ThemeController.TryResolverFor(View, out var theme) && theme.TryNumber(DrawToken, out float d) ? d : 0f;
                Panel.Line.DrawIn(draw);
            }
            if (string.IsNullOrEmpty(_ask.Enter)) return;
            if (draw > 0f && _ask.EnterAfterLine && Panel.isActiveAndEnabled)
            {
                View.style.visibility = Visibility.Hidden;
                Panel.StartCoroutine(EnterAfter(draw));
            }
            else Enter();
        }

        private IEnumerator EnterAfter(float wait)
        {
            yield return new WaitForSecondsRealtime(wait);
            if (!IsOpen || Panel.Content != _ask.Content) yield break;
            View.style.visibility = StyleKeyword.Null;
            Enter();
        }

        private void Enter()
        {
            UiEffects.Enter(View, EffectRoles.EnterPanel, _ask.Enter, pivot: _ask.Pivot);
            for (int i = 0; i < _ask.EnterParts.Count; i++) UiEffects.Enter(_ask.EnterParts[i], EffectRoles.EnterList, _ask.PartsEnter, i + 1);
        }

        private void Tick(WallPanelView panel)
        {
            if (panel != Panel || _leaving) return;
            Lift(panel.Seen);
            var idle = _ask.Idle;
            if (!idle.Loops) return;
            if (panel.Touched) _upAt = Time.unscaledTimeAsDouble;
            else if (Time.unscaledTimeAsDouble - _upAt >= idle.HoldS) _t += Time.unscaledDeltaTime;
            double wave = Math.Sin(2 * Math.PI * _t / idle.PeriodS);
            panel.IdlePt = new Vector2(0f, (float)(idle.AmpPt * wave));
            panel.IdleDeg = (float)(idle.TiltDeg * wave);
        }

        private void Lift(double seenDeg)
        {
            double cell = _layer.PanelCm;
            Panel.Lift = (float)PanelLiftRule.PanelCm(_ask.Lift, cell, _ask.LiftCapCm, _ask.LiftBase);
            if (_ask.Lift != PanelLift.Layered || _ask.PartsShifted == null) return;
            for (int i = 0; i < _ask.PartShares.Count; i++)
                _shifts[i] = (float)PanelLiftRule.ShiftPx(_ask.Lift, cell, _ask.LiftCapCm, _ask.LiftBase, _ask.PartShares[i], Panel.DesignPxPerCm, seenDeg, _ask.PartMaxPx);
            _ask.PartsShifted(_shifts);
        }

        private void Loops(bool on)
        {
            var director = _layer.Session != null ? _layer.Session.GetComponent<EffectDirector>() : null;
            if (director != null) director.LoopsTaken = on ? 1 : 0;
        }

        public void Close(bool seen = true)
        {
            if (Panel == null || _leaving) return;
            var panel = Let(true);
            bool atOnce = !seen || string.IsNullOrEmpty(_ask.Enter) || !UiMotion.Plays(View, MotionRule.Transition) || !panel.isActiveAndEnabled;
            if (atOnce) { Gone(); return; }
            var picking = View.pickingMode;
            View.pickingMode = PickingMode.Ignore;
            View.SetEnabled(false);
            UiEffects.Leave(View, EffectRoles.EnterPanel, _ask.Enter, _ask.Pivot, () =>
            {
                View.SetEnabled(true);
                View.pickingMode = picking;
                Gone();
            });
        }

        internal void HandOver(bool keepMarker)
        {
            if (Panel == null || _leaving) return;
            Let(!keepMarker);
            Whole();
            Swapped = true;
            Panel = null;
            Closed?.Invoke();
        }

        private void Whole()
        {
            View.SetEnabled(true);
            View.style.visibility = StyleKeyword.Null;
        }

        private WallPanelView Let(bool unmark)
        {
            _leaving = true;
            var panel = Panel;
            panel.Laid -= Tick;
            panel.SmallTapped -= OnSmall;
            if (unmark && _ask.ChoosesMarker && _marker != null) _marker.SetSelected(false);
            Loops(false);
            panel.IdlePt = Vector2.zero;
            panel.IdleDeg = 0f;
            return panel;
        }

        private void Gone()
        {
            Panel = null;
            _group.ClosePanel(this);
            Closed?.Invoke();
        }
    }
}
