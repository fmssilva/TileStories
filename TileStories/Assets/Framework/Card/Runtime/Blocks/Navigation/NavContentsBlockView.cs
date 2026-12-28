// The nav_contents block (_3.2 5.6): the card's contents, a row per block.
// Rows are TsListRows (a stop mark that fills with a tick once read, the heading going regular, the minutes at the end) under
// each section's title (or its CompactRowView, Sections First); a tap jumps there (NavController); read state is CardLocalState's.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    public sealed class NavContentsBlockView : IBlockView
    {
        public const string ElementKey = BuiltInBlocks.NavContentsKind;
        public const string ReadClass = "nav-contents__row--read";

        public sealed class Row
        {
            public readonly TsListRow Button;
            public readonly TsStatusDot Marker;
            public readonly TsIcon Tick;
            public readonly Label Heading;
            public readonly TsText Minutes;
            public string BlockKey { get; internal set; }
            public string SectionKey { get; internal set; }
            public bool IsRead => Button.ClassListContains(ReadClass);

            internal Row(TsListRow button, TsStatusDot marker, TsIcon tick, Label heading, TsText minutes)
            {
                Button = button;
                Marker = marker;
                Tick = tick;
                Heading = heading;
                Minutes = minutes;
            }
        }

        public sealed class SectionTitle
        {
            public readonly VisualElement Root;
            public readonly VisualElement Icon;
            public readonly Label Words;
            public readonly CompactRowView Header;
            public string SectionKey { get; internal set; }

            internal SectionTitle(VisualElement root, VisualElement icon, Label words, CompactRowView header)
            {
                Root = root;
                Icon = icon;
                Words = words;
                Header = header;
            }
        }

        public VisualElement Root { get; }
        public IReadOnlyList<Row> Rows => _rows.Shown;
        public IReadOnlyList<SectionTitle> Sections => _sections.Shown;
        public bool SectionsFirst { get; private set; }
        public bool IsSectionOpen(string sectionKey) => !SectionsFirst || _openSections.Contains(sectionKey);

        private readonly ElementPool<Row> _rows;
        private readonly ElementPool<SectionTitle> _sections;
        private readonly NavTint _tint;
        private readonly HashSet<string> _viewedHere = new();
        private ClipLengthReader _clips;
        private readonly List<string> _openSections = new();
        private string _blockKey;
        private NavController _nav;
        private CardNavModel _drawn;
        private BlockBindContext _context;

        public NavContentsBlockView()
        {
            Root = new VisualElement { name = "card-nav-contents" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("nav-contents");
            _rows = new ElementPool<Row>(NewRow, row => row.Button.RemoveFromHierarchy());
            _sections = new ElementPool<SectionTitle>(NewSection, section => section.Root.RemoveFromHierarchy());
            _tint = new NavTint(Root);
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _context = context;
            _clips = new ClipLengthReader(context.Media, context.At);
            _nav = context.Nav;
            _blockKey = instance?.key;
            Root.style.display = DisplayStyle.None;
            if (_nav == null) return;
            _nav.Bound += Draw;
            _nav.TargetViewed += OnViewed;
            if (_nav.HasCurrentModel) Draw();
        }

        public void Unbind()
        {
            if (_nav != null)
            {
                _nav.Bound -= Draw;
                _nav.TargetViewed -= OnViewed;
            }
            _nav = null;
            _context = null;
            _drawn = null;
            _blockKey = null;
            _openSections.Clear();
            _viewedHere.Clear();
            _clips = null;
            _rows.ReleaseAll();
            _sections.ReleaseAll();
            _tint.Clear();
        }

        private void Draw()
        {
            _rows.ReleaseAll();
            _sections.ReleaseAll();
            _tint.Clear();
            var model = _nav?.Model;
            _drawn = model;
            bool shown = model != null && model.TargetCount > 0;
            Root.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown) return;
            SectionsFirst = _nav.TryGetEntry(_blockKey, out var self) && NavContentsRule.SectionsFirst(self, _context?.Settings);
            foreach (var section in model.Sections)
            {
                var title = _sections.Take();
                Root.Add(title.Root);
                title.SectionKey = section.Key;
                title.Words.text = Words(section.LabelKey, section.Key);
                CardIconKeys.Set(title.Icon, section.IconKey);
                title.Icon.style.display = section.IconKey != null && !SectionsFirst ? DisplayStyle.Flex : DisplayStyle.None;
                title.Words.style.display = SectionsFirst ? DisplayStyle.None : DisplayStyle.Flex;
                title.Header.Root.style.display = SectionsFirst ? DisplayStyle.Flex : DisplayStyle.None;
                _tint.Icon(title.Icon, section.ColorToken);
                foreach (string target in section.Targets)
                {
                    var row = _rows.Take();
                    Root.Add(row.Button);
                    row.BlockKey = target;
                    row.SectionKey = section.Key;
                    string heading = _nav.HeadingOf(target);
                    row.Button.Words = heading.Length > 0 ? heading : Words(model.KindOf(target)?.LabelKey, "");
                    int minutes = MinutesOf(target);
                    row.Minutes.Words = minutes > 0
                        ? string.Format(CultureInfo.InvariantCulture, Words(CardStrings.Keys.NavContentsMinutes, "{0}"), minutes) : "";
                    row.Minutes.style.display = minutes > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    SetRead(row, WasViewed(target));
                }
            }
            ShowSections();
        }

        private void ShowSections()
        {
            var model = _drawn;
            if (model == null) return;
            foreach (var title in _sections.Shown)
            {
                if (!SectionsFirst) continue;
                CardNavModel.Section section = null;
                foreach (var s in model.Sections)
                    if (s.Key == title.SectionKey) section = s;
                if (section == null) continue;
                int read = NavContentsRule.ReadCount(section.Targets, WasViewed);
                string meta = string.Format(CultureInfo.InvariantCulture, Words(CardStrings.Keys.NavContentsSectionRead, "{0}/{1}"), read, section.Targets.Count);
                title.Header.Show(new CompactRowRule.Row(title.Words.text, false, section.IconKey, section.ColorToken, "", 0, meta),
                    _context?.Strings, offersFullView: false);
                title.Header.SetExpanded(IsSectionOpen(section.Key));
            }
            foreach (var row in _rows.Shown)
                row.Button.style.display = IsSectionOpen(row.SectionKey) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void ToggleSection(string sectionKey)
        {
            if (!SectionsFirst || sectionKey == null) return;
            if (_openSections.Remove(sectionKey))
            {
                ShowSections();
                return;
            }
            foreach (string closed in AccordionRule.ClosedByOpening(_openSections, sectionKey, oneAtATime: false)) _openSections.Remove(closed);
            _openSections.Add(sectionKey);
            ShowSections();
        }

        private void OnViewed(string blockKey)
        {
            if (_drawn == null || !ReferenceEquals(_nav?.Model, _drawn)) return;
            var row = RowOf(blockKey);
            if (row == null) return;
            _viewedHere.Add(blockKey);
            _context?.State?.MarkViewed(_context.Poi?.id, blockKey);
            SetRead(row, true);
            if (SectionsFirst) ShowSections();
        }

        private bool WasViewed(string blockKey) =>
            _viewedHere.Contains(blockKey) || (_context?.State?.Viewed(_context.Poi?.id, blockKey) ?? false);

        private void SetRead(Row row, bool read)
        {
            row.Button.EnableInClassList(ReadClass, read);
            row.Marker.On = read;
            row.Button.WordsPart.Weight = read ? "regular" : "bold";
            row.Tick.style.visibility = read ? Visibility.Visible : Visibility.Hidden;
            string readWords = read ? Words(CardStrings.Keys.NavContentsRead, "") : "";
            row.Button.tooltip = readWords.Length > 0 ? row.Heading.text + " - " + readWords : row.Heading.text;
        }

        private Row RowOf(string blockKey)
        {
            foreach (var row in _rows.Shown)
                if (row.BlockKey == blockKey) return row;
            return null;
        }

        private int MinutesOf(string blockKey)
        {
            if (_clips == null || !_nav.TryGetEntry(blockKey, out var entry)) return 0;
            return _clips.MinutesOf(entry.Definition, entry.Instance);
        }

        private string Words(string key, string fallback)
        {
            string words = key != null && _context?.Strings != null ? _context.Strings.Get(key) : "";
            return string.IsNullOrEmpty(words) ? fallback : words;
        }

        private Row NewRow(int index)
        {
            var row = (Row)null;
            var button = new TsListRow("") { name = "nav-contents-row-" + index };
            button.Tapped += () => Tap(row.BlockKey);
            var marker = new TsStatusDot("stop");
            var tick = new TsIcon(TsIcons.Check) { pickingMode = PickingMode.Ignore };
            marker.Add(tick);
            button.Mark = marker;
            var minutes = new TsText("", "caption") { Quiet = true, pickingMode = PickingMode.Ignore };
            button.Trailing = minutes;
            row = new Row(button, marker, tick, button.WordsPart, minutes);
            return row;
        }

        private SectionTitle NewSection(int index)
        {
            var root = new VisualElement { name = "nav-contents-section-" + index, pickingMode = PickingMode.Ignore };
            root.AddToClassList("nav-contents__section");
            var icon = CardIconKeys.Slot();
            icon.AddToClassList("nav-contents__section-icon");
            var words = new Label { pickingMode = PickingMode.Ignore };
            words.AddToClassList("nav-contents__section-words");
            var header = new CompactRowView();
            header.Root.AddToClassList("nav-contents__section-header");
            root.Add(icon);
            root.Add(words);
            root.Add(header.Root);
            var title = new SectionTitle(root, icon, words, header);
            header.Toggled += () => ToggleSection(title.SectionKey);
            return title;
        }

        public void Tap(string blockKey)
        {
            if (blockKey != null) _nav?.JumpToBlock(blockKey, ElementKey);
        }
    }
}
