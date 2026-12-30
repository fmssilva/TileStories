// Dev-only backdrop: the wall's printed faces and whole picture
// The printed dev wall in the Editor (fake AR; _6.5_Panorama_Dev_Wall/printed_dev_wall/HANDOFF.md section 5): on a plane wall's session, under the markers' root, one unlit quad per face (<content>/Faces/face_<id>.png) and behind them the whole wall (<content>/panorama_manifest.json tiles), PrintDepthM / WallDepthM behind the markers; a face (x0, w, h) cm has its top-left at (x0 / 100, 0, 0) (Quad, FaceCentre: the places' own mapping). Textures load only in the Editor, by path: no scene, Resources or Addressables entry or device build carries one (PanoramaDeviceBuildTests).
// BuildInEditMode lays the same quads, never saved, under the Scene view's «Place it» (WorldSpotScene, U-WC2-6); ClearEditMode takes them away. Stand puts the main camera before a face's centre, far enough (FitMargin) for the whole face; an unknown face moves nothing. On a wall whose faces turn (WallFaces: the U, a round wall) each quad is cut at the faces' edges and stands on its own face (Piece); a faces edit rebuilds it (U-WORLD-FACES). Each picture registers in LifePictures (the Wall life kit's copies).
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    [DisallowMultipleComponent]
    public sealed class WallPrintsBackdrop : MonoBehaviour
    {
        [Tooltip("Dev only. The wall session whose plane and faces are drawn.")]
        [SerializeField] private WallSession session;

        [Tooltip("Dev only. Project path of the folder holding Faces/ and the whole-wall manifest (Editor-only pictures).")]
        [SerializeField] private string contentFolder = "";

        [Tooltip("Dev only. Draw the whole wall behind the prints.")]
        [SerializeField] private bool showWholeWall = true;

        [Tooltip("Dev only. Draw each face's own print.")]
        [SerializeField] private bool showPrints = true;

        [Tooltip("Dev only. The face the camera stands in front of at start (its id); empty = the camera stays.")]
        [SerializeField] private string standAt = "";

        [Tooltip("Dev only. How far in front of the face the camera stands at least (m); farther when the whole face needs it to fit the view.")]
        [SerializeField] private float standDistanceM = 1.5f;

        public const float PrintDepthM = 0.002f;
        public const float WallDepthM = 0.004f;

        private const float FitMargin = 1.1f;

        private Transform _root;
        private object _builtFaces;

        public Transform Root => _root;
        public string StandAt { get => standAt; set => standAt = value; }

        public static (Vector3 Centre, Vector2 Size) Quad(double x0Cm, double wCm, double hCm, float depthM) =>
            (new Vector3((float)((x0Cm + wCm / 2) / 100.0), (float)(-hCm / 200.0), depthM), new Vector2((float)(wCm / 100.0), (float)(hCm / 100.0)));

        public static Vector3 FaceCentre(WallFace face) => Quad(face.x0_cm, face.w_cm, face.h_cm, 0f).Centre;

        private void Update()
        {
            if (session == null || session.Config == null) return;
            var faces = session.Config.plane?.faces;
            if (_root != null && ReferenceEquals(faces, _builtFaces)) return;
            bool first = _root == null;
            if (_root != null) Destroy(_root.gameObject);
            _builtFaces = faces;
            Build(session.Config.plane);
            if (first) Stand(standAt);
        }

        public void BuildInEditMode(WallPlaneData plane)
        {
            if (Application.isPlaying || _root != null || session == null || plane == null) return;
            Build(plane);
            foreach (var t in _root.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.DontSave;
        }

        public void ClearEditMode()
        {
            if (Application.isPlaying || _root == null) return;
            DestroyImmediate(_root.gameObject);
            _root = null;
        }

        public bool Stand(string faceId)
        {
            var face = FaceOf(faceId);
            var cam = Camera.main;
            if (face == null || cam == null || session == null) return false;
            var wall = session.Faces.At(face.x0_cm + face.w_cm / 2);
            Vector3 centre = wall.TransformPoint(FaceCentre(face));
            Vector3 back = wall.TransformDirection(Vector3.back);
            float tanV = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float fit = FitMargin * Mathf.Max((float)(face.h_cm / 200.0) / tanV, (float)(face.w_cm / 200.0) / (tanV * cam.aspect));
            cam.transform.SetPositionAndRotation(centre + back * Mathf.Max(standDistanceM, fit), Quaternion.LookRotation(-back, wall.up));
            standAt = faceId;
            return true;
        }

        private WallFace FaceOf(string id) =>
            string.IsNullOrEmpty(id) || session?.Config?.plane?.faces == null ? null : session.Config.plane.faces.Find(f => f != null && f.id == id);

        private void Build(WallPlaneData plane)
        {
            if (Application.isPlaying) LifePictures.Of(session)?.Clear();
            _root = new GameObject("WallPrintsBackdrop").transform;
            _root.SetParent(session.MarkerSpawnRoot, false);
#if UNITY_EDITOR
            if (showPrints && plane?.faces != null)
                foreach (var face in plane.faces)
                    if (face != null) Add("Print " + face.id, contentFolder + "/Faces/face_" + face.id + ".png", face.x0_cm, face.w_cm, face.h_cm, PrintDepthM);
            if (showWholeWall)
                foreach (var tile in Tiles())
                    Add("Wall " + tile.file, contentFolder + "/Tiles/" + tile.file, tile.x_cm[0], tile.x_cm[1] - tile.x_cm[0], plane != null && plane.h > 0 ? plane.h : 114f, WallDepthM);
#endif
        }

#if UNITY_EDITOR
        [Serializable] private sealed class Manifest { public List<ManifestTile> tiles = new(); }
        [Serializable] private sealed class ManifestTile { public string file = ""; public float[] x_cm = new float[2]; }

        private List<ManifestTile> Tiles()
        {
            var text = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(contentFolder + "/panorama_manifest.json");
            return text == null ? new List<ManifestTile>() : JsonUtility.FromJson<Manifest>(text.text).tiles;
        }

        private void Add(string name, string texturePath, double x0Cm, double wCm, double hCm, float depthM)
        {
            var texture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            if (texture == null) { TileStories.Services.TsLog.Warn("[Backdrop] no picture at " + texturePath); return; }
            var faces = session.Faces;
            if (!faces.Turns || session.Config?.plane == null) { Piece(name, texture, x0Cm, wCm, hCm, depthM, 0, 1, null); return; }
            foreach (var f in session.Config.plane.faces)
            {
                double a = System.Math.Max(x0Cm, f.x0_cm), b = System.Math.Min(x0Cm + wCm, f.x0_cm + f.w_cm);
                if (b - a > 0.01) Piece(name + " on " + f.id, texture, a, b - a, hCm, depthM, (a - x0Cm) / wCm, (b - a) / wCm, faces.At(a + (b - a) / 2));
            }
        }

        private void Piece(string name, Texture2D texture, double x0Cm, double wCm, double hCm, float depthM, double u0, double du, Transform face)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(_root, false);
            var (centre, size) = Quad(x0Cm, wCm, hCm, depthM);
            bool turned = face != null && face != session.Faces.Root;
            go.transform.localPosition = turned ? face.localPosition + face.localRotation * centre : centre;
            if (turned) go.transform.localRotation = face.localRotation;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { mainTexture = texture, mainTextureOffset = new Vector2((float)u0, 0f), mainTextureScale = new Vector2((float)du, 1f) };
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (Application.isPlaying) LifePictures.Of(session)?.Add(texture, x0Cm, 0, wCm, hCm, u0, du, depthM < WallDepthM ? 1 : 0);
        }
#endif
    }
}
