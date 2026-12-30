// One playing Wall life recipe: its pieces, time and form.
// One target. The director's clock (LifeClock) steps it, never more than MaxStepS at once (a hitch never skips the motion); Still and Frames paint fixed poses (G13). Stop takes every piece away.
// Pieces seat through WorldLayers and lift only through WorldDepth, on the frame WallFaces gives: each face's pieces under one anchor standing on that face (On), so a turned face draws in its own frame.
// Trigger: the use's cue (button, view, time, focus, moment), the caller's when; CpuMs: the last step's paint time (the stage's cost readout).
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Wall
{
    public sealed class LifeHandle
    {
        public const double MaxStepS = 0.1;
        public readonly LifeRecipe Recipe;
        public readonly LifeTarget Target;
        public readonly GameObject Root;
        public readonly List<LifePiece> Pieces = new List<LifePiece>();
        public readonly string Cue;
        public readonly string Trigger;
        private readonly Dictionary<Transform, Transform> _faces = new Dictionary<Transform, Transform>();

        public double T { get; private set; }
        public double CpuMs { get; private set; }
        public LifeForm Form { get; private set; } = LifeForm.Play;
        public bool Stopped { get; private set; }
        public double Length { get; internal set; }
        public int Pulses { get; private set; }
        public LifeLook Look { get; private set; }
        public Action<LifeHandle> Stepped;

        internal LifeHandle(LifeRecipe recipe, LifeTarget target, string when, Transform parent)
        {
            Recipe = recipe;
            Target = target;
            Cue = recipe.Cue ?? "";
            Trigger = when ?? "";
            Root = new GameObject("WallLife " + recipe.Id + " on " + target);
            Root.transform.SetParent(parent, false);
            if (parent != null) Root.layer = parent.gameObject.layer;
        }

        public bool WallBound => Target.WallBound;

        // The anchor of a frame's pieces: the root itself on the frame it hangs from, else a child standing on that face
        public Transform On(Transform face)
        {
            if (face == null || face == Root.transform.parent) return Root.transform;
            if (_faces.TryGetValue(face, out var t) && t != null) return t;
            t = new GameObject("On " + face.name).transform;
            t.SetParent(Root.transform, false);
            t.gameObject.layer = Root.layer;
            t.SetPositionAndRotation(face.position, face.rotation);
            _faces[face] = t;
            return t;
        }
        public bool Done => !Recipe.Loop && T >= Length;
        public int Particles { get { int n = 0; foreach (var p in Pieces) n += p.Particles; return n; } }
        public int DrawCalls { get { int n = 0; foreach (var p in Pieces) n += p.DrawCalls; return n; } }

        public IEnumerable<Renderer> Renderers()
        {
            foreach (var p in Pieces)
                foreach (var r in p.Renderers)
                    if (r != null) yield return r;
        }

        public void Stop()
        {
            if (Stopped) return;
            Stopped = true;
            foreach (var p in Pieces) p.Dispose();
            Pieces.Clear();
            if (Root != null)
            {
                if (Application.isPlaying) UnityEngine.Object.Destroy(Root);
                else UnityEngine.Object.DestroyImmediate(Root);
            }
        }

        internal void Begin(MotionResolved motion, LifeLook look)
        {
            Look = look;
            Form = LifeRecipeRule.Form(Recipe, motion);
            Cues(0);
            Paint();
        }

        internal void Step(double dt, MotionResolved motion, LifeLook look)
        {
            if (Stopped) return;
            Look = look;
            Form = LifeRecipeRule.Form(Recipe, motion);
            double before = T;
            T += Math.Min(MaxStepS, Math.Max(0, dt));
            var watch = System.Diagnostics.Stopwatch.StartNew();
            Cues(before);
            Paint();
            CpuMs = watch.Elapsed.TotalMilliseconds;
            Stepped?.Invoke(this);
        }

        public void Paint()
        {
            if (Stopped || Look == null) return;
            foreach (var p in Pieces) p.Paint(this, Look, Form, Pose());
        }

        public double Pose()
        {
            if (Form == LifeForm.Still) return Recipe.Loop ? 0 : Length;
            if (Form == LifeForm.Frames)
            {
                double third = Length / LifeRecipeRule.QuakeFrames;
                int frame = third > 0 ? Math.Min(LifeRecipeRule.QuakeFrames - 1, (int)(T / third)) : LifeRecipeRule.QuakeFrames - 1;
                return LifeRecipeRule.QuakeFrame(frame) * Length;
            }
            return T;
        }

        private void Cues(double before)
        {
            if (Cue == "") return;
            if (before <= 0 && T <= 0 && Pulses == 0)
            {
                UiCueService.Play(Cue);
                Pulses = 1;
                return;
            }
            int want = LifeRecipeRule.HapticPulses(Recipe, Form);
            double gap = Length / Math.Max(1, LifeRecipeRule.FullPulses);
            while (Pulses < want && T >= Pulses * gap)
            {
                UiCueService.Haptic(Cue, HapticKind.Rumble);
                Pulses++;
            }
        }
    }

    public abstract class LifePiece : IDisposable
    {
        public readonly List<Renderer> Renderers = new List<Renderer>();
        public virtual int Particles => 0;
        public virtual int DrawCalls => Renderers.Count;

        public abstract void Paint(LifeHandle h, LifeLook look, LifeForm form, double t);

        public virtual void Dispose() { }

        protected static MaterialPropertyBlock Block(Renderer r)
        {
            var b = new MaterialPropertyBlock();
            r.GetPropertyBlock(b);
            return b;
        }
    }
}
