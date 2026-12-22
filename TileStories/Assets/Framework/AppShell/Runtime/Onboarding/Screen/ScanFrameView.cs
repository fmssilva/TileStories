using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // Finding the wall: four breathing corners, then Wall found's lock.
    // The Lab's world/ar-states.js arStartSession, arFrameHtml and ar-states.css (round L3f/L3g): at the camera's Allow the session
    // starts; Finding the wall shows a light shade and four corners in the middle of the screen (between the search and the bar, a wall's
    public sealed class ScanFrameView : VisualElement
    {
        public const string Block = "scan-frame";
        public const string LockClass = Block + "--lock", OutClass = Block + "--out";
        public const long FindingMs = 1800, LockMs = 700;
        public const float TopShare = 0.24f, BottomShare = 0.2f, WidthShare = 0.78f, Aspect = 1.7f, HeightOfWidth = 0.62f;

        private readonly VisualElement _box;
        private readonly TsShowFrame _frame = new() { Look = TsShowFrame.ScanLook };
        private IVisualElementScheduledItem _lock;

        public VisualElement Box => _box;
        public TsShowFrame Frame => _frame;
        public bool Finding { get; private set; } = true;
        public bool Breathing { get; private set; }

        public ScanFrameView()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            var dim = new VisualElement { pickingMode = PickingMode.Ignore };
            dim.AddToClassList(Block + "__dim");
            Add(dim);
            _box = new VisualElement { pickingMode = PickingMode.Ignore };
            _box.AddToClassList(Block + "__box");
            _frame.AddToClassList(Block + "__frame");
            _box.Add(_frame);
            Add(_box);
            RegisterCallback<GeometryChangedEvent>(e => Place(e.newRect.size));
            _frame.RegisterCallback<GeometryChangedEvent>(e => _frame.SetRect(new Rect(Vector2.zero, e.newRect.size)));
            var move = new StylePropertyName("scale");
            _frame.RegisterCallback<TransitionEndEvent>(e => { if (e.target == _frame && e.stylePropertyNames.Contains(move)) Breathe(); });
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                schedule.Execute(Breathe).StartingIn(TsBackdrop.FirstLegAfterMs);
                _lock = schedule.Execute(Found).StartingIn(FindingMs);
            });
        }

        public static ScanFrameView Play(VisualElement layer)
        {
            if (layer == null) return null;
            layer.Query<ScanFrameView>().ForEach(old => old.RemoveFromHierarchy());
            var view = new ScanFrameView();
            layer.Add(view);
            return view;
        }

        public void Found()
        {
            if (!Finding) return;
            Finding = false;
            _lock?.Pause();
            bool still = !(MotionRule.LevelOf(UiMotion.LevelAt(this)) == MotionLevel.Follow);
            AddToClassList(LockClass);
            if (still) RemoveFromHierarchy();
            else schedule.Execute(RemoveFromHierarchy).StartingIn(LockMs);
        }

        private void Breathe()
        {
            Breathing = Finding && UiMotion.Plays(this, MotionRule.AmbientLoop);
            if (!Breathing)
            {
                RemoveFromClassList(OutClass);
                return;
            }
            ToggleInClassList(OutClass);
        }

        private void Place(Vector2 screen)
        {
            if (screen.x <= 0 || screen.y <= 0) return;
            float top = screen.y * TopShare, bottom = screen.y * BottomShare, room = screen.y - top - bottom;
            float w = Mathf.Min(screen.x * WidthShare, room * Aspect), h = Mathf.Min(w * HeightOfWidth, room);
            _box.style.left = (screen.x - w) / 2f;
            _box.style.top = top + (room - h) / 2f;
            _box.style.width = w;
            _box.style.height = h;
        }
    }
}
