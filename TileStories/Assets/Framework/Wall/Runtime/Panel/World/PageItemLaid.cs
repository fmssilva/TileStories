// An item page's item laid in the world (IWorldLaid, U-MD10).
// WorldLayer.Lay makes it: the piece pinned to the page, its bar held open, the page's head and dock as screen rows, the place Inside while it stands; Away fades it in place (the page full);
// on the flat wall its spot is framed in the free area above the bar and the dock (FlatWallView.Look), put back after; Closed when the visitor closes the piece; Over its box for the page's parts; Dispose flies it back (a piece it pinned in place, a printed one, is let go and stays, U-MD11), frees the rows, the place back to Rest; while it stands its piece stands alone (WorldLayer.StandAlone).
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PageItemLaid : IWorldLaid
    {
        private readonly WorldLayer _layer;
        private readonly PlaceWorldGroup _group;
        private readonly List<Action> _rows = new();
        private WorldPiece _piece;

        public event Action Closed;

        public WorldPiece Piece => _piece;
        public TsCommandRows Bar => _piece != null ? _piece.Commands : null;
        public UnityEngine.UIElements.VisualElement Over => _piece != null ? _piece.View.Over : null;
        private readonly string _owner;
        private readonly bool _inPlace;
        public Texture Picture { set { if (_piece != null) _piece.Shape.Use(value); } }
        public bool Away { set { if (!_piece) return; _piece.KeptAway = value; _layer.Refade(_piece); } }

        internal PageItemLaid(WorldLayer layer, PlaceWorldGroup group, WorldPiece piece, WorldAsk ask)
        {
            _layer = layer;
            _group = group;
            _piece = piece;
            _owner = ask.Owner ?? "";
            _inPlace = piece.Item != null && piece.Item.Owner != _owner;
            piece.Closed += OnClosed;
            piece.HoldsBar = true;
            if (ask.Top != null) _rows.Add(layer.Add(WorldRow.Top, ask.Top));
            if (ask.Dock != null) _rows.Add(layer.Add(WorldRow.Dock, ask.Dock));
            group.HoldPage(true);
            layer.StandAlone(piece, true);
            _framing = layer.StartCoroutine(Frame(ask));
        }

        private void OnClosed(WorldPiece _) => Closed?.Invoke();

        private Coroutine _framing;
        private Action _flatBack;

        private IEnumerator Frame(WorldAsk ask)
        {
            for (int i = 0; i < 30 && ask.Dock != null && ask.Dock() == null; i++) yield return null;
            yield return null;
            var flat = _layer.Flat;
            string spotId = _piece ? WorldMediaRule.Spot(_piece.Item.World) : null;
            var corners = flat != null && spotId != null ? _group.Spot(spotId, _piece.Item)?.Invoke() : null;
            if (corners == null || corners.Length < 4) yield break;
            var frame = ScreenFrame.Of(flat.ViewCamera);
            var area = _layer.FreeArea(frame);
            double top = area.T, bottom = area.Bottom - KitTheme.Number(WorldPiece.TouchToken) - 2 * KitTheme.Number(WorldPiece.GapToken);
            if (frame.W <= 0 || frame.H <= 0 || bottom - top < frame.H * 0.1) yield break;
            _flatBack = flat.Look(corners, new Rect((float)(area.L / frame.W), (float)(1 - bottom / frame.H), (float)(area.W / frame.W), (float)((bottom - top) / frame.H)));
        }

        public void Dispose()
        {
            if (_framing != null && _layer) _layer.StopCoroutine(_framing);
            _framing = null;
            _flatBack?.Invoke();
            _flatBack = null;
            foreach (var undo in _rows) undo?.Invoke();
            _rows.Clear();
            if (_piece)
            {
                _layer.StandAlone(_piece, false);
                _piece.Closed -= OnClosed;
                if (_inPlace)
                {
                    _piece.HoldsBar = false;
                    if (_piece.PinnedBy == _owner) _piece.Unpin();
                }
                else if (!_piece.Returning) _piece.Return();
            }
            _piece = null;
            _group?.HoldPage(false);
        }
    }
}
