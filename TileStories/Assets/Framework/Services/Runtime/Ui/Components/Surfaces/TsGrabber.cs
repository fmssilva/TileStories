// The Grabber: the short bar a sheet or a panel is pulled and tapped by.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Grabber: the bar a sheet or panel is pulled and tapped by.
    // The App tab's one grabber (U-CL K3b): a touch-target-wide, handle-high zone centred at its panel's top with the short bar in its
    // middle (--ts-grabber-width x --ts-grabber-height, on --ts-line). Tap: what a tap (or a key's submit) does; null leaves the zone to
    // a drag of its own (the dock). Its owner places it; the look is Surfaces.uss's.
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
