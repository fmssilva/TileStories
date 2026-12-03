using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The entry pages' backdrop: the wall's picture, a veil, Playful's hills.
    // The entry pages' backdrop: the wall's picture drifting slowly, a veil of the page's ground, Playful's two hills.
    // The Lab's entryBgHtml and Start's .st-pic. Kinds: start (the picture alone: Start lays its own band), figure (a clear band for
    // a figure, Playful's hills), words (the picture faint behind the words) and panel (none drawn: the camera's panel stands on the wall). The drift is a USS transition on scale whose class
    // flips at each transition's end; the picture is still under Calm and Reduce Motion (the theme's motion level).
    public sealed class EntryBackdrop : VisualElement
    {
        public const string Block = "entry-bg";
        public const string Start = "start", Figure = "figure", Words = "words", Panel = "panel";
        public const string FarClass = Block + "__pic--far";
        // The drift's first leg starts this long after the picture's first layout
        public const long FirstLegAfterMs = 100;

        private readonly VisualElement _pic;

        public VisualElement Picture => _pic;
        // The picture drifts now (false under Calm and Reduce Motion)
        public bool Drifting { get; private set; }

        public EntryBackdrop(string kind, Texture2D picture)
        {
            AddToClassList(Block);
            AddToClassList(Block + "--" + kind);
            pickingMode = PickingMode.Ignore;
            _pic = Part("__pic");
            if (picture != null) _pic.style.backgroundImage = picture;
            Add(new EntryHill("back"));
            Add(new EntryHill("front"));
            Part("__veil");
            _pic.RegisterCallback<TransitionEndEvent>(_ => Flip());
            // - the first leg starts once the picture is laid out with its own style: a class set before its first style pass is
            //   no transition (the picture would jump to the far scale and stay there)
            EventCallback<GeometryChangedEvent> laidOut = null;
            laidOut = _ =>
            {
                _pic.UnregisterCallback(laidOut);
                schedule.Execute(Flip).StartingIn(FirstLegAfterMs);
            };
            _pic.RegisterCallback(laidOut);
        }

        private VisualElement Part(string name)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(Block + name);
            Add(e);
            return e;
        }

        // The drift's next leg: out to the far scale, or back
        private void Flip()
        {
            Drifting = ThemeController.Motion == MotionLevel.Follow;
            if (!Drifting)
            {
                _pic.RemoveFromClassList(FarClass);
                return;
            }
            _pic.ToggleInClassList(FarClass);
        }
    }
}
