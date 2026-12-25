// The Point list: an item's numbered points in its panel (U-KIT-ITEM).
// MD-478..489, md-16. Each entry its number (TsPointMarker), a round crop of the picture, name and line, ⌄; open: its text and its link (TsPictureLink).
// Several stay open; the chosen one wears the nested highlight. The client decides what a tap does (its point rule).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsPointList : VisualElement
    {
        public const string Block = "ts-point-list";

        public sealed class Entry
        {
            public string Address = "";
            public string Name = "";
            public string Text = "";
            public Rect Box;
            public bool Open;
            public bool Chosen;
            public string LinkTag = "";
            public string LinkWords = "";
            public Texture2D LinkThumb;
            public string Opens = "";
        }

        public TsText Title { get; }
        public List<VisualElement> Entries { get; } = new();

        public event Action<string> EntryTapped;
        public event Action<string> LinkTapped;

        public TsPointList()
        {
            name = "points";
            AddToClassList(Block);
            AddToClassList(TsItemPanel.SectionClass);
            Title = new TsText("", "eyebrow") { name = "points-title", pickingMode = PickingMode.Ignore };
            Add(Title);
            style.display = DisplayStyle.None;
        }

        public void Show(string title, IReadOnlyList<Entry> entries, Texture2D picture, bool listed = true)
        {
            foreach (var e in Entries) e.RemoveFromHierarchy();
            Entries.Clear();
            int count = entries?.Count ?? 0;
            style.display = count == 0 || !listed ? DisplayStyle.None : DisplayStyle.Flex;
            Title.Words = title ?? "";
            for (int i = 0; i < count; i++)
            {
                var entry = Draw(entries[i], i, picture);
                entry.name = "entry-" + (i + 1);
                string address = entries[i].Address;
                TsTap.Hook(entry, () => EntryTapped?.Invoke(address), look: TsTap.Looks.None);
                Entries.Add(entry);
                Add(entry);
            }
        }

        private VisualElement Draw(Entry point, int index, Texture2D picture)
        {
            var entry = new VisualElement();
            entry.AddToClassList(Block + "__entry");
            entry.EnableInClassList(Block + "__entry--open", point.Open);
            if (point.Chosen)
            {
                var highlight = new TsPanel("nested") { name = "entry-highlight", pickingMode = PickingMode.Ignore };
                highlight.AddToClassList(Block + "__highlight");
                entry.Add(highlight);
            }
            var head = new VisualElement { name = "entry-row", pickingMode = PickingMode.Ignore };
            head.AddToClassList(Block + "__row");
            head.Add(new TsPointMarker(index + 1) { Chosen = point.Chosen, pickingMode = PickingMode.Ignore });
            head.Add(Thumb(picture, point.Box));
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(TsItemPanel.WordsClass);
            words.Add(new TsText(point.Name, "heading") { name = "entry-name", pickingMode = PickingMode.Ignore });
            if (!point.Open) words.Add(new TsText(point.Text, "caption") { name = "entry-line", pickingMode = PickingMode.Ignore });
            head.Add(words);
            head.Add(new TsChevron(point.Open ? TsChevron.Up : TsChevron.Down, TsChevron.Secondary) { name = "entry-chevron", pickingMode = PickingMode.Ignore });
            entry.Add(head);
            if (!point.Open) return entry;
            var text = new TsText(point.Text, "body") { name = "entry-text", pickingMode = PickingMode.Ignore };
            text.AddToClassList(Block + "__text");
            entry.Add(text);
            if (string.IsNullOrEmpty(point.Opens)) return entry;
            var pill = new TsPictureLink(point.LinkThumb, point.LinkTag, point.LinkWords) { name = "link" };
            pill.AddToClassList(TsItemPanel.LinkClass);
            string opens = point.Opens;
            pill.clicked += () => LinkTapped?.Invoke(opens);
            entry.Add(pill);
            return entry;
        }

        private static VisualElement Thumb(Texture2D picture, Rect box)
        {
            var thumb = new VisualElement { pickingMode = PickingMode.Ignore };
            thumb.AddToClassList(Block + "__thumb");
            TsMediaFrame.Thumb(thumb, "round");
            if (picture == null || box.width <= 0f || box.height <= 0f) return thumb;
            TsMediaFrame.Show(thumb, picture);
            thumb.style.backgroundSize = new BackgroundSize(Length.Percent(100f / box.width), Length.Percent(100f / box.height));
            thumb.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left, Length.Percent(box.width >= 1f ? 0f : box.x / (1f - box.width) * 100f));
            thumb.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, Length.Percent(box.height >= 1f ? 0f : box.y / (1f - box.height) * 100f));
            return thumb;
        }
    }
}
