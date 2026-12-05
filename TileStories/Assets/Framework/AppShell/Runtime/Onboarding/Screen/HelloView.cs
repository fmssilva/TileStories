using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Azu's welcome: the guide, his greeting and question, two ways in.
    // Azu's welcome, the last of the first pages before the camera (the Lab's guidance/present.js gdPagePaint, page "hello"; round L3g):
    // a figure page of the entry's frame. The middle: the guide's figure (MascotFigureView, a still picture), the title (gd_pg_hello_t,
    // his name filled) and his line (gd_pg_hello). The foot: his question (gd_pg_ask), two cards from opposite sides, Guide me (its
    // line the tour's minutes at the visitor's Depth; none until Routes, M10: the line is left out) and On my own (its line), the
    // Choice component's list as the Lab's (gdpg-ways .ts-choice). No Skip:
    // the answer is the way in (AppFlowRule.Entry). The top: the pages' dots and the language chip.
    // Spoken (UseVoice): once on the panel Azu says his line, then his question (HelloVoice); the word being said carries the theme's
    // highlighter (--ts-highlight behind it, underlined: the Lab's read-along light) as rich text on the same label, so nothing re-lays.
    public sealed class HelloView : EntryPageView
    {
        public const int Guided = 0, Own = 1;
        public const string HighlightToken = "--ts-highlight", FormsToken = "--ts-duration-long";
        private static readonly Regex WordRun = new Regex(@"\S+");

        private readonly TsText _title, _line, _ask;
        private readonly VisualElement _waysSlot;
        private readonly Action _guided, _own;
        private readonly int _minutes;
        private TsChoice _ways;
        private HelloVoice _voice;
        private string _said = "";
        private (int Line, int Word) _lit = (-1, -1);

        public MascotFigureView Figure { get; }
        public TsText Title => _title;
        public TsText Line => _line;
        public TsText Ask => _ask;
        // The two ways in (Guided, Own), rebuilt with the words
        public TsChoice Ways => _ways;
        public Button GuidedButton => _ways?.Q<Button>(className: TsChoice.Block + "__opt");
        public Button OwnButton => _ways != null && _ways.childCount > Own ? _ways[Own] as Button : null;
        public HelloVoice Voice => _voice;
        // The word lit now: (line in HelloVoice.Keys order, word), (-1, -1) for none
        public (int Line, int Word) Lit => _lit;

        // guided / own: the two ways in; minutes: the tour's length at the visitor's Depth (0: unknown, the line left out)
        public HelloView(Texture2D picture, Action guided, Action own, int minutes = 0) : base(EntryBackdrop.Figure, picture)
        {
            AddToClassList("hello");
            _guided = guided;
            _own = own;
            _minutes = minutes;
            UIAccessibility.SetRoleAndLabel(this, "dialog", "");
            var mid = El(Mid.contentContainer, "__fig");
            mid.Add(Figure = new MascotFigureView());
            Figure.AddToClassList(Block + "__figure");
            _title = Text(mid, "display", "__hello");
            _line = Text(mid, "body", "__line");
            // - his question heads the foot, over the two ways (the Lab's .gdpg-foot.gdpg-ways > .gdpg-ask): beside the middle in landscape
            _ask = Text(Foot, "body", "__ask");
            _waysSlot = El(Foot, "__ways");
            EntrancePart(Top, "fade");
            EntrancePart(Figure, "pop");
            EntrancePart(_title, "rise");
            EntrancePart(_line, "fade");
            EntrancePart(_ask, "fade");
            // - the two ways come in from opposite sides at once (each card its own index: the "side" preset alternates)
            EntrancePart(_waysSlot, "side", slot => slot.Query<Button>(className: TsChoice.Block + "__opt").ToList());
            // - a restyle (an entrance's class, a theme change) writes the plain words back: the light goes on again after it
            _line.RegisterCallback<CustomStyleResolvedEvent>(_ => ShowLit());
            _ask.RegisterCallback<CustomStyleResolvedEvent>(_ => ShowLit());
            RegisterCallback<DetachFromPanelEvent>(_ => { _voice?.Stop(); _said = ""; });
        }

        // Azu speaks on this page: his line and question through `voice`, each word lit as said
        public void UseVoice(HelloVoice voice)
        {
            _voice?.Stop();
            _voice = voice;
            _said = "";
            if (_voice == null) return;
            _voice.Word += (line, k) => LightWord(line, k);
            _voice.Done += () => LightWord(-1, -1);
            Fill();
        }

        // Light word k of spoken line `line` (the line 0, the question 1); (-1, -1) lights none
        public void LightWord(int line, int k)
        {
            _lit = (line, k);
            ShowLit();
        }

        // Say the page's words when they differ from what he said last (the page shown, the language changed)
        private void Speak()
        {
            if (_voice == null || panel == null) return;
            string said = AppWords.Language + "|" + _line.Words + "|" + _ask.Words;
            if (said == _said) return;
            bool first = _said.Length == 0;
            _said = said;
            LightWord(-1, -1);
            // - the first time he speaks once he has formed (at once under Calm and Reduce Motion), then a beat
            float forms = 0f;
            if (first && ThemeController.Motion == MotionLevel.Follow)
                float.TryParse(UiMotion.TokenReader(this)(FormsToken), NumberStyles.Float, CultureInfo.InvariantCulture, out forms);
            _voice.Say(AppWords.Language, new[] { _line.Words, _ask.Words }, forms + HelloVoice.BeatSeconds);
        }

        private void ShowLit()
        {
            if (_line == null) return;
            _line.text = _lit.Line == 0 ? Marked(_line.Words, _lit.Word) : _line.Words;
            _ask.text = _lit.Line == 1 ? Marked(_ask.Words, _lit.Word) : _ask.Words;
        }

        // The words with word k behind the theme's highlighter (rich text), the spacing as written
        private string Marked(string words, int k)
        {
            if (k < 0 || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryColour(HighlightToken, out Color light)) return words;
            string mark = "<mark=#" + ColorUtility.ToHtmlStringRGBA(light) + "><u>";
            int at = 0;
            return WordRun.Replace(words, m => at++ == k ? mark + m.Value + "</u></mark>" : m.Value);
        }

        protected override void Fill()
        {
            if (_waysSlot == null) return;
            string name = AppWords.Get("mascot_called");
            _title.Words = AppWords.Get("gd_pg_hello_t").Replace(TourPlanRule.NameSlot, name);
            _line.Words = AppWords.Get("gd_pg_hello");
            _ask.Words = AppWords.Get("gd_pg_ask");
            UIAccessibility.SetRoleAndLabel(this, "dialog", _title.Words);
            _waysSlot.Clear();
            _ways = new TsChoice("list");
            string guidedLine = _minutes > 0 ? string.Format(CultureInfo.InvariantCulture, AppWords.Get("gd_pg_guided_l"), _minutes) : "";
            UIAccessibility.SetRoleAndLabel(_ways.AddOption(AppWords.Get("gd_pg_guided"), guidedLine, "tour"), "button", AppWords.Get("gd_pg_guided"));
            UIAccessibility.SetRoleAndLabel(_ways.AddOption(AppWords.Get("gd_pg_own"), AppWords.Get("gd_pg_own_l"), "spark"), "button", AppWords.Get("gd_pg_own"));
            _ways.Picked += i => (i == Guided ? _guided : _own)?.Invoke();
            _waysSlot.Add(_ways);
            ShowLit();
            Speak();
        }
    }
}
