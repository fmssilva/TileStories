using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // One media record (the Lab's core/media.js D.media[] record; _4.11 section 3 MediaRecord; media.schema.json MediaRecord;
    // EditorIndex library.all-media.each-record, 5.1 All media): one record per file or component the wall uses, and the one place a
    // file name is written. Every use names it by "media:<id>" (a field of one kind by its bare id) and reads it through MediaRefRule.
    // SERVICES-OWNED (README question 4 of the first part, decided): the media rules (MediaLabelRule, MediaCreditRule, MediaReadyRule,
    // MediaLadderRule) and the voice and music runners read it, so it lives in TileStories.Services; the Data document
    // media/<home>.json (MediaDocument) holds a list of it. Field names are the JSON's (JsonUtility reads by name).
    // Left out on purpose (their readers are views, the bake or the Editor, not rules): `files` (per target), `format` (a video's codec,
    // frames, loop), `lods`, the fits' cover patch and origin. They join when their readers land (PORT_MAP section 13).
    [Serializable]
    public class MediaRecord
    {
        // A lowercase slug, unique in the wall
        public string id = "";
        // What it is: MediaVocabulary.Kinds ("picture", "video", "layers", "sprite", "model", "panorama", "voice", "music", "sound",
        // "text", "stand", "scene", "map")
        public string kind = "";
        // The Editor's name for it (never the visitor's words: those are caption and credit)
        public string name = "";
        // Its file, relative to Content/Media/<home>/; "" for a record drawn by code (a scene, a baked map layer)
        public string file = "";
        // Bytes (the pack meter)
        public long size;
        // What it does on the wall: MediaVocabulary.Roles ("" none, "living", "repaint", "cover", "cutout", "mask", "layer", "bed",
        // "oneshot", "keyframe", "golden", "effect", "panel", "oldmap"). Where a record is used (a card's hero, a Before and After's
        // Before or After) is the use's field, not the record's role (MediaVocabulary.UseFields)
        public string role = "";
        // Where it comes from
        public MediaProvenance source = new MediaProvenance();
        // Its licence, as the Editor shows it ("Public domain", "CC BY 4.0")
        public string licence = "";
        // Its credit: the visitor's words in every language (Language cells, key "en"); empty = no credit line
        public List<ScopeCell> credit = new List<ScopeCell>();
        // The rights of its inputs: MediaVocabulary.Rights ("own", "pd", "open", "prototype", "partner", "unknown")
        public string input_rights = MediaVocabulary.RightsUnknown;
        // A picture's caption: the visitor's words in every language (the Media frame, the viewer, a gallery's Tell me more)
        public List<ScopeCell> caption = new List<ScopeCell>();
        // Its evidence and how sure we are: a record of the place, a photo, data, or a reconstruction (How we know)
        public MediaEvidence evidence = new MediaEvidence();
        // How it was made; its AI record is derived from it (MediaLabelRule.Ai), never typed
        public MediaMake make = new MediaMake();
        // How it fits the wall (a wall file: its box in the wall's units, frame 0, the feather, the grout, the palette)
        public MediaFits fits = new MediaFits();
        // It moves by itself (a video, a model with a clip, a sprite cycle, a scene)
        public bool moves;
        // Its still (a record id, or "media:<id>"): what shows under Reduce Motion, while it loads, in a still capture
        public string still = "";
        // Its code twin ("look:<id>" or "scene:<id>.<part>"): what plays in place of the file (a weak phone, Calm, a Draft)
        public string fallback = "";
        // Its review state: MediaVocabulary.Review ("draft", "review", "approved"). A record with no state is a Draft (never ships)
        public string review = MediaVocabulary.Draft;
        // Its pack tier: MediaVocabulary.Tiers ("essential", "full", "showcase", "none" = in no pack: a stand-in, a source photo)
        public string tier = MediaVocabulary.TierFull;
        // A picture's focus point, 0-1 from the left and the top; empty = the centre
        public List<float> focus = new List<float>();
        // The year or span it shows ("1755", "c. 1700", "today"); "" = proposed from its texts (WallTime DepictsRule)
        public string depicts = "";
    }

    // Where a record comes from (the Lab's source {by, from, url})
    [Serializable]
    public class MediaProvenance
    {
        public string by = "";
        public string from = "";
        public string url = "";
    }

    // A record's evidence (the Lab's evidence {kind, sure, how}): "record" | "photo" | "data" | "reconstruction"; how sure: "high" |
    // "medium" | "low"; How we know: the visitor's words in every language
    [Serializable]
    public class MediaEvidence
    {
        public string kind = MediaVocabulary.EvidenceRecord;
        public string sure = "high";
        public List<ScopeCell> how = new List<ScopeCell>();
    }

    // How a record was made (the Lab's make). The bake keeps only `how` (media.schema.json x-author-only): tool, model, prompt and
    // when stay in the authored file for the Editor's AI record
    [Serializable]
    public class MediaMake
    {
        // MediaVocabulary.How: "upload" | "generate" | "blender" | "code" | "capture" | "stock" | "geo"
        public string how = "upload";
        public string tool = "";
        public string model = "";
        public string version = "";
        public string prompt = "";
        public string when = "";
        // The records it was made from ("media:<id>"): a record made from a prototype-only input is prototype-only too
        public List<string> inputs = new List<string>();
    }

    // How a wall file fits the wall (the Lab's fits)
    [Serializable]
    public class MediaFits
    {
        // The wall it was registered to
        public string wall = "";
        // Its box in the wall's units: x0, y0, x1, y1 (empty = none)
        public List<float> box = new List<float>();
        // Its frame 0 is the real wall (a living panel of the panel itself)
        public bool frame0;
        public float feather_cm;
        // The grout re-laid over it
        public bool grout;
        // Its palette locked to: "" | "panel"
        public string palette = "";
    }
}
