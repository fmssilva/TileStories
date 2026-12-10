using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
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
        public List<string> Asks = new List<string>();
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
        private readonly TsText _contextEyebrow = new("", "eyebrow"), _contextWords = new("", "label");
        private readonly TsText _try = new("", "eyebrow") { name = TryName };
        private readonly VisualElement _chips = new() { name = ChipsName };
        private readonly VisualElement _rows = new() { name = "guide-panel-rows" };
        private readonly VisualElement _thread = new() { name = ThreadName };
        private readonly TsText _showing = new("", "eyebrow") { name = ShowingName };
        private string _drawn = "";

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
            var words = new VisualElement();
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
            Add(_chips);
            _rows.AddToClassList(Block + "__rows");
            Add(_rows);

            AskBar = new TsField("search", AppWords.Get("ask_bar_ph"))
            {
                name = AskName, PlaceholderShort = AppWords.Get("ask_bar_ph_short"), Lines = FieldLinesRule.UpTo, Lift = "raised",
            };
            AskBar.AddToClassList(Block + "__ask");
            AskBar.AddAskTools(words => { if (!string.IsNullOrWhiteSpace(words)) Asked?.Invoke(words); });
            Add(AskBar);
            // - DC-78, DC-84: the mic's press is the Voice recorder's, over the whole panel
            Recorder = new TsVoiceRecorder { name = "guide-panel-recorder" };
            MascotProfile.Dress(Recorder.Avatar.Face);
            AskBar.MicPressed += e => Recorder.Begin(e);
            Recorder.Sent += _ => VoiceSent?.Invoke();
            hierarchy.Add(Recorder);
        }

        public GuidePanelPlace Place { get; }
        public VisualElement Head { get; }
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
            Avatar.State = s.Avatar;
            Avatar.Progress = s.Progress;
            Avatar.tooltip = AppWords.Get(AvatarBadgeRule.Word(s.Avatar));
            var line = AskContextRule.Line(s.Context);
            string sig = string.Join("|", s.PlaceName, s.Minutes, s.Lit, s.Field, line.EyebrowKey, line.Words, string.Join("^", s.Asks ?? new List<string>()),
                string.Join("^", (s.Rows ?? new List<(string, string, string)>()).Select(r => r.Key + r.Words)), AppWords.Get("ask_cta_line"),
                s.Toured, s.ThreadVersion, s.Collapsed, s.Saying);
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
            // - the invitation underlined as a link (DC-65); folded, the sentence being said in plain words (the read-along lights it)
            _line.Words = s.Collapsed ? s.Saying ?? "" : "<u>" + head + "</u>";
            DrawThread(s.Thread);
            if (s.Collapsed)
            {
                foreach (var e in new[] { _context, _thread, _try, _chips, _rows, (VisualElement)AskBar }) Show(e, false);
                return;
            }
            string guide = AppWords.Get("fab_label").Replace("{name}", AppWords.Get(CardStrings.Keys.MascotCalled));
            _sub.Words = s.Minutes > 0 ? AppWords.Get("ask_head_min").Replace("{0}", s.Minutes.ToString()) + " · " + guide : guide;
            _contextEyebrow.Words = line.EyebrowKey != "" ? AppWords.Get(line.EyebrowKey) : "";
            _contextWords.Words = line.Words;
            Show(_context, line.Words != "");
            // - the eyebrow over the questions on the card, where the context line is not there yet (r02); elsewhere the context leads (r03)
            var asks = s.Asks ?? new List<string>();
            _try.Words = AppWords.Get("ask_try");
            Show(_try, asks.Count > 0 && line.Words == "");
            _chips.Clear();
            foreach (string q in asks)
            {
                string words = q;
                var chip = new TsChip(words, "suggestion", false, () => PutInField(words));
                chip.AddToClassList(Block + "__chip");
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
                if (l.Kind == GuideThread.Kind.Guide) LastGuideBubble = bubble.WordsText;
                _thread.Add(bubble);
            }
            Show(_thread, _thread.childCount > 0);
        }

        // A suggested question: into the ask field, the visitor there to send or change it
        public void PutInField(string words)
        {
            AskBar.Value = words;
            if (AskBar.resolvedStyle.display != DisplayStyle.None) AskBar.Input.Focus();
        }

        private static void Show(VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
