using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Explore, the no-camera home: the kit top bar and the camera row.
    // While the camera is refused a kit list row asks for it again (camera mark, words, chevron); a tap asks the phone or opens Settings.
    // On the kit's page frame (TsScreen, page form); the safe area pads the whole page.
    public sealed class ExploreView : TsScreen
    {
        public new const string Block = "xp";

        private readonly VisualElement _col;
        private readonly TsTopBar _head;
        private readonly TsListRow _cam;

        public TsText Title => _head.LargeTitle;
        public TsTopBar Head => _head;
        public TsListRow CameraRow => _cam;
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
            _cam = new TsListRow("", "", "camera") { name = "xp-cam", Trailing = TsChevron.Glyph(TsChevron.Right) };
            _cam.AddToClassList(Block + "__cam");
            _cam.Tapped += () => turnOn?.Invoke();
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
            _cam.Words = AppWords.Get("explore_cam");
            _cam.Line = AppWords.Get("explore_cam_line");
            UIAccessibility.SetRoleAndLabel(_cam, "button", _cam.Words);
        }
    }
}
