using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using Stop = TileStories.Services.SheetStopRule.Stop;

namespace TileStories.Media
{
    // The item page's panel (md-09, md-16, md-07, md-17; MD-475, 484, 554, 569): a glass panel under the plate with its grabber and the
    // Chevron ⌄ (Primary) that lowers it to its head (Peek) and raises it back (Half), then in one scroll: the first line («Photo · 1662»,
    // only while the head shows the path: else the head says it, NB-95), the record's caption and credit, «In this picture · N» with one
    // row per point (the chosen one raised as a card: «2 of 2», its name, its words, its link as a Picture link), and the invitations
    // (InviteBlocksRule: the animations' eyebrow, On its tiles, Make it yours). Coming soon puts the Empty state there instead. One inset
    // at its foot (MD-569). The About blocks are the card's (U-MD12). Plain C#: the page adds Root.
    public sealed class MediaItemPanel
    {
        public const string Block = "md-panel";

        public TsPanel Root { get; }
        public VisualElement Grabber { get; }
        public TsChevron Chevron { get; }
        public ScrollView Scroll { get; }
        public Label FirstLine { get; }
        public TsText Caption { get; }
        public TsText Credit { get; }
        public VisualElement Points { get; }
        public TsText PointsTitle { get; }
        public List<VisualElement> Entries { get; } = new();
        public VisualElement Invites { get; }
        public TsEmptyState Soon { get; private set; }
        public Stop Stop { get; private set; } = Stop.Half;

        public event Action<string> EntryTapped;
        public event Action<Stop> StopChosen;
        public event Action<string> Invited;
        // A point's picture link was tapped: its opens (the page follows it through MediaService, MD-523)
        public event Action<string> LinkTapped;

        public MediaItemPanel()
        {
            Root = new TsPanel("glass") { name = "md-panel" };
            Root.AddToClassList(Block);
            Grabber = new VisualElement { name = "grabber" };
            Grabber.AddToClassList(Block + "__grabber");
            Grabber.RegisterCallback<ClickEvent>(_ => Toggle());
            Root.Add(Grabber);
            Chevron = new TsChevron(TsChevron.Down, TsChevron.Primary, Toggle) { name = "chevron" };
            Chevron.AddToClassList(Block + "__chevron");
            Root.Add(Chevron);
            Scroll = new ScrollView(ScrollViewMode.Vertical)
            {
                name = "scroll", verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden,
            };
            Scroll.AddToClassList(Block + "__scroll");
            Root.Add(Scroll);
            FirstLine = new Label { name = "first-line", pickingMode = PickingMode.Ignore };
            FirstLine.AddToClassList(Block + "__first");
            Scroll.Add(FirstLine);
            Caption = Text("caption", "body");
            Credit = Text("credit", "caption");
            Points = new VisualElement { name = "points" };
            Points.AddToClassList(Block + "__points");
            PointsTitle = new TsText("", "eyebrow") { name = "points-title", pickingMode = PickingMode.Ignore };
            Points.Add(PointsTitle);
            Scroll.Add(Points);
            Invites = new VisualElement { name = "invites" };
            Invites.AddToClassList(Block + "__invites");
            Scroll.Add(Invites);
        }

        // The panel at `stop` (Peek: its head only; anything else: open)
        public void UseStop(Stop stop)
        {
            Stop = stop == Stop.Peek || stop == Stop.Dismissed ? Stop.Peek : Stop.Half;
            Root.EnableInClassList(Block + "--peek", Stop == Stop.Peek);
            Chevron.Direction = Stop == Stop.Peek ? TsChevron.Up : TsChevron.Down;
        }

        // The record's words: its first line ("" hides it), caption and credit in the visitor's language
        public void ShowWords(MediaRecord record, string firstLine)
        {
            FirstLine.text = firstLine ?? "";
            FirstLine.style.display = string.IsNullOrEmpty(firstLine) ? DisplayStyle.None : DisplayStyle.Flex;
            Words(Caption, PlaceText.Visitor.Of(record?.caption));
            Words(Credit, PlaceText.Visitor.Of(record?.credit));
        }

        // «In this picture · N»: one row per point, the chosen one raised. `picture` crops each row's thumb; `link` names a point's target
        public void ShowPoints(MediaRecord record, string chosen, Texture2D picture, Func<string, (string Tag, string Words, Texture2D Thumb)> link)
        {
            foreach (var e in Entries) e.RemoveFromHierarchy();
            Entries.Clear();
            var all = MediaPointRule.All(record);
            Points.style.display = all.Count == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            PointsTitle.Words = string.Format(AppWords.Get("md_in_this_picture"), all.Count);
            for (int i = 0; i < all.Count; i++)
            {
                var (point, home) = all[i];
                string address = MediaPointRule.PrefixOf(home) + ":" + point.id;
                var entry = address == chosen ? Raised(point, i, all.Count, picture, link) : Row(point, i, picture);
                entry.name = "entry-" + (i + 1);
                entry.RegisterCallback<ClickEvent>(_ => EntryTapped?.Invoke(address));
                Entries.Add(entry);
                Points.Add(entry);
            }
        }

        // The invitations under the words (InviteBlocksRule ids, in order)
        public void ShowInvites(IReadOnlyList<InviteBlocksRule.Invite> invites, Texture2D picture)
        {
            Invites.Clear();
            foreach (var invite in invites)
            {
                if (invite.Id == InviteBlocksRule.ComesAlive)
                {
                    var eyebrow = new TsText(string.Format(AppWords.Get("md_invite_comes_alive"), invite.Count), "eyebrow") { name = "invite-" + invite.Id };
                    Invites.Add(eyebrow);
                    continue;
                }
                bool tiles = invite.Id == InviteBlocksRule.OnItsTiles;
                Invites.Add(Card(invite.Id, picture, AppWords.Get(tiles ? "md_invite_on_its_tiles" : "md_invite_make_it_yours"),
                    AppWords.Get(tiles ? "md_invite_on_its_tiles_line" : "md_invite_make_it_yours_line"), tiles ? "onWall" : "compose", tiles));
            }
        }

        // Coming soon (md-17): the Empty state in place of the words; its buttons are the page's
        public TsEmptyState ShowSoon(string title, string line)
        {
            FirstLine.style.display = DisplayStyle.None;
            Caption.style.display = Credit.style.display = Points.style.display = Invites.style.display = DisplayStyle.None;
            Soon = new TsEmptyState(title, line) { name = "soon" };
            Soon.AddToClassList(Block + "__soon");
            Scroll.Add(Soon);
            return Soon;
        }

        // Bring the chosen point's list into view: from the list's head
        public void Reveal(int index)
        {
            // - md-16: the list reads from its head (�In this picture � n�), the rows before the raised one above it
            if (index >= 0 && index < Entries.Count) Scroll.scrollOffset = new Vector2(0f, Points.layout.y);
        }

        private void Toggle()
        {
            UseStop(Stop == Stop.Peek ? Stop.Half : Stop.Peek);
            StopChosen?.Invoke(Stop);
        }

        private TsText Text(string name, string role)
        {
            var t = new TsText("", role) { name = name, pickingMode = PickingMode.Ignore };
            t.AddToClassList(Block + "__" + name);
            Scroll.Add(t);
            return t;
        }

        private static void Words(TsText t, string words)
        {
            t.Words = words ?? "";
            t.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private VisualElement Row(MediaPoint point, int index, Texture2D picture)
        {
            var row = new VisualElement();
            row.AddToClassList(Block + "__entry");
            row.Add(new TsPointMarker(index + 1) { pickingMode = PickingMode.Ignore });
            row.Add(Thumb(picture, MediaPointRule.RectOf(point)));
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__entry-words");
            words.Add(new TsText(PlaceText.Visitor.Of(point.name), "heading") { pickingMode = PickingMode.Ignore });
            words.Add(new TsText(PlaceText.Visitor.Of(point.text), "caption") { pickingMode = PickingMode.Ignore });
            row.Add(words);
            row.Add(new TsChevron(TsChevron.Down, TsChevron.Secondary) { pickingMode = PickingMode.Ignore });
            return row;
        }

        private VisualElement Raised(MediaPoint point, int index, int count, Texture2D picture, Func<string, (string Tag, string Words, Texture2D Thumb)> link)
        {
            var card = new TsPanel("solid");
            card.AddToClassList(Block + "__raised");
            var head = new VisualElement { pickingMode = PickingMode.Ignore };
            head.AddToClassList(Block + "__raised-head");
            head.Add(new TsPointMarker(index + 1) { Chosen = true, pickingMode = PickingMode.Ignore });
            head.Add(Thumb(picture, MediaPointRule.RectOf(point)));
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__entry-words");
            words.Add(new TsText(string.Format(AppWords.Get("md_point_of"), index + 1, count), "eyebrow") { pickingMode = PickingMode.Ignore });
            words.Add(new TsText(PlaceText.Visitor.Of(point.name), "title") { pickingMode = PickingMode.Ignore });
            head.Add(words);
            head.Add(new TsChevron(TsChevron.Up, TsChevron.Primary) { pickingMode = PickingMode.Ignore });
            card.Add(head);
            card.Add(new TsText(PlaceText.Visitor.Of(point.text), "body") { pickingMode = PickingMode.Ignore });
            if (!string.IsNullOrEmpty(point.opens) && link != null)
            {
                var (tag, title, thumb) = link(point.opens);
                var pill = new TsPictureLink(thumb, tag, title) { name = "link" };
                pill.AddToClassList(Block + "__link");
                string opens = point.opens;
                pill.clicked += () => LinkTapped?.Invoke(opens);
                card.Add(pill);
            }
            return card;
        }

        private VisualElement Card(string id, Texture2D picture, string eyebrow, string line, string icon, bool cta)
        {
            var card = new VisualElement { name = "invite-" + id };
            card.AddToClassList(Block + "__invite");
            var thumb = new VisualElement { pickingMode = PickingMode.Ignore };
            thumb.AddToClassList(Block + "__invite-thumb");
            if (picture != null) thumb.style.backgroundImage = picture;
            card.Add(thumb);
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__entry-words");
            words.Add(new TsText(eyebrow, "eyebrow") { pickingMode = PickingMode.Ignore });
            words.Add(new TsText(line, "body") { pickingMode = PickingMode.Ignore });
            card.Add(words);
            card.Add(new TsIconButton(icon, "glass", "l", () => Invited?.Invoke(id)) { Cta = cta });
            return card;
        }

        // A round crop of the picture round a point's box
        private static VisualElement Thumb(Texture2D picture, Rect box)
        {
            var thumb = new VisualElement { pickingMode = PickingMode.Ignore };
            thumb.AddToClassList(Block + "__thumb");
            if (picture == null || box.width <= 0f || box.height <= 0f) return thumb;
            thumb.style.backgroundImage = picture;
            thumb.style.backgroundSize = new BackgroundSize(Length.Percent(100f / box.width), Length.Percent(100f / box.height));
            thumb.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left, Length.Percent(box.width >= 1f ? 0f : box.x / (1f - box.width) * 100f));
            thumb.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, Length.Percent(box.height >= 1f ? 0f : box.y / (1f - box.height) * 100f));
            return thumb;
        }
    }
}
