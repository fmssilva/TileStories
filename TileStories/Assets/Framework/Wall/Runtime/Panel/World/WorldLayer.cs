using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;

namespace TileStories.Wall
{
    // The wall's world layer: the one screen band every world piece reads, the screen UI's rows and open controls, and the panels.
    // The world container's per-session registry (plan WC "Onde vive", WP-49; the Lab's world.js worldBand / worldControls): the screen's
    // owners above the wall (the app's top row and bar, the card's sheets, the Mini, the guide's panel) register a rectangle each, in the
    // screen UI's points (an element's worldBound; null or no height while hidden), so the wall never reads their domains; the band is
    // ScreenBandRule's of those rectangles and the notch. It also owns the world-space panel settings every WallPanelView shares (the screen
    // UI's theme, render mode World Space).
    public sealed class WorldLayer : MonoBehaviour
    {
        // The band's margin and gap (pt: --ts-space-4 and --ts-space-2, the Lab's worldBand)
        public const double Margin = 16;
        public const double Gap = 8;

        private readonly List<Func<ScreenRect?>> _topRows = new();
        private readonly List<Func<ScreenRect?>> _controls = new();
        private Func<ScreenRect?> _bar;
        private readonly List<WallPanelView> _panels = new();
        private PanelSettings _worldSettings;

        public WallSession Session { get; private set; }
        public IReadOnlyList<WallPanelView> Panels => _panels;

        public static WorldLayer Of(WallSession session)
        {
            if (session == null) return null;
            var layer = session.GetComponent<WorldLayer>();
            if (layer == null) layer = session.gameObject.AddComponent<WorldLayer>();
            layer.Session = session;
            return layer;
        }

        // A row at the screen's top (the search, the route's strip, a notice docked under the search); returns its removal
        public Action AddTopRow(Func<ScreenRect?> rect) => Add(_topRows, rect);

        // An open control low on the screen (a sheet, the Mini, the guide's panel); returns its removal
        public Action AddControl(Func<ScreenRect?> rect) => Add(_controls, rect);

        // The bar at the foot (a rail at the side when taller than wide); null: none
        public void SetBar(Func<ScreenRect?> rect) => _bar = rect;

        private static Action Add(List<Func<ScreenRect?>> list, Func<ScreenRect?> rect)
        {
            if (rect == null) return () => { };
            list.Add(rect);
            return () => list.Remove(rect);
        }

        // The one band now, in the frame's points
        public ScreenBand Band(ScreenFrame f)
        {
            var safe = Screen.safeArea;
            var insets = new ScreenInsets(safe.xMin * f.PtPerPx, (Screen.height - safe.yMax) * f.PtPerPx, (Screen.width - safe.xMax) * f.PtPerPx,
                safe.yMin * f.PtPerPx);
            if (safe.width <= 0 || safe.height <= 0) insets = default;
            return ScreenBandRule.Of(f.W, f.H, Margin, Gap, Rects(_topRows), _bar?.Invoke(), Rects(_controls), insets);
        }

        private static List<ScreenRect> Rects(List<Func<ScreenRect?>> list)
        {
            var o = new List<ScreenRect>();
            foreach (var f in list)
            {
                var r = f();
                if (r.HasValue && r.Value.H > 0 && r.Value.W > 0) o.Add(r.Value);
            }
            return o;
        }

        internal void Join(WallPanelView panel)
        {
            if (!_panels.Contains(panel)) _panels.Add(panel);
        }

        internal void Leave(WallPanelView panel) => _panels.Remove(panel);

        // The world-space panel settings every wall panel shares (Services' Resources: an Editor-made asset carries the runtime shaders a
        // fresh instance lacks; the screen UI's theme, render mode World Space, Pixels Per Unit 100)
        public const string WorldSettingsPath = "TileStories/WorldPanelSettings";

        internal PanelSettings WorldSettings()
        {
            if (_worldSettings == null) _worldSettings = Resources.Load<PanelSettings>(WorldSettingsPath);
            return _worldSettings;
        }
    }
}
