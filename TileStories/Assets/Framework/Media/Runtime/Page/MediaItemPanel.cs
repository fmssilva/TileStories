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
    // at its foot (MD-569). The record's About blocks show under its credit, drawn by the card's views (MD-579, AppMediaHost). Plain C#:
    // the page adds Root.
    public sealed class MediaItemPanel
    {
        public const string Block = "md-panel";

        public TsPanel Root { get; }
        public VisualElement Grabber { get; }
        public TsChevron Chevron { get; }
        public ScrollView Scroll { get; }
        public Label FirstLine { get; }
        public TsText Group { get; }
        public TsText Heading { get; }
        public TsText Caption { get; }
        public TsPointMarker CaptionPoint { get; }
        public VisualElement CreditRow { get; }
        public TsText Credit { get; }
        private string _caption = "";
        // The record's About blocks (MD-579): drawn into it by the card's views (AppMediaHost); empty = caption and credit alone
        public VisualElement About { get; }
        public VisualElement Points { get; }
        public TsText PointsTitle { get; }
        public List<VisualElement> Entries { get; } = new();
        public VisualElement Invites { get; }
        public TsEmptyState Soon { get; private set; }
        public TsText Chapter { get; }
        public VisualElement Transcript { get; }
        public TsText TranscriptTitle { get; }
        public TsText TranscriptHeading { get; }
        public List<TsText> Lines { get; } = new();
        public int LitLine { get; private set; } = -1;
        private bool _follow;
        public VisualElement Animations { get; }
        public TsText AnimationsTitle { get; }
        public List<TsListRow> AnimationRows { get; } = new();
        public Stop Stop { get; private set; } = Stop.Half;
        // A 3D's chosen part or tour stop (md-05 parts and tour): its card under the first line; the model's parts listed
        public VisualElement Feature { get; }
        public VisualElement PartsList { get; }
        public List<TsListRow> PartRows { get; } = new();

        public event Action<string> EntryTapped;
        public event Action<Stop> StopChosen;
        public event Action<string> Invited;
        // A point's picture link was tapped: its opens (the page follows it through MediaService, MD-523)
        public event Action<string> LinkTapped;
        // A transcript line was tapped: its start in seconds (the page seeks there, MD-11)
        public event Action<float> LineTapped;
        // A row of Watch it come alive was tapped (its index in the list)
        public event Action<int> AnimationTapped;
        // A part's own model opened (its show path), a part row tapped (its id), the tour stepped (-1, +1)
        public event Action<string> PartOpened;
        public event Action<string> PartTapped;
        public event Action<int> StopStepped;

        public MediaItemPanel()
        {
            Root = new TsPanel("glass") { name = "md-panel" };
            Root.AddToClassList(Block);
            Grabber = new TsGrabber(Toggle);
            Grabber.AddToClassList(Block + "__grabber");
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
            Group = new TsText("", "eyebrow") { name = "group", pickingMode = PickingMode.Ignore };
            Group.AddToClassList(Block + "__group");
            Group.style.display = DisplayStyle.None;
            Scroll.Add(Group);
            Heading = new TsText("", "title") { name = "heading", pickingMode = PickingMode.Ignore };
            Heading.AddToClassList(Block + "__transcript-heading");
            Heading.style.display = DisplayStyle.None;
            Scroll.Add(Heading);
            Feature = new VisualElement { name = "feature" };
            Feature.AddToClassList(Block + "__feature");
            Feature.style.display = DisplayStyle.None;
            Scroll.Add(Feature);
            Chapter = Text("chapter", "eyebrow");
            Caption = Text("caption", "body");
            var captionRow = new VisualElement { name = "caption-row", pickingMode = PickingMode.Ignore };
            captionRow.AddToClassList(Block + "__caption-row");
            Scroll.Insert(Scroll.IndexOf(Caption), captionRow);
            CaptionPoint = new TsPointMarker(1) { name = "caption-point", pickingMode = PickingMode.Ignore };
            CaptionPoint.AddToClassList(Block + "__caption-point");
            CaptionPoint.style.display = DisplayStyle.None;
            CaptionPoint.RegisterCallback<GeometryChangedEvent>(_ => IndentCaption());
            captionRow.Add(Caption);
            captionRow.Add(CaptionPoint);
            Credit = new TsText("", "caption") { name = "credit", pickingMode = PickingMode.Ignore };
            Credit.AddToClassList(Block + "__info-words--strong");
            CreditRow = InfoRow(Credit);
            CreditRow.name = "credit-row";
            Scroll.Add(CreditRow);
            About = new VisualElement { name = "about" };
            About.AddToClassList(Block + "__about");
            About.style.display = DisplayStyle.None;
            Scroll.Add(About);
            Points = new VisualElement { name = "points" };
            Points.AddToClassList(Block + "__points");
            PointsTitle = new TsText("", "eyebrow") { name = "points-title", pickingMode = PickingMode.Ignore };
            Points.Add(PointsTitle);
            Scroll.Add(Points);
            PartsList = new VisualElement { name = "parts" };
            PartsList.AddToClassList(Block + "__points");
            PartsList.style.display = DisplayStyle.None;
            Scroll.Add(PartsList);
            Transcript = new VisualElement { name = "transcript" };
            Transcript.AddToClassList(Block + "__transcript");
            TranscriptTitle = new TsText("", "eyebrow") { name = "transcript-title", pickingMode = PickingMode.Ignore };
            Transcript.Add(TranscriptTitle);
            TranscriptHeading = new TsText("", "title") { name = "transcript-heading", pickingMode = PickingMode.Ignore };
            TranscriptHeading.AddToClassList(Block + "__transcript-heading");
            Transcript.Add(TranscriptHeading);
            Transcript.style.display = DisplayStyle.None;
            Scroll.Add(Transcript);
            Animations = new VisualElement { name = "animations" };
            Animations.AddToClassList(Block + "__animations");
            AnimationsTitle = new TsText("", "eyebrow") { name = "animations-title", pickingMode = PickingMode.Ignore };
            Animations.Add(AnimationsTitle);
            Animations.style.display = DisplayStyle.None;
            Scroll.Add(Animations);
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
            _caption = PlaceText.Visitor.Of(record?.caption);
            Words(Caption, _caption);
            IndentCaption();
            Words(Credit, PlaceText.Visitor.Of(record?.credit));
            CreditRow.style.display = Credit.style.display;
        }

        // A 360's «{group} · n of N» ("" hides it)
        public void ShowGroup(string words) => Words(Group, words);

        // The panel's title line under the group (md-06: the view's name; "" hides it)
        public void ShowHeading(string words) => Words(Heading, words);

        // An ⓘ line of the panel (md-04, md-06 credit; md-17 «The link came from»): the info glyph, then its words in order
        public static VisualElement InfoRow(params TsText[] words)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList(Block + "__info");
            row.Add(new TsIcon("info") { pickingMode = PickingMode.Ignore });
            foreach (var w in words)
            {
                w.AddToClassList(Block + "__info-words");
                // - the words after the first keep a word's gap from it (md-17: «The link came from  The royal procession · 2»)
                if (row.childCount > 1) w.AddToClassList(Block + "__info-words--next");
                row.Add(w);
            }
            return row;
        }

        // md-06: ① sits at the start of the caption's first line and the words wrap under it (TextCore's space tag holds its place)
        private void IndentCaption()
        {
            bool point = CaptionPoint.style.display != DisplayStyle.None && _caption != "";
            // - the disc, not its touch target, opens the line (a chip here, no tap): the target's spare room steps out to the left
            var disc = CaptionPoint.Q(className: TsPointMarker.Block + "__disc");
            float width = CaptionPoint.resolvedStyle.width, face = disc != null ? disc.resolvedStyle.width : width, gap = CaptionPoint.resolvedStyle.marginRight;
            bool sized = face > 0f && !float.IsNaN(face) && width > 0f && !float.IsNaN(width);
            Caption.Words = point && sized ? "<space=" + Mathf.Round(face + gap) + "px>" + _caption : _caption;
            if (sized) CaptionPoint.style.left = -Mathf.Round((width - face) / 2f);
            if (!point || Caption.panel == null) return;
            float line = Caption.MeasureTextSize("X", 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).y;
            if (line > 0f) CaptionPoint.style.top = Mathf.Round((line - CaptionPoint.resolvedStyle.height) / 2f);
        }

        // «In this picture · N»: one row per point, the chosen one raised. `picture` crops each row's thumb; `link` names a point's target.
        // `listed` false (md-06 at rest, MD-631): no list, the caption opens on the first point's (1) chip instead
        public void ShowPoints(MediaRecord record, string chosen, Texture2D picture, Func<string, (string Tag, string Words, Texture2D Thumb)> link,
            bool listed = true)
        {
            foreach (var e in Entries) e.RemoveFromHierarchy();
            Entries.Clear();
            var all = MediaPointRule.All(record);
            Points.style.display = all.Count == 0 || !listed ? DisplayStyle.None : DisplayStyle.Flex;
            CaptionPoint.style.display = all.Count > 0 && !listed ? DisplayStyle.Flex : DisplayStyle.None;
            IndentCaption();
            PointsTitle.Words = string.Format(AppWords.Get("md_in_this_picture"), all.Count);
            for (int i = 0; i < all.Count; i++)
            {
                var (point, home) = all[i];
                string address = MediaPointRule.PrefixOf(home) + ":" + point.id;
                var box = BoxOf(point, home);
                var entry = address == chosen ? Raised(point, i, all.Count, picture, link, box) : Row(point, i, picture, box);
                entry.name = "entry-" + (i + 1);
                entry.RegisterCallback<ClickEvent>(_ => EntryTapped?.Invoke(address));
                Entries.Add(entry);
                Points.Add(entry);
            }
        }

        // A chosen part (null: none): "PART - 1580S", its name, its text, "Open as its own model" when it opens one
        public void ShowPart(MediaPart part, string when, string opens)
        {
            Feature.Clear();
            Feature.style.display = part == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (part == null) return;
            string eyebrow = string.IsNullOrEmpty(when) ? AppWords.Get("md_part") : string.Format(AppWords.Get("md_count"), AppWords.Get("md_part"), when);
            Feature.Add(new TsText(eyebrow, "eyebrow") { name = "part-eyebrow", pickingMode = PickingMode.Ignore });
            Feature.Add(new TsText(PlaceText.Visitor.Of(part.name), "title") { name = "part-name", pickingMode = PickingMode.Ignore });
            Feature.Add(new TsText(PlaceText.Visitor.Of(part.text), "body") { name = "part-text", pickingMode = PickingMode.Ignore });
            if (!string.IsNullOrEmpty(opens))
                Feature.Add(new TsButton(AppWords.Get("md_part_opens"), "outline", "m", () => PartOpened?.Invoke(opens)) { name = "part-opens", Icon = "turn3d" });
        }

        // A tour stop (index -1: none): "Stop n of N" between its chevrons, its words
        public void ShowStop(int index, int count, string text)
        {
            Feature.Clear();
            Feature.style.display = index < 0 ? DisplayStyle.None : DisplayStyle.Flex;
            if (index < 0) return;
            var head = new VisualElement { name = "stop-head" };
            head.AddToClassList(Block + "__stop-head");
            head.Add(new TsChevron(TsChevron.Left, TsChevron.Secondary, () => StopStepped?.Invoke(-1)) { name = "stop-previous", tooltip = AppWords.Get("md_stop_previous") });
            var eyebrow = new TsText(string.Format(AppWords.Get("md_stop_of"), index + 1, count), "eyebrow") { name = "stop-eyebrow", pickingMode = PickingMode.Ignore };
            eyebrow.AddToClassList(Block + "__stop-eyebrow");
            head.Add(eyebrow);
            head.Add(new TsChevron(TsChevron.Right, TsChevron.Secondary, () => StopStepped?.Invoke(1)) { name = "stop-next", tooltip = AppWords.Get("md_stop_next") });
            Feature.Add(head);
            if (!string.IsNullOrEmpty(text)) Feature.Add(new TsText(text, "body") { name = "stop-text", pickingMode = PickingMode.Ignore });
        }

        // "On the model - N" (MD-485): a List row per part, its number and the lupe; the chosen one marked
        public void ShowParts(IReadOnlyList<MediaPart> parts, string chosen)
        {
            foreach (var r in PartRows) r.RemoveFromHierarchy();
            PartRows.Clear();
            PartsList.Clear();
            int count = parts?.Count ?? 0;
            PartsList.style.display = count == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            if (count == 0) return;
            PartsList.Add(new TsText(string.Format(AppWords.Get("md_on_the_model"), count), "eyebrow") { name = "parts-title", pickingMode = PickingMode.Ignore });
            for (int i = 0; i < count; i++)
            {
                var part = parts[i];
                if (part == null) continue;
                string id = part.id;
                var row = new TsListRow(PlaceText.Visitor.Of(part.name)) { name = "part-row-" + (i + 1), Chosen = id == chosen, Trailing = new TsIcon { Key = "search" } };
                row.Insert(0, new TsPointMarker(i + 1) { Chosen = id == chosen, pickingMode = PickingMode.Ignore });
                row.Tapped += () => PartTapped?.Invoke(id);
                PartRows.Add(row);
                PartsList.Add(row);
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
            Caption.style.display = CreditRow.style.display = Points.style.display = Invites.style.display = DisplayStyle.None;
            Soon = new TsEmptyState(title, line) { name = "soon" };
            Soon.AddToClassList(Block + "__soon");
            Scroll.Add(Soon);
            return Soon;
        }

        // Bring the chosen point's list into view: from the list's head
        public void Reveal(int index)
        {
            // - md-16: the list reads from its head («In this picture · n»), the rows before the raised one above it
            if (index >= 0 && index < Entries.Count) Scroll.scrollOffset = new Vector2(0f, Points.layout.y);
        }

        // The time kinds' chapter line (CHAPTER 2 OF 4 \u00b7 THE SQUARE; "" hides it)
        public void ShowChapter(string words) => Words(Chapter, words);

        // The transcript (md-04, MD-11): its title, the chapter's name, the chapter's lines; the lit line follows the time (TsReadAlong
        // on it, its words lit as said); a tap on a line seeks there. `on` false hides it (Words off). While it shows, the credit ("Read
        // by...") closes the panel, after the invitations, as md-04 prints it (MD-631): never above the lines, where following them cuts it
        public void ShowTranscript(bool on, string title, string heading, IReadOnlyList<VttRule.Cue> cues)
        {
            bool shown = on && cues != null && cues.Count > 0;
            Transcript.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (shown) Scroll.Add(CreditRow);
            else Scroll.Insert(Scroll.IndexOf(Caption.parent) + 1, CreditRow);
            TranscriptTitle.Words = title ?? "";
            Words(TranscriptHeading, heading);
            foreach (var l in Lines) { TsReadAlong.Of(l)?.Detach(); l.RemoveFromHierarchy(); }
            Lines.Clear();
            LitLine = -1;
            if (cues == null) return;
            foreach (var cue in cues)
            {
                float start = cue.Start;
                var line = new TsText(cue.Text, "body") { name = "line-" + (Lines.Count + 1) };
                line.AddToClassList(Block + "__line");
                line.RegisterCallback<ClickEvent>(_ => LineTapped?.Invoke(start));
                Transcript.Add(line);
                Lines.Add(line);
            }
        }

        // The lines said so far (md-04): the chapter's lines up to `last` show, the later ones wait (-1: none yet)
        public void ShowLinesTo(int last)
        {
            for (int i = 0; i < Lines.Count; i++) Lines[i].style.display = i <= last ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // Light line `index` (-1: none): the read-along lights it whole on its band (md-04)
        public void LightLine(int index)
        {
            if (index != LitLine)
            {
                if (LitLine >= 0 && LitLine < Lines.Count)
                {
                    Lines[LitLine].RemoveFromClassList(Block + "__line--lit");
                    TsReadAlong.Of(Lines[LitLine])?.Clear();
                }
                LitLine = index;
                if (index >= 0 && index < Lines.Count)
                {
                    Lines[index].AddToClassList(Block + "__line--lit");
                    _follow = true;
                }
            }
            if (index < 0 || index >= Lines.Count) return;
            // - the lit line in sight (md-04): once per new line, when laid out, the panel follows it down if it falls under the fold
            var lit = Lines[index];
            float bottom = lit.worldBound.yMax, fold = Scroll.contentViewport.worldBound.yMax;
            if (_follow && lit.panel != null && !float.IsNaN(bottom) && lit.layout.height > 0f)
            {
                _follow = false;
                if (bottom > fold) Scroll.scrollOffset += new Vector2(0f, bottom - fold);
            }
            var along = TsReadAlong.On(Lines[index]);
            if (along == null) return;
            along.Mode = ReadAlongBandRule.Mode.Sentence;
            int count = Mathf.Max(1, (Lines[index].Words ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length);
            // - md-04: the line being said lit whole, on its band (the head at its end)
            along.Pose(count);
        }

        // Watch it come alive \u00b7 N (md-08; MD-138, 154): one row per animation over the item -- its thumb, its name, its line
        // (0:20 \u00b7 loops), its words when expanded; the playing row marked (Chosen), its progress under it, pause in the accent
        public void ShowAnimations(IReadOnlyList<(string Name, string Line, string About, Texture2D Thumb)> rows)
        {
            foreach (var r in AnimationRows) r.RemoveFromHierarchy();
            AnimationRows.Clear();
            Animations.style.display = rows != null && rows.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (rows == null) return;
            AnimationsTitle.Words = string.Format(AppWords.Get("md_invite_comes_alive"), rows.Count);
            for (int i = 0; i < rows.Count; i++)
            {
                int index = i;
                var row = new TsListRow(rows[i].Name, rows[i].Line) { name = "anim-" + (i + 1), About = rows[i].About };
                row.AddToClassList(Block + "__anim");
                if (rows[i].Thumb != null) row.Picture = rows[i].Thumb;
                row.Tapped += () => AnimationTapped?.Invoke(index);
                Animations.Add(row);
                AnimationRows.Add(row);
            }
        }

        // The playing row (-1 none) and how far it played; `play` = its key's tap, `expand` = its chevron's
        public void MarkAnimation(int playing, float progress, bool paused, Action<int> play, Action<int> expand)
        {
            for (int i = 0; i < AnimationRows.Count; i++)
            {
                var row = AnimationRows[i];
                bool on = i == playing;
                row.Progress = on ? progress : -1f;
                int index = i;
                var end = row.Trailing;
                if (end == null)
                {
                    end = new VisualElement { name = "end" };
                    end.AddToClassList(Block + "__anim-end");
                    end.Add(new TsIconButton("animate", "glass", "m", () => play?.Invoke(index)) { name = "anim-play" });
                    if (row.About != "") end.Add(new TsChevron(TsChevron.Down, TsChevron.Secondary, () => expand?.Invoke(index)) { name = "anim-expand" });
                    row.Trailing = end;
                }
                var key = end.Q<TsIconButton>("anim-play");
                key.Kind = on ? "main" : "glass";
                key.Icon = on && !paused ? "pause" : "animate";
                var chevron = end.Q<TsChevron>("anim-expand");
                if (chevron != null) chevron.Direction = row.Expanded ? TsChevron.Up : TsChevron.Down;
            }
        }

        // Scroll to Watch it come alive over `ms` (MD-153: a 300 ms ease; 0 = at once)
        public void RevealAnimations(long ms)
        {
            if (Animations.style.display == DisplayStyle.None) return;
            float to = Animations.layout.y;
            if (float.IsNaN(to)) return;
            float from = Scroll.scrollOffset.y;
            if (ms <= 0) { Scroll.scrollOffset = new Vector2(0f, to); return; }
            double start = Time.realtimeSinceStartupAsDouble;
            IVisualElementScheduledItem item = null;
            item = Scroll.schedule.Execute(() =>
            {
                float t = Mathf.Clamp01((float)((Time.realtimeSinceStartupAsDouble - start) * 1000.0 / ms));
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                Scroll.scrollOffset = new Vector2(0f, Mathf.Lerp(from, to, eased));
                if (t >= 1f) item.Pause();
            }).Every(16);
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

        // A 360's point crops its thumb round its direction on the picture (MediaPointRule.UvOf); the rest their box
        private static Rect BoxOf(MediaPoint point, MediaPointRule.Home home)
        {
            if (MediaPointRule.Where(point, home) != MediaPointRule.Place.Direction) return MediaPointRule.RectOf(point);
            var uv = MediaPointRule.UvOf(point.yaw, point.pitch);
            float w = ThumbShare / EquirectAspect, h = ThumbShare;
            return new Rect(Mathf.Clamp(uv.x - w / 2f, 0f, 1f - w), Mathf.Clamp(uv.y - h / 2f, 0f, 1f - h), w, h);
        }

        // A 360 point's thumb: this share of the picture's height round its direction, square on the 2:1 picture
        private const float ThumbShare = 0.25f, EquirectAspect = 2f;

        private VisualElement Row(MediaPoint point, int index, Texture2D picture, Rect box)
        {
            var row = new VisualElement();
            row.AddToClassList(Block + "__entry");
            row.Add(new TsPointMarker(index + 1) { pickingMode = PickingMode.Ignore });
            row.Add(Thumb(picture, box));
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__entry-words");
            words.Add(new TsText(PlaceText.Visitor.Of(point.name), "heading") { pickingMode = PickingMode.Ignore });
            words.Add(new TsText(PlaceText.Visitor.Of(point.text), "caption") { pickingMode = PickingMode.Ignore });
            row.Add(words);
            row.Add(new TsChevron(TsChevron.Down, TsChevron.Secondary) { pickingMode = PickingMode.Ignore });
            return row;
        }

        private VisualElement Raised(MediaPoint point, int index, int count, Texture2D picture, Func<string, (string Tag, string Words, Texture2D Thumb)> link, Rect box)
        {
            var card = new TsPanel("solid");
            card.AddToClassList(Block + "__raised");
            var head = new VisualElement { pickingMode = PickingMode.Ignore };
            head.AddToClassList(Block + "__raised-head");
            head.Add(new TsPointMarker(index + 1) { Chosen = true, pickingMode = PickingMode.Ignore });
            head.Add(Thumb(picture, box));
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
            // - md-04: the kit's glass panel (the wall shows through, its edge drawn); the record's picture as its thumb, none without one
            var card = new TsPanel("glass") { name = "invite-" + id };
            card.AddToClassList(Block + "__invite");
            var thumb = new VisualElement { name = "thumb", pickingMode = PickingMode.Ignore };
            thumb.AddToClassList(Block + "__invite-thumb");
            TsMediaFrame.Thumb(thumb, "m", false);
            if (picture != null) thumb.style.backgroundImage = picture;
            else thumb.style.display = DisplayStyle.None;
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
            TsMediaFrame.Thumb(thumb, "round");
            if (picture == null || box.width <= 0f || box.height <= 0f) return thumb;
            thumb.style.backgroundImage = picture;
            thumb.style.backgroundSize = new BackgroundSize(Length.Percent(100f / box.width), Length.Percent(100f / box.height));
            thumb.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Left, Length.Percent(box.width >= 1f ? 0f : box.x / (1f - box.width) * 100f));
            thumb.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, Length.Percent(box.height >= 1f ? 0f : box.y / (1f - box.height) * 100f));
            return thumb;
        }
    }
}
