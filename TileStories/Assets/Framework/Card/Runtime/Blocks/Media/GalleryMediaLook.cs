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
    //              mosaic (MediaHighlightsRule.Pick: the big tile, then a column of two; a 4th pick splits the column's second slot in
    //              two), and the row link "Explore all N" (today's lightbox over the place's pictures, from the first: MD-597)
    //   wow     -- the overline of one wow kind ("Comes alive . N") and two tiles of that kind (BlockStackBuilder.WowKindOf)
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
        public IReadOnlyList<MediaTileView> Tiles => _shown;
        public IReadOnlyList<MediaRecord> Picks => _picks;

        private readonly List<MediaTileView> _pool = new();
        private readonly List<MediaTileView> _shown = new();
        private readonly List<MediaRecord> _picks = new();
        private readonly List<VisualElement> _columns = new();
        private BlockBindContext _context;
        private string _variantClass;

        public GalleryMediaLook()
        {
            Root = new VisualElement { name = Block };
            Root.AddToClassList(Block);
            Overline = new VisualElement { name = "overline", pickingMode = PickingMode.Ignore };
            Overline.AddToClassList(Block + "__overline");
            var rule = new VisualElement { name = "rule", pickingMode = PickingMode.Ignore };
            rule.AddToClassList(Block + "__rule");
            Overline.Add(rule);
            OverlineWords = new TsText("", "eyebrow") { name = "overline-words", pickingMode = PickingMode.Ignore };
            OverlineWords.AddToClassList(Block + "__overline-words");
            Overline.Add(OverlineWords);
            Sentence = new TsText("", "title") { name = "sentence", pickingMode = PickingMode.Ignore };
            Sentence.AddToClassList(Block + "__sentence");
            Mosaic = new VisualElement { name = "mosaic" };
            Mosaic.AddToClassList(Block + "__mosaic");
            Explore = new TsListRow("") { name = "explore" };
            Explore.AddToClassList(Block + "__explore");
            Explore.Trailing = new TsIcon("chev");
            Explore.Tapped += () => OpenLightbox(0);
        }

        public void Bind(BlockBindContext context, BlockInstanceData instance)
        {
            Unbind();
            _context = context;
            string variant = context.Variant;
            _variantClass = Block + "--" + variant;
            Root.AddToClassList(_variantClass);
            var set = context.PlaceMedia ?? MediaSet.Empty;
            var items = set.Items.Where(r => r != null).ToList();
            var words = context.Strings;
            string Get(string key) => words?.Get(key) ?? "";
            Root.Add(Overline);
            if (variant == BuiltInBlocks.GalleryWow)
            {
                string kind = BlockStackBuilder.WowKindOf(instance);
                _picks.AddRange(MediaHighlightsRule.Tiles(set, variant, kind));
                OverlineWords.Words = OverlineOf(kind, MediaKindsRule.Count(set, kind), Get);
                Root.Add(Mosaic);
                AddColumn(_picks, 0, _picks.Count, row: true);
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
            if (_picks.Count > 1)
            {
                bool split = _picks.Count > 3;
                var column = AddColumn(_picks, 1, split ? 1 : _picks.Count - 1, row: false);
                if (split) AddColumn(_picks, 2, _picks.Count - 2, row: true, into: column);
            }
            Explore.Words = string.Format(Get(CardStrings.Keys.BestOfExplore), items.Count);
            Root.Add(Explore);
        }

        public void Unbind()
        {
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

        public void OpenLightbox(int page)
        {
            if (_context?.Host == null) return;
            var pictures = new List<PictureViewer.Picture>();
            foreach (var r in (_context.PlaceMedia ?? MediaSet.Empty).Items)
                if (r != null && MediaKindsRule.KindOf(r) == MediaRecordKinds.Picture && !string.IsNullOrEmpty(r.file))
                    pictures.Add(new PictureViewer.Picture(r.file, _context.At.Of(r.caption), _context.At.Of(r.credit)));
            if (pictures.Count == 0) return;
            PictureViewer.Open(_context.Host, _context.Strings?.Get(CardStrings.Keys.GalleryName) ?? "", pictures, page, _context.Strings);
        }

        private static string OverlineOf(string kind, int count, System.Func<string, string> get) =>
            kind == MediaRecordKinds.Animation ? string.Format(get(CardStrings.Keys.BestOfComesAlive), count)
                : string.Format(get("md_count"), get("md_kind_" + kind), count);

        private VisualElement AddColumn(List<MediaRecord> records, int from, int count, bool row, VisualElement into = null)
        {
            var group = new VisualElement { pickingMode = PickingMode.Ignore };
            group.AddToClassList(Block + (row ? "__row" : "__column"));
            (into ?? Mosaic).Add(group);
            _columns.Add(group);
            for (int i = from; i < from + count && i < records.Count; i++)
            {
                var tile = TakeTile(records[i], big: false);
                tile.Root.EnableInClassList(Block + "__tile--next", i > from);
                group.Add(tile.Root);
            }
            return group;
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
