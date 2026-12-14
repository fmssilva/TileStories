using System.Collections.Generic;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // The gallery block (_3.1 Tier 2): the POI's pictures in one of four looks, and in every look a tap on a picture opens
    // it full screen (the lightbox: the shared PictureViewer, one page per picture, caption + credit under it).
    //   carousel  -- one picture at a time on a horizontal swipe track, dots under it following the scroll
    //   grid      -- small pictures two per row
    //   filmstrip -- one large picture + caption, the others as a strip of small ones; a tap on a small one shows it large
    //   stack     -- up to three pictures fanned like prints, "n pictures" under them
    // Only complete rows are shown (a picture MediaPathRule accepts). Pictures load through the block's own media scope.
    // The media looks the card adds (best_of, wow, strip) draw the place's media set instead, through GalleryMediaLook (MediaLook).
    // Only classes here; Media.uss holds every size and colour.
    public sealed class GalleryBlockView : IBlockView
    {
        // One picture on the card: its tap target, its CardImage, its caption (carousel only), its page in the lightbox
        public sealed class Shot
        {
            public VisualElement Box;
            public CardImage Image;
            public Label Caption;
            public int Page;
        }

        private readonly struct Picture
        {
            public readonly string Path, Caption, Credit;
            public Picture(string path, string caption, string credit) { Path = path; Caption = caption; Credit = credit; }
        }

        public VisualElement Root { get; }
        // carousel / filmstrip: the horizontal track of pictures (the filmstrip's small ones)
        public ScrollView Track { get; }
        // carousel: one dot per picture, the shown one marked
        public VisualElement Dots { get; }
        // filmstrip: the large picture and its caption
        public CardImage Main { get; }
        public Label MainCaption { get; }
        // stack: "n pictures"
        public Label Count { get; }
        // grid / stack: the pictures' own container
        public VisualElement Grid { get; }

        public GalleryMediaLook MediaLook { get; private set; }
        public IReadOnlyList<Shot> Shots => _shown;
        public int PictureCount => _pictures.Count;
        // filmstrip: which picture is large; carousel: which one the dots mark
        public int Current { get; private set; }

        private readonly List<Shot> _pool = new();
        private readonly List<Shot> _shown = new();
        private readonly List<Picture> _pictures = new();
        private readonly List<VisualElement> _dots = new();
        private BlockBindContext _context;
        private string _variantClass;

        public GalleryBlockView()
        {
            Root = new VisualElement();
            Root.AddToClassList("card-block");
            Root.AddToClassList("card-gallery");
            Track = new ScrollView(ScrollViewMode.Horizontal)
            {
                horizontalScrollerVisibility = ScrollerVisibility.Hidden,
                verticalScrollerVisibility = ScrollerVisibility.Hidden,
            };
            Track.AddToClassList("card-gallery__track");
            BlockFrame.Bleed(Track);
            Track.contentContainer.AddToClassList("card-gallery__track-content");
            Track.horizontalScroller.valueChanged += _ => FollowTrack();
            Dots = new VisualElement { pickingMode = PickingMode.Ignore };
            Dots.AddToClassList("card-gallery__dots");
            Main = new CardImage("card-gallery__main");
            Main.Root.AddToClassList("card-tap");
            BlockFrame.BleedOnColumn(Main.Root);
            Main.Root.AddManipulator(new Clickable(() => OpenLightbox(Current)));
            MainCaption = new Label();
            MainCaption.AddToClassList("card-gallery__caption");
            Count = new Label();
            Count.AddToClassList("card-gallery__count");
            Grid = new VisualElement();
            Grid.AddToClassList("card-gallery__grid");
        }

        public void Bind(BlockInstanceData instance, BlockBindContext context)
        {
            Unbind();
            _context = context;
            _variantClass = "card-gallery--" + context.Variant;
            Root.AddToClassList(_variantClass);
            if (IsMediaLook(context.Variant))
            {
                MediaLook ??= new GalleryMediaLook();
                MediaLook.Bind(context, instance);
                Root.Add(MediaLook.Root);
                return;
            }
            var read = new BlockFieldReader(instance, context.At);
            var rowFields = BuiltInBlocks.Gallery.Field(BuiltInBlocks.GalleryItemsField).ItemFields;
            foreach (var item in read.Items(BuiltInBlocks.GalleryItemsField))
            {
                if (!BlockFieldReader.ItemIsComplete(item, rowFields)) continue;
                _pictures.Add(new Picture(read.ItemValidAsset(item, BuiltInBlocks.GalleryImageField, MediaKind.Image),
                    read.ItemText(item, BuiltInBlocks.GalleryCaptionField), read.ItemText(item, BuiltInBlocks.GalleryCreditField)));
            }

            // - the grid runs to the frame's edge like any picture (on the text column in an open section, DC-327); the stack keeps its own
            //   inset (its prints' offset IS the look)
            BlockFrame.SetBleedOnColumn(Grid, context.Variant == BuiltInBlocks.GalleryGrid);
            switch (context.Variant)
            {
                case BuiltInBlocks.GalleryGrid:
                    Root.Add(Grid);
                    for (int i = 0; i < _pictures.Count; i++) Grid.Add(TakeShot(i, withCaption: false).Box);
                    break;
                case BuiltInBlocks.GalleryFilmstrip:
                    Root.Add(Main.Root);
                    Root.Add(MainCaption);
                    Root.Add(Track);
                    for (int i = 0; i < _pictures.Count; i++)
                    {
                        var shot = TakeShot(i, withCaption: false);
                        shot.Box.AddToClassList("card-gallery__thumb");
                        Track.Add(shot.Box);
                    }
                    ShowLarge(0);
                    break;
                case BuiltInBlocks.GalleryStack:
                    Root.Add(Grid);
                    // - drawn back to front: the first picture ends on top
                    for (int i = System.Math.Min(_pictures.Count, 3) - 1; i >= 0; i--)
                    {
                        var shot = TakeShot(i, withCaption: false);
                        shot.Box.AddToClassList("card-gallery__print--" + i);
                        Grid.Add(shot.Box);
                    }
                    Count.text = string.Format(context.Strings?.Get(CardStrings.Keys.GalleryCount) ?? "{0}", _pictures.Count);
                    Root.Add(Count);
                    break;
                default:
                    Root.Add(Track);
                    Root.Add(Dots);
                    for (int i = 0; i < _pictures.Count; i++)
                    {
                        Track.Add(TakeShot(i, withCaption: true).Box);
                        var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                        dot.AddToClassList("card-gallery__dot");
                        _dots.Add(dot);
                        Dots.Add(dot);
                    }
                    Current = 0;
                    MarkDots();
                    break;
            }
        }

        public static bool IsMediaLook(string variant) =>
            variant == BuiltInBlocks.GalleryBestOf || variant == BuiltInBlocks.GalleryWow || variant == BuiltInBlocks.GalleryStrip;

        public void Unbind()
        {
            MediaLook?.Unbind();
            foreach (var shot in _shown)
            {
                shot.Box.RemoveFromHierarchy();
                shot.Box.RemoveFromClassList("card-gallery__thumb");
                for (int i = 0; i < 3; i++) shot.Box.RemoveFromClassList("card-gallery__print--" + i);
                shot.Image.Clear(null);
                _pool.Add(shot);
            }
            _shown.Clear();
            _pictures.Clear();
            foreach (var dot in _dots) dot.RemoveFromHierarchy();
            _dots.Clear();
            Main.Clear(null);
            Root.Clear();
            Track.Clear();
            Grid.Clear();
            Track.scrollOffset = UnityEngine.Vector2.zero;
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
            _context = null;
            Current = 0;
        }

        // The filmstrip's large picture: picture `index`, its small one marked
        public void ShowLarge(int index)
        {
            if (index < 0 || index >= _pictures.Count) return;
            Current = index;
            // - the large picture shown before goes back to the source now, not at unbind (ScopedMediaSource.Release: one load)
            if (Main.Texture != null) _context.Media.Release(Main.Path);
            Main.Show(_context.Media, _pictures[index].Path, _context.Strings);
            MainCaption.text = _pictures[index].Caption;
            MainCaption.style.display = MainCaption.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            foreach (var shot in _shown) shot.Box.EnableInClassList("card-gallery__thumb--current", shot.Page == index);
        }

        // Open picture `page` full screen in the shared picture viewer (the card stays as it is underneath)
        public void OpenLightbox(int page)
        {
            if (_context?.Host == null || _pictures.Count == 0) return;
            var pictures = new List<PictureViewer.Picture>();
            foreach (var p in _pictures) pictures.Add(new PictureViewer.Picture(p.Path, p.Caption, p.Credit));
            PictureViewer.Open(_context.Host, _context.Strings?.Get(CardStrings.Keys.GalleryName) ?? "", pictures, page, _context.Strings);
        }

        private Shot TakeShot(int page, bool withCaption)
        {
            Shot shot;
            if (_pool.Count > 0)
            {
                shot = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
            }
            else
            {
                shot = new Shot { Box = new VisualElement(), Image = new CardImage("card-gallery__picture"), Caption = new Label() };
                shot.Box.AddToClassList("card-gallery__shot");
                shot.Box.AddToClassList("card-tap");
                shot.Caption.AddToClassList("card-gallery__caption");
                shot.Box.Add(shot.Image.Root);
                shot.Box.Add(shot.Caption);
                var s = shot;
                shot.Box.AddManipulator(new Clickable(() => OnShotTapped(s)));
            }
            shot.Page = page;
            shot.Image.Show(_context.Media, _pictures[page].Path, _context.Strings);
            shot.Caption.text = withCaption ? _pictures[page].Caption : "";
            shot.Caption.style.display = shot.Caption.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            _shown.Add(shot);
            return shot;
        }

        // A tap on a small filmstrip picture shows it large; on any other picture it opens the lightbox there
        private void OnShotTapped(Shot shot)
        {
            if (_context == null) return;
            if (_context.Variant == BuiltInBlocks.GalleryFilmstrip) ShowLarge(shot.Page);
            else OpenLightbox(shot.Page);
        }

        // Carousel: the dot of the picture nearest the track's left edge
        private void FollowTrack()
        {
            if (_dots.Count == 0 || _shown.Count == 0) return;
            float page = _shown[0].Box.layout.width;
            if (float.IsNaN(page) || page <= 0f) return;
            Current = UnityEngine.Mathf.Clamp(UnityEngine.Mathf.RoundToInt(Track.scrollOffset.x / page), 0, _dots.Count - 1);
            MarkDots();
        }

        private void MarkDots()
        {
            for (int i = 0; i < _dots.Count; i++) _dots[i].EnableInClassList("card-gallery__dot--current", i == Current);
        }
    }
}
