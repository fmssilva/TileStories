using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Sheet: a surface at Peek, Half or Full, with its grabber.
    // The Sheet and grabber (the Lab's components/surfaces.js "sheet"): the card's ground with the top corners, docked at its host's
    // foot, sized by its stop -- Peek (its title row), Half, Full (a touch target short of the top, the scrim behind it) -- the grabber
    // (36 x 5 pt in a 48 pt target: a tap moves it one stop; Grabber On / Off), its head (title, line, close) and its body. Host-free:
    // a host that places the sheet itself (the card, by SheetStopRule's stops) uses its classes. Playful: the sheet's frame line (sheet per mode).
    [UxmlElement]
    public partial class TsSheet : VisualElement
    {
        public const string Block = "ts-sheet";
        public static readonly string[] Stops = { "peek", "half", "full" };

        private readonly VisualElement _dim = new() { name = "dim" };
        private readonly VisualElement _surface = new() { name = "surface" };
        private readonly Button _grab;
        private readonly Label _title = new() { name = "title", pickingMode = PickingMode.Ignore };
        private readonly Label _line = new() { name = "line", pickingMode = PickingMode.Ignore };
        private readonly VisualElement _body = new() { name = "body" };
        private string _stop = "half";

        // Raised when the stop changes (the grabber's tap, the close)
        public event Action<string> StopChanged;

        public TsSheet() : this("", "") { }

        public TsSheet(string title, string line, string stop = "half")
        {
            AddToClassList(Block + "__layer");
            pickingMode = PickingMode.Ignore;
            _dim.AddToClassList(Block + "__dim");
            hierarchy.Add(_dim);
            _surface.AddToClassList(Block);
            TsParts.AddFrameAndRing(_surface);
            TsParts.Volume(_surface);
            _grab = new Button(Next) { name = "grabber" };
            _grab.RemoveFromClassList(Button.ussClassName);
            _grab.AddToClassList(Block + "__grab");
            var bar = new VisualElement { pickingMode = PickingMode.Ignore };
            bar.AddToClassList(Block + "__grab-bar");
            _grab.Add(bar);
            _surface.Add(_grab);
            var head = new VisualElement { name = "head" };
            head.AddToClassList(Block + "__head");
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            _title.AddToClassList(Block + "__title");
            _line.AddToClassList(Block + "__line");
            words.Add(_title);
            words.Add(_line);
            head.Add(words);
            head.Add(new TsIconButton("close", "glass", "s", () => SetStop("peek")) { name = "close" });
            _surface.Add(head);
            _body.AddToClassList(Block + "__body");
            _surface.Add(_body);
            hierarchy.Add(_surface);
            Title = title;
            Line = line;
            SetStop(stop);
        }

        public override VisualElement contentContainer => _body ?? this;
        public VisualElement Surface => _surface;
        public string Stop => _stop;

        [UxmlAttribute] public string Title { get => _title.text; set => _title.text = value ?? ""; }
        [UxmlAttribute] public string Line { get => _line.text; set => _line.text = value ?? ""; }

        // The grabber on its top (Grabber: On) or none (the sheet moves by its own controls)
        // ST-88: opens over another sheet or the card: the App tab's stacked glass (--ts-glass-stack), near solid
        [UxmlAttribute] public bool Stacked { get => _surface.ClassListContains(Block + "--stacked"); set => _surface.EnableInClassList(Block + "--stacked", value); }
        [UxmlAttribute] public bool GrabberOff { get => _surface.ClassListContains(Block + "--grabber-off"); set => _surface.EnableInClassList(Block + "--grabber-off", value); }

        // Move to `stop` (peek, half, full)
        public void SetStop(string stop)
        {
            string to = Array.IndexOf(Stops, stop) >= 0 ? stop : "half";
            bool changed = to != _stop;
            _stop = to;
            TsParts.Modifier(_surface, Block, Stops, _stop);
            _dim.EnableInClassList(Block + "__dim--on", _stop == "full");
            if (changed) StopChanged?.Invoke(_stop);
        }

        // The grabber's tap: one stop on, Full back to Peek
        private void Next() => SetStop(Stops[(Array.IndexOf(Stops, _stop) + 1) % Stops.Length]);
    }
}
