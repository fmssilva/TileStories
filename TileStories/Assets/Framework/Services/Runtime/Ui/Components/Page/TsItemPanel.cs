// The item panel: an item page's description under the divider (U-KIT-ITEM).
// Glass (the page panel's pick) with its grabber and ⌄, one scroll; its drag is the kit's SheetMotion, the skeleton rests it (ItemSplitRule).
// Its sections are kit classes: a section, the first line, an info row, a lead row with its point, a line, a card, a stop head.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsItemPanel
    {
        public const string Block = "ts-item-panel", DraggingClass = Block + "--dragging", SettlingClass = Block + "--settling";
        public const string SectionClass = Block + "__section", FirstClass = Block + "__first", ChapterClass = Block + "__chapter",
            HeadingClass = Block + "__heading", LineClass = Block + "__line", LitClass = Block + "__line--lit", FeatureClass = Block + "__feature",
            LinkClass = Block + "__link", WordsClass = Block + "__words";

        public TsPanel Root { get; }
        public TsGrabber Grabber { get; }
        public TsChevron Chevron { get; }
        public TsScroll Scroll { get; }
        public VisualElement Content => Scroll.contentContainer;
        public SheetMotion Motion { get; }

        public event Action HideAsked;

        public TsItemPanel()
        {
            Root = new TsPanel() { name = "item-panel", Pick = ComponentPicks.PagePanel };
            Root.AddToClassList(Block);
            Grabber = new TsGrabber();
            Grabber.AddToClassList(Block + "__grabber");
            Root.Add(Grabber);
            Chevron = new TsChevron(TsChevron.Down, TsChevron.Primary, () => HideAsked?.Invoke()) { name = "chevron" };
            Chevron.AddToClassList(Block + "__chevron");
            Scroll = new TsScroll(ScrollViewMode.Vertical) { name = "scroll" };
            Scroll.MaskFade(Scroll.contentContainer, TsScroll.Mask.Edges);
            Scroll.AddToClassList(Block + "__scroll");
            Root.Add(Scroll);
            Root.Add(Chevron);
            Motion = new SheetMotion(Root, DraggingClass) { FreeHeight = true };
            Motion.Drag.TakeFrom(Grabber);
            Motion.Drag.TakeFrom(Root, true);
        }

        public void Add(VisualElement section) => Scroll.Add(section);

        public static VisualElement Section(string name)
        {
            var e = new VisualElement { name = name };
            e.AddToClassList(SectionClass);
            return e;
        }

        public static VisualElement InfoRow(params TsText[] words)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList(Block + "__info");
            var icon = new TsIcon(TsIcons.Info) { pickingMode = PickingMode.Ignore };
            icon.AddToClassList(TsText.QuietClass);
            row.Add(icon);
            foreach (var w in words)
            {
                w.AddToClassList(Block + "__info-words");
                if (row.childCount > 1) w.AddToClassList(Block + "__info-words--next");
                row.Add(w);
            }
            return row;
        }

        public static VisualElement LeadRow(TsText lead, TsPointMarker point)
        {
            var row = new VisualElement { name = "lead-row", pickingMode = PickingMode.Ignore };
            row.AddToClassList(Block + "__lead-row");
            lead.AddToClassList(Block + "__lead");
            point.AddToClassList(Block + "__lead-point");
            row.Add(lead);
            row.Add(point);
            return row;
        }

        public static VisualElement Card(string name, VisualElement thumb, VisualElement words, VisualElement action)
        {
            var card = new TsPanel() { name = name };
            card.AddToClassList(Block + "__card");
            thumb.AddToClassList(Block + "__card-thumb");
            words.AddToClassList(WordsClass);
            card.Add(thumb);
            card.Add(words);
            if (action != null) card.Add(action);
            return card;
        }

        // An invite card from content only: its picture (none: no thumb), eyebrow and line; the panel builds the thumb and the words.
        public static VisualElement Card(string name, Texture2D picture, string eyebrow, string line, VisualElement action)
        {
            var thumb = new VisualElement { name = "thumb", pickingMode = PickingMode.Ignore };
            TsMediaFrame.Thumb(thumb);
            if (picture != null) TsMediaFrame.Show(thumb, picture);
            else thumb.style.display = DisplayStyle.None;
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.Add(new TsText(eyebrow, "eyebrow") { pickingMode = PickingMode.Ignore });
            words.Add(new TsText(line, "body") { pickingMode = PickingMode.Ignore });
            return Card(name, thumb, words, action);
        }

        // The doors for an item's description: the panel's own lines, each on its class; no client puts the panel's inner classes.
        public static TsText FirstLine(string name) => Mark(new TsText("", "caption") { name = name, pickingMode = PickingMode.Ignore }, FirstClass);
        public static TsText Heading(string name, string role = "title") => Mark(new TsText("", role) { name = name, pickingMode = PickingMode.Ignore }, HeadingClass);
        public static TsText Chapter(string name) => Mark(new TsText("", "eyebrow") { name = name, pickingMode = PickingMode.Ignore }, ChapterClass);
        public static VisualElement Feature(string name) => Mark(new VisualElement { name = name }, FeatureClass);
        public static TsText TranscriptLine(string name, string words) => Mark(new TsText(words, "body") { name = name, Quiet = true }, LineClass);

        // A transcript line lit (the one being read) or back at rest.
        public static void Light(TsText line, bool on)
        {
            line.EnableInClassList(LitClass, on);
            line.Quiet = !on;
        }

        private static T Mark<T>(T e, string cls) where T : VisualElement { e.AddToClassList(cls); return e; }

        public static VisualElement StopHead(VisualElement previous, TsText eyebrow, VisualElement next)
        {
            var head = new VisualElement { name = "stop-row" };
            head.AddToClassList(Block + "__stop-row");
            eyebrow.AddToClassList(Block + "__stop-eyebrow");
            head.Add(previous);
            head.Add(eyebrow);
            head.Add(next);
            return head;
        }

        public void Glide(Func<float> to) => TsScroll.GlideTo(Scroll, to);

        public void Settle(float height, bool motion)
        {
            Root.EnableInClassList(SettlingClass, motion);
            Motion.ApplyHeight(Mathf.Max(0f, height));
        }
    }
}
