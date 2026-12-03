using System;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Explore's head: the title, its line and, while the camera is refused, the row "Turn on the camera".
    // Explore, the no-camera home (the Lab's screen/explore.js; round L3d's r2_xprefused): its head today, its list is M2b6's. The title
    // (explore_title, display) and its line (explore_line); while the camera is refused a tonal row with the camera mark, "Turn on the
    // camera" (explore_cam), its line (explore_cam_line) and a chevron: a tap asks the phone again (else opens its Settings). The safe
    // area pads the column (SafeAreaHelper's insets through ThemeController.Format).
    public sealed class ExploreView : VisualElement
    {
        public const string Block = "xp";

        private readonly VisualElement _col;
        private readonly TsText _title, _line, _camTitle, _camLine;
        private readonly Button _cam;

        public TsText Title => _title;
        public Button CameraRow => _cam;
        public bool CameraRowShown => !_cam.ClassListContains(Block + "__off");

        // cameraOff: the camera refused (the row shows); turnOn: the row's tap
        public ExploreView(bool cameraOff, Action turnOn)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Position;
            _col = El(this, "__col");
            _title = new TsText("", "display");
            _title.AddToClassList(Block + "__t");
            _col.Add(_title);
            _line = new TsText("", "caption");
            _line.AddToClassList(Block + "__l");
            _col.Add(_line);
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
            var chev = new TsIcon("chev");
            chev.AddToClassList(Block + "__chev");
            _cam.Add(chev);
            _col.Add(_cam);
            SetCameraOff(cameraOff);
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                AppWords.Changed += Fill;
                ThemeController.FormatChanged += PadSafe;
                PadSafe();
                Fill();
            });
            RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                AppWords.Changed -= Fill;
                ThemeController.FormatChanged -= PadSafe;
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
            _title.Words = AppWords.Get("explore_title");
            _line.Words = AppWords.Get("explore_line");
            _camTitle.Words = AppWords.Get("explore_cam");
            _camLine.Words = AppWords.Get("explore_cam_line");
            UIAccessibility.SetRoleAndLabel(_cam, "button", _camTitle.Words);
        }

        private void PadSafe()
        {
            var insets = ThemeController.Format != null ? ThemeController.Format.Insets : default;
            // - the root holds the safe area: the column keeps its own gutters (Explore.uss)
            style.paddingLeft = insets.Left;
            style.paddingRight = insets.Right;
            style.paddingTop = insets.Top;
            style.paddingBottom = insets.Bottom;
        }
    }
}
