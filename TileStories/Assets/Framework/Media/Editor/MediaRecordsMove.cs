// The one-time move of the card's Audio Guide and Before / after blocks into media records (MD-303).
// Run by U-MD6 (then & now) and U-MD7 (audio), never before: this round has its dry run (Plan) only.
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
    // A place's audio_guide and before_after blocks hold media the records will own (as WorldDocumentMove moved world.json's rules):
    //   - an audio_guide's clip → an audio record, its captions file as the record's transcript;
    //   - a before_after's after → a picture record; its before → a picture record whose then_now.now is the after's;
    //   - the place's media.items = its set in the card's shown order (CardMediaFilesRule), each by its record's id.
    // A file that already has a record keeps it (a before's record gains its then_now). Plan reads and writes nothing; Apply writes the
    // plan into the Editor's documents (one Undo step, Save keeps it), and only the block that changes the view calls it.
    public static class MediaRecordsMove
    {
        // One place's move: the records made or changed, and its new list
        public sealed class PlacePlan
        {
            public POIData Place;
            public readonly List<MediaRecord> Added = new List<MediaRecord>();
            public readonly List<MediaRecord> Changed = new List<MediaRecord>();
            public readonly List<string> Items = new List<string>();
            // What the move says about a 360's Start Heading, in words (the place's name, never an id)
            public readonly List<string> Lines = new List<string>();
        }

        // The move, read only: every place with an Audio Guide or a Before / after block, in the wall's order. The records handed back
        // are copies (a changed record is a changed copy): the documents are never touched
        public static List<PlacePlan> Plan(WallDocumentSet documents)
        {
            var plans = new List<PlacePlan>();
            var config = documents?.Config;
            if (config?.pois == null) return plans;
            var media = documents.Items(WallRegistrations.Media);
            // - the records as the move would leave them (copies), so a later place sees an earlier place's new ids
            var work = media.Where(r => r != null).Select(Copy).ToList();
            foreach (var place in config.pois)
            {
                if (place?.card?.blocks == null) continue;
                var plan = new PlacePlan { Place = place };
                foreach (var block in place.card.blocks)
                {
                    if (block == null) continue;
                    if (block.kind == BuiltInBlocks.AudioGuideKind)
                    {
                        string clip = Asset(block, BuiltInBlocks.AudioGuideClipField);
                        if (clip == "") continue;
                        var r = Record(work, plan, place.id, clip, MediaRecordKinds.Audio, media);
                        string captions = Asset(block, BuiltInBlocks.AudioGuideCaptionsField);
                        if (captions != "" && string.IsNullOrEmpty(r.transcript)) { r.transcript = captions; Mark(plan, r, media); }
                    }
                    else if (block.kind == BuiltInBlocks.BeforeAfterKind)
                    {
                        string before = Asset(block, BuiltInBlocks.BeforeAfterBeforeField), after = Asset(block, BuiltInBlocks.BeforeAfterAfterField);
                        if (before == "" || after == "") continue;
                        var now = Record(work, plan, place.id, after, MediaRecordKinds.Picture, media);
                        var then = Record(work, plan, place.id, before, MediaRecordKinds.Picture, media);
                        then.then_now ??= new MediaThenNow();
                        if (then.then_now.now != now.id) { then.then_now.now = now.id; Mark(plan, then, media); }
                    }
                    else if (block.kind == BuiltInBlocks.Panorama360Kind)
                    {
                        // - an authored Start Heading (the field is on the block, 0 included) becomes the record's entry view (MD-350, 468)
                        string file = Asset(block, BuiltInBlocks.Panorama360PanoramaField);
                        var heading = block.fields?.Find(x => x != null && x.key == BuiltInBlocks.Panorama360StartHeadingField);
                        if (file == "" || heading == null) continue;
                        bool existed = RegionLookupRule.RecordOf(work, file) != null;
                        var r = Record(work, plan, place.id, file, MediaRecordKinds.Panorama, media);
                        r.panorama ??= new MediaPanorama();
                        if (MediaViewRule.IsSet(r.panorama.entry_view)) continue;
                        r.panorama.entry_view = new MediaView { has_view = true, yaw = Mathf.Repeat(heading.number, 360f) };
                        Mark(plan, r, media);
                        plan.Lines.Add(PlaceText.EditorName(place) + " · 360 view: entry view yaw " + Mathf.Round(r.panorama.entry_view.yaw * 10f) / 10f
                            + (existed ? " (its record)" : " (new record)"));
                    }
                }
                if (plan.Added.Count == 0 && plan.Changed.Count == 0) continue;
                foreach (var f in CardMediaFilesRule.Files(place, config.card_settings, BlockRegistry.Shared))
                {
                    var r = RegionLookupRule.RecordOf(work, f.File);
                    if (r != null && !plan.Items.Contains(r.id)) plan.Items.Add(r.id);
                }
                plans.Add(plan);
            }
            return plans;
        }

        // Write a plan into the documents: the new records join the wall's, the changed ones replace theirs, each place gets its list.
        // Never called in U-MD1b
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
                plan.Place.media ??= new PlaceMediaSet();
                plan.Place.media.items = plan.Items.ToList();
            }
        }

        // The file's record in the work list, made (and listed as added) when it has none
        private static MediaRecord Record(List<MediaRecord> work, PlacePlan plan, string place, string file, string kind, List<MediaRecord> media)
        {
            var r = RegionLookupRule.RecordOf(work, file);
            if (r != null) return r;
            r = new MediaRecord { id = RegionLookupRule.NewRecordId(work, place), kind = kind, file = RegionLookupRule.Key(file) };
            work.Add(r);
            plan.Added.Add(r);
            return r;
        }

        // A record the wall already had, changed by the move
        private static void Mark(PlacePlan plan, MediaRecord r, List<MediaRecord> media)
        {
            if (plan.Added.Contains(r) || plan.Changed.Contains(r)) return;
            if (media.Any(m => m != null && m.id == r.id)) plan.Changed.Add(r);
        }

        // A field's file: its own, else its first language's
        private static string Asset(BlockInstanceData block, string key)
        {
            var f = block.fields?.Find(x => x != null && x.key == key);
            if (f == null) return "";
            string own = (f.asset ?? "").Trim();
            if (own != "") return own;
            return (f.asset_by_language ?? new List<ScopeCell>()).Select(c => (c?.value ?? "").Trim()).FirstOrDefault(v => v != "") ?? "";
        }

        private static MediaRecord Copy(MediaRecord r) => UnityEngine.JsonUtility.FromJson<MediaRecord>(UnityEngine.JsonUtility.ToJson(r));
    }
}
