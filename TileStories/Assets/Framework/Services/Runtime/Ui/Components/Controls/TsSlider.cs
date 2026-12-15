using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Slider: Unity's Slider on the theme's tokens, its words and value above, marks below.
    // The Slider (the Lab's components/controls.js "slider"): a head (what it sets, its value in the accent: Its value Shown / Hidden),
    // Unity's own Slider (0-1, its fill on) drawn as the track, the accent fill and a 28 pt knob in a 48 pt target, and the marks (F8):
    // the answer's pin on the track and the ends' words under it. The time control's eras, bands, ticks and landed cards are WallTime's.
    [UxmlElement]
    public partial class TsSlider : VisualElement
    {
        public const string Block = "ts-slider";

        private readonly TsText _label = new("", "label") { UnityBox = true, name = "label", pickingMode = PickingMode.Ignore };
        private readonly TsText _value = new("", "label") { UnityBox = true, name = "value", pickingMode = PickingMode.Ignore };
        private readonly Slider _slider = new(0f, 1f) { name = "track" };
        private VisualElement _pin, _ends;
        private Func<float, string> _valueText;

        public TsSlider() : this("", 0.5f) { }

        public TsSlider(string words, float value, Func<float, string> valueText = null)
        {
            AddToClassList(Block);
            var head = new VisualElement { name = "head", pickingMode = PickingMode.Ignore };
            head.AddToClassList(Block + "__head");
            _label.AddToClassList(Block + "__label");
            _value.AddToClassList(Block + "__value");
            head.Add(_label);
            head.Add(_value);
            Add(head);
            _slider.AddToClassList(Block + "__track");
            _slider.fill = true;
            // - the knob: a 28 pt disc centred in Unity's dragger, which spans the 48 pt target's height (Unity moves the dragger)
            var knob = new VisualElement { name = "knob", pickingMode = PickingMode.Ignore };
            knob.AddToClassList(Block + "__knob");
            knob.Add(TsParts.Frame());
            knob.Add(new TsVolume { name = "knob-volume" });
            _slider.Q(className: Slider.draggerUssClassName)?.Add(knob);
            var tracker = _slider.Q(className: Slider.trackerUssClassName);
            tracker?.Insert(0, TsParts.Frame());
            // - the track's and the knob's relief (AT-132): TsVolume of --ts-track-* / --ts-knob-*, nothing drawn while the theme has none
            var trackVolume = new TsVolume { name = "track-volume" };
            trackVolume.AddToClassList(Block + "__track-volume"); trackVolume.AddToClassList(TsRoughFrame.SeedSkip);
            tracker?.Insert(1, trackVolume);
            _slider.RegisterValueChangedCallback(e => ShowValue());
            Add(_slider);
            _valueText = valueText;
            Words = words;
            Value = value;
        }

        public Slider Track => _slider;

        [UxmlAttribute] public string Words { get => _label.text; set => _label.text = value ?? ""; }
        [UxmlAttribute] public float Value { get => _slider.value; set { _slider.SetValueWithoutNotify(Math.Max(0f, Math.Min(1f, value))); ShowValue(); } }

        // Whether the value shows in words above the track's end
        [UxmlAttribute] public bool ValueHidden { get => ClassListContains(Block + "--value-hidden"); set => EnableInClassList(Block + "--value-hidden", value); }

        // The marks (F8): the answer's pin at `pin` (0-1) with its words, and the ends' words under the track
        public void Marks(string from, string to, float pin, string pinWords)
        {
            AddToClassList(Block + "--marks");
            var dragArea = _slider.Q(className: Slider.dragContainerUssClassName) ?? _slider;
            _pin?.RemoveFromHierarchy();
            _pin = new VisualElement { name = "pin", pickingMode = PickingMode.Ignore };
            _pin.AddToClassList(Block + "__pin");
            _pin.style.left = Length.Percent(Math.Max(0f, Math.Min(1f, pin)) * 100f);
            var words = new TsText(pinWords, "small") { UnityBox = true, pickingMode = PickingMode.Ignore, Weight = "bold" };
            words.AddToClassList(Block + "__pin-words");
            _pin.Add(words);
            dragArea.Add(_pin);
            _ends?.RemoveFromHierarchy();
            _ends = new VisualElement { name = "ends", pickingMode = PickingMode.Ignore };
            _ends.AddToClassList(Block + "__ends");
            foreach (string w in new[] { from, to })
            {
                var end = new TsText(w, "caption") { UnityBox = true, pickingMode = PickingMode.Ignore };
                end.AddToClassList(Block + "__end");
                _ends.Add(end);
            }
            Add(_ends);
        }

        private void ShowValue() => _value.text = _valueText != null ? _valueText(_slider.value) : Math.Round(_slider.value * 100f) + "%";
    }
}
