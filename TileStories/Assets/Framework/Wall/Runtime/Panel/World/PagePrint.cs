// A page's printer in the world (IWorldPrint, U-MD11).
// WorldLayer.Print makes it: the page's slots as the place's PrintSlots (its records' kinds the world takes; its dock a Dock row), Use re-lists them (a kept item keeps its piece);
// a printed piece's tap is Tapped (its item); Dispose (and an empty list) stops the print and flies its pieces back; Dispose frees the row.
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class PagePrint : IWorldPrint
    {
        private readonly WorldLayer _layer;
        private readonly PlaceWorldGroup _group;
        private readonly WorldPrintAsk _ask;
        private Action _row;

        public event Action<string> Tapped;

        public PlaceWorldGroup Group => _group;
        public string Owner => _ask.Owner;

        internal PagePrint(WorldLayer layer, PlaceWorldGroup group, WorldPrintAsk ask)
        {
            (_layer, _group, _ask) = (layer, group, ask);
            if (ask.Dock != null) _row = layer.Add(WorldRow.Dock, ask.Dock);
        }

        public void Use(IReadOnlyList<WorldSlot> slots)
        {
            if (_group == null) return;
            var list = new List<PrintSlot>();
            foreach (var s in slots ?? Array.Empty<WorldSlot>())
            {
                var record = s == null || string.IsNullOrEmpty(s.ItemId) ? null : _layer.Records?.Invoke(s.ItemId);
                if (!WorldMediaRule.Takes(record)) continue;
                var item = WorldItem.Of(record, s.Picture);
                item.Owner = item.Entry = _ask.Owner ?? "";
                item.Importance = WorldMediaRule.Importance(record);
                var slot = s.Slot;
                list.Add(new PrintSlot
                {
                    Item = item, Held = list.Count < _ask.Lead, Across = _ask.Across, Paged = true, Opens = p => Tapped?.Invoke(p.Item.Id),
                    Slot = () => slot?.Invoke() is ScreenRect r ? new Rect((float)r.L, (float)r.T, (float)r.W, (float)r.H) : null,
                });
            }
            if (list.Count == 0) _group.ReturnAll(_ask.Owner);
            else _group.Print(list, () => _ask.Line?.Invoke() is double y ? (float)y : null, PlacingAids.Visit(WorldClassResolver.SnapOverlapOf(_layer.World, _layer.App)));
        }

        public void Dispose()
        {
            _group?.ReturnAll(_ask.Owner);
            _row?.Invoke();
            _row = null;
        }
    }
}
