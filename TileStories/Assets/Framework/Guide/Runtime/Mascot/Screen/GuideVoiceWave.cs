using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Guide
{
    // The guide's voice wave: rounded bars that move while the guide speaks, low and still while it is paused.
    // Beside the capsule in the card's guide strip (WP-22, WP-123; the Lab's .gstrip-wave). Painted with Painter2D in the element's colour
    // (Mascot.uss: the accent); passive: the strip sets Speaking each tick. Reduce motion: the bars stand at their speaking pattern, still.
    public sealed class GuideVoiceWave : VisualElement
    {
        public const string Block = "guide-wave";
        public const int Bars = 9;
        // Each bar's rest share of the height and its own pace (a fixed pattern, so the wave reads as a voice, never a meter)
        private static readonly float[] Rest = { 0.45f, 0.7f, 0.9f, 0.6f, 1f, 0.75f, 0.55f, 0.85f, 0.5f };
        private static readonly float[] Pace = { 5.1f, 7.3f, 6.2f, 8.4f, 5.7f, 7.9f, 6.6f, 8.8f, 5.4f };
        private const float StillShare = 0.28f;
        private const long FrameMs = 60;

        private bool _speaking;
        private readonly IVisualElementScheduledItem _tick;

        public GuideVoiceWave()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            _tick = schedule.Execute(MarkDirtyRepaint).Every(FrameMs);
            _tick.Pause();
        }

        // The voice is heard now (not paused, not between lines)
        public bool Speaking
        {
            get => _speaking;
            set
            {
                if (_speaking == value) return;
                _speaking = value;
                EnableInClassList(Block + "--speaking", value);
                if (value && !ReduceMotion) _tick.Resume(); else _tick.Pause();
                MarkDirtyRepaint();
            }
        }

        // The visitor's Reduce motion (the strip passes the app's)
        public bool ReduceMotion { get; set; }

        // A bar's share of the height now (pure in its inputs: the tests read it)
        public static float Share(int bar, bool speaking, bool still, float time)
        {
            int i = Mathf.Abs(bar) % Bars;
            if (!speaking) return StillShare;
            if (still) return Rest[i];
            return Mathf.Lerp(StillShare, 1f, 0.5f + 0.5f * Mathf.Sin(time * Pace[i] + i)) * Rest[i] + (1f - Rest[i]) * StillShare;
        }

        // The voice's level now (0..1) on the same pattern: the bars' mean height over their rest, for the Avatar button's ring and face
        public static float Level(float time)
        {
            float sum = 0f;
            for (int i = 0; i < Bars; i++) sum += Share(i, true, false, time);
            return Mathf.Clamp01((sum / Bars - StillShare) / (1f - StillShare) * 2f);
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width <= 0f || r.height <= 0f) return;
            float step = r.width / Bars, width = Mathf.Max(1f, step * 0.42f), mid = r.center.y;
            var p = mgc.painter2D;
            p.strokeColor = resolvedStyle.color;
            p.lineWidth = width;
            p.lineCap = LineCap.Round;
            float t = Time.realtimeSinceStartup;
            for (int i = 0; i < Bars; i++)
            {
                float h = Mathf.Max(width, (r.height - width) * Share(i, _speaking, ReduceMotion, t));
                float x = r.xMin + step * (i + 0.5f);
                p.BeginPath();
                p.MoveTo(new Vector2(x, mid - h / 2f));
                p.LineTo(new Vector2(x, mid + h / 2f));
                p.Stroke();
            }
        }
    }
}
