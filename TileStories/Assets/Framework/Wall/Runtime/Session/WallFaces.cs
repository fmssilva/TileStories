// The wall's faces in the world: one frame a turned face
// U-WORLD-FACES (§20i): whatever stands in front of the wall (a marker, a cluster, a piece, the panel, a demo helper) reads its frame here, the face it stands on. A face's frame keeps the developed x as its local x (WallFaceRule.Pose), so a place's data point keeps its numbers and only the frame turns; a free face (every face of a wall without joins) answers the root itself, so a flat wall is today's bit for bit.
// Made by WallSession (Faces), rebuilt when the root or the faces change. At: by developed x (a gap: nearest by x); Near: the face nearest a world point in the floor plane; Hit: the face a view ray meets first (else the nearest); Lifted: a place's spot on its face, MarkerCm along its normal (a 3D room's own z kept); Turn: a frame's turn under the root.
using System;
using System.Collections.Generic;
using TileStories.Data;
using UnityEngine;

namespace TileStories.Wall
{
    public sealed class WallFaces
    {
        private Transform _root;
        private int _sig;
        private IReadOnlyList<WallFace> _faces = Array.Empty<WallFace>();
        private Dictionary<string, FaceFrame> _frames = new();
        private readonly Dictionary<string, Transform> _turned = new();

        public Transform Root => _root;

        public bool Turns => _turned.Count > 0;

        public WallFaces Sync(Transform root, IReadOnlyList<WallFace> faces)
        {
            faces ??= Array.Empty<WallFace>();
            int sig = Signature(root, faces);
            if (sig == _sig && ReferenceEquals(root, _root) && !Lost()) return this;
            Clear();
            _root = root;
            _sig = sig;
            _faces = faces;
            _frames = WallFaceRule.RootFrames(faces);
            if (root == null) return this;
            foreach (var f in faces)
            {
                if (f == null || string.IsNullOrEmpty(f.id) || !_frames.TryGetValue(f.id, out var fr) || _turned.ContainsKey(f.id)) continue;
                var (x, z, yaw) = WallFaceRule.Pose(f, fr);
                if (Math.Abs(x) < 1e-9 && Math.Abs(z) < 1e-9 && Math.Abs(yaw) < 1e-9) continue;
                var go = new GameObject("Face " + f.id) { hideFlags = HideFlags.DontSave };
                go.transform.SetParent(root, false);
                go.transform.localPosition = new Vector3((float)x, 0f, (float)z);
                go.transform.localRotation = Quaternion.Euler(0f, (float)yaw, 0f);
                _turned[f.id] = go.transform;
            }
            return this;
        }

        public Transform At(double xCm) => Frame(WallFaceRule.FaceOrNearest(_faces, xCm));

        public Transform Near(Vector3 world)
        {
            if (!Turns || _root == null) return _root;
            var local = _root.InverseTransformPoint(world);
            return Frame(WallFaceRule.Nearest(_faces, _frames, local.x, local.z));
        }

        public Transform Hit(Ray ray)
        {
            if (!Turns || _root == null) return _root;
            Transform best = null;
            float bestD = float.MaxValue;
            foreach (var f in _faces)
            {
                if (f == null || f.w_cm <= 0) continue;
                var t = Frame(f);
                if (Vector3.Dot(ray.direction, t.forward) <= 0f || !new Plane(t.forward, t.position).Raycast(ray, out float d) || d <= 0f || d >= bestD) continue;
                float x = t.InverseTransformPoint(ray.GetPoint(d)).x * 100f;
                if (x < f.x0_cm - 0.5f || x > f.x0_cm + f.w_cm + 0.5f) continue;
                (best, bestD) = (t, d);
            }
            return best != null ? best : Near(ray.origin + ray.direction);
        }

        public Vector3 Lifted(Vector3 dataLocal, bool wallHasPlane, float cm, out Transform face)
        {
            face = _root;
            if (!WorldDepth.Lifts(wallHasPlane, dataLocal)) return dataLocal;
            face = At(dataLocal.x * 100.0);
            var lifted = dataLocal + WorldDepth.Off(Vector3.forward, cm);
            return face == _root || face == null ? lifted : face.localPosition + face.localRotation * lifted;
        }

        public Quaternion Turn(Transform face) => face == null || face == _root ? Quaternion.identity : face.localRotation;

        private Transform Frame(WallFace f) =>
            f != null && !string.IsNullOrEmpty(f.id) && _turned.TryGetValue(f.id, out var t) && t != null ? t : _root;

        private bool Lost()
        {
            foreach (var t in _turned.Values) if (t == null) return true;
            return false;
        }

        private void Clear()
        {
            foreach (var t in _turned.Values)
            {
                if (t == null) continue;
                if (Application.isPlaying) UnityEngine.Object.Destroy(t.gameObject);
                else UnityEngine.Object.DestroyImmediate(t.gameObject);
            }
            _turned.Clear();
        }

        private static int Signature(Transform root, IReadOnlyList<WallFace> faces)
        {
            var h = new HashCode();
            h.Add(root != null ? root.GetInstanceID() : 0);
            h.Add(faces.Count);
            foreach (var f in faces)
            {
                if (f == null) { h.Add(0); continue; }
                h.Add(f.id);
                h.Add(f.x0_cm);
                h.Add(f.w_cm);
                h.Add(f.joins);
                h.Add(f.turn_deg);
            }
            return h.ToHashCode();
        }
    }
}
