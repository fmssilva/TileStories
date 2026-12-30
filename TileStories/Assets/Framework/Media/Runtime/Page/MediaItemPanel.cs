// The Media item page's panel words, put in the kit's item panel.
// The first line, group, heading, a 3D's part or stop, chapter, caption, credit, About, the points (the kit's TsPointList), the parts,
// the transcript, the animations (the kit's TsPlayList), the invitations, Coming soon. The panel, its drag and stops are TsItemPage's.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Media
{
    public sealed class MediaItemPanel
    {
        public TsItemPanel Panel { get; }
        public TsPanel Root => Panel.Root;
        public TsScroll Scroll => Panel.Scroll;
        public TsText FirstLine { get; }
        public TsText Group { get; }
        public TsText Heading { get; }
        public TsText Caption { get; }
        public TsPointMarker CaptionPoint { get; }
        public VisualElement CreditRow { get; }
        public TsText Credit { get; }
        public VisualElement About { get; }
        public TsPointList Points { get; }
        public TsText PointsTitle => Points.Title;
        public List<VisualElement> Entries => Points.Entries;
        public VisualElement Invites { get; }
        public TsEmptyState Soon { get; private set; }
        public TsText Chapter { get; }
        public VisualElement Transcript { get; }
        public TsText TranscriptTitle { get; }
        public TsText TranscriptHeading { get; }
        public List<TsText> Lines { get; } = new();
        public int LitLine { get; private set; } = -1;
        public TsPlayList Animations { get; }
        public List<TsListRow> AnimationRows => Animations.Rows;
        public VisualElement Feature { get; }
        public VisualElement PartsList { get; }
        public List<TsListRow> PartRows { get; } = new();
        public bool Headline { get; set; }

        public event Action<string> EntryTapped;
        public event Action<string> Invited;
        public event Action<string> LinkTapped;
        public event Action<float> LineTapped;
        public event Action<int> AnimationTapped;
        public event Action<string> PartOpened;
        public event Action<string> PartTapped;
        public event Action<int> StopStepped;

        private string _caption = "", _title = "", _chapterTitle = "";
        private bool _follow;
        private readonly VisualElement _captionRow;

        public MediaItemPanel() : this(new TsItemPanel(), new TsPointList(), new TsPlayList()) { }

        public MediaItemPanel(TsItemPanel panel, TsPointList points, TsPlayList animations)
        {
            Panel = panel;
            Points = points;
            Animations = animations;
            FirstLine = Text("first-line", "caption", TsItemPanel.FirstClass);
            Group = Text("group", "eyebrow", null);
            Heading = Text("heading", "title", TsItemPanel.HeadingClass);
            Feature = new VisualElement { name = "feature" };
            Feature.AddToClassList(TsItemPanel.FeatureClass);
            Feature.style.display = DisplayStyle.None;
            Scroll.Add(Feature);
            Chapter = Text("chapter", "eyebrow", TsItemPanel.ChapterClass);
            Scroll.Insert(Scroll.IndexOf(Heading), Chapter);
            Caption = new TsText("", "body") { name = "caption", pickingMode = PickingMode.Ignore };
            CaptionPoint = new TsPointMarker(1) { name = "caption-point", pickingMode = PickingMode.Ignore };
            CaptionPoint.style.display = DisplayStyle.None;
            CaptionPoint.RegisterCallback<GeometryChangedEvent>(_ => IndentCaption());
            _captionRow = TsItemPanel.LeadRow(Caption, CaptionPoint);
            Scroll.Add(_captionRow);
            Credit = new TsText("", "caption") { name = "credit", pickingMode = PickingMode.Ignore, Lead = true };
            CreditRow = TsItemPanel.InfoRow(Credit);
            CreditRow.name = "credit-row";
            Scroll.Add(CreditRow);
            About = new VisualElement { name = "about" };
            About.style.display = DisplayStyle.None;
            Scroll.Add(About);
            Points.EntryTapped += a => EntryTapped?.Invoke(a);
            Points.LinkTapped += o => LinkTapped?.Invoke(o);
            Scroll.Add(Points);
            PartsList = TsItemPanel.Section("parts");
            PartsList.style.display = DisplayStyle.None;
            Scroll.Add(PartsList);
            Transcript = TsItemPanel.Section("transcript");
            TranscriptTitle = new TsText("", "eyebrow") { name = "transcript-title", pickingMode = PickingMode.Ignore };
            Transcript.Add(TranscriptTitle);
            TranscriptHeading = new TsText("", "heading") { name = "transcript-heading", pickingMode = PickingMode.Ignore };
            TranscriptHeading.AddToClassList(TsItemPanel.HeadingClass);
            Transcript.Add(TranscriptHeading);
            Transcript.style.display = DisplayStyle.None;
            Scroll.Add(Transcript);
            Animations.Played += i => AnimationTapped?.Invoke(i);
            Scroll.Add(Animations);
            Invites = TsItemPanel.Section("invites");
            Scroll.Add(Invites);
        }

        public void ShowWords(MediaRecord record, string firstLine)
        {
            FirstLine.text = firstLine ?? "";
            FirstLine.style.display = string.IsNullOrEmpty(firstLine) ? DisplayStyle.None : DisplayStyle.Flex;
            _caption = PlaceText.Visitor.Of(record?.caption);
            if (Headline)
            {
                (_title, _caption) = HeadlineRule.Split(_caption, record?.name);
                Words(Heading, _chapterTitle != "" ? _chapterTitle : _title);
            }
            Words(Caption, _caption);
            IndentCaption();
            Words(Credit, PlaceText.Visitor.Of(record?.credit));
            CreditRow.style.display = Credit.style.display;
        }

        public void ShowGroup(string words) => Words(Group, words);

        public void ShowHeading(string words) => Words(Heading, words);

        private void IndentCaption()
        {
            bool point = CaptionPoint.style.display != DisplayStyle.None && _caption != "";
            var disc = CaptionPoint.Q(className: TsPointMarker.Block + "__disc");
            float width = CaptionPoint.resolvedStyle.width, face = disc != null ? disc.resolvedStyle.width : width, gap = CaptionPoint.resolvedStyle.marginRight;
            bool sized = face > 0f && !float.IsNaN(face) && width > 0f && !float.IsNaN(width);
            Caption.Words = point && sized ? "<space=" + Mathf.Round(face + gap) + "px>" + _caption : _caption;
            if (sized) CaptionPoint.style.left = -Mathf.Round((width - face) / 2f);
            if (!point || Caption.panel == null) return;
            float line = Caption.MeasureTextSize("X", 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).y;
            if (line > 0f) CaptionPoint.style.top = Mathf.Round((line - CaptionPoint.resolvedStyle.height) / 2f);
        }

        public void ShowPoints(MediaRecord record, string chosen, IReadOnlyList<string> open, Texture2D picture,
            Func<string, (string Tag, string Words, Texture2D Thumb)> link, bool listed = true)
        {
            var all = MediaPointRule.All(record);
            CaptionPoint.style.display = all.Count > 0 && !listed ? DisplayStyle.Flex : DisplayStyle.None;
            IndentCaption();
            var entries = new List<TsPointList.Entry>();
            foreach (var (point, home) in all)
            {
                string address = MediaPointRule.PrefixOf(home) + ":" + point.id;
                bool opened = address == chosen || (open != null && System.Linq.Enumerable.Contains(open, address));
                var entry = new TsPointList.Entry
                {
                    Address = address, Name = PlaceText.Visitor.Of(point.name), Text = PlaceText.Visitor.Of(point.text), Box = BoxOf(point, home),
                    Open = opened, Chosen = address == chosen,
                };
                if (opened && link != null && !string.IsNullOrEmpty(point.opens))
                {
                    var (tag, words, thumb) = link(point.opens);
                    entry.Opens = point.opens;
                    entry.LinkTag = tag;
                    entry.LinkWords = words;
                    entry.LinkThumb = thumb;
                }
                entries.Add(entry);
            }
            Points.Show(string.Format(AppWords.Get("md_in_this_picture"), all.Count), entries, picture, listed);
        }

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
                Feature.Add(new TsButton(AppWords.Get("md_part_opens"), clicked: () => PartOpened?.Invoke(opens)) { Act = TsButton.SecondaryAct, name = "part-opens", Icon = TsIcons.TurnModel });
        }

        public void ShowStop(int index, int count, string text)
        {
            Feature.Clear();
            Feature.style.display = index < 0 ? DisplayStyle.None : DisplayStyle.Flex;
            if (index < 0) return;
            var eyebrow = new TsText(string.Format(AppWords.Get("md_stop_of"), index + 1, count), "eyebrow") { name = "stop-eyebrow", pickingMode = PickingMode.Ignore };
            Feature.Add(TsItemPanel.StopHead(
                new TsChevron(TsChevron.Left, TsChevron.Secondary, () => StopStepped?.Invoke(-1)) { name = "stop-previous", tooltip = AppWords.Get("md_stop_previous") },
                eyebrow,
                new TsChevron(TsChevron.Right, TsChevron.Secondary, () => StopStepped?.Invoke(1)) { name = "stop-next", tooltip = AppWords.Get("md_stop_next") }));
            if (!string.IsNullOrEmpty(text)) Feature.Add(new TsText(text, "body") { name = "stop-text", pickingMode = PickingMode.Ignore });
        }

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
                var row = new TsListRow(PlaceText.Visitor.Of(part.name)) { name = "part-row-" + (i + 1), Chosen = id == chosen, Trailing = new TsIcon { Key = TsIcons.Search } };
                row.Insert(0, new TsPointMarker(i + 1) { Chosen = id == chosen, pickingMode = PickingMode.Ignore });
                row.Tapped += () => PartTapped?.Invoke(id);
                PartRows.Add(row);
                PartsList.Add(row);
            }
        }

        public void ShowInvites(IReadOnlyList<InviteBlocksRule.Invite> invites, Texture2D picture)
        {
            Invites.Clear();
            foreach (var invite in invites)
            {
                if (invite.Id == InviteBlocksRule.ComesAlive)
                {
                    Invites.Add(new TsText(string.Format(AppWords.Get("md_invite_comes_alive"), invite.Count), "eyebrow") { name = "invite-" + invite.Id });
                    continue;
                }
                bool tiles = invite.Id == InviteBlocksRule.OnItsTiles;
                Invites.Add(Card(invite.Id, picture, AppWords.Get(tiles ? "md_invite_on_its_tiles" : "md_invite_make_it_yours"),
                    AppWords.Get(tiles ? "md_invite_on_its_tiles_line" : "md_invite_make_it_yours_line"), tiles ? TsIcons.OnTheWall : TsIcons.Compose, tiles));
            }
        }

        public TsEmptyState ShowSoon(string title, string line)
        {
            FirstLine.style.display = DisplayStyle.None;
            Caption.style.display = CreditRow.style.display = Points.style.display = Invites.style.display = DisplayStyle.None;
            Soon = new TsEmptyState(title, line) { name = "soon" };
            Scroll.Add(Soon);
            return Soon;
        }

        public void ShowChapter(string eyebrow, string title = "")
        {
            Words(Chapter, eyebrow);
            _chapterTitle = title ?? "";
            if (Headline) Words(Heading, _chapterTitle != "" ? _chapterTitle : _title);
        }

        public void ShowTranscript(bool on, string title, string heading, IReadOnlyList<VttRule.Cue> cues)
        {
            bool shown = on && cues != null && cues.Count > 0;
            Transcript.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (shown) Scroll.Add(CreditRow);
            else Scroll.Insert(Scroll.IndexOf(_captionRow) + 1, CreditRow);
            TranscriptTitle.Words = title ?? "";
            Words(TranscriptHeading, heading);
            foreach (var l in Lines) { TsReadAlong.Of(l)?.Detach(); l.RemoveFromHierarchy(); }
            Lines.Clear();
            LitLine = -1;
            if (cues == null) return;
            foreach (var cue in cues)
            {
                float start = cue.Start;
                var line = new TsText(cue.Text, "body") { name = "line-" + (Lines.Count + 1), Quiet = true };
                line.AddToClassList(TsItemPanel.LineClass);
                TsTap.Hook(line, () => LineTapped?.Invoke(start));
                Transcript.Add(line);
                Lines.Add(line);
            }
        }

        public void ShowLinesTo(int last)
        {
            for (int i = 0; i < Lines.Count; i++) Lines[i].style.display = i <= last ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void LightLine(int index)
        {
            if (index != LitLine)
            {
                if (LitLine >= 0 && LitLine < Lines.Count)
                {
                    Lines[LitLine].RemoveFromClassList(TsItemPanel.LitClass);
                    Lines[LitLine].Quiet = true;
                    TsReadAlong.Of(Lines[LitLine])?.Clear();
                }
                LitLine = index;
                if (index >= 0 && index < Lines.Count)
                {
                    Lines[index].AddToClassList(TsItemPanel.LitClass);
                    Lines[index].Quiet = false;
                    _follow = true;
                }
            }
            if (index < 0 || index >= Lines.Count) return;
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
            along.Pose(count);
        }

        public void ShowAnimations(IReadOnlyList<(string Name, string Line, string About, Texture2D Thumb)> rows)
        {
            var entries = new List<TsPlayList.Entry>();
            if (rows != null) foreach (var r in rows) entries.Add(new TsPlayList.Entry(r.Name, r.Line, r.About, r.Thumb));
            Animations.Show(string.Format(AppWords.Get("md_invite_comes_alive"), entries.Count), entries);
        }

        public void MarkAnimation(int playing, float progress, bool paused) => Animations.Mark(playing, progress, paused);

        private TsText Text(string name, string role, string cls)
        {
            var t = new TsText("", role) { name = name, pickingMode = PickingMode.Ignore };
            if (cls != null) t.AddToClassList(cls);
            t.style.display = DisplayStyle.None;
            Scroll.Add(t);
            return t;
        }

        private static void Words(TsText t, string words)
        {
            t.Words = words ?? "";
            t.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private static Rect BoxOf(MediaPoint point, MediaPointRule.Home home)
        {
            if (MediaPointRule.Where(point, home) != MediaPointRule.Place.Direction) return MediaPointRule.RectOf(point);
            var uv = MediaPointRule.UvOf(point.yaw, point.pitch);
            float w = ThumbShare / EquirectAspect, h = ThumbShare;
            return new Rect(Mathf.Clamp(uv.x - w / 2f, 0f, 1f - w), Mathf.Clamp(uv.y - h / 2f, 0f, 1f - h), w, h);
        }

        private const float ThumbShare = 0.25f, EquirectAspect = 2f;

        private VisualElement Card(string id, Texture2D picture, string eyebrow, string line, string icon, bool cta)
        {
            var thumb = new VisualElement { name = "thumb", pickingMode = PickingMode.Ignore };
            TsMediaFrame.Thumb(thumb, "m", false);
            if (picture != null) TsMediaFrame.Show(thumb, picture);
            else thumb.style.display = DisplayStyle.None;
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.Add(new TsText(eyebrow, "eyebrow") { pickingMode = PickingMode.Ignore });
            words.Add(new TsText(line, "body") { pickingMode = PickingMode.Ignore });
            return TsItemPanel.Card("invite-" + id, thumb, words, new TsIconButton(icon, clicked: () => Invited?.Invoke(id)) { Lead = true, Cta = cta });
        }
    }
}
