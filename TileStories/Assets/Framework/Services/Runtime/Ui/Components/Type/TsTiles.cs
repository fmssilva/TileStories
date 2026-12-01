using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The tiles loader: five azulejo tiles breathing in turn.
    // The tiles loader (the Lab's components/type.js "states", look tiles): five azulejo tiles on the accent, each breathing between
    // faint and full one after another while the screen loads. Type.uss draws them; the beat is the look's --ts-duration-slower (read
    // through ThemeController); Reduce Motion stills them (ts-motion-reduced on the root: no beat).
    [UxmlElement]
    public partial class TsTiles : VisualElement
    {
        public const string Block = "ts-tiles";
        public const int Count = 5;
        public const string BeatToken = "--ts-duration-slower";

        private readonly VisualElement[] _tiles = new VisualElement[Count];
        private IVisualElementScheduledItem _tick;
        private int _step;

        public TsTiles()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            for (int i = 0; i < Count; i++)
            {
                var tile = new VisualElement { pickingMode = PickingMode.Ignore };
                tile.AddToClassList(Block + "__tile");
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.AddToClassList(Block + "__dot");
                tile.Add(dot);
                Add(_tiles[i] = tile);
            }
            RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                float s = 0f;
                bool still = false;
                for (var e = parent; e != null && !still; e = e.parent) still = e.ClassListContains("ts-motion-reduced");
                if (still || !ThemeController.TryResolverFor(this, out var theme) || !theme.TryNumber(BeatToken, out s) || s <= 0f) { _tick?.Pause(); return; }
                _tick ??= schedule.Execute(Step);
                _tick.Every((long)(s * 1000f));
                _tick.Resume();
            });
            RegisterCallback<DetachFromPanelEvent>(_ => _tick?.Pause());
        }

        // The next tile full, the one before it faint again
        private void Step()
        {
            for (int i = 0; i < Count; i++) _tiles[i].EnableInClassList(Block + "__tile--faint", i != _step % Count);
            _step++;
        }
    }
}
