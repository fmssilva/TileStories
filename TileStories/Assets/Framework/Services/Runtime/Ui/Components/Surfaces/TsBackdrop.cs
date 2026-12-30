// The picture backdrop: the wall's picture drifting, a drawn veil, Playful's hills.
// Under a page or paper screen (TsScreen) its words kinds (figure, words) lay the page's one glass ground over the picture, under the hills
// and the veil (U-KIT-LAYERS W4c: the screen's own ground is drawn under this picture, so the words sat on the bare wall); the start keeps its
// picture clear (its ramp is the ground under its words) and the panel kind's words sit on the kit Panel.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsBackdrop : VisualElement
    {
        public const string Block = "ts-backdrop";
        public const string Start = "start", Figure = "figure", Words = "words", Panel = "panel";
        public const string FarClass = Block + "__pic--far", GroundOnClass = Block + "__ground--on";
        public const long FirstLegAfterMs = 100;

        private readonly VisualElement _pic, _ground;
        private readonly bool _words;

        public VisualElement Picture => _pic;
        public TsFade Veil { get; }
        public bool Drifting { get; private set; }
        public VisualElement Ground => _ground;

        // The picture as seen bare (no ground laid over it: a panel kind, or Playful's figure page that reads on its hills); null when grounded.
        public VisualElement BarePicture => _ground.resolvedStyle.display == DisplayStyle.None ? _pic : null;

        // The screen's one glass ground over the picture (TsScreen sets it from its form); only a words kind shows it.
        public bool Grounded
        {
            get => _ground.ClassListContains(GroundOnClass);
            set
            {
                bool on = value && _words;
                _ground.EnableInClassList(GroundOnClass, on);
                TsSurface.GlassGround(_ground, on);
            }
        }

        public TsBackdrop(string kind, Texture2D picture)
        {
            AddToClassList(Block);
            AddToClassList(Block + "--" + kind);
            pickingMode = PickingMode.Ignore;
            _pic = Part("__pic");
            if (picture != null) _pic.style.backgroundImage = picture;
            _words = kind == Figure || kind == Words;
            _ground = Part("__ground");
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
