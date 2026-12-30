// The generic compact row (_3.2 section 6.2): one line per Expandable block.
// The kit's list row (TsListRow: the family icon in its ink, the block's words, its format and minutes as the row's line, a row
// chevron at its end); open, the kit's full-view icon button joins it beside the row (none for a kind with its own full view).
// It draws only what CompactRowRule says; its look is the kit's (U-KIT-LAYERS-2: no own pressable, face or glyph).
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class CompactRowView
    {
        public const string ExpandedClass = "card-compact--expanded";

        public VisualElement Root { get; }
        public TsListRow Toggle { get; }
        public Label Words => Toggle.WordsPart;
        public Label Meta => Toggle.Q<Label>(className: TsListRow.Block + "__line");
        public TsIcon Icon => Toggle.Q<TsIcon>(className: TsListRow.Block + "__icon");
        public TsChevron Chevron { get; }
        public TsIconButton FullView { get; }

        public bool IsExpanded { get; private set; }

        public event System.Action Toggled;
        public event System.Action FullViewRequested;

        private string _open = "";
        private string _close = "";
        private bool _offersFullView = true;

        public CompactRowView()
        {
            Root = new VisualElement { name = "card-compact" };
            Root.AddToClassList("card-compact");
            Chevron = new TsChevron(TsChevron.Down, TsChevron.Secondary) { Passive = true };
            Toggle = new TsListRow { name = "card-compact-toggle", Trailing = Chevron };
            Toggle.AddToClassList("card-compact__toggle");
            Toggle.AddToClassList("card-tap");
            Toggle.Tapped += () => Toggled?.Invoke();
            FullView = new TsIconButton(TsIcons.FullScreen, clicked: () => FullViewRequested?.Invoke()) { name = "card-compact-full-view" };
            FullView.AddToClassList("card-compact__full-view");
            FullView.AddToClassList("card-tap");
            Root.Add(Toggle);
            Root.Add(FullView);
        }

        public void Show(CompactRowRule.Row row, CardStrings strings, bool offersFullView = true)
        {
            _offersFullView = offersFullView;
            Toggle.Words = row.Words;
            Toggle.WordsPart.Ellipsis = row.FromFirstWords;
            Toggle.Line = row.Meta;
            Toggle.Icon = CardIconKeys.KitKeyOf(row.IconKey);
            if (Icon != null) Icon.Ink = row.ColorToken;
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
