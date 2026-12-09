using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    // The light on a block the guide shows (DC-85; dc3 s07, s08, lk05): a ring on a point of the block's picture, else the CTA light round
    // the block.
    // With a point: the header spotlight's ring (Media.uss .card-hero__ring) in the CTA gold with its halo (TsHalo, the App tab's light),
    // centred on the point of the n-th picture of the block (x, y from 0 to 1 across the picture's frame as the card shows it); it stands on
    // the block's slot, over every picture (a picture clipped by its block, Then & now's Before, never hides it). With no
    // point, or a block with no picture: the App tab's CTA light round the block's slot (TsHalo Box). One mark at a time; Clear takes it.
    public sealed class CardShowMark
    {
        public const string RingClass = "card-show__ring", LitClass = "card-show--lit";

        private VisualElement _ring;
        private TsHalo _rim;
        private VisualElement _lit;
        private VisualElement _frame;
        private Vector2 _point;

        public VisualElement Ring => _ring;
        public TsHalo Rim => _rim;
        // The slot or the picture frame the mark stands on (null: none)
        public VisualElement On => _ring != null ? _ring.parent : _lit;

        // Light `slot`'s picture `item` at `point`, else the whole slot
        public void Light(VisualElement slot, int item, Vector2? point)
        {
            Clear();
            if (slot == null) return;
            var frames = slot.Query(className: "card-image").ToList();
            if (point.HasValue && frames.Count > 0)
            {
                _frame = frames[Mathf.Clamp(item, 0, frames.Count - 1)];
                _point = new Vector2(Mathf.Clamp01(point.Value.x), Mathf.Clamp01(point.Value.y));
                _ring = new VisualElement { name = "card-show-ring", pickingMode = PickingMode.Ignore };
                _ring.AddToClassList("card-hero__ring");
                _ring.AddToClassList(RingClass);
                _ring.style.position = Position.Absolute;
                _ring.Add(new TsHalo { Shape = TsHalo.Disc, pickingMode = PickingMode.Ignore });
                slot.Add(_ring);
                slot.RegisterCallback<GeometryChangedEvent>(Place);
                _frame.RegisterCallback<GeometryChangedEvent>(Place);
                Place(null);
                return;
            }
            _lit = slot;
            _lit.AddToClassList(LitClass);
            _rim = new TsHalo { Shape = TsHalo.Box, name = "card-show-rim", pickingMode = PickingMode.Ignore };
            _lit.Insert(0, _rim);
        }

        // The ring's centre on the point of its picture, in the slot's own space
        private void Place(GeometryChangedEvent e)
        {
            if (_ring?.parent == null || _frame == null) return;
            var r = _frame.layout;
            var at = _frame.parent.ChangeCoordinatesTo(_ring.parent, new Vector2(r.x + _point.x * r.width, r.y + _point.y * r.height));
            _ring.style.left = at.x - _ring.parent.resolvedStyle.borderLeftWidth;
            _ring.style.top = at.y - _ring.parent.resolvedStyle.borderTopWidth;
        }

        public void Clear()
        {
            _ring?.parent?.UnregisterCallback<GeometryChangedEvent>(Place);
            _frame?.UnregisterCallback<GeometryChangedEvent>(Place);
            _frame = null;
            _ring?.RemoveFromHierarchy();
            _ring = null;
            _rim?.RemoveFromHierarchy();
            _rim = null;
            _lit?.RemoveFromClassList(LitClass);
            _lit = null;
        }
    }
}
