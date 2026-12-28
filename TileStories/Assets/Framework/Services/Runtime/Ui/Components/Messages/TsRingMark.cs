// The Ring mark (Level 3): a solid, dashed or dotted status ring.
// It wears a status tone or the wall's own colour.
// RingMarkRule gives its arcs; the stroke and reach are shares of its side (--ts-el-ring-mark-*); what it holds sits in its middle.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    [UxmlElement]
    public partial class TsRingMark : VisualElement
    {
        public const string Block = "ts-ring-mark";
        public static readonly string[] Sizes = { "m", "s" };
        public static readonly string[] Tones = { "0", "1", "2", "3", "4" };

        private string _line = RingMarkRule.Solid, _size = "m", _tone = "";
        private Color? _colour;

        public TsRingMark() : this(RingMarkRule.Solid) { }

        public TsRingMark(string line, string size = "m")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(_ => MarkDirtyRepaint());
            Line = line;
            Size = size;
        }

        [UxmlAttribute] public string Line { get => _line; set { _line = RingMarkRule.Known(value); MarkDirtyRepaint(); } }

        [UxmlAttribute]
        public string Size
        {
            get => _size;
            set { _size = System.Array.IndexOf(Sizes, value) >= 0 ? value : "m"; TsParts.Modifier(this, Block, Sizes, _size); }
        }

        [UxmlAttribute]
        public string Tone
        {
            get => _tone;
            set { _tone = System.Array.IndexOf(Tones, value) >= 0 ? value : ""; TsParts.Option(this, Block, "tone", Tones, _tone); MarkDirtyRepaint(); }
        }

        public Color? Colour { get => _colour; set { _colour = value; MarkDirtyRepaint(); } }

        public Color Drawn => _colour ?? resolvedStyle.color;

        private void Draw(MeshGenerationContext mgc)
        {
            var r = contentRect;
            float side = Mathf.Min(r.width, r.height);
            if (side <= 0f) return;
            float stroke = side * KitTheme.Number(RingMarkRule.StrokeToken);
            float radius = RingMarkRule.Radius(side, stroke, KitTheme.Number(RingMarkRule.ReachToken));
            if (stroke <= 0f || radius <= 0f) return;
            var centre = r.center;
            var p = mgc.painter2D;
            p.strokeColor = Drawn;
            p.fillColor = Drawn;
            p.lineWidth = stroke;
            p.lineCap = RingMarkRule.Dots(_line) ? LineCap.Round : LineCap.Butt;
            foreach (var (from, to) in RingMarkRule.Arcs(_line))
            {
                if (RingMarkRule.Dots(_line))
                {
                    float a = from * Mathf.Deg2Rad;
                    p.BeginPath();
                    p.Arc(centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius, stroke / 2f, 0f, 360f);
                    p.Fill();
                    continue;
                }
                p.BeginPath();
                p.Arc(centre, radius, from, to);
                p.Stroke();
            }
        }
    }
}
