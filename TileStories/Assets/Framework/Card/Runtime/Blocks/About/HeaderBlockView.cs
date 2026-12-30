// The header block: the pinned bar part and the hero.
// The bar (Root) holds no title of its own: the kit head carries the name while the hero's is gone (BarTitleShown);
// the hero (HeroPart) draws eyebrow, title, subtitle and actions over its picture look (HeroRule); Media.uss holds the hero's look.
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class HeaderBlockView : IBlockView
    {
        public VisualElement Root { get; }
        public VisualElement PeekPart => Root;
        public VisualElement HeroPart { get; }
        public VisualElement Frame { get; }
        public VisualElement Media { get; }
        public VisualElement Foot { get; }
        public VisualElement ToneLayer { get; }
        public HeroWordsOnPicture Words { get; }
        public VisualElement Text { get; }
        public VisualElement Actions { get; }
        public TsText Eyebrow { get; }
        public VisualElement Line { get; }
        public TsIcon LineSymbol { get; }
        public Label HeroTitle { get; }
        public bool HasHero { get; private set; }
        public bool HasPicture { get; private set; }
        public CardImage Picture { get; }
        public CardImage SecondPicture { get; }
        public TsBadge ThenBadge { get; }
        public TsBadge NowBadge { get; }
        public Label ThenLabel => ThenBadge.Text;
        public Label NowLabel => NowBadge.Text;
        public VisualElement Ring { get; }
        public VisualElement LoopFrames { get; }
        public VideoTrack LoopTrack { get; private set; }
        public bool LoopShowsFrames { get; private set; }
        public MediaTileView ModelTile { get; }
        public MediaTileMotion ModelMotion { get; private set; }

        public const string BarTitleShownClass = "card-header--title-shown";
        public const string PlateClass = "card-hero--plate";
        public const string CompactClass = "card-hero--compact";
        public const string NarrowClass = "card-hero--narrow";
        public const string EaseClass = "card-hero--ease";

        public System.Func<float> Clock { get; set; } = () => Time.unscaledTime;

        public string Motion { get; private set; } = HeroMotionRule.None;
        public bool Moving { get; private set; }
        public float PanOffset { get; private set; }
        public float ZoomScale { get; private set; } = 1f;
        public float ParallaxOffset { get; private set; }
        public float TextRise { get; private set; }
        public float TextOpacity { get; private set; } = 1f;
        public float Overflow { get; private set; }
        public bool BarTitleShown => Root.ClassListContains(BarTitleShownClass);

        private string _title = "";
        private readonly Label _subtitle;
        private string _variant;
        private bool _loopStill, _scrollStill;
        private float _scrollY;
        private Vector2 _focus;
        private float _zoom = 1f;
        private Vector2 _placedFor;
        private IMediaVideo _video;
        private IVisualElementScheduledItem _tick;
        private float _heroHeight;
        private float _wordsBottom;
        private float _underBars;

        public HeaderBlockView()
        {
            Root = new VisualElement { name = "card-header" };
            Root.AddToClassList("card-header");

            HeroPart = new VisualElement { name = "card-header-hero" };
            HeroPart.AddToClassList("card-hero");
            Frame = new VisualElement { name = "card-hero-frame", pickingMode = PickingMode.Ignore };
            Frame.AddToClassList("card-hero__frame");
            Media = new VisualElement { name = "card-hero-media", pickingMode = PickingMode.Ignore };
            Media.AddToClassList("card-hero__media");
            Frame.Add(Media);
            Foot = new VisualElement { name = "card-hero-foot", pickingMode = PickingMode.Ignore };
            Foot.AddToClassList("card-hero__foot");

            Text = new VisualElement { name = "card-hero-text", pickingMode = PickingMode.Ignore };
            Text.AddToClassList("card-hero__text");
            Eyebrow = new TsText("", "eyebrow") { name = "card-hero-eyebrow", pickingMode = PickingMode.Ignore };
            Eyebrow.AddToClassList("card-hero__eyebrow");
            HeroTitle = new TsText { name = "card-hero-title", pickingMode = PickingMode.Ignore };
            HeroTitle.AddToClassList("card-hero__title");
            _subtitle = new TsText { name = "card-header-subtitle", pickingMode = PickingMode.Ignore };
            _subtitle.AddToClassList("card-header__subtitle");
            _subtitle.AddToClassList("card-hero__subtitle");
            Line = new VisualElement { name = "card-hero-line", pickingMode = PickingMode.Ignore };
            Line.AddToClassList("card-hero__line");
            LineSymbol = new TsIcon("") { name = "card-hero-line-symbol", pickingMode = PickingMode.Ignore };
            LineSymbol.AddToClassList("card-hero__line-symbol");
            Line.Add(LineSymbol);
            Line.Add(_subtitle);
            Text.Add(Eyebrow);
            Text.Add(HeroTitle);
            Text.Add(Line);
            Actions = new VisualElement { name = "card-hero-actions" };
            Actions.AddToClassList("card-hero__actions");
            Foot.Add(Text);
            Foot.Add(Actions);
            ToneLayer = new VisualElement { name = "card-hero-tone", pickingMode = PickingMode.Ignore };
            ToneLayer.AddToClassList("card-hero__tone");
            Words = new HeroWordsOnPicture(ToneLayer);
            HeroPart.Add(ToneLayer);
            HeroPart.Add(Foot);

            Picture = new CardImage("card-hero__picture", flush: true);
            SecondPicture = new CardImage("card-hero__picture", flush: true);
            SecondPicture.Root.AddToClassList("card-hero__picture--now");
            ThenBadge = new TsBadge { pickingMode = PickingMode.Ignore };
            ThenBadge.AddToClassList("card-hero__label");
            NowBadge = new TsBadge { pickingMode = PickingMode.Ignore };
            NowBadge.AddToClassList("card-hero__label");
            Ring = new VisualElement { pickingMode = PickingMode.Ignore };
            Ring.AddToClassList("card-hero__ring");
            LoopFrames = new VisualElement { name = "card-hero-loop", pickingMode = PickingMode.Ignore };
            LoopFrames.AddToClassList("card-hero__loop");
            ModelTile = new MediaTileView();
            ModelTile.Root.Flush = true;
            ModelTile.Root.pickingMode = PickingMode.Ignore;
            Foot.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                OnStackScrolled(_scrollY);
                FitWords();
            });
            Text.RegisterCallback<GeometryChangedEvent>(_ => FitWords());
            Actions.RegisterCallback<GeometryChangedEvent>(_ => FitWords());
            ToneLayer.RegisterCallback<GeometryChangedEvent>(_ => FitWords());
            HeroPart.RegisterCallback<AttachToPanelEvent>(_ => FitWords());
            Frame.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                if (evt.newRect.size != evt.oldRect.size) PlacePicture();
            });
            HeroPart.RegisterCallback<GeometryChangedEvent>(evt => HeroPart.EnableInClassList(NarrowClass, HeroRule.IsNarrow(evt.newRect.width)));
        }

        public float HeroHeight { get; private set; } = float.NaN;
        public bool HeroEases { get; set; }
        public float WordsBottom { get; private set; } = float.NaN;

        public string TitleText => _title;
        public string SubtitleText => _subtitle.text;
        public bool SubtitleShown => _subtitle.resolvedStyle.display != DisplayStyle.None;

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            var read = new BlockFieldReader(instance, context.At);
            string title = read.Text(BlockStackBuilder.HeaderTitleField);
            _title = title.Length > 0 ? title : PlaceText.Name(context.Poi);
            HeroTitle.text = _title;
            _loopStill = !UiMotion.Plays(Root, MotionRule.AmbientLoop);
            _scrollStill = !UiMotion.Plays(Root, MotionRule.ScrollEffect);

            Eyebrow.Words = read.Text(BuiltInBlocks.HeaderEyebrowField);
            Eyebrow.EnableInClassList("card-hero__eyebrow--empty", Eyebrow.Words.Length == 0);
            var line = HeroLineRule.Of(read.Text(BlockStackBuilder.HeaderSubtitleField), context.Poi, context.Taxonomy, context.Language);
            _subtitle.text = line.Words;
            LineSymbol.Key = line.Symbol;
            LineSymbol.EnableInClassList("card-hero__line-symbol--none", line.Symbol.Length == 0);
            _subtitle.EnableInClassList("card-header__subtitle--empty", _subtitle.text.Length == 0);
            Line.EnableInClassList("card-hero__line--empty", _subtitle.text.Length == 0);
            HeroPart.EnableInClassList(CompactClass, context.Variant == BuiltInBlocks.HeaderCompact);

            BindHero(instance, context, read);
            HasHero = true;
            ApplyHeroLayout();
        }

        public void Unbind()
        {
            _title = "";
            HeroTitle.text = "";
            Eyebrow.Words = "";
            _subtitle.text = "";
            LineSymbol.Key = "";
            SetBarTitleShown(false);
            ClearHero();
            HasHero = false;
        }

        public const string TitleHandedClass = "card-hero--title-handed";

        public void SetBarTitleShown(bool shown)
        {
            Root.EnableInClassList(BarTitleShownClass, shown);
            HeroPart.EnableInClassList(TitleHandedClass, shown);
        }

        public void SetHeroLayout(float height, float wordsBottom, float underBars = 0f)
        {
            _heroHeight = height;
            _wordsBottom = wordsBottom;
            _underBars = Mathf.Max(0f, float.IsNaN(underBars) ? 0f : underBars);
            ApplyHeroLayout();
        }

        private void ApplyHeroLayout()
        {
            bool shown = HasPicture && _heroHeight > 0f;
            HeroHeight = shown ? _heroHeight : float.NaN;
            WordsBottom = shown ? Mathf.Clamp(_wordsBottom, 0f, _heroHeight) : float.NaN;
            var minHeight = shown ? _heroHeight : new StyleLength(StyleKeyword.Null);
            if (HeroPart.style.minHeight != minHeight) HeroPart.EnableInClassList(EaseClass, shown && HeroEases);
            HeroPart.style.minHeight = minHeight;
            HeroPart.style.marginTop = shown ? -_underBars : new StyleLength(StyleKeyword.Null);
            Foot.style.marginBottom = shown ? _heroHeight - WordsBottom : new StyleLength(StyleKeyword.Null);
        }

        public float HeroTitleBottom()
        {
            if (HeroPart.panel == null) return float.NaN;
            float bottom = HeroPart.layout.y + Foot.layout.y + Text.layout.y + HeroTitle.layout.yMax + TextRise;
            return bottom;
        }

        public float FadeTop { get; set; }

        private float WordsTopInView(float scrollY)
        {
            if (HeroPart.panel == null) return float.NaN;
            float top = HeroPart.layout.y + Foot.layout.y;
            return float.IsNaN(top) ? float.NaN : top - scrollY + TextRise;
        }

        private float WordsTopAtRest() => HeroPart.panel == null ? float.NaN : HeroPart.layout.y + Foot.layout.y;

        public float HeroBottom() => HeroPart.panel == null ? float.NaN : HeroPart.layout.yMax;

        private void FitWords()
        {
            if (!HasPicture || HeroPart.panel == null) return;
            // a hero not drawn (the card under an open full page, TakeoverView.Cover) reads no words: it keeps its scrim and fits again once shown
            if (NotDrawn(HeroPart))
            {
                _fitWhenShown ??= HeroPart.schedule.Execute(() =>
                {
                    if (HeroPart.panel != null && NotDrawn(HeroPart)) return;
                    _fitWhenShown?.Pause();
                    _fitWhenShown = null;
                    FitWords();
                }).Every(FitWhenShownMs);
                return;
            }
            bool still = _variant != BuiltInBlocks.HeaderModelTurntable && _variant != BuiltInBlocks.HeaderSplitThenNow && !LoopShowsFrames;
            Words.Fit(WordsOnPicture, ToneSpread, HeroPart, new[] { Text, Actions }, still ? Picture : null, Media, Frame, Motion, _loopStill,
                Overflow, TextRise);
        }

        private IVisualElementScheduledItem _fitWhenShown;
        private const long FitWhenShownMs = 100;

        private static bool NotDrawn(VisualElement e)
        {
            for (var x = e; x != null; x = x.parent)
                if (x.resolvedStyle.visibility == Visibility.Hidden) return true; // display none: no layout, its geometry change fits it again
            return false;
        }

        private bool _lifts = true;

        public string WordsOnPicture { get; private set; } = HeroWordsRule.ToneHalo;
        public float ToneSpread { get; private set; } = HeroWordsRule.SpreadDefault;

        public void OnStackScrolled(float scrollY)
        {
            _scrollY = scrollY;
            if (!HasHero) return;
            TextRise = _lifts ? HeroMotionRule.TextRise(scrollY, _scrollStill) : 0f;
            TextOpacity = Mathf.Min(_lifts ? HeroMotionRule.LiftOpacity(scrollY, HeroPart.panel == null ? float.NaN : HeroPart.layout.height, _scrollStill) : 1f,
                HeroMotionRule.TextOpacity(WordsTopAtRest(), WordsTopInView(scrollY), FadeTop, _scrollStill));
            Foot.style.translate = new Translate(0f, TextRise);
            Foot.style.opacity = TextOpacity;
            Words.Rise(TextRise);
            ToneLayer.style.opacity = TextOpacity;
            if (_variant == BuiltInBlocks.HeaderImageParallax) PlaceMedia();
        }

        public void Animate()
        {
            if (HasPicture && _variant == BuiltInBlocks.HeaderImageParallax) PlaceMedia();
        }

        private void BindHero(BlockInstanceData instance, BlockBindContext context, BlockFieldReader read)
        {
            ClearHero();
            HasPicture = BuiltInBlocks.HeaderShowsPicture(context.Variant, instance);
            HeroPart.EnableInClassList(PlateClass, !HasPicture);
            _lifts = BlockLibraryRule.Choice(context.Settings, BuiltInBlocks.Header, BuiltInBlocks.Header.Field(BuiltInBlocks.HeaderScrollDepthField), read)
                != HeroMotionRule.DepthOff;
            HeroPart.Insert(0, Frame);
            Frame.style.display = HasPicture ? DisplayStyle.Flex : DisplayStyle.None;
            ToneLayer.style.display = HasPicture ? DisplayStyle.Flex : DisplayStyle.None;
            if (!HasPicture)
            {
                DressWords(false);
                return;
            }
            WordsOnPicture = HeroWordsRule.Of(BlockLibraryRule.Choice(context.Settings, BuiltInBlocks.Header,
                BuiltInBlocks.Header.Field(BuiltInBlocks.HeaderWordsOnPictureField), read));
            DressWords(HeroWordsRule.HasHalo(WordsOnPicture));
            ToneSpread = HeroWordsRule.Spread(read.Number(BuiltInBlocks.Header.Field(BuiltInBlocks.HeaderToneSpreadField)));
            _variant = context.Variant;
            HeroPart.AddToClassList("card-hero--" + _variant);
            if (_variant == BuiltInBlocks.HeaderModelTurntable)
            {
                string cover = read.ValidAsset(BuiltInBlocks.HeaderImageField, MediaKind.Image);
                var model = new MediaRecord { id = (instance?.key ?? "") + "::hero_model", kind = MediaRecordKinds.Model,
                    file = read.ValidAsset(BuiltInBlocks.HeaderModelField, MediaKind.Model), preview = new MediaPreview { image = cover } };
                Media.Add(ModelTile.Root);
                ModelTile.Bind(model, cover.Length > 0 ? context.Media?.Load<Texture2D>(cover) : null, "");
                ModelMotion = new MediaTileMotion(ModelTile, "hero:" + model.id, context.Poi?.id ?? "", context.Preview, null, context.MediaKit, "",
                    () => true, gallery: true);
                return;
            }
            string picture = read.ValidAsset(BuiltInBlocks.HeaderImageField, MediaKind.Image);
            if (_variant == BuiltInBlocks.HeaderVideoLoop && picture.Length == 0) Picture.Clear(null);
            else Picture.Show(context.Media, picture, context.Strings);
            Media.Add(Picture.Root);
            if (_variant == BuiltInBlocks.HeaderImageParallax)
            {
                Motion = BlockLibraryRule.Choice(context.Settings, BuiltInBlocks.Header, BuiltInBlocks.Header.Field(BuiltInBlocks.HeaderHeroMotionField), read);
                Moving = HeroMotionRule.Moves(Motion, _loopStill);
                if (Moving) _tick = HeroPart.schedule.Execute(Animate).Every(UiMotion.PaintMs);
            }
            else if (_variant == BuiltInBlocks.HeaderVideoLoop)
            {
                Media.Add(LoopFrames);
                LoopTrack = new VideoTrack(context.Poi?.id, read.ValidAsset(BuiltInBlocks.HeaderLoopClipField, MediaKind.Video), "");
                _video = context.Video;
                if (_video != null)
                {
                    _video.Changed += RefreshLoop;
                    if (UiMotion.Plays(Root, MotionRule.Video)) _video.PlayLoop(LoopTrack);
                }
                RefreshLoop();
            }
            else if (_variant == BuiltInBlocks.HeaderSplitThenNow)
            {
                SecondPicture.Show(context.Media, read.ValidAsset(BuiltInBlocks.HeaderSecondImageField, MediaKind.Image), context.Strings);
                Media.Add(SecondPicture.Root);
                ThenBadge.Words = context.Strings?.Get(CardStrings.Keys.HeaderThen) ?? "";
                NowBadge.Words = context.Strings?.Get(CardStrings.Keys.HeaderNow) ?? "";
                Picture.Root.Add(ThenBadge);
                SecondPicture.Root.Add(NowBadge);
            }
            else if (_variant == BuiltInBlocks.HeaderSpotlightCrop)
            {
                var header = BuiltInBlocks.Header;
                _focus = new Vector2(read.Number(header.Field(BuiltInBlocks.HeaderFocusXField)), read.Number(header.Field(BuiltInBlocks.HeaderFocusYField)));
                _zoom = read.Number(header.Field(BuiltInBlocks.HeaderZoomField));
                Media.Add(Ring);
            }
            _placedFor = Vector2.zero;
            PlacePicture();
        }

        private void RefreshLoop()
        {
            bool showedFrames = LoopShowsFrames;
            LoopShowsFrames =_video != null && LoopTrack != null && _video.PlayingLoop && _video.IsCurrent(LoopTrack) && _video.HasFrame
                              && _video.Texture is RenderTexture;
            LoopFrames.style.backgroundImage = LoopShowsFrames ? new StyleBackground(Background.FromRenderTexture((RenderTexture)_video.Texture)) : StyleKeyword.Null;
            if (LoopShowsFrames) LoopFrames.MarkDirtyRepaint();
            if (showedFrames != LoopShowsFrames) FitWords();
        }

        private void ClearHero()
        {
            _tick?.Pause();
            _tick = null;
            ModelMotion?.Stop();
            ModelMotion = null;
            ModelTile.Unbind();
            if (_video != null)
            {
                _video.Changed -= RefreshLoop;
                if (LoopTrack != null) _video.StopLoop(LoopTrack);
            }
            _video = null;
            LoopTrack = null;
            LoopShowsFrames = false;
            LoopFrames.style.backgroundImage = StyleKeyword.Null;
            if (_variant != null) HeroPart.RemoveFromClassList("card-hero--" + _variant);
            _variant = null;
            HasPicture = false;
            Motion = HeroMotionRule.None;
            Moving = false;
            PanOffset = ParallaxOffset = TextRise = Overflow = 0f;
            ZoomScale = TextOpacity = 1f;
            _scrollY = 0f;
            Media.style.translate = StyleKeyword.Null;
            Media.style.scale = StyleKeyword.Null;
            Foot.style.translate = StyleKeyword.Null;
            Foot.style.opacity = StyleKeyword.Null;
            ToneLayer.style.opacity = StyleKeyword.Null;
            Words.Rise(0f);
            Words.Painter.Options = null;
            HeroPart.RemoveFromClassList(HeroWordsOnPicture.NoHaloClass);
            HeroPart.style.minHeight = StyleKeyword.Null;
            HeroPart.style.marginTop = StyleKeyword.Null;
            Foot.style.marginBottom = StyleKeyword.Null;
            HeroHeight = WordsBottom = float.NaN;
            foreach (var e in new[] { Picture.Root.style, SecondPicture.Root.style })
            {
                e.width = StyleKeyword.Null;
                e.height = StyleKeyword.Null;
                e.left = StyleKeyword.Null;
                e.top = StyleKeyword.Null;
            }
            ThenBadge.RemoveFromHierarchy();
            NowBadge.RemoveFromHierarchy();
            Picture.Clear(null);
            SecondPicture.Clear(null);
            Media.Clear();
        }

        // The hero's words in the kit's type roles: on the picture the title is the display face bare on the scrim (LY2-14), the eyebrow
        // and the line on the scrim, the line with the kit's picture halo unless the mode is Edge Scrim; the plate reads in the card's ink.
        private void DressWords(bool halo)
        {
            var title = (TsText)HeroTitle;
            var subtitle = (TsText)_subtitle;
            title.Role = HasPicture ? "hero-label" : "title-label";
            subtitle.Role = "body";
            title.On = HasPicture ? "scrim" : "";
            Eyebrow.On = HasPicture ? "scrim" : "";
            subtitle.On = !HasPicture ? "" : halo ? "picture" : "scrim";
        }

        private void PlacePicture()
        {
            var frame = new Vector2(Frame.layout.width, Frame.layout.height);
            if (float.IsNaN(frame.x) || frame.x <= 0f || frame.y <= 0f || frame == _placedFor) return;
            _placedFor = frame;
            if (_variant == BuiltInBlocks.HeaderSpotlightCrop)
            {
                var place = SpotlightCropRule.Place(frame, Picture.Aspect, _focus, _zoom);
                var style = Picture.Root.style;
                style.width = place.Size.x;
                style.height = place.Size.y;
                style.left = place.Offset.x;
                style.top = place.Offset.y;
                Ring.style.left = place.Focus.x;
                Ring.style.top = place.Focus.y;
            }
            else if (_variant == BuiltInBlocks.HeaderImageParallax)
            {
                float width = Mathf.Max(frame.x, frame.y * Picture.Aspect);
                Overflow = width - frame.x;
                Picture.Root.style.width = width;
                PlaceMedia();
            }
            FitWords();
        }

        private void PlaceMedia()
        {
            float now = Clock?.Invoke() ?? 0f;
            PanOffset = HeroMotionRule.PanOffset(Motion, _loopStill, now, Overflow);
            ZoomScale = HeroMotionRule.Scale(Motion, _loopStill, now, Overflow);
            ParallaxOffset = HeroMotionRule.Parallax(_scrollY, Frame.layout.height, _scrollStill);
            Media.style.translate = new Translate(PanOffset, ParallaxOffset);
            Media.style.scale = new Scale(new Vector2(ZoomScale, ZoomScale));
        }
    }
}
