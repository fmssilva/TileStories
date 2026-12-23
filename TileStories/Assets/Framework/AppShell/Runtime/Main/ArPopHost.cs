// The AR button's pop: notice, lost wall's question, or status panel.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Guide;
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
            UiEffects.Leave(pop, EffectRoles.EnterPanel, pivot: Pivot(), done: Gone);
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
            if (flow != null) flow.GuideSpeaking = GuideSpeaking();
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
            bool visible = _atButton || id == ArStatusRule.Ask && _root.panel != null;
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
            pop.schedule.Execute(() => { if (_open && !_leaving) UiEffects.Enter(pop, EffectRoles.EnterPanel, pivot: Pivot()); });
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

        private void Place()
        {
            if (_root == null) return;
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
            pop.style.right = r.xMax - b.xMax;
        }

        private float Gap => ThemeController.TryResolverFor(_view.Root, out var t) && t.TryPixels("--ts-space-2", out float g) ? g : 8f;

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
                case ArStatusRule.ActSettings: Fold(); AppActions.Current.Run(AppShellActions.Settings, new ActionContext { Host = "main", From = "the AR status panel" }); break;
                default: Fold(); break;
            }
        }

        private static OffWallFlow OffWall => AppLaunchHost.Wall != null && AppLaunchHost.Wall.TryGetComponent(out WorldLayer layer) ? layer.OffWall : null;

        private static bool GuideSpeaking()
        {
            var wall = AppLaunchHost.Wall;
            if (wall == null || !wall.TryGetComponent(out GuideTourHost tour)) return false;
            return tour.Voice?.Player != null && tour.Voice.Player.Speaking || tour.Runner != null && tour.Runner.Playing;
        }

        private void Answer(OffWallAnswer answer)
        {
            OffWall?.Answer(answer);
            _folded = _quiet = ArStatusRule.NoWall;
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
