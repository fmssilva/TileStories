// The Grabber: the short bar a sheet or a panel is pulled and tapped by.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsGrabber : VisualElement
    {
        public const string Block = "ts-grabber";

        private Clickable _clickable;
        private Action _tap;

        public TsGrabber() : this(null) { }

        public TsGrabber(Action tap)
        {
            name = "grabber";
            AddToClassList(Block);
            Bar.AddToClassList(Block + "__bar");
            Add(Bar);
            RegisterCallback<NavigationSubmitEvent>(_ => _tap?.Invoke());
            Tap = tap;
        }

        public VisualElement Bar { get; } = new() { name = "bar", pickingMode = PickingMode.Ignore };

        public Action Tap
        {
            get => _tap;
            set
            {
                if (_clickable != null) this.RemoveManipulator(_clickable);
                _tap = value;
                _clickable = value != null ? new Clickable(value) : null;
                if (_clickable != null) this.AddManipulator(_clickable);
                focusable = value != null;
            }
        }
    }
}
