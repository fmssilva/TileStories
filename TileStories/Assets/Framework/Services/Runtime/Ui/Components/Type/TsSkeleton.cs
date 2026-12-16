using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The skeleton loader: rows of a picture and two lines, breathing.
    // The skeleton (the Lab's components/type.js "states", look skeleton, shape list): each row a picture square and two lines (the
    // second shorter) in the hairline's colour, breathing between faint and full, one beat (--ts-duration-slower) each way. Type.uss
    // draws it and the breath (a transition on opacity; ts-skeleton--low is the faint form). Calm and Reduce Motion still it, full.
    [UxmlElement]
    public partial class TsSkeleton : TsLoader
    {
        public const string Block = "ts-skeleton";
        public const string LowClass = Block + "--low";
        public const int DefaultRows = 2;

        private IVisualElementScheduledItem _tick;

        // The skeleton breathes now (false under Calm and Reduce Motion, and off a panel)
        public bool Breathing => Beating;

        public TsSkeleton() : this(DefaultRows) { }

        public TsSkeleton(int rows)
        {
            AddToClassList(Block);
            for (int i = 0; i < rows; i++)
            {
                var row = Part(this, Block + "__row");
                Part(row, Block + "__pic");
                var lines = Part(row, Block + "__lines");
                Part(lines, Block + "__line");
                Part(lines, Block + "__line").AddToClassList(Block + "__line--short");
            }
        }

        protected override void Begin(float beatS, ThemeResolver theme) =>
            _tick = schedule.Execute(() => ToggleInClassList(LowClass)).Every((long)(beatS * 1000f));

        protected override void Still()
        {
            _tick?.Pause();
            _tick = null;
            RemoveFromClassList(LowClass);
        }
    }
}
