// The Play list: an in-page list of things that play (U-KIT-ITEM, MD-139/153/559).
// Its eyebrow «title · N», rows of TsListRow (picture, name, line, about under ⌄, a progress line), each with ▶/❚❚ and ⌄.
// The item skeleton scrolls to it, plays the first and opens its row (TsItemPage.PlayFirst); the next plays by a tap.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsPlayList : VisualElement
    {
        public const string Block = "ts-play-list";

        public readonly struct Entry
        {
            public readonly string Name;
            public readonly string Line;
            public readonly string About;
            public readonly Texture2D Thumb;

            public Entry(string name, string line, string about, Texture2D thumb)
            {
                Name = name ?? "";
                Line = line ?? "";
                About = about ?? "";
                Thumb = thumb;
            }
        }

        public TsText Title { get; }
        public List<TsListRow> Rows { get; } = new();
        public int Playing { get; private set; } = -1;

        public event Action<int> Played;

        public TsPlayList()
        {
            name = "play-list";
            AddToClassList(Block);
            AddToClassList(TsItemPanel.SectionClass);
            Title = new TsText("", "eyebrow") { name = "play-list-title", pickingMode = PickingMode.Ignore };
            Add(Title);
            style.display = DisplayStyle.None;
        }

        public void Show(string title, IReadOnlyList<Entry> entries)
        {
            foreach (var r in Rows) r.RemoveFromHierarchy();
            Rows.Clear();
            Playing = -1;
            int count = entries?.Count ?? 0;
            style.display = count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            Title.Words = title ?? "";
            for (int i = 0; i < count; i++)
            {
                int index = i;
                var row = new TsListRow(entries[i].Name, entries[i].Line) { name = "play-" + (i + 1), About = entries[i].About };
                row.AddToClassList(Block + "__row");
                if (entries[i].Thumb != null) row.Picture = entries[i].Thumb;
                row.Tapped += () => Played?.Invoke(index);
                var end = new VisualElement { name = "end" };
                end.AddToClassList(Block + "__end");
                end.Add(TsTransport.Key(TsIcons.Play, () => Played?.Invoke(index), "play-key"));
                if (row.About != "") end.Add(new TsChevron(TsChevron.Down, TsChevron.Secondary, () => Open(index, !Rows[index].Expanded)) { name = "open" });
                row.Trailing = end;
                Add(row);
                Rows.Add(row);
            }
        }

        public void Play(int index)
        {
            if (index >= 0 && index < Rows.Count) Played?.Invoke(index);
        }

        public void Open(int index, bool open)
        {
            if (index < 0 || index >= Rows.Count) return;
            Rows[index].Expanded = open;
            var chevron = Rows[index].Q<TsChevron>("open");
            if (chevron != null) chevron.Direction = open ? TsChevron.Up : TsChevron.Down;
        }

        public void Mark(int playing, float progress, bool paused)
        {
            Playing = playing;
            for (int i = 0; i < Rows.Count; i++)
            {
                bool on = i == playing;
                Rows[i].Progress = on ? Mathf.Clamp01(progress) : -1f;
                var key = Rows[i].Q<TsIconButton>("play-key");
                if (key == null) continue;
                key.Act = on ? TsIconButton.MainAct : TsIconButton.SecondaryAct; // md-08: the playing row is marked by its key
                key.Icon = on && !paused ? TsIcons.Pause : TsIcons.Play;
            }
        }
    }
}
