using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    // The Gallery's media looks (MD-141, 142, 156, 319, 602; md-25): drawn from the place's media set (BlockBindContext.PlaceMedia),
    // never from the block's rows. Each tile is a MediaTileView; a tap opens Media at that record (BlockBindContext.OpenMedia: CardBlock).
    //   best_of -- the overline "MEDIA . N" (a rule and the section eyebrow, in the accent), the sentence in the title face, the
    //              mosaic (MediaHighlightsRule.Pick, MD-676: the big tile, then a column of two), and the row link "Explore all N" (Media's gallery over the whole set: OpenMedia with no record = the SeeAll way, MD-597 as
    //              answered 14 Dec); a tap anywhere on the block but a tile opens the gallery too, the same call (MD-684)
    //   wow     -- the overline of one wow kind ("Comes alive . N") and one wide tile of that kind (BlockStackBuilder.WowKindOf): its
    //              plate "<name> . and N more" and the Animate disc (ly_best_c2)
    //   strip   -- a place with few media: the overline and one row of its tiles, no sentence
    // The tiles are MediaHighlightsRule.Tiles. Each tile wears card-image, so the card's show targets and show mark find it as a picture
    // of the block (m:<record>, the gold corners: MD-537). Only classes here; Media.uss holds every size and colour.
    public sealed class GalleryMediaLook
    {
        public const string Block = "card-media-look";

        public VisualElement Root { get; }
        public VisualElement Overline { get; }
        public TsText OverlineWords { get; }
        public TsText Sentence { get; }
        public VisualElement Mosaic { get; }
        public TsListRow Explore { get; }
        // The wow tile's Animate disc (its icon plays once, resting on the still glyph; Reduce Motion: still)
        public VisualElement WowDisc { get; }
        public TsAnimatedIcon WowIcon { get; }
        public IReadOnlyList<MediaTileView> Tiles => _shown;
        public IReadOnlyList<MediaRecord> Picks => _picks;
        // The tiles' motion (MediaTileMotion: Best of and wow; the strip stays still)
        public IReadOnlyList<MediaTileMotion> Motions => _motions;

        private readonly List<MediaTileView> _pool = new();
        private readonly List<MediaTileView> _shown = new();
        private readonly List<MediaRecord> _picks = new();
        private readonly List<VisualElement> _columns = new();
        private readonly List<MediaTileMotion> _motions = new();
        private BlockBindContext _context;
        private bool _pressOnBlock;
        private string _variantClass;

        public GalleryMediaLook()
        {
            Root = new VisualElement { name = Block };
            Root.AddToClassList(Block);
            Overline = new VisualElement { name = "overline", pickingMode = PickingMode.Ignore };
            Overline.AddToClassList(MediaTileView.Overline);
            var rule = new VisualElement { name = "rule", pickingMode = PickingMode.Ignore };
            rule.AddToClassList(MediaTileView.Overline + "__rule");
            Overline.Add(rule);
            OverlineWords = new TsText("", "eyebrow") { name = "overline-words", pickingMode = PickingMode.Ignore };
            OverlineWords.AddToClassList(MediaTileView.Overline + "__words");
            Overline.Add(OverlineWords);
            Sentence = new TsText("", "title") { name = "sentence", pickingMode = PickingMode.Ignore };
            Sentence.AddToClassList(Block + "__sentence");
            Mosaic = new VisualElement { name = "mosaic" };
            Mosaic.AddToClassList(Block + "__mosaic");
            Explore = new TsListRow("") { name = "explore" };
            Explore.AddToClassList(Block + "__explore");
            Explore.Trailing = new TsIcon("chev");
            Explore.Tapped += OpenGallery;
            Root.RegisterCallback<PointerDownEvent>(e => _pressOnBlock = OnBlockNotATile(e.target as VisualElement), TrickleDown.TrickleDown);
            Root.RegisterCallback<ClickEvent>(BlockTapped);
            WowDisc = new VisualElement { name = "wow-disc", pickingMode = PickingMode.Ignore };
            WowDisc.AddToClassList(Block + "__wow-disc");
            WowIcon = new TsAnimatedIcon("animate") { pickingMode = PickingMode.Ignore };
            WowDisc.Add(WowIcon);
        }

        public void Bind(BlockBindContext context, BlockInstanceData instance)
        {
            BindTiles(context, instance);
            if (context.Variant != BuiltInBlocks.GalleryStrip) StartMotions(context, instance);
        }

        private void BindTiles(BlockBindContext context, BlockInstanceData instance)
        {
            Unbind();
            _context = context;
            string variant = context.Variant;
            _variantClass = Block + "--" + variant;
            Root.AddToClassList(_variantClass);
            Root.EnableInClassList("card-tap", variant == BuiltInBlocks.GalleryBestOf);
            var set = context.PlaceMedia ?? MediaSet.Empty;
            var items = set.Items.Where(r => r != null).ToList();
            var words = context.Strings;
            string Get(string key) => words?.Get(key) ?? "";
            Root.Add(Overline);
            if (variant == BuiltInBlocks.GalleryWow)
            {
                string kind = BlockStackBuilder.WowKindOf(instance);
                _picks.AddRange(MediaHighlightsRule.Tiles(set, variant, kind).Take(1));
                int count = MediaKindsRule.Count(set, kind);
                OverlineWords.Words = OverlineOf(kind, count, Get);
                Root.Add(Mosaic);
                AddColumn(_picks, 0, _picks.Count, row: true);
                if (_shown.Count > 0) Wow(_shown[0], count, Get);
                return;
            }
            OverlineWords.Words = string.Format(Get(CardStrings.Keys.BestOfOverline), items.Count);
            if (variant == BuiltInBlocks.GalleryStrip)
            {
                _picks.AddRange(MediaHighlightsRule.Tiles(set, variant));
                Root.Add(Mosaic);
                AddColumn(_picks, 0, _picks.Count, row: true);
                return;
            }
            _picks.AddRange(MediaHighlightsRule.Tiles(set, variant));
            Sentence.Words = string.Format(Get(CardStrings.Keys.BestOfLine), PlaceText.Name(context.Poi, context.At));
            Root.Add(Sentence);
            Root.Add(Mosaic);
            if (_picks.Count > 0) Mosaic.Add(TakeTile(_picks[0], big: true).Root);
            if (_picks.Count > 1) AddColumn(_picks, 1, _picks.Count - 1, row: false);
            Explore.Words = string.Format(Get(CardStrings.Keys.BestOfExplore), items.Count);
            Root.Add(Explore);
        }

        public void Unbind()
        {
            foreach (var motion in _motions) motion.Stop();
            _motions.Clear();
            WowDisc.RemoveFromHierarchy();
            foreach (var tile in _shown)
            {
                tile.Root.RemoveFromClassList(MediaTileView.Block + "--big");
                tile.Unbind();
                _pool.Add(tile);
            }
            _shown.Clear();
            _picks.Clear();
            foreach (var column in _columns) column.RemoveFromHierarchy();
            _columns.Clear();
            Mosaic.Clear();
            Root.Clear();
            if (_variantClass != null) Root.RemoveFromClassList(_variantClass);
            _variantClass = null;
            _context = null;
        }

        public MediaTileView TileOf(string record) => _shown.FirstOrDefault(t => t.Record?.id == record);

        private void OpenGallery() => _context?.OpenMedia?.Invoke("", Explore);

        private bool OnBlockNotATile(VisualElement hit)
        {
            for (var v = hit; v != Root; v = v.parent)
                if (v == null || v == Explore || v.ClassListContains(MediaTileView.Block)) return false;
            return true;
        }

        private void BlockTapped(ClickEvent e)
        {
            bool onBlock = _pressOnBlock && OnBlockNotATile(e.target as VisualElement);
            _pressOnBlock = false;
            if (_context?.Variant != BuiltInBlocks.GalleryBestOf || !onBlock) return;
            UiEffects.Press(Root);
            OpenGallery();
        }

        // The wow tile (ly_best_c2): its plate «<name> · and N more» (the name alone when it is the only one), and the Animate disc
        private void Wow(MediaTileView tile, int count, System.Func<string, string> get)
        {
            string name = tile.Record?.name ?? "";
            tile.Chip.Words = count > 1 ? string.Format(get(CardStrings.Keys.BestOfAndMore), name, count - 1) : name;
            tile.Chip.Icon = "";
            tile.Chip.style.display = tile.Chip.Words.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            WowDisc.RemoveFromHierarchy();
            tile.Root.Add(WowDisc);
            WowIcon.Play();
        }

        public MediaTileMotion MotionOf(string record) => _motions.FirstOrDefault(m => m.Tile.Record?.id == record);

        // Each tile's motion (MD-156): its own preview slot, keyed by the block and the record; the card's one video player goes to the
        // first video tile only
        private void StartMotions(BlockBindContext context, BlockInstanceData instance)
        {
            string playing = context.Strings?.Get(CardStrings.Keys.BestOfPlaying) ?? "";
            var host = context.Host;
            bool Revealed() => host == null || SheetStopRule.RevealsBlocks(host.Stop);
            bool videoGiven = false;
            foreach (var tile in _shown)
            {
                bool video = tile.Kind == MediaRecordKinds.Video && !videoGiven;
                videoGiven |= video;
                _motions.Add(new MediaTileMotion(tile, "bo:" + (instance?.key ?? "") + ":" + tile.Record?.id, context.Poi?.id ?? "", context.Preview,
                    video ? context.Video : null, context.MediaKit, context.ReduceMotion, playing, Revealed));
            }
        }

        private static string OverlineOf(string kind, int count, System.Func<string, string> get) =>
            kind == MediaRecordKinds.Animation ? string.Format(get(CardStrings.Keys.BestOfComesAlive), count)
                : string.Format(get("md_count"), get("md_kind_" + kind), count);

        private void AddColumn(List<MediaRecord> records, int from, int count, bool row)
        {
            var group = new VisualElement { pickingMode = PickingMode.Ignore };
            group.AddToClassList(Block + (row ? "__row" : "__column"));
            Mosaic.Add(group);
            _columns.Add(group);
            for (int i = from; i < from + count && i < records.Count; i++)
            {
                var tile = TakeTile(records[i], big: false);
                tile.Root.EnableInClassList(Block + "__tile--next", i > from);
                group.Add(tile.Root);
            }
        }

        private MediaTileView TakeTile(MediaRecord record, bool big)
        {
            MediaTileView tile;
            if (_pool.Count > 0)
            {
                tile = _pool[_pool.Count - 1];
                _pool.RemoveAt(_pool.Count - 1);
            }
            else
            {
                tile = new MediaTileView();
                tile.Root.AddToClassList("card-tap");
                tile.Root.AddToClassList("card-image");
                tile.Tapped += t => { if (t.Record != null) _context?.OpenMedia?.Invoke(CarouselRule.KeyOf(t.Record), t.Root); };
            }
            tile.Root.EnableInClassList(MediaTileView.Block + "--big", big);
            tile.Root.RemoveFromClassList(Block + "__tile--next");
            string path = MediaTileView.PictureOf(record);
            var picture = string.IsNullOrEmpty(path) ? null : _context.Media?.Load<Texture2D>(path);
            tile.Bind(record, picture, ChipOf(record, big));
            _shown.Add(tile);
            return tile;
        }

        private string ChipOf(MediaRecord record, bool big)
        {
            string kind = MediaKindsRule.KindOf(record);
            var words = _context.Strings;
            if (kind == MediaRecordKinds.Picture || kind == MediaRecordKinds.Audio || words == null) return "";
            if (big && kind == MediaRecordKinds.Animation)
                return string.Format(words.Get(CardStrings.Keys.BestOfComesAlive), MediaKindsRule.Count(_context.PlaceMedia, kind));
            return words.Get("md_kind_" + kind);
        }
    }
}
