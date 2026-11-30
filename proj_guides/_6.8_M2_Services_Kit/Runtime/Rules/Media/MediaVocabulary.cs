using System.Collections.Generic;

namespace TileStories.Services
{
    // The media records' fixed vocabularies (the Lab's core/media.js MEDIA_KINDS, MEDIA_ROLES, MEDIA_HOW, MEDIA_RIGHTS,
    // MEDIA_TWIN_KINDS, MEDIA_REVIEW, MEDIA_TIERS, MEDIA_SURE, MEDIA_FIELDS): each stored id with its Editor word (5.1's dropdowns).
    // The Editor's words are English, as every Editor row's; the visitor never sees these. Plain tables: no rule decides here.
    public static class MediaVocabulary
    {
        public const string Picture = "picture";
        public const string Video = "video";
        public const string Layers = "layers";
        public const string Sprite = "sprite";
        public const string Model = "model";
        public const string Scene = "scene";
        public const string Map = "map";

        public const string Draft = "draft";
        public const string InReview = "review";
        public const string Approved = "approved";

        public const string TierEssential = "essential";
        public const string TierFull = "full";
        public const string TierShowcase = "showcase";
        public const string TierNone = "none";

        public const string RightsUnknown = "unknown";
        public const string RightsPrototype = "prototype";
        public const string RightsPartner = "partner";

        public const string HowGenerate = "generate";

        public const string EvidenceRecord = "record";
        public const string EvidenceReconstruction = "reconstruction";

        public const string RolePanel = "panel";

        // What a record is (13 kinds; media.schema.json lacks "map", the baked map layers and static maps: PORT_MAP section 13)
        public static readonly IReadOnlyList<(string Id, string Word)> Kinds = new[]
        {
            (Picture, "Picture"), (Video, "Video"), (Map, "Map layer (baked)"), (Layers, "Depth layers"), (Sprite, "Sprite sheet"),
            (Model, "3D model"), ("panorama", "360 panorama"), ("voice", "Voice set"), ("music", "Music track"), ("sound", "Sound effect"),
            ("text", "Guide lines"), ("stand", "Camera stand-in"), (Scene, "Wall scene"),
        };

        // What a record does on the wall (EditorIndex library.all-media.its-role; "panel" a story's panel, the tile comic). "oldmap"
        // (an old plan draped, the Lab's tinoco_1650) is used by a Lab record but missing from MEDIA_ROLES: added here
        public static readonly IReadOnlyList<(string Id, string Word)> Roles = new[]
        {
            ("", "(none)"), ("living", "Living panel"), ("repaint", "Repaint"), ("cover", "Cover patch"), ("cutout", "Cut-out"),
            ("mask", "Mask"), ("layer", "Depth layers"), ("bed", "Sound bed"), ("oneshot", "One-shot"), ("keyframe", "Keyframe"),
            ("golden", "Golden frame"), ("effect", "A scene's effect clip"), (RolePanel, "A story's panel (the tile comic)"),
            ("oldmap", "An old plan, draped"),
        };

        // How a record was made: its AI record follows (MediaLabelRule.Ai)
        public static readonly IReadOnlyList<(string Id, string Word)> How = new[]
        {
            ("upload", "Upload"), (HowGenerate, "Generate (AI)"), ("blender", "Blender"), ("code", "Code"), ("capture", "Capture"),
            ("stock", "Stock"), ("geo", "Geo (baked from open map data)"),
        };

        // The rights of a record's inputs (unknown blocks a generator; prototype never ships)
        public static readonly IReadOnlyList<(string Id, string Word)> Rights = new[]
        {
            ("own", "Our own"), ("pd", "Public domain"), ("open", "An open licence (credited)"),
            (RightsPrototype, "An open licence, for the prototype only (credited)"), (RightsPartner, "A partner, with written leave"),
            (RightsUnknown, "Unknown"),
        };

        // The kinds that play on the wall in place of a code look: a moving file of these needs its code twin (the ladder's second rung)
        public static readonly IReadOnlyList<string> TwinKinds = new[] { Video, Layers, Sprite };

        // The review states, Draft > In review > Approved (media.schema.json lacks "review": PORT_MAP section 13)
        public static readonly IReadOnlyList<(string Id, string Word)> Review = new[]
        {
            (Draft, "Draft"), (InReview, "In review"), (Approved, "Approved"),
        };

        // The pack tiers ("none": in no pack, never a problem, never credited)
        public static readonly IReadOnlyList<(string Id, string Word)> Tiers = new[]
        {
            (TierEssential, "Essential"), (TierFull, "Full"), (TierShowcase, "Showcase"), (TierNone, "Not in a pack"),
        };

        public static readonly IReadOnlyList<(string Id, string Word)> Sure = new[] { ("high", "High"), ("medium", "Medium"), ("low", "Low") };

        // The fields of a use that name a record: where a record is used, never its role. "img" / "imgs" (a block's picture or
        // pictures, the card's hero), "before" / "after" (a Before and After block), "pic" / "pic2" (the Story block's), "model",
        // "pano", "still", "media" (an On-the-wall use's file)
        public static readonly IReadOnlyList<string> UseFields = new[] { "img", "imgs", "before", "after", "pic", "pic2", "model", "pano", "still", "media" };

        // A stored id's Editor word; an unknown id is itself, so the gap shows
        public static string WordOf(IReadOnlyList<(string Id, string Word)> table, string id)
        {
            foreach (var x in table)
                if (x.Id == id) return x.Word;
            return id ?? "";
        }
    }
}
