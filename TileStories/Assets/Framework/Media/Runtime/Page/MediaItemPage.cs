using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;
using Stop = TileStories.Services.SheetStopRule.Stop;

namespace TileStories.Media
{
    // The Media item page (md-09, 12, 07, 16, 17, 23; MD-475..489, 529, 553, 569), drawn on the app's PageView, one per open item:
    //   - head: the page's head (PageTopBar, M discs, MD-577) on a top Panel bar (gradient): ✕, the item's name over the app's path (or,
    //     with no path, its kind and date, NB-95), the On the wall disc, ‹;
    //   - plate (glass): the piece -- the picture by ItemFrameRule with its points, the then and now, a 3D (ModelPiece), a 360 (PanoramaPiece) or Coming soon -- its kind row
    //     (KindCommandsRule: See through and its ruler, Slide ‖ Fade) and the base bar's four slots right-aligned (CommonSlotsRule,
    //     On the wall the CTA; Animate, Compose and On the wall play their animated glyph, MD-626);
    //   - panel (MediaItemPanel) and the Item bar (TsItemBar: the open list's thumbs, then and now marked by its icon, the Guide's face
    //     dressed by the host; a swipe or a thumb opens the next item through MediaService);
    //   - Full (MD-72): the picture over the whole page, the commands in one glass row; after FullViewRule's seconds only ⌃ stays.
    // Reads and writes the level's MediaItemState (never a copy). Plain C#: everything goes into the view's page area.
    public sealed class MediaItemPage
    {
        public const string Block = "md-page";
        private static readonly CustomStyleProperty<float> TallestToken = new("--md-stage-tallest");

        public MediaRecord Record { get; }
        public MediaItemState State { get; }
        public PageView View { get; }
        public TsPanelBar Head { get; }
        public Label HeadLine { get; }
        public VisualElement Column { get; }
        public TsPanel Plate { get; }
        public VisualElement Stage { get; }
        public VisualElement Commands { get; }
        public VisualElement KindRow { get; }
        public VisualElement BaseBar { get; }
        public List<TsIconButton> Slots { get; } = new();
        public MediaItemPanel Panel { get; }
        public TsItemBar ItemBar { get; }
        public TsChevron FullUp { get; }
        public PicturePiece Picture { get; private set; }
        public ThenNowPiece ThenNow { get; private set; }
        public ComingSoonPiece Soon { get; private set; }
        public SeeThroughRuler SeeThrough { get; private set; }
        public TsSegmented SlideFade { get; private set; }
        public bool IsFull => State.FullShownAt >= 0f;
        public bool Bare { get; private set; }
        public IReadOnlyList<MediaRecord> List { get; }
        public VideoPiece Video { get; private set; }
        public AudioPiece Audio { get; private set; }
        public AnimationOverlay Animation { get; private set; }
        public ItemPlayback Playback { get; private set; }
        public TsSegmentBar TimeBar { get; private set; }
        public Dictionary<string, VisualElement> Keys { get; private set; } = new();
        public bool WordsOn { get; private set; } = true;
        public IReadOnlyList<MediaRecord> Animations => _animations;
        public int AnimationPlaying { get; private set; } = -1;
        public ModelPiece Model { get; private set; }
        public TsButton PartsKey { get; private set; }
        public TsButton TourKey { get; private set; }
        public PanoramaPiece Panorama { get; private set; }
        public TsIconButton TurnKey { get; private set; }

        private readonly MediaService _media;
        private readonly TimeRule _time;
        private readonly IVisualElementScheduledItem _clock;
        private float _lastTick;
        private readonly ICardAudio _audioOwner;
        private readonly ICardVideo _videoOwner;
        private readonly ICardPreview _preview;
        private IReadOnlyList<VttRule.Cue> _cues = new List<VttRule.Cue>();
        private List<SegmentBarRule.Segment> _segments = new();
        private List<MediaRecord> _animations = new();
        private VideoTrack _loop;
        private int _chapterShown = -2;
        private string _touchedName = "";
        private float _touchedAt = -1f, _touchedX;

        // `audio`, `video`: the session's owners a video or audio item plays through (null: its keys show, nothing plays); `preview`: the
        // one 3D/360 owner a model draws through (null: the stage stays empty)
        public MediaItemPage(MediaService media, MediaRecord record, MediaItemState state, PageView view, TimeRule time, ICardAudio audio = null,
            ICardVideo video = null, ICardPreview preview = null)
        {
            _preview = preview;
            _media = media;
            _time = time;
            _audioOwner = audio;
            _videoOwner = video;
            FloatingVideo.Current?.Close(false);
            Record = record;
            State = state ?? new MediaItemState();
            View = view;
            List = (media?.State.List ?? new List<string>()).Select(Find).Where(r => r != null).ToList();
            view.Root.AddToClassList(Block);
            Head = view.Bar.parent as TsPanelBar ?? Wrap(view);
            view.Bar.SetDiscs("m");
            view.Bar.SetNames(AppWords.Get("md_close"), AppWords.Get("md_back"));
            view.Bar.Where.style.display = DisplayStyle.Flex;
            view.Bar.Where.tooltip = AppWords.Get("md_slot_on_the_wall");
            view.Bar.SetTitle(Name(record));
            HeadLine = view.Bar.Head.Q<Label>("md-page-line") ?? Line(view);
            HeadLine.text = LineOf();

            Column = Part(view.Page, "column");
            Plate = new TsPanel("glass") { name = "plate" };
            Plate.AddToClassList(Block + "__plate");
            Column.Add(Plate);
            Stage = Part(Plate, "stage");
            Stage.RegisterCallback<PointerDownEvent>(_ => Touched(), TrickleDown.TrickleDown);
            Commands = Part(Plate, "commands");
            KindRow = Part(Commands, "kinds");
            Part(Commands, "rule").pickingMode = PickingMode.Ignore;
            BaseBar = Part(Commands, "base");
            Panel = new MediaItemPanel();
            Column.Add(Panel.Root);
            Panel.LinkTapped += opens => _media?.Follow(opens, Here());
            ItemBar = new TsItemBar { name = "item-bar" };
            ItemBar.AddToClassList(Block + "__itembar");
            Column.Add(ItemBar);
            FullUp = new TsChevron(TsChevron.Up, TsChevron.Primary, Touched) { name = "full-up", tooltip = AppWords.Get("md_show_controls") };
            FullUp.AddToClassList(Block + "__full-up");
            view.Page.Add(FullUp);

            Draw();
            Stage.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            // - the stage's tallest comes with the page's style, which may resolve after the stage's first size
            view.Page.RegisterCallback<CustomStyleResolvedEvent>(Restyled);
            _lastTick = Time.realtimeSinceStartup;
            _clock = view.Page.schedule.Execute(Tick).Every(100);
            view.WhenPageLeaves(Leave);
        }

        // The item's name: the author's name, else its file's, else its id (MediaShowTargets.ItemName)
        public static string Name(MediaRecord r) => r == null ? "" : MediaShowTargets.ItemName(r);

        // «Photo · 1662»: the kind word, then the date (MediaWhenRule.HeadDate)
        public static string FirstLine(MediaRecord r, TimeRule time, IReadOnlyList<MediaRecord> records)
        {
            if (r == null) return "";
            string kind = AppWords.Get("md_kind_" + MediaKindsRule.KindOf(r));
            string date = MediaWhenRule.HeadDate(r, time, records);
            return date == "" ? kind : string.Format(AppWords.Get("md_line"), kind, date);
        }

        private void Draw()
        {
            if (Record == null || _media?.State.Missing != null) { DrawSoon(); DrawItemBar(); return; }
            var kind = MediaKindsRule.KindOf(Record);
            if (kind == MediaKindsRule.ThenNow) DrawThenNow();
            else if (kind == MediaRecordKinds.Video || kind == MediaRecordKinds.Audio) DrawTime(kind);
            else if (kind == MediaRecordKinds.Model) DrawModel();
            else if (kind == MediaRecordKinds.Panorama) DrawPanorama();
            else DrawPicture();
            DrawKinds();
            DrawSlots();
            Panel.UseStop(State.PanelStop ?? Stop.Half);
            Panel.ShowWords(Record, "");
            Panel.ShowPoints(Record, State.Point, PointsPicture, Link, PointsListed);
            if (Panorama != null) { Panel.ShowGroup(GroupLine()); Panel.ShowHeading(Name(Record)); }
            Panel.ShowInvites(InviteBlocksRule.Of(Record, CommonSlotsRule.AnimationsOver(_media?.Records ?? new List<MediaRecord>(), Record), true,
                _media?.Settings.item.invitations ?? ""), Picture?.Picture ?? ThenNow?.ThenPicture ?? Load(PosterOf(Record)));
            Panel.EntryTapped += address => Apply(PointTapRule.EntryTap(Record, address, State.PanelStop, State.StopBeforePoint));
            if (Model != null) ShowPartsList();
            Panel.StopChosen += stop => State.PanelStop = stop;
            DrawAnimations();
            DrawItemBar();
            ShowFull();
            View.Page.schedule.Execute(ShowLines);
        }

        private void DrawPicture()
        {
            Picture = new PicturePiece(Load(Record.file), Record);
            Picture.PointTapped += address => Apply(PointTapRule.Tap(Record, State.Point, address, State.PanelStop, State.StopBeforePoint,
                _media?.Settings.item.point_label ?? ""));
            Picture.Root.RegisterCallback<ClickEvent>(_ => SeeThrough?.PieceTapped());
            Picture.Choose(State.Point);
            Stage.Add(Picture.Root);
        }

        // A 3D (md-05, MD-252): the model on the stage glass (1.2.12 3D stage), drawn by the one preview owner; a part or a tour stop
        // in the panel; the item bar never takes a drag on the stage (PreviewSurface stops it, MD-132)
        private void DrawModel()
        {
            Model = new ModelPiece(_preview, Record, _media?.Settings.item.stage_3d ?? "", PlaceText.Visitor);
            Plate.Kind = "stage";
            Plate.AddToClassList(Block + "__plate--model");
            Model.PartChosen += ShowPart;
            Model.StopShown += ShowStop;
            Panel.PartTapped += id =>
            {
                if (!Model.PartsOn) UseParts(true);
                Model.Choose(id == Model.ChosenPart ? "" : id);
            };
            Panel.PartOpened += opens => _media?.Follow(opens, _media.Line?.Address ?? "");
            Panel.StopStepped += step => Model.Tour(ModelTourRule.Next(Model.Stops.Count, Model.Stop, step));
            Model.PointTapped += TapPoint;
            Model.ChoosePoint(State.Point);
            Stage.Add(Model.Root);
        }

        // A 360 (md-06, MD-14): the view in its window over the stage glass; a point = its text in the panel, a path point = the other
        // view of the group (the page moves to it); Turn with the phone in the kind row; Step in = Full of the same page
        private void DrawPanorama()
        {
            Panorama = new PanoramaPiece(_preview, Record, _media?.Set, Find, PlaceText.Visitor);
            Plate.Kind = "stage";
            Plate.AddToClassList(Block + "__plate--pano");
            Panorama.PointTapped += TapPoint;
            Panorama.PathTapped += id => _media?.Go(id);
            Panorama.Choose(State.Point);
            Stage.Add(Panorama.Root);
        }

        private void TapPoint(string address) =>
            Apply(PointTapRule.Tap(Record, State.Point, address, State.PanelStop, State.StopBeforePoint, _media?.Settings.item.point_label ?? ""));

        // «Upper floor · 1 of 5» (PanoramaGroupRule.Label; "" when the view has no group)
        private string GroupLine()
        {
            var label = PanoramaGroupRule.Label(_media?.Set, Record);
            return label == null ? "" : string.Format(AppWords.Get("md_group_of"), label.Value.Group, label.Value.N, label.Value.Count);
        }

        // «On the model» lists the parts while Parts is on (Q-D: never at the panel's resting Half)
        private void ShowPartsList() => Panel.ShowParts(Model.PartsOn ? Model.Parts : new List<MediaPart>(), Model.ChosenPart);

        // The picture a point's row crops its thumb from: the picture's, or a 360's own
        private Texture2D PointsPicture => Picture?.Picture ?? (Panorama != null ? Load(Record.file) : null);

        private void UseGyro()
        {
            Panorama.UseGyro(!Panorama.GyroOn);
            if (TurnKey != null) TurnKey.Strong = Panorama.GyroOn;
        }

        private void UseParts(bool on)
        {
            if (on && Model.Stop >= 0) Model.Tour(-1);
            Model.UseParts(on);
            if (PartsKey != null) PartsKey.Selected = on;
            if (!on) ShowPart(null);
            ShowPartsList();
        }

        private void ToggleTour()
        {
            if (Model.Stop >= 0) { Model.Tour(-1); return; }
            if (Model.PartsOn) UseParts(false);
            Model.Tour(0);
        }

        private void ShowPart(MediaPart part)
        {
            if (Model == null || Model.Stop >= 0) return;
            string when = part != null && part.when != null && part.when.Count > 0 ? part.when[0].from ?? "" : "";
            Panel.ShowPart(part, when, part == null ? "" : PartsOverlayRule.Opens(part));
            ShowPartsList();
            if (part != null) { State.PanelStop = Stop.Half; Panel.UseStop(Stop.Half); Panel.Scroll.scrollOffset = Vector2.zero; }
        }

        private void ShowStop(int index)
        {
            if (TourKey != null) TourKey.Selected = index >= 0;
            Panel.ShowStop(index, Model.Stops.Count, index >= 0 ? Model.Stops[index].Text : "");
            if (index >= 0) { Panel.UseStop(Stop.Half); Panel.Scroll.scrollOffset = Vector2.zero; }
        }

        // A video or an audio (md-03, 04): its piece, the time bar under the frame, the kind row of TimeRows, the panel's chapter line
        // and transcript; it plays through the card's owners (ItemPlayback), so leaving it playing hands the sound to the Mini (MD-274)
        private void DrawTime(string kind)
        {
            var vtt = string.IsNullOrEmpty(Record.transcript) ? null : View.Media?.Load<TextAsset>(Record.transcript);
            _cues = vtt != null ? VttRule.Parse(vtt.text) : new List<VttRule.Cue>();
            Playback = new ItemPlayback(Record, _audioOwner, _videoOwner);
            Playback.Changed += ShowTime;
            if (kind == MediaRecordKinds.Video)
            {
                Video = new VideoPiece(Load(PosterOf(Record)), _cues, (_media?.Settings.item.captions ?? MediaKitDefaults.On) != MediaKitDefaults.Off);
                Stage.Add(Video.Root);
            }
            else
            {
                Audio = new AudioPiece(Record, Load);
                Stage.Add(Audio.Root);
                if (Audio.LoopClip != "" && _videoOwner != null) _videoOwner.PlayLoop(_loop = new VideoTrack(ItemPlayback.PoiOf(Record), Audio.LoopClip, "", true));
            }
            TimeBar = new TsSegmentBar { name = "time-bar" };
            TimeBar.AddToClassList(Block + "__timebar");
            Plate.Insert(Plate.IndexOf(Commands), TimeBar);
            TimeBar.Resized += _ => ShowTime();
            TimeBar.Touched += BarTouched;
            Panel.LineTapped += at => { Playback.Seek(at); ShowTime(); };
        }

        private void BarTouched(float x)
        {
            var (chapter, at) = SegmentBarRule.Hit(_segments, x, Playback.Length);
            if (chapter < 0) return;
            Playback.Seek(at);
            var touched = _segments.FirstOrDefault(s => s.Index == chapter);
            _touchedName = touched.Caption;
            _touchedX = touched.X + touched.Width / 2f;
            _touchedAt = Time.realtimeSinceStartup;
            ShowTime();
        }

        private void KeyTapped(string id)
        {
            switch (id)
            {
                case KindCommandsRule.Speed: Playback.NextSpeed(Speeds); break;
                case KindCommandsRule.Back10: Playback.Step(-ItemPlayback.Skip); break;
                case KindCommandsRule.Forward10: Playback.Step(ItemPlayback.Skip); break;
                case KindCommandsRule.Play:
                    Playback.Toggle();
                    if (Playback.Playing) Hold();
                    break;
                case KindCommandsRule.Captions: Video?.UseCaptions(!Video.CaptionsOn); break;
                case KindCommandsRule.Words:
                    WordsOn = !WordsOn;
                    _chapterShown = -2;
                    break;
            }
            ShowTime();
        }

        private string Speeds => _media?.Settings.item.speeds ?? MediaKitDefaults.Speeds;

        // The time kinds now: the bar, the keys, the piece, the panel's chapter line, transcript and lit line
        private void ShowTime() => ShowTime(0f);

        private void ShowTime(float dt)
        {
            if (Playback == null) return;
            float length = Playback.Length, now = Playback.Position;
            var chapters = ItemPlayback.ChaptersOf(Record, length);
            _segments = SegmentBarRule.Layout(chapters, length, TimeBar.Width, 3f, now);
            bool names = SegmentBarRule.NamesFit(_segments, TimeBar.Measure);
            TimeBar.Show(_segments.Select(g => new TsSegmentBar.Span(g.X, g.Width, g.Current, g.Fill, g.Caption)).ToList(), names);
            TimeBar.ShowKnob(TimeBar.Width > 0f && length > 0f ? SegmentBarRule.XAt(_segments, now) : -1f);
            bool touched = !names && _touchedName != "" && Time.realtimeSinceStartup - _touchedAt < SegmentBarRule.NameSeconds;
            TimeBar.ShowTouched(touched ? _touchedName : "", _touchedX);
            if (Keys.TryGetValue(KindCommandsRule.Play, out var play) && play is TsIconButton disc) disc.Icon = Playback.Playing ? "pause" : "play";
            if (Keys.TryGetValue(KindCommandsRule.Speed, out var speed) && speed is TsButton pill) pill.Words = AudioSpeedRule.Label(Playback.Speed);
            if (Keys.TryGetValue(KindCommandsRule.Captions, out var cc)) TimeRows.ShowOn(cc, Video != null && Video.CaptionsOn);
            if (Keys.TryGetValue(KindCommandsRule.Words, out var words)) TimeRows.ShowOn(words, WordsOn);
            Video?.Show(Playback.Frame, now);
            Audio?.Show(now, Playback.Playing, _loop != null && _videoOwner != null && _videoOwner.IsCurrent(_loop) && _videoOwner.HasFrame ? _videoOwner.Texture : null,
                ThemeController.Motion == MotionLevel.Reduced, dt);
            ShowChapter(chapters, now);
        }

        private void ShowChapter(IReadOnlyList<ChapterRule.Chapter> chapters, float now)
        {
            int at = ChapterRule.IndexAt(chapters, now);
            float start = at >= 0 ? chapters[at].Start : 0f;
            float end = at >= 0 && at + 1 < chapters.Count ? chapters[at + 1].Start : float.MaxValue;
            if (chapters.Count > 0 && at < 0) end = chapters[0].Start;
            bool transcript = Record.kind == MediaRecordKinds.Audio && WordsOn && _cues.Count > 0;
            if (at != _chapterShown)
            {
                _chapterShown = at;
                string name = at >= 0 ? chapters[at].Label : "";
                Panel.ShowChapter(at >= 0 && !transcript ? string.Format(AppWords.Get("md_chapter_of"), at + 1, chapters.Count, name) : "");
                string title = at >= 0 ? string.Format(AppWords.Get("md_transcript_chapter"), at + 1) : AppWords.Get("md_transcript");
                Panel.ShowTranscript(transcript, title, name, _cues.Where(c => c.Start >= start - 0.01f && c.Start < end).ToList());
            }
            if (!transcript) return;
            int lit = -1, said = -1;
            var lines = _cues.Where(c => c.Start >= start - 0.01f && c.Start < end).ToList();
            for (int i = 0; i < lines.Count; i++)
            {
                if (now >= lines[i].Start - 0.01f) said = i;
                if (now >= lines[i].Start && now < lines[i].End) lit = i;
            }
            Panel.ShowLinesTo(said);
            Panel.LightLine(lit);
        }

        // The sound plays on after the page: the Mini (or the floating video) shows it and brings the page back (MD-274, 287, 389)
        private void Hold()
        {
            if (_media == null || Record == null) return;
            int index = List.ToList().FindIndex(r => r.id == Record.id);
            _media.Hold(new MediaService.Held { Record = Record, Line = _media.Line, Cover = Load(PosterOf(Record)), Index = index, Count = List.Count });
        }

        // The animations that play over this picture (MD-138): Animate plays the first at once, the panel lists them all
        private void DrawAnimations()
        {
            if (Record == null || MediaKindsRule.KindOf(Record) == MediaRecordKinds.Animation) return;
            _animations = (_media?.Records ?? new List<MediaRecord>()).Where(r => r != null && r.kind == MediaRecordKinds.Animation
                && BaseOf(r) == Record.id).ToList();
            if (_animations.Count == 0) return;
            Animation = new AnimationOverlay();
            Animation.Layer.AddToClassList(Block + "__overlay");
            Stage.Add(Animation.Layer);
            var thumb = Load(PictureOf(Record));
            Panel.ShowAnimations(_animations.Select(a => (Name(a), AnimationLine(a, _time, _media?.Records), PlaceText.Visitor.Of(a.caption), thumb)).ToList());
            Panel.AnimationTapped += PlayAnimation;
            foreach (var slot in Slots) if (slot.name == "slot-" + CommonSlotsRule.Animate) slot.clicked += Animate;
            MarkAnimations();
        }

        // An animation's base picture id (base.m, with or without m:, as CommonSlotsRule.AnimationsOver reads it)
        private static string BaseOf(MediaRecord a)
        {
            string m = a.animation?.@base?.m ?? "";
            return m.StartsWith("m:") ? m.Substring(2) : m;
        }

        // «0:20 · loops», «0:24 · plays once · 1 Nov 1755» (its date when it has one)
        private static string AnimationLine(MediaRecord a, TimeRule time, IReadOnlyList<MediaRecord> records)
        {
            string length = AudioTimeRule.Format(a.length > 0f ? a.length : AnimationOverlay.DefaultLength);
            bool loops = AnimationViewRule.Loops(a.animation?.loops ?? "", null);
            string line = string.Format(AppWords.Get(loops ? "md_anim_loops" : "md_anim_once"), length);
            string date = a.when != null && a.when.Count > 0 ? MediaWhenRule.HeadDate(a, time, records) : "";
            return date == "" ? line : string.Format(AppWords.Get("md_line"), line, date);
        }

        // Animate (MD-559): the first plays over the same frame, the kind row swaps, the panel scrolls to the list (300 ms)
        public void Animate()
        {
            var settings = _media?.Settings.animate;
            var opened = AnimationViewRule.OnAnimate(_animations, (settings?.plays_first ?? MediaKitDefaults.On) != MediaKitDefaults.Off,
                (settings?.scroll_to_list ?? MediaKitDefaults.On) != MediaKitDefaults.Off);
            if (opened.Playing != "") PlayAnimation(_animations.FindIndex(a => a.id == opened.Playing));
            foreach (var slot in Slots) if (slot.name == "slot-" + CommonSlotsRule.Animate) slot.Strong = opened.AnimateSelected;
            if (opened.ScrollToList) Panel.Scroll.schedule.Execute(() => Panel.RevealAnimations(300));
        }

        // Play animation `index` over the picture (the row's key; the playing one's key pauses it)
        public void PlayAnimation(int index)
        {
            if (index < 0 || index >= _animations.Count) return;
            if (index == AnimationPlaying) { Animation.Toggle(); MarkAnimations(); return; }
            AnimationPlaying = index;
            Animation.Use(_animations[index]);
            Animation.BuildRow(KindRow);
            KindRow.style.display = DisplayStyle.Flex;
            MarkAnimations();
        }

        private void Expand(int index)
        {
            if (index < 0 || index >= Panel.AnimationRows.Count) return;
            Panel.AnimationRows[index].Expanded = !Panel.AnimationRows[index].Expanded;
            MarkAnimations();
        }

        private void MarkAnimations() =>
            Panel.MarkAnimation(AnimationPlaying, Animation != null && Animation.Record != null ? Animation.At / Animation.Length : -1f,
                Animation == null || !Animation.Playing, PlayAnimation, Expand);

        private void DrawThenNow()
        {
            var now = Find(Record.then_now?.now ?? "");
            string thenYear = Year(MediaWhenRule.Date(Record, _time));
            string nowYear = Year(Record.then_now?.now == "wall" || now == null ? "" : MediaWhenRule.Date(now, _time));
            ThenNow = new ThenNowPiece(Load(Record.file), now == null ? null : Load(now.file), thenYear, nowYear);
            ThenNow.Use(ThenNowRule.Slide, State.At > 0f ? State.At : ThenNowRule.Start);
            ThenNow.Moved += at => State.At = at;
            Stage.Add(ThenNow.Root);
        }

        private void DrawSoon()
        {
            Plate.Kind = "stage";
            Plate.AddToClassList(Block + "__plate--soon");
            Commands.style.display = DisplayStyle.None;
            Soon = new ComingSoonPiece();
            Stage.Add(Soon.Root);
            var missing = _media?.State.Missing;
            var from = Find(LeafOf(missing?.From ?? ""));
            string name = SoonName(from, missing?.From);
            int count = _media?.Set?.Items.Count ?? 0;
            // - the head and the title name what the link said, never an id (MD-676): the link's own point name; the line names the place
            //   in the visitor's words (the registry's node, else its id); the CTA names the place's short name when it has one (MD-605),
            //   else "See all n", and lands on the place's gallery in the card (MD-677)
            View.Bar.SetTitle(name);
            HeadLine.text = "";
            var found = missing?.Nearest?.Found;
            string subject = _media?.Set?.Subject ?? "";
            string place = found != null && found.Count > 0 && found[0].Name != "" ? found[0].Name : subject.Substring(subject.IndexOf(':') + 1);
            var empty = Panel.ShowSoon(string.Format(AppWords.Get("md_soon_title"), name),
                string.Format(AppWords.Get("md_soon_line"), place, count));
            string shortName = PlaceText.Visitor.Of(_media?.PlaceOf(subject)?.short_name);
            string seeAll = shortName != "" ? string.Format(AppWords.Get("md_soon_see_short"), shortName, count) : string.Format(AppWords.Get("md_soon_see_all"), count);
            empty.Actions.Add(new TsButton(seeAll, "main", "m", SeeAll) { name = "see-all", Icon = "grid" });
            empty.Actions.Add(new TsButton(AppWords.Get("md_soon_back"), "glass", "m", View.GoBack) { name = "soon-back", Icon = "back" });
            if (from == null) return;
            var source = new TsText(Name(from) + PointOf(from, missing.From), "caption") { name = "soon-from-name", pickingMode = PickingMode.Ignore };
            source.AddToClassList(MediaItemPanel.Block + "__info-words--strong");
            var row = MediaItemPanel.InfoRow(new TsText(AppWords.Get("md_soon_from"), "caption") { pickingMode = PickingMode.Ignore }, source);
            row.name = "soon-from";
            empty.Add(row);
        }

        // The missing target's name for the visitor: the name of the point whose link led here, else the app's words; never an id
        private static string SoonName(MediaRecord from, string address)
        {
            var segments = ShowTarget.Parse(address ?? "");
            if (from != null && segments != null && segments.Count >= 2)
            {
                var last = segments[segments.Count - 1];
                foreach (var (point, home) in MediaPointRule.All(from))
                    if (MediaPointRule.PrefixOf(home) == last.Prefix && point.id == last.Id)
                    {
                        string words = PlaceText.Visitor.Of(point.name);
                        if (words != "") return words;
                    }
            }
            return AppWords.Get("md_soon_unnamed");
        }

        // Where a link sits: this page's address, and the chosen point when one is open (its «· n» on a page the link cannot reach)
        private string Here()
        {
            string here = _media?.Line?.Address ?? "";
            return string.IsNullOrEmpty(State.Point) || here == "" ? here : here + "/" + State.Point;
        }

        // The CTA: the place's gallery in the card, as See all opens it (the item page closes)
        private void SeeAll()
        {
            if (_media?.Set == null) return;
            var set = _media.Set;
            string origin = _media.Origin?.Path ?? "";
            _media.Close();
            _media.Open(set, "", new MediaOrigin(origin, way: MediaOrigin.Kind.SeeAll));
        }

        private void DrawKinds()
        {
            if (Playback != null)
            {
                Keys = TimeRows.Build(KindRow, TimeRows.Keys(Record, Speeds, Playback.Speed), KeyTapped);
                KindRow.AddToClassList(Block + "__kinds--time");
                KindRow.style.display = KindRow.childCount == 0 ? DisplayStyle.None : DisplayStyle.Flex;
                ShowTime();
                return;
            }
            foreach (var command in KindCommandsRule.Of(Record))
            {
                if (command.Id == KindCommandsRule.SeeThrough)
                {
                    SeeThrough = new SeeThroughRuler(State.SeeThrough);
                    SeeThrough.Changed += s => { State.SeeThrough = s; Through(); };
                    KindRow.Add(SeeThrough.Root);
                }
                else if ((command.Id == KindCommandsRule.Parts || command.Id == KindCommandsRule.Tour) && Model != null)
                {
                    bool parts = command.Id == KindCommandsRule.Parts;
                    string words = string.Format(AppWords.Get("md_count"), AppWords.Get(parts ? "md_key_parts" : "md_key_tour"), command.Count);
                    var key = new TsButton(words, "outline", "s", parts ? () => UseParts(!Model.PartsOn) : ToggleTour)
                        { name = parts ? "key-parts" : "key-tour", Icon = parts ? "grid" : "play", Form = ButtonStateRule.FormChecked };
                    key.AddToClassList(Block + "__key");
                    if (parts) PartsKey = key; else TourKey = key;
                    KindRow.Add(key);
                }
                else if (command.Id == KindCommandsRule.TurnWithPhone && Panorama != null)
                {
                    TurnKey = new TsIconButton("turnPhone", "glass", "m", UseGyro) { name = "turn-with-phone", Label = AppWords.Get("md_turn_with_phone"), Form = ButtonStateRule.FormChecked };
                    TurnKey.AddToClassList(Block + "__key");
                    KindRow.Add(TurnKey);
                }
                else if (command.Id == KindCommandsRule.SlideFade && ThenNow != null)
                {
                    SlideFade = new TsSegmented(new[] { AppWords.Get("md_slide"), AppWords.Get("md_fade") }) { name = "slide-fade" };
                    SlideFade.Picked += i => ThenNow.Use(i == 1 ? ThenNowRule.Fade : ThenNowRule.Slide, ThenNow.Position);
                    KindRow.Add(SlideFade);
                }
            }
            KindRow.style.display = KindRow.childCount == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            Through();
        }

        private void DrawSlots()
        {
            var slots = CommonSlotsRule.Of(Record, CommonSlotsRule.AnimationsOver(_media?.Records ?? new List<MediaRecord>(), Record));
            foreach (var slot in slots)
            {
                if (slot.IsEmpty) { BaseBar.Add(Part(null, "slot-gap")); continue; }
                string words = AppWords.Get("md_slot_" + slot.Id);
                if (slot.Count > 0) words = string.Format(AppWords.Get("md_count"), words, slot.Count);
                var button = new TsIconButton(IconOf(slot.Id), "glass", "m", slot.Id == CommonSlotsRule.Full || slot.Id == CommonSlotsRule.StepIn ? ToggleFull : null)
                    { name = "slot-" + slot.Id, Label = words, Cta = slot.Id == CommonSlotsRule.OnTheWall, Form = ButtonStateRule.FormChecked };
                if (slot.Id == CommonSlotsRule.Animate || slot.Id == CommonSlotsRule.Compose || slot.Id == CommonSlotsRule.OnTheWall) button.Animate(IconOf(slot.Id));
                button.AddToClassList(Block + "__slot");
                Slots.Add(button);
                BaseBar.Add(button);
            }
        }

        private void DrawItemBar()
        {
            int current = Record == null ? -1 : List.ToList().FindIndex(r => r.id == Record.id);
            ItemBar.Show(List.Select(r => new TsItemBar.Thumb(Load(PictureOf(r)), MarkOf(r), IconOf(r))).ToList(),
                current);
            ItemBar.Stepped += i => Open(i);
            ItemBar.Chosen += i => Open(i);
            ItemBar.Bar.style.display = List.Count == 0 ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private void Open(int index)
        {
            if (index >= 0 && index < List.Count && List[index].id != Record?.id) _media?.Go(List[index].id);
        }

        private void Apply(PointTapRule.Result result)
        {
            State.Point = result.Selected;
            State.PanelStop = result.PanelStop;
            State.StopBeforePoint = result.StopBefore;
            Picture?.Choose(State.Point);
            Panorama?.Choose(State.Point);
            Model?.ChoosePoint(State.Point);
            Panel.ShowPoints(Record, State.Point, PointsPicture, Link, PointsListed);
            Panel.UseStop(State.PanelStop ?? Stop.Half);
            int entry = result.Entry;
            if (entry >= 0) Panel.Scroll.schedule.Execute(() => Panel.Reveal(entry));
        }

        // A 360 at rest (not Full, no point chosen) lists no points: its caption opens on the first point's chip (md-06, MD-631)
        private bool PointsListed => Panorama == null || IsFull || !string.IsNullOrEmpty(State.Point);

        private (string Tag, string Words, Texture2D Thumb) Link(string opens)
        {
            var target = Find(LeafOf(opens));
            if (target == null) return ("", opens, null);
            return (AppWords.Get("md_kind_" + MediaKindsRule.KindOf(target)), Name(target), Load(PictureOf(target)));
        }

        private void Through()
        {
            var s = State.SeeThrough;
            float amount = s.Mode == SeeThroughRule.Mode.Slider || s.Selected ? s.Value : 0f;
            Picture?.SeeThrough(amount);
        }

        // Full's one row (md-23) with a time kind's keys: the labels show when they fit (1.2 Buttons > Labels, MD-585: When they fit),
        // decided once each time Full opens, with the labels on
        private void DecideLabels()
        {
            if (!IsFull || _labelsDecided) return;
            float need = 0f;
            foreach (var row in new[] { KindRow, BaseBar })
                foreach (var child in row.Children())
                    // - an empty slot's gap never shows in Full (its style may not have resolved yet at this frame)
                    if (child.resolvedStyle.display == DisplayStyle.Flex && !float.IsNaN(child.layout.width) && !child.ClassListContains(Block + "__slot-gap"))
                        need += child.layout.width + child.resolvedStyle.marginLeft + child.resolvedStyle.marginRight;
            float room = Commands.contentRect.width;
            if (float.IsNaN(room) || room <= 0f) return;
            _labelsDecided = true;
            View.Root.EnableInClassList(Block + "--no-labels", need > room);
        }

        private bool _labelsDecided;

        private void ToggleFull()
        {
            _labelsDecided = false;
            View.Root.RemoveFromClassList(Block + "--no-labels");
            State.FullShownAt = IsFull ? -1f : Time.realtimeSinceStartup;
            ShowFull();
        }

        private void ShowFull()
        {
            View.Root.EnableInClassList(Block + "--full", IsFull);
            if (Panorama != null && Record != null) Panel.ShowPoints(Record, State.Point, PointsPicture, Link, PointsListed);
            Head.Surface = TsPanelBar.Auto;
            Head.PictureReach = IsFull ? float.PositiveInfinity : float.NaN;
            // - the head floats over the picture in Full (drawn after the page), back in the flow above it otherwise
            if (IsFull) Head.BringToFront(); else Head.SendToBack();
            foreach (var s in Slots) if (s.name == "slot-" + CommonSlotsRule.Full || s.name == "slot-" + CommonSlotsRule.StepIn) s.Strong = IsFull;
            // - a time kind's Full is one row: its keys and Full alone (Compose, On the wall back on leaving Full; U-MD7c)
            bool time = IsFull && Playback != null;
            foreach (var slot in Slots) slot.EnableInClassList(Block + "__slot--off-full", time && slot.name != "slot-" + CommonSlotsRule.Full);
            Bare = false;
            View.Root.RemoveFromClassList(Block + "--bare");
            Fit();
        }

        // A touch on the page: Full's commands show again and their clock starts over
        private void Touched()
        {
            if (!IsFull) return;
            State.FullShownAt = Time.realtimeSinceStartup;
            Step(true);
        }

        private void Tick()
        {
            float now = Time.realtimeSinceStartup, dt = now - _lastTick;
            _lastTick = now;
            SeeThrough?.Tick(dt);
            Soon?.Tick(dt);
            if (Playback != null) ShowTime(dt);
            if (Animation != null && Animation.Playing) { Animation.Tick(dt); MarkAnimations(); }
            if (IsFull) Step(false);
        }

        private void Step(bool touched)
        {
            var result = FullViewRule.Of(Time.realtimeSinceStartup - State.FullShownAt, touched, ThemeController.Motion == MotionLevel.Reduced,
                _media?.Settings.item.full_controls_s ?? -1f);
            bool bare = result.View == FullViewRule.View.Hidden;
            if (bare == Bare) return;
            Bare = bare;
            View.Root.EnableInClassList(Block + "--bare", bare);
            View.Root.EnableInClassList(Block + "--cut", result.Cut);
        }

        private void Fit()
        {
            float w = Stage.contentRect.width;
            if (float.IsNaN(w) || w <= 0f) return;
            float tallest = IsFull ? View.Page.contentRect.height : View.Page.customStyle.TryGetValue(TallestToken, out float t) ? t : 0f;
            // - the style not resolved yet: try again next frame (a few times)
            if (tallest <= 0f) { if (_fitTries++ < 30) Stage.schedule.Execute(Fit); return; }
            if (IsFull) { Picture?.Cover(w, tallest); Model?.Cover(w, tallest); Panorama?.Cover(w, tallest); }
            else { Picture?.Fit(w, tallest); Model?.Fit(w, tallest); Panorama?.Fit(w, tallest); }
            ThenNow?.Fit(w, tallest);
            if (IsFull) { Video?.Cover(w, tallest); Audio?.Cover(w, tallest); }
            else { Video?.Fit(w, tallest); Audio?.Fit(w, tallest); }
            if (IsFull && (Playback != null || Model != null || Panorama != null) && !_labelsDecided) Stage.schedule.Execute(DecideLabels);
        }

        // The head's second line: the path when it has one, else the kind and date; the panel says the kind and date under a path
        private void ShowLines()
        {
            bool path = View.Bar.PathText != "";
            HeadLine.style.display = path ? DisplayStyle.None : DisplayStyle.Flex;
            Panel.ShowWords(Record, path ? LineOf() : "");
        }

        private int _fitTries;

        private void Restyled(CustomStyleResolvedEvent _) => Fit();

        // The first line (MediaWhenRule.HeadDate already ends a video's or an audio's with its length: «Video · today · 0:55», md-03)
        private string LineOf() => FirstLine(Record, _time, _media?.Records);

        private void Leave()
        {
            _clock.Pause();
            if (Playback != null)
            {
                Playback.Changed -= ShowTime;
                if (Playback.Playing)
                {
                    if (Playback.IsVideo && _media?.Settings.item.leaving == FloatingVideo.Option && View.Root.parent != null)
                        FloatingVideo.Show(View.Root.parent, _videoOwner, _media, Load(PosterOf(Record)));
                }
                Playback.Dispose();
            }
            if (_loop != null) _videoOwner?.StopLoop(_loop);
            Animation?.Stop();
            Model?.Leave();
            Panorama?.Leave();
            View.Page.UnregisterCallback<CustomStyleResolvedEvent>(Restyled);
            View.Root.RemoveFromClassList(Block + "--full");
            View.Root.RemoveFromClassList(Block + "--bare");
        }

        private MediaRecord Find(string id) =>
            string.IsNullOrEmpty(id) ? null : _media?.Set?.Items.FirstOrDefault(r => r?.id == id) ?? _media?.Records.FirstOrDefault(r => r?.id == id);

        private Texture2D Load(string path) => string.IsNullOrEmpty(path) ? null : View.Media?.Load<Texture2D>(path);

        // A year tag: a date, or Today for today's (none: today's too, a then and now's now is the present)
        private static string Year(string date) => date == "" || date == MediaWhenRule.Today ? AppWords.Get("md_today") : date;

        // A video's poster: its preview, else its first picture ("" none: the frame stays dark until the first frame)
        private static string PosterOf(MediaRecord r) =>
            !string.IsNullOrEmpty(r.preview?.image) ? r.preview.image : r.picture != null && r.picture.Count > 0 ? r.picture[0] : "";

        private static string PictureOf(MediaRecord r) =>
            !string.IsNullOrEmpty(r.preview?.image) ? r.preview.image : r.picture != null && r.picture.Count > 0 ? r.picture[0] : r.file;

        private static string MarkOf(MediaRecord r)
        {
            string kind = MediaKindsRule.KindOf(r);
            if (kind == MediaRecordKinds.Video && r.length > 0) return AudioTimeRule.Format(r.length);
            return kind == MediaRecordKinds.Model || kind == MediaRecordKinds.Panorama ? AppWords.Get("md_kind_" + kind) : "";
        }

        // A thumb's badge icon: a then and now's compare, a 3D's turn glyph (MD-479)
        private static string IconOf(MediaRecord r) => MediaKindsRule.KindOf(r) switch
        {
            MediaKindsRule.ThenNow => "compare",
            MediaRecordKinds.Model => "turn3d",
            _ => "",
        };

        private static string IconOf(string slot) => slot switch
        {
            CommonSlotsRule.Animate => "animate",
            CommonSlotsRule.Compose => "compose",
            CommonSlotsRule.OnTheWall => "onWall",
            _ => "expand",
        };

        // " \u00b7 n" when the link came from a point of `record` (its number in the picture), else ""
        private static string PointOf(MediaRecord record, string address)
        {
            var segments = ShowTarget.Parse(address ?? "");
            if (segments == null || segments.Count < 2) return "";
            var last = segments[segments.Count - 1];
            var all = MediaPointRule.All(record);
            for (int i = 0; i < all.Count; i++)
                if (MediaPointRule.PrefixOf(all[i].Home) == last.Prefix && all[i].Point.id == last.Id) return " \u00b7 " + (i + 1);
            return "";
        }

        private static string LeafOf(string address)
        {
            var segments = ShowTarget.Parse(address ?? "");
            return segments == null || segments.Count == 0 ? "" : (segments[segments.Count - 1].Prefix == ShowTarget.Detail || segments[segments.Count - 1].Prefix == ShowTarget.Point) && segments.Count > 1
                ? segments[segments.Count - 2].Id : segments[segments.Count - 1].Id;
        }

        private static TsPanelBar Wrap(PageView view)
        {
            var bar = new TsPanelBar(view.Bar, TsPanelBar.Auto, TsPanelBar.Top) { name = "md-head" };
            bar.AddToClassList(Block + "__head");
            view.Root.Insert(0, bar);
            return bar;
        }

        private static Label Line(PageView view)
        {
            var line = new Label { name = "md-page-line", pickingMode = PickingMode.Ignore };
            line.AddToClassList(Block + "__line");
            view.Bar.Head.Insert(1, line);
            return line;
        }

        private static VisualElement Part(VisualElement parent, string name)
        {
            var e = new VisualElement { name = name };
            e.AddToClassList(Block + "__" + name);
            parent?.Add(e);
            return e;
        }
    }
}
