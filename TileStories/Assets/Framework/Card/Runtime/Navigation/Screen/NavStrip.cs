// A row of navigation items that scrolls sideways under a finger.
// A clipped viewport and a row moved by NavStripRule's offset, not a horizontal ScrollView; its drag is a kit SwipeGrab (claimed sideways only).
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class NavStrip
    {
        public VisualElement Viewport { get; }
        public VisualElement Row { get; }
        public float Offset { get; private set; }
        public bool SnapsToItems { get; set; }
        public const string SettlingClass = "ts-strip--settling";

        private readonly SwipeGrab _drag;
        private float _dragStartOffset;
        private VisualElement _pendingShow;
        private bool _pendingCentred;

        public NavStrip(string name, string viewportClass, string rowClass)
        {
            Viewport = new VisualElement { name = name + "-viewport" };
            Viewport.AddToClassList(viewportClass);
            Row = new VisualElement { name = name + "-row" };
            Row.AddToClassList(rowClass);
            Viewport.Add(Row);
            _drag = new SwipeGrab(Viewport, SwipeGrabRule.ClaimsPointer);
            _drag.Claimed += _ =>
            {
                Row.RemoveFromClassList(SettlingClass);
                _dragStartOffset = Offset;
            };
            _drag.Moved += travel => SetOffset(_dragStartOffset - travel.x);
            _drag.Released += _ => Snap();
            Row.RegisterCallback<GeometryChangedEvent>(_ => Relayout());
            Viewport.RegisterCallback<GeometryChangedEvent>(_ => Relayout());
        }

        public float VisibleWidth => Viewport.contentRect.width;

        public void Reset()
        {
            _pendingShow = null;
            SetOffset(0f);
        }

        public void Show(VisualElement item)
        {
            _pendingShow = item;
            _pendingCentred = false;
            Relayout();
        }

        public void ShowCentred(VisualElement item)
        {
            _pendingShow = item;
            _pendingCentred = true;
            Relayout();
        }

        private void Relayout()
        {
            if (_pendingShow != null)
            {
                var box = _pendingShow.layout;
                if (_pendingShow.parent != Row || float.IsNaN(box.width) || float.IsNaN(VisibleWidth))
                {
                    if (_pendingShow.parent != Row) _pendingShow = null;
                    return;
                }
                _pendingShow = null;
                SetOffset(_pendingCentred
                    ? NavStripRule.OffsetToCentre(box.x, box.width, VisibleWidth, Row.layout.width, Offset)
                    : NavStripRule.OffsetToShow(box.x, box.width, VisibleWidth, Row.layout.width, Offset));
                return;
            }
            SetOffset(Offset);
        }

        private void Snap()
        {
            if (!SnapsToItems) return;
            float inset = Row.resolvedStyle.paddingLeft;
            var starts = new System.Collections.Generic.List<float>();
            foreach (var item in Row.Children()) starts.Add(item.layout.x - inset);
            Row.AddToClassList(SettlingClass);
            SetOffset(NavStripRule.SnapOffset(starts, Offset, Row.layout.width, VisibleWidth));
        }

        private void SetOffset(float offset)
        {
            Offset = NavStripRule.Clamp(offset, Row.layout.width, VisibleWidth);
            Row.style.translate = new Translate(-Offset, 0f);
        }
    }
}
