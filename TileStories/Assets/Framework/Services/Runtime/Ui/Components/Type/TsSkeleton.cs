using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The skeleton loader: rows of a picture and two lines, breathing.
    // The skeleton (the Lab's components/type.js "states", look skeleton, shape list): each row a picture square and two lines (the
    // second shorter) in the hairline's colour, breathing between faint and full, one beat (--ts-duration-slower) each way. Type.uss
    // draws it and the breath (a transition on opacity; ts-skeleton--low is the faint form). Calm and Reduce Motion still it, full.
    [UxmlElement]
    public partial class TsSkeleton : VisualElement
    {
        public const string Block = "ts-skeleton";
        public const string LowClass = Block + "--low";
        public const string BeatToken = "--ts-duration-slower";
        public const int DefaultRows = 2;

        private IVisualElementScheduledItem _tick;
        private float _beat = -1f;

        // The skeleton breathes now (false under Calm and Reduce Motion, and off a panel)
        public bool Breathing { get; private set; }

        public TsSkeleton() : this(DefaultRows) { }

        public TsSkeleton(int rows)
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            for (int i = 0; i < rows; i++)
            {
                var row = Part(this, Block + "__row");
                Part(row, Block + "__pic");
                var lines = Part(row, Block + "__lines");
                Part(lines, Block + "__line");
                Part(lines, Block + "__line").AddToClassList(Block + "__line--short");
            }
            RegisterCallback<CustomStyleResolvedEvent>(_ => Retime());
            RegisterCallback<AttachToPanelEvent>(_ => schedule.Execute(Retime));
            RegisterCallback<DetachFromPanelEvent>(_ => Stop());
        }

        private static VisualElement Part(VisualElement parent, string cls)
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
            if (Breathing && UnityEngine.Mathf.Approximately(beat, _beat)) return;
            Stop();
            _beat = beat;
            Breathing = true;
            _tick = schedule.Execute(() => ToggleInClassList(LowClass)).Every((long)(beat * 1000f));
        }

        private void Stop()
        {
            Breathing = false;
            _beat = -1f;
            _tick?.Pause();
            _tick = null;
            RemoveFromClassList(LowClass);
        }
    }
}
