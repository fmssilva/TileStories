using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The view of every composed block kind: one view, two surfaces.
    public sealed class ComposedBlockView : IBlockView
    {
        public const string RootClass = "ts-composed";
        public const string AfterClassPrefix = "ts-el--after-";
        public const string FirstClass = "ts-el--first";
        public const string PictureFirstClass = "ts-composed--picture-first";
        private const string FullBleedRowClass = "ts-el--width-full-bleed";
        private static readonly CustomStyleProperty<float> PreviewMaxProperty = new("--ts-preview-max");
        private static readonly CustomStyleProperty<float> PictureMinProperty = new("--ts-preview-picture-min");

        public VisualElement Root { get; }
        public VisualElement Preview { get; }
        public VisualElement Clip { get; }
        public VisualElement Rows { get; }
        public VisualElement Fade { get; }
        public TsOpenRow OpenRow { get; }
        public VisualElement Page { get; }

        public bool IsPage { get; private set; }
        public IReadOnlyList<(ElementRow Row, ElementRow Content, IElementComponent Component)> Shown => _shown;
        public float Cap { get; private set; } = float.NaN;
        public bool IsCut { get; private set; }
        public float PictureHeight { get; private set; } = float.NaN;
        public ElementComponentPool Components { get; }
        public ElementMotion Motion { get; }

        private readonly BlockRegistry _blocks;
        private readonly ElementRegistry _elements;
        private readonly List<(ElementRow Row, ElementRow Content, IElementComponent Component)> _shown = new();
        private readonly List<(string Kind, IElementComponent Component)> _bound = new();
        private BlockInstanceData _instance;
        private BlockBindContext _context;
        private float _previewMax;
        private float _pictureMin;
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
            BlockFrame.Bleed(Clip);
            Rows = new VisualElement { name = "ts-composed-rows", pickingMode = PickingMode.Ignore };
            Rows.AddToClassList(RootClass + "__rows");
            Fade = new VisualElement { name = "ts-composed-fade", pickingMode = PickingMode.Ignore };
            Fade.AddToClassList(RootClass + "__fade");
            Clip.Add(Rows);
            Clip.Add(Fade);
            OpenRow = new TsOpenRow();
            OpenRow.AddToClassList("card-tap");
            Preview.Add(Clip);
            Preview.Add(OpenRow);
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
            string effect = ElementMotionRule.EffectOf(row, element);
            if (surface == ElementSurface.Preview && ElementMotionRule.Enters(effect)) return;
            Motion.Add(component.Root, (component as IFramedPictures)?.Pictures, effect, row.Strength);
        }

        private void ShowOpenRow(ElementScope scope)
        {
            var overriding = BlockSurfaces.OverrideOf(_instance, ElementOptions.ComponentOpenRow);
            var strings = _context.Strings;
            string words = overriding.IsOn ? overriding.Words(_context.At) : "";
            if (words.Length == 0 && scope.HolderKind?.OpenWordsKey != null && strings != null) words = strings.Get(scope.HolderKind.OpenWordsKey);
            int minutes = ElementRules.Minutes(scope, _elements, _context.At);
            string line = words;
            if (minutes > 0 && strings != null)
            {
                string time = string.Format(strings.Get(CardStrings.Keys.NavContentsMinutes), minutes);
                line = words.Length > 0 ? string.Format(strings.Get(CardStrings.Keys.OpenRowMeta), words, time) : time;
            }
            string emphasis = overriding.IsOn ? overriding.Emphasis : _context.Settings?.components?.open_row_emphasis;
            OpenRow.Show(line, emphasis);
            OpenRow.style.display = line.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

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
            SetCut(rows > room + PreviewFitRule.Tolerance, room);
        }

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

        private IElementComponent RowOf(string element)
        {
            foreach (var shown in _shown)
                if (shown.Content.Kind == element) return shown.Component;
            return null;
        }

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

        private bool OpensFrom(EventBase evt)
        {
            if (_instance == null || BlockSurfaces.PreviewTap(_instance) == ElementOptions.PreviewTapOpenPage) return true;
            if (OpenRow.resolvedStyle.display == DisplayStyle.None) return false;
            Vector2? at = evt is IPointerEvent pointer ? (Vector2)pointer.position : evt is IMouseEvent mouse ? mouse.mousePosition : (Vector2?)null;
            return at.HasValue && OpenRow.worldBound.Contains(at.Value);
        }

        private void OpenPage()
        {
            if (_context == null || IsPage || _instance == null) return;
            _context.Host?.OpenFullView(_instance.key);
        }

        private string FamilyTokenOf(BlockKindDefinition kind) =>
            kind != null && _blocks.TryGetFamily(kind.Family, out var family) ? family.ColorToken : "";

    }
}
