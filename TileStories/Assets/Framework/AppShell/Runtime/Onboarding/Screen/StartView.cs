using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Start: the wall's picture large, and at the foot the eyebrow, the app's name, its line, the loader and Start.
    // The Lab's screen/start.js startHtml. The words sit on a band of the page's own ground: Premium a soft ramp (a ramp sprite
    // tinted with the ground), Playful two layered hills. A first run shows the Start button; a later launch is the loading screen
    // (no button). A landscape screen puts the words left and the loader and Start right (Entry.uss on the root's format classes).
    // Words: the app's word table, redrawn when it changes.
    public sealed class StartView : VisualElement
    {
        public const string Block = "st";
        public const int RampUnits = 3;

        private readonly TsText _eyebrow, _title, _line, _loading;
        private readonly TsButton _go;
        private readonly VisualElement _safe;

        public EntryBackdrop Backdrop { get; }
        public TsText Title => _title;
        public TsText Line => _line;
        public TsText LoadingLine => _loading;
        public TsButton GoButton => _go;

        // settings: Loading lines; first: the Start button shows; picture: the wall's; go: the button's tap
        public StartView(StartScreenSettings settings, bool first, Texture2D picture, Action go)
        {
            settings = settings ?? new StartScreenSettings();
            AddToClassList(Block);
            Add(Backdrop = new EntryBackdrop(EntryBackdrop.Start, picture));

            var band = El(this, "__in");
            band.Add(new EntryHill("back"));
            band.Add(new EntryHill("front"));
            var ramp = El(band, "__ramp");
            for (int i = 0; i < RampUnits; i++) El(ramp, "__unit").AddToClassList(Block + "__unit--" + i);
            El(ramp, "__half");
            El(ramp, "__more");
            var body = El(band, "__body");
            _safe = El(body, "__safe");
            var col = El(_safe, "__col");

            var words = El(col, "__words");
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
            if (first)
            {
                act.Add(_go = new TsButton("", "main", "l", go) { Full = true });
                _go.AddToClassList(Block + "__go");
            }

            Fill();
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                AppWords.Changed += Fill;
                ThemeController.FormatChanged += PadSafe;
                PadSafe();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                AppWords.Changed -= Fill;
                ThemeController.FormatChanged -= PadSafe;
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
            if (_go == null) return;
            _go.Words = AppWords.Get("start_go");
            UIAccessibility.SetRoleAndLabel(_go, "button", _go.Words);
        }

        // Keep the words inside the safe area (the picture and the band stay full-bleed)
        private void PadSafe()
        {
            var insets = ThemeController.Format != null ? ThemeController.Format.Insets : default;
            _safe.style.paddingLeft = insets.Left;
            _safe.style.paddingRight = insets.Right;
            _safe.style.paddingBottom = insets.Bottom;
        }
    }
}
