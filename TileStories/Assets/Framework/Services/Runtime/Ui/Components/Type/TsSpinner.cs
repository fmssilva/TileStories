using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The spinner loader: a round track whose accent quarter turns.
    // The spinner (the Lab's components/type.js "states", look spinner: a 3D model, a panorama loading): a round track with its top
    // quarter in the accent, one turn per beat (--ts-duration-slower), linear. Type.uss draws it and the turn (a transition on
    // rotate to a full turn); each beat the turn is put back to its start with no transition and played again. Calm and Reduce
    // Motion still it (ts-motion-calm / ts-motion-reduced on the root).
    [UxmlElement]
    public partial class TsSpinner : VisualElement
    {
        public const string Block = "ts-spinner";
        public const string TurnClass = Block + "--turn";
        public const string BeatToken = "--ts-duration-slower";

        private IVisualElementScheduledItem _tick;
        private float _beat = -1f;

        // The spinner turns now (false under Calm and Reduce Motion, and off a panel)
        public bool Turning { get; private set; }

        public TsSpinner()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            RegisterCallback<CustomStyleResolvedEvent>(_ => Retime());
            RegisterCallback<AttachToPanelEvent>(_ => schedule.Execute(Retime));
            RegisterCallback<DetachFromPanelEvent>(_ => Stop());
        }

        private void Retime()
        {
            float beat = 0f;
            if (TsParts.LoopsStill(this) || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryNumber(BeatToken, out beat) || beat <= 0f)
            {
                Stop();
                return;
            }
            if (Turning && UnityEngine.Mathf.Approximately(beat, _beat)) return;
            Stop();
            _beat = beat;
            Turning = true;
            _tick = schedule.Execute(Again).Every((long)(beat * 1000f));
        }

        // Back to the start with no transition, then the turn again on the next tick
        private void Again()
        {
            RemoveFromClassList(TurnClass);
            schedule.Execute(() => { if (Turning) AddToClassList(TurnClass); });
        }

        private void Stop()
        {
            Turning = false;
            _beat = -1f;
            _tick?.Pause();
            _tick = null;
            RemoveFromClassList(TurnClass);
        }
    }
}
