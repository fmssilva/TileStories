using System;
using System.Collections.Generic;
using System.Text;
using TileStories.LookKit;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    // The app's path under a page's title (NB-79..81, MD-539/544): «<base> › <place> › … › <previous>», one line, from the router's Crumb.
    // The base is never cut; the place keeps ≤ 30 % or joins «…» (PathCrumbFitRule); a cut part fades at its end (FadeEdgeRule's Mask,
    // 36 pt, drawn as each glyph's alpha), never an ellipsis; the current page is never in it (the title says it). It shows from the 3rd
    // page on (NB-95: none on the card or its section's page); then the whole line is one target (Tapped: the path's list, NB-70), a
    // finger's height even where it is drawn slimmer. Text `›` steps, «…» a small grey pill (NB-79); plain text under a title, or a glass
    // capsule over a picture (Capsule: the card at Half, NB-97).
    // Every page head hosts one (the card's head, the full view's page bar; Media's item head in U-MD6b). Redrawn when the path changes,
    // the line's width changes or Refresh is asked (the language). Path.uss styles it on the App tab's tokens.
    public sealed class PathLineView : VisualElement
    {
        public const string Block = "ts-path";
        public const string TargetClass = Block + "--target";
        // MD-539: the fade at a cut part's end
        public static float FadeWidth => KitTheme.Number("--ts-path-fade-width");

        private readonly Label _base, _place, _ellipsis, _previous;
        private readonly VisualElement _toPlace, _toEllipsis, _toPrevious;
        private IScreenRouter _router;
        private Func<IScreenRouter> _routerOf = () => ScreenRouter.Current;
        private PathCrumbNames _crumb;

        // The visitor tapped the line (the head opens the list); the line was drawn again (its head may follow: ‹ or ⌄)
        public event Action Tapped;
        public event Action Drawn;

        // What the line reads now, its parts joined by " › " ("" with no path); Parts = the same, one per part
        public string Text => string.Join(" › ", Parts);
        public List<string> Parts { get; private set; } = new List<string>();
        // The line opens the list (≥ 2 pages); the pages in the path (0: none, 1: its root)
        public bool IsTarget => ClassListContains(TargetClass);
        // The line shows (the path reached its 3rd page, NB-95)
        public bool Shown => style.display == DisplayStyle.Flex;
        // The glass capsule over a picture (NB-97) instead of plain text under a title
        public const string CapsuleClass = Block + "--capsule";
        public bool Capsule { get => ClassListContains(CapsuleClass); set => EnableInClassList(CapsuleClass, value); }
        public int Pages => _crumb?.Pages ?? 0;
        // Whether the place / the previous page is cut now (and fades at its end)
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
            // - the pill is no plain part: its padding is the kit pill's (TsBadge.Wear), not the parts' none
            _ellipsis.RemoveFromClassList(Block + "__part");
            _ellipsis.AddToClassList(Block + "__pill");
            TsBadge.Wear(_ellipsis, "round", true);
            _toPrevious = Step();
            _previous = Part("previous");
            foreach (var e in new VisualElement[] { _base, _toPlace, _place, _toEllipsis, _ellipsis, _toPrevious, _previous }) Add(e);
            this.AddManipulator(new Clickable(() => { if (IsTarget) Tapped?.Invoke(); }));
            RegisterCallback<GeometryChangedEvent>(e => { if (Mathf.Abs(e.oldRect.width - e.newRect.width) > 0.5f) Draw(); });
            RegisterCallback<AttachToPanelEvent>(_ => Hook());
            RegisterCallback<DetachFromPanelEvent>(_ => Unhook());
            Draw();
        }

        // The router this line reads (default: the app's, ScreenRouter.Current)
        public void Use(Func<IScreenRouter> router)
        {
            _routerOf = router ?? (() => ScreenRouter.Current);
            if (panel != null) Hook();
            Refresh();
        }

        // Read the router's path again and redraw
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
            // - not shown: the line takes no press (a drag on the card's head under it still moves the card)
            pickingMode = any ? PickingMode.Position : PickingMode.Ignore;
            PlaceCut = PreviousCut = false;
            if (!any)
            {
                Parts = new List<string>();
                return;
            }
            bool root = c.Pages <= 1;
            string place = root ? "" : c.Place ?? "", previous = root ? "" : c.Previous ?? "";
            // - the capsule is as wide as its words: its room is its parent's, less its own padding and rim
            float room = Capsule && parent != null
                ? parent.contentRect.width - resolvedStyle.paddingLeft - resolvedStyle.paddingRight - resolvedStyle.borderLeftWidth - resolvedStyle.borderRightWidth
                : layout.width;
            float baseW = Width(_base, c.Base), placeW = Width(_place, place), previousW = Width(_previous, previous);
            float step = StepWidth(), pill = PillWidth();
            // - not laid out yet: everything whole (the next geometry change fits it)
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

        // A part shown at `width`, its step before it; cut: its glyphs fade over its last FadeWidth points (Mask: no band painted over the
        // picture or the glass behind)
        private void Show(Label part, VisualElement stepBefore, bool shown, string words, float width, bool cut)
        {
            part.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            stepBefore.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            if (!shown || words == null) return;
            StyleLength fitted = cut ? new StyleLength(Mathf.Floor(width)) : new StyleLength(StyleKeyword.Auto);
            part.style.width = fitted;
            part.text = cut ? Faded(part, words, width) : Escape(words);
        }

        // The words up to `width`, each glyph at FadeEdgeRule's alpha for its centre (1 inside, to 0 at the cut end)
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

        // Rich text is on for the fade: a name's own "<" is shown as written
        private static string Escape(string words) => words.Replace("<", "<noparse><</noparse>");

        // A hidden part resolves its margins and padding to 0: they are read from a shown one and kept, else the fit flips each layout
        // (the place's step hidden -> the line seems to fit whole -> shown -> it no longer fits: a layout loop)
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

        // The step between two parts: the string table's sign (path_step: `›`) set close to the words (NB-79, ap1b_head_R_*)
        public static string StepWords => AppWords.Get("path_step");

        private VisualElement Step()
        {
            var step = new TsText(StepWords, "small") { UnityBox = true, pickingMode = PickingMode.Ignore, Weight = "bold" };
            step.AddToClassList(Block + "__step");
            return step;
        }

        // A target is a finger's height (48 pt) even where the line is drawn slimmer (the capsule): the press band grows round its middle
        public override bool ContainsPoint(Vector2 localPoint)
        {
            if (!IsTarget) return base.ContainsPoint(localPoint);
            var r = layout;
            float grow = Mathf.Max(0f, (MinTarget - r.height) * 0.5f);
            return localPoint.x >= 0f && localPoint.x <= r.width && localPoint.y >= -grow && localPoint.y <= r.height + grow;
        }

        // the theme's --ts-touch-target (WCAG 2.5.5)
        public const float MinTarget = 48f;
    }
}
