// The kit's one tap answer: press look, cue, then the action.
// A tap is the finger's (TapRule): a press that ends where it began answers even when its element moved under the finger meanwhile
// (U-ITEM-BACK: ‹ riding a page's open motion through a slow frame lost the click).
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsTap
    {
        public enum Looks { Style, Shade, None }

        public VisualElement Target { get; }
        public VisualElement Face { get; set; }
        public Looks Look { get; set; }
        public string Cue { get; set; }

        private TsTap(VisualElement target, VisualElement face, Looks look, string cue)
        {
            Target = target;
            Face = face ?? target;
            Look = look;
            Cue = cue;
        }

        public static TsTap Hook(VisualElement target, Action tapped, VisualElement face = null, Looks look = Looks.Style, string cue = UiCueRule.Tap)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            var tap = new TsTap(target, face, look, cue);
            target.RegisterCallback<PointerDownEvent>(tap.Pressed, TrickleDown.TrickleDown);
            tap._answered = () =>
            {
                UiEffects.Feedback(target, tap.Cue);
                tapped?.Invoke();
            };
            if (target is Button button) button.clicked += tap._answered;
            else target.AddManipulator(tap._clickable = Still(tap._answered));
            return tap;
        }

        // A tap on a whole block, a picture or a panel (its role: the block opens, no press face; the cue still answers). Pages use
        // this, never Hook(.., look: Looks.None).
        public static TsTap Block(VisualElement target, Action tapped) => Hook(target, tapped, look: Looks.None);

        // A tap on a line of words that opens (the path line under a title): its press is a shade under the words, never a face.
        public static TsTap Line(VisualElement target, Action tapped) => Hook(target, tapped, look: Looks.Shade);

        public void Unhook()
        {
            Target.UnregisterCallback<PointerDownEvent>(Pressed, TrickleDown.TrickleDown);
            if (Target is Button button) button.clicked -= _answered;
            else if (_clickable != null) Target.RemoveManipulator(_clickable);
            _clickable = null;
        }

        private Action _answered;
        private Clickable _clickable;

        private void Pressed(PointerDownEvent _) => Press();

        public void Press()
        {
            if (Target.enabledInHierarchy && Look == Looks.Style) UiEffects.Play(Face, EffectRoles.Press);
        }

        public static Clickable Still(Action clicked) => new StillClick(clicked);

        private sealed class StillClick : Clickable
        {
            private UnityEngine.Vector2 _down;
            private bool _answered;

            public StillClick(Action clicked) : base(clicked) => clickedWithEventInfo += _ => _answered = true;

            protected override void ProcessDownEvent(EventBase evt, UnityEngine.Vector2 localPosition, int pointerId)
            {
                if (evt is IPointerEvent p) _down = p.position;
                base.ProcessDownEvent(evt, localPosition, pointerId);
            }

            protected override void ProcessUpEvent(EventBase evt, UnityEngine.Vector2 localPosition, int pointerId)
            {
                _answered = false;
                base.ProcessUpEvent(evt, localPosition, pointerId);
                if (_answered || evt is not IPointerEvent p || !target.enabledInHierarchy || target.panel == null) return;
                float screen = target.panel.visualTree.layout.height;
                if (TapRule.IsTap(((UnityEngine.Vector2)p.position - _down).magnitude, 0, screen)) Invoke(evt);
            }
        }
    }
}
