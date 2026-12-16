// The voice wave: rounded bars, a voice's pattern while it speaks or a take's levels.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The App tab's voice wave, painted with Painter2D in the element's colour (its client's USS picks the ink). Two sources:
    // - the pattern (the guide speaking: the card's guide strip, WP-22/123): a fixed voice-like pattern that moves while Speaking, low and
    //   still while not; Reduce motion stands it at its speaking pattern, still. Level is that pattern's loudness for the Avatar button.
    // - levels (the Voice recorder's take, DC-78/92): one bar per level, newest at the right; Played (0..1) paints the bars before it in
    //   the ink and the rest in --wave-rest (a paused take played back).
    public sealed class TsVoiceWave : VisualElement
    {
        public const string Block = "ts-wave";
        public const int Bars = 9;
        // Each bar's rest share of the height and its own pace (a fixed pattern, so the wave reads as a voice, never a meter)
        // (the theme's --ts-wave-rest-1..9 and --ts-wave-pace-1..9, U-CL K9b)
        private static readonly string[] Rest = { "--ts-wave-rest-1", "--ts-wave-rest-2", "--ts-wave-rest-3", "--ts-wave-rest-4", "--ts-wave-rest-5", "--ts-wave-rest-6", "--ts-wave-rest-7", "--ts-wave-rest-8", "--ts-wave-rest-9" };
        private static readonly string[] Pace = { "--ts-wave-pace-1", "--ts-wave-pace-2", "--ts-wave-pace-3", "--ts-wave-pace-4", "--ts-wave-pace-5", "--ts-wave-pace-6", "--ts-wave-pace-7", "--ts-wave-pace-8", "--ts-wave-pace-9" };
        private static float StillShare => KitTheme.Number("--ts-wave-still-share");
        // A bar's width as a share of its step
        private static float BarShare => KitTheme.Number("--ts-wave-bar-share");
        private const long FrameMs = 60;
        private static readonly CustomStyleProperty<Color> RestInk = new("--wave-rest");

        private bool _speaking;
        private float[] _levels;
        private float _played = 1f;
        private Color _rest;
        private readonly IVisualElementScheduledItem _tick;

        // The wave's clock (s), as the recorder's and the light's: a test sets its own (U-CL K9a, KIT-C2-22)
        public System.Func<float> Clock { get; set; } = () => Time.realtimeSinceStartup;

        public TsVoiceWave()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(e => { _rest = e.customStyle.TryGetValue(RestInk, out var c) ? c : resolvedStyle.color; MarkDirtyRepaint(); });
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
                if (value && !Reduced && _levels == null) _tick.Resume(); else _tick.Pause();
                MarkDirtyRepaint();
            }
        }

        // The visitor's Reduce motion (the client passes the app's)
        // The client's Reduce Motion, ORed with the root's motion (TsParts.MotionOf, C2-13)
        public bool ReduceMotion { get; set; }
        private bool Reduced => ReduceMotion || TsParts.MotionOf(this).Reduce;

        // A take's levels (0..1 each), one bar each; null = the speaking pattern
        public IReadOnlyList<float> Levels
        {
            get => _levels;
            set
            {
                _levels = value == null ? null : new List<float>(value).ToArray();
                if (_levels != null) _tick.Pause();
                MarkDirtyRepaint();
            }
        }

        // The share of a take played back: bars before it in the ink, the rest in --wave-rest
        public float Played { get => _played; set { _played = Mathf.Clamp01(value); MarkDirtyRepaint(); } }

        // A bar's share of the height now (pure in its inputs: the tests read it)
        public static float Share(int bar, bool speaking, bool still, float time)
        {
            int i = Mathf.Abs(bar) % Bars;
            if (!speaking) return StillShare;
            float rest = KitTheme.Number(Rest[i]);
            if (still) return rest;
            float still0 = StillShare;
            return Mathf.Lerp(still0, 1f, 0.5f + 0.5f * Mathf.Sin(time * KitTheme.Number(Pace[i]) + i)) * rest + (1f - rest) * still0;
        }

        // The voice's level now (0..1) on the same pattern: the bars' mean height over their rest, for the Avatar button's ring and face
        public static float Level(float time)
        {
            float sum = 0f;
            for (int i = 0; i < Bars; i++) sum += Share(i, true, false, time);
            return Mathf.Clamp01((sum / Bars - StillShare) / (1f - StillShare) * 2f);
        }

        // A take's level as a bar's share: never under the still share (silence stays a dot row)
        public static float LevelShare(float level) => Mathf.Lerp(StillShare, 1f, Mathf.Clamp01(level));

        // `count` bars from a take's levels: recording, the last `count` (newest right); the whole take, each bar its stretch's loudest
        public static float[] Fit(IReadOnlyList<float> levels, int count, bool whole)
        {
            var bars = new float[Mathf.Max(0, count)];
            int n = levels?.Count ?? 0;
            if (n == 0 || count <= 0) return bars;
            if (!whole)
            {
                for (int b = 0; b < count; b++)
                {
                    int i = n - count + b;
                    bars[b] = i >= 0 ? levels[i] : 0f;
                }
                return bars;
            }
            for (int b = 0; b < count; b++)
            {
                int from = b * n / count, to = Mathf.Max(from + 1, (b + 1) * n / count);
                float max = 0f;
                for (int i = from; i < to && i < n; i++) max = Mathf.Max(max, levels[i]);
                bars[b] = max;
            }
            return bars;
        }

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width <= 0f || r.height <= 0f) return;
            int count = _levels?.Length ?? Bars;
            if (count == 0) return;
            float step = r.width / count, width = Mathf.Max(1f, step * BarShare), mid = r.center.y;
            var p = mgc.painter2D;
            p.lineWidth = width;
            p.lineCap = LineCap.Round;
            float t = Clock();
            var rest = _rest.a > 0f ? _rest : resolvedStyle.color;
            for (int i = 0; i < count; i++)
            {
                float share = _levels != null ? LevelShare(_levels[i]) : Share(i, _speaking, Reduced, t);
                float h = Mathf.Max(width, (r.height - width) * share);
                float x = r.xMin + step * (i + 0.5f);
                p.strokeColor = _levels != null && (i + 0.5f) / count > _played ? rest : resolvedStyle.color;
                p.BeginPath();
                p.MoveTo(new Vector2(x, mid - h / 2f));
                p.LineTo(new Vector2(x, mid + h / 2f));
                p.Stroke();
            }
        }
    }
}
