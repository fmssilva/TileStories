// The guide's panel (DC-19/41/67): one head, the conversation, the questions and the ask bar, on a TsPanel solid (lit, Live) or ink.
// Placed after the card's hero, floating or over the Mini; it gives way step by step on a low screen (LY2-17/22).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    public enum GuidePanelPlace { Card, Floating, Mini }

    public sealed class GuidePanelState
    {
        public string PlaceName = "";
        public int Minutes;
        public AskContext Context = new AskContext();
        public List<string> Asks = new List<string>();
        public int AsksMost = AskOptions.MostQuestions;
        public AvatarState Avatar = AvatarState.Cta;
        public float Progress;
        public bool Lit = true;
        public bool Field = true;
        public List<(string Key, string Words, string Icon)> Rows = new List<(string, string, string)>();
        public bool Toured = true;
        public IReadOnlyList<GuideThread.Line> Thread = new List<GuideThread.Line>();
        public int ThreadVersion;
        public bool Collapsed;
        public string Saying = "";
        public GuideMood Mood = GuideMood.Rest;
        public float Level;
        public float? ShowAt;
        public bool Paused;
        // The chat's head tools and its foot (V11 mock, G-A): the gear disc beside Down, the grab handle at the top; an ask's icon in its disc
        public bool Gear;
        public bool Grab;
        public Dictionary<string, string> AskIcons = new Dictionary<string, string>();
    }

    public sealed class GuidePanelView : TsPanel
    {
        public new const string Block = "guide-panel";
        public const string ThreadName = "guide-panel-thread", ShowingName = "guide-panel-showing", UpName = "guide-panel-up";
        public const string CollapsedClass = Block + "--collapsed";
        public const int ThreadShown = 6;
        public const string AvatarName = "guide-panel-avatar", LineName = "guide-panel-line", SubName = "guide-panel-sub", CloseName = "guide-panel-close";
        public const string ContextName = "guide-panel-context", TryName = "guide-panel-try", ChipsName = "guide-panel-chips", AskName = "guide-panel-ask";

        private readonly TsText _line = new("", "lead") { name = LineName, enableRichText = true };
        private readonly TsText _sub = new("", "caption") { name = SubName };
        private readonly VisualElement _context = new() { name = ContextName };
        private readonly TsText _contextEyebrow = new("", "eyebrow") { Caps = true }, _contextWords = new("", "label");
        private readonly TsText _try = new("", "eyebrow") { name = TryName, Caps = true, Gold = true };
        private readonly VisualElement _chips = new() { name = ChipsName };
        private readonly VisualElement _rows = new() { name = "guide-panel-rows" };
        private readonly VisualElement _thread = new() { name = ThreadName };
        private readonly TsText _showing = new("", "eyebrow") { name = ShowingName, Caps = true };
        private readonly VisualElement _askRow = new() { name = "guide-panel-ask-row" };
        private readonly VisualElement _headWords;
        private readonly Dictionary<VisualElement, bool> _wanted = new();
        private readonly Dictionary<VisualElement, float> _heights = new();
        private string _drawn = "";

        public const float ThreadMin = 85f, TopGap = 8f;
        public const string LowClass = Block + "--low";
        public int LowStep { get; private set; }

        public GuidePanelView(GuidePanelPlace place) : base("solid")
        {
            Size = "l";
            Place = place;
            name = Block + "-" + place.ToString().ToLowerInvariant();
            AddToClassList(Block);
            AddToClassList(Block + "--" + place.ToString().ToLowerInvariant());

            Head = new VisualElement { name = "guide-panel-head" };
            Head.AddToClassList(Block + "__head");
            Avatar = new TsAvatarButton(place == GuidePanelPlace.Card ? AvatarBadgeRule.L : AvatarBadgeRule.M, () => HeadTapped?.Invoke()) { name = AvatarName };
            MascotProfile.Dress(Avatar.Face);
            Head.Add(Avatar);
            var words = _headWords = new VisualElement();
            words.AddToClassList(Block + "__head-words");
            _showing.AddToClassList(Block + "__showing");
            words.Add(_showing);
            _line.AddToClassList(Block + "__line");
            _line.AddManipulator(new Clickable(() => HeadTapped?.Invoke()));
            _sub.AddToClassList(Block + "__sub");
            words.Add(_line);
            words.Add(_sub);
            Head.Add(words);
            Add(Head);
            if (place != GuidePanelPlace.Card)
            {
                Grabber = new TsGrabber(() => Closed?.Invoke()) { name = GrabName };
                Grabber.AddToClassList(Block + "__grab");
                Grabber.pickingMode = PickingMode.Position;
                Add(Grabber);
                Gear = new TsIconButton("gear", "glass", "s", () => GearTapped?.Invoke()) { name = GearName, tooltip = AppWords.Get("ask_settings") };
                Gear.AddToClassList(Block + "__close");
                Head.Add(Gear);
                Close = new TsIconButton("down", "glass", "s", () => Closed?.Invoke()) { name = CloseName, tooltip = AppWords.Get("dock_small") };
                Close.AddToClassList(Block + "__close");
                Head.Add(Close);
                Up = new TsIconButton("up", "glass", "s", () => UpTapped?.Invoke()) { name = UpName, tooltip = AppWords.Get("ask_back_to_chat") };
                Up.AddToClassList(Block + "__close");
                Head.Add(Up);
            }

            _context.AddToClassList(Block + "__context");
            _contextEyebrow.AddToClassList(Block + "__eyebrow");
            _contextWords.AddToClassList(Block + "__context-words");
            _context.Add(_contextEyebrow);
            _context.Add(_contextWords);
            Add(_context);
            _thread.AddToClassList(Block + "__thread");
            _thread.RegisterCallback<GeometryChangedEvent>(_ => Fold());
            Add(_thread);
            _try.AddToClassList(Block + "__eyebrow");
            Add(_try);
            _chips.AddToClassList(Block + "__chips");
            _chips.RegisterCallback<GeometryChangedEvent>(_ => FitChips());
            Add(_chips);
            _rows.AddToClassList(Block + "__rows");
            Add(_rows);

            AskBar = new TsField("search", AppWords.Get("ask_bar_ph"))
            {
                name = AskName, PlaceholderShort = AppWords.Get("ask_bar_ph_short"), Lines = FieldLinesRule.UpTo, Lift = "raised",
            };
            AskBar.AddToClassList(Block + "__ask");
            // - the card's ask bar speaks the short words (V11 card «Ask me anything»); the chat's the long ones where they fit (DC-104)
            if (place == GuidePanelPlace.Card) AskBar.Placeholder = AppWords.Get("ask_bar_ph_short");
            AskBar.AddAskTools(words => { if (!string.IsNullOrWhiteSpace(words)) Asked?.Invoke(words); });
            _askRow.AddToClassList(Block + "__ask-row");
            _askRow.Add(AskBar);
            Add(_askRow);
            RegisterCallback<GeometryChangedEvent>(_ => FitLow());
            // - the underline's ink is the theme's: a panel shown before it was attached draws it again once it is (G-A)
            RegisterCallback<AttachToPanelEvent>(_ => { if (_last != null) Show(_last); });
            Recorder = new TsVoiceRecorder { name = "guide-panel-recorder" };
            MascotProfile.Dress(Recorder.Avatar.Face);
            AskBar.MicPressed += e => Recorder.Begin(e);
            Recorder.Sent += _ => VoiceSent?.Invoke();
            hierarchy.Add(Recorder);
        }

        public GuidePanelPlace Place { get; }
        public new VisualElement Head { get; }
        public TsAvatarButton Avatar { get; }
        public Label Line => _line;
        public Label Sub => _sub;
        public TsIconButton Close { get; }
        public TsIconButton Gear { get; }
        public TsGrabber Grabber { get; }
        public const string GearName = "guide-panel-gear", GrabName = "guide-panel-grab";
        public TsIconButton Up { get; }
        public VisualElement Thread => _thread;
        public Label Showing => _showing;
        public bool Collapsed => ClassListContains(CollapsedClass);
        public VisualElement Context => _context;
        public Label ContextEyebrow => _contextEyebrow;
        public Label ContextWords => _contextWords;
        public Label TryAsking => _try;
        public VisualElement Chips => _chips;
        public VisualElement Rows => _rows;
        public TsField AskBar { get; }
        public TsVoiceRecorder Recorder { get; }
        public IReadOnlyList<TsChip> AskChips => _chips.Query<TsChip>().ToList();

        public event Action HeadTapped;
        public event Action Closed;
        public event Action<string> Asked;
        public event Action VoiceSent;
        public event Action<string> RowTapped;
        public event Action UpTapped;
        public event Action GearTapped;

        public bool FocusAsk()
        {
            if (AskBar.resolvedStyle.display == DisplayStyle.None || AskBar.panel == null) return false;
            AskBar.Input.Focus();
            return true;
        }

        public void Show(GuidePanelState s)
        {
            s ??= new GuidePanelState();
            _last = s;
            Live = s.Lit;
            SetMood(s.Mood, s.Level, s.ShowAt);
            if (LiveLayer != null) LiveLayer.Paused = s.Paused;
            bool answering = Answering(s);
            var avatar = answering && s.Avatar == AvatarState.Cta ? AvatarState.Talk : s.Avatar;
            Avatar.State = avatar;
            Avatar.Progress = s.Progress;
            Avatar.tooltip = AppWords.Get(AvatarBadgeRule.Word(avatar));
            var line = AskContextRule.Line(s.Context);
            string sig = string.Join("|", s.PlaceName, s.Minutes, s.Lit, s.Field, answering, line.EyebrowKey, line.Words, string.Join("^", s.Asks ?? new List<string>()), string.Join("^", (s.AskIcons ?? new Dictionary<string, string>()).Select(a => a.Key + a.Value)), s.Gear, s.Grab,
                string.Join("^", (s.Rows ?? new List<(string, string, string)>()).Select(r => r.Key + r.Words)), AppWords.Get("ask_cta_line"),
                s.Toured, s.ThreadVersion, s.Collapsed, s.Saying, LinkInk());
            if (sig == _drawn) return;
            _drawn = sig;
            Kind = s.Lit ? "solid" : "ink";
            Cta = s.Lit;
            EnableInClassList(CollapsedClass, s.Collapsed);
            if (Close != null) Show(Close, !s.Collapsed);
            if (Gear != null) Show(Gear, s.Gear && !s.Collapsed);
            if (Grabber != null) Show(Grabber, s.Grab && !s.Collapsed);
            EnableInClassList(Block + "--grab", Grabber != null && s.Grab && !s.Collapsed);
            if (Up != null) Show(Up, s.Collapsed);
            _showing.Words = AppWords.Get("ask_showing");
            Show(_showing, s.Collapsed);
            Show(_sub, !s.Collapsed);
            string head = AppWords.Get(s.Toured ? "ask_cta_line" : "ask_cta_line_poor").Replace("{place}", s.PlaceName ?? "");
            _line.Words = s.Collapsed ? s.Saying ?? "" : answering ? AppWords.Get("ask_answering")
                : (LinkInk() is string ink ? "<u color=#" + ink + ">" : "<u>") + head + "</u>";
            DrawThread(s.Thread);
            if (s.Collapsed)
            {
                foreach (var e in new[] { _context, _thread, _try, _chips, _rows, (VisualElement)AskBar }) Show(e, false);
                return;
            }
            string guide = AppWords.Get("fab_label").Replace("{name}", AppWords.Get(CardStrings.Keys.MascotCalled));
            _sub.Words = s.Minutes > 0 && !answering ? AppWords.Get("ask_head_min").Replace("{0}", s.Minutes.ToString()) + " · " + guide : guide;
            _contextEyebrow.Words = line.EyebrowKey != "" ? AppWords.Get(line.EyebrowKey) : "";
            _contextWords.Words = line.Words;
            bool chat = s.Thread != null && s.Thread.Count > 0;
            Show(_context, line.Words != "" && (Place != GuidePanelPlace.Card || chat));
            var asks = s.Asks ?? new List<string>();
            _try.Words = AppWords.Get("ask_try");
            Show(_try, asks.Count > 0 && Place == GuidePanelPlace.Card && !chat);
            _chips.Clear();
            _fitKey = null;
            _most = s.AsksMost;
            foreach (string q in asks)
            {
                string words = q;
                var chip = new TsChip(words, "suggestion", false, () => PutInField(words));
                if (s.AskIcons != null && s.AskIcons.TryGetValue(q, out string icon)) { chip.Icon = icon; chip.IconDisc = true; }
                chip.AddToClassList(Block + "__chip");
                if (_chips.childCount == 0) chip.AddToClassList(Block + "__chip--first");
                chip.RegisterCallback<GeometryChangedEvent>(_ => FitChips());
                _chips.Add(chip);
            }
            Show(_chips, asks.Count > 0);
            _rows.Clear();
            foreach (var r in s.Rows ?? new List<(string, string, string)>())
            {
                string key = r.Key;
                var row = new TsListRow(r.Words, "", r.Icon) { name = "guide-panel-row-" + key };
                row.Tapped += () => RowTapped?.Invoke(key);
                _rows.Add(row);
            }
            Show(_rows, _rows.childCount > 0);
            Show(AskBar, s.Field);
        }

        public static bool Answering(GuidePanelState s) =>
            !s.Collapsed && s.Thread != null && s.Thread.Count > 0 && (s.Mood == GuideMood.Speak || s.Mood == GuideMood.Think);

        // The Guide line's underline: the theme's thin gold line (V11 mock rgba(242,181,68,.6)); read once the panel is on a themed root
        public const string LinkToken = "--ts-link-line";
        public const float LinkShare = 1f;
        private GuidePanelState _last;

        private string LinkInk()
        {
            if (!ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(LinkToken, out var gold)) return null;
            gold.a *= LinkShare;
            return UnityEngine.ColorUtility.ToHtmlStringRGBA(gold);
        }

        public TextElement SayingText => Collapsed ? _line : null;
        public TextElement LastGuideBubble { get; private set; }

        private void DrawThread(IReadOnlyList<GuideThread.Line> lines)
        {
            _thread.Clear();
            LastGuideBubble = null;
            lines ??= new List<GuideThread.Line>();
            foreach (var l in lines.Skip(Math.Max(0, lines.Count - ThreadShown)))
            {
                var bubble = l.Kind == GuideThread.Kind.Showed
                    ? new TsBubble(AppWords.Get("ask_showed").Replace("{what}", l.Words), "none") { Note = true, Unsigned = true, Picture = l.Picture }
                    : new TsBubble(l.Words, "none", "solid", AppWords.Get(CardStrings.Keys.MascotCalled)) { Mine = l.Kind == GuideThread.Kind.Visitor, Unsigned = l.Kind == GuideThread.Kind.Visitor };
                bubble.Flat = true;
                bubble.AddToClassList(Block + "__bubble");
                if (l.Kind == GuideThread.Kind.Guide)
                {
                    LastGuideBubble = bubble.WordsText;
                    bubble.AddToClassList(Block + "__bubble--azu");
                }
                bubble.RegisterCallback<GeometryChangedEvent>(_ => Fold());
                _thread.Add(bubble);
            }
            Show(_thread, _thread.childCount > 0);
        }

        // The fold (AT-247, V11): a low panel's conversation shrinks from its top (the newest lines stay); a message the fold would cut
        // is not drawn, empty space under the context as the mockup's fade leaves it -- never half a message
        private void Fold()
        {
            bool low = ClassListContains(LowClass);
            foreach (var b in _thread.Children())
                b.style.visibility = low && !float.IsNaN(b.layout.yMin) && b.layout.yMin < -0.5f ? Visibility.Hidden : StyleKeyword.Null;
        }

        private int _most = AskOptions.MostQuestions;
        private string _fitKey;

        private void FitChips()
        {
            float room = _chips.contentRect.width;
            if (float.IsNaN(room) || room <= 0f || _chips.childCount == 0) return;
            var chips = _chips.Children().ToList();
            var widths = chips.Select(c => c.layout.width).ToList();
            if (widths.Any(w => float.IsNaN(w) || w <= 0f)) return;
            float gap = chips[0].resolvedStyle.marginRight;
            var pick = FitChipsRule.Pick(widths, room, gap, _most);
            string key = string.Join(",", pick) + "@" + (int)Math.Round(room);
            if (key == _fitKey) return;
            _fitKey = key;
            for (int i = pick.Count - 1; i >= 0; i--) chips[pick[i]].SendToBack();
            for (int i = 0; i < chips.Count; i++) chips[i].style.visibility = pick.Contains(i) ? StyleKeyword.Null : Visibility.Hidden;
        }

        public void PutInField(string words)
        {
            AskBar.Value = words;
            if (AskBar.resolvedStyle.display != DisplayStyle.None) AskBar.Input.Focus();
        }

        private void Show(VisualElement e, bool on)
        {
            _wanted[e] = on;
            e.style.display = on && !Lowered(e) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private bool Lowered(VisualElement e) =>
            (LowStep >= 1 && (e == _try || e == _chips)) || (LowStep >= 2 && e == _context) || (LowStep >= 3 && e == LastToGo);

        private VisualElement LastToGo => Place == GuidePanelPlace.Card ? _askRow : Head;

        private bool Wanted(VisualElement e) => !_wanted.TryGetValue(e, out bool on) || on;

        private float HeightOf(VisualElement e)
        {
            if (e.resolvedStyle.display == DisplayStyle.Flex && !float.IsNaN(e.layout.height))
                _heights[e] = e.layout.height + e.resolvedStyle.marginTop + e.resolvedStyle.marginBottom;
            return Wanted(e) && _heights.TryGetValue(e, out float h) ? h : 0f;
        }

        public Func<float> TopLimit { get; set; }
        public Func<float> RoomCap { get; set; }

        private void FitLow()
        {
            if (panel == null || float.IsNaN(layout.height)) return;
            if (Place == GuidePanelPlace.Card)
            {
                FitCard();
                return;
            }
            float top = TopLimit?.Invoke() ?? float.NaN;
            if (float.IsNaN(top)) top = panel.visualTree.worldBound.yMin;
            float cap = RoomCap?.Invoke() ?? float.NaN;
            float tryH = HeightOf(_try) + HeightOf(_chips), contextH = HeightOf(_context), headH = HeightOf(Head);
            float threadH = 0f;
            foreach (var b in _thread.Children()) threadH += b.layout.height + b.resolvedStyle.marginTop + b.resolvedStyle.marginBottom;
            if (_thread.resolvedStyle.display == DisplayStyle.Flex) threadH += _thread.resolvedStyle.marginBottom;
            float room = worldBound.yMax - top - TopGap;
            if (!float.IsNaN(cap) && cap > 0f) room = Math.Min(room, cap);
            float natural = PanelNatural(tryH, contextH, headH, threadH);
            int step = Collapsed ? 0 : LowStepFor(room, natural, threadH, tryH, contextH, headH, true);
            // - LY2-17: the conversation shrinks from its top first (down to its minimum), every row kept; then the rows go step by step
            bool tight = !Collapsed && natural > room;
            if (step == LowStep && tight == ClassListContains(LowClass)) return;
            LowStep = step;
            EnableInClassList(LowClass, step > 0 || tight);
            Fold();
            foreach (var e in new[] { _try, _chips, _context, Head }) Show(e, Wanted(e));
            if (step >= 3)
            {
                _askRow.Insert(0, Avatar);
                if (Close != null) _askRow.Add(Close);
            }
            else if (Avatar.parent != Head)
            {
                Head.Insert(0, Avatar);
                if (Close != null) Head.Insert(Head.IndexOf(_headWords) + 1, Close);
            }
            style.maxHeight = step > 0 || tight ? room : !float.IsNaN(cap) && cap > 0f ? cap : StyleKeyword.Null;
        }

        public void FitCard()
        {
            if (Place != GuidePanelPlace.Card || panel == null) return;
            float room = RoomCap?.Invoke() ?? float.NaN;
            float tryH = HeightOf(_try) + HeightOf(_chips), contextH = HeightOf(_context), headH = HeightOf(Head), askH = HeightOf(_askRow);
            float threadH = HeightOf(_thread);
            int step = Collapsed || float.IsNaN(room) ? 0 : LowStepFor(room, PanelNatural(tryH, contextH, headH, threadH), threadH, tryH, contextH, askH);
            if (step == LowStep) return;
            LowStep = step;
            EnableInClassList(LowClass, step > 0);
            foreach (var e in new[] { _try, _chips, _context, _askRow }) Show(e, Wanted(e));
            Head.style.marginBottom = step >= 3 && !Wanted(_thread) && !Wanted(_rows) ? new StyleLength(0f) : new StyleLength(StyleKeyword.Null);
        }

        private float PanelNatural(float tryH, float contextH, float headH, float threadH)
        {
            float shown = resolvedStyle.paddingTop + resolvedStyle.paddingBottom + resolvedStyle.borderTopWidth + resolvedStyle.borderBottomWidth;
            foreach (var e in new[] { _rows, _askRow }) shown += HeightOf(e);
            return shown + tryH + contextH + headH + threadH;
        }

        public static int LowStepFor(float room, float natural, float thread, float tryH, float contextH, float lastH, bool threadFolds = false)
        {
            if (natural <= room) return 0;
            float need = Math.Min(ThreadMin, thread);
            float others = natural - thread;
            if (threadFolds && thread > 0f && room - others >= need) return 0;
            float[] gone = { tryH, tryH + contextH, tryH + contextH + lastH };
            for (int s = 0; s < gone.Length; s++)
                if (room - (others - gone[s]) >= need) return s + 1;
            return 3;
        }
    }
}
