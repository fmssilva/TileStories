using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Azu's welcome: the guide, his greeting and question, two ways in.
    // Azu's welcome, the last of the first pages before the camera (the Lab's guidance/present.js gdPagePaint, page "hello"; round L3g):
    // a figure page of the entry's frame. The middle: the guide's figure (MascotFigureView, a still picture), the title (gd_pg_hello_t,
    // his name filled), his line (gd_pg_hello) and his question (gd_pg_ask). The foot: two cards from opposite sides, Guide me (its
    // line the tour's minutes at the visitor's Depth; none until Routes, M10: the line is left out) and On my own (its line), the
    // Choice component's list as the Lab's (gdpg-ways .ts-choice). No Skip:
    // the answer is the way in (AppFlowRule.Entry). The top: the pages' dots and the language chip.
    public sealed class HelloView : EntryPageView
    {
        public const int Guided = 0, Own = 1;

        private readonly TsText _title, _line, _ask;
        private readonly VisualElement _waysSlot;
        private readonly Action _guided, _own;
        private readonly int _minutes;
        private TsChoice _ways;

        public MascotFigureView Figure { get; }
        public TsText Title => _title;
        public TsText Line => _line;
        public TsText Ask => _ask;
        // The two ways in (Guided, Own), rebuilt with the words
        public TsChoice Ways => _ways;
        public Button GuidedButton => _ways?.Q<Button>(className: TsChoice.Block + "__opt");
        public Button OwnButton => _ways != null && _ways.childCount > Own ? _ways[Own] as Button : null;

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
            _ask = Text(mid, "body", "__ask");
            _waysSlot = El(Foot, "__ways");
            EntrancePart(Top, "fade");
            EntrancePart(Figure, "pop");
            EntrancePart(_title, "rise");
            EntrancePart(_line, "fade");
            EntrancePart(_ask, "fade");
            // - the two ways come in from opposite sides (the slot's options alternate: the "side" preset)
            EntrancePart(_waysSlot, "side");
        }

        protected override void Fill()
        {
            if (_waysSlot == null) return;
            string name = AppWords.Get("mascot_called");
            _title.Words = AppWords.Get("gd_pg_hello_t").Replace(TourLineRule.NameSlot, name);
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
        }
    }
}
