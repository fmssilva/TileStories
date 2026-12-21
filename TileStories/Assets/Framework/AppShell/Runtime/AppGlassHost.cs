// The app's glass world (U-CL-PROP-MEDIA): one hidden TsGlassSource under every screen, fed the flat wall's photo where it lies on screen, so each n1 face blurs the wall behind it; the live AR feed is round U-AR-BLUR.
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    public static class AppGlassHost
    {
        private const int LookEveryFrames = 30;
        private static FlatWallView _flat;
        private static int _frames;
        private static Vector4 _place, _grade;
        private static Texture _world;

        public static TsGlassSource Source { get; private set; }
        public static double LastRenderMs { get; private set; }
        public static int Renders { get; private set; }

        public static void ResetStaticState()
        {
            Source = null; _flat = null; _world = null;
            _frames = 0; _place = default; _grade = default;
            LastRenderMs = 0; Renders = 0;
        }

        public static void Attach(VisualElement root, string layerClass)
        {
            Source = new TsGlassSource { name = "app-glass", pickingMode = PickingMode.Ignore, Hidden = true };
            Source.AddToClassList(layerClass);
            root.Insert(0, Source);
            TsGlassSource.App = Source;
            root.schedule.Execute(Feed).Every(0);
        }

        private static void Feed()
        {
            if (Source == null || Source.panel == null) return;
            if (_flat == null || _frames++ % LookEveryFrames == 0) _flat = Object.FindFirstObjectByType<FlatWallView>();
            var photo = _flat != null && _flat.isActiveAndEnabled ? _flat.Photo : null;
            var cam = _flat != null ? _flat.ViewCamera : null;
            if (photo == null || photo.sprite == null || cam == null)
            {
                _world = null;
                Source.Clear();
                return;
            }
            var b = photo.bounds;
            Vector3 lo = cam.WorldToScreenPoint(b.min), hi = cam.WorldToScreenPoint(b.max);
            float rw = Mathf.Max(1f, hi.x - lo.x), rh = Mathf.Max(1f, hi.y - lo.y);
            var place = new Vector4(Screen.width / rw, Screen.height / rh, -lo.x / rw, -lo.y / rh);
            var grade = new Vector4(photo.color.r, 1f, 1f, 0f);
            var world = photo.sprite.texture;
            if (world == _world && place == _place && grade == _grade && Source.HasWorld) return;
            (_world, _place, _grade) = (world, place, grade);
            var clock = Stopwatch.StartNew();
            Source.Show(world, place, grade);
            LastRenderMs = clock.Elapsed.TotalMilliseconds;
            Renders++;
        }
    }
}
