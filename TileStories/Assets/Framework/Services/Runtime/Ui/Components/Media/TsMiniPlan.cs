// A 360's mini-plan: compass tile, ring, view cone, viewer's dot.
// MD-14, 472 (kit since U-CL-PROP-MEDIA): north up, painted from the theme's --ts-media-plan-* rows; the cone is given (a domain rule computes it); no
// plan picture yet (MD-472). Beacon(at): the helpers' beacon (H5, Helpers.Show) at a point of the tile (0-1 each way).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace TileStories.Services
{
    public sealed class TsMiniPlan : VisualElement
    {
        public const string Block = "ts-mini-plan";
        private const int StepsPerQuarter = 8;
        public const string LineToken = "--ts-media-plan-line", ConeToken = "--ts-media-plan-cone", DotToken = "--ts-media-plan-dot";
        public const string RingToken = "--ts-media-plan-ring", DotSizeToken = "--ts-media-plan-dot-size", ConeAlphaToken = "--ts-media-plan-cone-alpha";

        public (float From, float To) Cone { get; private set; }

        private Color _line = Color.clear, _cone = Color.clear, _dot = Color.clear;
        private float _ring = 1f, _dotSize = 4f, _coneAlpha = 1f;

        public TsMiniPlan()
        {
            name = "mini-plan";
            AddToClassList(Block);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(_ => Restyled());
            RegisterCallback<GeometryChangedEvent>(_ => PlaceBeacon());
        }

        public void Show((float From, float To) cone)
        {
            Cone = cone;
            MarkDirtyRepaint();
        }

        private HelperHandle _beacon;

        public HelperBeacon BeaconView => _beacon?.Part<HelperBeacon>();
        public Vector2? BeaconAt { get; private set; }

        public void Beacon(Vector2? at)
        {
            BeaconAt = at;
            _beacon ??= Helpers.Show(HelperKind.Beacon, HelperTarget.On(this, "mini-plan-beacon"), this);
            PlaceBeacon();
        }

        private void PlaceBeacon()
        {
            var rect = contentRect;
            bool laid = rect.width > 0f && rect.height > 0f;
            BeaconView?.At(BeaconAt.HasValue && laid ? rect.position + Vector2.Scale(BeaconAt.Value, rect.size) : null);
        }

        public static List<Vector2> ConePolygon(float fromDeg, float toDeg, Vector2 centre, float radius)
        {
            float span = Mathf.Repeat(toDeg - fromDeg, 360f);
            int steps = Mathf.Max(1, Mathf.CeilToInt(span / 90f * StepsPerQuarter));
            var points = new List<Vector2> { centre };
            for (int i = 0; i <= steps; i++) points.Add(At(centre, radius, fromDeg + span * i / steps));
            return points;
        }

        public static Vector2 At(Vector2 centre, float radius, float bearingDeg)
        {
            float b = bearingDeg * Mathf.Deg2Rad;
            return centre + new Vector2(Mathf.Sin(b), -Mathf.Cos(b)) * radius;
        }

        private void Restyled()
        {
            ReadTheme();
            MarkDirtyRepaint();
        }

        private void ReadTheme()
        {
            if (ThemeController.TryResolverFor(this, out var theme))
            {
                if (theme.TryColour(LineToken, out var line)) _line = line;
                if (theme.TryColour(ConeToken, out var cone)) _cone = cone;
                if (theme.TryColour(DotToken, out var dot)) _dot = dot;
            }
            _ring = KitTheme.Number(RingToken);
            _dotSize = KitTheme.Number(DotSizeToken);
            _coneAlpha = KitTheme.Number(ConeAlphaToken);
        }

        private void Draw(MeshGenerationContext context)
        {
            var rect = contentRect;
            if (!(rect.width > 0f) || !(rect.height > 0f)) return;
            ReadTheme();
            var centre = rect.center;
            float radius = Mathf.Min(rect.width, rect.height) * 0.5f - _ring;
            var paint = context.painter2D;
            var polygon = ConePolygon(Cone.From, Cone.To, centre, radius);
            paint.fillColor = new Color(_cone.r, _cone.g, _cone.b, _cone.a * _coneAlpha);
            paint.BeginPath();
            paint.MoveTo(polygon[0]);
            for (int i = 1; i < polygon.Count; i++) paint.LineTo(polygon[i]);
            paint.ClosePath();
            paint.Fill();
            paint.strokeColor = _line;
            paint.lineWidth = _ring;
            paint.BeginPath();
            paint.Arc(centre, radius, 0f, 360f);
            paint.Stroke();
            paint.BeginPath();
            paint.MoveTo(At(centre, radius, 0f));
            paint.LineTo(At(centre, radius - _dotSize, 0f));
            paint.Stroke();
            paint.fillColor = _dot;
            paint.BeginPath();
            paint.Arc(centre, _dotSize * 0.5f, 0f, 360f);
            paint.Fill();
        }
    }
}
