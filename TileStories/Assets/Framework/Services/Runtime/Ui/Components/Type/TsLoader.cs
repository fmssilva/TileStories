// A loader's beat: the one copy the spinner and tiles share.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public abstract class TsLoader : VisualElement
    {
        public const string BeatToken = "--ts-duration-slower";

        private float _beat = -1f;

        protected bool Beating { get; private set; }

        protected TsLoader()
        {
            pickingMode = PickingMode.Ignore;
            RegisterCallback<CustomStyleResolvedEvent>(_ => Retime());
            RegisterCallback<AttachToPanelEvent>(_ => schedule.Execute(Retime));
            RegisterCallback<DetachFromPanelEvent>(_ => Stop());
            UiMotion.Follow(this, Retime);
        }

        protected abstract void Begin(float beatS, ThemeResolver theme);

        protected abstract void Still();

        protected static VisualElement Part(VisualElement parent, string cls)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            parent.Add(e);
            return e;
        }

        private void Retime()
        {
            float beat = 0f;
            if (!UiMotion.Plays(this, MotionRule.AmbientLoop) || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryNumber(BeatToken, out beat) || beat <= 0f)
            {
                Stop();
                return;
            }
            if (Beating && UnityEngine.Mathf.Approximately(beat, _beat)) return;
            Stop();
            _beat = beat;
            Beating = true;
            Begin(beat, theme);
        }

        private void Stop()
        {
            Beating = false;
            _beat = -1f;
            Still();
        }
    }
}
