// The Switch: Unity's Toggle drawn as a track and a knob. Level 3 (KIT-U3): the track sunk (on: the coloured tone), the knob raised n3
// (--ts-el-switch-*); no «calha» of its own.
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
            _track = track;
            _knob = knob;
            this.RegisterValueChangedCallback(_ => Wear());
            ButtonStates.Hook(this, Wear);
        }

        public const string TrackPick = ButtonStateRule.PickPrefix + "switch-track", OnPick = ButtonStateRule.PickPrefix + "switch-on", KnobPick = ButtonStateRule.PickPrefix + "switch-knob";
        private readonly VisualElement _track, _knob;

        public override void SetValueWithoutNotify(bool newValue)
        {
            base.SetValueWithoutNotify(newValue);
            if (_track != null) Wear();
        }

        private void Wear()
        {
            if (!ButtonStates.Wear(this, _track, value ? OnPick : TrackPick)) return;
            ButtonStates.Wear(this, _knob, KnobPick);
        }

        private static void Round(VisualElement e) => e.RegisterCallback<GeometryChangedEvent>(_ =>
        {
            float r = e.layout.height / 2f;
            if (float.IsNaN(r) || r <= 0f) return;
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;
        });
    }
}
