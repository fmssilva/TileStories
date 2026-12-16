using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The tiles loader: five azulejo tiles moving in turn (Premium breathes, Playful hops).
    // The tiles loader (the Lab's components/type.js "states", look tiles): five azulejo tiles, each the accent's two corner quarters
    // and its centre dot on its wash. Each tile swings between its low form (ts-tiles__tile--low) and its full form, one beat
    // (--ts-duration-slower) each way, each starting a little after the one before (the Lab's delays: none, fast, base, slow, slower).
    // Type.uss draws both forms and the move between them: Premium's tiles breathe (faint to full), Playful's hop (outlined, tilted
    // rounded squares, up and full). Calm and Reduce Motion still them, all full (ts-motion-calm / ts-motion-reduced on the root).
    [UxmlElement]
    public partial class TsTiles : TsLoader
    {
        public const string Block = "ts-tiles";
        public const string TileClass = Block + "__tile", LowClass = TileClass + "--low";
        public const int Count = 5;
        // Each tile's start after the first's ("" = none): the Lab's animation-delay per child
        public static readonly string[] DelayTokens = { "", "--ts-duration-fast", "--ts-duration", "--ts-duration-slow", "--ts-duration-slower" };

        private readonly VisualElement[] _tiles = new VisualElement[Count];
        private readonly IVisualElementScheduledItem[] _ticks = new IVisualElementScheduledItem[Count];

        // The tiles move now (false under Calm and Reduce Motion, and off a panel)
        public bool Moving => Beating;

        public TsTiles()
        {
            AddToClassList(Block);
            for (int i = 0; i < Count; i++)
            {
                var tile = Part(this, TileClass);
                tile.AddToClassList(TileClass + (i % 2 == 0 ? "--odd" : "--even"));
                Part(tile, Block + "__corner").AddToClassList(Block + "__corner--a");
                Part(tile, Block + "__corner").AddToClassList(Block + "__corner--b");
                Part(tile, Block + "__dot");
                _tiles[i] = tile;
            }
        }

        // Each tile swings one beat each way, from its own delay
        protected override void Begin(float beatS, ThemeResolver theme)
        {
            for (int i = 0; i < Count; i++)
            {
                int tile = i;
                float delay = 0f;
                if (DelayTokens[i] != "") theme.TryNumber(DelayTokens[i], out delay);
                _tiles[i].AddToClassList(LowClass);
                _ticks[i] = schedule.Execute(() => _tiles[tile].ToggleInClassList(LowClass)).StartingIn((long)(delay * 1000f)).Every((long)(beatS * 1000f));
            }
        }

        // Still: every tile full
        protected override void Still()
        {
            for (int i = 0; i < Count; i++)
            {
                _ticks[i]?.Pause();
                _ticks[i] = null;
                _tiles[i].RemoveFromClassList(LowClass);
            }
        }
    }
}
