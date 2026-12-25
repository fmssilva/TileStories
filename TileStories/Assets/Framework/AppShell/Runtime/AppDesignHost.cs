// Applies the wall's app/design.json, app/icons.json and app/helpers.json to the running app.
// Theme styles, knob cells, profile, cues, bright light, part options, icon colour per Style, icon labels, the helpers' choices and celebrations; read on scene load
// and on each live push (LivePlayModeDesignApplier), null = defaults. Bright light: Auto reads the AR camera's estimate.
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

        public static IEnumerator Read(WallSession session)
        {
            AppDesignSettings design = null;
            var read = session.Documents.Read(AppShellRegistrations.Design, r => design = r);
            while (read.MoveNext()) yield return read.Current;
            Apply(design);
            AppIconsSettings icons = null;
            var readIcons = session.Documents.Read(AppShellRegistrations.Icons, r => icons = r);
            while (readIcons.MoveNext()) yield return readIcons.Current;
            ApplyIcons(icons);
            AppHelpersSettings helpers = null;
            var readHelpers = session.Documents.Read(AppShellRegistrations.Helpers, r => helpers = r);
            while (readHelpers.MoveNext()) yield return readHelpers.Current;
            ApplyHelpers(helpers);
            var profile = AppProfileHost.Read(session);
            while (profile.MoveNext()) yield return profile.Current;
        }

        public static void Apply(AppDesignSettings design)
        {
            design ??= new AppDesignSettings();
            ThemeController.SetThemeStyles(design.themes?.Picked());
            ThemeController.SetAppCells(CellsOf(design.theme));
            AppProfileHost.UseDesign(design);
            UiCueService.Apply(design.cues);
            BrightLightReader.Apply(design.bright_light);
            ThemeController.SetPartOptions(KitOptions.Valid(PartOptionsOf(design.components)));
        }

        public static void ApplyIcons(AppIconsSettings icons)
        {
            icons ??= new AppIconsSettings();
            ThemeController.SetIconColours(ThemeController.IconColoursOf(icons.ColourOn));
            ThemeController.SetIconLabels(icons.show_labels, icons.Labels());
        }

        public static void ApplyHelpers(AppHelpersSettings helpers)
        {
            helpers ??= new AppHelpersSettings();
            Helpers.Use(helpers.RunLength, helpers.EdgeLight, helpers.FigureSize, helpers.Snap, helpers.Goal);
        }

        private static Dictionary<string, string> PartOptionsOf(AppComponentPicks c)
        {
            var o = new Dictionary<string, string>();
            if (c == null) return o;
            o[KitOptions.Notice.Name] = c.notice;
            o[KitOptions.SubRowWell.Name] = c.wellLook;
            o[KitOptions.SubRowPeriod.Name] = c.periodLook;
            o[KitOptions.NavHighlight.Name] = c.navHighlight;
            o[KitOptions.NavHiLook.Name] = c.navHiLook;
            o[KitOptions.NavDepth.Name] = float.IsNaN(c.navDepth) ? null : KitOption.Text(Mathf.Clamp(c.navDepth, -1f, 1f));
            o[KitOptions.LiveLight.Name] = c.liveLight;
            o[KitOptions.Aurora.Name] = c.aurora;
            return o;
        }

        public static IReadOnlyDictionary<string, List<ScopeCell>> CellsOf(AppThemePicks theme)
        {
            var withCells = theme?.knobs?.Where(k => k != null && k.knob != "" && k.cells != null && k.cells.Count > 0).ToList();
            return withCells == null || withCells.Count == 0 ? null : withCells.ToDictionary(k => k.knob, k => k.cells);
        }
    }

    public sealed class BrightLightReader : MonoBehaviour
    {
        private static BrightLightSettings _settings = new BrightLightSettings();

        public static BrightLightSettings Settings => _settings;
        private ARCameraManager _camera;

        public static void Apply(BrightLightSettings settings)
        {
            _settings = settings ?? new BrightLightSettings();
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

        private void OnFrame(ARCameraFrameEventArgs args)
        {
            var light = args.lightEstimation;
            bool bright = BrightLightRule.IsBright(_settings.mode, _settings.threshold,
                BrightLightRule.Brightness(light.averageBrightness, light.averageIntensityInLumens));
            if (bright != ThemeController.SunBright) ThemeController.SetSun(bright);
        }
    }
}
