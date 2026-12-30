// The pointer arrow (H3): an extruded 3D arrow facing the camera.
// 2 echo copies lit 1-2-3, its shadow on the wall. Toward and away lean 30° out of the screen plane so it is never seen end-on (HelperArrowRule); Premium a fuller glass gold with gold sides, Playful gold jelly outlined in the
// look's ink; Full runs the echo, Calm once, Reduced holds it still. Asked of Helpers.Show(Pointer); the client gives At, Way, Eye and the wall.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    public sealed class TsHelperArrow : HelperBody
    {
        public const string SizeToken = "--ts-cmp-arrow-cm", LeanToken = "--ts-cmp-arrow-lean", EchoToken = "--ts-cmp-arrow-echo";
        public const string GoldToken = "--ts-wall-mark", ShadowToken = "--ts-cmp-arrow-shadow", InkToken = "--ts-line-ink", ShineToken = "--ts-shine";
        public const string DropToken = "--ts-cmp-arrow-shadow-drop", FaceShineToken = "--ts-cmp-arrow-face-shine",
            EdgeToken = "--ts-cmp-arrow-edge", SolidToken = "--ts-cmp-arrow-solid";
        public const float Thick = 0.36f;
        public const float HeadW = 0.8f;
        public const float HeadL = 0.46f;
        public const float Depth = 0.16f;
        public const float EchoGap = 0.46f;
        public const float EchoShrink = 0.86f;
        public const float ShadowDown = 0.8f;
        public const float ShadowAcross = 0.45f;

        private readonly HelperShapes _shadow = new();
        private readonly GameObject _shadowGo;
        private readonly List<int> _copies = new();
        private (float, int, Color, Color, float) _built = (-1f, -1, default, default, -1f);
        private (Vector3, Vector3, Vector3, Color) _shadowAt;

        public int Copies => _copies.Count - 1;
        public Vector3 Facing { get; private set; }
        public Vector3 Pointing { get; private set; }
        public float[] Lit { get; private set; } = System.Array.Empty<float>();
        public Renderer Shadow { get; }

        internal TsHelperArrow(HelperTarget t) : base(string.IsNullOrEmpty(t.Name) ? "Pointer arrow" : t.Name, t, false)
        {
            _shadowGo = new GameObject("Pointer arrow shadow") { layer = Go.layer };
            _shadowGo.transform.SetParent(t.World, false);
            _shadowGo.AddComponent<MeshFilter>().sharedMesh = _shadow.Mesh;
            var r = _shadowGo.AddComponent<MeshRenderer>();
            r.sharedMaterial = HelperShapes.Material(false);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Shadow = r;
            t.Seat(r, true);
            _shadowGo.SetActive(false);
        }

        public override void Move(HelperTarget t, double age)
        {
            if (t.Way.sqrMagnitude < 1e-8f)
            {
                Hide();
                return;
            }
            var toCam = (t.Eye - t.At).normalized;
            var dir = HelperArrowRule.Lean(t.Way, toCam, t.Up, Number(LeanToken));
            var face = HelperArrowRule.Stepped(HelperArrowRule.Face(dir, toCam, t.Out), dir, t.Up.sqrMagnitude > 0f ? t.Up : Vector3.up);
            Pointing = dir;
            Facing = face;
            float len = Number(SizeToken) / 100f;
            int echo = Mathf.Clamp(Mathf.RoundToInt(Number(EchoToken)), 0, 2);
            bool playful = Playful;
            var gold = Colour(GoldToken, default);
            var edge = Colour(EdgeToken, gold);
            var key = (len, echo, gold, edge, Outline);
            if (!key.Equals(_built)) Build(len, echo, gold, playful, key);
            Place(t.At, Quaternion.LookRotation(-face, dir));
            Wear(edge, Colour(ShineToken, gold), Mathf.Lerp(Number(SurfaceRule.GlassA), 1f, LookNumber(SolidToken))); // Premium: the one glass, Playful solid
            Light(age, gold);
            PlaceShadow(t, dir, face, len);
            Show(true);
            if (!_shadowGo.activeSelf) _shadowGo.SetActive(true);
        }

        private void Build(float len, int echo, Color gold, bool playful, (float, int, Color, Color, float) key)
        {
            _built = key;
            Changed = "size " + len + " echo " + echo;
            Shapes.Begin();
            Shapes.Outline = key.Item5;
            _copies.Clear();
            var face = Color.Lerp(gold, Colour(ShineToken, gold), LookNumber(FaceShineToken));
            for (int c = echo; c >= 0; c--)
            {
                float k = Mathf.Pow(EchoShrink, c), l = len * k;
                _copies.Insert(0, Shapes.Group(face));
                var at = Vector3.down * (len * EchoGap * c + l);
                Shapes.Arrow(at, Vector3.up, Vector3.right, Vector3.back, l, l * Thick, l * HeadW, l * HeadL, l * Depth, face);
            }
            Shapes.Apply();
            Lit = new float[_copies.Count];
        }

        private void Light(double age, Color face)
        {
            var pace = Pace;
            var k = Helpers.Timing;
            bool changed = false;
            for (int c = 0; c < _copies.Count; c++)
            {
                int n = _copies.Count - 1;
                float a = c == 0 ? 1f : (float)HelperArrowRule.Echo(c, n, age, pace, k);
                if (Mathf.Approximately(a, Lit[c])) continue;
                Lit[c] = a;
                Shapes.Tint(_copies[c], Shapes.InkOf(_copies[c]), a);
                changed = true;
            }
            if (changed) Shapes.PushColours();
        }

        private void PlaceShadow(HelperTarget t, Vector3 dir, Vector3 face, float len)
        {
            var wallN = t.Out.sqrMagnitude > 0f ? t.Out.normalized : face;
            var drop = (-t.Up.normalized * ShadowDown + t.Right.normalized * ShadowAcross) * (t.Lift * Number(DropToken));
            var at = t.At - wallN * t.Lift + drop + wallN * 0.002f;
            var u = Vector3.ProjectOnPlane(dir, wallN);
            if (u.sqrMagnitude < 1e-6f) u = -t.Up;
            u.Normalize();
            var ink = Colour(LineRule.Shadow, default);
            ink.a *= Number(ShadowToken);
            var now = (at, u, wallN, ink);
            if (now.Equals(_shadowAt)) return;
            _shadowAt = now;
            var v = Vector3.Cross(wallN, u).normalized;
            var tr = _shadowGo.transform;
            tr.SetPositionAndRotation(at, Quaternion.identity);
            tr.localScale = Vector3.one / (tr.parent != null ? Mathf.Max(1e-6f, tr.parent.lossyScale.x) : 1f);
            _shadow.Begin();
            _shadow.Group(ink);
            _shadow.Flat(-u * len, u, v, wallN, len, len * Thick, len * HeadW, len * HeadL, ink);
            _shadow.Apply();
        }

        public override void Hide()
        {
            base.Hide();
            if (_shadowGo != null && _shadowGo.activeSelf) _shadowGo.SetActive(false);
        }

        public override void Dispose()
        {
            Gone(_shadowGo);
            _shadow.Dispose();
            base.Dispose();
        }
    }
}
