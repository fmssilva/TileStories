// The Slider: Unity's Slider on the theme's tokens, with marks.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsSlider : VisualElement
    {
        public const string Block = "ts-slider";

        private readonly TsText _label = new("", "label") { UnityBox = true, name = "label", pickingMode = PickingMode.Ignore };
        private readonly TsText _value = new("", "label") { UnityBox = true, name = "value", pickingMode = PickingMode.Ignore };
        private readonly Slider _slider = new(0f, 1f) { name = "track" };
        private VisualElement _pin, _ends;
        private Func<float, string> _valueText;
        private bool _dragging;
        private int _step;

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
            var knob = new VisualElement { name = "knob", pickingMode = PickingMode.Ignore };
            knob.AddToClassList(Block + "__knob");
            knob.Add(TsParts.Frame());
            knob.Add(new TsVolume { name = "knob-volume" });
            _slider.Q(className: Slider.draggerUssClassName)?.Add(knob);
            var tracker = _slider.Q(className: Slider.trackerUssClassName);
            tracker?.Insert(0, TsParts.Frame());
            var trackVolume = new TsVolume { name = "track-volume" };
            trackVolume.AddToClassList(Block + "__track-volume"); trackVolume.AddToClassList(TsRoughFrame.SeedSkip);
            tracker?.Insert(1, trackVolume);
            _slider.RegisterCallback<PointerDownEvent>(_ => (_dragging, _step) = (true, UiCueRule.SliderStep(_slider.value)), TrickleDown.TrickleDown);
            _slider.RegisterCallback<PointerUpEvent>(_ => _dragging = false, TrickleDown.TrickleDown);
            _slider.RegisterCallback<PointerCaptureOutEvent>(_ => _dragging = false);
            _slider.RegisterValueChangedCallback(e => { ShowValue(); Tick(e.newValue); });
            Add(_slider);
            _valueText = valueText;
            Words = words;
            Value = value;
            ButtonStates.Hook(this, Wear);
            _slider.RegisterCallback<GeometryChangedEvent>(_ => { if (_slider.Q(className: BaseSlider<float>.fillUssClassName) is { } f && !TsSurface.Worn(f)) Wear(); });
        }

        public const string TrackPick = ButtonStateRule.PickPrefix + "slider-track", FillPick = ButtonStateRule.PickPrefix + "slider-fill", KnobPick = ButtonStateRule.PickPrefix + "slider-knob";

        private void Wear()
        {
            var tracker = _slider.Q(className: Slider.trackerUssClassName);
            if (tracker != null && !ButtonStates.Wear(this, tracker, TrackPick)) return;
            if (_slider.Q(className: BaseSlider<float>.fillUssClassName) is { } fill) ButtonStates.Wear(this, fill, FillPick);
            if (_slider.Q("knob") is { } knob) ButtonStates.Wear(this, knob, KnobPick);
        }

        public Slider Track => _slider;

        private void Tick(float value)
        {
            int step = UiCueRule.SliderStep(value);
            if (!_dragging || step == _step) return;
            _step = step;
            UiEffects.Feedback(this, UiCueRule.Select);
        }

        [UxmlAttribute] public string Words { get => _label.text; set => _label.text = value ?? ""; }
        [UxmlAttribute] public float Value { get => _slider.value; set { _slider.SetValueWithoutNotify(Math.Max(0f, Math.Min(1f, value))); ShowValue(); } }

        [UxmlAttribute] public bool ValueHidden { get => ClassListContains(Block + "--value-hidden"); set => EnableInClassList(Block + "--value-hidden", value); }

        public void Marks(string from, string to, float pin, string pinWords)
        {
            AddToClassList(Block + "--marks");
            var dragArea = _slider.Q(className: Slider.dragContainerUssClassName) ?? _slider;
            _pin?.RemoveFromHierarchy();
            _pin = new VisualElement { name = "pin", pickingMode = PickingMode.Ignore };
            _pin.AddToClassList(Block + "__pin");
            TsSurface.Wear(_pin, ElementPick.Parse("flat chosen"), "s", TsSurface.OkHue);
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
