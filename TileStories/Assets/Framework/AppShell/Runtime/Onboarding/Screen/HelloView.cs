using System;
using UnityEngine;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Hello: the guide on the picture's clear band, "Olá!", its line, Let's go, Show me how it works, Skip.
    // Hello, the first of the first pages (the Lab's guidance/present.js gdPagePaint, page "hello"; round L2f): a figure page of the
    // entry's frame. The middle: the guide's figure (MascotFigureView), the title (gd_pg_hello_t) and its line (gd_pg_hello); the foot:
    // Let's go (main), Show me how it works (outline), Skip (text). The top: the pages' dots and the language chip. Entering, the
    // parts follow one another (the top, the figure, the title, the line, then each button).
    public sealed class HelloView : EntryPageView
    {
        private readonly TsText _title, _line;
        private readonly TsButton _go, _how, _skip;

        public MascotFigureView Figure { get; }
        public TsText Title => _title;
        public TsText Line => _line;
        public TsButton GoButton => _go;
        public TsButton HowButton => _how;
        public TsButton SkipButton => _skip;

        public HelloView(Texture2D picture, Action go, Action how, Action skip) : base(EntryBackdrop.Figure, picture)
        {
            AddToClassList("hello");
            UIAccessibility.SetRoleAndLabel(this, "dialog", "");
            var mid = El(Mid.contentContainer, "__fig");
            mid.Add(Figure = new MascotFigureView());
            Figure.AddToClassList(Block + "__figure");
            _title = Text(mid, "display", "__hello");
            _line = Text(mid, "body", "__line");
            _go = Button(Foot, "main", go, "__go");
            _how = Button(Foot, "outline", how, "__how");
            _skip = Button(Foot, "text", skip, "__skip");
            EntrancePart(Top, "fade");
            EntrancePart(Figure, "pop");
            EntrancePart(_title, "rise");
            EntrancePart(_line, "fade");
            EntrancePart(_go, "rise");
            EntrancePart(_how, "rise");
            EntrancePart(_skip, "rise");
        }

        protected override void Fill()
        {
            _title.Words = AppWords.Get("gd_pg_hello_t");
            _line.Words = AppWords.Get("gd_pg_hello");
            UIAccessibility.SetRoleAndLabel(this, "dialog", _title.Words);
            Say(_go, AppWords.Get("gd_pg_go"));
            Say(_how, AppWords.Get("gd_pg_how"));
            Say(_skip, AppWords.Get("gd_pg_skip"));
        }
    }
}
