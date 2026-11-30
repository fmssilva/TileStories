using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The view of every COMPOSED kind (_3.3 R14.3, R17.1; the story first): one view, two surfaces, chosen by where it is bound.
    //   - on the card: the PREVIEW -- ElementPreviewRule's rows (Automatic: the Page's picture, eyebrow + title, first text, every text at its
    //     smallest size; Custom: the listed rows, a linked row in its own style), capped at --ts-preview-max of the card's full height
    //     (IBlockHost.FullHeight, the measured full stop: a USS percentage does not resolve inside the ScrollView, R10.2) and cut with a
    //     fade into the surface when it is taller, then the Open Row -- never through its title: the opening picture gives way first
    //     (PreviewFitRule, _3.3 S4a). A full-bleed picture that opens it sits flush with the frame's top and sides (PictureFirstClass).
    //     A tap anywhere on it opens the page, or only on the Open Row when the block's Tap is Nothing (R17.4); it rises onto the card
    //     unless its Block Entry is None (R17.3)
    //   - in the full view (BlockBindContext.FullView): the PAGE -- every row in order
    // Each row is drawn by its element's component (ElementRegistry, pooled per kind); a row of an element with no component, or a broken
    // reference, draws nothing. The rhythm between rows is the stylesheet's, by pair: each row wears the class of the kind before it
    // (ts-el--after-heading), USS having no sibling selector. Every row moves as its motion value says (ElementMotion, R17.3): on the page
    // each row's own effect; on the card the preview rises onto the card as ONE (the block's entry carries its rows' reveals) while its
    // pictures keep their parallax / zoom / pan. Host-agnostic (R15.2): it asks the host for the full height and the full view.
    public sealed class ComposedBlockView : IBlockView
    {
        public const string RootClass = "ts-composed";
        public const string AfterClassPrefix = "ts-el--after-";
        public const string FirstClass = "ts-el--first";
        // A preview that opens with a full-bleed picture: the picture flush with the block frame's top and sides (Components.uss)
        public const string PictureFirstClass = "ts-composed--picture-first";
        private const string FullBleedRowClass = "ts-el--width-full-bleed";
        // The preview's cap: a share of the card's full height (the view's own token, Components.uss)
        private static readonly CustomStyleProperty<float> PreviewMaxProperty = new("--ts-preview-max");
        // The shortest the preview's opening picture gets when it gives way to the title (Components.uss)
        private static readonly CustomStyleProperty<float> PictureMinProperty = new("--ts-preview-picture-min");

        public VisualElement Root { get; }
        // The preview's parts: the tappable whole, the clip that caps the rows, the rows, the fade over the cut, the Open Row
        public VisualElement Preview { get; }
        public VisualElement Clip { get; }
        public VisualElement Rows { get; }
        public VisualElement Fade { get; }
        public OpenRowView OpenRow { get; }
        // The page's rows (shown only in the full view)
        public VisualElement Page { get; }

        // Whether this binding draws the page (the full view) or the preview (the card)
        public bool IsPage { get; private set; }
        // The bound rows in order: the row on its surface, the content it shows, its component
        public IReadOnlyList<(ElementRow Row, ElementRow Content, IElementComponent Component)> Shown => _shown;
        // The preview's cap in panel units (NaN while there is none: no host height yet, or the page) and whether the rows were cut at it
        public float Cap { get; private set; } = float.NaN;
        public bool IsCut { get; private set; }
        // The height the opening picture gave way to (NaN: its own proportion)
        public float PictureHeight { get; private set; } = float.NaN;
        // The pool of this view's components (what a test reads to see reuse)
        public ElementComponentPool Components { get; }
        // The rows' motion (and, on the card, the block's entry): what a test drives through its Clock / Tick / Finish
        public ElementMotion Motion { get; }

        private readonly BlockRegistry _blocks;
        private readonly ElementRegistry _elements;
        private readonly List<(ElementRow Row, ElementRow Content, IElementComponent Component)> _shown = new();
        private readonly List<(string Kind, IElementComponent Component)> _bound = new();
        private BlockInstanceData _instance;
        private BlockBindContext _context;
        private float _previewMax;
        private float _pictureMin;
        // The picture frame whose height this view set (given back on unbind: the component is pooled)
        private VisualElement _shortened;

        public ComposedBlockView(BlockRegistry blocks, ElementRegistry elements)
        {
            _blocks = blocks;
            _elements = elements;
            Components = new ElementComponentPool(elements);
            Root = new VisualElement { name = "ts-composed" };
            Root.AddToClassList("card-block");
            Root.AddToClassList(RootClass);

            Preview = new VisualElement { name = "ts-composed-preview" };
            Preview.AddToClassList(RootClass + "__preview");
            Clip = new VisualElement { name = "ts-composed-clip", pickingMode = PickingMode.Ignore };
            Clip.AddToClassList(RootClass + "__clip");
            // - the clip runs to the card frame's inner edge (its rows take the text's margin back), so a full-bleed row is not cut at the
            //   margin by the clip that caps the preview
            BlockFrame.Bleed(Clip);
            Rows = new VisualElement { name = "ts-composed-rows", pickingMode = PickingMode.Ignore };
            Rows.AddToClassList(RootClass + "__rows");
            Fade = new VisualElement { name = "ts-composed-fade", pickingMode = PickingMode.Ignore };
            Fade.AddToClassList(RootClass + "__fade");
            Clip.Add(Rows);
            Clip.Add(Fade);
            OpenRow = new OpenRowView();
            Preview.Add(Clip);
            Preview.Add(OpenRow);
            // - the whole preview is the target: the picture, the words, the Open Row (R13.1's cover button, R17.4) -- unless the block's Tap
            //   is Nothing, where only a tap on the Open Row opens the page (OpensFrom)
            Preview.AddManipulator(new Clickable(evt => { if (OpensFrom(evt)) OpenPage(); }));

            Page = new VisualElement { name = "ts-composed-page", pickingMode = PickingMode.Ignore };
            Page.AddToClassList(RootClass + "__page");
            Root.Add(Preview);
            Root.Add(Page);
            Motion = new ElementMotion(Root);

            Root.RegisterCallback<CustomStyleResolvedEvent>(_ =>
            {
                _previewMax = Root.customStyle.TryGetValue(PreviewMaxProperty, out float share) ? share : 0f;
                _pictureMin = Root.customStyle.TryGetValue(PictureMinProperty, out float floor) ? floor : 0f;
                Fit();
            });
            // - the cap follows the rows' own height and the card's measured height: never the clip's (it is what the cap sets)
            Rows.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            OpenRow.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            Root.RegisterCallback<GeometryChangedEvent>(_ => Fit());
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _instance = instance;
            _context = context;
            IsPage = context.FullView;
            Preview.style.display = IsPage ? DisplayStyle.None : DisplayStyle.Flex;
            Page.style.display = IsPage ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList(RootClass + "--page", IsPage);

            var scope = ElementScope.Of(context.Poi, instance, _blocks);
            string familyToken = FamilyTokenOf(scope.HolderKind);
            Motion.Bind(context.ReduceMotion);
            // - the block's entry: the preview rises onto the card as one (R17.1 "Block entry: Rises In"), or is simply there (None); its rows'
            //   own entering effects are the entry's either way (AddRow)
            if (!IsPage && BlockSurfaces.PreviewEntry(instance) == ElementOptions.PreviewEntryRise)
                Motion.Add(Root, null, ElementOptions.MotionReveal, ElementOptions.StrengthSubtle);
            if (IsPage) DrawPage(scope, familyToken);
            else DrawPreview(scope, familyToken);
            Fit();
            Motion.Start();
        }

        public void Unbind()
        {
            Motion.Unbind();
            SetPictureHeight(null, float.NaN, 0f);
            Root.RemoveFromClassList(PictureFirstClass);
            foreach (var (kind, component) in _bound)
            {
                component.Unbind();
                foreach (string c in new List<string>(component.Root.GetClasses()))
                    if (c.StartsWith(AfterClassPrefix) || c == FirstClass) component.Root.RemoveFromClassList(c);
                component.Root.RemoveFromHierarchy();
                Components.Return(kind, component);
            }
            _bound.Clear();
            _shown.Clear();
            _instance = null;
            _context = null;
            IsCut = false;
            Cap = float.NaN;
            Clip.style.maxHeight = StyleKeyword.Null;
        }

        // Every Page row, in order, each in its own style
        private void DrawPage(ElementScope scope, string familyToken)
        {
            foreach (var row in BlockSurfaces.PageRows(scope.Holder, scope.HolderKind))
            {
                var content = ElementRefRule.ContentOf(row, scope);
                if (content.IsBroken) continue;
                var styleRow = ReferenceEquals(content.Target, row) ? null : row;
                AddRow(Page, new ElementRow(row), new ElementRow(content.Target), styleRow, ElementSurface.Page, compact: false, familyToken);
            }
        }

        // The preview's rows, then the Open Row
        private void DrawPreview(ElementScope scope, string familyToken)
        {
            var preview = ElementPreviewRule.Of(scope, _elements);
            bool compact = preview.Mode == ElementOptions.PreviewAutomatic;
            foreach (var entry in preview.Entries)
            {
                if (entry.Source == ElementPreviewRule.Source.Broken || entry.Content == null) continue;
                var styleRow = entry.Source == ElementPreviewRule.Source.Linked ? entry.Row : null;
                AddRow(Rows, new ElementRow(entry.Row), new ElementRow(entry.Content), styleRow, ElementSurface.Preview, compact, familyToken);
            }
            // - a full-bleed picture first: flush with the frame's top and sides, rounded with it (an inset one keeps the frame's padding)
            Root.EnableInClassList(PictureFirstClass, _shown.Count > 0 && _shown[0].Component is PictureElement
                                                      && _shown[0].Component.Root.ClassListContains(FullBleedRowClass));
            ShowOpenRow(scope);
        }

        private void AddRow(VisualElement into, ElementRow row, ElementRow content, BlockItemData styleRow, ElementSurface surface, bool compact,
            string familyToken)
        {
            string kind = content.Kind;
            if (!_elements.TryGet(kind, out var element)) return;
            var component = Components.Take(kind);
            // - a visitor never sees a hole in the story: a row with nothing to draw it leaves no gap
            if (component == null) return;
            string before = _shown.Count == 0 ? null : _shown[_shown.Count - 1].Content.Kind;
            component.Bind(content, new ElementBindContext
            {
                Block = _context, Element = element, StyleRow = styleRow, Surface = surface, Compact = compact, FamilyToken = familyToken,
            });
            if (before == null) component.Root.AddToClassList(FirstClass);
            else component.Root.AddToClassList(AfterClassPrefix + before.Replace('_', '-'));
            into.Add(component.Root);
            _bound.Add((kind, component));
            _shown.Add((row, content, component));
            // - the row's ONE motion value (R17.3); on the preview an entering effect is the block's entry's, its pictures still move
            string effect = ElementMotionRule.EffectOf(row, element);
            if (surface == ElementSurface.Preview && ElementMotionRule.Enters(effect)) return;
            Motion.Add(component.Root, (component as IFramedPictures)?.Pictures, effect, row.Strength);
        }

        // The Open Row: the block's own words (its Component Overrides row) else its kind's, joined to the reading time; its emphasis the
        // block's override else the wall's; still under Reduce Motion
        private void ShowOpenRow(ElementScope scope)
        {
            var overriding = BlockSurfaces.OverrideOf(_instance, ElementOptions.ComponentOpenRow);
            var strings = _context.Strings;
            string words = overriding.IsOn ? overriding.Words(_context.Language, _context.FallbackLanguage) : "";
            if (words.Length == 0 && scope.HolderKind?.OpenWordsKey != null && strings != null) words = strings.Get(scope.HolderKind.OpenWordsKey);
            int minutes = ElementRules.Minutes(scope, _elements, _context.Language, _context.FallbackLanguage);
            string line = words;
            if (minutes > 0 && strings != null)
            {
                string time = string.Format(strings.Get(CardStrings.Keys.NavContentsMinutes), minutes);
                line = words.Length > 0 ? string.Format(strings.Get(CardStrings.Keys.OpenRowMeta), words, time) : time;
            }
            string emphasis = overriding.IsOn ? overriding.Emphasis : _context.Settings?.components?.open_row_emphasis;
            OpenRow.Show(line, emphasis, _context.ReduceMotion);
            OpenRow.style.display = line.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // Cap the preview's rows at --ts-preview-max of the card's full height, less the Open Row: cut with the fade when they are taller,
        // whole and with no fade when they fit
        private void Fit()
        {
            if (_context == null || IsPage) return;
            float full = _context.Host?.FullHeight ?? 0f;
            float rows = Rows.layout.height;
            if (!(full > 0f) || !(_previewMax > 0f) || float.IsNaN(rows))
            {
                Cap = float.NaN;
                SetCut(false, 0f);
                return;
            }
            Cap = full * _previewMax;
            float openRow = OpenRow.resolvedStyle.display == DisplayStyle.None ? 0f
                : OpenRow.layout.height + OpenRow.resolvedStyle.marginTop + OpenRow.resolvedStyle.marginBottom;
            if (float.IsNaN(openRow)) return;
            float room = Mathf.Max(0f, Cap - openRow);
            FitPicture(rows, room);
            // - half a pixel: a layout that lands exactly on the cap is not cut
            SetCut(rows > room + PreviewFitRule.Tolerance, room);
        }

        // The title is never cut or faded by the cap: the opening picture gives way first (PreviewFitRule), measured as if the picture had
        // its own proportion -- what an earlier shortening took is added back, so the answer never feeds back on itself
        private void FitPicture(float rows, float room)
        {
            var picture = _shown.Count > 0 ? _shown[0].Component as PictureElement : null;
            var title = RowOf(BuiltInElements.Title);
            if (picture == null || title == null)
            {
                SetPictureHeight(null, float.NaN, 0f);
                return;
            }
            var frame = picture.Frame.Root;
            float width = frame.layout.width, aspect = picture.Frame.Aspect;
            if (float.IsNaN(width) || width <= 0f || !(aspect > 0f)) return;
            // - text is measured only on a panel (off one it has no DPI to measure with)
            if (Root.panel == null) return;
            float natural = width / aspect;
            float taken = float.IsNaN(PictureHeight) ? 0f : natural - frame.layout.height;
            var lede = RowOf(BuiltInElements.Lede) as ProseElement;
            float ledeLine = lede != null && lede.Text.Paragraphs.Count > 0
                ? lede.Text.Paragraphs[0].MeasureTextSize("A", 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).y
                : float.NaN;
            float keep = PreviewFitRule.KeepBottom(title.Root.layout.yMax + taken, Fade.resolvedStyle.height,
                lede != null ? lede.Root.layout.y + taken : float.NaN, ledeLine);
            SetPictureHeight(frame, PreviewFitRule.PictureHeight(rows + taken, room, keep, natural, _pictureMin, !float.IsNaN(PictureHeight)), aspect);
        }

        // The component of the first shown row of `element` (null: none)
        private IElementComponent RowOf(string element)
        {
            foreach (var shown in _shown)
                if (shown.Content.Kind == element) return shown.Component;
            return null;
        }

        // Give the opening picture `height` (NaN: its own proportion back); the frame keeps its proportion only while no height is set
        private void SetPictureHeight(VisualElement frame, float height, float aspect)
        {
            if (float.IsNaN(height))
            {
                if (_shortened != null)
                {
                    _shortened.style.height = StyleKeyword.Null;
                    if (aspect > 0f) _shortened.style.aspectRatio = new StyleRatio(aspect);
                }
                _shortened = null;
                PictureHeight = float.NaN;
                return;
            }
            // - a new height within the snap of the one set is the same picture laid out (rewriting it would only chase the rounding)
            if (!float.IsNaN(PictureHeight) && Mathf.Abs(height - PictureHeight) <= PreviewFitRule.SnapBand) return;
            _shortened = frame;
            frame.style.aspectRatio = StyleKeyword.Null;
            frame.style.height = height;
            PictureHeight = height;
        }

        private void SetCut(bool cut, float room)
        {
            IsCut = cut;
            Clip.style.maxHeight = cut ? room : new StyleLength(StyleKeyword.Null);
            Fade.style.display = cut ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // Whether a tap opens the page: anywhere on the preview (Tap: Open The Page), or only where the Open Row is (Tap: Nothing -- the page is
        // never out of reach). By the tap's POSITION: the Open Row picks nothing itself (the whole preview takes the finger), so no event ever
        // targets it
        private bool OpensFrom(EventBase evt)
        {
            if (_instance == null || BlockSurfaces.PreviewTap(_instance) == ElementOptions.PreviewTapOpenPage) return true;
            if (OpenRow.resolvedStyle.display == DisplayStyle.None) return false;
            Vector2? at = evt is IPointerEvent pointer ? (Vector2)pointer.position : evt is IMouseEvent mouse ? mouse.mousePosition : (Vector2?)null;
            return at.HasValue && OpenRow.worldBound.Contains(at.Value);
        }

        // A tap on the preview: the block's page in the card's full view
        private void OpenPage()
        {
            if (_context == null || IsPage || _instance == null) return;
            _context.Host?.OpenFullView(_instance.key);
        }

        // The colour token of the kind's family ("" when the kind or family is unknown: the Family tone then keeps the stylesheet's colour)
        private string FamilyTokenOf(BlockKindDefinition kind) =>
            kind != null && _blocks.TryGetFamily(kind.Family, out var family) ? family.ColorToken : "";

    }
}
