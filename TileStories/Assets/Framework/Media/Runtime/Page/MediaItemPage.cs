using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.WallTime;
using Stop = TileStories.Services.SheetStopRule.Stop;

namespace TileStories.Media
{
    // The Media item page (md-09, 12, 07, 16, 17, 23; MD-475..489, 529, 553, 569), drawn on the app's PageView, one per open item:
    //   - head: the page's head (PageTopBar, M discs, MD-577) on a top Panel bar (gradient): ✕, the item's name over the app's path (or,
    //     with no path, its kind and date, NB-95), the On the wall disc, ‹;
    //   - plate (glass): the piece -- the picture by ItemFrameRule with its points, the then and now, or Coming soon -- its kind row
    //     (KindCommandsRule: See through and its ruler, Slide ‖ Fade) and the base bar's four slots right-aligned (CommonSlotsRule,
    //     On the wall the CTA);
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

        private readonly MediaService _media;
        private readonly TimeRule _time;
        private readonly IVisualElementScheduledItem _clock;
        private float _lastTick;

        public MediaItemPage(MediaService media, MediaRecord record, MediaItemState state, PageView view, TimeRule time)
        {
            _media = media;
            _time = time;
            Record = record;
            State = state ?? new MediaItemState();
            View = view;
            List = (media?.State.List ?? new List<string>()).Select(Find).Where(r => r != null).ToList();
            view.Root.AddToClassList(Block);
            Head = view.Bar.parent as TsPanelBar ?? Wrap(view);
            view.Bar.SetDiscs("m");
            view.Bar.SetNames(AppWords.Get("md_close"), AppWords.Get("md_back"));
            view.Bar.Where.style.display = DisplayStyle.Flex;
            view.Bar.Where.Cta = false;
            view.Bar.Where.tooltip = AppWords.Get("md_slot_on_the_wall");
            view.Bar.SetTitle(Name(record));
            HeadLine = view.Bar.Head.Q<Label>("md-page-line") ?? Line(view);
            HeadLine.text = FirstLine(record, time, media?.Records);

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
            Panel.LinkTapped += opens => _media?.Follow(opens, _media.Line?.Address ?? "");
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
            else DrawPicture();
            DrawKinds();
            DrawSlots();
            Panel.UseStop(State.PanelStop ?? Stop.Half);
            Panel.ShowWords(Record, "");
            Panel.ShowPoints(Record, State.Point, Picture?.Picture, Link);
            Panel.ShowInvites(InviteBlocksRule.Of(Record, CommonSlotsRule.AnimationsOver(_media?.Records ?? new List<MediaRecord>(), Record), true,
                _media?.Settings.item.invitations ?? ""), Picture?.Picture ?? ThenNow?.ThenPicture);
            Panel.EntryTapped += address => Apply(PointTapRule.EntryTap(Record, address, State.PanelStop, State.StopBeforePoint));
            Panel.StopChosen += stop => State.PanelStop = stop;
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
            Plate.AddToClassList(Block + "__plate--soon");
            Commands.style.display = DisplayStyle.None;
            Soon = new ComingSoonPiece();
            Stage.Add(Soon.Root);
            var missing = _media?.State.Missing;
            string target = missing?.Target ?? "";
            string name = target.Contains(":") ? target.Substring(target.LastIndexOf(':') + 1) : target;
            int count = _media?.Set?.Items.Count ?? 0;
            // - the head names what the link asked for; the line names the place in the visitor's words (the registry's node, else its id)
            View.Bar.SetTitle(name);
            HeadLine.text = "";
            var found = missing?.Nearest?.Found;
            string subject = _media?.Set?.Subject ?? "";
            string place = found != null && found.Count > 0 && found[0].Name != "" ? found[0].Name : subject.Substring(subject.IndexOf(':') + 1);
            var empty = Panel.ShowSoon(string.Format(AppWords.Get("md_soon_title"), name),
                string.Format(AppWords.Get("md_soon_line"), place, count));
            empty.Actions.Add(new TsButton(string.Format(AppWords.Get("md_soon_see_all"), count), "main", "m", () => _media?.Open(_media.Set, "", _media.Origin)) { name = "see-all", Icon = "grid" });
            empty.Actions.Add(new TsButton(AppWords.Get("md_soon_back"), "glass", "m", View.GoBack) { name = "soon-back", Icon = "back" });
            var from = Find(LeafOf(missing?.From ?? ""));
            if (from != null) empty.Add(new TsText(AppWords.Get("md_soon_from") + "  " + Name(from) + PointOf(from, missing.From), "caption") { name = "soon-from", pickingMode = PickingMode.Ignore });
        }

        private void DrawKinds()
        {
            foreach (var command in KindCommandsRule.Of(Record))
            {
                if (command.Id == KindCommandsRule.SeeThrough)
                {
                    SeeThrough = new SeeThroughRuler(State.SeeThrough);
                    SeeThrough.Changed += s => { State.SeeThrough = s; Through(); };
                    KindRow.Add(SeeThrough.Root);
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
                var button = new TsIconButton(IconOf(slot.Id), "glass", "m", slot.Id == CommonSlotsRule.Full ? ToggleFull : null)
                    { name = "slot-" + slot.Id, Label = words, Cta = slot.Id == CommonSlotsRule.OnTheWall };
                button.AddToClassList(Block + "__slot");
                Slots.Add(button);
                BaseBar.Add(button);
            }
        }

        private void DrawItemBar()
        {
            int current = Record == null ? -1 : List.ToList().FindIndex(r => r.id == Record.id);
            ItemBar.Show(List.Select(r => new TsItemBar.Thumb(Load(PictureOf(r)), MarkOf(r), MediaKindsRule.KindOf(r) == MediaKindsRule.ThenNow ? "compare" : "")).ToList(),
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
            Panel.ShowPoints(Record, State.Point, Picture?.Picture, Link);
            Panel.UseStop(State.PanelStop ?? Stop.Half);
            int entry = result.Entry;
            if (entry >= 0) Panel.Scroll.schedule.Execute(() => Panel.Reveal(entry));
        }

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

        private void ToggleFull()
        {
            State.FullShownAt = IsFull ? -1f : Time.realtimeSinceStartup;
            ShowFull();
        }

        private void ShowFull()
        {
            View.Root.EnableInClassList(Block + "--full", IsFull);
            Head.Surface = IsFull ? TsPanelBar.Glass : TsPanelBar.Gradient;
            // - the head floats over the picture in Full (drawn after the page), back in the flow above it otherwise
            if (IsFull) Head.BringToFront(); else Head.SendToBack();
            foreach (var s in Slots) if (s.name == "slot-" + CommonSlotsRule.Full) s.Strong = IsFull;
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
            if (IsFull) Picture?.Cover(w, tallest);
            else Picture?.Fit(w, tallest);
            ThenNow?.Fit(w, tallest);
        }

        // The head's second line: the path when it has one, else the kind and date; the panel says the kind and date under a path
        private void ShowLines()
        {
            bool path = View.Bar.PathText != "";
            HeadLine.style.display = path ? DisplayStyle.None : DisplayStyle.Flex;
            Panel.ShowWords(Record, path ? FirstLine(Record, _time, _media?.Records) : "");
        }

        private int _fitTries;

        private void Restyled(CustomStyleResolvedEvent _) => Fit();

        private void Leave()
        {
            _clock.Pause();
            View.Page.UnregisterCallback<CustomStyleResolvedEvent>(Restyled);
            View.Root.RemoveFromClassList(Block + "--full");
            View.Root.RemoveFromClassList(Block + "--bare");
        }

        private MediaRecord Find(string id) =>
            string.IsNullOrEmpty(id) ? null : _media?.Set?.Items.FirstOrDefault(r => r?.id == id) ?? _media?.Records.FirstOrDefault(r => r?.id == id);

        private Texture2D Load(string path) => string.IsNullOrEmpty(path) ? null : View.Media?.Load<Texture2D>(path);

        // A year tag: a date, or Today for today's (none: today's too, a then and now's now is the present)
        private static string Year(string date) => date == "" || date == MediaWhenRule.Today ? AppWords.Get("md_today") : date;

        private static string PictureOf(MediaRecord r) =>
            !string.IsNullOrEmpty(r.preview?.image) ? r.preview.image : r.picture != null && r.picture.Count > 0 ? r.picture[0] : r.file;

        private static string MarkOf(MediaRecord r)
        {
            string kind = MediaKindsRule.KindOf(r);
            if (kind == MediaRecordKinds.Video && r.length > 0) return AudioTimeRule.Format(r.length);
            return kind == MediaRecordKinds.Model || kind == MediaRecordKinds.Panorama ? AppWords.Get("md_kind_" + kind) : "";
        }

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
            return segments == null || segments.Count == 0 ? "" : segments[segments.Count - 1].Prefix == ShowTarget.Detail && segments.Count > 1
                ? segments[segments.Count - 2].Id : segments[segments.Count - 1].Id;
        }

        private static TsPanelBar Wrap(PageView view)
        {
            var bar = new TsPanelBar(view.Bar, TsPanelBar.Gradient, TsPanelBar.Top) { name = "md-head" };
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
