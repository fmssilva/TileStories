using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Start: the wall's picture large, the app's name and the loader; no button.
    // Start: the wall's picture large, and at the foot the eyebrow, the app's name, its line and the loader (the Lab's screen/start.js
    // startHtml; round L3g: a title moment with no button, every launch, handing over by itself: AppFlowRule.Hold and Ready). The
    // words sit on a band of the page's own ground: Premium a soft ramp (the kit's fade, drawn in the ground), Playful two layered
    // hills. A landscape screen puts the words left and the loader right (Entry.uss on the root's format classes). On the kit's page
    // frame (TsScreen, page form: the app's ground) with its picture backdrop; the words keep inside the safe area, the band full-bleed.
    // Words: the app's word table, redrawn when it changes. Leaving, the band goes first (the words leave, then the picture clears).
    public sealed class StartView : TsScreen, IScreenLeave
    {
        public new const string Block = "st";
        public const int RampUnits = 3;

        private readonly TsText _eyebrow, _title, _line, _loading;
        private readonly VisualElement _safe, _band, _words;
        // The width the title was last fitted to (a new width, new words or a new look fit it again)

        // The band at the foot: the words and the loader (it leaves first)
        public VisualElement Band => _band;
        public TsText Title => _title;
        public TsText Line => _line;
        public TsText LoadingLine => _loading;

        // settings: Loading lines; picture: the wall's
        public StartView(StartScreenSettings settings, Texture2D picture) : base(PageForm)
        {
            settings = settings ?? new StartScreenSettings();
            AddToClassList(Block);
            Backdrop = new TsBackdrop(TsBackdrop.Start, picture);

            var band = _band = El(this, "__in");
            band.Add(new TsHills());
            var ramp = El(band, "__ramp");
            ramp.Add(new TsFade("--ts-start-ramp"));
            for (int i = 0; i < RampUnits; i++) El(ramp, "__unit").AddToClassList(Block + "__unit--" + i);
            El(ramp, "__half");
            El(ramp, "__more");
            var body = El(band, "__body");
            body.Add(new TsFade("--ts-start-ramp-body"));
            _safe = El(body, "__safe");
            KeepSafe(_safe, top: false);
            var col = El(_safe, "__col");

            var words = _words = El(col, "__words");
            words.Add(_eyebrow = new TsText("", "eyebrow"));
            words.Add(_title = new TsText("", "display-xl"));
            _title.AddToClassList(Block + "__title");
            words.Add(_line = new TsText("", "body"));
            _line.AddToClassList(Block + "__line");

            var act = El(col, "__act");
            var load = El(act, "__load");
            load.Add(new TsTiles());
            if (settings.lines)
            {
                load.Add(_loading = new TsText("", "caption"));
                _loading.AddToClassList(Block + "__ld");
            }

            Fill();
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                AppWords.Changed += Fill;
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                AppWords.Changed -= Fill;
            });
        }

        private static VisualElement El(VisualElement parent, string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + name);
            parent.Add(e);
            return e;
        }

        // The words in the visitor's language
        private void Fill()
        {
            _eyebrow.Words = AppWords.Get("start_eyebrow");
            _title.Words = AppWords.Get("start_title");
            _line.Words = AppWords.Get("start_line");
            if (_loading != null) _loading.Words = AppWords.Get("start_loading");
        }

        // The band (the words, the loader) fades away, then `then` (the host clears the picture)
        public void Leave(Action then) => UiMotion.Exit(_band, AppScreensHost.ExitPreset, done: then);
    }
}
