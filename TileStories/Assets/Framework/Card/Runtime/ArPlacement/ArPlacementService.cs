// The card's AR placement: one model laid by the world container.
// _3.1 step 10B.1, U-MD-3D-WORLD: ONE model in the world at a time, a client of the container (§19b 3D row): Place hands the block's model to its place's group (group.Lay with an Object3DContent piece, the visit's aids: it floats on its ring by the place, the visitor handles it), Remove and a replacing Place send it back; the block's scale (real size, a height, marker diameters) is data the container reads (ModelSize); the block's Offset From Wall is the item's world.depth, which the container seats it by (WorldDepth.FrontOf, the arrangement's layers over it). No world code here: kit_lint §14, WorldOwnerGuardTests.ArPlacement_….
// The card host builds it over the wall (WallArSurface) with its place's group; the gallery has no wall, so a tap there lays nothing (the button still follows the wall). The load is given back when the piece goes (WorldItem.Release).
using System;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class ArPlacementService : ICardArPlacement, IDisposable
    {
        public const string Owner = "card:place_in_ar";

        private readonly IArWall _wall;
        private readonly Func<IMediaSource> _media;
        private readonly Func<string, PlaceWorldGroup> _place;

        public WorldPiece Placed => _piece != null ? _piece : null;
        public ArPlacementRequest Current { get; private set; }

        public event Action Changed;

        private WorldPiece _piece;

        public ArPlacementService(IArWall wall, Func<IMediaSource> media, Func<string, PlaceWorldGroup> place)
        {
            _wall = wall;
            _media = media;
            _place = place;
            if (_wall != null) _wall.LocalisationChanged += OnLocalisationChanged;
        }

        public bool CanPlace => _wall != null && _wall.IsLocalised;

        public bool IsPlaced(string poiId, string blockKey) =>
            Placed != null && Current != null && Current.Poi?.id == poiId && Current.BlockKey == blockKey;

        public POIData PlacedPoi => Placed != null ? Current?.Poi : null;

        public bool Place(ArPlacementRequest request)
        {
            if (!CanPlace || _place == null || request?.Poi == null || string.IsNullOrEmpty(request.ModelPath)) return false;
            var group = _place(request.Poi.id);
            var media = _media?.Invoke();
            if (group == null || media == null) return false;
            var prefab = media.Load<GameObject>(request.ModelPath);
            var box = Object3DContent.BoundsOf(prefab);
            if (prefab == null || box == null)
            {
                if (prefab != null) media.Release(request.ModelPath);
                Debug.LogWarning("[Card] place_in_ar: the model '" + request.ModelPath + "' could not be loaded");
                return false;
            }
            RemoveWithoutNotice();
            string path = request.ModelPath;
            var item = new WorldItem
            {
                Id = Owner + ":" + request.Poi.id + "/" + request.BlockKey, Owner = Owner, Entry = Owner, Kind = MediaKind.Model,
                Model = prefab, Box = box, Size3D = SizeOf(request), MarkerM = _wall.MarkerDiameterOf(request.Poi) * (_wall.Root != null ? _wall.Root.lossyScale.x : 1f),
                Release = () => media.Release(path),
            };
            item.World.verb = MediaWorldVerbs.Float;
            item.World.depth = Mathf.Max(0f, request.OffsetCm);
            var piece = group.Lay(item, PlacingAids.Visit());
            if (piece == null)
            {
                media.Release(path);
                return false;
            }
            _piece = piece;
            Current = request;
            piece.Closed += OnClosed;
            DevLog.Detail(LogDomain.Card, "[Card] place_in_ar laid '" + path + "' for " + request.Poi.id + "/" + request.BlockKey);
            Changed?.Invoke();
            return true;
        }

        public static ModelSize SizeOf(ArPlacementRequest request) => request.ScaleMode switch
        {
            ArPlacementRule.ScaleHeightCm => ModelSize.Height(request.HeightCm / 100f),
            ArPlacementRule.ScaleMarkerMultiple => ModelSize.Markers(request.MarkerMultiple),
            _ => ModelSize.Largest(0f),
        };

        public void Remove()
        {
            if (Placed == null && Current == null) return;
            RemoveWithoutNotice();
            Changed?.Invoke();
        }

        public void SelectionChanged(string poiId)
        {
            if (Current == null || !ArPlacementRule.RemovesOnSelection(Current.Poi?.id, poiId, Current.KeepOnSwitch)) return;
            DevLog.Detail(LogDomain.Card, "[Card] place_in_ar: " + Current.Poi?.id + " -> " + (poiId ?? "(closed)") + ", the model goes");
            Remove();
        }

        public void Dispose()
        {
            RemoveWithoutNotice();
            if (_wall != null) _wall.LocalisationChanged -= OnLocalisationChanged;
        }

        private void RemoveWithoutNotice()
        {
            if (Placed != null)
            {
                _piece.Closed -= OnClosed;
                if (!_piece.Returning) _piece.Return();
                DevLog.Detail(LogDomain.Card, "[Card] place_in_ar sent back '" + Current?.ModelPath + "'");
            }
            _piece = null;
            Current = null;
        }

        private void OnClosed(WorldPiece piece)
        {
            if (piece != _piece) return;
            RemoveWithoutNotice();
            Changed?.Invoke();
        }

        private void OnLocalisationChanged() => Changed?.Invoke();
    }
}
