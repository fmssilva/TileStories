// The generic compact row (_3.2 section 6.2): one line per Expandable block.
// The family icon, the block's words and its format and minutes, a chevron; open, a full-view button joins it (none for a kind with
// its own full view); it draws only what CompactRowRule says; its buttons are the kit's.
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CompactRowView
    {
        public const string ExpandedClass = "card-compact--expanded";

        public VisualElement Root { get; }
        public Button Toggle { get; }
        public VisualElement Icon { get; }
        public Label Words { get; }
        public Label Meta { get; }
        public TsChevron Chevron { get; }
        public Button FullView { get; }

        public bool IsExpanded { get; private set; }

        public event System.Action Toggled;
        public event System.Action FullViewRequested;

        private readonly NavTint _tint;
        private string _open = "";
        private string _close = "";
        private bool _offersFullView = true;

        public CompactRowView()
        {
            Root = new VisualElement { name = "card-compact" };
            Root.AddToClassList("card-compact");
            Toggle = new TsPressable("card-compact__toggle", () => Toggled?.Invoke()) { name = "card-compact-toggle" };
            Toggle.AddToClassList("card-tap");
            Icon = CardIconKeys.Slot();
            Icon.AddToClassList("card-compact__icon");
            Icon.pickingMode = PickingMode.Ignore;
            var texts = new VisualElement { pickingMode = PickingMode.Ignore };
            texts.AddToClassList("card-compact__texts");
            Words = new TsText { name = "card-compact-words", pickingMode = PickingMode.Ignore };
            Words.AddToClassList("card-compact__words");
            Meta = new TsText { name = "card-compact-meta", pickingMode = PickingMode.Ignore };
            Meta.AddToClassList("card-compact__meta");
            texts.Add(Words);
            texts.Add(Meta);
            Chevron = new TsChevron(TsChevron.Down, TsChevron.Secondary) { Passive = true };
            Chevron.AddToClassList("card-compact__chevron");
            Toggle.Add(Icon);
            Toggle.Add(texts);
            Toggle.Add(Chevron);
            FullView = new TsPressable("card-compact__full-view", () => FullViewRequested?.Invoke()) { name = "card-compact-full-view" };
            FullView.AddToClassList("card-tap");
            var glyph = CardIconKeys.Glyph(TsIcons.FullScreen);
            glyph.AddToClassList("card-compact__full-view-glyph");
            glyph.pickingMode = PickingMode.Ignore;
            FullView.Add(glyph);
            Root.Add(Toggle);
            Root.Add(FullView);
            _tint = new NavTint(Root);
        }

        public void Show(CompactRowRule.Row row, CardStrings strings, bool offersFullView = true)
        {
            _offersFullView = offersFullView;
            Words.text = row.Words;
            Words.EnableInClassList("card-compact__words--teaser", row.FromFirstWords);
            Meta.text = row.Meta;
            Meta.style.display = row.Meta.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            CardIconKeys.Set(Icon, row.IconKey);
            Icon.style.display = row.IconKey != null ? DisplayStyle.Flex : DisplayStyle.None;
            _tint.Clear();
            _tint.Icon(Icon, row.ColorToken);
            _open = strings?.Get(CardStrings.Keys.CompactOpen) ?? "";
            _close = strings?.Get(CardStrings.Keys.CompactClose) ?? "";
            FullView.tooltip = strings?.Get(CardStrings.Keys.FullViewOpen) ?? "";
            SetExpanded(IsExpanded);
        }

        public void SetExpanded(bool expanded)
        {
            IsExpanded = expanded;
            Root.EnableInClassList(ExpandedClass, expanded);
            Chevron.Direction = expanded ? TsChevron.Up : TsChevron.Down;
            FullView.style.display = expanded && _offersFullView ? DisplayStyle.Flex : DisplayStyle.None;
            string action = expanded ? _close : _open;
            Toggle.tooltip = action.Length > 0 ? action + " - " + Words.text : Words.text;
        }
    }
}
