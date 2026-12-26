// Azu in the world ▶ (1.2.8), a child of the place (U-CL-GUIDE-WORLD).
// Each press a step (Steps): home, to the chosen frame, beside On tap, beside a laid piece, looking while placing, hidden while animating, crowded
// (Through time open over his corner: he steps out), Reduce motion (appears at the frame), back home. Reuses WorldStatesDemo's Show; the frame is the group's Spot.
using UnityEngine;
using TileStories.Services;
using TileStories.WallTime;

namespace TileStories.Wall
{
    public static class AzuWorldDemo
    {
        public static readonly string[] Steps = { "Home", "To the chosen frame", "Beside On tap", "Beside a laid piece", "Looks while placing", "Hidden while animating", "Crowded", "Reduce motion", "Back home" };
        public const int Crowded = 6, Reduced = 7;
        public static int Step { get; private set; } = -1;
        public static string Place { get; private set; }

        private static MotionLevel? _motionWas;
        private static TimeControlView _time;

        public static string Next(WallSession session)
        {
            int next = Step + 1 >= Steps.Length ? 0 : Step + 1;
            return Show(session, next) ? Steps[Step] : "";
        }

        public static bool Show(WallSession session, int step, string place = null)
        {
            var layer = WorldLayer.Of(session);
            if (layer == null) return false;
            Step = step;
            Undo();
            layer.Chosen.Clear();
            Place = WorldStatesDemo.PlaceOf(session, place ?? Place);
            if (Place == null) return false;
            var state = step switch
            {
                2 => PlaceState.OnTap,
                3 => PlaceState.Inside,
                4 => PlaceState.Placing,
                5 => PlaceState.WallAnimating,
                _ => PlaceState.Rest,
            };
            var group = WorldStatesDemo.Show(session, state, Place);
            if (group == null) return false;
            if (step == Crowded)
            {
                _time = Object.FindFirstObjectByType<TimeControlView>();
                if (_time == null) return false;
                _time.Open();
            }
            if (step == Reduced)
            {
                _motionWas = ThemeController.Motion;
                ThemeController.SetMotion(MotionLevel.Reduced, ThemeController.ReduceCut);
            }
            if (step == 1 || step == Reduced) layer.Chosen.Show("w:" + Place, group.Spot(), Place);
            if (step == Steps.Length - 1) Step = -1;
            return true;
        }

        private static void Undo()
        {
            if (_time != null) _time.Close();
            _time = null;
            if (_motionWas is not MotionLevel was) return;
            ThemeController.SetMotion(was, ThemeController.ReduceCut);
            _motionWas = null;
        }
    }
}
