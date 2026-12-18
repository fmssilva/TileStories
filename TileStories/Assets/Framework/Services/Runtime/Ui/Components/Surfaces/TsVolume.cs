using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // Premium's volume child: VolumeRule's layers of the theme's --ts-<kind>-volume and --ts-<kind>-drop shadows, painted past its parent's box;
    // on attach it gives its parent one TsGlint, placed in front of the parent's hand line (or of itself) and behind the content.
    [UxmlElement]
    public partial class TsVolume : VisualElement
    {
        public const string Block = "ts-volume";
        public const string Chosen = "chosen";

        private static readonly CustomStyleProperty<string> KindProperty = new("--vol");

        private string _kind = "";
        private List<ShadowLayer> _inset = new(), _outer = new();
        private string _key;

        public int BuildCount { get; private set; }
        public int LayerCount => _inset.Count + _outer.Count;
        public string Kind => _kind;

        public TsVolume()
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(e => { e.customStyle.TryGetValue(KindProperty, out string k); _kind = (k ?? "").Trim().Trim('"'); Refresh(); Glint()?.MarkDirtyRepaint(); });
            RegisterCallback<AttachToPanelEvent>(_ => { parent?.RegisterCallback<GeometryChangedEvent>(Moved); GiveGlint(); Refresh(); });
            RegisterCallback<DetachFromPanelEvent>(_ => parent?.UnregisterCallback<GeometryChangedEvent>(Moved));
        }

        private void Moved(GeometryChangedEvent e) => MarkDirtyRepaint();

        public TsGlint Glint()
        {
            if (parent == null) return null;
            foreach (var child in parent.hierarchy.Children())
                if (child is TsGlint g) return g;
            return null;
        }

        private void GiveGlint()
        {
            if (parent == null) return;
            var glint = Glint();
            if (glint == null)
            {
                glint = new TsGlint { name = "glint" };
                parent.hierarchy.Add(glint);
            }
            VisualElement behind = this;
            foreach (var child in parent.hierarchy.Children())
                if (child is TsRoughFrame) behind = child;
            if (glint.parent == behind.parent && glint != behind) glint.PlaceInFront(behind);
        }

        private void Refresh()
        {
            var inset = new List<ShadowLayer>();
            var outer = new List<ShadowLayer>();
            if (_kind != "" && ThemeController.TryResolverFor(this, out var theme))
            {
                foreach (var l in Layers(theme, "--ts-" + _kind + "-volume")) (l.Inset ? inset : outer).Add(l);
                foreach (var l in Layers(theme, "--ts-" + _kind + "-drop")) (l.Inset ? inset : outer).Add(l);
            }
            string key = string.Join("|", inset.ConvertAll(Key)) + "#" + string.Join("|", outer.ConvertAll(Key));
            if (key == _key) return;
            _key = key;
            _inset = inset;
            _outer = outer;
            BuildCount++;
            MarkDirtyRepaint();
        }

        private static string Key(ShadowLayer l) => $"{l.X},{l.Y},{l.Blur},{l.Spread},{l.Colour},{l.Graded},{l.Mid},{l.MidAt},{l.Bottom}";

        private static List<ShadowLayer> Layers(ThemeResolver theme, string token) =>
            theme.TryShadow(token, out var shadow) ? ThemeShadowText.Layers(shadow) : new List<ShadowLayer>();

        public RRect Face()
        {
            var host = parent;
            if (host == null) return default;
            var b = host.resolvedStyle;
            float x = -b.borderLeftWidth, y = -b.borderTopWidth, w = host.layout.width, h = host.layout.height;
            return new RRect(x, y, w, h, b.borderTopLeftRadius, b.borderTopRightRadius, b.borderBottomRightRadius, b.borderBottomLeftRadius);
        }

        private Color Under()
        {
            for (var e = parent?.parent; e != null; e = e.parent)
                if (e.resolvedStyle.backgroundColor.a > 0.5f) return e.resolvedStyle.backgroundColor;
            return parent.resolvedStyle.backgroundColor;
        }

        private void Draw(MeshGenerationContext mgc)
        {
            if (LayerCount == 0) return;
            var face = Face();
            if (face.W < 1f || face.H < 1f) return;
            Color under = Under(), own = parent.resolvedStyle.backgroundColor, faceGround = Color.Lerp(under, own, own.a);
            bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            var quads = new List<VolumeQuad>();
            for (int i = _outer.Count - 1; i >= 0; i--) quads.AddRange(VolumeRule.Bands(linear ? VolumeRule.OverGround(_outer[i], under) : _outer[i], face));
            for (int i = _inset.Count - 1; i >= 0; i--) quads.AddRange(VolumeRule.Bands(linear ? VolumeRule.OverGround(_inset[i], faceGround) : _inset[i], face));
            if (quads.Count == 0) return;
            var mesh = mgc.Allocate(quads.Count * 4, quads.Count * 6);
            var verts = new Vertex[quads.Count * 4];
            var idx = new ushort[quads.Count * 6];
            for (int i = 0; i < quads.Count; i++)
            {
                var q = quads[i];
                Color32 t = q.Top, bt = q.Bottom;
                int v = i * 4;
                verts[v] = new Vertex { position = new Vector3(q.X0, q.Y0, Vertex.nearZ), tint = t };
                verts[v + 1] = new Vertex { position = new Vector3(q.X1, q.Y0, Vertex.nearZ), tint = t };
                verts[v + 2] = new Vertex { position = new Vector3(q.X1b, q.Y1, Vertex.nearZ), tint = bt };
                verts[v + 3] = new Vertex { position = new Vector3(q.X0b, q.Y1, Vertex.nearZ), tint = bt };
                int k = i * 6;
                idx[k] = (ushort)v; idx[k + 1] = (ushort)(v + 1); idx[k + 2] = (ushort)(v + 2);
                idx[k + 3] = (ushort)v; idx[k + 4] = (ushort)(v + 2); idx[k + 5] = (ushort)(v + 3);
            }
            mesh.SetAllVertices(verts);
            mesh.SetAllIndices(idx);
        }
    }
}
