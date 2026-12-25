// The Scene view part of Place it and Match 3 points.
// U-WC2-6 (§19 R9): Place it shows the picture at half alpha (a model: its instance, sized by its bounds) with move, turn and size handles; a drag's end (MouseUp) writes match (a floating record: width_cm only) through POIEditorToolWindow.EditFromScene, one Undo a drag; the record is held by id (file until it has one) and found again on every write, the preview following an Undo.
// Match 3 points: a click on the item, then the same point on the wall's face plane, up to 4 pairs (each one Undo; the 4th only measures); Esc, Play, a script reload or the window's close end it (preview and printed wall gone). Gesture is the one event entry (HandlesForTest, RayForTest stand in for the Scene view's handles and rays).
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class WorldSpotScene
    {
        public enum Mode { Off, Place, Match }

        public const float PreviewAlpha = 0.5f;

        public struct HandleStep
        {
            public bool Changed;
            public Vector3 Moved;
            public Quaternion Turned;
            public float Scale;
        }

        public static Mode Now { get; private set; }
        public static MediaRecord Record => Now == Mode.Off ? null : Resolve();
        public static WorldMatch Pose => _pose;
        public static int PairsMade { get; private set; }
        public static bool ItemPicked => _item.HasValue;

        internal static Func<Transform> FrameForTest;
        internal static Func<Vector3, Quaternion, float, HandleStep> HandlesForTest;
        internal static Func<Vector2, Ray> RayForTest;
        internal static GameObject PreviewForTest => _preview;

        private static WallConfigData _config;
        private static Texture _picture;
        private static GameObject _preview;
        private static Bounds _box = new(Vector3.zero, Vector3.one);
        private static WorldMatch _pose;
        private static bool _dragging, _owned;
        private static Vector3? _item;
        private static MediaRecord _held;
        private static string _id, _file, _seen;
        private static UnityEngine.Object _owner;
        private static readonly Dictionary<string, Bounds?> _boxes = new();

        public static bool Model(MediaRecord r) => r?.kind == MediaRecordKinds.Model;

        public static bool Floats(MediaRecord r) => WorldMediaRule.Verb(r?.world) != WorldVerb.Snap;

        public static double AspectOf(MediaRecord r, Texture picture) =>
            Model(r) ? 1.0 : picture != null && picture.width > 0 ? (double)picture.height / picture.width : 0.75;

        private static double Aspect => AspectOf(Record, _picture);

        public static bool Is(MediaRecord r) =>
            Now != Mode.Off && r != null && (ReferenceEquals(r, _held) || (!string.IsNullOrEmpty(_id) ? r.id == _id : string.IsNullOrEmpty(r.id) && r.file == _file));

        public static void Begin(Mode mode, MediaRecord r, WallConfigData config, Texture picture)
        {
            End();
            if (r == null || mode == Mode.Off) return;
            r.world ??= new MediaWorld();
            (Now, _held, _id, _file, _config, _picture, _item, PairsMade) = (mode, r, r.id ?? "", r.file ?? "", config, picture, null, 0);
            _owner = POIEditorToolWindow.SceneOwner();
            _owned = _owner != null;
            _box = ModelBox(r, config) ?? new Bounds(Vector3.zero, Vector3.one);
            if (FrameForTest == null) Backdrop()?.BuildInEditMode(config?.plane);
            Show();
            _pose = Start(r, config, Aspect, Frame());
            _seen = Sig(r);
            Fit();
            SceneView.duringSceneGui += OnScene;
            EditorApplication.update += Watch;
            EditorApplication.playModeStateChanged += OnPlayMode;
            AssemblyReloadEvents.beforeAssemblyReload += End;
            if (FrameForTest == null) FrameView(SceneView.lastActiveSceneView);
            SceneView.RepaintAll();
        }

        public static void FrameView(SceneView view)
        {
            var frame = Frame();
            if (view == null || frame == null || Now == Mode.Off) return;
            view.LookAt(frame.TransformPoint(Centre()), Quaternion.LookRotation(frame.forward, frame.up), Mathf.Max(0.3f, SizeOf().x * 1.6f), false, true);
        }

        public static void End()
        {
            SceneView.duringSceneGui -= OnScene;
            EditorApplication.update -= Watch;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            AssemblyReloadEvents.beforeAssemblyReload -= End;
            if (_preview != null) UnityEngine.Object.DestroyImmediate(_preview);
            if (FrameForTest == null) Backdrop()?.ClearEditMode();
            (_preview, Now, _held, _id, _file, _seen, _config, _picture, _item, _dragging, PairsMade, _owner, _owned) = (null, Mode.Off, null, null, null, null, null, null, null, false, 0, null, false);
            SceneView.RepaintAll();
        }

        internal static void OnPlayMode(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode || change == PlayModeStateChange.ExitingPlayMode) End();
        }

        private static void Watch()
        {
            if (_owned && _owner == null) { End(); return; }
            Sync();
        }

        public static void Sync()
        {
            if (Now == Mode.Off || _dragging) return;
            var r = Record;
            string sig = Sig(r);
            if (sig == _seen) return;
            _seen = sig;
            if (PairsMade > 0) PairsMade = Math.Min(PairsMade, WorldMatchRule.Count(r?.world?.match));
            if (r != null) _pose = Start(r, _config, Aspect, Frame());
            Fit();
            SceneView.RepaintAll();
        }

        private static MediaRecord Resolve()
        {
            var items = POIEditorToolWindow.SceneDocuments()?.Items(WallRegistrations.Media);
            if (items != null)
                foreach (var x in items)
                    if (x != null && (!string.IsNullOrEmpty(_id) ? x.id == _id : x.file == _file))
                    {
                        _id = x.id ?? "";
                        return x;
                    }
            return _held;
        }

        private static string Sig(MediaRecord r)
        {
            if (r?.world == null) return "";
            var b = new System.Text.StringBuilder(r.world.width_cm.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
            foreach (var p in r.world.match ?? new List<MediaMatch>())
            {
                b.Append('|');
                foreach (var v in p?.item ?? new float[0]) b.Append(v.ToString("R", System.Globalization.CultureInfo.InvariantCulture)).Append(',');
                b.Append('>');
                foreach (var v in p?.wall ?? new float[0]) b.Append(v.ToString("R", System.Globalization.CultureInfo.InvariantCulture)).Append(',');
            }
            return b.ToString();
        }

        public static Bounds? ModelBox(MediaRecord r, WallConfigData config)
        {
            if (!Model(r) || string.IsNullOrEmpty(r.file)) return null;
            if (_boxes.TryGetValue(r.file, out var known)) return known;
            var settings = config?.card_settings;
            Bounds? box = null;
            if (POIEditorToolWindow.MediaAssetFor(r.file, settings?.media_resources_path, MediaKind.Model, settings?.default_media_library_resources_path) is GameObject asset)
            {
                var go = UnityEngine.Object.Instantiate(asset);
                go.hideFlags = HideFlags.HideAndDontSave;
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                go.transform.localScale = Vector3.one;
                box = Seen(go);
                UnityEngine.Object.DestroyImmediate(go);
            }
            return _boxes[r.file] = box;
        }

        public static WorldMatch Start(MediaRecord r, WallConfigData config, double aspect, Transform frame)
        {
            string place = WorldMediaRule.Spot(r.world);
            var item = StandingRows.ItemOf(r, config);
            if (!Floats(r) && place != null && PlaceWorldGroup.Fit(config, place, item) is WorldMatch fit) return fit;
            Vector3 c = Poi(config, place) is POIData poi && POIPositionResolver.TryResolvePosition(poi, out var at, false) ? new Vector3(at.x, at.y, 0f)
                : frame != null && SceneView.lastActiveSceneView != null ? Flat(frame.InverseTransformPoint(SceneView.lastActiveSceneView.pivot)) : Vector3.zero;
            var box = item.Shape ?? _box;
            float scale = Model(r) ? (box.size.x > 0 ? item.WidthM / box.size.x : 1f) : item.WidthM;
            if (Model(r) && r.world.width_cm <= 0) scale = 1f;
            return new WorldMatch(c - CentreOf(r, aspect, box) * scale, Quaternion.identity, scale);
        }

        public static void Drag(WorldMatch to)
        {
            _pose = to;
            _dragging = true;
            Fit();
        }

        public static void Release()
        {
            if (!_dragging || Now == Mode.Off) return;
            _dragging = false;
            var (pose, aspect, box) = (_pose, Aspect, _box);
            POIEditorToolWindow.EditFromScene(() => Write(Resolve(), pose, aspect, box));
            _seen = Sig(Record);
        }

        public static void Write(MediaRecord r, WorldMatch pose, double aspect, Bounds box)
        {
            if (r == null) return;
            r.world ??= new MediaWorld();
            if (Floats(r))
            {
                float width = Model(r) ? box.size.x * pose.Scale : pose.Scale;
                r.world.width_cm = Mathf.Round(width * 100f);
                return;
            }
            r.world.match = Model(r) ? WorldMatchRule.ModelPairs(pose, box) : WorldMatchRule.PicturePairs(pose, aspect);
        }

        public static void ClickItem(Vector3 itemPoint) => _item = itemPoint;

        public static void ClickWall(Vector3 wallPoint)
        {
            if (Now == Mode.Off || !_item.HasValue) return;
            bool model = Model(Record);
            double aspect = Aspect;
            var pair = new MediaMatch { item = ItemData(_item.Value, aspect, model), wall = new[] { wallPoint.x, wallPoint.y, wallPoint.z } };
            bool fresh = PairsMade == 0 || PairsMade >= WorldMatchRule.AtMost;
            _item = null;
            PairsMade = fresh ? 1 : PairsMade + 1;
            POIEditorToolWindow.EditFromScene(() =>
            {
                var r = Resolve();
                if (r == null) return;
                r.world ??= new MediaWorld();
                if (fresh) r.world.match = new List<MediaMatch>();
                r.world.match.Add(pair);
            });
            var now = Record;
            if (WorldMatchRule.Solve(now?.world?.match, aspect) is WorldMatch solved) _pose = solved;
            _seen = Sig(now);
            Fit();
        }

        public static float[] ItemData(Vector3 p, double aspect, bool model) =>
            model ? new[] { p.x, p.y, p.z } : new[] { p.x, (float)(-p.y / aspect) };

        private static void OnScene(SceneView view) => Gesture(Event.current);

        internal static void Gesture(Event e)
        {
            var frame = Frame();
            if (e == null || Now == Mode.Off || frame == null) return;
            Sync();
            if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                End();
                e.Use();
                return;
            }
            if (Now == Mode.Place) Handle(frame, e);
            else if (Now == Mode.Match) Click(frame, e);
            if (HandlesForTest == null && RayForTest == null) Discs(frame);
        }

        private static void Handle(Transform frame, Event e)
        {
            var c = frame.TransformPoint(Centre());
            var turn = frame.rotation * _pose.Rotation;
            var step = HandlesForTest?.Invoke(c, turn, _pose.Scale) ?? Handles3(frame, c, turn);
            if (step.Changed)
            {
                float scale = Mathf.Max(0.01f, step.Scale);
                var local = frame.InverseTransformPoint(step.Moved);
                var rot = Quaternion.Inverse(frame.rotation) * step.Turned;
                if (!Model(Record)) (local, rot) = (Flat(local), Quaternion.AngleAxis(Twist(rot), Vector3.forward));
                Drag(new WorldMatch(local - rot * (CentreOf(Record, Aspect, _box) * scale), rot, scale));
            }
            if (_dragging && e.rawType == EventType.MouseUp) Release();
        }

        private static HandleStep Handles3(Transform frame, Vector3 c, Quaternion turn)
        {
            float size = HandleUtility.GetHandleSize(c);
            EditorGUI.BeginChangeCheck();
            var moved = Handles.PositionHandle(c, turn);
            var turned = Model(Record) ? Handles.RotationHandle(turn, c) : Handles.Disc(turn, c, frame.forward, size * 1.2f, false, 0f);
            float scale = Handles.ScaleSlider(_pose.Scale, c, turn * Vector3.right, turn, size * 1.5f, 0f);
            return new HandleStep { Changed = EditorGUI.EndChangeCheck(), Moved = moved, Turned = turned, Scale = scale };
        }

        private static void Click(Transform frame, Event e)
        {
            if (e.type == EventType.Layout && RayForTest == null) HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            if (e.type != EventType.MouseDown || e.button != 0 || e.alt) return;
            var ray = RayForTest?.Invoke(e.mousePosition) ?? HandleUtility.GUIPointToWorldRay(e.mousePosition);
            if (!_item.HasValue)
            {
                if (ItemAt(ray, frame) is Vector3 p) ClickItem(p);
            }
            else if (WallAt(ray, frame) is Vector3 w) ClickWall(w);
            e.Use();
        }

        internal static Vector3? ItemAt(Ray ray, Transform frame)
        {
            var c = frame.TransformPoint(Centre());
            var normal = frame.rotation * _pose.Rotation * Vector3.forward;
            if (Model(Record) && _preview != null)
            {
                var b = Seen(_preview);
                if (!b.IntersectRay(ray, out float d)) return null;
                return _pose.Back(frame.InverseTransformPoint(ray.GetPoint(d)));
            }
            if (!new Plane(normal, c).Raycast(ray, out float t)) return null;
            var p = _pose.Back(frame.InverseTransformPoint(ray.GetPoint(t)));
            return p.x >= 0f && p.x <= 1f && p.y <= 0f && p.y >= -Aspect ? new Vector3(p.x, p.y, 0f) : null;
        }

        internal static Vector3? WallAt(Ray ray, Transform frame)
        {
            if (!new Plane(frame.forward, frame.position).Raycast(ray, out float t)) return null;
            return Flat(frame.InverseTransformPoint(ray.GetPoint(t)));
        }

        private static void Discs(Transform frame)
        {
            var match = Record?.world?.match;
            if (match == null || Event.current == null || Event.current.type != EventType.Repaint) return;
            int n = 0;
            foreach (var pair in match)
            {
                if (!WorldMatchRule.Whole(pair)) continue;
                n++;
                var wall = frame.TransformPoint(WorldMatchRule.Wall(pair.wall));
                var item = frame.TransformPoint(_pose.Apply(WorldMatchRule.Item(pair.item, Aspect)));
                float s = HandleUtility.GetHandleSize(wall) * 0.08f;
                Handles.DrawSolidDisc(wall, frame.forward, s);
                Handles.DrawWireDisc(item, frame.forward, s * 1.4f);
                Handles.DrawDottedLine(item, wall, 3f);
                Handles.Label(wall, " " + n);
            }
        }

        private static void Show()
        {
            var r = Record;
            if (Model(r))
            {
                var settings = _config?.card_settings;
                if (POIEditorToolWindow.MediaAssetFor(r.file, settings?.media_resources_path, MediaKind.Model, settings?.default_media_library_resources_path) is GameObject asset)
                {
                    _preview = UnityEngine.Object.Instantiate(asset);
                    _preview.hideFlags = HideFlags.HideAndDontSave;
                }
                return;
            }
            _preview = GameObject.CreatePrimitive(PrimitiveType.Quad);
            UnityEngine.Object.DestroyImmediate(_preview.GetComponent<Collider>());
            _preview.name = "WorldSpotPreview";
            _preview.hideFlags = HideFlags.HideAndDontSave;
            var shader = Shader.Find("Sprites/Default");
            if (shader != null)
                _preview.GetComponent<MeshRenderer>().sharedMaterial = new Material(shader) { mainTexture = _picture, color = new Color(1f, 1f, 1f, PreviewAlpha), hideFlags = HideFlags.HideAndDontSave };
        }

        private static void Fit()
        {
            var frame = Frame();
            if (_preview == null || frame == null) return;
            var t = _preview.transform;
            t.rotation = frame.rotation * _pose.Rotation;
            if (Model(Record))
            {
                t.position = frame.TransformPoint(_pose.Position);
                t.localScale = Vector3.one * (_pose.Scale * frame.lossyScale.x);
                return;
            }
            t.position = frame.TransformPoint(Centre());
            t.localScale = new Vector3(_pose.Scale, (float)(_pose.Scale * Aspect), 1f) * frame.lossyScale.x;
        }

        private static Vector2 SizeOf() => WorldMatchRule.SizeM(_pose, Aspect, Model(Record) ? _box : null);

        private static Vector3 Centre() => _pose.Apply(CentreOf(Record, Aspect, _box));

        private static Vector3 CentreOf(MediaRecord r, double aspect, Bounds box) =>
            Model(r) ? box.center : new Vector3(0.5f, (float)(-aspect / 2), 0f);

        private static Bounds Seen(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.one);
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            return b;
        }

        public static Transform Frame()
        {
            if (FrameForTest != null) return FrameForTest();
            var session = UnityEngine.Object.FindFirstObjectByType<WallSession>();
            if (session == null) return null;
            if (!Application.isPlaying || session.Config == null) return session.MarkerSpawnRoot;
            var match = Record?.world?.match;
            double x = match != null && WorldMatchRule.Count(match) > 0 ? WorldMatchRule.Wall(match[0].wall).x : _pose.Position.x;
            return session.Faces.At(x * 100.0);
        }

        private static WallPrintsBackdrop Backdrop() => UnityEngine.Object.FindFirstObjectByType<WallPrintsBackdrop>(FindObjectsInactive.Include);

        private static POIData Poi(WallConfigData config, string id) =>
            string.IsNullOrEmpty(id) ? null : config?.pois?.Find(p => p != null && p.id == id);

        private static Vector3 Flat(Vector3 v) => new(v.x, v.y, 0f);

        private static float Twist(Quaternion q)
        {
            var right = q * Vector3.right;
            return Mathf.Atan2(right.y, right.x) * Mathf.Rad2Deg;
        }
    }
}
