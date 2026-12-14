// The one-time move of the card's Audio Guide and Before / after blocks into media records (MD-303).
// Each kind runs in the block that changes its view (MD-580): Before / after in U-MD6b, the Audio Guide in U-MD7b, the 360's heading in U-MD8b.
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
    //   - a 360's authored Start Heading → its record's entry view, and the field leaves the block (MD-494's exit, U-MD8b).
    // A file that already has a record keeps it (a before's record gains its then_now). The place's media.items is never written (MD-580):
    // its implicit set finds the new records by file, and a list of only the recorded files would drop the card's other pictures; the
    // one place change is a moved Start Heading's field, taken off its block. Plan reads and writes nothing; Apply writes the plan into
    // the documents handed in (the caller saves), for the kinds asked only.
    public static class MediaRecordsMove
    {
        // The kinds a run moves (each in its own block, MD-580)
        [System.Flags]
        public enum Moves { AudioGuide = 1, BeforeAfter = 2, StartHeading = 4, All = AudioGuide | BeforeAfter | StartHeading }

        // One place's move: the records made or changed
        public sealed class PlacePlan
        {
            public POIData Place;
            public readonly List<MediaRecord> Added = new List<MediaRecord>();
            public readonly List<MediaRecord> Changed = new List<MediaRecord>();
            // What the move does, in words (the place's name, never an id)
            public readonly List<string> Lines = new List<string>();
            // It filled in a record an earlier place of this run made (that place's Added holds the record)
            public bool Touched;
            // The panorama_360 blocks whose Start Heading leaves them on Apply (the documents' own blocks)
            public readonly List<BlockInstanceData> Headings = new List<BlockInstanceData>();
        }

        // The move, read only: every place with a block of the kinds asked, in the wall's order. The records handed back are copies (a
        // changed record is a changed copy): the documents are never touched
        public static List<PlacePlan> Plan(WallDocumentSet documents, Moves moves = Moves.All)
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
                    if (block.kind == BuiltInBlocks.AudioGuideKind && (moves & Moves.AudioGuide) != 0)
                    {
                        string clip = Asset(block, BuiltInBlocks.AudioGuideClipField);
                        if (clip == "") continue;
                        bool had = RegionLookupRule.RecordOf(work, clip) != null;
                        var r = Record(work, plan, place.id, clip, MediaRecordKinds.Audio, media);
                        string captions = Asset(block, BuiltInBlocks.AudioGuideCaptionsField);
                        if (captions != "" && string.IsNullOrEmpty(r.transcript)) { r.transcript = captions; Mark(plan, r, media); plan.Touched = true; }
                        // - the record's name is the block's English title (U-MD7b Q11): the item page's head and the Mini show it
                        string title = English(block, BuiltInBlocks.AudioGuideTitleField);
                        if (title != "" && string.IsNullOrEmpty(r.name)) { r.name = title; Mark(plan, r, media); plan.Touched = true; }
                        plan.Lines.Add(PlaceText.EditorName(place) + " \u00b7 Audio guide: " + r.file + (had ? " (its record)" : " (new record)")
                            + (r.transcript != "" ? ", transcript " + r.transcript : "") + (r.name != "" ? ", named \u00ab" + r.name + "\u00bb" : ""));
                    }
                    else if (block.kind == BuiltInBlocks.BeforeAfterKind && (moves & Moves.BeforeAfter) != 0)
                    {
                        string before = Asset(block, BuiltInBlocks.BeforeAfterBeforeField), after = Asset(block, BuiltInBlocks.BeforeAfterAfterField);
                        if (before == "" || after == "") continue;
                        bool hadThen = RegionLookupRule.RecordOf(work, before) != null;
                        var now = Record(work, plan, place.id, after, MediaRecordKinds.Picture, media);
                        var then = Record(work, plan, place.id, before, MediaRecordKinds.Picture, media);
                        then.then_now ??= new MediaThenNow();
                        if (then.then_now.now == now.id) continue;
                        then.then_now.now = now.id;
                        Mark(plan, then, media);
                        plan.Lines.Add(PlaceText.EditorName(place) + " \u00b7 Before / after: " + then.file + (hadThen ? " (its record)" : " (new record)")
                            + " now " + now.file);
                    }
                    else if (block.kind == BuiltInBlocks.Panorama360Kind && (moves & Moves.StartHeading) != 0)
                    {
                        // - an authored Start Heading (the field is on the block, 0 included) becomes the record's entry view (MD-350, 468)
                        string file = Asset(block, BuiltInBlocks.Panorama360PanoramaField);
                        var heading = block.fields?.Find(x => x != null && x.key == BuiltInBlocks.Panorama360StartHeadingField);
                        if (file == "" || heading == null) continue;
                        bool existed = RegionLookupRule.RecordOf(work, file) != null;
                        var r = Record(work, plan, place.id, file, MediaRecordKinds.Panorama, media);
                        r.panorama ??= new MediaPanorama();
                        plan.Headings.Add(block);
                        if (MediaViewRule.IsSet(r.panorama.entry_view))
                        {
                            plan.Lines.Add(PlaceText.EditorName(place) + " · 360 view: Start Heading leaves the block (its record's entry view stands)");
                            continue;
                        }
                        r.panorama.entry_view = new MediaView { has_view = true, yaw = Mathf.Repeat(heading.number, 360f) };
                        Mark(plan, r, media);
                        plan.Lines.Add(PlaceText.EditorName(place) + " · 360 view: entry view yaw " + Mathf.Round(r.panorama.entry_view.yaw * 10f) / 10f
                            + (existed ? " (its record)" : " (new record)"));
                    }
                }
                if (plan.Added.Count == 0 && plan.Changed.Count == 0 && !plan.Touched && plan.Headings.Count == 0) continue;
                plans.Add(plan);
            }
            return plans;
        }

        // Write a plan into the documents: the new records join the wall's, the changed ones replace theirs (the places are not touched)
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
                foreach (var block in plan.Headings) block.fields?.RemoveAll(f => f != null && f.key == BuiltInBlocks.Panorama360StartHeadingField);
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

        // A text field's English words ("" none): its "en" cell, else its first written one
        private static string English(BlockInstanceData block, string key)
        {
            var cells = block.fields?.Find(x => x != null && x.key == key)?.text ?? new List<ScopeCell>();
            var en = cells.FirstOrDefault(c => c != null && (c.key == "en" || (c.key ?? "").StartsWith("en|")) && !string.IsNullOrWhiteSpace(c.value));
            return (en ?? cells.FirstOrDefault(c => c != null && !string.IsNullOrWhiteSpace(c.value)))?.value?.Trim() ?? "";
        }

        private static MediaRecord Copy(MediaRecord r) => UnityEngine.JsonUtility.FromJson<MediaRecord>(UnityEngine.JsonUtility.ToJson(r));
    }
}
