using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Explore, the no-camera home: the kit top bar and the camera row.
    // While the camera is refused a kit list row asks for it again (camera mark, words, chevron); a tap asks the phone or opens Settings.
    // On the kit's page frame as it is (TsScreen): the Top bar in its head, the row in its body (the frame's gutters, its safe area).
    public sealed class ExploreView : TsScreen
    {
        public new const string Block = "xp";

        private readonly TsTopBar _head;
        private readonly TsListRow _cam;

        public TsText Title => _head.LargeTitle;
        public TsTopBar Head => _head;
        public TsListRow CameraRow => _cam;
        public bool CameraRowShown => _cam.style.display != DisplayStyle.None;

        public ExploreView(bool cameraOff, Action turnOn)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Position;
            _head = new TsTopBar(null, null, null) { name = "xp-bar", Form = TsTopBar.Large };
            PageHead.Add(_head);
            _head.SetEnd(false, false);
            _cam = new TsListRow("", "", "camera") { name = "xp-cam", Trailing = TsChevron.Glyph(TsChevron.Right) };
            _cam.Tapped += () => turnOn?.Invoke();
            var rows = new TsList { name = "xp-rows" };
            rows.Add(_cam);
            PageBody.Add(rows);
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

        public void SetCameraOff(bool off) => _cam.style.display = off ? DisplayStyle.Flex : DisplayStyle.None;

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
