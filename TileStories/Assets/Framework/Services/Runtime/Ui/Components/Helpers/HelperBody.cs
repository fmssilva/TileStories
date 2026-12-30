// A 3D helper's body: one mesh, one renderer, seated by its client.
// The base of the Helpers' world parts. Built under target.World and seated through target.Seat (the client's world door); reads its look and motion from target.Host;
// Move draws it where the client says, Hide puts it away, Dispose removes it; the look is resolved once a frame per app root (LookOf); light, rim and shine from tokens (Wear).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public abstract class HelperBody
    {
        public const string ShaderName = HelperShapes.ShaderName;

        public const string LightToken = "--ts-cmp-helper-light", RimToken = "--ts-cmp-helper-rim", ShinePowToken = "--ts-cmp-helper-shine", OutlineToken = "--ts-cmp-helper-outline";

        private static readonly int InkId = Shader.PropertyToID("_Ink"), RimId = Shader.PropertyToID("_Rim"), FillId = Shader.PropertyToID("_Fill");
        private static readonly int LightId = Shader.PropertyToID("_Light"), RimGainId = Shader.PropertyToID("_RimGain"), ShinePowId = Shader.PropertyToID("_ShinePow");

        private readonly MaterialPropertyBlock _block = new();
        private (Color, Color, float, float, float, float) _worn = (default, default, -1f, -1f, -1f, -1f);

        internal readonly HelperShapes Shapes = new();
        protected readonly GameObject Go;
        protected readonly MeshRenderer Renderer;

        public VisualElement Look { get; set; }
        public Renderer Seen => Renderer;
        public GameObject Body => Go;
        public bool Drawn => Go != null && Go.activeSelf;
        public int Builds => Shapes.Builds;
        public string Changed { get; protected set; } = "";

        protected HelperBody(string name, HelperTarget t, bool onTop)
        {
            if (t.World == null || t.Seat == null) throw new System.ArgumentException("a world helper needs its parent (World) and its seat (Seat, the client's WorldLayers.Seat)");
            Look = t.Host;
            Go = new GameObject(name) { layer = t.Layer ?? t.World.gameObject.layer };
            Go.transform.SetParent(t.World, false);
            Go.AddComponent<MeshFilter>().sharedMesh = Shapes.Mesh;
            Renderer = Go.AddComponent<MeshRenderer>();
            Renderer.sharedMaterial = HelperShapes.Material(onTop);
            Renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Renderer.receiveShadows = false;
            t.Seat(Renderer, false);
            Go.SetActive(false);
        }

        public abstract void Move(HelperTarget t, double age);

        public virtual void Hide()
        {
            if (Go != null && Go.activeSelf) Go.SetActive(false);
        }

        protected void Show(bool on)
        {
            if (Go != null && Go.activeSelf != on) Go.SetActive(on);
        }

        protected void Place(Vector3 at, Quaternion rotation, float scale = 1f)
        {
            var tr = Go.transform;
            tr.SetPositionAndRotation(at, rotation);
            float parent = tr.parent != null ? Mathf.Max(1e-6f, tr.parent.lossyScale.x) : 1f;
            tr.localScale = Vector3.one * (scale / parent);
        }

        protected bool Playful => Look != null && LookOf(Look) is var l && l.Root != null ? l.Playful : ThemeController.IsPlayful();

        protected HelperPace Pace => HelperLookRule.PaceOf(UiMotion.Of(Look, MotionRule.Cue), UiMotion.LevelAt(Look).Calm);

        protected Color Colour(string token, Color or) =>
            Look != null && LookOf(Look).Theme is ThemeResolver theme && theme.TryColour(token, out var c) ? c : or;

        private static readonly Dictionary<VisualElement, (ThemeResolver Theme, bool Playful)> Looks = new();
        private static (int Frame, string Theme, string Mode) _looksAt;

        private static (VisualElement Root, ThemeResolver Theme, bool Playful) LookOf(VisualElement look)
        {
            var root = look;
            while (root != null && !root.ClassListContains(ThemeController.AppClass)) root = root.parent;
            if (root == null) return default;
            var now = (Time.frameCount, ThemeController.Theme, ThemeController.Mode);
            if (!now.Equals(_looksAt))
            {
                _looksAt = now;
                Looks.Clear();
            }
            if (!Looks.TryGetValue(root, out var l))
            {
                ThemeController.TryResolverFor(root, out var theme);
                l = (theme, ThemeController.IsPlayful(root));
                Looks[root] = l;
            }
            return (root, l.Theme, l.Playful);
        }

        protected static float Number(string token) => KitTheme.Number(token);

        // A number of the helper's look (its style and mode; Premium 0 outline): the theme resolves it, the shared value when no look
        protected float LookNumber(string token) =>
            Look != null && LookOf(Look).Theme is ThemeResolver theme && theme.TryNumber(token, out float v) ? v : Number(token);

        protected float Outline => LookNumber(OutlineToken);

        protected void Wear(Color ink, Color rim, float fill)
        {
            var now = (ink, rim, fill, Number(LightToken), Number(RimToken), Number(ShinePowToken));
            if (now.Equals(_worn)) return;
            _worn = now;
            _block.SetColor(InkId, ink);
            _block.SetColor(RimId, rim);
            _block.SetFloat(FillId, fill);
            _block.SetFloat(LightId, now.Item4);
            _block.SetFloat(RimGainId, now.Item5);
            _block.SetFloat(ShinePowId, now.Item6);
            Renderer.SetPropertyBlock(_block);
        }

        public virtual void Dispose()
        {
            Gone(Go);
            Shapes.Dispose();
        }

        internal static void Gone(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Object.Destroy(o);
            else Object.DestroyImmediate(o);
        }
    }
}
