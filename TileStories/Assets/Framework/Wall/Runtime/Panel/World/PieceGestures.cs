// The laid pieces' touches: the first finger decides, once.
// §3 touch table: a gesture whose first finger begins on screen UI, a piece's controls or a wall panel is theirs; on an open move arrow (U-WC2-8h) the piece's, one axis from the touch's start, only that finger drives it and its lift ends it, later fingers ignored; on a piece's bar a tap is the bar's, a drag past the slop the piece's; on a piece (the topmost) the piece's, else the wall's; later fingers join it; a gesture begun anywhere but on a piece, its controls or its bar closes that piece's arrows. One finger moves, two lock one axis on the fingers' own travel (PieceTransformRule.Split): size, twist, tilt (Roll: per finger cm); a lifted finger hands the gesture to the one left, which moves it on, never a tap; a tap shows the controls and the bar, a double tap resets; a tap on a See through (its quad or its item's piece) is the sight's (Tapped, U-CL-WALL-WORLD).
// One per WorldLayer, ticked before the pieces; a faded piece (Gone) takes no touch (U-MD11); one ScreenUIHit claim; the wall is inert while a piece is held (WorldLayer.Hold). In the Editor only: the mouse is one finger, the wheel sizes, Shift+drag tilts, Ctrl+drag twists; Alt is the demo's orbit. Trace: the last decisions, for test messages.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using TileStories.Services;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

namespace TileStories.Wall
{
    public sealed class PieceGestures
    {
        private const int MouseId = -1;

        private readonly WorldLayer _layer;
        private readonly List<int> _ids = new();
        private readonly Dictionary<int, Vector2> _at = new(), _from = new();
        private Owner _who;
        private WorldPiece _piece;
        private IDisposable _hold;
        private bool _two, _mouseKeys, _multi;
        private Vector2 _a0, _b0, _barAt;
        private HandleAxis _axis;
        private GizmoAxis _arrow;
        private int _arrowId = NoId;
        private const int NoId = int.MinValue;
        private readonly List<int> _gone = new();
        private readonly List<Vector2> _pts = new();
        private double _lastTap = -1;
        private WorldPiece _lastTapped;
        private SeeThroughView _sight;
        private Vector2 _sightAt;

        private enum Owner { None, Screen, Wall, Piece, Bar }

        public WorldPiece Held => _who == Owner.Piece ? _piece : null;

        public string Trace { get; private set; } = "";

        internal PieceGestures(WorldLayer layer) => _layer = layer;

        internal void Enable()
        {
            EnhancedTouch.EnhancedTouchSupport.Enable();
            ScreenUIHit.Claim(Owns);
        }

        internal void Disable()
        {
            ScreenUIHit.Unclaim(Owns);
            End(false);
            EnhancedTouch.EnhancedTouchSupport.Disable();
        }

        private bool Owns(Vector2 px)
        {
            if (_who == Owner.Piece || _who == Owner.Bar) return _piece != null && !_piece.Returning;
            if (_who != Owner.None) return false;
            var cam = Camera.main;
            if (cam == null) return false;
            var pt = ScreenFrame.Of(cam).ToPt(px);
            return Arrow(pt).Piece != null || Hit(pt) != null;
        }

        private (WorldPiece Piece, GizmoAxis Axis) Arrow(Vector2 pt)
        {
            (WorldPiece, GizmoAxis) best = (null, GizmoAxis.None);
            foreach (var g in _layer.Places)
                foreach (var p in g.Pieces)
                {
                    if (p == null || p.Returning || !p.GizmoOpen) continue;
                    var a = p.GizmoHit(pt);
                    if (a != GizmoAxis.None && (best.Item1 == null || p.Order > best.Item1.Order)) best = (p, a);
                }
            return best;
        }

        private WorldPiece OwnerOf(VisualElement picked)
        {
            if (picked == null) return null;
            foreach (var g in _layer.Places)
                foreach (var p in g.Pieces)
                    if (p != null && (p.Controls.Host.Contains(picked) || p.Commands.Contains(picked))) return p;
            return null;
        }

        private void CloseArrows(WorldPiece keep)
        {
            foreach (var g in _layer.Places)
                foreach (var p in g.Pieces)
                    if (p != null && p != keep && p.CloseGizmo()) Note("arrows closed");
        }

        private WorldPiece Hit(Vector2 pt)
        {
            WorldPiece best = null;
            foreach (var g in _layer.Places)
                foreach (var p in g.Pieces)
                    if (p != null && !p.Returning && !p.Gone && p.Holds(pt) && (best == null || p.Order > best.Order)) best = p;
            return best;
        }

        internal void Tick()
        {
            var cam = Camera.main;
            if (cam == null) return;
            var frame = ScreenFrame.Of(cam);
            bool began = false;
            var gone = _gone;
            gone.Clear();
            foreach (var t in EnhancedTouch.Touch.activeTouches)
            {
                var pt = frame.ToPt(t.screenPosition);
                if (t.phase == UnityEngine.InputSystem.TouchPhase.Began && !_ids.Contains(t.touchId))
                {
                    if (_ids.Count == 0) Begin(frame, t.startScreenPosition, t.touchId);
                    _ids.Add(t.touchId);
                    _from[t.touchId] = frame.ToPt(t.startScreenPosition);
                    began = true;
                }
                if (!_ids.Contains(t.touchId)) continue;
                if (t.phase == UnityEngine.InputSystem.TouchPhase.Ended || t.phase == UnityEngine.InputSystem.TouchPhase.Canceled) gone.Add(t.touchId);
                else _at[t.touchId] = pt;
            }
            Mouse(frame, ref began, gone);
            if ((_who == Owner.Piece || _who == Owner.Bar) && _piece == null) _who = Owner.Screen;
            if (_who == Owner.Bar)
                foreach (var v in _at.Values)
                    if (SnapAidRule.Lifts(v.x - _barAt.x, v.y - _barAt.y)) { Promote(cam); break; }
            if (_sight != null && _at.Count > 1) _sight = null;
            if (_sight != null)
                foreach (var v in _at.Values)
                    if (SnapAidRule.Lifts(v.x - _sightAt.x, v.y - _sightAt.y)) { _sight = null; break; }
            if (_who == Owner.Piece) Drive(cam, began);
            if (_arrow != GizmoAxis.None && gone.Contains(_arrowId)) { End(true); return; }
            foreach (var id in gone) { _ids.Remove(id); _at.Remove(id); _from.Remove(id); }
            if (_ids.Count == 0 && _who != Owner.None) End(true);
            else if (gone.Count > 0 && _who == Owner.Piece) Rebase(cam);
        }

        private void Mouse(ScreenFrame frame, ref bool began, List<int> gone)
        {
            var m = UnityEngine.InputSystem.Mouse.current;
            if (Touchscreen.current != null || m == null) return;
            var px = m.position.ReadValue();
            bool alt = Keyboard.current != null && (Keyboard.current.leftAltKey.isPressed || Keyboard.current.rightAltKey.isPressed);
            if (m.leftButton.wasPressedThisFrame && !alt && _ids.Count == 0)
            {
                Begin(frame, px, MouseId);
                _ids.Add(MouseId);
                _from[MouseId] = frame.ToPt(px);
                began = true;
            }
            if (!_ids.Contains(MouseId)) return;
            if (m.leftButton.isPressed) _at[MouseId] = frame.ToPt(px);
            else gone.Add(MouseId);
        }

        private void Begin(ScreenFrame frame, Vector2 startPx, int id)
        {
            var pt = frame.ToPt(startPx);
            _two = false;
            _axis = HandleAxis.None;
            _arrow = GizmoAxis.None;
            _arrowId = id;
            var picked = ScreenUIHit.Picked(startPx);
            bool bar = Within(picked, PlacingAidsView.CommandsName);
            if (ScreenOwns(picked) || OnPanel(pt)) { CloseArrows(OwnerOf(picked)); _who = Owner.Screen; Note("screen " + Path(picked) + " at " + pt); return; }
            var arrow = Arrow(pt);
            if (arrow.Piece != null)
            {
                CloseArrows(arrow.Piece);
                (_piece, _arrow) = arrow;
                _who = Owner.Piece;
                _hold = _layer.Hold();
                _mouseKeys = false;
                Note("arrow " + _arrow + " at " + pt);
                return;
            }
            if (!bar && Camera.main is { } cam && _layer.SightAt(cam, pt) is { } sight)
            {
                CloseArrows(null);
                (_sight, _sightAt, _who) = (sight, pt, Owner.Wall);
                Note("see through at " + pt);
                return;
            }
            _piece = Hit(pt);
            CloseArrows(_piece != null ? _piece : bar ? OwnerOf(picked) : null);
            if (_piece == null) { _who = bar ? Owner.Screen : Owner.Wall; Note((bar ? "bar " : "wall ") + "at " + pt); return; }
            if (bar) { _who = Owner.Bar; _barAt = pt; Note("bar over a piece at " + pt); return; }
            Note("piece at " + pt);
            _who = Owner.Piece;
            _hold = _layer.Hold();
            _mouseKeys = false;
        }

        private string Path(VisualElement e)
        {
            var world = WorldLayers.Root(_layer, WorldLayerId.WorldScreen);
            string path = "";
            for (int i = 0; e != null && i < 8; e = e.parent, i++) path += (e == world ? "[world]" : e.name + ":" + e.GetType().Name + (e.visible ? "" : "(hidden)")) + "<";
            return path;
        }

        private void Note(string what) => Trace = (what + "; " + Trace).Substring(0, Mathf.Min(400, what.Length + 2 + Trace.Length));

        private void Promote(Camera cam)
        {
            _who = Owner.Piece;
            _hold = _layer.Hold();
            _mouseKeys = false;
            _piece.Press(cam, _barAt);
            if (_ids.Count >= 2 && _from.TryGetValue(_ids[0], out var a) && _from.TryGetValue(_ids[1], out var b))
            {
                _two = true;
                _axis = HandleAxis.None;
                (_a0, _b0) = (a, b);
                _piece.BeginTurn();
            }
            Note("bar drag → piece");
        }

        private bool Within(VisualElement picked, string name)
        {
            var world = WorldLayers.Root(_layer, WorldLayerId.WorldScreen);
            for (var e = picked; e != null && e != world; e = e.parent)
                if (e.name == name) return world != null && world.Contains(picked);
            return false;
        }

        private bool ScreenOwns(VisualElement picked)
        {
            var world = WorldLayers.Root(_layer, WorldLayerId.WorldScreen);
            if (picked == null) return false;
            if (world == null || picked != world && !world.Contains(picked)) return true;
            bool button = false;
            for (var e = picked; e != null && e != world; e = e.parent)
            {
                button |= e is Button;
                if (button && e.name == PieceControlsView.HostName) return true;
            }
            return false;
        }

        private bool OnPanel(Vector2 pt)
        {
            foreach (var p in _layer.Panels)
                if (p != null && p.Shown && new Rect((float)p.Box.X, (float)p.Box.Y, (float)p.Box.W, (float)p.Box.H).Contains(pt)) return true;
            return false;
        }

        private void Drive(Camera cam, bool began)
        {
            if (_arrow != GizmoAxis.None)
            {
                if (!_at.TryGetValue(_arrowId, out var at)) return;
                if (_piece.Along == GizmoAxis.None) _piece.BeginAlong(cam, _arrow, _from.TryGetValue(_arrowId, out var start) ? start : at);
                _piece.AlongTo(cam, at);
                return;
            }
            var pts = _pts;
            pts.Clear();
            foreach (var id in _ids)
                if (_at.TryGetValue(id, out var v)) pts.Add(v);
            if (pts.Count == 0) return;
            if (pts.Count == 1 && !_two)
            {
                if (began) _piece.Press(cam, pts[0]);
                else if (!EditorKeys(cam, pts[0])) _piece.DragTo(cam, pts[0]);
                return;
            }
            if (pts.Count < 2) return;
            if (!_two || began)
            {
                _two = true;
                _axis = HandleAxis.None;
                (_a0, _b0) = (pts[0], pts[1]);
                _piece.BeginTurn();
                return;
            }
            Two(cam, pts[0], pts[1]);
        }

        private void Two(Camera cam, Vector2 a, Vector2 b)
        {
            double span0 = Vector2.Distance(_a0, _b0), span = Vector2.Distance(a, b);
            double twist = -Vector2.SignedAngle(_b0 - _a0, b - a);
            var push = (a + b) / 2f - (_a0 + _b0) / 2f;
            bool tilt = _piece.Handling.Can(PieceHandle.Tilt);
            if (_axis == HandleAxis.None && (_axis = PieceTransformRule.Split(span0, span, twist, push, tilt)) != HandleAxis.None) Note("axis " + _axis);
            if (_axis == HandleAxis.Size && _piece.Handling.Can(PieceHandle.Size)) _piece.TurnSize(span0, span);
            else if (_axis == HandleAxis.Twist && _piece.Handling.Can(PieceHandle.Twist)) _piece.TurnTwist((float)twist);
            else if (_axis == HandleAxis.Tilt && tilt) _piece.TurnTilt(PieceTransformRule.Roll(push, DockHeightRule.PtPerCm));
        }

        private bool EditorKeys(Camera cam, Vector2 at)
        {
#if UNITY_EDITOR
            var kb = Keyboard.current;
            if (!_ids.Contains(MouseId) || kb == null) return false;
            bool shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed, ctrl = kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed;
            if (!shift && !ctrl) return false;
            if (!_mouseKeys)
            {
                _mouseKeys = true;
                _a0 = at;
                _piece.BeginTurn();
                return true;
            }
            var c = _piece.SeenRect.center;
            if (ctrl && _piece.Handling.Can(PieceHandle.Twist)) _piece.TurnTwist(-Vector2.SignedAngle(_a0 - c, at - c));
            else if (shift && _piece.Handling.Can(PieceHandle.Tilt)) _piece.TurnTilt(PieceTransformRule.Roll(at - _a0, DockHeightRule.PtPerCm));
            return true;
#else
            return false;
#endif
        }

        internal void Wheel()
        {
#if UNITY_EDITOR
            var m = UnityEngine.InputSystem.Mouse.current;
            var cam = Camera.main;
            if (m == null || cam == null || Touchscreen.current != null) return;
            float y = m.scroll.ReadValue().y;
            if (Mathf.Abs(y) < 0.01f) return;
            var p = Hit(ScreenFrame.Of(cam).ToPt(m.position.ReadValue()));
            if (p == null || !p.Handling.Can(PieceHandle.Size)) return;
            p.BeginTurn();
            p.TurnSize(1, y > 0 ? 1.1 : 1 / 1.1);
            p.EndTurn();
#endif
        }

        private void Rebase(Camera cam)
        {
            if (_arrow != GizmoAxis.None) return;
            var pts = _pts;
            pts.Clear();
            foreach (var id in _ids)
                if (_at.TryGetValue(id, out var v)) pts.Add(v);
            if (pts.Count >= 2) { (_a0, _b0) = (pts[0], pts[1]); _axis = HandleAxis.None; _piece.BeginTurn(); }
            else if (pts.Count == 1 && _two)
            {
                _piece.EndTurn();
                (_two, _multi) = (false, true);
                _piece.Press(cam, pts[0]);
                Note("one finger left: moves on");
            }
            else if (pts.Count == 1) _piece.Regrab(cam, pts[0]);
        }

        private void End(bool release)
        {
            if (_who == Owner.Piece && _piece != null && _arrow != GizmoAxis.None) _piece.EndAlong();
            else if (_who == Owner.Piece && _piece != null && release)
            {
                if (_two || _mouseKeys) _piece.EndTurn();
                bool tap = !_two && !_mouseKeys && _piece.Release() && !_multi;
                if (tap)
                {
                    double now = Time.unscaledTimeAsDouble;
                    if (_lastTapped == _piece && PinchRule.DoubleTap(_lastTap, now))
                    {
                        _lastTap = -1;
                        _piece.ResetPose();
                    }
                    else (_lastTap, _lastTapped) = (now, _piece);
                }
            }
            if (release && _sight != null) _sight.Tap();
            _sight = null;
            _hold?.Dispose();
            _hold = null;
            _who = Owner.None;
            _piece = null;
            _two = _mouseKeys = _multi = false;
            _arrow = GizmoAxis.None;
            _arrowId = NoId;
            _ids.Clear();
            _at.Clear();
            _from.Clear();
        }
    }
}
