using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The camera's panel: its demo, Turn on the camera, Continue without camera; refused, two ways.
    // The camera's panel (the Lab's guidance/present.js gdPagePaint, page "camera", gdCamDemoHtml; present.css .gdpg-panel; rounds L2f,
    // L3d, L3g): a panel rising from the foot over the wall itself (no backdrop, no top strip, no dots: the camera is not a page), right
    // after Azu's welcome; the page before it fades away over it. Asking: a 16:9 viewfinder over a band of the wall's picture where
    // three markers appear one after another and the top one opens its name (the wall's first place), on a loop; still with all shown
    // under Calm and Reduce Motion. Then the title (gd_pg_cam_t), its line (gd_pg_cam), Turn on the camera (main: the phone's request)
    // and Continue without camera (outline: the wall's photo, AppFlowRule.CamLater). Refused (and while the phone's Settings are open):
    // the camera-off pictogram on a disc, gd_pg_off_t, gd_pg_off, Continue with the photo (main: AppFlowRule.CamOffGo) and Open Settings
    // (outline). Direct (the pages Off: the phone's request alone): the viewfinder only, no words, no button. The panel enters first
    // (it rises), then its parts, the buttons last. Formats (Camera.uss): a column on a portrait screen (centred, narrower on a
    // tablet), viewfinder | words | buttons on a landscape phone, viewfinder beside the words over two side-by-side buttons on a
    // landscape tablet.
    public sealed class CameraPageView : EntryPageView
    {
        public const string OffClass = "cam--off", DirectClass = "cam--direct";
        public const string MarkOnClass = "cam-view__mk--shown", TagOnClass = "cam-view__tag--shown";
        // The viewfinder's height for its width (16:9)
        public const float ViewRatio = 9f / 16f;
        // The demo's beats (ms): a marker every Beat, the name after the third, the loop again after Hold
        public const long Beat = 600, Hold = 2400;

        private readonly VisualElement _art, _view, _off, _words;
        private readonly VisualElement[] _marks = new VisualElement[3];
        private readonly VisualElement _tag;
        private readonly TsText _tagWords, _title, _line;
        private readonly TsButton _allow, _later, _settings, _offGo;
        private IVisualElementScheduledItem _demo;
        private int _beat;

        public bool Off { get; private set; }
        public bool Direct { get; private set; }
        public VisualElement Viewfinder => _view;
        public VisualElement OffMark => _off;
        public TsText Title => _title;
        public TsText Line => _line;
        public TsButton AllowButton => _allow;
        public TsButton LaterButton => _later;
        public TsButton SettingsButton => _settings;
        public TsButton OffGoButton => _offGo;
        // The demo's markers shown now (0-3) and its name open
        public int MarksShown { get { int n = 0; foreach (var m in _marks) if (m.ClassListContains(MarkOnClass)) n++; return n; } }
        public bool TagShown => _tag.ClassListContains(TagOnClass);

        // place: the name the demo's open marker shows ("" none)
        public CameraPageView(Texture2D picture, string place, Action allow, Action later, Action settings, Action offGo)
            : base(EntryBackdrop.Panel, null)
        {
            AddToClassList("cam");
            UIAccessibility.SetRoleAndLabel(this, "dialog", "");
            var mid = El(Mid.contentContainer, "__fig");
            _art = El(mid, "__art");
            _art.AddToClassList("cam__art");
            _view = new VisualElement { pickingMode = PickingMode.Ignore };
            _view.AddToClassList("cam-view");
            var pic = new VisualElement { pickingMode = PickingMode.Ignore };
            pic.AddToClassList("cam-view__pic");
            if (picture != null) pic.style.backgroundImage = new StyleBackground(picture);
            _view.Add(pic);
            string[] at = { "a", "b", "c" };
            for (int i = 0; i < 3; i++)
            {
                var m = new VisualElement { pickingMode = PickingMode.Ignore };
                m.AddToClassList("cam-view__mk");
                m.AddToClassList("cam-view__mk--" + at[i]);
                _view.Add(_marks[i] = m);
            }
            _tag = new VisualElement { pickingMode = PickingMode.Ignore };
            _tag.AddToClassList("cam-view__tag");
            _tagWords = new TsText(place ?? "", "caption");
            _tagWords.AddToClassList("cam-view__tag-words");
            _tag.Add(_tagWords);
            _tag.EnableInClassList("cam-view__tag--none", string.IsNullOrEmpty(place));
            _view.Add(_tag);
            foreach (string c in new[] { "tl", "tr", "bl", "br" })
            {
                var corner = new VisualElement { pickingMode = PickingMode.Ignore };
                corner.AddToClassList("cam-view__c");
                corner.AddToClassList("cam-view__c--" + c);
                _view.Add(corner);
            }
            _art.Add(_view);
            _view.RegisterCallback<GeometryChangedEvent>(e => _view.style.height = e.newRect.width * ViewRatio);
            _off = new VisualElement { pickingMode = PickingMode.Ignore };
            _off.AddToClassList("cam__off");
            _off.Add(new TsIcon("cameraOff"));
            _art.Add(_off);
            _words = El(mid, "__words-c");
            _title = Text(_words, "display", "__hello");
            _line = Text(_words, "body", "__line");
            _allow = Button(Foot, "main", allow, "__go");
            _later = Button(Foot, "outline-bold", later, "__how");
            _offGo = Button(Foot, "main", offGo, "__go");
            _settings = Button(Foot, "outline-bold", settings, "__how");
            EntrancePart(Body, "rise");
            EntrancePart(_art, "pop");
            EntrancePart(_title, "rise");
            EntrancePart(_line, "fade");
            EntrancePart(Foot, "rise");
            RegisterCallback<AttachToPanelEvent>(_ => StartDemo());
            RegisterCallback<DetachFromPanelEvent>(_ => _demo?.Pause());
            Show(false, false);
        }

        // The page's state: asking (off false) or refused (off true); direct: the phone's request alone (no words, no button)
        public void Show(bool off, bool direct)
        {
            Off = off;
            Direct = direct && !off;
            EnableInClassList(OffClass, Off);
            EnableInClassList(DirectClass, Direct);
            _view.EnableInClassList(Block + "__off", Off);
            _off.EnableInClassList(Block + "__off", !Off);
            _words.EnableInClassList(Block + "__off", Direct);
            _allow.EnableInClassList(Block + "__off", Off || Direct);
            _later.EnableInClassList(Block + "__off", Off || Direct);
            _offGo.EnableInClassList(Block + "__off", !Off);
            _settings.EnableInClassList(Block + "__off", !Off);
            Fill();
        }

        protected override void Fill()
        {
            if (_title == null) return;
            _title.Words = AppWords.Get(Off ? "gd_pg_off_t" : "gd_pg_cam_t");
            _line.Words = AppWords.Get(Off ? "gd_pg_off" : "gd_pg_cam");
            UIAccessibility.SetRoleAndLabel(this, "dialog", _title.Words);
            Say(_allow, AppWords.Get("gd_pg_cam_allow"));
            Say(_later, AppWords.Get("gd_pg_cam_later"));
            Say(_offGo, AppWords.Get("gd_pg_off_go"));
            Say(_settings, AppWords.Get("gd_pg_settings"));
        }

        // The demo: still (all shown) under Calm and Reduce Motion, else a marker each beat, the name, a hold, again
        private void StartDemo()
        {
            _demo?.Pause();
            if (ThemeController.Motion != MotionLevel.Follow)
            {
                SetBeat(4);
                return;
            }
            _beat = 0;
            SetBeat(0);
            _demo = schedule.Execute(Step).Every(Beat);
        }

        private void Step()
        {
            // - beats 1-3 a marker each, 4 the name, then the hold's beats, then from the start
            _beat++;
            if (_beat > 4 + Hold / Beat) _beat = 0;
            SetBeat(Mathf.Min(_beat, 4));
        }

        // Beat `b`: markers 0..b-1 shown, the name from beat 4
        public void SetBeat(int b)
        {
            for (int i = 0; i < 3; i++) _marks[i].EnableInClassList(MarkOnClass, i < b);
            _tag.EnableInClassList(TagOnClass, b >= 4);
        }
    }
}
