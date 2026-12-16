using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The page frame: one full screen of one form, its ground, backdrop and safe area.
    // The App tab's page frame (U-CL K4, KIT-40, AT-13/14): one full-bleed screen in one form, each form with ONE ground token
    // (--ts-page-ground, D-6, set per form in Page.uss): page (the app's ground, --ts-bg: Start, Explore), paper (the first pages' paper,
    // --ts-sheet-open: Hello, Consent, Privacy, Choose, the camera's), sheet (no ground of its own: its head and dock bring the paper, the
    // Sheet page) and over (no ground: a page over what its client paints, the item and card pages). Slots, all on demand: the backdrop
    // (TsBackdrop, always first, full-bleed), the safe area (Safe: padded from the format's insets, the backdrop never), and in it the
    // head (PageHead: a TsTopBar), the body (PageBody: a TsScroll) and the foot (PageFoot: a TsButtonStack or a nav bar), and the Dock (a TsSheet, over the rest;
    // DockAboveFoot: it stands on the foot, the nav bar seen and tappable under it, U-CL A5).
    // KeepSafe pads any other part of the page the same way (a band that stays full-bleed while its words keep inside).
    [UxmlElement]
    public partial class TsScreen : VisualElement
    {
        public const string Block = "ts-screen";
        public const string PageForm = "page", PaperForm = "paper", SheetForm = "sheet", OverForm = "over";
        public static readonly string[] Forms = { PageForm, PaperForm, SheetForm, OverForm };
        public const string GroundToken = "--ts-page-ground";

        private string _form = PageForm;
        private TsBackdrop _backdrop;
        private VisualElement _safe, _head, _foot;
        private TsScroll _body;
        private TsSheet _dock;
        private readonly List<(VisualElement Part, bool Top)> _kept = new();
        private bool _onPanel, _aboveFoot;

        public TsScreen() : this(PageForm) { }

        public TsScreen(string form)
        {
            AddToClassList(Block);
            ScreenForm = form;
            RegisterCallback<GeometryChangedEvent>(_ => FitDock());
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                _onPanel = true;
                ThemeController.FormatChanged += PadKept;
                PadKept();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                _onPanel = false;
                ThemeController.FormatChanged -= PadKept;
            });
        }

        [UxmlAttribute] public string ScreenForm { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : PageForm; TsParts.Modifier(this, Block, Forms, _form); } }

        // The picture behind the page (first child, full-bleed, never padded); null takes it away
        public TsBackdrop Backdrop
        {
            get => _backdrop;
            set
            {
                _backdrop?.RemoveFromHierarchy();
                _backdrop = value;
                if (value != null) Insert(0, value);
            }
        }

        // The safe area: the page's parts keep inside the notch and the home bar
        public VisualElement Safe
        {
            get
            {
                if (_safe != null) return _safe;
                _safe = new VisualElement { pickingMode = PickingMode.Ignore };
                _safe.AddToClassList(Block + "__safe");
                Insert(_backdrop != null ? 1 : 0, _safe);
                KeepSafe(_safe);
                return _safe;
            }
        }

        // The page's head, body and foot in the safe area, top to bottom (made together at the first ask)
        public VisualElement PageHead { get { Frame(); return _head; } }
        public TsScroll PageBody { get { Frame(); return _body; } }
        public VisualElement PageFoot { get { Frame(); return _foot; } }

        // The dock over the page (a TsSheet); null takes it away
        public TsSheet Dock
        {
            get => _dock;
            set
            {
                _dock?.RemoveFromHierarchy();
                _dock = value;
                if (value != null) Add(value);
                FitDock();
            }
        }

        // The dock stands on the foot: its layer ends at the foot's top (the nav bar stays seen and tappable); off = over the whole page
        [UxmlAttribute] public bool DockAboveFoot { get => _aboveFoot; set { _aboveFoot = value; FitDock(); } }

        private void FitDock()
        {
            if (_dock == null) return;
            float top = _foot == null ? float.NaN : _foot.worldBound.yMin - worldBound.yMin, height = layout.height;
            _dock.style.bottom = _aboveFoot && !float.IsNaN(top) && !float.IsNaN(height) && height > 0f
                ? new StyleLength(Math.Max(0f, height - top)) : new StyleLength(StyleKeyword.Null);
        }

        // Pad `part` from the format's insets now and at each format change (`top` false: its top stays, the notch's side is the page's)
        public void KeepSafe(VisualElement part, bool top = true)
        {
            if (part == null) return;
            _kept.RemoveAll(k => k.Part == part);
            _kept.Add((part, top));
            if (_onPanel) Pad(part, top);
        }

        private void Frame()
        {
            if (_head != null) return;
            _head = Slot("__head");
            _body = new TsScroll { FillPage = true };
            _body.AddToClassList(Block + "__body");
            Safe.Add(_body);
            _foot = Slot("__foot");
            _foot.RegisterCallback<GeometryChangedEvent>(_ => FitDock());
        }

        private VisualElement Slot(string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + name);
            Safe.Add(e);
            return e;
        }

        private void PadKept()
        {
            foreach (var (part, top) in _kept) Pad(part, top);
        }

        private static void Pad(VisualElement part, bool top)
        {
            var insets = ThemeController.Format != null ? ThemeController.Format.Insets : default;
            part.style.paddingLeft = insets.Left;
            part.style.paddingRight = insets.Right;
            part.style.paddingBottom = insets.Bottom;
            if (top) part.style.paddingTop = insets.Top;
        }
    }
}
