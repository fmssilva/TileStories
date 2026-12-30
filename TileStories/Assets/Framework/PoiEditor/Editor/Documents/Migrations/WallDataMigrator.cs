using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // What a version step may need beyond its file: the wall's languages (wall.json's, read first) and the app's audiences
    // (app/profiles.json's when the wall has the file); each falls back to the framework's
    public sealed class MigrationContext
    {
        // The framework's languages and audiences (a fresh record's)
        public static IReadOnlyList<string> DefaultLanguages => WallLanguageRule.Codes(new WallLanguages());
        public static IReadOnlyList<string> DefaultAudiences => new ProfilesDefinition().audiences.Select(a => a.id).ToList();
        public static MigrationContext Default => new MigrationContext(null, null);

        public readonly IReadOnlyList<string> Languages;
        public readonly IReadOnlyList<string> Audiences;

        public MigrationContext(IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            Languages = languages != null && languages.Count > 0 ? languages : DefaultLanguages;
            Audiences = audiences != null && audiences.Count > 0 ? audiences : DefaultAudiences;
        }

        public MigrationContext WithLanguages(IReadOnlyList<string> languages) => new MigrationContext(languages, Audiences);
        public MigrationContext WithAudiences(IReadOnlyList<string> audiences) => new MigrationContext(Languages, audiences);

        // wall.json's language codes: `langs.list[].code` (version 2), else `languages` (version 1); none = the framework's
        public static IReadOnlyList<string> LanguagesOf(JsonObject wall)
        {
            var list = ((wall?.Get("langs") as JsonObject)?.Get("list") as JsonArray)?.Items
                .Select(i => ((i as JsonObject)?.Get("code") as JsonString)?.Value).ToList();
            list ??= (wall?.Get("languages") as JsonArray)?.Items.Select(i => (i as JsonString)?.Value).ToList();
            return list?.Where(c => !string.IsNullOrEmpty(c)).Distinct().ToList();
        }

        // app/profiles.json's audience ids, in order (none = the framework's)
        public static IReadOnlyList<string> AudiencesOf(JsonObject profiles) =>
            (profiles?.Get("audiences") as JsonArray)?.Items.Select(i => ((i as JsonObject)?.Get("id") as JsonString)?.Value)
                .Where(id => !string.IsNullOrEmpty(id)).ToList();
    }

    // One version step of a family: its file at vN -> the same file at vN+1
    public delegate JsonObject MigrationStep(JsonObject tree, string family, MigrationContext context);

    // The wall data files' version steps (`_6.3_M1_Data_Kit/undo_and_io.md` section 4), Editor only: a file older than its family's
    // current version runs its family's own steps in order, vN -> vN+1, over its tree. The runtime never migrates (the bake refuses
    // an old file). Each family has its own version (WallRegistrations.VersionOf, a record family's registration) and its own steps,
    // registered by (family, from version); a missing step refuses the file, naming the family. The steps work on JsonTree, the same
    // tree the split and the canonical writer use. M1's v1 -> v2 step (LocalizedListsToCells, its frozen fixtures) turns the card's
    // texts into word cells for place, card, card-library, terms and markers.
    public static class WallDataMigrator
    {
        // The registered steps, by (family id, the version they start from)
        public static readonly IReadOnlyDictionary<(string Family, int From), MigrationStep> Steps =
            new Dictionary<(string Family, int From), MigrationStep>
            {
                [("wall", 1)] = WallLanguagesToRecord.Apply,
                [("wall", 2)] = WallLabKeysRenamed.Apply,
                [("words", 1)] = WallWordsToCells.Apply,
                [(WallDataFileMap.PlaceFamily, 1)] = LocalizedListsToCells.Apply,
                [("card", 1)] = LocalizedListsToCells.Apply,
                [("card", 2)] = CardBarLooksDropped.Apply,
                [("card-library", 1)] = LocalizedListsToCells.Apply,
                [("terms", 1)] = LocalizedListsToCells.Apply,
                [("markers", 1)] = LocalizedListsToCells.Apply,
                [(WallDataFileMap.PlaceFamily, 2)] = PlainNamesToCells.Apply,
                [("markers", 2)] = PlainNamesToCells.Apply,
                [("markers", 3)] = SymbolPathsDropped.Apply,
                [("time", 1)] = TimeNamesToWords.Apply,
                [("guide", 1)] = GuideVoiceNeverTheDevice.Apply,
                [("app.design", 1)] = DesignStyleToTheme.Apply,
            };

        // A file of the family from its version up to the family's
        public static JsonObject Migrate(JsonObject tree, WallDocumentFamily family, int from, MigrationContext context = null,
            IReadOnlyDictionary<(string Family, int From), MigrationStep> steps = null) =>
            Migrate(tree, family.Id, from, family.Version, context, steps);

        // Run the family's steps from -> to over one file (the registered ones, or a test's); throws InvalidOperationException naming
        // the family when a step is missing
        public static JsonObject Migrate(JsonObject tree, string family, int from, int to, MigrationContext context = null,
            IReadOnlyDictionary<(string Family, int From), MigrationStep> steps = null)
        {
            steps ??= Steps;
            context ??= MigrationContext.Default;
            var doc = tree;
            for (int v = from; v < to; v++)
            {
                if (!steps.TryGetValue((family, v), out var step))
                    throw new InvalidOperationException("no migration step from version " + v + " for " + family);
                doc = step(doc, family, context);
                doc.Set("version", new JsonNumber((v + 1).ToString(CultureInfo.InvariantCulture)));
            }
            return doc;
        }
    }

    // wall 1 -> 2: the wall's languages become their record (8.1, WallLanguages): `languages: [codes]` -> `langs: {list: [{code,
    // name}]}` in its place, each name the language's own (LanguageNames; "" for a code the list lacks); a file with no `languages`
    // gets no `langs` (the framework's two)
    public static class WallLanguagesToRecord
    {
        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            var output = new JsonObject();
            foreach (var member in doc.Members)
            {
                if (member.Key != "languages" || !(member.Value is JsonArray codes)) { output.Set(member.Key, member.Value); continue; }
                var list = new JsonArray();
                foreach (string code in codes.Items.Select(i => (i as JsonString)?.Value?.Trim()).Where(c => !string.IsNullOrEmpty(c)).Distinct())
                {
                    var language = new JsonObject();
                    language.Set("code", new JsonString(code));
                    language.Set("name", new JsonString(LanguageNames.Of(code)));
                    list.Items.Add(language);
                }
                var langs = new JsonObject();
                langs.Set("list", list);
                output.Set("langs", langs);
            }
            return output;
        }
    }

    // wall 2 -> 3: the wall's languages moved in the model only (card_settings.langs -> WallConfigData.langs; the file key `langs`
    // stays), and two Lab-shaped keys take the data's names at any depth: an on-wall cue `"tour_step"` -> `"step"`, a spot's `standM`
    // -> `stand_m` (its default reach). Every other member is kept as it is, in its place
    public static class WallLabKeysRenamed
    {
        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context) => (JsonObject)Walk(doc);

        // A node with the two renames applied below it
        private static JsonNode Walk(JsonNode node)
        {
            if (node is JsonArray list)
            {
                var walked = new JsonArray();
                walked.Items.AddRange(list.Items.Select(Walk));
                return walked;
            }
            if (!(node is JsonObject o)) return node;
            var output = new JsonObject();
            foreach (var member in o.Members)
            {
                if (member.Key == "cue" && member.Value is JsonString cue && cue.Value == "tour_step") output.Set("cue", new JsonString("step"));
                else output.Set(member.Key == "standM" ? "stand_m" : member.Key, Walk(member.Value));
            }
            return output;
        }
    }

    // words 1 -> 2: the wall's own wording becomes word entries (WordEntry): each `{key, text: [{lang, value}]}` of `strings` ->
    // `{key, cells: [{key: lang, value}]}`, in the list's order; an empty value writes no cell
    public static class WallWordsToCells
    {
        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            var output = new JsonObject();
            foreach (var member in doc.Members)
            {
                if (member.Key != "strings" || !(member.Value is JsonArray rows)) { output.Set(member.Key, member.Value); continue; }
                var words = new JsonArray();
                foreach (var row in rows.Items.OfType<JsonObject>())
                {
                    var word = new JsonObject();
                    foreach (var field in row.Members)
                    {
                        if (field.Key != "text" || !(field.Value is JsonArray texts)) { word.Set(field.Key, field.Value); continue; }
                        var cells = new JsonArray();
                        foreach (var text in texts.Items.OfType<JsonObject>())
                        {
                            string lang = (text.Get("lang") as JsonString)?.Value ?? "", value = (text.Get("value") as JsonString)?.Value ?? "";
                            if (lang == "" || value.Trim() == "") continue;
                            var cell = new JsonObject();
                            cell.Set("key", new JsonString(lang));
                            cell.Set("value", new JsonString(value));
                            cells.Items.Add(cell);
                        }
                        word.Set("cells", cells);
                    }
                    words.Items.Add(word);
                }
                output.Set("strings", words);
            }
            return output;
        }
    }

    // markers 3 -> 4: the symbol libraries left Resources (Content/Symbols, found by Addressables address): the two Resources paths go,
    // every other member as it was, in its place
    public static class SymbolPathsDropped
    {
        private static readonly string[] Dropped = { "marker_icon_library_resources_path", "label_font_library_resources_path" };

        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            var output = new JsonObject();
            foreach (var member in doc.Members)
                if (!Dropped.Contains(member.Key)) output.Set(member.Key, member.Value);
            return output;
        }
    }

    // place 2 -> 3 and markers 2 -> 3: the plain names become cells, one per wall language holding the text it showed (the author
    // fills the rest): a place's `name` and `summary`; a category's, badge's and outline level's `label` (a category's
    // `label_by_language` cells win for their language and the key goes). A blank text writes no key (a fresh word writes nothing).
    // Every other member is kept as it is, in its place.
    public static class PlainNamesToCells
    {
        // markers.json's lists whose rows' `label` becomes cells
        private static readonly string[] LabelLists = { "category_styles", "badge_categories", "outline_levels" };

        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            context ??= MigrationContext.Default;
            if (family == WallDataFileMap.PlaceFamily) return Names(doc, new[] { "name", "summary" }, context.Languages, null);
            var output = new JsonObject();
            foreach (var member in doc.Members)
            {
                if (!LabelLists.Contains(member.Key) || !(member.Value is JsonArray rows)) { output.Set(member.Key, member.Value); continue; }
                var walked = new JsonArray();
                walked.Items.AddRange(rows.Items.Select(row => row is JsonObject o ? Names(o, new[] { "label" }, context.Languages, "label_by_language") : row));
                output.Set(member.Key, walked);
            }
            return output;
        }

        // One record with its plain-string fields turned into cells; `own` (a per-language cell list) folded into the first field
        private static JsonObject Names(JsonObject record, string[] fields, IReadOnlyList<string> languages, string own)
        {
            var ownCells = own == null ? null : record.Get(own) as JsonArray;
            var output = new JsonObject();
            foreach (var member in record.Members)
            {
                if (member.Key == own) continue;
                if (!fields.Contains(member.Key) || !(member.Value is JsonString text)) { output.Set(member.Key, member.Value); continue; }
                var cells = new JsonArray();
                foreach (string lang in languages)
                {
                    string value = OwnValue(member.Key == fields[0] ? ownCells : null, lang) ?? text.Value ?? "";
                    if (value.Trim() == "") continue;
                    var cell = new JsonObject();
                    cell.Set("key", new JsonString(lang));
                    cell.Set("value", new JsonString(value));
                    cells.Items.Add(cell);
                }
                if (cells.Items.Count > 0) output.Set(member.Key, cells);
            }
            return output;
        }

        // A per-language list's own value for a language (a cell with words), else null
        private static string OwnValue(JsonArray cells, string lang)
        {
            if (cells == null) return null;
            foreach (var c in cells.Items.OfType<JsonObject>())
                if ((c.Get("key") as JsonString)?.Value == lang && c.Get("value") is JsonString v && v.Value.Trim() != "") return v.Value;
            return null;
        }
    }

    // v1 -> v2: every localized list [{lang, value}] becomes cells (Lab src/core/scope.js): content words one cell per Language x
    // Audience ("en|fun"), each audience given the value it showed; Language-only lists one cell per language ("en"). The cells follow
    // the wall's languages, then any other language in the list (sorted); an empty value writes no cell. Plain-string names and
    // summaries stay plain; the design cells (Style x Mode) are a later step.
    public static class LocalizedListsToCells
    {
        // (record type, field) -> true for content words (Language x Audience), false for Language-only lists
        private static readonly Dictionary<(Type, string), bool> CellFields = new Dictionary<(Type, string), bool>
        {
            [(typeof(BlockFieldValue), "text")] = true,
            [(typeof(BlockItemFieldValue), "text")] = true,
            [(typeof(GlossaryEntry), "definition")] = true,
            [(typeof(CardNavBarItem), "label")] = true,
            [(typeof(BlockFieldValue), "asset_by_language")] = false,
            [(typeof(BlockItemFieldValue), "asset_by_language")] = false,
            [(typeof(CategoryStyleEntry), "label_by_language")] = false,
        };

        // One file of the family at v1 -> the same file at v2 (a MigrationStep)
        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            context ??= MigrationContext.Default;
            var languages = context.Languages;
            var audiences = context.Audiences;
            var row = WallDataFileMap.NodeFiles.FirstOrDefault(f => f.Family == family);
            var output = new JsonObject();
            foreach (var member in doc.Members)
            {
                Type type = null;
                if (family == WallDataFileMap.PlaceFamily) type = CanonicalJsonWriter.SerializedField(typeof(POIData), member.Key)?.FieldType;
                else if (row != null)
                {
                    var key = row.Keys.FirstOrDefault(k => k.FileKey == member.Key);
                    if (key.FileKey != null) type = CanonicalJsonWriter.PathType(typeof(WallConfigData), key.ModelPath);
                }
                output.Set(member.Key, type == null ? member.Value : Walk(member.Value, type, languages, audiences));
            }
            output.Set("version", new JsonNumber("2"));
            return output;
        }

        // A value of the given model type, its localized lists turned into cells at any depth
        private static JsonNode Walk(JsonNode value, Type type, IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            var element = CanonicalJsonWriter.ElementType(type);
            if (value is JsonArray list && element != null)
            {
                var walked = new JsonArray();
                walked.Items.AddRange(list.Items.Select(x => Walk(x, element, languages, audiences)));
                return walked;
            }
            if (!(value is JsonObject o)) return value;
            var output = new JsonObject();
            foreach (var member in o.Members)
            {
                // - its own table first: a v1 list the model has since folded into another field (label_by_language) still becomes cells
                if (CellFields.TryGetValue((type, member.Key), out bool words) && member.Value is JsonArray entries)
                {
                    output.Set(member.Key, Cells(entries, words, languages, audiences));
                    continue;
                }
                var field = CanonicalJsonWriter.SerializedField(type, member.Key);
                output.Set(member.Key, field == null ? member.Value : Walk(member.Value, field.FieldType, languages, audiences));
            }
            return output;
        }

        // One localized list -> its cells
        private static JsonArray Cells(JsonArray entries, bool words, IReadOnlyList<string> languages, IReadOnlyList<string> audiences)
        {
            string LangOf(JsonNode e) => ((e as JsonObject)?.Get("lang") as JsonString)?.Value ?? "";
            string ValueOf(JsonNode e) => ((e as JsonObject)?.Get("value") as JsonString)?.Value ?? "";
            var order = languages.Concat(entries.Items.Select(LangOf).Distinct().Where(l => !languages.Contains(l))
                .OrderBy(l => l, StringComparer.Ordinal)).ToList();
            var cells = new JsonArray();
            foreach (string lang in order)
                foreach (var entry in entries.Items.Where(e => LangOf(e) == lang && ValueOf(e).Length > 0))
                {
                    if (!words) { cells.Items.Add(Cell(lang, ValueOf(entry))); continue; }
                    foreach (string audience in audiences) cells.Items.Add(Cell(lang + "|" + audience, ValueOf(entry)));
                }
            return cells;
        }

        private static JsonObject Cell(string key, string value)
        {
            var cell = new JsonObject();
            cell.Set("key", new JsonString(key));
            cell.Set("value", new JsonString(value));
            return cell;
        }
    }

    // guide 1 -> 2: never the device's voice (_6.0 section 9). voice.device (the phone's voice per language) goes; voice.set "device"
    // goes (the default set speaks); A line with no recording "silent" becomes "captions" (the words alone) and "device" becomes
    // "voice" (live, then the words alone); the live voice is always Azure: live.provider and live.model go, and live.ids go with an
    // ElevenLabs provider (its ids are no Azure voices). Every other member is kept as it is, in its place.
    // app.design 1 -> 2: the visitor's Style dimension is the Theme (V7a item 9; Premium and Playful each wear a style of the catalogue).
    // `theme.style` (the start pick) becomes `theme.theme`; every knob cell's key `style:<theme>|...` becomes `theme:<theme>|...`. The
    // options keep their keys (premium, playful); every other member is kept as it is, in its place.
    public static class DesignStyleToTheme
    {
        public const string OldDimension = "style:", Dimension = "theme:";

        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            if (!(doc.Get("theme") is JsonObject theme)) return doc;
            if (theme.Has("style"))
            {
                var kept = new JsonObject();
                foreach (var m in theme.Members) kept.Set(m.Key == "style" ? "theme" : m.Key, m.Value);
                foreach (var key in theme.Keys.ToList()) theme.Remove(key);
                foreach (var m in kept.Members) theme.Set(m.Key, m.Value);
            }
            foreach (var knob in ((theme.Get("knobs") as JsonArray)?.Items ?? new List<JsonNode>()).OfType<JsonObject>())
                foreach (var cell in ((knob.Get("cells") as JsonArray)?.Items ?? new List<JsonNode>()).OfType<JsonObject>())
                    if (cell.Get("key") is JsonString k && k.Value.StartsWith(OldDimension))
                        cell.Set("key", new JsonString(Dimension + k.Value.Substring(OldDimension.Length)));
            return doc;
        }
    }

    // card 2 -> 3: the card's bar wears the kit's look (U-KIT-ONE-LOOK: clients pass data only; the bar = the App tab's TsNavBar, the
    // raised disc and sinking bar, at the foot). Its nine look keys go from navigation.bar; every other member is kept as it is, in its place.
    public static class CardBarLooksDropped
    {
        public static readonly string[] Dropped =
            { "position", "shape", "fill", "indicator", "chosen_icon", "labels", "icon_color", "selected_color", "bold_selected" };

        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            if ((doc.Get("navigation") as JsonObject)?.Get("bar") is JsonObject bar)
                foreach (string key in Dropped) bar.Remove(key);
            return doc;
        }
    }

    public static class GuideVoiceNeverTheDevice
    {
        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            if (!(doc.Get("voice") is JsonObject voice)) return doc;
            voice.Remove("device");
            if ((voice.Get("set") as JsonString)?.Value == "device") voice.Remove("set");
            string noRec = (voice.Get("no_rec") as JsonString)?.Value;
            if (noRec == "silent") voice.Set("no_rec", new JsonString("captions"));
            else if (noRec == "device") voice.Set("no_rec", new JsonString("voice"));
            if (voice.Get("live") is JsonObject live)
            {
                if ((live.Get("provider") as JsonString)?.Value == "eleven") live.Remove("ids");
                live.Remove("provider");
                live.Remove("model");
            }
            return doc;
        }
    }

    // time 1 -> 2: a name becomes one word with cells by language and audience. A stop's, a highlight's and a zoom stop's `name` and
    // `fun` (two lists of language cells) become one `name`: for each language, each audience's cell holds the name, the Fun cell
    // Fun's own words where they were written (an empty value writes no cell); `fun` goes. The Day axis's stops gain their sun's
    // phase (`sun`) from the Lab's stop ids (dawn, morning = day, dusk, night); a stop with another id gets none. The cells follow the
    // wall's languages, then any other language in the lists (sorted). Every other member is kept as it is, in its place.
    public static class TimeNamesToWords
    {
        // The Lab day's stop ids and the sun's phase each is
        private static readonly Dictionary<string, string> SunOfLabStop = new Dictionary<string, string>
        {
            ["dawn"] = TimeSunPhases.Dawn, ["morning"] = TimeSunPhases.Day, ["dusk"] = TimeSunPhases.Dusk, ["night"] = TimeSunPhases.Night,
        };

        public static JsonObject Apply(JsonObject doc, string family, MigrationContext context)
        {
            context ??= MigrationContext.Default;
            var output = new JsonObject();
            foreach (var member in doc.Members)
                output.Set(member.Key, member.Key == "axes" && member.Value is JsonArray axes ? Each(axes, a => Axis(a, context)) : member.Value);
            return output;
        }

        private static JsonObject Axis(JsonObject axis, MigrationContext context)
        {
            bool day = (axis.Get("kind") as JsonString)?.Value == TimeAxisKinds.Day;
            var output = new JsonObject();
            foreach (var member in axis.Members)
            {
                if (member.Key == "stops" && member.Value is JsonArray stops)
                    output.Set(member.Key, Each(stops, st => Sun(Named(st, context), day)));
                else if (member.Key == "highlights" && member.Value is JsonArray highlights)
                    output.Set(member.Key, Each(highlights, h => Highlight(h, context)));
                else output.Set(member.Key, member.Value);
            }
            return output;
        }

        private static JsonObject Highlight(JsonObject highlight, MigrationContext context)
        {
            var named = Named(highlight, context);
            if (!(named.Get("zoom") is JsonObject zoom) || !(zoom.Get("stops") is JsonArray stops)) return named;
            var z = new JsonObject();
            foreach (var member in zoom.Members) z.Set(member.Key, member.Key == "stops" ? Each(stops, st => Named(st, context)) : member.Value);
            named.Set("zoom", z);
            return named;
        }

        // A record with its name and Fun's words as one name; `fun` goes
        private static JsonObject Named(JsonObject record, MigrationContext context)
        {
            var name = record.Get("name") as JsonArray;
            var fun = record.Get("fun") as JsonArray;
            var output = new JsonObject();
            foreach (var member in record.Members)
            {
                if (member.Key == "fun") continue;
                output.Set(member.Key, member.Key == "name" ? Cells(name, fun, context) : member.Value);
            }
            if (!record.Has("name") && fun != null) output.Set("name", Cells(null, fun, context));
            return output;
        }

        private static JsonArray Cells(JsonArray name, JsonArray fun, MigrationContext context)
        {
            var langs = Langs(name).Concat(Langs(fun)).Distinct().ToList();
            var order = context.Languages.Where(langs.Contains)
                .Concat(langs.Where(l => !context.Languages.Contains(l)).OrderBy(l => l, StringComparer.Ordinal)).ToList();
            var cells = new JsonArray();
            foreach (string lang in order)
                foreach (string audience in context.Audiences)
                {
                    string own = audience == TimeFixedRules.AudienceFun ? ValueOf(fun, lang) : "";
                    string value = own != "" ? own : ValueOf(name, lang);
                    if (value == "") continue;
                    var cell = new JsonObject();
                    cell.Set("key", new JsonString(lang + "|" + audience));
                    cell.Set("value", new JsonString(value));
                    cells.Items.Add(cell);
                }
            return cells;
        }

        // A Day stop's sun from its Lab id (a sun it has already is kept)
        private static JsonObject Sun(JsonObject stop, bool day)
        {
            if (!day || stop.Has("sun")) return stop;
            string id = (stop.Get("id") as JsonString)?.Value ?? "";
            if (SunOfLabStop.TryGetValue(id, out var phase)) stop.Set("sun", new JsonString(phase));
            return stop;
        }

        private static IEnumerable<string> Langs(JsonArray cells) =>
            cells == null ? Enumerable.Empty<string>() : cells.Items.OfType<JsonObject>().Select(c => (c.Get("key") as JsonString)?.Value ?? "")
                .Where(k => k != "");

        private static string ValueOf(JsonArray cells, string lang)
        {
            if (cells == null) return "";
            foreach (var c in cells.Items.OfType<JsonObject>())
                if ((c.Get("key") as JsonString)?.Value == lang && c.Get("value") is JsonString v && v.Value.Trim() != "") return v.Value;
            return "";
        }

        private static JsonArray Each(JsonArray list, Func<JsonObject, JsonObject> walk)
        {
            var output = new JsonArray();
            output.Items.AddRange(list.Items.Select(x => x is JsonObject o ? walk(o) : x));
            return output;
        }
    }
}
