// Moves the card's media blocks into media records and each place's list.
// MD-303, MD-580 as changed 28 Dez: Plan only reads (lines in words); Apply writes into the documents handed in, the caller saves.
// A record field is filled only when empty; a stock file gets only an existing record's 360 name; an own list only gains missing files.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    public static class MediaRecordsMove
    {
        [System.Flags]
        public enum Moves
        {
            AudioGuide = 1, BeforeAfter = 2, StartHeading = 4, Gallery = 8, ZoomImage = 16, Hotspot = 32, Video = 64, Model = 128, Panorama = 256,
            Items = 512,
            All = AudioGuide | BeforeAfter | StartHeading | Gallery | ZoomImage | Hotspot | Video | Model | Panorama | Items,
        }

        public sealed class PlacePlan
        {
            public POIData Place;
            public readonly List<MediaRecord> Added = new List<MediaRecord>();
            public readonly List<MediaRecord> Changed = new List<MediaRecord>();
            public readonly List<string> Lines = new List<string>();
            public bool Touched;
            public readonly List<BlockInstanceData> Headings = new List<BlockInstanceData>();
            public List<string> Items;
        }

        public static readonly string[] LeavingKinds =
        {
            RetiredMediaBlocks.GalleryKind, RetiredMediaBlocks.BeforeAfterKind, RetiredMediaBlocks.ZoomImageKind, RetiredMediaBlocks.HotspotImageKind,
            RetiredMediaBlocks.VideoKind, RetiredMediaBlocks.Model3DKind, RetiredMediaBlocks.Panorama360Kind, RetiredMediaBlocks.AudioGuideKind,
        };

        private sealed class Run
        {
            public List<MediaRecord> Work;
            public List<MediaRecord> Media;
            public PlacePlan Plan;
            public POIData Place;
            public string Name;
        }

        public static List<PlacePlan> Plan(WallDocumentSet documents, Moves moves = Moves.All)
        {
            var plans = new List<PlacePlan>();
            var config = documents?.Config;
            if (config?.pois == null) return plans;
            var media = documents.Items(WallRegistrations.Media);
            var work = media.Where(r => r != null).Select(Copy).ToList();
            foreach (var place in config.pois)
            {
                if (place?.card?.blocks == null) continue;
                var run = new Run { Work = work, Media = media, Plan = new PlacePlan { Place = place }, Place = place, Name = PlaceText.EditorName(place) };
                foreach (var block in place.card.blocks)
                {
                    if (block == null) continue;
                    if (block.kind == RetiredMediaBlocks.AudioGuideKind && Has(moves, Moves.AudioGuide)) AudioGuide(run, block);
                    else if (block.kind == RetiredMediaBlocks.BeforeAfterKind && Has(moves, Moves.BeforeAfter)) BeforeAfter(run, block);
                    else if (block.kind == RetiredMediaBlocks.GalleryKind && Has(moves, Moves.Gallery)) Gallery(run, block);
                    else if (block.kind == RetiredMediaBlocks.ZoomImageKind && Has(moves, Moves.ZoomImage)) ZoomImage(run, block);
                    else if (block.kind == RetiredMediaBlocks.HotspotImageKind && Has(moves, Moves.Hotspot)) Hotspot(run, block);
                    else if (block.kind == RetiredMediaBlocks.VideoKind && Has(moves, Moves.Video)) Video(run, block);
                    else if (block.kind == RetiredMediaBlocks.Model3DKind && Has(moves, Moves.Model)) Model(run, block);
                    if (block.kind == RetiredMediaBlocks.Panorama360Kind && Has(moves, Moves.StartHeading)) StartHeading(run, block);
                    if (block.kind == RetiredMediaBlocks.Panorama360Kind && Has(moves, Moves.Panorama)) Panorama(run, block);
                }
                if (Has(moves, Moves.Items)) Items(run, config.card_settings);
                var plan = run.Plan;
                if (plan.Added.Count == 0 && plan.Changed.Count == 0 && !plan.Touched && plan.Headings.Count == 0 && plan.Items == null) continue;
                plans.Add(plan);
            }
            return plans;
        }

        public static void Apply(WallDocumentSet documents, List<PlacePlan> plans)
        {
            var media = documents.Items(WallRegistrations.Media);
            foreach (var plan in plans)
            {
                foreach (var changed in plan.Changed)
                {
                    int at = media.FindIndex(r => r != null && r.id == changed.id);
                    if (at >= 0) media[at] = changed;
                }
                media.AddRange(plan.Added);
                foreach (var block in plan.Headings) block.fields?.RemoveAll(f => f != null && f.key == RetiredMediaBlocks.Panorama360StartHeadingField);
                if (plan.Items == null) continue;
                plan.Place.media ??= new PlaceMediaSet();
                plan.Place.media.items = new List<string>(plan.Items);
            }
        }

        private static bool Has(Moves moves, Moves kind) => (moves & kind) != 0;

        private static void AudioGuide(Run run, BlockInstanceData block)
        {
            string clip = Asset(block, RetiredMediaBlocks.AudioGuideClipField);
            if (clip == "") return;
            bool had = Known(run, clip);
            var r = Record(run, clip, MediaRecordKinds.Audio);
            string captions = Asset(block, RetiredMediaBlocks.AudioGuideCaptionsField);
            if (captions != "" && string.IsNullOrEmpty(r.transcript)) { r.transcript = captions; Touch(run, r); }
            string title = English(block?.fields?.Find(x => x != null && x.key == RetiredMediaBlocks.AudioGuideTitleField)?.text);
            if (title != "" && string.IsNullOrEmpty(r.name)) { r.name = title; Touch(run, r); }
            run.Plan.Lines.Add(run.Name + " \u00b7 Audio guide: " + r.file + (had ? " (its record)" : " (new record)")
                + (r.transcript != "" ? ", transcript " + r.transcript : "") + (r.name != "" ? ", named \u00ab" + r.name + "\u00bb" : ""));
        }

        private static void BeforeAfter(Run run, BlockInstanceData block)
        {
            string before = Asset(block, RetiredMediaBlocks.BeforeAfterBeforeField), after = Asset(block, RetiredMediaBlocks.BeforeAfterAfterField);
            if (before == "" || after == "") return;
            bool hadThen = Known(run, before);
            var now = Record(run, after, MediaRecordKinds.Picture);
            var then = Record(run, before, MediaRecordKinds.Picture);
            then.then_now ??= new MediaThenNow();
            if (then.then_now.now == now.id) return;
            then.then_now.now = now.id;
            Mark(run, then);
            run.Plan.Lines.Add(run.Name + " \u00b7 Before / after: " + then.file + (hadThen ? " (its record)" : " (new record)") + " now " + now.file);
        }

        private static void StartHeading(Run run, BlockInstanceData block)
        {
            string file = Asset(block, RetiredMediaBlocks.Panorama360PanoramaField);
            var heading = block.fields?.Find(x => x != null && x.key == RetiredMediaBlocks.Panorama360StartHeadingField);
            if (file == "" || heading == null) return;
            bool existed = Known(run, file);
            var r = Record(run, file, MediaRecordKinds.Panorama);
            r.panorama ??= new MediaPanorama();
            run.Plan.Headings.Add(block);
            if (MediaViewRule.IsSet(r.panorama.entry_view))
            {
                run.Plan.Lines.Add(run.Name + " \u00b7 360 view: Start Heading leaves the block (its record's entry view stands)");
                return;
            }
            r.panorama.entry_view = new MediaView { has_view = true, yaw = Mathf.Repeat(heading.number, 360f) };
            Mark(run, r);
            run.Plan.Lines.Add(run.Name + " \u00b7 360 view: entry view yaw " + Mathf.Round(r.panorama.entry_view.yaw * 10f) / 10f
                + (existed ? " (its record)" : " (new record)"));
        }

        private static void Gallery(Run run, BlockInstanceData block)
        {
            var rows = block.fields?.Find(x => x != null && x.key == RetiredMediaBlocks.GalleryItemsField)?.items ?? new List<BlockItemData>();
            foreach (var row in rows)
            {
                string file = Usable(ItemField(row, RetiredMediaBlocks.GalleryImageField)?.asset);
                if (file == "") continue;
                var said = new List<string>();
                var r = Target(run, file, MediaRecordKinds.Picture, said);
                Words(run, r, ItemField(row, RetiredMediaBlocks.GalleryCaptionField)?.text, x => x.caption, (x, v) => x.caption = v, "caption", said);
                Words(run, r, ItemField(row, RetiredMediaBlocks.GalleryCreditField)?.text, x => x.credit, (x, v) => x.credit = v, "credit", said);
                Line(run, "Gallery", r, said);
            }
        }

        private static void ZoomImage(Run run, BlockInstanceData block)
        {
            string file = Usable(Asset(block, RetiredMediaBlocks.ZoomImageImageField));
            if (file == "") return;
            var said = new List<string>();
            var r = Target(run, file, MediaRecordKinds.Picture, said);
            Words(run, r, Field(block, RetiredMediaBlocks.ZoomImageCaptionField)?.text, x => x.caption, (x, v) => x.caption = v, "caption", said);
            Line(run, "Zoom image", r, said);
        }

        private static void Hotspot(Run run, BlockInstanceData block)
        {
            string file = Usable(Asset(block, RetiredMediaBlocks.HotspotImageField));
            if (file == "") return;
            var said = new List<string>();
            var r = Target(run, file, MediaRecordKinds.Picture, said);
            r.regions ??= new List<MediaRegion>();
            int added = 0, merged = 0;
            foreach (var spot in Field(block, RetiredMediaBlocks.HotspotItemsField)?.items ?? new List<BlockItemData>())
            {
                var title = ItemField(spot, RetiredMediaBlocks.HotspotTitleField)?.text ?? new List<ScopeCell>();
                if (English(title) == "") continue;
                float x = ItemField(spot, RetiredMediaBlocks.HotspotXField)?.number ?? 0.5f, y = ItemField(spot, RetiredMediaBlocks.HotspotYField)?.number ?? 0.5f;
                float side = RegionRectRule.MinSide;
                var rect = RegionRectRule.Stored(RegionRectRule.Clean(new Rect(x - side / 2f, y - side / 2f, side, side)));
                string opens = Opens(run, ItemField(spot, RetiredMediaBlocks.HotspotOpensBlockField)?.value);
                var same = r.regions.FirstOrDefault(p => p != null && p.rect != null && p.rect.SequenceEqual(rect) && English(p.name) == English(title));
                if (same != null)
                {
                    if (opens == "" || !string.IsNullOrEmpty(same.opens)) continue;
                    same.opens = opens;
                    merged++;
                    continue;
                }
                r.regions.Add(new MediaRegion
                {
                    id = RegionRectRule.NewId(MediaPointRule.All(r).Select(p => p.Point.id)),
                    name = Cells(title), text = Cells(ItemField(spot, RetiredMediaBlocks.HotspotTextField)?.text), opens = opens, rect = rect,
                });
                added++;
            }
            if (added + merged > 0) Touch(run, r);
            if (added > 0) said.Add(added + " points");
            if (merged > 0) said.Add(merged + " links on its points");
            Line(run, "Hotspot", r, said);
        }

        private static void Video(Run run, BlockInstanceData block)
        {
            string file = Usable(Asset(block, RetiredMediaBlocks.VideoClipField));
            if (file == "") return;
            var said = new List<string>();
            var r = Target(run, file, MediaRecordKinds.Video, said);
            Name(run, r, English(Field(block, RetiredMediaBlocks.VideoTitleField)?.text), said);
            Preview(run, r, Usable(Asset(block, RetiredMediaBlocks.VideoPosterField)), said);
            var captions = Field(block, RetiredMediaBlocks.VideoCaptionsField);
            string own = Usable(captions?.asset);
            var languages = (captions?.asset_by_language ?? new List<ScopeCell>()).Where(c => c != null && !string.IsNullOrWhiteSpace(c.value)).ToList();
            if (string.IsNullOrEmpty(r.transcript) && (r.transcript_by_language?.Count ?? 0) == 0 && (own != "" || languages.Count > 0))
            {
                r.transcript = own;
                r.transcript_by_language = languages.Where(c => !string.IsNullOrWhiteSpace(c.key)).Select(c => new ScopeCell(c.key, c.value.Trim())).ToList();
                Touch(run, r);
                said.Add("transcript" + (r.transcript_by_language.Count > 0 ? " (+ " + string.Join(", ", r.transcript_by_language.Select(c => c.key)) + ")" : ""));
                if (languages.Any(c => string.IsNullOrWhiteSpace(c.key))) said.Add("a captions file with no language left out");
            }
            var rows = Field(block, RetiredMediaBlocks.VideoChaptersField)?.items ?? new List<BlockItemData>();
            var chapters = new List<MediaChapter>();
            foreach (var row in rows)
            {
                var label = ItemField(row, RetiredMediaBlocks.VideoChapterLabelField)?.text;
                if (English(label) == "" || !TimeCodeRule.TryParse(ItemField(row, RetiredMediaBlocks.VideoChapterTimeField)?.value, out float at)) continue;
                chapters.Add(new MediaChapter { at = at, name = Cells(label) });
            }
            if (chapters.Count > 0)
            {
                if ((r.chapters?.Count ?? 0) == 0) { r.chapters = chapters.OrderBy(c => c.at).ToList(); Touch(run, r); said.Add(chapters.Count + " chapters"); }
                else said.Add("its own chapters stay");
            }
            Line(run, "Video", r, said);
        }

        private static void Model(Run run, BlockInstanceData block)
        {
            string file = Usable(Asset(block, RetiredMediaBlocks.Model3DModelField));
            if (file == "") return;
            var said = new List<string>();
            var r = Target(run, file, MediaRecordKinds.Model, said);
            Name(run, r, English(Field(block, RetiredMediaBlocks.Model3DTitleField)?.text), said);
            Preview(run, r, Usable(Asset(block, RetiredMediaBlocks.Model3DFallbackField)), said);
            Line(run, "3D model", r, said);
        }

        private static void Panorama(Run run, BlockInstanceData block)
        {
            string file = Asset(block, RetiredMediaBlocks.Panorama360PanoramaField);
            if (file == "") return;
            bool stock = Usable(file) == "";
            var said = new List<string>();
            var r = stock ? RegionLookupRule.RecordOf(run.Work, file) : Target(run, file, MediaRecordKinds.Panorama, said);
            if (r == null) return;
            if (stock) said.Add("its record");
            r.panorama ??= new MediaPanorama();
            Words(run, r, Field(block, RetiredMediaBlocks.Panorama360TitleField)?.text, x => x.panorama.name, (x, v) => x.panorama.name = v, "360 name", said);
            if (!stock) Preview(run, r, Usable(Asset(block, RetiredMediaBlocks.Panorama360FallbackField)), said);
            Line(run, "360 view", r, said);
        }

        private static void Items(Run run, CardSettings settings)
        {
            var place = run.Place;
            if (!place.card.blocks.Any(b => b != null && LeavingKinds.Contains(b.kind))) return;
            var files = CardMediaFilesRule.Files(place, settings ?? new CardSettings(), BlockRegistry.Shared);
            var list = new List<string>(place.media?.items ?? new List<string>());
            bool own = list.Count > 0;
            var gained = new List<string>();
            int made = 0;
            var seen = new HashSet<string>();
            foreach (var f in files)
            {
                string key = RegionLookupRule.Key(f.File);
                if (key == "" || !seen.Add(key)) continue;
                if (!Known(run, key)) made++;
                var r = Record(run, key, f.Kind);
                if (list.Contains(r.id)) continue;
                list.Add(r.id);
                gained.Add(r.file);
            }
            if (gained.Count == 0) return;
            run.Plan.Items = list;
            run.Plan.Lines.Add(run.Name + " \u00b7 List: " + (own
                ? "its own list gains " + string.Join(", ", gained) + " at its end"
                : list.Count + " media in the card's order") + (made > 0 ? " (" + made + " new records)" : ""));
        }

        private static string Opens(Run run, string blockKey)
        {
            string key = (blockKey ?? "").Trim();
            if (key == "") return "";
            string root = ShowTarget.Child("", ShowTarget.Place, run.Place.id);
            var target = run.Place.card.blocks.FirstOrDefault(b => b != null && b.key == key);
            string file = target == null ? "" : Usable(MainFile(target));
            if (file == "") return ShowTarget.Child(root, ShowTarget.Block, key);
            var r = Record(run, file, KindOf(target.kind));
            return MediaAddressRule.Item(MediaSet.PlacePrefix + run.Place.id, r.id);
        }

        private static string MainFile(BlockInstanceData block) => block.kind switch
        {
            RetiredMediaBlocks.GalleryKind => ItemField(Field(block, RetiredMediaBlocks.GalleryItemsField)?.items?.FirstOrDefault(), RetiredMediaBlocks.GalleryImageField)?.asset ?? "",
            RetiredMediaBlocks.BeforeAfterKind => Asset(block, RetiredMediaBlocks.BeforeAfterBeforeField),
            RetiredMediaBlocks.ZoomImageKind => Asset(block, RetiredMediaBlocks.ZoomImageImageField),
            RetiredMediaBlocks.HotspotImageKind => Asset(block, RetiredMediaBlocks.HotspotImageField),
            RetiredMediaBlocks.VideoKind => Asset(block, RetiredMediaBlocks.VideoClipField),
            RetiredMediaBlocks.Model3DKind => Asset(block, RetiredMediaBlocks.Model3DModelField),
            RetiredMediaBlocks.Panorama360Kind => Asset(block, RetiredMediaBlocks.Panorama360PanoramaField),
            RetiredMediaBlocks.AudioGuideKind => Asset(block, RetiredMediaBlocks.AudioGuideClipField),
            _ => "",
        };

        private static string KindOf(string blockKind) => blockKind switch
        {
            RetiredMediaBlocks.VideoKind => MediaRecordKinds.Video,
            RetiredMediaBlocks.Model3DKind => MediaRecordKinds.Model,
            RetiredMediaBlocks.Panorama360Kind => MediaRecordKinds.Panorama,
            RetiredMediaBlocks.AudioGuideKind => MediaRecordKinds.Audio,
            _ => MediaRecordKinds.Picture,
        };

        private static MediaRecord Target(Run run, string file, string kind, List<string> said)
        {
            said.Add(Known(run, file) ? "its record" : "new record");
            return Record(run, file, kind);
        }

        private static void Words(Run run, MediaRecord r, List<ScopeCell> cells, System.Func<MediaRecord, List<ScopeCell>> get,
            System.Action<MediaRecord, List<ScopeCell>> set, string what, List<string> said)
        {
            var given = Cells(cells);
            if (given.Count == 0) return;
            var has = get(r) ?? new List<ScopeCell>();
            if (has.Any(c => c != null && !string.IsNullOrWhiteSpace(c.value)))
            {
                if (English(has) != English(given)) said.Add("its own " + what + " stays");
                return;
            }
            set(r, given);
            Touch(run, r);
            said.Add(what);
        }

        private static void Name(Run run, MediaRecord r, string title, List<string> said)
        {
            if (title == "") return;
            if (!string.IsNullOrEmpty(r.name)) { if (r.name != title) said.Add("its own name stays"); return; }
            r.name = title;
            Touch(run, r);
            said.Add("named \u00ab" + title + "\u00bb");
        }

        private static void Preview(Run run, MediaRecord r, string image, List<string> said)
        {
            if (image == "") return;
            r.preview ??= new MediaPreview();
            if (!string.IsNullOrEmpty(r.preview.image)) return;
            r.preview.image = image;
            Touch(run, r);
            said.Add("preview " + image);
        }

        private static void Line(Run run, string kind, MediaRecord r, List<string> said)
        {
            if (said.Count <= 1) return;
            run.Plan.Lines.Add(run.Name + " \u00b7 " + kind + ": " + r.file + " (" + said[0] + "), " + string.Join(", ", said.Skip(1)));
        }

        private static bool Known(Run run, string file) => RegionLookupRule.RecordOf(run.Work, file) != null;

        private static MediaRecord Record(Run run, string file, string kind)
        {
            var r = RegionLookupRule.RecordOf(run.Work, file);
            if (r != null) return r;
            r = new MediaRecord { id = RegionLookupRule.NewRecordId(run.Work, run.Place.id), kind = kind, file = RegionLookupRule.Key(file) };
            run.Work.Add(r);
            run.Plan.Added.Add(r);
            return r;
        }

        private static void Touch(Run run, MediaRecord r)
        {
            Mark(run, r);
            run.Plan.Touched = true;
        }

        private static void Mark(Run run, MediaRecord r)
        {
            var plan = run.Plan;
            if (plan.Added.Contains(r) || plan.Changed.Contains(r)) return;
            if (run.Media.Any(m => m != null && m.id == r.id)) plan.Changed.Add(r);
        }

        private static string Usable(string file)
        {
            string f = (file ?? "").Trim();
            return f.StartsWith(MediaPathRule.DefaultKeyPrefix) ? "" : f;
        }

        private static BlockFieldValue Field(BlockInstanceData block, string key) => block?.fields?.Find(x => x != null && x.key == key);

        private static BlockItemFieldValue ItemField(BlockItemData item, string key) => item?.fields?.Find(x => x != null && x.key == key);

        private static string Asset(BlockInstanceData block, string key)
        {
            var f = Field(block, key);
            if (f == null) return "";
            string own = (f.asset ?? "").Trim();
            if (own != "") return own;
            return (f.asset_by_language ?? new List<ScopeCell>()).Select(c => (c?.value ?? "").Trim()).FirstOrDefault(v => v != "") ?? "";
        }

        private static List<ScopeCell> Cells(List<ScopeCell> cells) =>
            (cells ?? new List<ScopeCell>()).Where(c => c != null && !string.IsNullOrWhiteSpace(c.value)).Select(c => new ScopeCell(c.key, c.value)).ToList();

        private static string English(List<ScopeCell> cells)
        {
            var list = cells ?? new List<ScopeCell>();
            var en = list.FirstOrDefault(c => c != null && (c.key == "en" || (c.key ?? "").StartsWith("en|")) && !string.IsNullOrWhiteSpace(c.value));
            return (en ?? list.FirstOrDefault(c => c != null && !string.IsNullOrWhiteSpace(c.value)))?.value?.Trim() ?? "";
        }

        private static MediaRecord Copy(MediaRecord r) => JsonUtility.FromJson<MediaRecord>(JsonUtility.ToJson(r));
    }
}
