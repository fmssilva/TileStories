// The picture backdrop: the wall's picture drifting, a drawn veil, Playful's hills.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsBackdrop : VisualElement
    {
        public const string Block = "ts-backdrop";
        public const string Start = "start", Figure = "figure", Words = "words", Panel = "panel";
        public const string FarClass = Block + "__pic--far";
        public const long FirstLegAfterMs = 100;

        private readonly VisualElement _pic;

        public VisualElement Picture => _pic;
        public TsFade Veil { get; }
        public bool Drifting { get; private set; }

        public TsBackdrop(string kind, Texture2D picture)
        {
            AddToClassList(Block);
            AddToClassList(Block + "--" + kind);
            pickingMode = PickingMode.Ignore;
            _pic = Part("__pic");
            if (picture != null) _pic.style.backgroundImage = picture;
            if (kind == Figure) Add(new TsHills());
            Veil = new TsFade();
            Veil.AddToClassList(Block + "__veil");
            Add(Veil);
            _pic.RegisterCallback<TransitionEndEvent>(_ => Flip());
            EventCallback<GeometryChangedEvent> laidOut = null;
            laidOut = _ =>
            {
                _pic.UnregisterCallback(laidOut);
                schedule.Execute(Flip).StartingIn(FirstLegAfterMs);
            };
            _pic.RegisterCallback(laidOut);
            UiMotion.Follow(this, () => { if (UiMotion.Plays(this, MotionRule.AmbientLoop) != Drifting) Flip(); });
        }

        private VisualElement Part(string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + name);
            Add(e);
            return e;
        }

        private void Flip()
        {
            Drifting = UiMotion.Plays(this, MotionRule.AmbientLoop);
            if (!Drifting)
            {
                _pic.RemoveFromClassList(FarClass);
                return;
            }
            _pic.ToggleInClassList(FarClass);
        }
    }
}
