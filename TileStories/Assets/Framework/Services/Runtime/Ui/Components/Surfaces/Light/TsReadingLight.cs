// The Reading light (Level 2): a light on the read part's rim.
// The client names the part and its family; TsLight sweeps it (--ts-rim-band, --ts-rim-sweep-arc) in the family's sweep colour.
// It fades between parts only when UiMotion plays a transition, else moves at once; never two lit.
using System;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsReadingLight
    {
        public const string Block = "ts-reading-light";
        public const string StillClass = Block + "--still", OutClass = Block + "--out";

        private readonly TsLight _light;
        private IVisualElementScheduledItem _move;
        private int _at;
        private string _family;
        private Func<VisualElement, float> _band;

        public TsReadingLight(TsLight light)
        {
            _light = light;
            Layer = new VisualElement { name = Block, pickingMode = PickingMode.Ignore };
            Layer.AddToClassList(Block);
        }

        public VisualElement Layer { get; }

        public VisualElement Target { get; private set; }

        public static string SweepToken(string family) => string.IsNullOrEmpty(family) ? null : "--ts-family-" + family + "-sweep";

        public void Light(VisualElement target, int at = 0, string family = null, Func<VisualElement, float> band = null)
        {
            if (target == Target) return;
            Target = target;
            _at = at;
            _family = family;
            _band = band;
            _move?.Pause();
            bool fades = Layer.parent != null && UiMotion.Plays(Layer, MotionRule.Transition);
            Layer.EnableInClassList(StillClass, !fades);
            if (!fades)
            {
                Place();
                return;
            }
            Layer.AddToClassList(OutClass);
            _move = Layer.schedule.Execute(Place).StartingIn(FadeMs());
        }

        public void Off()
        {
            _move?.Pause();
            Layer.RemoveFromHierarchy();
            Target = null;
        }

        private void Place()
        {
            Layer.RemoveFromHierarchy();
            if (Target == null) return;
            Target.Insert(Math.Min(_at, Target.childCount), Layer);
            _light.Sweep(Layer, SweepToken(_family), _band);
            if (Layer.ClassListContains(StillClass))
            {
                Layer.RemoveFromClassList(OutClass);
                return;
            }
            Layer.AddToClassList(OutClass);
            Layer.schedule.Execute(() => Layer.RemoveFromClassList(OutClass)).StartingIn(0);
        }

        private long FadeMs()
        {
            foreach (var d in Layer.resolvedStyle.transitionDuration) return (long)(d.value * (d.unit == TimeUnit.Second ? 1000f : 1f));
            return 0;
        }
    }
}
