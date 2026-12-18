using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Segmented control: two to five exclusive segments, the chosen one marked.
    // The Segmented control (the Lab's components/controls.js "segmented"): 2-5 segments in a 40 pt track, the chosen one bold on a
    // raised thumb (Selected: Raised thumb, Premium's), on the accent with a check (Accent fill, Playful's own), or the look's own pick (auto: the thumb, the fill under Playful); a group whose words do
    // not fit is drawn as a list of rows with the check (ts-seg--list, call 25 G22). Plain Buttons, not Unity's ToggleButtonGroup: its
    // own segment borders would outrank the kit's one-class rules. Controls.uss draws it; Playful's track is the input frame. Size compact
    // (MD-186, 264, 480): one 40 pt pill row, each segment its words' width, never the list, no hand stroke in Playful. A segment may
    // carry a count after its words (MD-265 "Wall 3"): lighter and smaller than the words (md-10 R13).
    [UxmlElement]
    public partial class TsSegmented : VisualElement
    {
        public const string Block = "ts-seg";
        public static readonly string[] Selections = { "thumb", "fill", "auto" };
        public static readonly string[] Sizes = { "regular", "compact" };

        private readonly List<Button> _items = new();
        private int _chosen;
        private string _selected = "thumb";
        private string _size = "regular";

        // Raised when the visitor picks a segment (its index)
        public event Action<int> Picked;

        public TsSegmented() : this(new[] { "One", "Two" }) { }

        public TsSegmented(IReadOnlyList<string> words, int chosen = 0, string selected = "thumb") : this(words, null, chosen, selected) { }

        public TsSegmented(IReadOnlyList<string> words, IReadOnlyList<int> counts, int chosen = 0, string selected = "thumb")
        {
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsParts.Pill(this);
            // - the track's relief (AT-132): TsVolume of --ts-track-*, nothing drawn while the theme has none
            var trackVolume = new TsVolume { name = "track-volume" };
            trackVolume.AddToClassList(Block + "__track-volume"); trackVolume.AddToClassList(TsRoughFrame.SeedSkip);
            Add(trackVolume);
            for (int i = 0; i < words.Count; i++) AddSegment(words[i], counts != null && i < counts.Count ? counts[i] : -1);
            Selected = selected;
            Size = "regular";
            Choose(chosen);
            RegisterCallback<GeometryChangedEvent>(_ => Fit());
        }

        public int Chosen => _chosen;
        public IReadOnlyList<Button> Items => _items;

        // How the chosen segment shows it: a raised thumb or the accent fill (a look's own pick)
        [UxmlAttribute]
        public string Selected
        {
            get => _selected;
            set
            {
                _selected = Array.IndexOf(Selections, value) >= 0 ? value : "thumb";
                TsParts.Option(this, Block, "selected", Selections, _selected);
            }
        }

        [UxmlAttribute]
        public string Size
        {
            get => _size;
            set
            {
                _size = Array.IndexOf(Sizes, value) >= 0 ? value : "regular";
                TsParts.Modifier(this, Block, Sizes, _size);
                if (_size == "compact") RemoveFromClassList(Block + "--list");
            }
        }

        // Whether the group is drawn as a list of rows (a word did not fit its segment)
        public bool IsList => ClassListContains(Block + "--list");

        // Mark segment `index` chosen (no event: the host's own set); a negative index = none chosen (NB-02: a neutral toggle)
        public void Choose(int index)
        {
            if (_items.Count == 0) return;
            _chosen = index < 0 ? -1 : Math.Min(_items.Count - 1, index);
            // - V12d (AT-255): the chosen segment's words bold, the others regular (none chosen: all bold, a neutral toggle's words)
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].EnableInClassList(Block + "__item--on", i == _chosen);
                if (_items[i].Q<Label>("words") is TsText words) words.Weight = i == _chosen || _chosen < 0 ? "bold" : "regular";
            }
        }

        public void SetCount(int index, int count)
        {
            if (index < 0 || index >= _items.Count) return;
            var label = _items[index].Q<Label>("count");
            label.text = count < 0 ? "" : count.ToString(System.Globalization.CultureInfo.InvariantCulture);
            label.EnableInClassList(Block + "__count--none", count < 0);
        }

        public int CountOf(int index) =>
            index >= 0 && index < _items.Count && int.TryParse(_items[index].Q<Label>("count").text, out int n) ? n : -1;

        private void AddSegment(string words, int count)
        {
            int index = _items.Count;
            var item = new TsPressable(Block + "__item", () => { Choose(index); Picked?.Invoke(index); }) { name = "segment-" + index };
            item.Add(TsParts.Frame());
            TsParts.Pill(item);
            item.Add(new TsVolume { name = "volume" });
            item.Add(new TsIcon("check") { name = "check" });
            var label = new TsText(words, "chip") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore, Weight = "bold" };
            label.AddToClassList(Block + "__words");
            item.Add(label);
            var number = new TsText("", "small") { UnityBox = true, name = "count", pickingMode = PickingMode.Ignore };
            number.AddToClassList(Block + "__count");
            item.Add(number);
            _items.Add(item);
            Add(item);
            SetCount(index, count);
        }

        // A segment's words wrap only at a space; one word wider than its segment turns the group into a list of rows (measured on the
        // panel only, 20 S1). V12d (AT-255, G-A D1/D2): every segment keeps at least its own width (its widest word, the check and the
        // count when shown, its padding), so a group sized by its content (in a row, or placed with no width) never collapses below its
        // words; only a group whose width is given by its host (a set width, or stretched in a column) turns into the list.
        private void Fit()
        {
            if (panel == null || IsList) return;
            bool free = style.width.keyword == StyleKeyword.Null && (resolvedStyle.position == Position.Absolute
                || (parent != null && parent.resolvedStyle.flexDirection == FlexDirection.Row));
            if (free) { KeepWords(); return; }
            if (_size == "compact") return;
            foreach (var item in _items)
            {
                var label = item.Q<Label>("words");
                if (label == null || label.contentRect.width <= 0f) continue;
                foreach (string word in label.text.Split(' '))
                {
                    float need = label.MeasureTextSize(word, 0, MeasureMode.Undefined, 0, MeasureMode.Undefined).x;
                    if (need <= label.contentRect.width + 1f) continue;
                    AddToClassList(Block + "--list");
                    return;
                }
            }
        }

        // Each segment's least width: its widest word, the check and the count when shown, its padding
        private void KeepWords()
        {
            foreach (var item in _items)
            {
                var label = item.Q<Label>("words");
                if (label == null) continue;
                float need = 0f;
                foreach (string word in label.text.Split(' '))
                    need = Mathf.Max(need, label.MeasureTextSize(word, 0, MeasureMode.Undefined, 0, MeasureMode.Undefined).x);
                need += item.resolvedStyle.paddingLeft + item.resolvedStyle.paddingRight;
                var check = item.Q("check");
                if (check != null && check.resolvedStyle.display == DisplayStyle.Flex)
                    need += check.resolvedStyle.width + check.resolvedStyle.marginLeft + check.resolvedStyle.marginRight;
                var count = item.Q<Label>("count");
                if (count != null && count.text != "" && count.resolvedStyle.display == DisplayStyle.Flex)
                    need += count.MeasureTextSize(count.text, 0, MeasureMode.Undefined, 0, MeasureMode.Undefined).x + count.resolvedStyle.marginLeft;
                need = Mathf.Ceil(need);
                if (item.style.minWidth.keyword != StyleKeyword.Undefined || Mathf.Abs(item.style.minWidth.value.value - need) > 0.5f) item.style.minWidth = need;
            }
        }
    }
}
