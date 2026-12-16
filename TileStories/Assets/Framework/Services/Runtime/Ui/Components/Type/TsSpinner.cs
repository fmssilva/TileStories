using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The spinner loader: a round track whose accent quarter turns.
    // The spinner (the Lab's components/type.js "states", look spinner: a 3D model, a panorama loading): a round track with its top
    // quarter in the accent, one turn per beat (--ts-duration-slower), linear. Type.uss draws it and the turn (a transition on
    // rotate to a full turn); each beat the turn is put back to its start with no transition and played again. Calm and Reduce
    // Motion still it (ts-motion-calm / ts-motion-reduced on the root).
    [UxmlElement]
    public partial class TsSpinner : TsLoader
    {
        public const string Block = "ts-spinner";
        public const string TurnClass = Block + "--turn";

        private IVisualElementScheduledItem _tick;

        // The spinner turns now (false under Calm and Reduce Motion, and off a panel)
        public bool Turning => Beating;

        public TsSpinner() => AddToClassList(Block);

        protected override void Begin(float beatS, ThemeResolver theme) => _tick = schedule.Execute(Again).Every((long)(beatS * 1000f));

        // Back to the start with no transition, then the turn again on the next tick
        private void Again()
        {
            RemoveFromClassList(TurnClass);
            schedule.Execute(() => { if (Beating) AddToClassList(TurnClass); });
        }

        protected override void Still()
        {
            _tick?.Pause();
            _tick = null;
            RemoveFromClassList(TurnClass);
        }
    }
}
