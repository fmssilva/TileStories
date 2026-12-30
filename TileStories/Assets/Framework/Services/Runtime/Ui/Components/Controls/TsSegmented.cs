// The Segmented control: two to five exclusive segments, the chosen one marked.
// In a row it gives up side room down to its words; compact, it draws no Playful brush (Q4, 21 Dec).
// Its chosen key is drawn per look by default (auto: the App tab demo's and every client's choice, U-KIT-ONE-LOOK 29 Dec).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsSegmented : VisualElement
    {
        public const string Block = "ts-seg", ButtonPad = "--ts-button-pad";
        public static readonly string[] Selections = { "thumb", "fill", "auto" };
        public static readonly string[] Sizes = { "regular", "compact" };

        private readonly List<Button> _items = new();
        private int _chosen;
        private string _selected = "auto";
        private string _size = "regular";

        public event Action<int> Picked;

        public TsSegmented() : this(new[] { "One", "Two" }) { }

        public TsSegmented(IReadOnlyList<string> words, int chosen = 0, string selected = "auto") : this(words, null, chosen, selected) { }

        public TsSegmented(IReadOnlyList<string> words, IReadOnlyList<int> counts, int chosen = 0, string selected = "auto")
        {
            AddToClassList(Block);
            TsParts.AddFrameAndRing(this);
            TsParts.Pill(this);
            var trackVolume = new TsVolume { name = "track-volume" };
            trackVolume.AddToClassList(Block + "__track-volume"); trackVolume.AddToClassList(TsRoughFrame.SeedSkip);
            Add(trackVolume);
            for (int i = 0; i < words.Count; i++) AddSegment(words[i], counts != null && i < counts.Count ? counts[i] : -1);
            Selected = selected;
            Size = "regular";
            Choose(chosen);
            ButtonStates.Hook(this, Wear);
            RegisterCallback<GeometryChangedEvent>(_ => Fit());
        }

        public int Chosen => _chosen;
        public IReadOnlyList<Button> Items => _items;

        [UxmlAttribute]
        public string Selected
        {
            get => _selected;
            set
            {
                _selected = Array.IndexOf(Selections, value) >= 0 ? value : "auto";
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
                Wear();
            }
        }

        public bool IsList => ClassListContains(Block + "--list");

        public void Choose(int index)
        {
            if (_items.Count == 0) return;
            _chosen = index < 0 ? -1 : Math.Min(_items.Count - 1, index);
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].EnableInClassList(Block + "__item--on", i == _chosen);
                if (_items[i].Q<Label>("words") is TsText words) words.Weight = i == _chosen || _chosen < 0 ? "bold" : "regular";
            }
            Wear();
        }

        public const string WellPick = ButtonStateRule.PickPrefix + "segmented-well", KeyPick = ButtonStateRule.PickPrefix + "segmented-key";

        private void Wear()
        {
            if (IsList)
            {
                TsSurface.Bare(this);
                foreach (var item in _items) TsSurface.Bare(item);
                return;
            }
            var brush = _size == "compact" ? LineMark.Brushless : LineMark.None;
            if (!ButtonStates.Wear(this, this, WellPick, more: brush)) return;
            for (int i = 0; i < _items.Count; i++)
                if (i == _chosen) { ButtonStates.Wear(_items[i], _items[i], KeyPick, more: brush); TsSurface.Solid(_items[i], true); }
                else TsSurface.Bare(_items[i]);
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
            item.Presses(item, UiCueRule.Select);
            item.Add(TsParts.Frame());
            TsParts.Pill(item);
            item.Add(new TsVolume { name = "volume" });
            item.Add(new TsIcon(TsIcons.Check) { name = "check", Bold = true });
            var label = new TsText(words, "chip-label") { UnityBox = true, name = "words", pickingMode = PickingMode.Ignore };
            label.AddToClassList(Block + "__words");
            item.Add(label);
            var number = new TsText("", "small") { UnityBox = true, name = "count", pickingMode = PickingMode.Ignore };
            number.AddToClassList(Block + "__count");
            item.Add(number);
            _items.Add(item);
            Add(item);
            SetCount(index, count);
        }

        private void Fit()
        {
            if (panel == null || IsList) return;
            if (Hugged()) { KeepWords(); return; }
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
                    Wear();
                    return;
                }
            }
        }

        // Its width comes from its words: placed on its own, in a row, or in a slot a row sizes by its content (a top bar's trail, the
        // entry pages' EN/PT); never squeezed into a one-letter list there (U-KIT-LAYERS W4c walk: «EP/NT»).
        private bool Hugged()
        {
            if (style.width.keyword != StyleKeyword.Null) return false;
            if (resolvedStyle.position == Position.Absolute) return true;
            if (parent == null) return false;
            if (parent.resolvedStyle.flexDirection == FlexDirection.Row) return true;
            var row = parent.parent;
            return row != null && row.resolvedStyle.flexDirection == FlexDirection.Row && parent.style.width.keyword == StyleKeyword.Null
                && parent.resolvedStyle.flexGrow <= 0f && parent.resolvedStyle.position != Position.Absolute;
        }

        private void KeepWords()
        {
            float pad = ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(ButtonPad, out float px) ? px : 0f;
            float widest = 0f, tightest = 0f;
            var extras = new float[_items.Count];
            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                var label = item.Q<Label>("words");
                if (label == null) continue;
                float need = 0f;
                foreach (string word in label.text.Split(' '))
                    need = Mathf.Max(need, label.MeasureTextSize(word, 0, MeasureMode.Undefined, 0, MeasureMode.Undefined).x);
                float own = item.resolvedStyle.paddingLeft + item.resolvedStyle.paddingRight;
                widest = Mathf.Max(widest, need + Mathf.Max(2f * pad, own));
                tightest = Mathf.Max(tightest, need + own);
                var check = item.Q("check");
                if (check != null && check.resolvedStyle.display == DisplayStyle.Flex)
                    extras[i] += check.resolvedStyle.width + check.resolvedStyle.marginLeft + check.resolvedStyle.marginRight;
                var count = item.Q<Label>("count");
                if (count != null && count.text != "" && count.resolvedStyle.display == DisplayStyle.Flex)
                    extras[i] += count.MeasureTextSize(count.text, 0, MeasureMode.Undefined, 0, MeasureMode.Undefined).x + count.resolvedStyle.marginLeft;
            }
            float all = resolvedStyle.paddingLeft + resolvedStyle.paddingRight + resolvedStyle.borderLeftWidth + resolvedStyle.borderRightWidth;
            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                float basis = Mathf.Ceil(widest + extras[i]), least = Mathf.Ceil(tightest + extras[i]);
                if (Mathf.Abs(item.style.flexBasis.value.value - basis) > 0.5f) item.style.flexBasis = basis;
                if (item.style.minWidth.keyword != StyleKeyword.Undefined || Mathf.Abs(item.style.minWidth.value.value - least) > 0.5f) item.style.minWidth = least;
                all += least + item.resolvedStyle.marginLeft + item.resolvedStyle.marginRight;
            }
            all = Mathf.Ceil(all);
            if (style.minWidth.keyword != StyleKeyword.Undefined || Mathf.Abs(style.minWidth.value.value - all) > 0.5f) style.minWidth = all;
            if (style.flexShrink.keyword != StyleKeyword.Undefined || style.flexShrink.value != 1f) style.flexShrink = 1f;
        }
    }
}
