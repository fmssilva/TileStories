// The Grabber: the short bar a sheet is pulled and tapped by.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsGrabber : VisualElement
    {
        public const string Block = "ts-grabber";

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

        public TsTap Answer { get; private set; }
        public VisualElement Bar { get; } = new() { name = "bar", pickingMode = PickingMode.Ignore };

        public Action Tap
        {
            get => _tap;
            set
            {
                _tap = value;
                focusable = value != null;
                if (value != null && Answer == null) Answer = TsTap.Hook(this, () => _tap?.Invoke(), look: TsTap.Looks.None);
                if (value != null || Answer == null) return;
                Answer.Unhook();
                Answer = null;
            }
        }
    }
}
