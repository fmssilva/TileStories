using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Explore, the no-camera home (the Lab's screen/explore.js): the kit top bar in its Large form carries the title and its line.
    // While the camera is refused a tonal row asks for it again (camera mark, words, chevron); a tap asks the phone or opens Settings.
    // On the kit's page frame (TsScreen, page form); the safe area pads the whole page.
    public sealed class ExploreView : TsScreen
    {
        public new const string Block = "xp";

        private readonly VisualElement _col;
        private readonly TsTopBar _head;
        private readonly TsText _camTitle, _camLine;
        private readonly Button _cam;

        public TsText Title => _head.LargeTitle;
        public TsTopBar Head => _head;
        public Button CameraRow => _cam;
        public bool CameraRowShown => !_cam.ClassListContains(Block + "__off");

        public ExploreView(bool cameraOff, Action turnOn) : base(PageForm)
        {
            AddToClassList(Block);
            KeepSafe(this);
            pickingMode = PickingMode.Position;
            _col = El(this, "__col");
            _head = new TsTopBar(null, null, null) { name = "xp-bar", Form = TsTopBar.Large };
            _head.AddToClassList(Block + "__bar");
            _col.Add(_head);
            _head.Surface = TsPanelBar.Gradient;
            _head.SetEnd(false, false);
            _cam = new Button(() => turnOn?.Invoke());
            _cam.RemoveFromClassList(Button.ussClassName);
            _cam.AddToClassList(Block + "__cam");
            var disc = El(_cam, "__cam-ic");
            disc.Add(new TsIcon("camera"));
            var words = El(_cam, "__cam-words");
            _camTitle = new TsText("", "body");
            _camTitle.AddToClassList(Block + "__cam-t");
            words.Add(_camTitle);
            _camLine = new TsText("", "caption");
            _camLine.AddToClassList(Block + "__cam-l");
            words.Add(_camLine);
            var chev = TsChevron.Glyph(TsChevron.Right);
            chev.AddToClassList(Block + "__chev");
            _cam.Add(chev);
            _col.Add(_cam);
            SetCameraOff(cameraOff);
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                AppWords.Changed += Fill;
                Fill();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                AppWords.Changed -= Fill;
            });
        }

        public void SetCameraOff(bool off) => _cam.EnableInClassList(Block + "__off", !off);

        private static VisualElement El(VisualElement parent, string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + name);
            parent.Add(e);
            return e;
        }

        private void Fill()
        {
            _head.SetTitle(AppWords.Get("explore_title"));
            _head.Subtitle = AppWords.Get("explore_line");
            _camTitle.Words = AppWords.Get("explore_cam");
            _camLine.Words = AppWords.Get("explore_cam_line");
            UIAccessibility.SetRoleAndLabel(_cam, "button", _camTitle.Words);
        }
    }
}
