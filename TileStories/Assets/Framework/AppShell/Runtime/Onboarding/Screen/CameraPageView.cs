using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The camera's panel: its demo, Turn on the camera, Continue without.
    // The camera's panel (the Lab's guidance/present.js gdPagePaint, page "camera", gdCamDemoHtml; present.css .gdpg-panel; rounds L2f,
    // L3d, L3g): a panel rising from the foot over the wall itself (no backdrop, no top strip, no dots: the camera is not a page), right
    public sealed class CameraPageView : EntryPageView
    {
        public const string OffClass = "cam--off", DirectClass = "cam--direct";
        public const string MarkOnClass = "cam-view__mk--shown", TagOnClass = "cam-view__tag--shown", BandClass = "cam-view__pic";
        public const float ViewRatio = 9f / 16f;

        private readonly VisualElement _art, _view, _off, _words;
        private readonly VisualElement[] _marks = new VisualElement[3];
        private readonly VisualElement _tag;
        private readonly TsText _tagWords, _title, _line;
        private readonly TsButton _allow, _later, _settings, _offGo;
        private TsClock.Stepper _demo;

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
        public int MarksShown { get { int n = 0; foreach (var m in _marks) if (m.ClassListContains(MarkOnClass)) n++; return n; } }
        public bool TagShown => _tag.ClassListContains(TagOnClass);

        public CameraPageView(Texture2D picture, string place, Action allow, Action later, Action settings, Action offGo)
            : base(TsBackdrop.Panel, null)
        {
            AddToClassList("cam");
            UIAccessibility.SetRoleAndLabel(this, "dialog", "");
            var mid = El(Mid.contentContainer, "__fig");
            _art = El(mid, "__art");
            _art.AddToClassList("cam__art");
            _view = new VisualElement { pickingMode = PickingMode.Ignore };
            _view.AddToClassList("cam-view");
            _view.Add(BandPicture(picture));
            string[] at = { "a", "b", "c" };
            for (int i = 0; i < 3; i++)
            {
                var m = new TsPointMarker(i + 1) { pickingMode = PickingMode.Ignore };
                m.AddToClassList("cam-view__mk");
                m.AddToClassList("cam-view__mk--" + at[i]);
                _view.Add(_marks[i] = m);
            }
            _tag = new VisualElement { pickingMode = PickingMode.Ignore };
            _tag.AddToClassList("cam-view__tag");
            var badge = new TsBadge(place ?? "");
            _tagWords = badge.Text;
            _tag.Add(badge);
            _tag.EnableInClassList("cam-view__tag--none", string.IsNullOrEmpty(place));
            _view.Add(_tag);
            _art.Add(_view);
            _view.RegisterCallback<GeometryChangedEvent>(e => _view.style.height = e.newRect.width * ViewRatio);
            _off = new TsIllustration("camera-off");
            _off.AddToClassList("cam__off");
            _art.Add(_off);
            _words = El(mid, "__words-c");
            _title = Text(_words, "display", "__hello");
            _line = Text(_words, "body", "__line");
            _allow = Button(Foot, TsButton.MainAct, allow, "__go");
            _later = Button(Foot, TsButton.AnswerAct, later, "__how");
            _offGo = Button(Foot, TsButton.MainAct, offGo, "__go");
            _settings = Button(Foot, TsButton.AnswerAct, settings, "__how");
            EntrancePart(Body, "rise");
            EntrancePart(_art, "pop");
            EntrancePart(_title, "rise");
            EntrancePart(_line, "fade");
            EntrancePart(Foot, "rise");
            RegisterCallback<AttachToPanelEvent>(_ => StartDemo());
            RegisterCallback<DetachFromPanelEvent>(_ => _demo?.Stop());
            Show(false, false);
        }

        // The band of the wall's picture (the picture scaled up, a strip of its middle in view): the one band the entry pages show,
        // here and in the look page's preview (EntryPreview)
        public static VisualElement BandPicture(Texture2D picture)
        {
            var pic = new VisualElement { pickingMode = PickingMode.Ignore };
            pic.AddToClassList(BandClass);
            if (picture != null) pic.style.backgroundImage = new StyleBackground(picture);
            return pic;
        }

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

        // The demo: the marks pop in one a beat, then the tag, held, then again (the kit's stepper; still on the last step without motion)
        private void StartDemo()
        {
            _demo ??= TsClock.Steps(this, 4, SetBeat);
            _demo.Start();
        }

        public void SetBeat(int b)
        {
            for (int i = 0; i < 3; i++) _marks[i].EnableInClassList(MarkOnClass, i < b);
            _tag.EnableInClassList(TagOnClass, b >= 4);
        }
    }
}
