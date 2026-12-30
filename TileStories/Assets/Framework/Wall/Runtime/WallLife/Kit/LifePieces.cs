// The Wall life kit's drawn pieces.
// Surface, Light (through TsLight.World), Relief, Sway, Crack and the particles. Each piece paints from LifeLook (the tokens) and the handle's pose only; materials keep their shader defaults (property blocks at play, G5).
// Meshes are RegionMaskRule's, drawn under the handle's anchor on the target's frame: the wall face (WallFaces, a turned face too) or the item's host; a lift is WorldDepth.Off along that frame.
// The joints are the picture's (LifeJoints' map, by geometry); a target with no map holds none.
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public static class LifeMaterials
    {
        public const string Folder = "TileStories/WallLife/";
        public const string Surface = "LifeSurface", Relief = "LifeRelief", Sway = "LifeSway", Crack = "LifeCrack", Flake = "LifeFlake";
        public static readonly string[] All = { Surface, Relief, Sway, Crack, Flake };

        public static Material Of(string name) => Resources.Load<Material>(Folder + name);

        public static readonly int MainTex = Shader.PropertyToID("_MainTex"), PlateTex = Shader.PropertyToID("_PlateTex"), Mode = Shader.PropertyToID("_Mode"),
            T = Shader.PropertyToID("_T"), Clock = Shader.PropertyToID("_Clock"), Origin = Shader.PropertyToID("_Origin"), BoxCm = Shader.PropertyToID("_BoxCm"),
            UvPerCm = Shader.PropertyToID("_UvPerCm"), Edge = Shader.PropertyToID("_Edge"), EdgeLight = Shader.PropertyToID("_EdgeLight"),
            Grain = Shader.PropertyToID("_Grain"), Light = Shader.PropertyToID("_Light"), Ink = Shader.PropertyToID("_Ink"), Ground = Shader.PropertyToID("_Ground"), Paint = Shader.PropertyToID("_Paint"), Fill = Shader.PropertyToID("_Fill"),
            Shade = Shader.PropertyToID("_Shade"), Warm = Shader.PropertyToID("_Warm"), Strength = Shader.PropertyToID("_Strength"), Dark = Shader.PropertyToID("_Dark"),
            FlowS = Shader.PropertyToID("_FlowS"), FlowCm = Shader.PropertyToID("_FlowCm"), Shake = Shader.PropertyToID("_Shake"), Alpha = Shader.PropertyToID("_Alpha"),
            Rim = Shader.PropertyToID("_Rim"), Shadow = Shader.PropertyToID("_Shadow"), LiftWs = Shader.PropertyToID("_LiftWs"), Phase = Shader.PropertyToID("_Phase"),
            GustS = Shader.PropertyToID("_GustS"), SwayCm = Shader.PropertyToID("_SwayCm"), TileCm = Shader.PropertyToID("_TileCm"), CrackInk = Shader.PropertyToID("_Crack"),
            Joints = Shader.PropertyToID("_JointTex"), JointReach = Shader.PropertyToID("_JointReach"), JointCm = Shader.PropertyToID("_JointCm"), Keep = Shader.PropertyToID("_Keep"), Mid = Shader.PropertyToID("_Mid"), Tint = Shader.PropertyToID("_Tint"),
            CrackCm = Shader.PropertyToID("_CrackCm"), ChipCm = Shader.PropertyToID("_ChipCm"), Share = Shader.PropertyToID("_Share");
    }

    public sealed class LifeFrame
    {
        public Transform Frame;
        public LifeTarget Target;
        public LifePictures.Piece Picture;
        public bool HasPicture;

        public Vector3 Local(double xCm, double yCm) => Target.WallBound
            ? new Vector3((float)(xCm / 100), (float)(-yCm / 100), 0f)
            : new Vector3((float)((xCm - Target.SizeCm.x / 2) / 100), (float)(-(yCm - Target.SizeCm.y / 2) / 100), 0f);

        public Vector2 Uv(double xCm, double yCm) => Target.WallBound
            ? Picture.Uv(xCm, yCm)
            : new Vector2((float)(xCm / Math.Max(1e-3, Target.SizeCm.x)), (float)(1 - yCm / Math.Max(1e-3, Target.SizeCm.y)));

        public Vector2 UvPerCm => Target.WallBound ? Picture.UvPerCm : new Vector2(1f / Mathf.Max(1e-3f, Target.SizeCm.x), -1f / Mathf.Max(1e-3f, Target.SizeCm.y));

        public Texture Texture => Target.WallBound ? Picture.Texture : Target.Picture;

        public LifeJoints.Map Joints => Target.WallBound && HasPicture && Picture.Du > 0 ? LifeJoints.Of(Picture.Texture, Picture.WCm / Picture.Du, Picture.HCm) : null;

        public float PitchCm => Joints?.PitchCm ?? 0f;

        public void JointsInto(MaterialPropertyBlock b, LifeLook look)
        {
            var map = Joints;
            b.SetTexture(LifeMaterials.Joints, map != null && map.Texture != null ? map.Texture : Texture2D.whiteTexture);
            b.SetFloat(LifeMaterials.JointReach, LifeJoints.ReachCm);
            b.SetFloat(LifeMaterials.JointCm, look.JointCm);
        }

        public Transform Under(LifeHandle h) => h.On(Frame);

        public void Seat(Renderer r, WallSurfaceStep step, float cm = 0f, bool under = false)
        {
            if (Target.WallBound && cm <= 0f) WorldLayers.Seat(r, WorldLayerId.Surface, 0f, (int)step);
            else WorldLayers.Seat(r, WorldLayerId.FloatingPieces, Target.WallBound ? cm : WorldDepth.FrontCm + cm, (int)step, under);
        }

        public Mesh Mesh(RegionMesh region)
        {
            var mesh = new Mesh { name = "WallLife region" };
            int n = region.Count;
            var v = new Vector3[n];
            var uv = new Vector2[n];
            var box = new Vector2[n];
            var c = new Color[n];
            for (int i = 0; i < n; i++)
            {
                var p = region.Points[i];
                v[i] = Local(p.X, p.Y);
                uv[i] = Uv(p.X, p.Y);
                var b = region.Box(i);
                box[i] = new Vector2((float)b.U, (float)b.V);
                c[i] = Color.white;
                c[i].a = (float)region.Alpha[i];
            }
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.uv2 = box;
            mesh.colors = c;
            mesh.triangles = region.Triangles.ToArray();
            mesh.RecalculateBounds();
            return mesh;
        }

        public MeshRenderer Renderer(LifeHandle h, string name, Mesh mesh, string material)
        {
            var parent = Under(h);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.layer = parent.gameObject.layer;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = LifeMaterials.Of(material);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return r;
        }

        public void Lift(Transform piece, float cm) => piece.position = Frame.position + WorldDepth.Off(Frame.forward, cm);
    }

    public sealed class SurfacePiece : LifePiece
    {
        private readonly LifeFrame _f;
        private readonly RegionMesh _region;
        private readonly LifeSurfaceMode _mode;
        private readonly Vector4 _origin;
        private readonly string _role;
        private readonly Texture _plate;
        private readonly double _phase;

        public SurfacePiece(LifeHandle h, LifeFrame f, RegionMesh region, LifeSurfaceMode mode, Vector4 origin, string role = "", Texture plate = null, double phase = 0)
        {
            _role = role ?? "";
            _f = f;
            _region = region;
            _mode = mode;
            _origin = origin;
            _plate = plate;
            _phase = phase;
            var r = f.Renderer(h, "Surface " + mode, f.Mesh(region), LifeMaterials.Surface);
            f.Seat(r, mode == LifeSurfaceMode.Dusk ? WallSurfaceStep.TimeOfDay : mode == LifeSurfaceMode.Flow ? WallSurfaceStep.FlatAnimation : _role != "" && _role != LifeLook.Vivid ? WallSurfaceStep.Patch : WallSurfaceStep.Repaint);
            Renderers.Add(r);
        }

        public override void Paint(LifeHandle h, LifeLook look, LifeForm form, double t)
        {
            var r = Renderers[0];
            var b = Block(r);
            if (_f.Texture != null) b.SetTexture(LifeMaterials.MainTex, _f.Texture);
            if (_plate != null) b.SetTexture(LifeMaterials.PlateTex, _plate);
            b.SetFloat(LifeMaterials.Mode, (float)_mode);
            double progress = _mode == LifeSurfaceMode.Reveal || _mode == LifeSurfaceMode.Plate
                ? LifeRecipeRule.Enter(t - _phase, look.RevealS, 0)
                : LifeRecipeRule.Enter(t - _phase, look.EnterS, 0);
            b.SetFloat(LifeMaterials.T, (float)progress);
            b.SetFloat(LifeMaterials.Clock, form == LifeForm.Play ? (float)t : 0f);
            b.SetVector(LifeMaterials.Origin, _origin);
            b.SetVector(LifeMaterials.BoxCm, new Vector4((float)_region.X0, (float)_region.Y0, (float)_region.Width, (float)_region.Height));
            b.SetVector(LifeMaterials.UvPerCm, _f.UvPerCm);
            b.SetFloat(LifeMaterials.Edge, look.EdgeCm);
            b.SetFloat(LifeMaterials.EdgeLight, look.EdgeLight);
            b.SetFloat(LifeMaterials.Grain, look.EdgeGrain);
            b.SetColor(LifeMaterials.Light, look.Light);
            b.SetColor(LifeMaterials.Ink, look.Ink);
            b.SetColor(LifeMaterials.Ground, look.Ground);
            b.SetColor(LifeMaterials.Paint, look.PaintOf(_role));
            b.SetFloat(LifeMaterials.Fill, _role != "" ? look.Fill : 0f);
            b.SetColor(LifeMaterials.Shade, look.DuskShade);
            b.SetColor(LifeMaterials.Warm, look.DuskWarm);
            b.SetFloat(LifeMaterials.Strength, look.Colour);
            b.SetFloat(LifeMaterials.Dark, look.DuskDark);
            b.SetFloat(LifeMaterials.FlowS, look.FlowS);
            b.SetFloat(LifeMaterials.FlowCm, look.FlowCm);
            b.SetFloat(LifeMaterials.Keep, look.PaintLight);
            b.SetFloat(LifeMaterials.Mid, look.DuskMid);
            b.SetFloat(LifeMaterials.Tint, look.DuskTint);
            _f.JointsInto(b, look);
            b.SetFloat(LifeMaterials.Alpha, 1f);
            r.SetPropertyBlock(b);
        }
    }

    public sealed class LightPiece : LifePiece
    {
        private readonly TsLight.WorldShape _shape;
        private readonly int _index;
        private readonly double _start;

        // The sweep starts and ends this far outside the quad (in quads), so its band (LifeLight's SWEEP_WIDTH) enters and leaves whole
        private const double SweepOvershoot = 0.2;

        public double XCm { get; }
        public double YCm { get; }
        public double WCm { get; }
        public double HCm { get; }
        public TsLight.WorldShape Shape => _shape;

        public LightPiece(LifeHandle h, LifeFrame f, TsLight.WorldShape shape, double xCm, double yCm, double wCm, double hCm, int index, double start = 0)
        {
            _shape = shape;
            _index = index;
            _start = start;
            (XCm, YCm, WCm, HCm) = (xCm, yCm, wCm, hCm);
            var r = TsLight.World(f.Under(h), shape, "Light " + shape + " " + index);
            r.transform.localPosition = f.Local(xCm, yCm);
            r.transform.localScale = new Vector3((float)(wCm / 100), (float)(hCm / 100), 1f);
            f.Seat(r, WallSurfaceStep.Highlight);
            Renderers.Add(r);
        }

        public override void Paint(LifeHandle h, LifeLook look, LifeForm form, double t)
        {
            double lit = _shape == TsLight.WorldShape.Sweep ? 1 : LifeRecipeRule.Lit(t - _start, _index, look.LampStepS, look.EnterS);
            double breath = h.Recipe.Loop && form == LifeForm.Play ? 1 - look.Breath * LifeRecipeRule.Breath(t + _index * look.LampStepS, look.BreathS) : 1;
            float phase = 0f;
            if (_shape == TsLight.WorldShape.Sweep)
            {
                double s = look.SweepS > 0 ? (t - _start) / look.SweepS : 1;
                lit = form == LifeForm.Play && s >= 0 && s <= 1 ? 1 : 0;
                phase = (float)(s * (1 + 2 * SweepOvershoot) - SweepOvershoot);
            }
            TsLight.WorldPaint(Renderers[0], _shape, look.Light, (float)(look.LightPeak * lit * breath), phase);
        }
    }

    public sealed class ReliefPiece : LifePiece
    {
        private readonly LifeFrame _f;
        private readonly Transform _piece, _shadow;

        // The key light from above, a little from the left: the shadow falls down and 0.6 of that to the right
        private const float ShadowSlant = 0.6f;

        public ReliefPiece(LifeHandle h, LifeFrame f, RegionMesh region, RegionMesh shadowRegion)
        {
            _f = f;
            var hole = f.Renderer(h, "Relief hole", f.Mesh(region), LifeMaterials.Relief);
            var shadow = f.Renderer(h, "Relief shadow", f.Mesh(shadowRegion), LifeMaterials.Relief);
            var piece = f.Renderer(h, "Relief piece", f.Mesh(region), LifeMaterials.Relief);
            _shadow = shadow.transform;
            _piece = piece.transform;
            Renderers.Add(hole);
            Renderers.Add(shadow);
            Renderers.Add(piece);
        }

        public override void Paint(LifeHandle h, LifeLook look, LifeForm form, double t)
        {
            double up = LifeRecipeRule.Enter(t, look.EnterS, look.Settle);
            if (h.Recipe.Loop && form == LifeForm.Play && t > look.EnterS) up *= 1 - look.Breath * LifeRecipeRule.Breath(t - look.EnterS, look.BreathS);
            float cm = (float)(WorldDepth.LifeLiftCm * up);
            _f.Seat(Renderers[0], WallSurfaceStep.Highlight);
            _f.Seat(Renderers[1], WallSurfaceStep.Highlight, cm, under: true);
            _f.Seat(Renderers[2], WallSurfaceStep.Highlight, cm);
            _f.Lift(_piece, cm);
            _shadow.localPosition = new Vector3(look.ShadowCm * ShadowSlant / 100f, -look.ShadowCm / 100f, 0f) * (float)up;
            for (int i = 0; i < Renderers.Count; i++)
            {
                var b = Block(Renderers[i]);
                if (_f.Texture != null) b.SetTexture(LifeMaterials.MainTex, _f.Texture);
                b.SetFloat(LifeMaterials.Mode, i == 0 ? 2f : i == 1 ? 1f : 0f);
                b.SetFloat(LifeMaterials.T, (float)up);
                b.SetColor(LifeMaterials.Light, look.Light);
                b.SetFloat(LifeMaterials.Rim, look.Rim);
                b.SetFloat(LifeMaterials.Shadow, look.Shadow);
                b.SetFloat(LifeMaterials.Alpha, 1f);
                b.SetVector(LifeMaterials.LiftWs, i == 2 ? (Vector4)(_piece.position - _f.Frame.position) : Vector4.zero);
                Renderers[i].SetPropertyBlock(b);
            }
        }
    }

    public sealed class SwayPiece : LifePiece
    {
        private readonly LifeFrame _f;
        private readonly float _phase;

        public SwayPiece(LifeHandle h, LifeFrame f, RegionMesh region, float phase)
        {
            _f = f;
            _phase = phase;
            var r = f.Renderer(h, "Sway", f.Mesh(region), LifeMaterials.Sway);
            f.Seat(r, WallSurfaceStep.FlatAnimation);
            Renderers.Add(r);
        }

        public override void Paint(LifeHandle h, LifeLook look, LifeForm form, double t)
        {
            var b = Block(Renderers[0]);
            if (_f.Texture != null) b.SetTexture(LifeMaterials.MainTex, _f.Texture);
            b.SetFloat(LifeMaterials.T, form == LifeForm.Play ? (float)LifeRecipeRule.Enter(t, look.EnterS, 0) : 0f);
            b.SetFloat(LifeMaterials.Clock, (float)t);
            b.SetFloat(LifeMaterials.Phase, _phase);
            b.SetFloat(LifeMaterials.GustS, look.GustS);
            b.SetFloat(LifeMaterials.SwayCm, look.SwayCm);
            b.SetVector(LifeMaterials.UvPerCm, _f.UvPerCm);
            _f.JointsInto(b, look);
            b.SetFloat(LifeMaterials.Alpha, 1f);
            Renderers[0].SetPropertyBlock(b);
        }
    }

    public sealed class CrackPiece : LifePiece
    {
        private readonly LifeFrame _f;
        private readonly RegionMesh _region;
        private readonly Vector4 _origin;

        // An earthquake's horizontal shake leads (S waves): the vertical is 0.6 of it, at 1.3 x the rate, so its path never repeats
        private const double Vertical = 0.6, VerticalRate = 1.3;

        public CrackPiece(LifeHandle h, LifeFrame f, RegionMesh region, Vector4 origin)
        {
            _f = f;
            _region = region;
            _origin = origin;
            var r = f.Renderer(h, "Crack", f.Mesh(region), LifeMaterials.Crack);
            f.Seat(r, WallSurfaceStep.Patch);
            Renderers.Add(r);
        }

        public override void Paint(LifeHandle h, LifeLook look, LifeForm form, double t)
        {
            double grow = look.CrackS > 0 ? Math.Min(1, t / look.CrackS) : 1;
            bool shaking = LifeRecipeRule.Shakes(h.Recipe, form) && t < look.CrackS;
            double fade = shaking ? 1 - t / Math.Max(1e-3, look.CrackS) : 0;
            float hz = look.QuakeHz;
            var shake = shaking ? new Vector4((float)(look.QuakeCm * fade * Math.Sin(2 * Math.PI * hz * t)), (float)(look.QuakeCm * Vertical * fade * Math.Sin(2 * Math.PI * hz * VerticalRate * t + 1)), 0, 0) : Vector4.zero;
            var b = Block(Renderers[0]);
            if (_f.Texture != null) b.SetTexture(LifeMaterials.MainTex, _f.Texture);
            b.SetFloat(LifeMaterials.T, (float)grow);
            b.SetVector(LifeMaterials.BoxCm, new Vector4((float)_region.X0, (float)_region.Y0, (float)_region.Width, (float)_region.Height));
            b.SetVector(LifeMaterials.UvPerCm, _f.UvPerCm);
            b.SetVector(LifeMaterials.Origin, _origin);
            b.SetFloat(LifeMaterials.TileCm, _f.PitchCm);
            b.SetColor(LifeMaterials.CrackInk, look.Crack);
            b.SetFloat(LifeMaterials.CrackCm, look.CrackCm);
            b.SetFloat(LifeMaterials.ChipCm, look.ChipCm);
            b.SetFloat(LifeMaterials.Share, look.CrackShare);
            _f.JointsInto(b, look);
            b.SetVector(LifeMaterials.Shake, shake);
            b.SetFloat(LifeMaterials.Alpha, 1f);
            Renderers[0].SetPropertyBlock(b);
        }
    }

    public sealed class ParticlePiece : LifePiece
    {
        public enum Kind { Dust, Shards, Gold, Leaves }

        // Sizes 40 % either side of the token, so no two look alike; each lives 1 to 2.5 entries, so they never all go at once
        private const float SizeSpread = 0.4f, LifeSpread = 2.5f;
        // LifeFlake's shapes, in custom data: a leaf, a chip
        private const float LeafShape = 2f, ChipShape = 3f;
        // Leaves ride the gust: sideways 1 to 3 x the sway a second, falling at up to half of it
        private const float GustCarry = 3f, LeafFall = 0.5f;
        // On an item or a photo the particles fly 1 cm in front of the picture
        private const float FrontOfPictureCm = 1f;

        private readonly ParticleSystem _ps;
        private readonly Kind _kind;
        private readonly LifeFrame _f;
        private bool _burst;
        private readonly float _fallG;
        private readonly int _share;
        private double _lastT;

        public ParticlePiece(LifeHandle h, LifeFrame f, RegionMesh region, Kind kind, int share = 1)
        {
            _kind = kind;
            _f = f;
            _share = Math.Max(1, share);
            _fallG = (float)(region.Height / 100 / 9.81 * f.Frame.lossyScale.y);
            var go = new GameObject("Particles " + kind);
            go.transform.SetParent(f.Under(h), false);
            go.layer = h.Root.layer;
            go.transform.localPosition = f.Local((region.X0 + region.X1) / 2, (region.Y0 + region.Y1) / 2) + WorldDepth.Off(Vector3.forward, WorldDepth.LiftCm);
            _ps = go.AddComponent<ParticleSystem>();
            _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = _ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var shape = _ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3((float)(region.Width / 100), (float)(region.Height / 100), 0f);
            var emission = _ps.emission;
            emission.rateOverTime = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = kind == Kind.Dust ? TsLight.WorldMaterial : LifeMaterials.Of(LifeMaterials.Flake);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            f.Seat(r, WallSurfaceStep.Highlight, f.Target.WallBound ? 0f : FrontOfPictureCm);
            Renderers.Add(r);
            if (kind == Kind.Dust) return;
            var mode = _ps.customData;
            mode.enabled = true;
            mode.SetMode(ParticleSystemCustomData.Custom1, ParticleSystemCustomDataMode.Vector);
            mode.SetVectorComponentCount(ParticleSystemCustomData.Custom1, 1);
            mode.SetVector(ParticleSystemCustomData.Custom1, 0, new ParticleSystem.MinMaxCurve(kind == Kind.Shards ? ChipShape : LeafShape));
            r.SetActiveVertexStreams(new List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Normal, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV, ParticleSystemVertexStream.Custom1X });
        }

        public override int Particles => _ps != null ? _ps.particleCount : 0;
        public int MaxParticles => _ps != null ? _ps.main.maxParticles : 0;

        public override void Paint(LifeHandle h, LifeLook look, LifeForm form, double t)
        {
            if (_ps == null) return;
            bool on = LifeRecipeRule.Particles(h.Recipe, form);
            var main = _ps.main;
            int count = (_kind == Kind.Shards ? look.ShardCount : _kind == Kind.Leaves ? look.LeafCount : look.DustCount) / _share;
            main.maxParticles = Mathf.Max(0, count);
            float size = (_kind == Kind.Shards || _kind == Kind.Gold ? look.ShardCm : _kind == Kind.Leaves ? look.LeafCm : look.DustCm) / 100f;
            main.startSize = new ParticleSystem.MinMaxCurve(size * (1 - SizeSpread), size * (1 + SizeSpread));
            main.startLifetime = new ParticleSystem.MinMaxCurve(look.EnterS, look.EnterS * LifeSpread);
            float speed = look.DriftCm / 100f / Mathf.Max(0.1f, look.EnterS);
            main.startSpeed = 0f;
            var drift = _ps.velocityOverLifetime;
            drift.enabled = true;
            drift.space = ParticleSystemSimulationSpace.Local;
            drift.x = new ParticleSystem.MinMaxCurve(-speed, speed);
            drift.y = new ParticleSystem.MinMaxCurve(-speed, speed);
            drift.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            main.gravityModifier = _kind == Kind.Shards ? _fallG : 0f;
            main.startColor = _kind == Kind.Gold ? look.Light : _kind == Kind.Leaves ? look.Leaf : _kind == Kind.Dust ? look.Dust : h.Recipe.Id == LifeRecipeRule.Celebrate ? look.Light : look.Crack;
            if (_kind == Kind.Leaves)
            {
                var force = _ps.forceOverLifetime;
                force.enabled = true;
                force.space = ParticleSystemSimulationSpace.Local;
                force.x = new ParticleSystem.MinMaxCurve(look.SwayCm / 100f, look.SwayCm * GustCarry / 100f);
                force.y = new ParticleSystem.MinMaxCurve(-look.SwayCm * LeafFall / 100f, 0f);
                force.z = new ParticleSystem.MinMaxCurve(0f);
            }
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            var r = (ParticleSystemRenderer)Renderers[0];
            if (_kind == Kind.Dust) TsLight.WorldPaint(r, TsLight.WorldShape.Mote, look.LightPeak);
            else
            {
                var b = Block(r);
                b.SetFloat(LifeMaterials.Alpha, 1f);
                r.SetPropertyBlock(b);
            }
            if (!on)
            {
                if (_ps.particleCount > 0 || _ps.isPlaying) _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                _burst = false;
                return;
            }
            if (!_burst)
            {
                _burst = true;
                _lastT = t;
                _ps.Emit(count);
            }
            if ((h.Recipe.Loop || h.Recipe.Id == LifeRecipeRule.Celebrate && t < h.Length) && _ps.particleCount < count / 2) _ps.Emit(count - _ps.particleCount);
            double dt = Math.Max(0, t - _lastT);
            _lastT = t;
            if (dt > 0) _ps.Simulate((float)dt, true, false, false);
        }

        public override void Dispose()
        {
            if (_ps != null) _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
