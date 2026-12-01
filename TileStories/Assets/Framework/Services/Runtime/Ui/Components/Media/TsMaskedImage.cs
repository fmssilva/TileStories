using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // A picture clipped to the look's content motif by the TsMaskedImage UI Shader Graph.
    // A picture clipped to a content motif (the Lab's components/shapes.js .ts-shape): Soft, Arch, Scallop or Cartouche -- the look's
    // (its root's ts-motif-<option>, 1.2.1 Shape motif) unless the use sets its own -- cover-fitted, with the scrim, the dark mode's dim
    // and the Reveal (0 -> 1, UiMotion's Reveal preset). Its own copy of the TsMaskedImage material (its size and picture are its own),
    // read from its tokens: --ts-masked-motif (0-3), --ts-masked-rise (--ts-arch-rise), RadiusToken, --ts-masked-scrim (a colour,
    // clear = none), --ts-masked-scrim-start (%), --ts-masked-dim (a colour at its alpha). A material paints its element's children too: it holds none.
    [UxmlElement]
    public partial class TsMaskedImage : VisualElement
    {
        public const string Block = "ts-masked";
        public const string MaterialPath = "TileStories/Ui/TsMaskedImage";
        public static readonly string[] Motifs = { "soft", "arch", "scallop", "cartouche" };

        private static readonly CustomStyleProperty<float> MotifProperty = new("--ts-masked-motif");
        private static readonly CustomStyleProperty<float> RiseProperty = new("--ts-masked-rise");
        private static readonly CustomStyleProperty<Color> ScrimProperty = new("--ts-masked-scrim");
        private static readonly CustomStyleProperty<float> ScrimStartProperty = new("--ts-masked-scrim-start");
        private static readonly CustomStyleProperty<Color> DimProperty = new("--ts-masked-dim");

        private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
        private static readonly int SizeId = Shader.PropertyToID("_Size");
        private static readonly int MotifId = Shader.PropertyToID("_Motif");
        private static readonly int RiseId = Shader.PropertyToID("_ArchRise");
        private static readonly int ScrimColorId = Shader.PropertyToID("_ScrimColor");
        private static readonly int ScrimStartId = Shader.PropertyToID("_ScrimStart");
        private static readonly int RevealId = Shader.PropertyToID("_Reveal");
        private static readonly int DimId = Shader.PropertyToID("_Dim");

        private static Material _base;
        private Material _material;
        private Texture2D _picture;
        private string _ownMotif = "";
        private float _lookMotif, _rise, _radius, _scrimStart, _reveal = 1f;
        private Color _scrim, _dim;

        public TsMaskedImage() : this(null) { }

        public TsMaskedImage(Texture2D picture, string motif = "")
        {
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            _picture = picture;
            Motif = motif;
            RegisterCallback<AttachToPanelEvent>(_ => MakeMaterial());
            RegisterCallback<DetachFromPanelEvent>(_ => DropMaterial());
            RegisterCallback<CustomStyleResolvedEvent>(OnTokens);
            RegisterCallback<GeometryChangedEvent>(_ => Push());
        }

        // Its own copy of the base material while it is on a panel (a copy per element: its size and picture are its own)
        private void MakeMaterial()
        {
            _base ??= Resources.Load<Material>(MaterialPath);
            Debug.Assert(_base != null, "[Ui] the TsMaskedImage material is missing from Resources/" + MaterialPath);
            if (_base == null || _material != null) return;
            _material = new Material(_base) { name = "TsMaskedImage (instance)" };
            style.unityMaterial = new StyleMaterialDefinition(_material);
            Push();
        }

        private void DropMaterial()
        {
            if (_material == null) return;
            style.unityMaterial = StyleKeyword.Null;
            if (Application.isPlaying) UnityEngine.Object.Destroy(_material); else UnityEngine.Object.DestroyImmediate(_material);
            _material = null;
        }

        // The use's own arch rise (a share of the width; 0.5 = a half circle: the media frame's Arch); NaN = the look's --ts-arch-rise
        public float OwnRise { get => _ownRise; set { _ownRise = value; Push(); } }
        private float _ownRise = float.NaN;

        // The radius token of its corners (the soft motif's and the feet's): the large radius, a media frame's the medium one
        public string RadiusToken { get; set; } = "--ts-radius-l";

        // The material this element paints with (its own copy)
        public Material Material => _material;

        [UxmlAttribute] public Texture2D Picture { get => _picture; set { _picture = value; Push(); } }

        // The use's own motif (soft, arch, scallop, cartouche); empty = the look's
        [UxmlAttribute] public string Motif { get => _ownMotif; set { _ownMotif = Array.IndexOf(Motifs, value) >= 0 ? value : ""; Push(); } }

        // How far the picture is revealed (0 hidden, 1 shown: UiMotion's Reveal)
        [UxmlAttribute] public float Reveal { get => _reveal; set { _reveal = Mathf.Clamp01(value); Push(); } }

        // The motif drawn now: the use's own, else the look's
        public string MotifShown => _ownMotif != "" ? _ownMotif : Motifs[Mathf.Clamp(Mathf.RoundToInt(_lookMotif), 0, Motifs.Length - 1)];

        private void OnTokens(CustomStyleResolvedEvent e)
        {
            var s = e.customStyle;
            _lookMotif = s.TryGetValue(MotifProperty, out float m) ? m : 0f;
            _rise = s.TryGetValue(RiseProperty, out float rise) ? rise : 0f;
            // - the radius is a length token: read through the look's resolver (a custom property reads numbers only)
            _radius = ThemeController.TryResolverFor(this, out var theme) && theme.TryPixels(RadiusToken, out float radius) ? radius : 0f;
            _scrim = s.TryGetValue(ScrimProperty, out var scrim) ? scrim : default;
            _scrimStart = s.TryGetValue(ScrimStartProperty, out float start) ? start : 0f;
            _dim = s.TryGetValue(DimProperty, out var dim) ? dim : default;
            Push();
        }

        // Push the size, picture and tokens into the material (colours in the project's space: the shader blends what it gets)
        private void Push()
        {
            if (_material == null) return;
            var r = layout;
            _material.SetTexture(MainTexId, _picture != null ? _picture : Texture2D.blackTexture);
            _material.SetVector(SizeId, new Vector4(float.IsNaN(r.width) ? 0f : r.width, float.IsNaN(r.height) ? 0f : r.height, _radius, 0f));
            _material.SetFloat(MotifId, Array.IndexOf(Motifs, MotifShown));
            _material.SetFloat(RiseId, float.IsNaN(_ownRise) ? _rise : _ownRise);
            _material.SetVector(ScrimColorId, InSpace(_scrim));
            _material.SetFloat(ScrimStartId, _scrimStart);
            _material.SetFloat(RevealId, _reveal);
            _material.SetVector(DimId, InSpace(_dim));
            MarkDirtyRepaint();
        }

        // A colour as the shader blends it: its rgb in the project's colour space, its alpha as written
        private static Vector4 InSpace(Color c)
        {
            var rgb = QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;
            return new Vector4(rgb.r, rgb.g, rgb.b, c.a);
        }
    }
}
