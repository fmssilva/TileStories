// Library > 5.1 All media (each record, its rows) and Places > 3.3.4 Media (a place's set)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // The media records' rows (MD-31, 302, 109, 142; DC-241):
    //   - 5.1 The records: every record of the wall, then every card media with no record yet (in memory, id ""), each a foldout
    //     collapsed to its name (else its file's name; never the id), its kind and its date. Its rows are the index's, drawn on the record
    //     (EditorPartContext.ForItem); a row shows only for the kinds it serves. A card media's record is written on its first edit:
    //     it gets its id (RegionLookupRule.NewRecordId) and joins the wall's records; an untouched one writes nothing.
    //   - 3.3.4 The place's media: the set PlaceMediaSource reads (its own list, else the card's media greyed «from the card»), each a
    //     link to its record in 5.1; MD-109's ranges warn (never block); «Make this order the place's own» writes media.items; Media
    //     blocks on the card (MD-142).
    // Model, 360 and animation fields stay read only until their editors (U-MD7, U-MD8, U-MD9); About is read only (the card's block
    // editor takes a place's blocks only). Words name things, never ids.
    public static class MediaRecordRows
    {
        public const string RecordsRow = "library.all-media.the-records";
        public const string RecordsPart = "ml:all";
        public const string RecordsNode = "5.1";
        private const string P = "library.all-media.";
        public const string PlaceSetRow = "places.a-poi.media.the-place-s-media", MakeOwnRow = "places.a-poi.media.make-own-order",
            MediaBlocksRow = "places.a-poi.media.media-blocks";

        // The question asked before «Make this order the place's own» drops ids that name no record
        [EditorQuestion] internal const string DropMissingQuestion = "media-drop-missing";

        // The declared word fields the rows edit (their cells)
        public static readonly ScopeField Alt = new ScopeField("MediaRecord.alt", ScopeKind.Words);
        public static readonly ScopeField Caption = new ScopeField("MediaRecord.caption", ScopeKind.Words);
        public static readonly ScopeField Credit = new ScopeField("MediaRecord.credit", ScopeKind.Words);

        // ---- 5.1: the records ----

        // A record's foldout key: its id, else its file (a card media with no record yet)
        public static string KeyOf(MediaRecord r) => !string.IsNullOrEmpty(r?.id) ? r.id : "file:" + RegionLookupRule.Key(r?.file);

        // The records 5.1 lists: the wall's, in their order, then each card media with no record (the first place that shows it), once
        public static List<(MediaRecord Record, string Place)> Listed(WallConfigData config, IReadOnlyList<MediaRecord> media)
        {
            var list = (media ?? new List<MediaRecord>()).Where(r => r != null).Select(r => (r, "")).ToList();
            var seen = new HashSet<string>(list.Select(x => RegionLookupRule.Key(x.r.file)));
            foreach (var poi in config?.pois ?? new List<POIData>())
            {
                if (poi == null) continue;
                foreach (var f in CardMediaFilesRule.Files(poi, config.card_settings, BlockRegistry.Shared))
                {
                    string key = RegionLookupRule.Key(f.File);
                    if (key == "" || !seen.Add(key)) continue;
                    list.Add((new MediaRecord { id = "", kind = f.Kind, file = key }, poi.id ?? ""));
                }
            }
            return list;
        }

        [EditorRow(RecordsRow)]
        private static void DrawRecords(EditorPartContext ctx, EditorIndex.Row row)
        {
            var docs = ctx.Documents;
            if (docs == null)
            {
                EditorRowDrawers.Passive(row, "No wall open");
                return;
            }
            var media = docs.Items(WallRegistrations.Media);
            var listed = Listed(docs.Config, media);
            if (listed.Count == 0)
            {
                EditorRowDrawers.Passive(row, "No media yet: a picture, video or sound in a place's card appears here");
                return;
            }
            var (_, node) = EditorIndex.Shared.Find("library.all-media");
            var time = new TimeRule(ctx.Record(WallTimeRegistrations.Time), DateTime.UtcNow.Year);
            foreach (var (r, place) in listed)
            {
                string key = KeyOf(r);
                if (!ctx.Foldout(key, MediaEditorWords.Heading(r, time))) continue;
                bool fresh = string.IsNullOrEmpty(r.id);
                string before = fresh ? JsonUtility.ToJson(r) : null;
                var item = ctx.ForItem(r);
                using (new EditorGUI.IndentLevelScope())
                    foreach (var child in row.Rows)
                    {
                        if (!Serves(child.Id, r)) continue;
                        if (child.Kind != EditorIndex.KindGroup) EditorRowDispatch.DrawOne(item, EditorIndex.Shared, node, child);
                        else if (ctx.Foldout(key + "/" + child.Id, child.Name))
                            using (new EditorGUI.IndentLevelScope())
                                foreach (var inner in child.Rows) EditorRowDispatch.DrawOne(item, EditorIndex.Shared, node, inner);
                    }
                // - the first edit of a card media: its record is written, with its id (DC-241); its foldout stays open under the id
                if (fresh && JsonUtility.ToJson(r) != before) Keep(media, r, place, key);
            }
        }

        // A card media's record joins the wall's records with a new id (its foldout state moves to the id)
        public static void Keep(List<MediaRecord> media, MediaRecord r, string place, string fileKey = null)
        {
            r.id = RegionLookupRule.NewRecordId(media, place);
            media.Add(r);
            if (fileKey != null && EditorPartContext.IsOpen(RecordsPart, fileKey)) EditorPartContext.SetOpen(RecordsPart, r.id, true);
        }

        // The rows a kind uses (the others never show on it)
        public static bool Serves(string rowId, MediaRecord r)
        {
            string kind = string.IsNullOrEmpty(r?.kind) ? MediaRecordKinds.Picture : r.kind;
            bool picture = kind == MediaRecordKinds.Picture, timed = kind == MediaRecordKinds.Video || kind == MediaRecordKinds.Audio;
            switch (rowId.StartsWith(P) ? rowId.Substring(P.Length) : rowId)
            {
                case "focus": case "now": case "details": return picture;
                case "chapters": case "transcript": case "length": return timed;
                case "image-of-the-audio": return kind == MediaRecordKinds.Audio;
                case "preview": return kind == MediaRecordKinds.Video;
                case "model": return kind == MediaRecordKinds.Model;
                case "panorama": return kind == MediaRecordKinds.Panorama;
                case "animation": return kind == MediaRecordKinds.Animation;
                default: return true;
            }
        }

        // Open one record in 5.1 (a link from a place's set): the part, its foldout, the node
        public static void Open(EditorPartContext ctx, MediaRecord r)
        {
            EditorPartContext.SetOpen(RecordsPart, null, true);
            EditorPartContext.SetOpen(RecordsPart, KeyOf(r), true);
            ctx.SelectNode(RecordsNode);
        }

        private static MediaRecord R(EditorPartContext ctx) => ctx.Item as MediaRecord;

        [EditorRow(P + "name")]
        private static void DrawName(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.name = POIEditorToolWindow.DrawTextField(row.Name, r.name ?? "", row.Help);
        }

        [EditorRow(P + "alt")] private static void DrawAlt(EditorPartContext c, EditorIndex.Row row) { if (R(c) is MediaRecord r) r.alt = EditorRowDrawers.WordCell(c, row.Name, r.alt, Alt, row.Help); }
        [EditorRow(P + "caption")] private static void DrawCaption(EditorPartContext c, EditorIndex.Row row) { if (R(c) is MediaRecord r) r.caption = EditorRowDrawers.WordCell(c, row.Name, r.caption, Caption, row.Help); }
        [EditorRow(P + "credit")] private static void DrawCredit(EditorPartContext c, EditorIndex.Row row) { if (R(c) is MediaRecord r) r.credit = EditorRowDrawers.WordCell(c, row.Name, r.credit, Credit, row.Help); }

        // x, y as fractions of the picture ("0.5, 0.4"); empty = its centre
        [EditorRow(P + "focus")]
        private static void DrawFocus(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            string now = FocusText(r.focus);
            string typed = POIEditorToolWindow.DrawTextField(row.Name, now, row.Help);
            if (typed != now) r.focus = ParseFocus(typed);
        }

        public static string FocusText(float[] focus) =>
            focus == null || focus.Length < 2 ? "" : N(focus[0]) + ", " + N(focus[1]);

        // Two numbers 0-1 (anything else: the centre, empty)
        public static float[] ParseFocus(string typed)
        {
            var parts = (typed ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 || !float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x)
                || !float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y)) return new float[0];
            return new[] { Mathf.Clamp01(x), Mathf.Clamp01(y) };
        }

        [EditorRow(P + "highlight")]
        private static void DrawHighlight(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (R(ctx) is MediaRecord r) r.highlight = POIEditorToolWindow.DrawToggleField(row.Name, r.highlight, row.Help);
        }

        // Then & now: the picture of today, another picture record by name, or the wall itself
        [EditorRow(P + "now")]
        private static void DrawNow(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            var media = ctx.Documents?.Items(WallRegistrations.Media) ?? new List<MediaRecord>();
            var others = media.Where(m => m != null && m != r && !string.IsNullOrEmpty(m.id) && (m.kind ?? MediaRecordKinds.Picture) == MediaRecordKinds.Picture).ToList();
            var keys = new List<string> { "wall" };
            keys.AddRange(others.Select(m => m.id));
            var names = new List<string> { "The wall today" };
            names.AddRange(others.Select(MediaEditorWords.Title));
            r.then_now ??= new MediaThenNow();
            r.then_now.now = POIEditorToolWindow.DrawReferencePopupField(row.Name, r.then_now.now ?? "", keys, names, true, row.Help) ?? "";
        }

        public static readonly string[] VerbKeys = { "", MediaWorldVerbs.Fit, MediaWorldVerbs.Float, MediaWorldVerbs.Pass, MediaWorldVerbs.Over };
        public static readonly string[] VerbWords = { "Not in the world", "Fits a place", "Floats", "Passes", "Over the wall" };

        [EditorRow(P + "in-the-world")]
        private static void DrawWorld(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.world ??= new MediaWorld();
            r.world.verb = POIEditorToolWindow.DrawPopupField(row.Name, r.world.verb ?? "", VerbKeys, VerbWords, row.Help);
        }

        // Where it was taken: latitude, longitude and the way it faces (the wall or a model spot read only, with the world's links)
        [EditorRow(P + "spot")]
        private static void DrawSpot(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.spot ??= new MediaSpot();
            string now = r.spot.lat == 0 && r.spot.lon == 0 ? "" : D(r.spot.lat) + ", " + D(r.spot.lon);
            string typed = POIEditorToolWindow.DrawTextField(row.Name, now, row.Help + " Latitude, longitude (38.7105, -9.1366); empty: not said.");
            if (typed != now)
            {
                var parts = typed.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2 && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double lat)
                    && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double lon)) { r.spot.lat = lat; r.spot.lon = lon; }
                else if (typed.Trim() == "") { r.spot.lat = 0; r.spot.lon = 0; }
            }
            if (now != "" || typed.Trim() != "")
                r.spot.facing_deg = Mathf.Clamp(POIEditorToolWindow.DrawIntField("Facing (deg)", (int)Math.Round(r.spot.facing_deg),
                    "The way the camera looked: 0 north, 90 east."), 0, 359);
        }

        [EditorRow(P + "chapters")]
        private static void DrawChapters(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            var ch = r.chapters ?? new List<MediaChapter>();
            EditorRowDrawers.Passive(row, ch.Count == 0 ? "None" : string.Join(" · ", ch.Where(c => c != null)
                .Select(c => AudioTimeRule.Format(c.at) + " " + WordAt.Author.Of(c.name))));
        }

        [EditorRow(P + "transcript")]
        private static void DrawTranscript(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (R(ctx) is MediaRecord r) r.transcript = POIEditorToolWindow.DrawTextField(row.Name, r.transcript ?? "", row.Help);
        }

        [EditorRow(P + "length")]
        private static void DrawLength(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            float now = POIEditorToolWindow.DrawScalarField(row.Name + " (s)", r.length, row.Help);
            if (!Mathf.Approximately(now, r.length)) r.length = Mathf.Max(0f, now);
        }

        public static readonly string[] AudioPictureKeys = { "", MediaAudioPictures.Effect, MediaAudioPictures.Image, MediaAudioPictures.Carousel, MediaAudioPictures.Video };
        public static readonly string[] AudioPictureWords = { "The kit's", "An effect", "A picture", "A carousel", "A video" };

        [EditorRow(P + "image-of-the-audio")]
        private static void DrawAudioPicture(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (R(ctx) is MediaRecord r)
                r.audio_picture = POIEditorToolWindow.DrawPopupField(row.Name, r.audio_picture ?? "", AudioPictureKeys, AudioPictureWords, row.Help);
        }

        // A video's preview: the stretch the gallery plays silently (seconds; 0-0 = none)
        [EditorRow(P + "preview")]
        private static void DrawPreview(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            r.preview ??= new MediaPreview();
            float from = POIEditorToolWindow.DrawScalarField(row.Name + " from (s)", r.preview.from, row.Help);
            float to = POIEditorToolWindow.DrawScalarField(row.Name + " to (s)", r.preview.to, "Where the silent stretch ends, in seconds (0: none).");
            if (!Mathf.Approximately(from, r.preview.from)) r.preview.from = Mathf.Max(0f, from);
            if (!Mathf.Approximately(to, r.preview.to)) r.preview.to = Mathf.Max(0f, to);
        }

        // About: read only here (its blocks are edited with the card's block editor when that editor takes a record's list)
        [EditorRow(P + "about")]
        private static void DrawAbout(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            var blocks = (r.about ?? new List<BlockInstanceData>()).Where(b => b != null).ToList();
            EditorRowDrawers.Passive(row, blocks.Count == 0 ? "None" : blocks.Count + " blocks: "
                + string.Join(", ", blocks.Select(b => EditorRowDrawers.NameOf(b.kind ?? ""))));
        }

        // Details: the region drawer (3.3.6's, unchanged) on the record's own picture
        [EditorRow(P + "details")]
        private static void DrawDetails(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            var media = ctx.Documents?.Items(WallRegistrations.Media);
            var settings = ctx.Documents?.Config?.card_settings;
            var picture = string.IsNullOrEmpty(r.file) ? null
                : POIEditorToolWindow.MediaAssetFor(r.file, settings?.media_resources_path, MediaKind.Image, settings?.default_media_library_resources_path) as Texture;
            int count = r.regions?.Count ?? 0;
            if (picture == null || media == null)
            {
                EditorRowDrawers.Passive(row, count + " details (the picture is not in this project)");
                return;
            }
            POIEditorToolWindow.DrawReadOnlyField(row.Name, count == 0 ? "None yet: drag a box on the picture" : count + " details", row.Help);
            RegionDrawer.Draw(new RegionDrawer.Host
            {
                Picture = picture,
                Key = RegionLookupRule.Key(r.file),
                Regions = r.regions,
                Add = rect =>
                {
                    r.regions ??= new List<MediaRegion>();
                    var region = new MediaRegion { id = RegionRectRule.NewId(r.regions.Select(x => x?.id)), rect = RegionRectRule.Stored(rect) };
                    r.regions.Add(region);
                    return region;
                },
                Languages = ctx.Languages ?? new List<string>(),
                CanPlay = false,
                Indent = EditorGUI.indentLevel * 15f,
                Nest = 16f,
            });
        }

        [EditorRow(P + "model")]
        private static void DrawModel(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            var m = r.model ?? new MediaModel();
            EditorRowDrawers.Passive(row, (m.parts?.Count ?? 0) + " parts · " + (m.points?.Count ?? 0) + " points"
                + (m.size_m > 0 ? " · " + N(m.size_m) + " m" : "") + "  (its editor comes with the 3D page, U-MD7)");
        }

        [EditorRow(P + "panorama")]
        private static void DrawPanorama(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            var p = r.panorama ?? new MediaPanorama();
            string group = WordAt.Author.Of(p.group);
            EditorRowDrawers.Passive(row, (group == "" ? "" : group + " · ") + (p.links?.Count ?? 0) + " ways on · " + (p.points?.Count ?? 0)
                + " points  (its editor comes with the 360 page, U-MD8)");
        }

        // The animation's look: this wall's Wall Life looks by name, its own marked (read only until Animate, U-MD9)
        [EditorRow(P + "effect-preset")]
        private static void DrawPreset(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            var looks = (ctx.Record(WallRegistrations.Life).looks ?? new List<EffectDefinition>()).Where(l => l != null).ToList();
            string preset = r.animation?.preset ?? "";
            EditorRowDrawers.Passive(row, looks.Count == 0 ? "This wall has no looks yet (Wall Life)"
                : string.Join(" · ", looks.Select(l => (string.IsNullOrEmpty(l.name) ? "A look" : l.name) + (l.id == preset ? " (its own)" : ""))));
        }

        [EditorRow(P + "new-look")]
        private static void DrawNewLook(EditorPartContext ctx, EditorIndex.Row row) => ActionRow(row.Name, row.Help, row.Help, false);

        // A button in the value column, its (i) in the column every row's sits in; true when pressed (or a test presses its label)
        public static bool ActionRow(string label, string tip, string help, bool enabled)
        {
            POIEditorToolWindow.DrawEditorRow(out float rowWidth, out _);
            bool press;
            using (new EditorGUILayout.HorizontalScope(GUILayout.Width(Mathf.Max(80f, rowWidth - 36f))))
            {
                EditorGUILayout.PrefixLabel(" ");
                using (new EditorGUI.DisabledScope(!enabled))
                    press = GUILayout.Button(new GUIContent(label, tip)) | (enabled && MediaKitRows.Pressed(label));
            }
            HelpInfoButton.Draw(label, help);
            POIEditorToolWindow.EditorRowEnd();
            return press;
        }

        // Every place whose set holds it and the wall's set, each a link
        [EditorRow(P + "used-in-n-places")]
        private static void DrawUses(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(R(ctx) is MediaRecord r)) return;
            var uses = UsesOf(ctx.Documents, r);
            POIEditorToolWindow.DrawReadOnlyField("Used in", uses.Count == 0 ? "No set yet" : uses.Count + (uses.Count == 1 ? " place" : " places"), row.Help);
            using (new EditorGUI.IndentLevelScope())
                foreach (var u in uses)
                    if (POIEditorToolWindow.DrawLinkField(u.Name, "Open " + u.Node + " >") || MediaKitRows.Pressed("Open: " + u.Name)) ctx.SelectNode(u.Node);
        }

        // The sets that hold a record: each place's (its own list or its card's media), then the wall's
        public static List<(string Name, string Node)> UsesOf(WallDocumentSet docs, MediaRecord r)
        {
            var uses = new List<(string Name, string Node)>();
            if (docs?.Config == null || r == null) return uses;
            var media = docs.Items(WallRegistrations.Media);
            string key = KeyOf(r);
            foreach (var poi in docs.Config.pois ?? new List<POIData>())
            {
                if (poi == null) continue;
                var set = PlaceMediaSource.Set(poi, media, CardMediaFilesRule.Files(poi, docs.Config.card_settings, BlockRegistry.Shared));
                if (set.Items.Any(x => KeyOf(x) == key || (string.IsNullOrEmpty(r.id) && RegionLookupRule.Key(x.file) == RegionLookupRule.Key(r.file))))
                    uses.Add((PlaceName(poi), "3.3"));
            }
            var kit = docs.Records.TryGetValue(MediaRegistrations.Kit.Id, out var held) ? held as MediaKitDocument : null;
            if (!string.IsNullOrEmpty(r.id) && (kit?.set?.items?.Contains(r.id) ?? false)) uses.Add(("The whole wall", "3.1.8"));
            return uses;
        }

        private static string PlaceName(POIData poi)
        {
            string name = PlaceText.Name(poi, WordAt.Author);
            return string.IsNullOrEmpty(name) ? "A place with no name" : name;
        }

        // ---- 3.3.4: a place's set ----

        private static IReadOnlyList<MediaFile> Files(EditorPartContext ctx, POIData poi) =>
            CardMediaFilesRule.Files(poi, ctx.Documents?.Config?.card_settings, BlockRegistry.Shared);

        [EditorRow(PlaceSetRow)]
        private static void DrawPlaceSet(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is POIData poi) || ctx.Documents == null)
            {
                EditorRowDrawers.Passive(row, "Each place's own: open a place in 3.3 A POI");
                return;
            }
            var media = ctx.Documents.Items(WallRegistrations.Media);
            var set = PlaceMediaSource.Set(poi, media, Files(ctx, poi));
            bool own = PlaceMediaSource.IsExplicit(poi);
            int n = set.Items.Count;
            POIEditorToolWindow.DrawReadOnlyField(row.Name, n == 0 ? "None: its card shows no media"
                : (own ? "Its own order" : "From the card") + " · " + n + " media", row.Help);
            using (new EditorGUI.IndentLevelScope())
                for (int i = 0; i < n; i++)
                {
                    var r = set.Items[i];
                    var tint = GUI.color;
                    if (!own) GUI.color = new Color(tint.r, tint.g, tint.b, tint.a * 0.55f);
                    bool go = POIEditorToolWindow.DrawLinkField("", (i + 1) + ".  " + MediaEditorWords.Title(r) + " · " + MediaEditorWords.Kind(MediaKindsRule.KindOf(r))
                        + "   Edit in 5.1 >", hideLabel: true);
                    GUI.color = tint;
                    if (go || MediaKitRows.Pressed("Edit: " + MediaEditorWords.Title(r))) Open(ctx, r);
                }
            int missing = PlaceMediaSource.Unknown(poi, media).Count;
            if (missing > 0)
                EditorGUILayout.HelpBox(missing + (missing == 1 ? " item of its list has" : " items of its list have") + " no record any more: "
                    + "the visitor never sees a gap; Make this order the place's own drops " + (missing == 1 ? "it." : "them."), MessageType.Warning);
            foreach (var limit in MediaKindsRule.Limits(set)) EditorGUILayout.HelpBox(MediaEditorWords.Limit(limit), MessageType.Warning);
        }

        [EditorRow(MakeOwnRow)]
        private static void DrawMakeOwn(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is POIData poi) || ctx.Documents == null) return;
            var media = ctx.Documents.Items(WallRegistrations.Media);
            var files = Files(ctx, poi);
            bool can = CanMakeOwn(poi, media, files);
            bool press = ActionRow(row.Name, can ? row.Help : "Already its own order", row.Help, can);
            if (press) MakeOwn(poi, media, files);
        }

        // There is something to write: a set from the card, or an own list with ids that name no record
        public static bool CanMakeOwn(POIData poi, IReadOnlyList<MediaRecord> media, IReadOnlyList<MediaFile> files) =>
            PlaceMediaSource.IsExplicit(poi) ? PlaceMediaSource.Unknown(poi, media).Count > 0
                : PlaceMediaSource.Set(poi, media, files).Items.Count > 0;

        // The set shown now becomes the place's own list (one Undo step: the window's draw pass); a card media with no record gets its
        // record. Dropping ids that name no record asks first. Returns whether it wrote
        public static bool MakeOwn(POIData poi, List<MediaRecord> media, IReadOnlyList<MediaFile> files)
        {
            int missing = PlaceMediaSource.Unknown(poi, media).Count;
            if (missing > 0 && EditorDecision.Ask(DropMissingQuestion, "Drop the missing items?",
                    "This place's list names " + missing + (missing == 1 ? " media that has" : " media that have") + " no record any more. "
                    + "Making this order its own drops " + (missing == 1 ? "it" : "them") + "; the records it shows stay as they are.",
                    "Drop " + missing + " missing") != DecisionAnswer.Confirm)
                return false;
            var set = PlaceMediaSource.Set(poi, media, files);
            var ids = new List<string>();
            foreach (var r in set.Items)
            {
                if (string.IsNullOrEmpty(r.id)) Keep(media, r, poi.id);
                ids.Add(r.id);
            }
            poi.media ??= new PlaceMediaSet();
            poi.media.items = ids;
            return true;
        }

        [EditorRow(MediaBlocksRow)]
        private static void DrawMediaBlocks(EditorPartContext ctx, EditorIndex.Row row)
        {
            if (!(ctx.Item is POIData poi)) return;
            poi.media ??= new PlaceMediaSet();
            poi.media.blocks = POIEditorToolWindow.DrawPopupField(row.Name, poi.media.blocks ?? "", row.Options.Select(o => o.Key).ToArray(),
                row.Options.Select(o => o.Name).ToArray(), row.Help);
        }

        private static string N(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);
        private static string D(double v) => v.ToString("0.#####", CultureInfo.InvariantCulture);
    }

    // Media's words in the Editor: a kind's name, a record's title (its name, else its file's; never the id), MD-109's warnings
    public static class MediaEditorWords
    {
        public static string Kind(string kind) => kind switch
        {
            MediaRecordKinds.Picture => "Photo",
            MediaKindsRule.ThenNow => "Then & now",
            MediaRecordKinds.Video => "Video",
            MediaRecordKinds.Audio => "Audio",
            MediaRecordKinds.Model => "3D model",
            MediaRecordKinds.Panorama => "360 view",
            MediaRecordKinds.Animation => "Animation",
            _ => EditorRowDrawers.NameOf(kind ?? ""),
        };

        public static string Plural(string kind) => kind switch
        {
            MediaRecordKinds.Picture => "photos",
            MediaKindsRule.ThenNow => "then & now pictures",
            MediaRecordKinds.Video => "videos",
            MediaRecordKinds.Audio => "audio clips",
            MediaRecordKinds.Model => "3D models",
            MediaRecordKinds.Panorama => "360 views",
            MediaRecordKinds.Animation => "animations",
            _ => EditorRowDrawers.NameOf(kind ?? "").ToLowerInvariant(),
        };

        // Its name, else its file's name ("paco_gallery_1"); never its id
        public static string Title(MediaRecord r)
        {
            if (r == null) return "";
            if (!string.IsNullOrWhiteSpace(r.name)) return r.name.Trim();
            string file = RegionLookupRule.Key(r.file);
            int slash = file.LastIndexOf('/');
            string name = slash >= 0 ? file.Substring(slash + 1) : file;
            int dot = name.LastIndexOf('.');
            name = dot > 0 ? name.Substring(0, dot) : name;
            return name == "" ? "A media with no file" : name;
        }

        // A record's foldout title: "paco_gallery_1 · Photo · 1755" (its date, own or proposed, when it has one)
        public static string Heading(MediaRecord r, TimeRule time)
        {
            string date = MediaWhenRule.Date(r, time);
            return Title(r) + " · " + Kind(MediaKindsRule.KindOf(r)) + (date == "" ? "" : " · " + date) + (string.IsNullOrEmpty(r?.id) ? " · from a card" : "");
        }

        // "Photos: 3 (a place reads best with at least 5)."
        public static string Limit((string Kind, int Count, int Min, int Max) l)
        {
            string plural = Plural(l.Kind);
            string head = plural == "" ? "" : char.ToUpperInvariant(plural[0]) + plural.Substring(1);
            return head + ": " + l.Count + " (a place reads best with " + (l.Count < l.Min ? "at least " + l.Min : "at most " + l.Max) + ").";
        }

        // MD-109's ranges in words: "photos 5-30, videos 0-3, ..."
        public static string Ranges() =>
            string.Join(", ", new[] { MediaRecordKinds.Picture, MediaRecordKinds.Video, MediaRecordKinds.Audio, MediaKindsRule.ThenNow,
                MediaRecordKinds.Animation, MediaRecordKinds.Model, MediaRecordKinds.Panorama }
                .Select(k => { var (min, max) = MediaKindsRule.Range(k); return Plural(k) + " " + min + "-" + max; })) + " (warnings, never blocking)";
    }
}
