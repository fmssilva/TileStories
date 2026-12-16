using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // How a screen row bounds the wall's world (WorldLayer.Add): a row at the top (the search, a route's strip, a notice under the search)
    // bounds the band from above; the bar at the foot (a rail at the side when taller than wide); an open control low on the screen (a
    // sheet, the Mini, the guide's panel) bounds it from below and hides what its class hides under it; a piece at the side (the zoom
    // buttons, the guide's button, the dock) is an obstacle the free-side solver keeps clear of, and never hides anything (WP-64)
    public enum WorldRow { Top, Bar, Control, Side }

    // The wall's world layer: the one screen band every world piece reads, the screen UI's rows, and the panels.
    // The world container's per-session registry (plan WC "Onde vive", WP-49, WP-64; the Lab's world.js worldBand / worldControls,
    // wall-panel.js wpObstacles): each owner of a screen row registers its own rectangle once (Add, one call for every kind), in the screen
    // UI's points (ScreenFrame.RectOf(element): null while hidden), so the wall never reads their domains: Find its search row, AppShell
    // the bar and the guide's panel, Card the sheet and the Mini, Wall's zoom buttons. The band is ScreenBandRule's of those rectangles and
    // the notch (Screen.safeArea). It holds the container's two levels every panel resolves its class over (the App tab's
    // app/world.json and the wall's override world.json: read once, a live push replaces them), and the world-space panel settings every WallPanelView shares (the screen UI's theme, World Space).
    [DefaultExecutionOrder(210)]
    public sealed class WorldLayer : MonoBehaviour
    {
        // The band's gap (pt: --ts-space-2, the Lab's worldBand); its margin is the levels' (WorldClassResolver.MarginOf)
        public const double Gap = 8;

        private readonly List<(WorldRow role, Func<ScreenRect?> rect)> _rows = new();
        private readonly List<WallPanelView> _panels = new();
        private PanelSettings _worldSettings;

        public WallSession Session { get; private set; }
        public IReadOnlyList<WallPanelView> Panels => _panels;
        // The wall's override now (world.json; empty until read = nothing changed)
        public WorldDocument World { get; private set; } = new();
        // The App tab's definition now (app/world.json; empty until read = the framework's)
        public AppWorldDocument App { get; private set; } = new();

        // The chosen place guided at Half and the Show frame on a wall target (DC-80/88, DC-214): ticked in this layer's one pass
        public ChosenPlaceGuide Chosen => _chosen ??= new ChosenPlaceGuide(this);
        private ChosenPlaceGuide _chosen;

        // Azu on the wall (U-DC21, DC-178/197): the world container's client 4, after the chosen-place guide in the one pass
        public AzuWorldView Azu => _azu ??= new AzuWorldView(this);
        private AzuWorldView _azu;

        // The layer's one pass per frame: the frame client after the panels have placed (WallPanelView runs at 200), then Azu
        private void LateUpdate()
        {
            _chosen?.Tick();
            _azu?.Tick();
        }

        private void OnDestroy()
        {
            _chosen?.Dispose();
            _azu?.Dispose();
        }

        public static WorldLayer Of(WallSession session)
        {
            if (session == null) return null;
            var layer = session.GetComponent<WorldLayer>();
            if (layer != null) return layer;
            layer = session.gameObject.AddComponent<WorldLayer>();
            layer.Session = session;
            if (layer.isActiveAndEnabled) layer.StartCoroutine(layer.Read());
            return layer;
        }

        private System.Collections.IEnumerator Read()
        {
            WorldDocument record = null;
            AppWorldDocument app = null;
            var read = Session.Documents.Read(WallRegistrations.World, r => record = r);
            while (read.MoveNext()) yield return read.Current;
            read = Session.Documents.Read(WallRegistrations.AppWorld, r => app = r);
            while (read.MoveNext()) yield return read.Current;
            if (!_held) Use(record, app);
        }

        // Use these levels now (the read, a live push from the Editor, a test: a push before the read ends wins); null = empty
        public void Use(WorldDocument world, AppWorldDocument app)
        {
            World = world ?? new WorldDocument();
            App = app ?? new AppWorldDocument();
            _held = true;
        }

        // Use this wall override now, the App tab's kept
        public void Use(WorldDocument world) => Use(world, App);

        private bool _held;

        // A screen row, its rectangle asked each frame (null or no size: not on the screen); returns its removal
        public Action Add(WorldRow role, Func<ScreenRect?> rect)
        {
            if (rect == null) return () => { };
            var entry = (role, rect);
            _rows.Add(entry);
            return () => _rows.Remove(entry);
        }

        // The rows of one kind on the screen now
        public List<ScreenRect> Rows(WorldRow role)
        {
            var o = new List<ScreenRect>();
            foreach (var (r, f) in _rows)
            {
                if (r != role) continue;
                var v = f();
                if (v.HasValue && v.Value.H > 0 && v.Value.W > 0) o.Add(v.Value);
            }
            return o;
        }

        // What a screen chip hides under now (ScreenBandRule.Covered): the open controls and every shown wall panel's box (the frame's points)
        public List<ScreenRect> Covers()
        {
            var o = Rows(WorldRow.Control);
            foreach (var p in _panels)
                if (p != null && p.Shown) o.Add(new ScreenRect(p.Box.X, p.Box.Y, p.Box.W, p.Box.H));
            return o;
        }

        // The one band now, in the frame's points
        public ScreenBand Band(ScreenFrame f)
        {
            // - the notch's insets (Screen.safeArea: origin bottom-left; its top inset is the height above its yMax)
            var safe = Screen.safeArea;
            var insets = safe.width > 0 && safe.height > 0
                ? new SafeInsets((float)((Screen.height - safe.yMax) * f.PtPerPx), (float)((Screen.width - safe.xMax) * f.PtPerPx), (float)(safe.yMin * f.PtPerPx), (float)(safe.xMin * f.PtPerPx))
                : default;
            var bars = Rows(WorldRow.Bar);
            return ScreenBandRule.Of(f.W, f.H, WorldClassResolver.MarginOf(World, App), Gap, Rows(WorldRow.Top), bars.Count > 0 ? bars[0] : (ScreenRect?)null, Rows(WorldRow.Control), insets);
        }

        // The screen UI's root the guide draws on (the edge indicator): the top screen-space document's (its points are the frame's)
        internal VisualElement ScreenRoot()
        {
            UIDocument top = null;
            foreach (var doc in FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
            {
                if (doc == null || doc.panelSettings == null || doc.panelSettings.renderMode != PanelRenderMode.ScreenSpaceOverlay) continue;
                if (doc.rootVisualElement == null || doc.rootVisualElement.panel == null) continue;
                if (top == null || doc.sortingOrder > top.sortingOrder) top = doc;
            }
            return top != null ? top.rootVisualElement : null;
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
