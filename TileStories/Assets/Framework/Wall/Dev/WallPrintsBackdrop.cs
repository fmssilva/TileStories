// Dev-only Editor backdrop: a plane wall's printed faces and whole-wall picture behind its markers
using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;

namespace TileStories.Wall
{
    // The printed dev wall in the Editor (fake AR; _6.5_Panorama_Dev_Wall/printed_dev_wall/HANDOFF.md section 5). On a plane wall's
    // session it lays, under the markers' root, one unlit quad per face (its own print image, <content>/Faces/face_<face id>.png, over
    // its stretch of the panel) and, behind them, the whole wall (the tiles <content>/panorama_manifest.json lists). A face at panel
    // (x0, w, h) cm has its top-left corner at (x0 / 100, 0, 0) and is w / 100 x h / 100 m: the places' own mapping (ZonePlaces).
    // Textures load only in the Editor, by path, so no scene, Resources folder or Addressables entry holds one and no device build
    // carries one (PanoramaDeviceBuildTests). "Stand at" puts the main camera in front of a face's centre.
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

        // The prints sit just behind the markers; the whole wall just behind the prints (m, away from the viewer)
        public const float PrintDepthM = 0.002f;
        public const float WallDepthM = 0.004f;

        // How much farther than a tight fit the camera stands, so a face keeps a margin round it
        private const float FitMargin = 1.1f;

        private Transform _root;

        public Transform Root => _root;
        public string StandAt { get => standAt; set => standAt = value; }

        // A stretch of the panel as a quad under the wall root: its centre and its size (m)
        public static (Vector3 Centre, Vector2 Size) Quad(double x0Cm, double wCm, double hCm, float depthM) =>
            (new Vector3((float)((x0Cm + wCm / 2) / 100.0), (float)(-hCm / 200.0), depthM), new Vector2((float)(wCm / 100.0), (float)(hCm / 100.0)));

        // A face's centre in the wall root's frame (m): where "Stand at" looks
        public static Vector3 FaceCentre(WallFace face) => Quad(face.x0_cm, face.w_cm, face.h_cm, 0f).Centre;

        private void Update()
        {
            if (_root != null || session == null || session.Config == null) return;
            Build();
            Stand(standAt);
        }

        // Put the main camera in front of a face's centre, looking at it, far enough for the whole face to fit the view (no face of that
        // id: nothing moves)
        public bool Stand(string faceId)
        {
            var face = FaceOf(faceId);
            var cam = Camera.main;
            if (face == null || cam == null || session == null) return false;
            var wall = session.MarkerSpawnRoot;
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

        private void Build()
        {
            _root = new GameObject("WallPrintsBackdrop").transform;
            _root.SetParent(session.MarkerSpawnRoot, false);
#if UNITY_EDITOR
            var plane = session.Config.plane;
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
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(_root, false);
            var (centre, size) = Quad(x0Cm, wCm, hCm, depthM);
            go.transform.localPosition = centre;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var material = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { mainTexture = texture };
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
#endif
    }
}
