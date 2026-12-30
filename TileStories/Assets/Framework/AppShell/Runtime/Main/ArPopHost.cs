// The AR button's pop: notice, lost wall's question, found, or status panel.
// U-WC2-8d: a notice the visitor did not ask for (the question, the mark, Found) goes in the system notices' dock, stacked with the others,
// coming and going at once like them; the scan corners breathe while the visitor continues on the lost wall (ScanFrameView Hold) and open when the flow finds it.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public sealed class ArPopHost
    {
        public const string Id = WallRegistrations.MainHintId;

        private readonly ArStatusPanelView _view = new ArStatusPanelView();
        private VisualElement _root;
        private bool _asked, _open, _leaving, _atButton;
        private string _id, _folded, _quiet, _drawn = "";
        private double _t0;
        private OffWallFlow _flow;
        private ScanFrameView _scan;
        private AppNoticesHost _notices;

        public TsIconButton Button { get; set; }
        public System.Func<float> HeadFoot { get; set; }
        public ArStatusPanelView View => _view;
        public bool Asked => _asked && _open;
        public bool Open => _open;
        public string Dot { get; private set; } = "";
        public string StateId => _id;

        public ArPopHost() => _view.Acted += OnActed;

        public void Tap()
        {
            if (_open && !_leaving && (_asked || Settings.form == ArStatusRule.FormState)) { Fold(); return; }
            _asked = true;
            _folded = null;
            _t0 = Now;
            Show(true);
        }

        public void Fold()
        {
            if (!_open || _leaving) return;
            _folded = _id;
            _asked = false;
            _leaving = true;
            var pop = _view.Root;
            if (Docked) Gone();
            else UiEffects.Leave(pop, EffectRoles.EnterPanel, pivot: Pivot(), done: Gone);
        }

        public bool Question => _open && !_leaving && _id == ArStatusRule.Ask;

        public bool CloseQuestion()
        {
            if (!Question) return false;
            Answer(OffWallAnswer.Back);
            return true;
        }

        public void Sync(VisualElement root, bool shows)
        {
            var flow = OffWall;
            Follow(flow, shows);
            if (flow != null) flow.GuideSpeaking = AppUnprompted.GuideSpeaking();
            if (_root != root)
            {
                _root = root;
                root.Add(_view.Root);
                root.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
                _drawn = "";
            }
            var input = Input();
            string id = ArStatusRule.Id(input);
            Dot = ArStatusRule.Dot(input);
            if (id != _id)
            {
                _id = id;
                _t0 = Now;
                if (id != ArStatusRule.NoWall && id != ArStatusRule.Ask) _quiet = null;
                if (!_asked) _folded = id == _quiet ? _quiet : null;
                if (!_asked && _open && !_leaving) Hide();
            }
            input.StateS = Mathf.Max((float)input.StateS, (float)(Now - _t0));
            _atButton = shows && Button != null && Button.panel != null && Button.worldBound.height > 0f;
            bool visible = _atButton || (id == ArStatusRule.Ask || id == ArStatusRule.Found || id == ArStatusRule.NoWall && input.Continuing) && _root.panel != null;
            var notice = ArStatusRule.NoticeOf(input);
            bool wantNotice = notice.Form != "" && _folded != _id;
            bool wantPanel = _asked && Settings.form == ArStatusRule.FormStatus;
            AppUnprompted.Host?.SystemNotice(Id, visible && wantNotice && notice.Form == ArStatusRule.Notice && !wantPanel, notice.Form == ArStatusRule.Mark);

            if (!visible || (!wantPanel && !wantNotice && !_asked))
            {
                if (_open && !_leaving) Hide();
                Paint();
                return;
            }
            string sig = (wantPanel ? "panel" : "notice") + "|" + id + "|" + notice.Form + "|" + notice.Title + "|" + Dot + "|" + AppWords.Language + "|" + input.Offline + input.Slow + input.PackFull;
            if (sig != _drawn && !_leaving)
            {
                _drawn = sig;
                if (wantPanel) _view.ShowPanel(ArStatusRule.PanelOf(input, Settings));
                else if (wantNotice) _view.ShowNotice(notice, notice.Pick && ArStatusRule.OffersPick(input, Settings));
                else _view.Clear();
            }
            Dock(!_asked && !wantPanel && _view.Notice != null && (id == ArStatusRule.Ask || id == ArStatusRule.Found || id == ArStatusRule.NoWall && input.Continuing));
            Place();
            if (!_open && !_leaving && (_view.Notice != null || _view.Panel != null)) Show(false);
            double fold = ArStatusRule.FoldAfterS(id, _asked);
            if (_open && !_leaving && fold >= 0 && Now - _t0 >= fold && notice.Form != ArStatusRule.Mark) Fold();
            Paint();
        }

        public void Reset()
        {
            _asked = _open = _leaving = false;
            _id = _folded = _quiet = null;
            _drawn = "";
            _view.Clear();
            Dock(false);
            Follow(null, false);
            _scan?.RemoveFromHierarchy();
            _scan = null;
        }

        public ScanFrameView Scan => _scan != null && _scan.parent != null ? _scan : null;

        private void Follow(OffWallFlow flow, bool shows)
        {
            if (flow != _flow)
            {
                if (_flow != null) _flow.Found -= OnFound;
                _flow = flow;
                if (_flow != null) _flow.Found += OnFound;
            }
            bool searching = flow != null && flow.Continuing && flow.View == WallView.Lost;
            var layer = AppLaunchHost.Host?.ScreensLayer;
            if (searching && Scan == null && layer != null) _scan = ScanFrameView.Play(layer, true);
            else if (!searching && Scan != null && Scan.Hold) { _scan.RemoveFromHierarchy(); _scan = null; }
            var wall = AppLaunchHost.Wall;
            var ar = wall != null ? WallArSessionHost.Of(wall) : null;
            if (shows && layer != null && ar != null && !ar.Flat && ar.State == ArSessionState.Localising && layer.Q<ScanFrameView>() == null) ScanFrameView.Play(layer);
        }

        private void OnFound()
        {
            var layer = AppLaunchHost.Host?.ScreensLayer;
            if (Scan == null && layer != null) _scan = ScanFrameView.Play(layer, true);
            Scan?.Found();
            _scan = null;
        }

        private static ArPanelSettings Settings => (AppLaunchHost.Settings.main?.arPanel) ?? new ArPanelSettings();

        private static double Now => Time.realtimeSinceStartupAsDouble;

        private void Show(bool fresh)
        {
            _open = true;
            _leaving = false;
            if (fresh) _drawn = "";
            var pop = _view.Root;
            pop.style.display = DisplayStyle.Flex;
            if (Docked) return;
            pop.schedule.Execute(() => { if (_open && !_leaving && !Docked) UiEffects.Enter(pop, EffectRoles.EnterPanel, pivot: Pivot()); });
        }

        private void Hide()
        {
            UiEffects.Driver.Forget(_view.Root);
            _open = _leaving = false;
            _view.Root.style.display = DisplayStyle.None;
            _drawn = "";
            _view.Clear();
        }

        private void Gone()
        {
            _open = _leaving = false;
            UiEffects.Driver.Forget(_view.Root);
            _view.Root.style.display = DisplayStyle.None;
            _view.Root.style.opacity = StyleKeyword.Null;
            _view.Root.style.scale = StyleKeyword.Null;
            _drawn = "";
            _view.Clear();
        }

        private void Paint()
        {
            if (Button == null) return;
            Button.Status = Dot;
            Button.Strong = _open && !_leaving;
            Button.tooltip = AppWords.Get("ar_btn") + " · " + AppWords.Get("ar_st_" + Dot);
        }

        public bool Docked => _view.Root.parent is SystemNoticeDock;

        private void Dock(bool on)
        {
            var pop = _view.Root;
            if (on && _notices == null) _notices = AppNoticesHost.Current;
            var dock = _notices != null ? _notices.Dock : null;
            if (on && dock != null)
            {
                if (pop.parent != dock) dock.Put(Id, pop);
                pop.style.position = Position.Relative;
                pop.style.top = pop.style.left = pop.style.right = StyleKeyword.Null;
                pop.style.width = StyleKeyword.Auto;
                pop.style.maxWidth = StyleKeyword.None;
                pop.style.alignSelf = Align.Stretch;
                return;
            }
            if (pop.parent is not SystemNoticeDock docked || _root == null) return;
            docked.Put(Id, null);
            pop.name = ArStatusPanelView.PopClass;
            pop.RemoveFromClassList(SystemNoticeDock.ItemClass);
            pop.style.position = StyleKeyword.Null;
            pop.style.width = pop.style.maxWidth = StyleKeyword.Null;
            pop.style.alignSelf = StyleKeyword.Null;
            _root.Add(pop);
        }

        private void Place()
        {
            if (_root == null || Docked) return;
            var r = _root.worldBound;
            var pop = _view.Root;
            if (!_atButton)
            {
                float foot = HeadFoot?.Invoke() ?? float.NaN;
                pop.style.top = (float.IsNaN(foot) ? 0f : foot - r.y) + Gap;
                pop.style.left = Gap;
                pop.style.right = Gap;
                return;
            }
            var b = Button.worldBound;
            pop.style.top = b.yMax - r.y + Gap;
            pop.style.left = StyleKeyword.Null;
            pop.style.right = Mathf.Max(Gap, r.xMax - b.xMax); // never past the screen's edge, even if the button were
        }

        private float Gap => ThemeController.TryResolverFor(_view.Root, out var t) && t.TryPixels("--ts-space-2", out float g) ? g : KitTheme.Number("--ts-space-2");

        private Vector2 Pivot()
        {
            var pop = _view.Root.worldBound;
            if (!_atButton) return new Vector2(0.5f, 0f);
            if (Button == null || pop.width <= 0f || pop.height <= 0f) return new Vector2(1f, 0f);
            var c = Button.worldBound.center;
            return new Vector2((c.x - pop.x) / pop.width, (c.y - pop.y) / pop.height);
        }

        private ArStatusInput Input()
        {
            var wall = AppLaunchHost.Wall;
            var ar = wall != null ? WallArSessionHost.Of(wall) : null;
            var net = AppNetwork.Service != null ? AppNetwork.Service.State : NetState.Wifi;
            return new ArStatusInput
            {
                State = ar != null ? ar.State : ArSessionState.Tracking,
                StateS = ar?.Session.Status.StateS ?? 0,
                NoAr = ar != null && ar.NoAr,
                OwnPhoto = AppLaunchHost.OwnPhoto,
                CameraOn = !AppLaunchHost.NoCamMarkDue,
                CameraRefused = AppLaunchHost.NoCamMarkDue && CameraAccess.Port.State == CameraPermission.Denied,
                HintsOn = AppLaunchHost.Settings.main?.hints == null || AppLaunchHost.Settings.main.hints.tracking,
                Offline = net == NetState.Offline,
                Slow = net == NetState.Slow,
                PackFull = AppPacks.Service != null && AppPacks.Service.State == PackState.Done,
                CanRelocalise = false,
                Asking = OffWall != null && OffWall.Asking != "",
                Continuing = OffWall != null && OffWall.Continuing,
                Found = OffWall != null && OffWall.FoundShown,
            };
        }

        private void OnActed(string key)
        {
            switch (key)
            {
                case ArStatusRule.ActPhoto: AppLaunchHost.UseWallPhoto(true); Fold(); break;
                case ArStatusRule.ActLive: AppLaunchHost.UseWallPhoto(false); Fold(); break;
                case ArStatusRule.ActCamera: Fold(); AppLaunchHost.TurnOnCamera(); break;
                case ArStatusRule.ActScreen: Answer(OffWallAnswer.Screen); if (!PathPage.ToScreenHere()) MediaGalleryMount.Current?.ToScreen(); break;
                case ArStatusRule.ActContinue: Answer(OffWallAnswer.Continue); break;
                case ArStatusRule.ActOk: OffWall?.FoundSeen(); break;
                case ArStatusRule.ActSettings: Fold(); AppActions.Current.Run(AppShellActions.Settings, new ActionContext { Host = "main", From = "the AR status panel" }); break;
                default: Fold(); break;
            }
        }

        private static OffWallFlow OffWall => AppLaunchHost.Wall != null && AppLaunchHost.Wall.TryGetComponent(out WorldLayer layer) ? layer.OffWall : null;

        private void Answer(OffWallAnswer answer)
        {
            OffWall?.Answer(answer);
            _folded = _quiet = answer == OffWallAnswer.Screen ? ArStatusRule.NoWall : null;
            _asked = false;
            if (_open && !_leaving) Hide();
        }

        private void OnPointerDown(PointerDownEvent e)
        {
            if (!_asked || !_open || _leaving) return;
            var t = e.target as VisualElement;
            for (var v = t; v != null; v = v.parent)
                if (v == _view.Root || v == Button) return;
            Fold();
        }
    }
}
