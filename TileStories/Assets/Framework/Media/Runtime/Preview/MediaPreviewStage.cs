using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Media
{
    // The real IPreviewStage: a disabled camera rendering one subject per RenderTexture.
    // A model from glTFast's import-time prefab or a 360 on an inside-out sphere; lives beside PoiCardHost.
    // The handle classes are in MediaPreviewStage.Handles.cs.
    public sealed partial class MediaPreviewStage : MonoBehaviour, IPreviewStage
    {
        public const float FarOffsetMetres = 8000f;
        public const int TextureSize = 512;
        private const float HandleSpacingMetres = 50f;
        private const float ModelFieldOfView = 60f;
        private const float PanoramaRadiusMetres = 10f;
        private const float NearPlaneMetres = 0.01f;
        private const float SubjectMarginRatio = 1.05f;
        private const string PanoramaMaterialResource = "TileStories/PanoramaUnlit";

        private Camera _camera;
        private Light _key;
        private Light _fill;
        private Transform _rig;
        private int _nextHandleSlot;
        private int _previewLayer = -1;
        private Material _panoramaMaterial;

        public IPreviewHandle Load(MediaKind kind, IMediaSource media, string path, Action onReady, Action onFailed)
        {
            switch (kind)
            {
                case MediaKind.Model: return LoadModel(media, path, onReady, onFailed);
                case MediaKind.Panorama: return LoadPanorama(media, path, onReady, onFailed);
                default: throw new NotSupportedException("MediaPreviewStage does not build " + kind);
            }
        }

        private IPreviewHandle LoadModel(IMediaSource media, string path, Action onReady, Action onFailed)
        {
            EnsureRig();
            var prefab = media?.Load<GameObject>(path);
            if (prefab == null)
            {
                onFailed?.Invoke();
                return new FailedHandle();
            }

            var root = NewHandleRoot(out int slot);
            var model = UnityEngine.Object.Instantiate(prefab, root.transform);
            model.transform.localPosition = Vector3.zero;
            SetLayerRecursively(model, _previewLayer);

            var texture = NewTexture("CardPreview_" + slot, TextureSize, TextureSize);
            var fit = FitFor(model, 1f, ModelFitMode.YawSafe);

            onReady?.Invoke();
            return new ModelHandle(this, media, path, root, texture, fit);
        }

        private IPreviewHandle LoadPanorama(IMediaSource media, string path, Action onReady, Action onFailed)
        {
            EnsureRig();
            var picture = media?.Load<Texture2D>(path);
            if (picture == null || _panoramaMaterial == null)
            {
                if (picture != null) media.Release(path);
                onFailed?.Invoke();
                return new FailedHandle();
            }

            var root = NewHandleRoot(out int slot);
            var geometry = PanoramaSphereRule.Build(PanoramaRadiusMetres);
            var mesh = new Mesh { name = "CardPanoramaSphere_" + slot, vertices = geometry.Vertices, uv = geometry.Uvs, triangles = geometry.Triangles };
            mesh.RecalculateBounds();
            var material = new Material(_panoramaMaterial) { name = "CardPanorama_" + slot, mainTexture = picture };
            var sphere = new GameObject("CardPanoramaSphere", typeof(MeshFilter), typeof(MeshRenderer));
            sphere.transform.SetParent(root.transform, false);
            sphere.layer = _previewLayer;
            sphere.GetComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = sphere.GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;

            var texture = NewTexture("CardPreview_" + slot, TextureSize, TextureSize);
            onReady?.Invoke();
            return new PanoramaHandle(this, media, path, root, texture, mesh, material);
        }

        private GameObject NewHandleRoot(out int slot)
        {
            slot = _nextHandleSlot++;
            var root = new GameObject("CardPreviewHandle_" + slot);
            root.transform.SetParent(_rig, false);
            root.transform.localPosition = new Vector3(slot * HandleSpacingMetres, 0f, 0f);
            return root;
        }

        private static RenderTexture NewTexture(string name, int width, int height)
        {
            var texture = new RenderTexture(Mathf.Max(1, width), Mathf.Max(1, height), 16) { name = name };
            texture.Create();
            return texture;
        }

        private void RenderModel(RenderTexture texture, TurntableState turntable, ModelFit fit, bool viewerLight)
        {
            float distance = fit.DistanceAt(turntable.Pitch) / Mathf.Max(TurntableRule.MinZoom, turntable.Zoom);
            float reach = fit.Radius * SubjectMarginRatio;
            _camera.fieldOfView = ModelFieldOfView;
            _camera.nearClipPlane = Mathf.Max(NearPlaneMetres, distance - reach);
            _camera.farClipPlane = distance + reach;
            var (eye, rotation) = ModelPose(turntable, fit);
            _camera.transform.SetPositionAndRotation(eye, rotation);
            var turn = viewerLight ? rotation : Quaternion.identity;
            _key.transform.rotation = turn * KeyLightTurn;
            _fill.transform.rotation = turn * FillLightTurn;
            if (!viewerLight) { Render(texture); return; }
            var sun = RenderSettings.sun;
            RenderSettings.sun = _key;
            try { Render(texture); }
            finally { RenderSettings.sun = sun; }
        }

        private static readonly Quaternion KeyLightTurn = Quaternion.Euler(40f, -30f, 0f), FillLightTurn = Quaternion.Euler(30f, 150f, 0f);

        private (Vector3 Eye, Quaternion Rotation) ModelPose(TurntableState turntable, ModelFit fit)
        {
            var rotation = Quaternion.Euler(turntable.Pitch, turntable.Yaw, 0f);
            float distance = fit.DistanceAt(turntable.Pitch) / Mathf.Max(TurntableRule.MinZoom, turntable.Zoom);
            return (fit.Pivot - rotation * Vector3.forward * distance, rotation);
        }

        private void RenderPanorama(RenderTexture texture, Vector3 centre, PanoramaViewState view)
        {
            _camera.fieldOfView = PanoramaViewRule.VerticalFov(view.Fov, (float)texture.width / texture.height);
            _camera.nearClipPlane = NearPlaneMetres;
            _camera.farClipPlane = PanoramaRadiusMetres * SubjectMarginRatio;
            _camera.transform.SetPositionAndRotation(centre, Quaternion.Euler(-view.Pitch, view.Yaw, 0f));
            Render(texture);
        }

        private void Render(RenderTexture texture)
        {
            _camera.aspect = (float)texture.width / texture.height;
            _camera.targetTexture = texture;
            _camera.Render();
        }

        private void EnsureRig()
        {
            if (_rig != null) return;
            _previewLayer = LayerMask.NameToLayer("CardPreview");
            if (_previewLayer < 0)
                throw new InvalidOperationException("The 'CardPreview' layer is missing from this project's TagManager (see 10A.2b.1)");
            _panoramaMaterial = Resources.Load<Material>(PanoramaMaterialResource);

            var rigGo = new GameObject("CardPreviewRig");
            rigGo.transform.SetParent(transform, false);
            rigGo.transform.position = new Vector3(0f, FarOffsetMetres, 0f);
            _rig = rigGo.transform;

            var cameraGo = new GameObject("CardPreviewCamera");
            cameraGo.transform.SetParent(_rig, false);
            _camera = cameraGo.AddComponent<Camera>();
            _camera.enabled = false;
            _camera.cullingMask = 1 << _previewLayer;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = default;
            _camera.fieldOfView = ModelFieldOfView;
            _camera.allowHDR = false;
            _camera.allowMSAA = false;

            var keyGo = new GameObject("CardPreviewKeyLight");
            keyGo.transform.SetParent(_rig, false);
            keyGo.transform.rotation = KeyLightTurn;
            _key = keyGo.AddComponent<Light>();
            _key.type = LightType.Directional;
            _key.cullingMask = 1 << _previewLayer;
            _key.intensity = 1.2f;

            var fillGo = new GameObject("CardPreviewFillLight");
            fillGo.transform.SetParent(_rig, false);
            fillGo.transform.rotation = FillLightTurn;
            _fill = fillGo.AddComponent<Light>();
            _fill.type = LightType.Directional;
            _fill.cullingMask = 1 << _previewLayer;
            _fill.intensity = 0.4f;
        }

        private static ModelFit FitFor(GameObject model, float aspect, ModelFitMode mode)
        {
            var boxes = new List<Bounds>();
            foreach (var renderer in model.GetComponentsInChildren<Renderer>()) boxes.Add(renderer.bounds);
            if (boxes.Count == 0) return new ModelFit(mode, model.transform.position, 1f, new List<Vector3>(), null, aspect);
            var (centre, radius) = ModelFitRule.SphereOf(boxes);
            return new ModelFit(mode, centre, radius, ModelFitRule.CornersAround(boxes, centre), null, aspect);
        }

        private const int MaxVisibleFitTriangles = 20000;

        private static List<Vector3> TrianglesAround(GameObject model, Vector3 pivot)
        {
            var filters = model.GetComponentsInChildren<MeshFilter>();
            long total = 0;
            foreach (var filter in filters)
            {
                var mesh = filter.sharedMesh;
                if (mesh == null || !mesh.isReadable) continue;
                for (int sub = 0; sub < mesh.subMeshCount; sub++) total += mesh.GetIndexCount(sub) / 3;
            }
            var triangles = new List<Vector3>();
            if (total == 0) return triangles;
            long stride = System.Math.Max(1L, (total + MaxVisibleFitTriangles - 1) / MaxVisibleFitTriangles);
            long index = 0;
            foreach (var filter in filters)
            {
                var mesh = filter.sharedMesh;
                if (mesh == null || !mesh.isReadable) continue;
                var vertices = mesh.vertices;
                var toWorld = filter.transform.localToWorldMatrix;
                for (int sub = 0; sub < mesh.subMeshCount; sub++)
                {
                    var indices = mesh.GetTriangles(sub);
                    for (int t = 0; t + 2 < indices.Length; t += 3, index++)
                    {
                        if (index % stride != 0) continue;
                        for (int k = 0; k < 3; k++) triangles.Add(toWorld.MultiplyPoint3x4(vertices[indices[t + k]]) - pivot);
                    }
                }
            }
            return triangles;
        }

        private static void SetLayerRecursively(GameObject go, int layer)
        {
            go.layer = layer;
            var t = go.transform;
            for (int i = 0; i < t.childCount; i++) SetLayerRecursively(t.GetChild(i).gameObject, layer);
        }
    }
}
