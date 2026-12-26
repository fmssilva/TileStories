// A place's marker on the wall: symbol, ring, badge, label, effects.
// The uGUI world-space marker (POI_Marker.prefab: Symbol, Ring, Badge as MarkerCircleGlyphView / MarkerRingView, a TMP label, optional Pulse / Ripple / Halo effects): its look from MarkerVisualSettings, its label, visibility, density and selection alpha, and the tap target; a prefab without effects never animates.
// Displacement and the tab under a piece (U-WC2-MARK) move the root by a screen offset (ApplyMarkerOffset) from a base kept in its parent's space, so a wall that moves (AR relocalisation, the flat wall) carries it; UndisplacedWorldPosition is where it really is; Keep / Restore hand the tab back the state it found (offset, label); SinkUnder: seated no nearer the camera than the piece over it (U-MD11); StackOn: its canvas and its leader line seated in the Markers row at its distance from the wall, the line just under it (WorldLayers.Seat). Face: the face it stands on (StackOn, StandOn; else its session's spawn root, never a demo container), the one wall frame of its chosen box, pieces, panel and cluster (U-WORLD-FACES). LeaderHidden: no leader line while its place's piece is in hand (WorldLayer).
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Wall
{
    public class MarkerView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MarkerCircleGlyphView symbol;
        [SerializeField] private MarkerRingView ring;
        [SerializeField] private MarkerCircleGlyphView badge;
        [SerializeField] private TextMeshProUGUI labelText;

        [Header("Layout")]
        [SerializeField] private MarkerLayoutProportions layout = new();

        [Header("Effects (optional)")]
        [SerializeField] private MarkerPulseEffect pulseEffect;
        [SerializeField] private MarkerRippleEffect rippleEffect;
        [SerializeField] private MarkerHaloEffect haloEffect;
        [SerializeField] private MarkerEffectFlags effectFlags = MarkerEffectFlags.None;

                [Header("External assets")]
        [SerializeField] private SpriteKeyLibrary shapeLibrary;
        [SerializeField] private SpriteKeyLibrary iconLibrary;
        [SerializeField] private FontKeyLibrary fontLibrary;

        private CanvasGroup _canvasGroup;
        private Coroutine _fadeCoroutine;

        private POIAnchor _anchor;
        private Vector3 _baseLocalPosition;
        private bool _hasBasePosition;

        private Vector3 _rootBaseLocal;
        private bool _hasWorldBasePosition;
        private bool _hasMarkerOffset;
        private MarkerVisualSettings _settings = MarkerVisualSettings.Default();
        private EffectDefaults _effectDefaults;
        private Color _resolvedCategoryColor;

        private Vector2 _baseLabelSize;
        private bool _hasBaseLabelSize;
        private HierarchyStyle _hierarchyStyle;
        private bool _hasHierarchy;
        private HierarchyStyle? _styleOverride;

        private MarkerEffectFlags ActiveEffectFlags
        {
            get
            {
                var requested = _hasHierarchy ? _hierarchyStyle.EffectFlags : effectFlags;
                return _effectDefaults == null ? requested : _effectDefaults.FilterEnabled(requested);
            }
        }

        private bool _baseLabelWordWrapping;
        private TextOverflowModes _baseLabelOverflowMode;
        private TextAlignmentOptions _baseLabelAlignment;
        private Vector2 _baseLabelAnchorMin;
        private Vector2 _baseLabelAnchorMax;
                                private Vector2 _baseLabelPivot;

        private Vector2 _baseLabelAnchoredPosition;
        private bool _hasLabelPosition;
        private bool _hasLabelOffset;

        public void SetLabelVisible(bool visible)
        {
            if (labelText != null)
                labelText.enabled = visible;
        }

        public bool ShowsLabel => labelText != null && labelText.gameObject.activeSelf;
        public string LabelWords => labelText != null ? labelText.text : "";

        public Vector3[] LabelCornersWorld()
        {
            if (!ShowsLabel || !labelText.enabled || string.IsNullOrEmpty(labelText.text)) return null;
            var b = labelText.textBounds;
            var t = labelText.rectTransform;
            return new[]
            {
                t.TransformPoint(new Vector3(b.min.x, b.max.y)), t.TransformPoint(new Vector3(b.max.x, b.max.y)),
                t.TransformPoint(new Vector3(b.max.x, b.min.y)), t.TransformPoint(new Vector3(b.min.x, b.min.y)),
            };
        }

        public string PoiId { get; private set; }

        public Sprite CategoryIcon => symbol != null ? symbol.IconSprite : null;

        public string HierarchyLevelKey => _anchor?.Data?.hierarchy_level_key ?? string.Empty;

        public WallMarkerStyle Style => _settings.Style ?? WallMarkerStyle.Default;
        public int LevelPriority => Style.Levels.GetLevelPriority(HierarchyLevelKey);

        private void OnValidate()
        {
            EnsureMarkerWiring(allowCreate: false);
            ApplyLayout();
        }

        public void Initialise(
            POIAnchor anchor,
            MarkerVisualSettings settings,
            MarkerEffectFlags effects = MarkerEffectFlags.None,
            EffectDefaults effectDefaults = null,
            HierarchyStyle? styleOverride = null)
        {
            EnsureMarkerWiring(allowCreate: true);
            _anchor = anchor;
            _effectDefaults = effectDefaults;
            _styleOverride = styleOverride;
            effectFlags = effects;
            PoiId = anchor?.Data?.id ?? string.Empty;
            UseSettings(settings);

            ApplyVisuals();
            ApplyLabelState();

            var reveal = GetComponent<MarkerRevealEffect>();
            reveal?.Play(_hierarchyStyle.RevealDelaySeconds, _hierarchyStyle.RevealDurationSeconds);
        }

        public void ReapplyVisuals(MarkerVisualSettings settings)
        {
            if (_anchor?.Data == null) return;
            UseSettings(settings);
            ApplyVisuals();
            ApplyLabelState();
            ApplyEffects();
        }

        private void UseSettings(MarkerVisualSettings settings)
        {
            _settings = settings ?? MarkerVisualSettings.Default();
            layout.ringSizeRatio = _settings.RingSizeRatio;
            layout.badgeSizeRatio = _settings.BadgeSizeRatio;
            layout.badgeDirection = _settings.BadgeDirection;
            ring?.SetSpinSpeed(_settings.ContourSpinDegPerSecond);
            symbol?.SetIconSizeRatio(_settings.IconSizeRatio);
        }

        private void ResolveHierarchyStyle(POIData poi)
        {
            if (_styleOverride.HasValue)
            {
                _hierarchyStyle = _styleOverride.Value;
                _hasHierarchy = true;
                return;
            }

            _hasHierarchy = Style.Levels.TryResolveByKey(poi.hierarchy_level_key, out _hierarchyStyle);
            if (!_hasHierarchy) _hierarchyStyle = MarkerHierarchyResolver.Fallback;
        }

        public void ReapplyEffects(EffectDefaults effectDefaults)
        {
            if (_anchor?.Data == null) return;
            _effectDefaults = effectDefaults;
            ResolveHierarchyStyle(_anchor.Data);
            ApplyEffects();
        }

        private void ApplyVisuals()
        {
            if (_anchor?.Data == null) return;

            var poi = _anchor.Data;

            ResolveHierarchyStyle(poi);
            if (symbol != null)
                symbol.RectTransform.sizeDelta = Vector2.one * (_hierarchyStyle.SizeCm / 100f);
            bool levelStyle = _hierarchyStyle.OverridesLabelStyle;
            layout.labelGapRatio = levelStyle ? _hierarchyStyle.LabelGapRatio : _settings.LabelGapRatio;
            float labelFontSizeRatio = levelStyle ? _hierarchyStyle.LabelFontSizeRatio : _settings.LabelFontSizeRatio;
            string labelFontKey = levelStyle ? _hierarchyStyle.LabelFontKey : _settings.LabelFontKey;
            if (labelText != null)
            {
                labelText.fontSize = (_hierarchyStyle.SizeCm / 100f) * labelFontSizeRatio;
                var activeFontLibrary = _settings.FontLibrary != null ? _settings.FontLibrary : fontLibrary;
                var resolvedFont = activeFontLibrary != null ? activeFontLibrary.Get(labelFontKey) : null;
                if (resolvedFont != null)
                    labelText.font = resolvedFont;
            }

            MarkerVisualState state = MarkerVisualResolver.Resolve(poi, _settings);
            Style.Categories.TryResolveConfigured(poi.category, out var categoryColor, out _);
            _resolvedCategoryColor = categoryColor;
            if (Selected) state = MarkerVisualResolver.Selected(state, categoryColor);
            var shape = Selected ? MarkerVisualResolver.SelectedShape(_settings.Shape) : _settings.Shape;
            var activeIconLibrary = _settings.WallIconLibrary != null ? _settings.WallIconLibrary : iconLibrary;
            Sprite iconSprite = ResolveIconWithFallback(activeIconLibrary, state.IconKey);

            if (state.Background == SymbolBackgroundState.Hidden)
                symbol?.SetBackgroundVisible(false);
            else if (state.Background == SymbolBackgroundState.Visible)
            {
                symbol?.SetBackgroundVisible(true);
                Sprite shapeSprite = shapeLibrary?.Get(ShapeKey(shape));
                if (state.DrawShapeFill && shapeSprite != null)
                    symbol?.SetBackground(shapeSprite, state.SymbolFill);
            }
            if (state.ShowIcon)
                symbol?.SetIcon(iconSprite, _settings.IconColor, state.IconOpacity);

            if (state.ShowRing)
            {
                if (state.RingUsesCategoryHue) ring?.Apply(state.RingLevel, state.RingHueColor);
                else ring?.Apply(state.RingLevel);
            }
            else
                ring?.Hide();
            ring?.SetRotating(state.ShowRing && _hierarchyStyle.RotateContour);
            ring?.SetLineStyleLibrary(activeIconLibrary);

            bool badgeHasBackground = _settings.BadgeShape != MarkerShape.None;
            if (state.Badge == BadgeSource.Hidden)
                badge?.SetVisible(false);
            else
            {
                Sprite badgeShapeSprite = badgeHasBackground ? shapeLibrary?.Get(ShapeKey(_settings.BadgeShape)) : null;
                Sprite badgeIcon = state.BadgeIconKey != null
                    ? ResolveIconWithFallback(activeIconLibrary, state.BadgeIconKey)
                    : iconSprite;
                badge?.SetBackgroundVisible(badgeHasBackground);
                badge?.SetBackground(badgeShapeSprite, state.BadgeColor);
                badge?.SetIcon(badgeIcon, _settings.IconColor, 1f);
                badge?.SetVisible(true);
            }

            ApplyLabelText();
            ApplyLayout();
        }

        private void ApplyLabelText()
        {
            if (labelText == null || _anchor?.Data == null) return;
            string name = PlaceText.Name(_anchor.Data);
            if (name.Length > 29)
                name = name.Substring(0, 26) + "...";
            labelText.text = name;
        }

        private void OnEnable() => AppWords.Changed += OnWordsChanged;

        private void OnDisable() => AppWords.Changed -= OnWordsChanged;

        private void OnWordsChanged()
        {
            ApplyLabelText();
            ApplyLayout();
        }

        private static Sprite ResolveIconWithFallback(SpriteKeyLibrary activeIconLibrary, string preferredKey)
        {
            if (activeIconLibrary == null)
                return null;

            if (!string.IsNullOrWhiteSpace(preferredKey))
            {
                Sprite preferred = activeIconLibrary.Get(preferredKey);
                if (preferred != null)
                    return preferred;
            }

            return activeIconLibrary.Get(MarkerVisualResolver.FallbackUnknownIconKey);
        }

        private void ApplyLayout()
        {
            MarkerLayout.Apply(
                symbol?.RectTransform,
                ring?.RectTransform,
                badge?.RectTransform,
                labelText != null ? (RectTransform)labelText.transform : null,
                layout);
        }

        private void ApplyLabelState()
        {
            if (_anchor?.Data == null) return;

            bool showLabel = _hierarchyStyle.ShowLabel;

            if (labelText != null && !_hasBaseLabelSize)
            {
                _baseLabelSize = ((RectTransform)labelText.transform).sizeDelta;
                _baseLabelWordWrapping = labelText.enableWordWrapping;
                _baseLabelOverflowMode = labelText.overflowMode;
                _baseLabelAlignment = labelText.alignment;
                var baseRect = (RectTransform)labelText.transform;
                _baseLabelAnchorMin = baseRect.anchorMin;
                _baseLabelAnchorMax = baseRect.anchorMax;
                _baseLabelPivot = baseRect.pivot;
                                _hasBaseLabelSize = true;
            }

            EnsureLabelBaseCaptured();

            if (labelText != null)
            {
                labelText.gameObject.SetActive(showLabel);

                var labelRect = (RectTransform)labelText.transform;
                if (showLabel)
                {
                    labelText.enableWordWrapping = false;
                    labelText.overflowMode = TextOverflowModes.Overflow;
                    labelText.alignment = TextAlignmentOptions.Center;
                    labelRect.anchorMin = new Vector2(0.5f, 0.5f);
                    labelRect.anchorMax = new Vector2(0.5f, 0.5f);
                    labelRect.pivot = new Vector2(0.5f, 0.5f);
                    labelRect.sizeDelta = new Vector2(Mathf.Max(_baseLabelSize.x, 0.42f), _baseLabelSize.y);
                }
                else if (_hasBaseLabelSize)
                {
                    labelText.enableWordWrapping = _baseLabelWordWrapping;
                    labelText.overflowMode = _baseLabelOverflowMode;
                    labelText.alignment = _baseLabelAlignment;
                    labelRect.anchorMin = _baseLabelAnchorMin;
                    labelRect.anchorMax = _baseLabelAnchorMax;
                    labelRect.pivot = _baseLabelPivot;
                    labelRect.sizeDelta = _baseLabelSize;
                }
            }

            ApplyEffects();
        }

        private void ApplyEffects()
        {
            MarkerEffectFlags flags = ActiveEffectFlags;

            pulseEffect?.ApplyDefaults(_effectDefaults?.pulse);
            pulseEffect?.SetActive(HasEffect(flags, MarkerEffectFlags.Pulse));

            bool rings = HasEffect(flags, MarkerEffectFlags.RippleRings);
            bool discs = HasEffect(flags, MarkerEffectFlags.RippleDiscs);
            if (rippleEffect != null)
            {
                if (rings)
                {
                    rippleEffect.SetStyle(MarkerRippleEffect.RippleStyle.Rings);
                    rippleEffect.ApplyDefaults(_effectDefaults?.ripple_rings);
                }
                else if (discs)
                {
                    rippleEffect.SetStyle(MarkerRippleEffect.RippleStyle.Discs);
                    rippleEffect.ApplyDefaults(_effectDefaults?.ripple_discs);
                }
                rippleEffect.SetActive(rings || discs);
            }

            bool haloRing = HasEffect(flags, MarkerEffectFlags.HaloRing);
            bool haloDisc = HasEffect(flags, MarkerEffectFlags.HaloDisc);
            bool beacon = HasEffect(flags, MarkerEffectFlags.Beacon);
            if (haloEffect != null)
            {
                if (haloRing)
                {
                    haloEffect.Configure(symbol.RectTransform, MarkerHaloEffect.HaloVariant.Ring);
                    haloEffect.ApplyDefaults(_effectDefaults?.halo_ring);
                }
                else if (haloDisc)
                {
                    haloEffect.Configure(symbol.RectTransform, MarkerHaloEffect.HaloVariant.Disc);
                    haloEffect.ApplyDefaults(_effectDefaults?.halo_disc);
                }
                else if (beacon)
                {
                    haloEffect.Configure(symbol.RectTransform, MarkerHaloEffect.HaloVariant.Beacon);
                    haloEffect.ApplyDefaults(_effectDefaults?.beacon);
                }
                haloEffect.SetActive(haloRing || haloDisc || beacon);
            }
        }

        private static bool HasEffect(MarkerEffectFlags mask, MarkerEffectFlags effect)
        {
            return (mask & effect) != 0;
        }

        private static string ShapeKey(MarkerShape shape) => shape switch
        {
            MarkerShape.Circle => "circle",
            MarkerShape.RoundedSquare => "rounded_square",
            MarkerShape.Hexagon => "hexagon",
            MarkerShape.Diamond => "diamond",
            MarkerShape.Star => "star",
            MarkerShape.None => null,
            _ => "circle",
        };

        public void ApplyLabelOffset(Camera cam, Vector2 screenOffsetPx)
        {
            if (_anchor == null || labelText == null) return;
            if (cam == null) cam = Camera.main;
            if (cam == null) return;
            EnsureLabelBaseCaptured();
            RectTransform rt = (RectTransform)labelText.transform;

            float depthM = Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward);
            Vector2 worldOffset = MarkerLayout.ScreenPixelsToWorld(screenOffsetPx, depthM, cam);

            Vector3 screenUpWorld = MarkerOrientationResolver.ScreenUpWorld(cam);
            float rootRollDeg = MarkerOrientationResolver.RootRollDeg(transform.rotation, screenUpWorld);
            worldOffset = MarkerOrientationResolver.Rotate2D(worldOffset, -rootRollDeg);

            Vector3 rootScale = transform.lossyScale;
            float sx = Mathf.Approximately(rootScale.x, 0f) ? 1f : rootScale.x;
            float sy = Mathf.Approximately(rootScale.y, 0f) ? 1f : rootScale.y;
            Vector2 localOffset = new Vector2(worldOffset.x / sx, worldOffset.y / sy);

            rt.anchoredPosition = _baseLabelAnchoredPosition + localOffset;
            _hasLabelOffset = true;
        }

        public void ClearLabelOffset()
        {
            if (!_hasLabelOffset) return;
            _hasLabelOffset = false;
            if (labelText == null) return;

            EnsureLabelBaseCaptured();
            var rt = (RectTransform)labelText.transform;
            rt.anchoredPosition = _baseLabelAnchoredPosition;
        }

        private void EnsureLabelBaseCaptured()
        {
            if (!_hasLabelPosition && labelText != null)
            {
                _baseLabelAnchoredPosition = ((RectTransform)labelText.transform).anchoredPosition;
                _hasLabelPosition = true;
            }
        }

        public void ApplyMarkerOffset(Camera cam, Vector2 screenOffsetPx)
        {
            if (_anchor == null) return;
            if (cam == null) cam = Camera.main;
            if (cam == null) return;
            EnsureMarkerWorldBaseCaptured();

            float depthM = Vector3.Dot(transform.position - cam.transform.position, cam.transform.forward);

            Vector2 world2D = MarkerLayout.ScreenPixelsToWorld(screenOffsetPx, depthM, cam);
            Vector3 worldDelta = cam.transform.right * world2D.x + cam.transform.up * world2D.y;

            transform.position = BaseWorld + worldDelta;
            _hasMarkerOffset = true;
        }

        public readonly struct Kept
        {
            public readonly Vector3 At;
            public readonly bool Moved, Label;

            public Kept(Vector3 at, bool moved, bool label) => (At, Moved, Label) = (at, moved, label);
        }

        public Kept Keep() => new(transform.localPosition, _hasMarkerOffset, labelText == null || labelText.enabled);

        public void Restore(Kept k)
        {
            ClearMarkerOffset();
            if (k.Moved && _anchor != null)
            {
                EnsureMarkerWorldBaseCaptured();
                transform.localPosition = k.At;
                _hasMarkerOffset = true;
            }
            SetLabelVisible(k.Label);
        }

        private Transform _face;

        public Transform Face => _face != null ? _face : (_face = GetComponentInParent<WallSession>() is WallSession s && s != null ? s.MarkerSpawnRoot : transform.parent);

        public void StandOn(Transform face) => _face = face;

        public void StackOn(Transform wall)
        {
            if (wall == null) return;
            _face = wall;
            float cm = WorldDepth.Cm(transform.position, wall.position, wall.forward);
            if (TryGetComponent(out Canvas canvas)) WorldLayers.Seat(canvas, WorldLayerId.Markers, cm, WorldStackRule.MarkRank);
            if (TryGetComponent(out LineRenderer leader)) WorldLayers.Seat(leader, WorldLayerId.Markers, cm, WorldStackRule.LeaderRank);
        }

        public void SinkUnder(float pieceCm)
        {
            var face = Face;
            if (face == null) return;
            float cm = Mathf.Min(WorldDepth.Cm(UndisplacedWorldPosition, face.position, face.forward), pieceCm);
            if (TryGetComponent(out Canvas canvas)) WorldLayers.Seat(canvas, WorldLayerId.Markers, cm, WorldStackRule.MarkRank);
            if (TryGetComponent(out LineRenderer leader)) WorldLayers.Seat(leader, WorldLayerId.Markers, cm, WorldStackRule.LeaderRank);
        }

        public Vector3 UndisplacedWorldPosition => _hasMarkerOffset ? BaseWorld : transform.position;

        private Vector3 BaseWorld => transform.parent != null ? transform.parent.TransformPoint(_rootBaseLocal) : _rootBaseLocal;

        public void ClearMarkerOffset()
        {
            if (!_hasMarkerOffset) return;
            _hasMarkerOffset = false;
            if (_anchor == null) return;

            transform.localPosition = _rootBaseLocal;
            _hasWorldBasePosition = false;
        }

        private void EnsureMarkerWorldBaseCaptured()
        {
            if (!_hasWorldBasePosition)
            {
                _rootBaseLocal = transform.localPosition;
                _hasWorldBasePosition = true;
            }
        }

        internal Color LeaderLineColor => _resolvedCategoryColor;
        internal bool SymbolFillShown => symbol != null && symbol.BackgroundShown;
        internal Color SymbolFill => symbol != null ? symbol.BackgroundColour : default;
        internal float AlphaNow => _canvasGroup != null ? _canvasGroup.alpha : 1f;

        public void RefreshLeaderLine(Camera cam, DisplacementSettings settings)
        {
            if (TryGetComponent<MarkerLeaderLine>(out var leaderLine))
                leaderLine.Refresh(cam, settings);
        }

        public bool LeaderHidden { get; set; }

        internal bool TryGetLeaderLineEnds(Camera cam, out Vector3 start, out Vector3 end, out float movedPx)
        {
            start = end = default;
            movedPx = 0f;
            if (cam == null || !_visible || !_contentShown || symbol == null || LeaderHidden) return false;

            Vector3 symbolCentre = symbol.RectTransform.position;
            float symbolRadius = symbol.RectTransform.TransformVector(new Vector3(symbol.RectTransform.rect.width, 0f, 0f)).magnitude * 0.5f;

            if (_hasMarkerOffset)
            {
                movedPx = ScreenDistance(cam, BaseWorld, transform.position);
                Vector3 toShown = symbolCentre - BaseWorld;
                if (toShown.sqrMagnitude < 1e-10f) return false;
                start = BaseWorld;
                end = symbolCentre - toShown.normalized * symbolRadius;
                return true;
            }

            if (!_hasLabelOffset || labelText == null || !labelText.enabled || !labelText.gameObject.activeInHierarchy)
                return false;

            var rt = (RectTransform)labelText.transform;
            Bounds text = labelText.textBounds;
            bool hasText = text.size.x > 0f && text.size.y > 0f;
            Vector3 localCentre = hasText ? text.center : (Vector3)rt.rect.center;
            Vector2 localHalf = hasText ? (Vector2)text.extents : rt.rect.size * 0.5f;
            Vector3 labelCentre = rt.TransformPoint(localCentre);
            Vector3 labelBase = labelCentre - transform.TransformVector(rt.anchoredPosition - _baseLabelAnchoredPosition);
            movedPx = ScreenDistance(cam, labelBase, labelCentre);

            Vector3 toLabel = labelCentre - symbolCentre;
            if (toLabel.sqrMagnitude < 1e-10f) return false;
            Vector3 dir = toLabel.normalized;
            Vector3 right = rt.TransformVector(Vector3.right * localHalf.x);
            Vector3 up = rt.TransformVector(Vector3.up * localHalf.y);
            float edge = MarkerLeaderLine.EdgeDistance(-dir, right.normalized, up.normalized, right.magnitude, up.magnitude);
            start = symbolCentre + dir * symbolRadius;
            end = labelCentre - dir * edge;
            return Vector3.Dot(end - start, dir) > 0f;
        }

        private static float ScreenDistance(Camera cam, Vector3 a, Vector3 b)
        {
            Vector3 sa = cam.WorldToScreenPoint(a);
            Vector3 sb = cam.WorldToScreenPoint(b);
            return Vector2.Distance(sa, sb);
        }

        internal RectTransform LabelRect => labelText != null ? (RectTransform)labelText.transform : null;

        internal bool HasLabelOffset => _hasLabelOffset;

        internal bool LabelTextEnabled => labelText != null && labelText.enabled;

        public float SymbolDiameterMetres => symbol != null ? symbol.RectTransform.sizeDelta.x : _hierarchyStyle.SizeCm / 100f;

        public Vector3 SymbolCentreWorld => symbol != null ? symbol.RectTransform.TransformPoint(symbol.RectTransform.rect.center) : transform.position;
        public float SymbolDiameterWorld => symbol != null
            ? symbol.RectTransform.rect.width * Mathf.Abs(symbol.RectTransform.lossyScale.x)
            : SymbolDiameterMetres * Mathf.Abs(transform.lossyScale.x);

        public float GetVisualRadiusWorld()
        {
            float symbolRadius = (symbol != null ? symbol.RectTransform.sizeDelta.x : (_hierarchyStyle.SizeCm / 100f)) * 0.5f;
            float maxRadius = symbolRadius * (layout != null ? layout.ringSizeRatio : 1.18f);

            if (_settings.UseBadge && badge != null)
            {
                float badgeRadius = symbolRadius * (layout != null ? layout.badgeSizeRatio : 0.36f);
                Vector2 badgeOffset = Vector2.Scale(layout != null ? layout.badgeDirection : new Vector2(0.7f, 0.7f), new Vector2(symbolRadius, symbolRadius));
                float badgeDist = badgeOffset.magnitude + badgeRadius;
                if (badgeDist > maxRadius) maxRadius = badgeDist;
            }

            if (ActiveEffectFlags != MarkerEffectFlags.None)
            {
                maxRadius *= 1.35f;
            }

            return maxRadius;
        }

        private void EnsureMarkerWiring(bool allowCreate)
        {
            if (_canvasGroup == null)
                _canvasGroup = GetComponent<CanvasGroup>();

            if (symbol != null)
            {
                if (allowCreate) symbol.EnsureIconReference();
            }

            if (badge != null)
            {
                if (allowCreate) badge.EnsureIconReference();
            }

            if (symbol == null)
                return;

            if (pulseEffect == null && allowCreate)
                pulseEffect = GetComponent<MarkerPulseEffect>() ?? gameObject.AddComponent<MarkerPulseEffect>();
            pulseEffect?.Configure(symbol.RectTransform);

            if (rippleEffect == null && allowCreate)
                rippleEffect = GetComponent<MarkerRippleEffect>() ?? gameObject.AddComponent<MarkerRippleEffect>();
            rippleEffect?.Configure(symbol.RectTransform);

            if (haloEffect == null && allowCreate)
                haloEffect = GetComponent<MarkerHaloEffect>() ?? gameObject.AddComponent<MarkerHaloEffect>();
        }

        private const float ALPHA_FULL = 1f;
        private const float DIM_THRESHOLD = 0.001f;

        private bool _visible = true;
        private float _selectionAlpha = ALPHA_FULL;
        private float _densityFactor = 1f;
        private bool _contentShown = true;
        private bool _givenWay;
        private float _fadeTargetAlpha, _fadeTargetScale;
        private float _fadeEndsAt;

        public bool IsVisible => _visible;
        public float SelectionAlpha => _selectionAlpha;
        public float DensityFactor => _densityFactor;
        public bool ContentShown => _contentShown;
        public bool GivenWay => _givenWay;

        public float RevealDurationSeconds => _hasHierarchy
            ? _hierarchyStyle.RevealDurationSeconds
            : MarkerHierarchyResolver.Fallback.RevealDurationSeconds;

        public static float ComposeAlpha(bool visible, float selectionAlpha, float densityFactor) =>
            visible ? Mathf.Clamp01(selectionAlpha) * Mathf.Clamp01(densityFactor) : 0f;

        public static float ComposeAlpha(bool visible, float selectionAlpha, float densityFactor, bool contentShown) =>
            contentShown ? ComposeAlpha(visible, selectionAlpha, densityFactor) : 0f;

        public bool Selected { get; private set; }

        public void SetSelected(bool selected)
        {
            if (Selected == selected) return;
            Selected = selected;
            ApplyVisuals();
            MoveToLook(0f);
        }

        public void SetVisible(bool visible) => SetVisible(visible, 0f);

        public void SetVisible(bool visible, float fadeDuration)
        {
            _visible = visible;
            MoveToLook(fadeDuration);
        }

        public void SetSelectionAlpha(float alpha, float fadeDuration)
        {
            _selectionAlpha = Mathf.Clamp01(alpha);
            MoveToLook(fadeDuration);
        }

        public void SetContentShown(bool shown, float fadeDuration)
        {
            if (_contentShown == shown) return;
            _contentShown = shown;
            MoveToLook(fadeDuration, true);
        }

        public void SetGivenWay(bool given, float fadeDuration)
        {
            if (_givenWay == given) return;
            _givenWay = given;
            MoveToLook(fadeDuration);
        }

        public void SetDensityFactor(float factor, float fadeDuration)
        {
            _densityFactor = Mathf.Clamp01(factor);
            MoveToLook(fadeDuration);
        }

        private void MoveToLook(float fadeDuration, bool ownFade = false)
        {
            if (_canvasGroup == null)
                _canvasGroup = GetComponent<CanvasGroup>();

            float targetAlpha = _givenWay ? 0f : Selected ? ComposeAlpha(true, 1f, 1f, _contentShown) : ComposeAlpha(_visible, _selectionAlpha, _densityFactor, _contentShown);
            float targetScale = Selected ? 1f : _densityFactor;
            bool interactive = targetAlpha > DIM_THRESHOLD;

            var reveal = GetComponent<MarkerRevealEffect>();
            if (_fadeCoroutine != null && isActiveAndEnabled && Time.unscaledTime < _fadeEndsAt && Mathf.Approximately(_fadeTargetAlpha, targetAlpha) && Mathf.Approximately(_fadeTargetScale, targetScale))
                return;

            if (reveal != null)
            {
                if (ownFade && !reveal.IsPlaying) reveal.KeepRest(targetAlpha, targetScale);
                else reveal.SetRest(targetAlpha, targetScale);
                if (reveal.IsPlaying)
                {
                    SetInteractive(interactive);
                    return;
                }
            }

            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
                _fadeCoroutine = null;
            }

            if (!Application.isPlaying || fadeDuration <= 0f || !isActiveAndEnabled)
            {
                if (_canvasGroup != null) _canvasGroup.alpha = targetAlpha;
                transform.localScale = Vector3.one * targetScale;
                SetInteractive(interactive);
                return;
            }

            _fadeEndsAt = Time.unscaledTime + fadeDuration;
            _fadeTargetAlpha = targetAlpha;
            _fadeTargetScale = targetScale;
            _fadeCoroutine = StartCoroutine(FadeCoroutine(targetAlpha, targetScale, fadeDuration));
        }

        private void SetInteractive(bool interactive)
        {
            if (_canvasGroup == null) return;
            _canvasGroup.interactable = interactive;
            _canvasGroup.blocksRaycasts = interactive;
        }

        private IEnumerator FadeCoroutine(float targetAlpha, float targetScale, float duration)
        {
            float startAlpha = _canvasGroup != null ? _canvasGroup.alpha : targetAlpha;
            float startScale = transform.localScale.x;
            SetInteractive(targetAlpha > DIM_THRESHOLD);

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float smooth = t * t * (3f - 2f * t);
                if (_canvasGroup != null) _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, smooth);
                transform.localScale = Vector3.one * Mathf.Lerp(startScale, targetScale, smooth);
                yield return null;
            }

            if (_canvasGroup != null) _canvasGroup.alpha = targetAlpha;
            transform.localScale = Vector3.one * targetScale;
            _fadeCoroutine = null;
        }
    }
}
