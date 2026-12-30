// The page frame: one full screen of one form.
// Its ground (page and paper: the one glass, TsSurface.GlassGround; with a picture backdrop the backdrop lays it over the picture), backdrop and safe area; level 5: its PathPage puts it on the app's path (opens from its button, closes back to it, its body's scroll as left).
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsScreen : VisualElement
    {
        public const string Block = "ts-screen";
        public const string PageForm = "page", PaperForm = "paper", SheetForm = "sheet", OverForm = "over";
        public static readonly string[] Forms = { PageForm, PaperForm, SheetForm, OverForm };
        public const string GroundToken = "--ts-page-ground";

        // The foot over the world (the main screen's bar and its foot controls over the wall or the camera): the kit marks it over the
        // world, so the glass of what it holds keeps no chrome step; the client places it, adds its parts and its own name class only.
        public static VisualElement WorldFoot(string name)
        {
            var foot = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            foot.AddToClassList(Block + "__world-foot");
            foot.AddToClassList(TsSurface.OverWorldClass);
            return foot;
        }

        private string _form = PageForm;
        private TsBackdrop _backdrop;
        private VisualElement _safe, _head, _foot;
        private TsScroll _body;
        private TsSheet _dock;
        private readonly List<(VisualElement Part, bool Top)> _kept = new();
        private bool _onPanel, _aboveFoot;
        private PathPage _path;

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

        [UxmlAttribute] public string ScreenForm { get => _form; set { _form = Array.IndexOf(Forms, value) >= 0 ? value : PageForm; TsParts.Modifier(this, Block, Forms, _form); TsSurface.GlassGround(this, Opaque); if (_backdrop != null) _backdrop.Grounded = Opaque; } }

        public bool Opaque => _form == PageForm || _form == PaperForm;

        public TsBackdrop Backdrop
        {
            get => _backdrop;
            set
            {
                _backdrop?.RemoveFromHierarchy();
                _backdrop = value;
                if (value == null) return;
                Insert(0, value);
                value.Grounded = Opaque; // the ground is seen over the picture, never hidden under it (U-KIT-LAYERS W4c)
            }
        }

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

        public string PathOwner { get; set; }

        public PathPage Path
        {
            get
            {
                if (_path != null) return _path;
                _path = new PathPage(string.IsNullOrEmpty(PathOwner) ? name : PathOwner, this);
                _path.Hide = _path.Leave;
                return _path;
            }
        }

        public void Open(string address, string kind, VisualElement origin = null, string baseAddress = "") => Path.Enter(address, kind, origin, baseAddress);

        public void Close() => Path.Close();

        public VisualElement PageHead { get { Frame(); return _head; } }
        public TsScroll PageBody { get { Frame(); return _body; } }
        public VisualElement PageFoot { get { Frame(); return _foot; } }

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

        [UxmlAttribute] public bool DockAboveFoot { get => _aboveFoot; set { _aboveFoot = value; FitDock(); } }

        private void FitDock()
        {
            if (_dock == null) return;
            float top = _foot == null ? float.NaN : _foot.worldBound.yMin - worldBound.yMin, height = layout.height;
            _dock.style.bottom = _aboveFoot && !float.IsNaN(top) && !float.IsNaN(height) && height > 0f
                ? new StyleLength(Math.Max(0f, height - top)) : new StyleLength(StyleKeyword.Null);
        }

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
            Path.Add(new ScrollPart(_body));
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
