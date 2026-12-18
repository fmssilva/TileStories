// The Switch: Unity's Toggle drawn as a track and a knob.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsSwitch : Toggle
    {
        public const string Block = "ts-switch";

        public TsSwitch() : this(false) { }

        public TsSwitch(bool on)
        {
            AddToClassList(Block);
            var knob = new VisualElement { name = "knob", pickingMode = PickingMode.Ignore };
            knob.AddToClassList(Block + "__knob");
            var track = this.Q(className: checkmarkUssClassName)?.parent ?? this;
            track.Insert(0, TsParts.Frame());
            var trackVolume = new TsVolume { name = "track-volume" };
            trackVolume.AddToClassList(Block + "__track-volume"); trackVolume.AddToClassList(TsRoughFrame.SeedSkip);
            track.Insert(1, trackVolume);
            var fill = new VisualElement { name = "fill", pickingMode = PickingMode.Ignore };
            fill.AddToClassList(Block + "__fill");
            track.Insert(2, fill);
            Round(track);
            Round(fill);
            knob.Add(TsParts.Frame());
            knob.Add(new TsVolume { name = "knob-volume" });
            track.Add(knob);
            SetValueWithoutNotify(on);
        }

        // A pill's ends are half its height: UI Toolkit shrinks a too-big corner on each axis apart, which draws an oval.
        private static void Round(VisualElement e) => e.RegisterCallback<GeometryChangedEvent>(_ =>
        {
            float r = e.layout.height / 2f;
            if (float.IsNaN(r) || r <= 0f) return;
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;
        });
    }
}
