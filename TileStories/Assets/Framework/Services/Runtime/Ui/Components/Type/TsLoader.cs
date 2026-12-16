using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A loader's beat (U-CL K10, C2-7: the one copy of what the skeleton, the spinner and the tiles shared): one beat
    // (--ts-duration-slower) read from the theme it sits under, started when it joins a panel or its style resolves (Type.uss declares
    // --loader-beat on each loader so it is told), retimed when the beat changes, still under Calm and Reduce Motion and off a panel.
    // A loader says what moves each beat (Begin) and how it stands still (Still).
    public abstract class TsLoader : VisualElement
    {
        public const string BeatToken = "--ts-duration-slower";

        private float _beat = -1f;

        // The loader moves now (false under Calm and Reduce Motion, and off a panel)
        protected bool Beating { get; private set; }

        protected TsLoader()
        {
            pickingMode = PickingMode.Ignore;
            RegisterCallback<CustomStyleResolvedEvent>(_ => Retime());
            RegisterCallback<AttachToPanelEvent>(_ => schedule.Execute(Retime));
            RegisterCallback<DetachFromPanelEvent>(_ => Stop());
        }

        // Start the moves for a beat of `beatS` seconds (the theme `theme` holds the other timings)
        protected abstract void Begin(float beatS, ThemeResolver theme);

        // Stop every move: the loader stands in its full form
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
            if (TsParts.LoopsStill(this) || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryNumber(BeatToken, out beat) || beat <= 0f)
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
