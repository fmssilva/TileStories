using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The screen's format, live: its classes on every root and the panel's scale.
    // The screen's format, live: size, dpi and safe area to the theme's format classes and the panel's scale.
    // On the app's own object (AppBoot). Each frame it compares the screen's size, dpi and safe area with the last it saw; on a change
    // ScreenFormatRule.Now picks the format and ThemeController.SetFormat swaps the root classes of every marked screen (USS has no
    // media query). Panel units are dp: on a device every panel's scale is dpi / 160; in the Editor the Game view's pixels are dp
    // (its Screen.dpi is the monitor's: a 390 px view would read as a tablet), so the scale stays the asset's 1 and nothing is written.
    public sealed class AppFormatHost : MonoBehaviour
    {
        public const float DpPerInch = 160f;

        private int _width, _height;
        private float _dpi;
        private Rect _safe;
        private int _documents;

        // The dpi the format is read at: the device's (unknown = one px per dp); the Editor's Game view counts its pixels as dp
        public static float DpiNow => Application.isEditor || Screen.dpi <= 0f ? DpPerInch : Screen.dpi;

        private void OnEnable() => Read(true);

        private void Update() => Read(false);

        // Read the screen; apply the format when anything moved
        private void Read(bool force)
        {
            float dpi = DpiNow;
            bool moved = force || Screen.width != _width || Screen.height != _height || dpi != _dpi || Screen.safeArea != _safe;
            if (moved)
            {
                _width = Screen.width;
                _height = Screen.height;
                _dpi = dpi;
                _safe = Screen.safeArea;
                Apply();
            }
            if (!Application.isEditor) ScalePanels(moved);
        }

        // The format of the screen as it is now, to every marked root
        public static void Apply()
        {
            var formats = ThemeController.Formats;
            if (formats == null || formats.Count == 0 || Screen.width <= 0 || Screen.height <= 0) return;
            var pad = SafeAreaHelper.GetCurrent();
            var now = ScreenFormatRule.Now(Screen.width, Screen.height, DpiNow, new SafeInsets(pad.top, pad.right, pad.bottom, pad.left), formats,
                ThemeController.FormatRule);
            ThemeController.SetFormat(now);
        }

        // A device's panels in dp: each PanelSettings in use takes dpi / 160 (again when a scene brought new documents)
        private void ScalePanels(bool moved)
        {
            var documents = FindObjectsByType<UIDocument>(FindObjectsSortMode.None);
            if (!moved && documents.Length == _documents) return;
            _documents = documents.Length;
            float scale = _dpi / DpPerInch;
            foreach (var d in documents)
                if (d.panelSettings != null && !Mathf.Approximately(d.panelSettings.scale, scale)) d.panelSettings.scale = scale;
        }
    }
}
