// The item page skeleton (U-KIT-ITEM, level 5): one item over a PageView.
// Head, the item block (stage, commands), one divider to the description panel (2 magnets, ⌃), the Item bar; full view a state of the
// same page (not on the path), its ground and inert wall from the world (IWorldStage); See through a state too (U-WC2-6b); panel lists, points; PagePlace.World (U-MD10): the item laid by the world door (WorldStage.Lay), the commands lent to its bar and the block's over layer and caption to its Over box (back on the page while full or See through, U-MD11; laid out there by OverWorldClass: the time bar on the picture's bottom edge, the caption one plate above it, md-13), full fades it in place; a client's key and invitation follow the place (PlaceKey, PlaceInvite); full drops the capsule's words when they do not fit, then whole item keys (U-MD11); See through lets a tap through the page's empty area to its piece, which closes the ruler (PassThrough, IWorldSight.Tapped; U-CL-WALL-WORLD).
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsItemPage
    {
        public const string Block = "ts-item-page";
        public const string FullClass = Block + "--full", BareClass = Block + "--bare", CutClass = Block + "--cut", NoLabelsClass = Block + "--no-labels",
            HiddenClass = Block + "--panel-hidden", PullingClass = Block + "--pulling", WorldClass = Block + "--world", OffFullClass = Block + "__off-full", OverWorldClass = Block + "__over--world",
            SeeThroughClass = Block + "--see-through";
        public const string GroundBlurToken = "--ts-cmp-full-ground-blur";
        public const string BlockMinToken = "--ts-cmp-item-block-min-cm", HideToken = "--ts-cmp-item-panel-hide-cm", MagnetToken = "--ts-cmp-item-magnet-cm",
            TallestToken = "--ts-media-stage-tallest";
        public const long ClockMs = 100;

        public readonly struct Fitting
        {
            public readonly float Width;
            public readonly float Height;
            public readonly bool Cover;

            public Fitting(float width, float height, bool cover)
            {
                Width = width;
                Height = height;
                Cover = cover;
            }
        }

        public PageView View { get; }
        public PathPage Path => View.Path;
        public ItemPageState State { get; }
        public TsPanelBar Head { get; }
        public VisualElement Column { get; }
        public TsPanel ItemBlock { get; }
        public VisualElement Stage { get; }
        public VisualElement Over { get; }
        public TsCommandRows Commands { get; }
        public TsItemPanel Panel { get; }
        public TsChevron PanelUp { get; }
        public TsItemBar ItemBar { get; }
        public TsChevron FullUp { get; }
        public TsPlayList PlayList { get; } = new();
        public TsPointList Points { get; } = new();
        public TsGlassSource Ground { get; } = new() { name = "full-ground", Blurry = true, Covers = true, BlurToken = GroundBlurToken };
        public TsIconButton SeeThroughKey { get; private set; }
        public VisualElement SeeThroughRuler { get; private set; }
        public TsSlider SeeThroughSlider { get; private set; }
        public TsIconButton SeeThroughCheck { get; private set; }
        public string ItemId { get; private set; } = "";
        public Texture Picture { get; private set; }

        public Func<Fitting, float> Fit { get; set; }
        public float FullControlsS { get; set; } = -1f;
        public string FullLine
        {
            get => _fullLine;
            set
            {
                _fullLine = value ?? "";
                if (IsFull) View.Bar.Spare = _fullLine;
            }
        }
        public string PlaceId { get; set; } = "";
        public bool Takes => !_left && ItemId != "" && WorldStage.Current?.Takes(ItemId) == true;

        public bool IsFull => State.Full;
        public bool SeeingThrough => _sight != null;
        public bool WallInert => _fullHold != null;
        public bool Bare { get; private set; }
        public bool PanelHidden => State.Mode == ItemSplitRule.Hidden || State.Mode == ItemSplitRule.Rest && Room.RestHides;
        public PagePlace Place { get; private set; } = PagePlace.Screen;
        public float PanelHeight => Panel.Motion.TargetHeight;
        public ItemSplitRule.Room Room { get; private set; }

        public event Action<bool> FullChanged;
        public event Action<PagePlace> PlaceChanged;

        private readonly ScrollPart _scroll;
        private readonly IVisualElementScheduledItem _clock;
        private TsIconButton _fullKey;
        private IWorldLaid _laid;
        private IDisposable _lent, _overLent;
        private TsIconButton _placeKey;
        private float _shownAt = -1f, _naturalFor = float.NaN, _natural;
        private bool _labelsDecided, _left;
        private string _fullLine = "";
        private string _released = ItemSplitRule.Rest;
        private IVisualElementScheduledItem _hiding;
        private IWorldSight _sight;
        private IDisposable _fullHold;
        private float _idle;

        public static PageView NewView(VisualElement layer, string rootName, string pageName, string owner)
        {
            var view = new PageView(layer, rootName, pageName, owner: owner);
            view.Root.AddToClassList(Block);
            view.Page.AddToClassList(Block + "__page");
            return view;
        }

        public TsItemPage(PageView view, ItemPageState state, TsItemPage previous = null)
        {
            View = view ?? throw new ArgumentNullException(nameof(view));
            State = state ?? new ItemPageState();
            if (State.Fresh)
            {
                State.Mode = previous != null && previous.PanelHidden ? ItemSplitRule.Hidden : ItemSplitRule.Rest;
                State.Full = State.Full || previous != null && previous.IsFull;
            }
            view.Root.AddToClassList(Block);
            view.Bar.Surface = TsPanelBar.Auto;
            view.Bar.SetDiscs("m");
            Head = view.Bar.Band;
            Head.AddToClassList(Block + "__head");

            Column = Part(view.Page, "column");
            ItemBlock = new TsPanel("glass") { name = "item-block", Pick = ComponentPicks.PagePanel };
            ItemBlock.AddToClassList(Block + "__block");
            Column.Add(ItemBlock);
            Stage = Part(ItemBlock, "stage");
            Stage.RegisterCallback<PointerDownEvent>(_ => Touched(), TrickleDown.TrickleDown);
            Over = Part(ItemBlock, "over");
            Commands = new TsCommandRows { name = "commands", Fill = true };
            Commands.AddToClassList(Block + "__commands");
            ItemBlock.Add(Commands);
            Panel = new TsItemPanel();
            Panel.Root.AddToClassList(Block + "__panel");
            Column.Add(Panel.Root);
            PanelUp = new TsChevron(TsChevron.Up, TsChevron.Primary, ShowPanel) { name = "panel-up" };
            PanelUp.AddToClassList(Block + "__panel-up");
            Column.Add(PanelUp);
            Panel.Motion.Drag.TakeFrom(PanelUp, false, true);
            ItemBar = new TsItemBar { name = "item-bar" };
            ItemBar.AddToClassList(Block + "__itembar");
            Column.Add(ItemBar);
            FullUp = new TsChevron(TsChevron.Up, TsChevron.Primary, Touched) { name = "full-up" };
            FullUp.AddToClassList(Block + "__full-up");
            view.Page.Add(FullUp);
            Ground.AddToClassList(Block + "__full-ground");

            Panel.HideAsked += () => Rest(ItemSplitRule.Hidden, 0f, true);
            Panel.Motion.Tapped += () => { if (PanelHidden) ShowPanel(); else Rest(ItemSplitRule.Hidden, 0f, true); };
            Panel.Motion.Snap = (height, velocity) =>
            {
                var (mode, panel) = ItemSplitRule.Release(Room, height, velocity);
                _released = mode;
                return (mode == ItemSplitRule.Hidden ? SheetStopRule.Stop.Peek : SheetStopRule.Stop.Half, panel);
            };
            Panel.Motion.Released += (_, height) => Rest(_released, height, true);
            Panel.Motion.HeightChanged += _ =>
            {
                if (!Panel.Motion.Drag.IsDragging) return;
                Panel.Root.RemoveFromClassList(TsItemPanel.SettlingClass);
                View.Root.EnableInClassList(PullingClass, View.Root.ClassListContains(HiddenClass) || View.Root.ClassListContains(PullingClass));
                Lay();
            };
            Panel.Motion.Available = () => Room.Available;
            _scroll = new ScrollPart(Panel.Scroll);
            _scroll.Load(new PageState { Scroll = State.Scroll });
            Panel.Scroll.verticalScroller.valueChanged += v => { if (!_scroll.Holding) State.Scroll = v; };

            view.Path.BackInside = LeaveState;
            view.Path.ToScreen = () => { if (_left || Place != PagePlace.World) return false; SetPlace(PagePlace.Screen); return true; };
            Column.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            ItemBlock.RegisterCallback<GeometryChangedEvent>(_ => Lay());
            view.Page.RegisterCallback<CustomStyleResolvedEvent>(Restyled);
            _clock = view.Page.schedule.Execute(Tick).Every(ClockMs);
            view.WhenPageLeaves(Leave);
            if (State.Full) _shownAt = Time.realtimeSinceStartup;
            ShowFull();
            ShowMode();
        }

        public void UseStage(bool stretch, bool grow = false)
        {
            ItemBlock.Kind = "stage";
            ItemBlock.EnableInClassList(Block + "__block--stretch", stretch);
            ItemBlock.EnableInClassList(Block + "__block--grow", grow);
            ShowFull();
        }

        public void FullKey(TsIconButton key)
        {
            _fullKey = key;
            if (key != null) key.Strong = IsFull;
        }

        public void PlaceInvite(VisualElement invite)
        {
            _placeInvite = invite;
            ShowPlace();
        }

        private VisualElement _placeInvite;

        public void PlaceKey(TsIconButton key)
        {
            _placeKey = key;
            ShowPlace();
        }

        public void HideInFull(VisualElement e, bool hide = true) => e?.EnableInClassList(OffFullClass, hide);

        public void UseItem(string id, Texture picture)
        {
            ItemId = id ?? "";
            Picture = picture;
            ShowGround();
            ShowPlace();
            var stage = WorldStage.Current;
            if (SeeThroughKey != null || stage == null || ItemId == "" || !stage.Sees(ItemId)) return;
            SeeThroughKey = new TsIconButton(TsIcons.SeeThrough, "glass", "m", () => SeeThroughStep(ItemSeeThroughRule.Event.Tap))
                { name = "see-through", Label = AppWords.Get("item_see_through"), Form = ButtonStateRule.FormChecked };
            SeeThroughKey.AddToClassList(TsCommandRows.KeyClass);
            SeeThroughRuler = new VisualElement { name = "see-through-ruler" };
            SeeThroughRuler.AddToClassList(TsCommandRows.RulerClass);
            SeeThroughSlider = new TsSlider(AppWords.Get("item_see_through"), State.SeeThrough.Value) { name = "see-through-slider", ValueHidden = true };
            SeeThroughSlider.AddToClassList(TsCommandRows.GrowClass);
            SeeThroughSlider.Track.RegisterValueChangedCallback(e => SeeThroughStep(ItemSeeThroughRule.Event.Drag, e.newValue));
            SeeThroughRuler.Add(SeeThroughSlider);
            SeeThroughCheck = new TsIconButton(TsIcons.Check, "glass", "m", () => SeeThroughStep(ItemSeeThroughRule.Event.Check))
                { name = "see-through-check", tooltip = AppWords.Get("item_see_through_done") };
            SeeThroughRuler.Add(SeeThroughCheck);
            Commands.Item.Insert(0, SeeThroughRuler);
            Commands.Item.Insert(0, SeeThroughKey);
            Commands.Item.style.display = DisplayStyle.Flex;
            ShowSeeThrough();
        }

        private void PassThrough()
        {
            var pick = SeeingThrough ? PickingMode.Ignore : PickingMode.Position;
            foreach (var e in new[] { ItemBlock, Column, View.Page, View.Root }) if (e != null) e.pickingMode = pick;
        }

        public bool LeaveState() => LeaveSeeThrough() || LeaveFull();

        public void ToggleSeeThrough() => SeeThroughStep(ItemSeeThroughRule.Event.Tap);

        public bool LeaveSeeThrough()
        {
            if (!State.SeeThrough.On) return false;
            State.SeeThrough = ItemSeeThroughRule.Off;
            ShowSeeThrough();
            return true;
        }

        private void SeeThroughStep(ItemSeeThroughRule.Event e, float amount = 0f)
        {
            float first = KitTheme.Number(ItemSeeThroughRule.FirstToken);
            var next = ItemSeeThroughRule.Step(State.SeeThrough, e, amount, first > 0f ? first : ItemSeeThroughRule.FirstDefault);
            if (e != ItemSeeThroughRule.Event.Idle) _idle = 0f;
            if (next.Equals(State.SeeThrough)) return;
            State.SeeThrough = next;
            ShowSeeThrough();
        }

        private void ShowSeeThrough()
        {
            var s = State.SeeThrough;
            if (SeeThroughKey != null)
            {
                bool open = s.Mode == ItemSeeThroughRule.Mode.Slider;
                SeeThroughKey.style.display = open ? DisplayStyle.None : StyleKeyword.Null;
                SeeThroughKey.Strong = s.Selected;
                SeeThroughRuler.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
                SeeThroughSlider.Value = s.Value;
            }
            bool on = s.On && !_left && SeeThroughKey != null;
            if (on && _sight == null)
            {
                _sight = WorldStage.Current?.SeeThrough(ItemId, Picture, s.Value);
                if (_sight != null) _sight.Tapped += () => SeeThroughStep(ItemSeeThroughRule.Event.PieceTap);
            }
            else if (!on && _sight != null) { _sight.Dispose(); _sight = null; }
            if (_sight != null) _sight.Amount = s.Value;
            View.Root.EnableInClassList(SeeThroughClass, _sight != null);
            Commands.Form = _sight != null || IsFull ? TsCommandRows.One : ItemBlock.Kind == "stage" ? TsCommandRows.Banded : TsCommandRows.Floors;
            Head.Surface = _sight != null || IsFull ? TsPanelBar.Floating : TsPanelBar.Auto;
            TsSurface.Off(ItemBlock, _sight != null || IsFull);
            PassThrough();
            if (_laid != null && (_sight != null) == (_lent != null)) PlaceBlock();
        }

        private void ShowGround()
        {
            bool full = IsFull && !_left;
            if (full) _fullHold ??= WorldStage.Current?.Hold();
            else { _fullHold?.Dispose(); _fullHold = null; }
            bool picture = full && Picture != null && (WorldStage.Current?.Ground ?? WorldGround.Photo) == WorldGround.Photo;
            if (!picture) { Ground.RemoveFromHierarchy(); Ground.Clear(); return; }
            if (Ground.parent != View.Page) View.Page.Insert(0, Ground);
            Ground.Show(Picture, new Vector4(1f, 1f, 0f, 0f), new Vector4(1f, 1f, 1f, 0f));
        }

        public bool LeaveFull()
        {
            if (!IsFull) return false;
            ToggleFull();
            return true;
        }

        public void ToggleFull()
        {
            if (!IsFull)
            {
                State.BeforeFull = new ItemPageState { Mode = State.Mode, PanelCm = State.PanelCm, LastCm = State.LastCm, LastMode = State.LastMode, Scroll = State.Scroll };
                State.Full = true;
                _shownAt = Time.realtimeSinceStartup;
            }
            else
            {
                State.Full = false;
                var before = State.BeforeFull;
                State.BeforeFull = null;
                if (before != null)
                {
                    State.Mode = before.Mode;
                    State.PanelCm = before.PanelCm;
                    State.LastCm = before.LastCm;
                    State.LastMode = before.LastMode;
                    State.Scroll = before.Scroll;
                    _scroll.Load(new PageState { Scroll = before.Scroll });
                }
            }
            _labelsDecided = false;
            View.Root.RemoveFromClassList(NoLabelsClass);
            KeysBack();
            ShowFull();
            ShowMode();
            FullChanged?.Invoke(IsFull);
        }

        public void ShowPanel()
        {
            if (!PanelHidden) return;
            string mode = State.LastMode == ItemSplitRule.Hidden || State.LastMode == "" ? ItemSplitRule.Rest : State.LastMode;
            if (mode == ItemSplitRule.Rest && Room.RestHides) mode = ItemSplitRule.Max;
            Rest(mode, mode == ItemSplitRule.Free ? DockHeightRule.ToPt(State.LastCm) : ItemSplitRule.HeightOf(Room, mode, 0f), true);
        }

        public void HidePanel() => Rest(ItemSplitRule.Hidden, 0f, true);

        public void PlayFirst(bool scrollTo, bool playFirst)
        {
            if (PlayList.Rows.Count == 0) return;
            ShowPanel();
            if (playFirst)
            {
                PlayList.Play(0);
                PlayList.Open(0, true);
            }
            if (scrollTo) GlideWhenLaid(PlayList);
        }

        public void RevealPoint(int index)
        {
            ShowPanel();
            GlideWhenLaid(index >= 0 && index < Points.Entries.Count ? Points.Entries[index] : Points);
        }

        private void GlideWhenLaid(VisualElement target, int tries = 20)
        {
            Panel.Scroll.schedule.Execute(() =>
            {
                bool laid = !float.IsNaN(target.layout.height) && target.layout.height > 0f && Panel.Scroll.verticalScroller.highValue > 0f;
                if (!laid && tries > 0) GlideWhenLaid(target, tries - 1);
                else Panel.Glide(() => target.worldBound.y - Panel.Scroll.contentContainer.worldBound.y - Mathf.Max(0f, Panel.Chevron.worldBound.yMax - Panel.Scroll.worldBound.yMin));
            }).ExecuteLater(ClockMs / 2);
        }

        public void OpenIn(PagePlace wanted) => SetPlace(PagePlaceRule.Open(wanted, Takes, WorldStage.Current != null));

        public void TogglePlace()
        {
            var to = PagePlaceRule.Toggle(Place, Takes, WorldStage.Current != null);
            if (to == Place) return;
            SetPlace(to);
            PlaceChanged?.Invoke(Place);
        }

        public void UseFace(Texture frame)
        {
            if (_laid != null && frame != null) _laid.Picture = frame;
        }

        public void SetPlace(PagePlace place)
        {
            var b = Stage.worldBound;
            Rect? origin = Stage.panel != null && b.width >= 1f && b.height >= 1f ? b : null;
            Unlay();
            if (place == PagePlace.World && Takes)
                _laid = WorldStage.Current.Lay(new WorldAsk
                {
                    ItemId = ItemId, PlaceId = PlaceId ?? "", Owner = Path.Address, Picture = Picture, Origin = origin,
                    Top = () => ScreenFrame.RectOf(Head), Dock = DockRect,
                });
            if (_laid != null) _laid.Closed += PieceClosed;
            Place = _laid != null ? PagePlace.World : PagePlace.Screen;
            View.Root.EnableInClassList(WorldClass, _laid != null);
            ShowPlace();
            _naturalFor = float.NaN;
            PlaceBlock();
        }

        private void ShowPlace()
        {
            View.SetPlace(Place);
            bool can = Takes;
            View.Bar.OnWhere = can || Place == PagePlace.World ? TogglePlace : null;
            if (_placeInvite != null) _placeInvite.style.display = can && Place != PagePlace.World ? DisplayStyle.Flex : DisplayStyle.None;
            if (_placeKey == null) return;
            _placeKey.Strong = Place == PagePlace.World;
            _placeKey.style.display = can ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void PieceClosed() => View.Page.schedule.Execute(() => { if (!_left && Place == PagePlace.World) SetPlace(PagePlace.Screen); });

        private void Unlay()
        {
            _lent?.Dispose();
            _lent = null;
            _overLent?.Dispose();
            _overLent = null;
            if (_laid == null) return;
            _laid.Closed -= PieceClosed;
            _laid.Dispose();
            _laid = null;
        }

        private void PlaceBlock()
        {
            bool outside = _laid != null && !IsFull && _sight == null;
            if (_laid != null) _laid.Away = IsFull;
            if (outside)
            {
                ItemBlock.RemoveFromHierarchy();
                _lent ??= Commands.LendTo(_laid.Bar);
                _overLent ??= LendOver(_laid.Over);
            }
            else
            {
                _lent?.Dispose();
                _lent = null;
                _overLent?.Dispose();
                _overLent = null;
                if (ItemBlock.parent != Column) Column.Insert(0, ItemBlock);
            }
            Lay();
        }

        private IDisposable LendOver(VisualElement to)
        {
            if (to == null) return null;
            var moved = new System.Collections.Generic.List<(VisualElement Part, VisualElement From, int At)>();
            foreach (var part in new System.Collections.Generic.List<VisualElement>(Over.Children())) moved.Add((part, Over, Over.IndexOf(part)));
            foreach (var part in Stage.Query(className: TsStage.CaptionClass).ToList()) moved.Add((part, part.parent, part.parent.IndexOf(part)));
            foreach (var m in moved) to.Add(m.Part);
            to.AddToClassList(OverWorldClass);
            return new Lent(() =>
            {
                to.RemoveFromClassList(OverWorldClass);
                for (int i = moved.Count - 1; i >= 0; i--)
                {
                    var (part, from, at) = moved[i];
                    if (part.parent != to || from == null) continue;
                    from.Insert(Math.Min(at, from.childCount), part);
                }
            });
        }

        private sealed class Lent : IDisposable
        {
            private Action _back;
            public Lent(Action back) => _back = back;
            public void Dispose() { _back?.Invoke(); _back = null; }
        }

        private ScreenRect? DockRect()
        {
            double l = double.MaxValue, t = double.MaxValue, r = double.MinValue, bottom = double.MinValue;
            foreach (var part in new VisualElement[] { Panel.Root, PanelUp, ItemBar })
            {
                if (ScreenFrame.RectOf(part) is not ScreenRect rect) continue;
                l = Math.Min(l, rect.L);
                t = Math.Min(t, rect.T);
                r = Math.Max(r, rect.L + rect.W);
                bottom = Math.Max(bottom, rect.T + rect.H);
            }
            return r > l && bottom > t ? new ScreenRect(l, t, r - l, bottom - t) : null;
        }

        public void Touched()
        {
            if (!IsFull) return;
            _shownAt = Time.realtimeSinceStartup;
            Step(true);
        }

        private void Rest(string mode, float height, bool animate)
        {
            View.Root.RemoveFromClassList(PullingClass);
            if (mode != ItemSplitRule.Hidden)
            {
                State.LastMode = mode;
                State.LastCm = height / DockHeightRule.PtPerCm;
            }
            State.Mode = mode;
            State.PanelCm = height / DockHeightRule.PtPerCm;
            bool motion = animate && UiMotion.Plays(Panel.Root, MotionRule.Transition);
            _hiding?.Pause();
            _hiding = null;
            if (mode == ItemSplitRule.Hidden && motion)
            {
                Panel.Settle(0f, true);
                _hiding = Panel.Root.schedule.Execute(() => { _hiding = null; ShowMode(); });
                _hiding.ExecuteLater((long)(KitTheme.Number("--ts-duration") * 1000f));
                return;
            }
            View.Root.EnableInClassList(HiddenClass, false);
            Panel.Settle(ItemSplitRule.HeightOf(Room, mode, height), motion);
            ShowMode();
        }

        private void ShowMode()
        {
            View.Root.EnableInClassList(HiddenClass, PanelHidden && !IsFull);
            Lay();
        }

        private void ShowFull()
        {
            View.Root.EnableInClassList(FullClass, IsFull);
            Commands.Form = IsFull || SeeingThrough ? TsCommandRows.One : ItemBlock.Kind == "stage" ? TsCommandRows.Banded : TsCommandRows.Floors;
            Head.Surface = IsFull || SeeingThrough ? TsPanelBar.Floating : TsPanelBar.Auto;
            TsSurface.Off(ItemBlock, IsFull || SeeingThrough);
            PassThrough();
            View.Bar.Spare = IsFull ? _fullLine : "";
            Head.PictureReach = IsFull ? float.PositiveInfinity : float.NaN;
            Head.BringToFront();
            ShowGround();
            if (_fullKey != null) _fullKey.Strong = IsFull;
            Bare = false;
            View.Root.RemoveFromClassList(BareClass);
            _naturalFor = float.NaN;
            PlaceBlock();
        }

        private void Tick()
        {
            if (IsFull) Step(false);
            if (State.SeeThrough.Mode != ItemSeeThroughRule.Mode.Slider) { _idle = 0f; return; }
            _idle += ClockMs / 1000f;
            SeeThroughStep(ItemSeeThroughRule.Event.Idle, _idle);
        }

        private void Step(bool touched)
        {
            var result = ItemFullRule.Of(Time.realtimeSinceStartup - _shownAt, touched, !UiMotion.Plays(View.Root, MotionRule.Transition), FullControlsS);
            View.Root.EnableInClassList(CutClass, result.Cut);
            bool bare = result.View == ItemFullRule.View.Hidden;
            if (bare == Bare) return;
            Bare = bare;
            View.Root.EnableInClassList(BareClass, bare);
            Head.Surface = IsFull && !bare ? TsPanelBar.Floating : TsPanelBar.Auto;
        }

        private void Lay()
        {
            if (_left || Fit == null) return;
            float w = Stage.contentRect.width;
            if (float.IsNaN(w) || w <= 0f) return;
            if (IsFull)
            {
                float h = View.Page.layout.height;
                if (h > 0f) Fit(new Fitting(w, h, true));
                if (!_labelsDecided) Stage.schedule.Execute(DecideLabels);
                return;
            }
            float column = Column.contentRect.height;
            if (float.IsNaN(column) || column <= 0f) return;
            float tallest = KitTheme.Number(TallestToken);
            if (tallest <= 0f) return;
            bool world = Place == PagePlace.World;
            float chrome = world ? 0f : Mathf.Max(0f, Safe(ItemBlock.layout.height) - Safe(Stage.layout.height));
            float bar = ItemBar.resolvedStyle.display == DisplayStyle.None ? 0f : Safe(ItemBar.layout.height) + Safe(ItemBar.resolvedStyle.marginTop);
            float up = PanelHidden ? Safe(PanelUp.layout.height) : 0f;
            float gap = Safe(Panel.Root.resolvedStyle.marginTop);
            if (!Mathf.Approximately(_naturalFor, w) && !world)
            {
                _naturalFor = w;
                _natural = Fit(new Fitting(w, tallest, false));
            }
            float available = column - bar - gap;
            Room = new ItemSplitRule.Room(available, world ? 0f : _natural + chrome, world ? 0f : DockHeightRule.ToPt(KitTheme.Number(BlockMinToken)),
                DockHeightRule.ToPt(KitTheme.Number(HideToken)), DockHeightRule.ToPt(KitTheme.Number(MagnetToken)));
            Panel.Motion.SetStops(new SheetStopRule.Stops(Room.Hide, Room.RestPanel, Room.MaxPanel));
            bool dragging = Panel.Motion.Drag.IsDragging;
            float panel = dragging ? Panel.Motion.TargetHeight : ItemSplitRule.HeightOf(Room, State.Mode, DockHeightRule.ToPt(State.PanelCm));
            if (!dragging && _hiding == null && Mathf.Abs(Panel.Motion.TargetHeight - panel) > 0.5f) Panel.Settle(panel, false);
            if (!dragging && State.Mode == ItemSplitRule.Rest) View.Root.EnableInClassList(HiddenClass, Room.RestHides && !IsFull);
            if (world) return;
            float room = Mathf.Max(0f, available - (PanelHidden && !dragging ? up : panel) - chrome);
            Fit(new Fitting(w, State.Mode == ItemSplitRule.Rest && !dragging ? Mathf.Min(tallest, room) : room, false));
        }

        private void DecideLabels()
        {
            if (!IsFull || _labelsDecided) return;
            float room = Commands.contentRect.width;
            if (float.IsNaN(room) || room <= 0f) return;
            _labelsDecided = true;
            bool drop = Need(Commands.Item) + Need(Commands.All) > room;
            View.Root.EnableInClassList(NoLabelsClass, drop);
            if (drop) Stage.schedule.Execute(FitKeys);
        }

        private void FitKeys()
        {
            float room = Commands.contentRect.width;
            if (!IsFull || float.IsNaN(room) || room <= 0f || Need(Commands.Item) + Need(Commands.All) <= room) return;
            Commands.FitTo(room, 0f);
        }

        private static float Need(VisualElement row)
        {
            float need = 0f;
            foreach (var child in row.Children())
                if (child.resolvedStyle.display == DisplayStyle.Flex && !float.IsNaN(child.layout.width) && !child.ClassListContains(TsCommandRows.Block + "__gap"))
                    need += child.layout.width + child.resolvedStyle.marginLeft + child.resolvedStyle.marginRight;
            return need;
        }

        private void KeysBack()
        {
            foreach (var c in Commands.Item.Children()) c.RemoveFromClassList(TsCommandRows.DroppedClass);
            foreach (var c in Commands.All.Children()) c.RemoveFromClassList(TsCommandRows.DroppedClass);
        }

        private void Restyled(CustomStyleResolvedEvent _)
        {
            _naturalFor = float.NaN;
            Lay();
        }

        private void Leave()
        {
            _left = true;
            _clock.Pause();
            _hiding?.Pause();
            _sight?.Dispose();
            _sight = null;
            Unlay();
            View.SetPlace(PagePlace.Screen);
            View.Bar.OnWhere = null;
            ShowGround();
            View.Page.UnregisterCallback<CustomStyleResolvedEvent>(Restyled);
            foreach (var c in new[] { FullClass, BareClass, CutClass, NoLabelsClass, HiddenClass, PullingClass, WorldClass, SeeThroughClass }) View.Root.RemoveFromClassList(c);
            View.Bar.Spare = "";
        }

        private static float Safe(float v) => float.IsNaN(v) ? 0f : v;

        private static VisualElement Part(VisualElement parent, string name)
        {
            var e = new VisualElement { name = name };
            e.AddToClassList(Block + "__" + name);
            parent?.Add(e);
            return e;
        }
    }
}
