// A laid piece's own controls: close, size, move, reset, the held halo.
// §19 R2 / R3 / §20e: ✕ at the piece's top-left, a column at its top-right: size (a one-finger drag on it sizes the piece), move (opens the move arrows, PieceGizmoView; the chosen disc while open), reset (shown once the piece differs from its automatic pose, until reset); the held halo (TsHalo Edged) while a finger holds it. Kit parts only, no words.
// WorldPiece drives it each frame (where, what shows); it sits in the world's own document under the screen UI (WorldLayer.WorldRoot), kept inside the free area.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PieceControlsView
    {
        public const string HostName = "piece-controls", Size = "s", Glass = "glass", Chosen = "main";

        private readonly VisualElement _host = new() { name = HostName, pickingMode = PickingMode.Ignore };
        private readonly VisualElement _haloHost = new() { name = "piece-held", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _column = new() { name = "piece-controls-column", pickingMode = PickingMode.Ignore };
        private Vector2 _sizeFrom;
        private int _sizePointer = -1;

        public TsIconButton Close { get; }
        public TsIconButton Scale { get; }
        public TsIconButton Reset { get; }
        public TsIconButton Move { get; }
        public TsHalo Halo { get; } = new() { Edged = true, Shape = TsHalo.Box };
        public bool Shown { get; private set; }
        public bool ResetShown { get; private set; }
        public bool HaloShown => _haloHost.resolvedStyle.display == DisplayStyle.Flex;
        public VisualElement Host => _host;

        public event Action<Vector2, Vector2> SizeDragged;
        public event Action SizeStarted, SizeEnded;

        internal PieceControlsView(VisualElement root, Action close, Action reset, Action move)
        {
            _host.StretchToParentSize();
            Close = new TsIconButton(TsIcons.Close, "glass", Size, close) { name = "piece-close" };
            Scale = new TsIconButton(TsIcons.Scale, "glass", Size) { name = "piece-scale" };
            Reset = new TsIconButton(TsIcons.Reset, "glass", Size, reset) { name = "piece-reset" };
            Move = new TsIconButton(TsIcons.Move, Glass, Size, move) { name = "piece-move" };
            foreach (var e in new VisualElement[] { _haloHost, Close, _column })
            {
                e.style.position = Position.Absolute;
                e.style.display = DisplayStyle.None;
                _host.Add(e);
            }
            _haloHost.Add(Halo);
            Halo.StretchToParentSize();
            _column.Add(Scale);
            _column.Add(Move);
            _column.Add(Reset);
            Scale.RegisterCallback<PointerDownEvent>(SizeDown, TrickleDown.TrickleDown);
            Scale.RegisterCallback<PointerMoveEvent>(SizeMove, TrickleDown.TrickleDown);
            Scale.RegisterCallback<PointerUpEvent>(SizeUp, TrickleDown.TrickleDown);
            AttachTo(root);
        }

        internal void AttachTo(VisualElement root)
        {
            if (root == null || _host.parent == root) return;
            root.Insert(0, _host);
        }

        public bool Attached => _host.panel != null;

        internal void Show(Rect piece, Rect area, bool controls, bool reset, bool held, bool canClose, bool canSize, bool canReset, bool canMove = false, bool moving = false)
        {
            _haloHost.style.display = held ? DisplayStyle.Flex : DisplayStyle.None;
            if (held) Place(_haloHost, piece);
            Fade(Close, controls && canClose, Shown && canClose);
            bool resetNow = reset && canReset;
            Scale.style.display = canSize && (controls || resetNow) ? DisplayStyle.Flex : DisplayStyle.None;
            Scale.style.visibility = controls ? Visibility.Visible : Visibility.Hidden;
            if (resetNow && !ResetShown) UiMotion.Enter(Reset, "fade");
            Reset.style.display = resetNow ? DisplayStyle.Flex : DisplayStyle.None;
            Move.style.display = canMove && (controls || resetNow) ? DisplayStyle.Flex : DisplayStyle.None;
            Move.style.visibility = controls ? Visibility.Visible : Visibility.Hidden;
            string kind = moving ? Chosen : Glass;
            if (Move.Kind != kind) Move.Kind = kind;
            bool column = controls && (canSize || canMove) || resetNow;
            if (column && !(Shown || ResetShown)) UiMotion.Enter(_column, "fade");
            _column.style.display = column ? DisplayStyle.Flex : DisplayStyle.None;
            Shown = controls;
            ResetShown = resetNow;
            if (!controls && !resetNow) return;
            float d = Disc();
            var c = Clamp(new Rect(piece.xMin - d / 2, piece.yMin - d / 2, d, d), area);
            Close.style.left = c.x;
            Close.style.top = c.y;
            var r = Clamp(new Rect(piece.xMax - d / 2, piece.yMin - d / 2, d, d * 3), area);
            _column.style.left = r.x;
            _column.style.top = r.y;
        }

        private static void Fade(VisualElement e, bool show, bool was)
        {
            if (show && !was) UiMotion.Enter(e, "fade");
            e.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private float Disc()
        {
            float h = Close.resolvedStyle.height;
            return float.IsNaN(h) || h < 1f ? (float)KitTheme.Number(WorldPiece.TouchToken) : h;
        }

        private static void Place(VisualElement e, Rect r)
        {
            e.style.left = r.x;
            e.style.top = r.y;
            e.style.width = r.width;
            e.style.height = r.height;
        }

        private static Rect Clamp(Rect r, Rect area)
        {
            if (area.width <= 0 || area.height <= 0) return r;
            float x = Mathf.Clamp(r.x, area.xMin, Mathf.Max(area.xMin, area.xMax - r.width)), y = Mathf.Clamp(r.y, area.yMin, Mathf.Max(area.yMin, area.yMax - r.height));
            return new Rect(x, y, r.width, r.height);
        }

        public Rect? Box(VisualElement e) => e.resolvedStyle.display == DisplayStyle.Flex && e.panel != null ? e.worldBound : (Rect?)null;

        private void SizeDown(PointerDownEvent e)
        {
            _sizePointer = e.pointerId;
            _sizeFrom = e.position;
            Scale.CapturePointer(e.pointerId);
            SizeStarted?.Invoke();
        }

        private void SizeMove(PointerMoveEvent e)
        {
            if (e.pointerId != _sizePointer) return;
            SizeDragged?.Invoke(_sizeFrom, e.position);
        }

        private void SizeUp(PointerUpEvent e)
        {
            if (e.pointerId != _sizePointer) return;
            Scale.ReleasePointer(e.pointerId);
            _sizePointer = -1;
            SizeEnded?.Invoke();
        }

        internal void Dispose() => _host.RemoveFromHierarchy();
    }
}
