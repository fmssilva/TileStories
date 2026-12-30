using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Find
{
    // The minimap: one dot per POI on the kit's panel (TsPanel), the map at the kit's wall-plan size (TsMiniPlan.WallSize); a tap selects the
    // nearest shown dot's POI. Dots wear the POI's category colour (the wall's data), «dots only» the kit's plan dot (TsMiniPlan.DotToken).
    public sealed class MinimapView : IDisposable
    {
        public const float SelectedScale = 1.5f;
        public const float FadedOpacity = 0.35f;

        public VisualElement Root { get; }
        private readonly VisualElement _map;
        private readonly Dictionary<string, VisualElement> _dots = new();
        private readonly Dictionary<string, Vector2> _positions = new();
        private HashSet<string> _visibleIds;
        private Vector2 _downAt;

        public MinimapView(VisualElement parent)
        {
            Root = new TsPanel { name = "minimap" };
            _map = new VisualElement { name = "minimap-map" };
            _map.style.width = _map.style.height = TsMiniPlan.WallSize;
            _map.RegisterCallback<PointerDownEvent>(evt => _downAt = _map.WorldToLocal(evt.position), TrickleDown.TrickleDown);
            TsTap.Hook(_map, () =>
            {
                var size = _map.contentRect.size;
                if (size.x <= 0f || size.y <= 0f) return;
                TapAt(new Vector2(_downAt.x / size.x, 1f - _downAt.y / size.y));
            });
            Root.Add(_map);
            parent.Add(Root);

            SelectionEventBus.OnMarkerSelected += OnSelectionChanged;
            SelectionEventBus.OnSelectionCleared += OnSelectionCleared;
        }

        public bool IsShown => Root.style.display != DisplayStyle.None;
        public void SetShown(bool shown) => Root.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;

        public IReadOnlyDictionary<string, Vector2> Positions => _positions;

        public VisualElement DotOf(string poiId) => _dots.TryGetValue(poiId, out var d) ? d : null;

        public bool IsDotShown(string poiId) => _dots.ContainsKey(poiId) && (_visibleIds == null || _visibleIds.Contains(poiId));

        public void Rebuild(IReadOnlyList<(POIData poi, Vector3 world)> points, MinimapSettings settings, SpriteKeyLibrary icons, WallMarkerStyle style)
        {
            style ??= WallMarkerStyle.Default;
            _map.Clear();
            _dots.Clear();
            _positions.Clear();
            settings ??= new MinimapSettings();

            var placed = new List<POIData>();
            var worlds = new List<Vector3>();
            if (points != null)
                foreach (var (poi, world) in points)
                    if (poi != null && !string.IsNullOrEmpty(poi.id))
                    {
                        placed.Add(poi);
                        worlds.Add(world);
                    }

            var layout = MinimapLayout.Compute(worlds, settings);
            float tap = Mathf.Clamp(settings.tap_target_px, MinimapSettings.TapTargetMin, MinimapSettings.TapTargetMax);
            float dot = Mathf.Clamp(settings.dot_size_px, MinimapSettings.DotSizeMin, Mathf.Min(MinimapSettings.DotSizeMax, tap));
            for (int i = 0; i < placed.Count; i++)
            {
                var poi = placed[i];
                Vector2 p = layout.Normalize(worlds[i]);
                _positions[poi.id] = p;
                _dots[poi.id] = AddDot(poi, p, dot, tap, settings.icon_style, icons, style.Categories);
            }
            ApplyVisibility();
            ApplySelection(SelectionEventBus.CurrentPoiId);
        }

        public void SetVisibleIds(ICollection<string> ids)
        {
            _visibleIds = ids == null ? null : new HashSet<string>(ids);
            ApplyVisibility();
        }

        public void TapAt(Vector2 normalized)
        {
            string nearest = null;
            float best = float.MaxValue;
            foreach (var kvp in _positions)
            {
                if (!IsDotShown(kvp.Key)) continue;
                float d = (kvp.Value - normalized).sqrMagnitude;
                if (d < best) { best = d; nearest = kvp.Key; }
            }
            if (nearest != null) SelectionEventBus.Select(nearest);
        }

        private VisualElement AddDot(POIData poi, Vector2 p, float dotPx, float tapPx, string iconStyle, SpriteKeyLibrary icons, CategoryPalette categories)
        {
            var hit = new VisualElement { name = "minimap-hit-" + poi.id, tooltip = PlaceText.Name(poi), pickingMode = PickingMode.Ignore };
            hit.style.position = Position.Absolute;
            hit.style.alignItems = Align.Center;
            hit.style.justifyContent = Justify.Center;
            hit.style.left = Length.Percent(p.x * 100f);
            hit.style.top = Length.Percent((1f - p.y) * 100f);
            hit.style.width = tapPx;
            hit.style.height = tapPx;
            hit.style.translate = new Translate(Length.Percent(-50f), Length.Percent(-50f));

            var dot = new VisualElement { name = "minimap-dot-" + poi.id, pickingMode = PickingMode.Ignore };
            dot.style.alignItems = Align.Center;
            dot.style.justifyContent = Justify.Center;
            dot.style.width = dotPx;
            dot.style.height = dotPx;
            dot.style.borderTopLeftRadius = dot.style.borderTopRightRadius =
                dot.style.borderBottomLeftRadius = dot.style.borderBottomRightRadius = dotPx * 0.5f;

            dot.style.backgroundColor = iconStyle == SelectFilterSearchOptions.IconDotsOnly
                ? KitTheme.Colour(TsMiniPlan.DotToken)
                : categories.ResolveColor(poi.category);
            if (iconStyle == SelectFilterSearchOptions.IconMini)
            {
                Sprite sprite = icons != null ? icons.Get(categories.ResolveIconKey(poi.category)) : null;
                if (sprite != null)
                {
                    var icon = new TsIcon { name = "minimap-icon-" + poi.id, Sprite = sprite };
                    dot.Add(icon);
                }
            }

            hit.Add(dot);
            _map.Add(hit);
            return dot;
        }

        private void ApplyVisibility()
        {
            foreach (var kvp in _dots)
                kvp.Value.parent.style.display = IsDotShown(kvp.Key) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void ApplySelection(string selectedId)
        {
            foreach (var kvp in _dots)
            {
                bool isSelected = kvp.Key == selectedId;
                kvp.Value.style.scale = new Scale(Vector2.one * (isSelected ? SelectedScale : 1f));
                kvp.Value.style.opacity = selectedId == null || isSelected ? 1f : FadedOpacity;
            }
        }

        private void OnSelectionChanged(string poiId) => ApplySelection(poiId);
        private void OnSelectionCleared() => ApplySelection(null);

        public void Dispose()
        {
            SelectionEventBus.OnMarkerSelected -= OnSelectionChanged;
            SelectionEventBus.OnSelectionCleared -= OnSelectionCleared;
        }
    }
}
