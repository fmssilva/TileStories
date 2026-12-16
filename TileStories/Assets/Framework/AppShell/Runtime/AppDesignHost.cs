using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.AppShell
{
    // Applies the wall's app/design.json to the theme, the motion, the cues and bright light.
    // Applies the wall's app/design.json (AppDesignSettings) to the running app: the style each Theme wears and the knobs' cells to
    // ThemeController, the start Theme, the motion level and Reduce Motion's transition through the visitor's profile
    // (AppProfileHost.UseDesign: the Theme and the motion knob's option are the author's side of it), the UI cues to UiCueService, bright light to the AR camera's BrightLightReader,
    // and the app-state notices' look to TsNotice. It reads the record through the session (WallSession.Documents) when a scene with a
    // wall loads, and applies it again on each live push from the POI Editor (LivePlayModeDesignApplier).
    public static class AppDesignHost
    {
        public const string Cut = "cut";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Hook()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var session = Object.FindFirstObjectByType<WallSession>();
            if (session == null || session.Config == null) return;
            AppProfileHost.UseWall(session);
            AppWordsHost.UseWall(session);
            session.StartCoroutine(Read(session));
        }

        // Read the wall's app/design.json through the session and apply it, then the profile (it resolves on the design's picks)
        public static IEnumerator Read(WallSession session)
        {
            AppDesignSettings design = null;
            var read = session.Documents.Read(AppShellRegistrations.Design, r => design = r);
            while (read.MoveNext()) yield return read.Current;
            Apply(design);
            var profile = AppProfileHost.Read(session);
            while (profile.MoveNext()) yield return profile.Current;
        }

        // Apply one wall's design picks (null = the defaults)
        public static void Apply(AppDesignSettings design)
        {
            design ??= new AppDesignSettings();
            ThemeController.SetThemeStyles(design.themes?.Picked());
            ThemeController.SetAppCells(CellsOf(design.theme));
            // - the style, the text step and the motion are the visitor's profile's: the design is its author's side
            AppProfileHost.UseDesign(design);
            UiCueService.Apply(design.cues);
            BrightLightReader.Apply(design.bright_light);
            // - the kit parts' look options (U-CL K10, KIT-32: one mechanism, the marked roots' classes)
            ThemeController.SetPartOptions(KitOptions.Valid(PartOptionsOf(design.components)));
        }

        // The app's picks (app/design.json components) as part options; null = every part's default
        private static Dictionary<string, string> PartOptionsOf(AppComponentPicks c)
        {
            var o = new Dictionary<string, string>();
            if (c == null) return o;
            o[KitOptions.Notice.Name] = c.notice;
            o[KitOptions.SubRowLines.Name] = c.subRow;
            o[KitOptions.SubRowWell.Name] = c.wellLook;
            o[KitOptions.SubRowPeriod.Name] = c.periodLook;
            o[KitOptions.NavHighlight.Name] = c.navHighlight;
            o[KitOptions.NavHiLook.Name] = c.navHiLook;
            o[KitOptions.NavDepth.Name] = float.IsNaN(c.navDepth) ? null : KitOption.Text(Mathf.Clamp(c.navDepth, -1f, 1f));
            o[KitOptions.LiveLight.Name] = c.liveLight;
            o[KitOptions.Aurora.Name] = c.aurora;
            return o;
        }

        // The knobs that hold cells, by knob; null when none does (every knob shows its style's own)
        public static IReadOnlyDictionary<string, List<ScopeCell>> CellsOf(AppThemePicks theme)
        {
            var withCells = theme?.knobs?.Where(k => k != null && k.knob != "" && k.cells != null && k.cells.Count > 0).ToList();
            return withCells == null || withCells.Count == 0 ? null : withCells.ToDictionary(k => k.knob, k => k.cells);
        }
    }

    // Bright light on the device: the AR camera's light estimate each frame -> BrightLightRule -> ThemeController.SetSun.
    // Under Auto it asks the camera for its ambient intensity (ARCore gives a brightness, ARKit lumens) and sets the sun state as the
    // estimate crosses the threshold; Off asks nothing and keeps the state normal. Without an AR camera (the Editor's mock wall) nothing
    // estimates, so the state stays normal.
    public sealed class BrightLightReader : MonoBehaviour
    {
        private static BrightLightSettings _settings = new BrightLightSettings();

        // The author's settings applied last (the live-sync matrix reads them)
        public static BrightLightSettings Settings => _settings;
        private ARCameraManager _camera;

        // The author's settings; on the scene's AR camera, made once
        public static void Apply(BrightLightSettings settings)
        {
            _settings = settings ?? new BrightLightSettings();
            // - only a running app reads the camera: an Editor apply never adds a component to an open scene
            if (!Application.isPlaying) return;
            var camera = Object.FindFirstObjectByType<ARCameraManager>();
            if (camera == null)
            {
                ThemeController.SetSun(false);
                return;
            }
            var reader = camera.GetComponent<BrightLightReader>();
            if (reader == null) reader = camera.gameObject.AddComponent<BrightLightReader>();
            reader.Listen(camera);
        }

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => _settings = new BrightLightSettings();

        private void Listen(ARCameraManager camera)
        {
            _camera = camera;
            bool auto = _settings.mode == BrightLightRule.Auto;
            if (auto) camera.requestedLightEstimation |= LightEstimation.AmbientIntensity;
            camera.frameReceived -= OnFrame;
            if (auto) camera.frameReceived += OnFrame;
            else ThemeController.SetSun(false);
        }

        private void OnDestroy()
        {
            if (_camera != null) _camera.frameReceived -= OnFrame;
        }

        // One camera frame: the estimate's brightness against the threshold
        private void OnFrame(ARCameraFrameEventArgs args)
        {
            var light = args.lightEstimation;
            bool bright = BrightLightRule.IsBright(_settings.mode, _settings.threshold,
                BrightLightRule.Brightness(light.averageBrightness, light.averageIntensityInLumens));
            if (bright != ThemeController.SunBright) ThemeController.SetSun(bright);
        }
    }
}
