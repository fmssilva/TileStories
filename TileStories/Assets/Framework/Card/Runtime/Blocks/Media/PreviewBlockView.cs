// What model_3d and panorama_360 share: a stage drawing one preview.
// A RenderTexture stage, the gesture part's pinch-pan (drag, pinch), a timer asked again when motion changes, the Fallback Picture and loading
// note, the Takeover teaser and its full-screen page; a subclass says its field, drag, ticks and words. The full-screen mark is the kit's button.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Media;

namespace TileStories.Card
{
    public abstract class PreviewBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public VisualElement Frame { get; }
        public VisualElement Surface { get; }
        public CardImage Fallback { get; }
        public Label Loading { get; }
        public Label Hint { get; }
        public Label TeaserName { get; }
        public Button TeaserOpenButton { get; }

        public bool ShowsSubject { get; private set; }
        public RenderTexture Texture => _slot?.Texture;
        public string Display { get; private set; } = CardOptions.DisplayInline;
        protected PreviewBlockView FullScreen { get; private set; }

        public const string FullClass = "card-preview--full";
        private const string TakeoverKeySuffix = "::takeover";
        private const long TickMs = 33;

        private BlockBindContext _context;
        private BlockInstanceData _instance;
        private readonly bool _bornFull;
        private ICardPreviewSlot _slot;
        private string _previewKey = "";
        private bool _teaser;
        private bool _fullScreen;
        private string _title = "";
        private readonly PinchPan _gestures;
        private IVisualElementScheduledItem _tick;

        protected PreviewBlockView(string kindClass, string modifierClass)
        {
            Root = new VisualElement { name = "card-preview-block" };
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-preview");
            Root.AddToClassList(kindClass);
            if (modifierClass != null) Root.AddToClassList(modifierClass);
            _bornFull = modifierClass == FullClass;

            Frame = new VisualElement { name = "card-preview-frame" };
            Frame.AddToClassList("card-preview__frame");
            BlockFrame.BleedOnColumn(Frame);
            Surface = new VisualElement { name = "card-preview-surface", pickingMode = PickingMode.Ignore };
            Surface.AddToClassList("card-preview__surface");
            Fallback = new CardImage("card-preview__fallback");
            Fallback.Root.pickingMode = PickingMode.Ignore;
            Loading = new Label { pickingMode = PickingMode.Ignore };
            Loading.AddToClassList("card-preview__loading");
            Frame.Add(Surface);
            Frame.Add(Fallback.Root);
            Frame.Add(Loading);

            TeaserName = new Label { name = "card-preview-teaser-name", pickingMode = PickingMode.Ignore };
            TeaserName.AddToClassList("card-preview__teaser-name");
            TeaserOpenButton = new TsPressable("card-video__overlay", OpenFullScreen) { name = "card-preview-teaser-open" };
            var glyph = CardIconKeys.Glyph(TsIcons.FullScreen);
            glyph.AddToClassList("card-video__overlay-glyph");
            TeaserOpenButton.Add(glyph);
            Frame.Add(TeaserName);
            Frame.Add(TeaserOpenButton);

            Hint = new Label();
            Hint.AddToClassList("card-preview__hint");

            Root.Add(Frame);
            Root.Add(Hint);

            _gestures = Gesture.Pinch(Frame);
            _gestures.Takes = () => !_teaser;
            _gestures.Ready = () => IsReady;
            _gestures.Dragged += Drag;
            _gestures.Pinched += (factor, _) => Pinch(factor);
            _gestures.Resized += OnFrameResized;
            UiMotion.Follow(Root, Retick);
            Root.RegisterCallback<AttachToPanelEvent>(_ => Retick());
        }

        protected abstract BlockKindDefinition Kind { get; }
        protected abstract MediaKind SubjectKind { get; }
        protected abstract string SubjectField { get; }
        protected abstract string FallbackField { get; }
        protected abstract string TitleField { get; }
        protected abstract void ResetState(BlockFieldReader read);
        protected abstract bool WantsTicks { get; }
        protected abstract string HintText(CardStrings strings);
        protected abstract string LoadingText(CardStrings strings);
        protected abstract PreviewBlockView NewFullScreenView();
        protected abstract void RenderSlot(ICardPreviewSlot slot);
        protected abstract void OnDrag(Vector2 delta);
        protected abstract void OnPinch(float factor);
        protected virtual bool OnTick(float deltaSeconds) => false;
        protected virtual void OnBound() { }
        protected virtual void OnSlotRequested(ICardPreviewSlot slot) { }
        protected virtual void OnUnbinding() { }

        protected BlockBindContext Context => _context;
        protected BlockInstanceData Instance => _instance;
        protected bool IsTeaser => _teaser;
        protected bool IsTouched => _gestures.IsTouched;
        protected float StageShorterSide => Mathf.Min(Frame.resolvedStyle.width, Frame.resolvedStyle.height);
        protected bool IsReady => _slot != null && !_slot.IsLoading && !_slot.Failed;
        protected void RefreshHint() => Hint.text = _teaser ? "" : HintText(_context?.Strings) ?? "";

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Root.EnableInClassList(FullClass, _bornFull || context.FullView);
            if (context.FullView)
            {
                BindFullScreen(instance, context);
                return;
            }
            Display = BlockDisplayRule.Resolve(Kind, instance?.display);
            _fullScreen = false;
            BindCore(instance, context, instance?.key ?? "", showTeaser: Display == CardOptions.DisplayTakeover);
        }

        public void BindFullScreen(BlockInstanceData instance, BlockBindContext context)
        {
            Display = CardOptions.DisplayInline;
            _fullScreen = true;
            BindCore(instance, context, (instance?.key ?? "") + TakeoverKeySuffix, showTeaser: false);
        }

        private void BindCore(BlockInstanceData instance, BlockBindContext context, string previewKey, bool showTeaser)
        {
            Unbind();
            _context = context;
            _instance = instance;
            _previewKey = previewKey;
            _teaser = showTeaser;
            var read = new BlockFieldReader(instance, context.At);
            string subjectPath = read.ValidAsset(SubjectField, SubjectKind);
            string fallbackPath = read.ValidAsset(FallbackField, MediaKind.Image);
            _title = read.Text(TitleField);
            if (_title.Length == 0) _title = BlockStackBuilder.CardTitleOf(context.Poi, context.At);
            ResetState(read);

            if (fallbackPath.Length > 0) Fallback.Show(context.Media, fallbackPath, context.Strings);
            else Fallback.Clear(context.Strings);

            Root.EnableInClassList("card-preview--teaser", _teaser);
            Hint.style.display = _teaser ? DisplayStyle.None : DisplayStyle.Flex;
            TeaserName.style.display = _teaser ? DisplayStyle.Flex : DisplayStyle.None;
            TeaserName.text = _teaser ? _title : "";
            TeaserOpenButton.style.display = _teaser ? DisplayStyle.Flex : DisplayStyle.None;
            TeaserOpenButton.tooltip = _teaser ? context.Strings?.Get(CardStrings.Keys.VideoFullScreen) ?? "" : "";

            if (!_teaser) OnBound();
            RefreshHint();
            _slot = context.Preview?.Request(_previewKey, SubjectKind, subjectPath);
            OnSlotRequested(_slot);
            ApplySize(Frame.resolvedStyle.width, Frame.resolvedStyle.height);
            if (context.Preview != null) context.Preview.Changed += Refresh;
            SetTicking(!_teaser && WantsTicks);
            Refresh();
        }

        public void Unbind()
        {
            SetTicking(false);
            if (_context != null && !_teaser) OnUnbinding();
            var preview = _context?.Preview;
            if (preview != null)
            {
                preview.Changed -= Refresh;
                preview.Release(_previewKey);
            }
            _slot = null;
            _context = null;
            _instance = null;
            FullScreen = null;
            _gestures.Clear();
            Surface.style.backgroundImage = StyleKeyword.Null;
            Fallback.Clear(null);
        }

        private void OpenFullScreen()
        {
            if (_context?.Host == null || _instance == null) return;
            var context = _context;
            var instance = _instance;
            string title = _title;
            context.Host.OpenTakeover(title, 1, 0, (view, container, media, page) =>
            {
                var full = NewFullScreenView();
                container.Add(full.Root);
                full.BindFullScreen(instance, context.ForBlock(media, context.Variant));
                FullScreen = full;
                full.Root.RegisterCallback<DetachFromPanelEvent>(_ =>
                {
                    full.Unbind();
                    if (FullScreen == full) FullScreen = null;
                });
            });
        }

        private void Refresh()
        {
            bool ready = _slot != null && !_slot.IsLoading && !_slot.Failed && _slot.Texture != null;
            ShowsSubject = ready;
            Surface.style.backgroundImage = ready ? new StyleBackground(Background.FromRenderTexture(_slot.Texture)) : StyleKeyword.Null;
            Surface.style.display = ready ? DisplayStyle.Flex : DisplayStyle.None;
            Fallback.Root.style.display = ready ? DisplayStyle.None : DisplayStyle.Flex;
            bool loading = _slot != null && _slot.IsLoading;
            Loading.style.display = loading ? DisplayStyle.Flex : DisplayStyle.None;
            Loading.text = loading ? LoadingText(_context?.Strings) ?? "" : "";
            if (ready) RenderNow();
        }

        protected void RenderNow()
        {
            if (_slot == null) return;
            RenderSlot(_slot);
            Surface.MarkDirtyRepaint();
        }

        private void ApplySize(float width, float height)
        {
            if (_slot == null) return;
            int w = Mathf.RoundToInt(width);
            int h = Mathf.RoundToInt(height);
            if (w <= 0 || h <= 0) return;
            _slot.Resize(w, h);
        }

        private void OnFrameResized(float width, float height)
        {
            ApplySize(width, height);
            Refresh();
        }

        private void Retick()
        {
            if (_context != null) SetTicking(!_teaser && WantsTicks);
        }

        private void SetTicking(bool on)
        {
            _tick?.Pause();
            _tick = on ? Root.schedule.Execute(Tick).Every(TickMs) : null;
        }

        private void Tick(TimerState ts)
        {
            if (_slot == null || _slot.IsLoading || _slot.Failed) return;
            if (!IsStageVisible()) return;
            if (OnTick(ts.deltaTime / 1000f)) RenderNow();
        }

        private bool IsStageVisible()
        {
            if (!_fullScreen && _context?.Host != null && !SheetStopRule.RevealsBlocks(_context.Host.Stop)) return false;
            var scroll = Frame.GetFirstAncestorOfType<ScrollView>();
            if (scroll == null) return true;
            var viewport = scroll.contentViewport.worldBound;
            if (viewport.width <= 0f || viewport.height <= 0f) return false;
            return Frame.worldBound.Overlaps(viewport);
        }

        public void Drag(Vector2 delta)
        {
            if (!IsReady) return;
            OnDrag(delta);
            RenderNow();
        }

        public void Pinch(float factor)
        {
            if (!IsReady) return;
            OnPinch(factor);
            RenderNow();
        }
    }
}
