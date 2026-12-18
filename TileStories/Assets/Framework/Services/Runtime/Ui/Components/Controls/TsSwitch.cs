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
            knob.Add(TsParts.Frame());
            knob.Add(new TsVolume { name = "knob-volume" });
            track.Add(knob);
            SetValueWithoutNotify(on);
        }
    }
}
