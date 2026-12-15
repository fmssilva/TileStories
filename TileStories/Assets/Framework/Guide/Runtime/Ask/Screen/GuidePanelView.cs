using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // Where the guide's panel stands (DC-19, DC-20, DC-45): after the card's hero, floating from the button that opened it, over the Mini
    public enum GuidePanelPlace { Card, Floating, Mini }

    // What the panel shows now: the place, the visit's minutes, the guide's state, the context and the questions (its host fills it)
    public sealed class GuidePanelState
    {
        public string PlaceName = "";
        // The visit's minutes (0: none to tell, the line still invites)
        public int Minutes;
        public AskContext Context = new AskContext();
        // The candidate questions in order (the first = the block in view) and how many may stand on the line (FitChipsRule picks)
        public List<string> Asks = new List<string>();
        public int AsksMost = AskOptions.MostQuestions;
        // Cta (no tour: a tap starts it) | Talk (speaking: a tap pauses) | Pause (paused: a tap resumes)
        public AvatarState Avatar = AvatarState.Cta;
        public float Progress;
        // Its look (4.3 > Its look: lit, the App tab's Panel CTA; else ink) and the ask field with its mic (4.3 > Or ask field)
        public bool Lit = true;
        public bool Field = true;
        // Other guide actions the panel offers as rows (the registry's Guide scope, Start the tour aside: the head is it)
        public List<(string Key, string Words, string Icon)> Rows = new List<(string, string, string)>();
        // The place has a visit to show (DC-127: else the head invites a question)
        public bool Toured = true;
        // The conversation on the place (GuideThread; its version redraws it)
        public IReadOnlyList<GuideThread.Line> Thread = new List<GuideThread.Line>();
        public int ThreadVersion;
        // Folded into the guide's Mini while it shows (GuideShowRule): the head alone, "Showing you", the sentence said, Up
        public bool Collapsed;
        public string Saying = "";
        // What the guide does now, as the Live light shows it (DC-153; the host reads it): its mood, the voice level 0..1 while it
        // speaks and the shown thing's side (share of the turn from the top, clockwise) while it shows
        public GuideMood Mood = GuideMood.Rest;
        public float Level;
        public float? ShowAt;
        // DC-199: Azu is flying (MascotJumpView.Flying): the rim's comet stands still
        public bool Paused;
    }

    // The guide's panel (DC-19, DC-41, DC-67; the dc3 prints r02, r03, r10): one head everywhere -- the guide's Avatar button (L on the card,
    // M floating and over the Mini), the line "Tap and I'll show you <place>" (a tap does what the button does, DC-65) and "<n> min ·
    // <name>, your guide"; floating and over the Mini a Down in the top row's inset closes it. The body: the context line first ("You're
    // reading About · Quick facts", DC-46/67), "Try asking" with up to three questions as chips (a tap puts the question in the field), the
    // guide's other action rows, then the ask bar (the App tab's field raised, 1-3 lines, mic <-> Send, the Voice recorder over the panel).
    // The conversation (GuideThread) is the body's lines before the questions, in TsBubble: the visitor's (Mine), the guide's, what it
    // showed (Note, its picture). Folded (the guide's Mini while it shows, DC-85): the head alone, "Showing you" over the sentence said, Up
    // to come back to the conversation.
    // Passive: the host calls Show with the state each frame; nothing is rebuilt while it stays the same.
    public sealed class GuidePanelView : TsPanel
    {
        public new const string Block = "guide-panel";
        public const string ThreadName = "guide-panel-thread", ShowingName = "guide-panel-showing", UpName = "guide-panel-up";
        public const string CollapsedClass = Block + "--collapsed";
        // The conversation's last lines drawn in the panel
        public const int ThreadShown = 6;
        public const string AvatarName = "guide-panel-avatar", LineName = "guide-panel-line", SubName = "guide-panel-sub", CloseName = "guide-panel-close";
        public const string ContextName = "guide-panel-context", TryName = "guide-panel-try", ChipsName = "guide-panel-chips", AskName = "guide-panel-ask";

        private readonly TsText _line = new("", "label") { name = LineName, enableRichText = true };
        private readonly TsText _sub = new("", "caption") { name = SubName };
        private readonly VisualElement _context = new() { name = ContextName };
        private readonly TsText _contextEyebrow = new("", "eyebrow") { Caps = true }, _contextWords = new("", "label");
        private readonly TsText _try = new("", "eyebrow") { name = TryName, Caps = true };
        private readonly VisualElement _chips = new() { name = ChipsName };
        private readonly VisualElement _rows = new() { name = "guide-panel-rows" };
        private readonly VisualElement _thread = new() { name = ThreadName };
        private readonly TsText _showing = new("", "eyebrow") { name = ShowingName, Caps = true };
        private readonly VisualElement _askRow = new() { name = "guide-panel-ask-row" };
        private readonly VisualElement _headWords;
        private readonly Dictionary<VisualElement, bool> _wanted = new();
        private readonly Dictionary<VisualElement, float> _heights = new();
        private string _drawn = "";

        // LY2-17, LY2-22: on a low screen (phone landscape) the conversation keeps at least ThreadMin points; the panel gives way in
        // steps -- 1 the suggested questions, 2 the context line, 3 the head (the Avatar button to the ask bar's left, Down to its right).
        // On the card (the compact side sheet's room, RoomCap) the head stays (LY-10: the invitation in view): step 3 is the ask row, the
        // bar's Guide item then opening the chat
        public const float ThreadMin = 85f, TopGap = 8f;
        public const string LowClass = Block + "--low";
        // The step shown now (0: the whole panel)
        public int LowStep { get; private set; }

        public GuidePanelView(GuidePanelPlace place) : base("solid")
        {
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
                // - DC-67: floating, the Down sits in the top row's inset (the App tab's Panel top row, DC-69)
                Close = new TsIconButton("down", "glass", "s", () => Closed?.Invoke()) { name = CloseName, tooltip = AppWords.Get("dock_small") };
                Close.AddToClassList(Block + "__close");
                Head.Add(Close);
                // - DC-85: folded into the guide's Mini, Up opens the conversation again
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
            AskBar.AddAskTools(words => { if (!string.IsNullOrWhiteSpace(words)) Asked?.Invoke(words); });
            _askRow.AddToClassList(Block + "__ask-row");
            _askRow.Add(AskBar);
            Add(_askRow);
            RegisterCallback<GeometryChangedEvent>(_ => FitLow());
            // - DC-78, DC-84: the mic's press is the Voice recorder's, over the whole panel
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

        // The head (the button or the line): start the visit, pause or resume it (DC-65)
        public event Action HeadTapped;
        // Down (floating, over the Mini): the panel closes
        public event Action Closed;
        // Send on the ask bar: the visitor's question (the Ask's seam, M15)
        public event Action<string> Asked;
        // A spoken question sent from the recorder (its words come with the Ask, M15)
        public event Action VoiceSent;
        // A row tapped: its action key
        public event Action<string> RowTapped;
        // Up on the folded panel (the guide's Mini): the conversation again
        public event Action UpTapped;

        // DC-43: the bar's Guide item with this panel in view puts the visitor in the field
        public bool FocusAsk()
        {
            if (AskBar.resolvedStyle.display == DisplayStyle.None || AskBar.panel == null) return false;
            AskBar.Input.Focus();
            return true;
        }

        public void Show(GuidePanelState s)
        {
            s ??= new GuidePanelState();
            // - DC-150: a lit guide panel is Live (TsLight); the mood moves it every frame, never a rebuild
            Live = s.Lit;
            SetMood(s.Mood, s.Level, s.ShowAt);
            if (LiveLayer != null) LiveLayer.Paused = s.Paused;
            bool answering = Answering(s);
            var avatar = answering && s.Avatar == AvatarState.Cta ? AvatarState.Talk : s.Avatar;
            Avatar.State = avatar;
            Avatar.Progress = s.Progress;
            Avatar.tooltip = AppWords.Get(AvatarBadgeRule.Word(avatar));
            var line = AskContextRule.Line(s.Context);
            string sig = string.Join("|", s.PlaceName, s.Minutes, s.Lit, s.Field, answering, line.EyebrowKey, line.Words, string.Join("^", s.Asks ?? new List<string>()),
                string.Join("^", (s.Rows ?? new List<(string, string, string)>()).Select(r => r.Key + r.Words)), AppWords.Get("ask_cta_line"),
                s.Toured, s.ThreadVersion, s.Collapsed, s.Saying, LinkInk());
            if (sig == _drawn) return;
            _drawn = sig;
            Kind = s.Lit ? "solid" : "ink";
            Cta = s.Lit;
            EnableInClassList(CollapsedClass, s.Collapsed);
            if (Close != null) Show(Close, !s.Collapsed);
            if (Up != null) Show(Up, s.Collapsed);
            _showing.Words = AppWords.Get("ask_showing");
            Show(_showing, s.Collapsed);
            Show(_sub, !s.Collapsed);
            // - DC-127: a place with no visit to show invites a question
            string head = AppWords.Get(s.Toured ? "ask_cta_line" : "ask_cta_line_poor").Replace("{place}", s.PlaceName ?? "");
            // - the invitation underlined as a link (DC-65; LY2 s03/c28: a thin line in the gold, DC-290); folded, the sentence being said in
            //   plain words (the read-along lights it)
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
                chip.AddToClassList(Block + "__chip");
                if (_chips.childCount == 0) chip.AddToClassList(Block + "__chip--first");
                // - new chips do not change the row's size: each one's own layout fits them again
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

        // The head's link line (DC-290): the Gold ink at LinkShare, as the LY2 mockup's thin gold line (RRGGBBAA; null unread: the words' ink)
        public const string LinkToken = "--ts-gold-ink";
        public const float LinkShare = 0.45f;

        private string LinkInk()
        {
            if (!ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(LinkToken, out var gold)) return null;
            gold.a *= LinkShare;
            return UnityEngine.ColorUtility.ToHtmlStringRGBA(gold);
        }

        // Where the guide's words show in the panel (DC-199): folded, the sentence being said; open, the guide's last bubble; else null
        public TextElement SayingText => Collapsed ? _line : null;
        public TextElement LastGuideBubble { get; private set; }

        // The conversation's last lines: the visitor's words (Mine), the guide's, what it showed (Note, with its picture)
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
                bubble.AddToClassList(Block + "__bubble");
                if (l.Kind == GuideThread.Kind.Guide)
                {
                    LastGuideBubble = bubble.WordsText;
                    bubble.AddToClassList(Block + "__bubble--azu");
                }
                _thread.Add(bubble);
            }
            Show(_thread, _thread.childCount > 0);
        }

        // LY2-36, DC-283: the questions that stand on the line are FitChipsRule's pick (the first, then the shortest that fit whole); the others
        // wait after them, hidden (their place and width kept: nothing is cut, no layout loop)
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

        // A suggested question: into the ask field, the visitor there to send or change it
        public void PutInField(string words)
        {
            AskBar.Value = words;
            if (AskBar.resolvedStyle.display != DisplayStyle.None) AskBar.Input.Focus();
        }

        // Shown when its content asks for it and the low step leaves it
        private void Show(VisualElement e, bool on)
        {
            _wanted[e] = on;
            e.style.display = on && !Lowered(e) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private bool Lowered(VisualElement e) =>
            (LowStep >= 1 && (e == _try || e == _chips)) || (LowStep >= 2 && e == _context) || (LowStep >= 3 && e == LastToGo);

        // The third part to give way: the head, on the card the ask row
        private VisualElement LastToGo => Place == GuidePanelPlace.Card ? _askRow : Head;

        private bool Wanted(VisualElement e) => !_wanted.TryGetValue(e, out bool on) || on;

        // The height a part takes with its margins (kept from when it was last drawn: a part given way still counts)
        private float HeightOf(VisualElement e)
        {
            if (e.resolvedStyle.display == DisplayStyle.Flex && !float.IsNaN(e.layout.height))
                _heights[e] = e.layout.height + e.resolvedStyle.marginTop + e.resolvedStyle.marginBottom;
            return Wanted(e) && _heights.TryGetValue(e, out float h) ? h : 0f;
        }

        // LY2-17: the step that leaves the conversation its ThreadMin (or its whole height, when shorter) in the room above the panel's
        // foot; the panel then holds to the room, the oldest lines going under its top
        // The host's limits on a low screen: the world line the panel never rises above (the main screen's top row; null = the screen's top)
        // and the most height it gives the panel (the app's guide panel height; null = none)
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
            int step = Collapsed ? 0 : LowStepFor(room, PanelNatural(tryH, contextH, headH, threadH), threadH, tryH, contextH, headH);
            if (step == LowStep) return;
            LowStep = step;
            EnableInClassList(LowClass, step > 0);
            foreach (var e in new[] { _try, _chips, _context, Head }) Show(e, Wanted(e));
            // - the head's controls to the ask bar's sides (LY2-22): Azu left, Down right; back to the head above step 3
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
            style.maxHeight = step > 0 ? room : !float.IsNaN(cap) && cap > 0f ? cap : StyleKeyword.Null;
        }

        // On the card: the steps that fit the room its host gives (RoomCap; NaN = the whole panel), the panel's height left to its parts.
        // Its host also calls it each frame it shows (the room can change with no change of the panel's own size: the card's hero laid out)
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
            // - the head alone: no gap under it
            Head.style.marginBottom = step >= 3 && !Wanted(_thread) && !Wanted(_rows) ? new StyleLength(0f) : new StyleLength(StyleKeyword.Null);
        }

        // The panel's height with every part it wants drawn (the step-0 panel), from its parts now and the ones given way
        private float PanelNatural(float tryH, float contextH, float headH, float threadH)
        {
            float shown = resolvedStyle.paddingTop + resolvedStyle.paddingBottom + resolvedStyle.borderTopWidth + resolvedStyle.borderBottomWidth;
            foreach (var e in new[] { _rows, _askRow }) shown += HeightOf(e);
            return shown + tryH + contextH + headH + threadH;
        }

        // Pure: the first step whose panel fits `room` with the conversation's minimum (3 when none does); `lastH` = the third part's height
        public static int LowStepFor(float room, float natural, float thread, float tryH, float contextH, float lastH)
        {
            if (natural <= room) return 0;
            float need = Math.Min(ThreadMin, thread);
            float others = natural - thread;
            float[] gone = { tryH, tryH + contextH, tryH + contextH + lastH };
            for (int s = 0; s < gone.Length; s++)
                if (room - (others - gone[s]) >= need) return s + 1;
            return 3;
        }
    }
}
