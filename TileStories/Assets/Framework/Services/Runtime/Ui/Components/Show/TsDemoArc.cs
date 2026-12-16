// The demo ring's dashed arc: the turn path drawn over a 3D tile.
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The Demo hand's turn arc (MD-156, AT-170): while a TsDemoRing turns a 3D, a dashed third of a circle round its holder's middle, in
    // --ts-on-scrim (its own --ts-demo-arc-ink: an inherited variable is not in a part's custom style); its line, dash and gap the
    // plain numbers on the arc (--demo-arc-*: the theme's --ts-demo-arc-*, Show.uss). It covers its holder; Show(opacity) fades it.
    public sealed class TsDemoArc : VisualElement
    {
        public const string Block = "ts-demo-arc";
        // The arc's geometry: its centre (share of the holder's width, height), its span (degrees, clockwise from the right)
        public const float CentreX = 0.5f, CentreY = 0.62f, From = 205f, To = 335f;

        private static readonly CustomStyleProperty<Color> Colour = new("--ts-demo-arc-ink");
        private static readonly CustomStyleProperty<float> Line = new("--demo-arc-line");
        private static readonly CustomStyleProperty<float> Dash = new("--demo-arc-dash");
        private static readonly CustomStyleProperty<float> Gap = new("--demo-arc-gap");

        public Color Ink { get; private set; }
        public float LineWidth { get; private set; }
        public float DashLength { get; private set; }
        public float GapLength { get; private set; }

        public TsDemoArc()
        {
            name = "arc";
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Paint;
            RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                if (customStyle.TryGetValue(Colour, out var c)) Ink = c;
                if (customStyle.TryGetValue(Line, out var l)) LineWidth = l;
                if (customStyle.TryGetValue(Dash, out var d)) DashLength = d;
                if (customStyle.TryGetValue(Gap, out var g)) GapLength = g;
                MarkDirtyRepaint();
            });
            Show(0f);
        }

        public void Show(float opacity)
        {
            style.opacity = opacity;
            style.display = opacity > 0f ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Paint(MeshGenerationContext mgc)
        {
            var r = contentRect;
            if (r.width < 1f || r.height < 1f || LineWidth <= 0f || DashLength <= 0f) return;
            var p = mgc.painter2D;
            p.strokeColor = Ink;
            p.lineWidth = LineWidth;
            p.lineCap = LineCap.Round;
            var centre = new Vector2(r.width * CentreX, r.height * CentreY);
            float radius = r.height * 0.5f;
            float step = (DashLength + GapLength) / radius * Mathf.Rad2Deg, length = DashLength / radius * Mathf.Rad2Deg;
            for (float a = From; a < To; a += step)
            {
                p.BeginPath();
                p.Arc(centre, radius, Angle.Degrees(a), Angle.Degrees(Mathf.Min(a + length, To)));
                p.Stroke();
            }
        }
    }
}
