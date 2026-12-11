using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    // Screen-space zoom controls for ARZoomController (WP-101: Zoom controls = None + pill | One corner button | Column).
    //
    // Thin MonoBehaviour: it owns no zoom math of its own. It clones the shared UXML template into a UIDocument, applies safe-area
    // padding, and routes clicks to the ARZoomController entry points (ZoomIn / ZoomOut / ResetToBase, spec section 9).
    // Every frame it shows the wall's choice (ZoomControls, pure): None (the default) = nothing at 1x, a translucent "2x" pill while
    // zoomed (tap = 1x); Corner = one small expand button (tap = 1x when zoomed, else one step in); Column = the + / fit / - column,
    // the only one the wall panels keep clear of (WP-64). Pinch and double tap stay in every mode (ARZoomGestureInput). Pill and corner
    // sit bottom-right, just above the bar's row (WorldLayer), hidden under an open control. Visual constants live in ZoomControlView.uss.
    [DisallowMultipleComponent]
    public sealed class ZoomControlView : MonoBehaviour
    {
        [Header("Drivers")]
        [Tooltip("Controller whose ZoomIn/ZoomOut/ResetToBase the buttons invoke.")]
        [SerializeField] private ARZoomController _zoom;

        [Header("UI Toolkit")]
        [Tooltip("Shared UXML template cloned into the UI document root.")]
        [SerializeField] private VisualTreeAsset _template;
        [Tooltip("UIDocument the overlay mounts into on Start (the Shared PanelSettings).")]
        [SerializeField] private UIDocument _document;

        // Mount into the scene's own UIDocument (tests call Mount directly instead)
        private void Start()
        {
            if (_root == null && _document != null && _template != null && _zoom != null)
                Mount(_document);
        }

        // Follow the wall's choice and the zoom every frame (cheap: a few reads)
        private void Update()
        {
            if (_root != null && _zoom != null)
                Refresh(_zoom.Settings, ARZoomState.ZoomFactor);
        }

        // Show the pieces the choice and the zoom ask for now (tests call it with a chosen zoom)
        internal void Refresh(ZoomSettings settings, float zoom)
        {
            if (_root == null) return;
            Show(_strip, ZoomControls.ShowsColumn(settings));
            Show(_corner, ZoomControls.ShowsCorner(settings));
            bool pill = ZoomControls.ShowsPill(settings, zoom);
            Show(_pill, pill);
            if (pill) _pill.Words = ZoomControls.PillWords(zoom);
            DockAboveTheBar();
            HideUnder();
        }

        // - under an open control (the card at Half or Full, the guide's panel, the Mini) the pieces hide: never a ghost pill through it
        private void HideUnder()
        {
            var controls = _layer != null ? _layer.Rows(WorldRow.Control) : null;
            foreach (var e in new VisualElement[] { _strip, _pill, _corner })
            {
                if (e == null) continue;
                var b = e.worldBound;
                bool under = controls != null && !float.IsNaN(b.width) && b.width >= 1f && ScreenBandRule.Covered(new ScreenRect(b.x, b.y, b.width, b.height), controls);
                e.style.visibility = under ? Visibility.Hidden : StyleKeyword.Null;
            }
        }

        private static void Show(VisualElement e, bool shown)
        {
            if (e != null) e.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // - the dock's foot: just above the bar's row (a gap of the band's), where the thumb rests and away from the On tap; beside a rail
        //   (a bar taller than wide: a landscape phone, LY-05) at the foot, a gap left of it
        private void DockAboveTheBar()
        {
            if (_dock == null || _layer == null || _root.panel == null) return;
            var bars = _layer.Rows(WorldRow.Bar);
            if (bars.Count == 0) { _dock.style.bottom = StyleKeyword.Null; _dock.style.right = StyleKeyword.Null; return; }
            var size = _root.panel.visualTree.layout;
            if (float.IsNaN(size.height) || size.height <= 0f) return;
            var bar = bars[0];
            float gap = (float)WorldLayer.Gap * 2f;
            bool rail = bar.H > bar.W;
            _dock.style.bottom = rail ? gap : Mathf.Max(0f, size.height - (float)bar.T + gap);
            if (rail) _dock.style.right = Mathf.Max(0f, size.width - (float)bar.L + gap);
            else _dock.style.right = StyleKeyword.Null;
        }

        private VisualElement _strip;
        private VisualElement _dock;
        private TsChip _pill;
        private Button _corner;
        private WorldLayer _layer;
        public TsChip Pill => _pill;
        public Button CornerButton => _corner;

        private VisualElement _root;
        public VisualElement Root => _root;

        // Mount the control into a UIDocument's root. This is the single entry point
        // used by both the production harness and tests. PanelSettings lives on the
        // UIDocument itself (Shared preset) -- this class does not own it.
        public void Mount(UIDocument document)
        {
            if (document == null) throw new ArgumentException("UIDocument must be assigned", nameof(document));
            if (_template == null) throw new InvalidOperationException("ZoomControlView._template is unassigned");
            if (_zoom == null) throw new InvalidOperationException("ZoomControlView._zoom is unassigned");

            _root = _template.CloneTree();
            // - the clone's container must fill the panel: the strip docks to ITS bottom-right corner,
            //   and an empty container is 0 px tall (the strip once sat above the top of the screen)
            // - and let taps through everywhere except on the buttons themselves
            _root.style.flexGrow = 1f;
            _root.pickingMode = PickingMode.Ignore;
            SafeAreaHelper.ApplyToRoot(_root);
            ThemeController.Apply(document.rootVisualElement);
            document.rootVisualElement.Add(_root);
            BindButtons();
            // - the strip stands at the side of the wall's world: the wall panels keep clear of it (WorldLayer, WP-64)
            var session = _zoom.GetComponent<WallSession>() ?? FindFirstObjectByType<WallSession>();
            _strip = _root.Q("zoom-button-strip");
            _dock = _root.Q("zoom-dock");
            _pill = _root.Q<TsChip>("zoom-pill");
            _corner = _root.Q<Button>("zoom-corner-button");
            var strip = _strip;
            _unrow?.Invoke();
            _layer = session != null ? WorldLayer.Of(session) : null;
            // - only the column is an obstacle: hidden (display none) it has no rectangle
            _unrow = _layer != null ? _layer.Add(WorldRow.Side, () => ScreenFrame.RectOf(strip)) : null;
            Refresh(_zoom.Settings, ARZoomState.ZoomFactor);
        }

        private Action _unrow;

        private void OnDestroy() => _unrow?.Invoke();

        // Wire the buttons named in ZoomControlView.uxml to the controller.
        private void BindButtons()
        {
            if (_root == null) return;
            var zoomOut = _root.Q<Button>("zoom-out-button");
            var zoomReset = _root.Q<Button>("zoom-reset-button");
            var zoomIn = _root.Q<Button>("zoom-in-button");
            if (zoomOut != null) zoomOut.clicked += ZoomOutClicked;
            if (zoomReset != null) zoomReset.clicked += ZoomResetClicked;
            if (zoomIn != null) zoomIn.clicked += ZoomInClicked;
            if (_pill != null) _pill.clicked += ZoomResetClicked;
            if (_corner != null) _corner.clicked += CornerClicked;
        }

        // Route clicks to the static ARZoomController entry points (spec section 9).
        private void ZoomInClicked() => _zoom.ZoomIn();
        private void ZoomOutClicked() => _zoom.ZoomOut();
        private void ZoomResetClicked() => _zoom.ResetToBase();
        // - the corner button: back to 1x when zoomed, else one step in
        private void CornerClicked()
        {
            if (ZoomControls.IsZoomed(_zoom.Settings, ARZoomState.ZoomFactor)) _zoom.ResetToBase();
            else _zoom.ZoomIn();
        }
    }
}
