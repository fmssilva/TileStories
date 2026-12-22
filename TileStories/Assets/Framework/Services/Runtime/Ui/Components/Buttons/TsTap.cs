// The kit's one tap answer: press look, cue, then the action.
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
            target.RegisterCallback<PointerDownEvent>(_ => tap.Press(), TrickleDown.TrickleDown);
            Action answered = () =>
            {
                UiEffects.Feedback(target, tap.Cue);
                tapped?.Invoke();
            };
            if (target is Button button) button.clicked += answered;
            else target.AddManipulator(new Clickable(answered));
            return tap;
        }

        public void Press()
        {
            if (Target.enabledInHierarchy && Look == Looks.Style) UiEffects.Play(Face, EffectRoles.Press);
        }
    }
}
