using System;
using System.Collections.Generic;
using System.Text;
using TileStories.LookKit;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The app's path line under a page title, from the router's crumb.
    public sealed class PathLineView : VisualElement
    {
        public const string Block = "ts-path";
        public const string TargetClass = Block + "--target";
        public static float FadeWidth => KitTheme.Number("--ts-path-fade-width");

        private readonly Label _base, _place, _ellipsis, _previous;
        private readonly VisualElement _toPlace, _toEllipsis, _toPrevious;
        private IScreenRouter _router;
        private Func<IScreenRouter> _routerOf = () => ScreenRouter.Current;
        private PathCrumbNames _crumb;

        public event Action Tapped;
        public TsTap Answer { get; }
        public event Action Drawn;

        public string Text => string.Join(" › ", Parts);
        public List<string> Parts { get; private set; } = new List<string>();
        public bool IsTarget => ClassListContains(TargetClass);
        public bool Shown => style.display == DisplayStyle.Flex;
        public const string CapsuleClass = Block + "--capsule";
        public bool Capsule { get => ClassListContains(CapsuleClass); set => EnableInClassList(CapsuleClass, value); }
        public int Pages => _crumb?.Pages ?? 0;
        public bool PlaceCut { get; private set; }
        public bool PreviousCut { get; private set; }
        public Label BaseLabel => _base;
        public Label PlaceLabel => _place;
        public Label PreviousLabel => _previous;
        public VisualElement EllipsisPill => _ellipsis;

        public PathLineView()
        {
            name = Block;
            AddToClassList(Block);
            _base = Part("base");
            _toPlace = Step();
            _place = Part("place");
            _toEllipsis = Step();
            _ellipsis = Part("ellipsis");
            _ellipsis.text = PathCrumbFitRule.Ellipsis;
            _ellipsis.RemoveFromClassList(Block + "__part");
            _ellipsis.AddToClassList(Block + "__pill");
            TsBadge.Wear(_ellipsis, "round", true);
            _toPrevious = Step();
            _previous = Part("previous");
            foreach (var e in new VisualElement[] { _base, _toPlace, _place, _toEllipsis, _ellipsis, _toPrevious, _previous }) Add(e);
            Answer = TsTap.Hook(this, () => { if (IsTarget) Tapped?.Invoke(); }, look: TsTap.Looks.Shade);
            RegisterCallback<GeometryChangedEvent>(e => { if (Mathf.Abs(e.oldRect.width - e.newRect.width) > 0.5f) Draw(); });
            RegisterCallback<AttachToPanelEvent>(_ => Hook());
            RegisterCallback<DetachFromPanelEvent>(_ => Unhook());
            Draw();
        }

        public void Use(Func<IScreenRouter> router)
        {
            _routerOf = router ?? (() => ScreenRouter.Current);
            if (panel != null) Hook();
            Refresh();
        }

        public void Refresh()
        {
            _crumb = _routerOf()?.Crumb();
            Draw();
        }

        private void Hook()
        {
            Unhook();
            _router = _routerOf();
            if (_router != null) _router.PathChanged += Refresh;
            Refresh();
        }

        private void Unhook()
        {
            if (_router != null) _router.PathChanged -= Refresh;
            _router = null;
        }

        private void Draw()
        {
            Lay();
            if (Pages == _drawnPages) return;
            _drawnPages = Pages;
            Drawn?.Invoke();
        }

        private int _drawnPages = -1;

        private void Lay()
        {
            var c = _crumb;
            bool any = c != null && PathCrumbFitRule.Shown(c.Pages);
            style.display = any ? DisplayStyle.Flex : DisplayStyle.None;
            EnableInClassList(TargetClass, any);
            pickingMode = any ? PickingMode.Position : PickingMode.Ignore;
            PlaceCut = PreviousCut = false;
            if (!any)
            {
                Parts = new List<string>();
                return;
            }
            bool root = c.Pages <= 1;
            string place = root ? "" : c.Place ?? "", previous = root ? "" : c.Previous ?? "";
            float room = Capsule && parent != null
                ? parent.contentRect.width - resolvedStyle.paddingLeft - resolvedStyle.paddingRight - resolvedStyle.borderLeftWidth - resolvedStyle.borderRightWidth
                : layout.width;
            float baseW = Width(_base, c.Base), placeW = Width(_place, place), previousW = Width(_previous, previous);
            float step = StepWidth(), pill = PillWidth();
            float available = float.IsNaN(room) || room <= 0f ? float.MaxValue : room;
            var fit = PathCrumbFitRule.Fit(baseW, placeW, previousW, pill, step, available, c.Skipped > 0);
            Parts = PathCrumbFitRule.Parts(c.Base, place, previous, c.Pages, fit);

            _base.text = c.Base ?? "";
            bool placeShown = place != "" && fit.Place > 0f, previousShown = previous != "" && fit.Previous > 0f;
            PlaceCut = placeShown && fit.Place < placeW - 0.5f;
            PreviousCut = previousShown && fit.Previous < previousW - 0.5f;
            Show(_place, _toPlace, placeShown, place, fit.Place, PlaceCut);
            Show(_ellipsis, _toEllipsis, fit.Ellipsis && !root, null, 0f, false);
            Show(_previous, _toPrevious, previousShown, previous, fit.Previous, PreviousCut);
        }

        private void Show(Label part, VisualElement stepBefore, bool shown, string words, float width, bool cut)
        {
            part.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            stepBefore.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown || words == null) return;
            StyleLength fitted = cut ? new StyleLength(Mathf.Floor(width)) : new StyleLength(StyleKeyword.Auto);
            part.style.width = fitted;
            part.text = cut ? Faded(part, words, width) : Escape(words);
        }

        private static string Faded(Label part, string words, float width)
        {
            var sb = new StringBuilder();
            float x = 0f;
            for (int i = 0; i < words.Length; i++)
            {
                float next = Width(part, words.Substring(0, i + 1));
                if (next > width) break;
                float a = FadeEdgeRule.AlphaAt((x + next) * 0.5f, width, FadeEdges.End, FadeWidth);
                sb.Append("<alpha=#").Append(Mathf.RoundToInt(a * 255f).ToString("X2")).Append('>').Append(Escape(words[i].ToString()));
                x = next;
            }
            return sb.ToString();
        }

        private static string Escape(string words) => words.Replace("<", "<noparse><</noparse>");

        private float _stepMargins = float.NaN, _pillPadding = float.NaN;

        private float StepWidth()
        {
            foreach (var step in new[] { _toPlace, _toEllipsis, _toPrevious })
                if (step.resolvedStyle.display == DisplayStyle.Flex && step.panel != null)
                {
                    float m = step.resolvedStyle.marginLeft + step.resolvedStyle.marginRight;
                    if (!float.IsNaN(m) && m > 0f) { _stepMargins = m; break; }
                }
            float w = Width((Label)_toPlace, StepWords) + (float.IsNaN(_stepMargins) ? 0f : _stepMargins);
            return float.IsNaN(w) || w < 0f ? 0f : w;
        }

        private float PillWidth()
        {
            if (_ellipsis.resolvedStyle.display == DisplayStyle.Flex && _ellipsis.panel != null)
            {
                float p = _ellipsis.resolvedStyle.paddingLeft + _ellipsis.resolvedStyle.paddingRight;
                if (!float.IsNaN(p) && p > 0f) _pillPadding = p;
            }
            float w = Width(_ellipsis, PathCrumbFitRule.Ellipsis) + (float.IsNaN(_pillPadding) ? 0f : _pillPadding);
            return float.IsNaN(w) ? 0f : w;
        }

        private static float Width(Label label, string text) =>
            string.IsNullOrEmpty(text) ? 0f : Mathf.Ceil(label.MeasureTextSize(text, 0f, MeasureMode.Undefined, 0f, MeasureMode.Undefined).x) + 1f;

        private Label Part(string part)
        {
            var label = new TsText("", "small") { UnityBox = true, name = Block + "-" + part, pickingMode = PickingMode.Ignore, enableRichText = true, Weight = "bold" };
            label.AddToClassList(Block + "__part");
            label.AddToClassList(Block + "__" + part);
            return label;
        }

        public static string StepWords => AppWords.Get("path_step");

        private VisualElement Step()
        {
            var step = new TsText(StepWords, "small") { UnityBox = true, pickingMode = PickingMode.Ignore, Weight = "bold" };
            step.AddToClassList(Block + "__step");
            return step;
        }

        public override bool ContainsPoint(Vector2 localPoint)
        {
            if (!IsTarget) return base.ContainsPoint(localPoint);
            var r = layout;
            float grow = Mathf.Max(0f, (MinTarget - r.height) * 0.5f);
            return localPoint.x >= 0f && localPoint.x <= r.width && localPoint.y >= -grow && localPoint.y <= r.height + grow;
        }

        public const float MinTarget = 48f;
    }
}
