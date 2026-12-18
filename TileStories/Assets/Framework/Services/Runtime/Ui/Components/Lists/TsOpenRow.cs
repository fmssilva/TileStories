// The Open Row: a preview's last line that opens a page.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsOpenRow : VisualElement
    {
        public const string Block = "ts-open-row";
        public const string Plain = OpenRowMotionRule.Plain, Nudge = OpenRowMotionRule.Nudge, Shine = OpenRowMotionRule.Shine;
        public static readonly string[] Emphases = OpenRowMotionRule.Emphases;
        private static readonly CustomStyleProperty<Color> ShineProperty = new("--ts-open-row-shine");

        public TsText Words { get; }
        public TsChevron Chevron { get; }
        public string Emphasis { get; private set; } = Plain;
        public Func<float> Clock { get; set; } = () => Time.realtimeSinceStartup;
        public Color32[] LastGlyphTints { get; private set; } = Array.Empty<Color32>();

        private readonly IVisualElementScheduledItem _tick;
        private Color _shine;

        public TsOpenRow()
        {
            name = "ts-open-row";
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            Words = new TsText("", "label") { name = "ts-open-row-words", pickingMode = PickingMode.Ignore };
            Words.AddToClassList(Block + "__words");
            Chevron = new TsChevron(TsChevron.Right, TsChevron.Secondary) { name = "ts-open-row-chevron", Passive = true };
            Chevron.AddToClassList(Block + "__chevron");
            Add(Words);
            Add(Chevron);
            Words.PostProcessTextVertices = Sweep;
            RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                if (customStyle.TryGetValue(ShineProperty, out var shine)) _shine = shine;
            });
            _tick = schedule.Execute(Tick).Every(33);
            _tick.Pause();
            RegisterCallback<AttachToPanelEvent>(_ => Run());
            RegisterCallback<DetachFromPanelEvent>(_ => _tick.Pause());
        }

        public void Show(string words, string emphasis, bool reduceMotion)
        {
            Words.text = words ?? "";
            Emphasis = OpenRowMotionRule.Effective(emphasis, reduceMotion);
            Run();
            Tick();
        }

        public void Tick()
        {
            float time = Clock();
            Chevron.style.translate = OpenRowMotionRule.Nudges(Emphasis)
                ? new Translate(OpenRowMotionRule.NudgeOffset(time), 0f)
                : new StyleTranslate(StyleKeyword.Null);
            Words.MarkDirtyRepaint();
        }

        private void Run()
        {
            if (panel != null && Emphasis != Plain) _tick.Resume();
            else _tick.Pause();
        }

        private void Sweep(TextElement.GlyphsEnumerable glyphs)
        {
            if (LastGlyphTints.Length != glyphs.Count) LastGlyphTints = new Color32[glyphs.Count];
            bool shines = OpenRowMotionRule.Shines(Emphasis);
            float minX = float.MaxValue, maxX = float.MinValue;
            if (shines)
                foreach (var glyph in glyphs)
                    for (int v = 0; v < glyph.vertices.Length; v++)
                    {
                        minX = Mathf.Min(minX, glyph.vertices[v].position.x);
                        maxX = Mathf.Max(maxX, glyph.vertices[v].position.x);
                    }
            float centre = OpenRowMotionRule.ShineCentre(Clock());
            int i = 0;
            foreach (var glyph in glyphs)
            {
                var vertices = glyph.vertices;
                if (vertices.Length == 0)
                {
                    i++;
                    continue;
                }
                Color32 tint = vertices[0].tint;
                if (shines && maxX > minX)
                {
                    float x = 0f;
                    for (int v = 0; v < vertices.Length; v++) x += vertices[v].position.x;
                    float share = (x / vertices.Length - minX) / (maxX - minX);
                    float amount = OpenRowMotionRule.ShineAmount(share, centre);
                    tint = Color.Lerp(Words.resolvedStyle.color, _shine, amount);
                    for (int v = 0; v < vertices.Length; v++)
                    {
                        var vertex = vertices[v];
                        vertex.tint = tint;
                        vertices[v] = vertex;
                    }
                }
                if (i < LastGlyphTints.Length) LastGlyphTints[i] = tint;
                i++;
            }
        }
    }
}
