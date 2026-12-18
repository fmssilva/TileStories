// The spinner loader: a round track whose accent quarter turns.
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsSpinner : TsLoader
    {
        public const string Block = "ts-spinner";
        public const string TurnClass = Block + "--turn";

        private IVisualElementScheduledItem _tick;

        public bool Turning => Beating;

        public TsSpinner() => AddToClassList(Block);

        protected override void Begin(float beatS, ThemeResolver theme) => _tick = schedule.Execute(Again).Every((long)(beatS * 1000f));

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
