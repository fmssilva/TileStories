using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using TileStories.AppShell;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor
{
    // When the validator runs: at load and Save it never blocks; at build an error cancels the bake (and the build)
    public enum ValidationMoment { Load, Save, Build }

    // One finding: an error or a warning, about one file (or the wall), in words that name things, never ids
    public sealed class WallDataFinding
    {
        public readonly bool IsError;
        public readonly string File;
        public readonly string Message;

        public WallDataFinding(bool isError, string file, string message)
        {
            IsError = isError;
            File = file;
            Message = message;
        }

        public override string ToString() => (IsError ? "Error: " : "Warning: ") + File + ": " + Message;
    }

    // The wall data validator's first rules (`_6.3_M1_Data_Kit/undo_and_io.md` section 5), pure over a data folder:
    //   V1 shape: a known family at its own path, an integer version this Editor knows (at build: exactly the family's);
    //   V2 shape: no key outside the family (a stray or misspelt key; a record family: outside its record's fields): a warning at
    //      load and Save, an error at build;
    //   V3 identity: a place's id is its file name and a slug;
    //   V4 identity: place_order lists every place file exactly once, and nothing else;
    //   V5 identity: no file outside the registered families (WallDocumentFamilyRegistry.Unowned, the one "no family" check); no
    //      developer switch in any file;
    //   V6 references, V8 domain rules: today's seven checks (WallConfigChecks), at their own level (warnings);
    //   V7 words: every word cell's language is one of the wall's languages (a warning).
    //   then each record family's own rules (IWallDocumentRules, found by family id), on the whole document set.
    // Credits and licences are warnings when their rules come (they never block a build).
    public static class WallDataValidator
    {
        // Validate a data folder at the given moment (families and rules: the app's, or a test's)
        public static List<WallDataFinding> Run(string dataFolder, ValidationMoment moment, WallDocumentFamilyRegistry families = null,
            IEnumerable<IWallDocumentRules> rules = null)
        {
            families ??= AppDocumentFamilies.Build();
            var findings = new List<WallDataFinding>();
            if (!Directory.Exists(dataFolder))
            {
                findings.Add(new WallDataFinding(true, "Data", "the wall's data folder is missing"));
                return findings;
            }

            var keys = Directory.GetFiles(dataFolder, "*.json", SearchOption.AllDirectories)
                .Select(path => path.Substring(dataFolder.TrimEnd('/', '\\').Length + 1).Replace('\\', '/')).ToList();
            var unowned = WallDocumentFamilyRegistry.Unowned(families.All, keys);
            foreach (string key in unowned)
                findings.Add(new WallDataFinding(true, key, "this file is not one of the wall's data files (V5); move it out of Data/"));

            // - the config's files by key, and each record family's file
            var files = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
            var records = new SortedDictionary<string, JsonObject>(StringComparer.Ordinal);
            foreach (string key in keys.Except(unowned))
            {
                try
                {
                    var tree = (JsonObject)JsonTree.Parse(File.ReadAllText(Path.Combine(dataFolder, key)));
                    (families.FamilyOf(key).IsConfig ? files : records)[key] = tree;
                }
                catch (Exception e) when (e is FormatException || e is InvalidCastException)
                {
                    findings.Add(new WallDataFinding(true, key, "this file is not a JSON object (" + e.Message + ")"));
                }
            }

            foreach (var file in files) CheckFile(file.Key, file.Value, families.FamilyOf(file.Key), moment, findings);
            foreach (var file in records) CheckRecordFile(file.Key, file.Value, families.FamilyOf(file.Key), moment, findings);
            CheckPlaceOrder(files, findings);
            if (findings.Any(f => f.IsError)) return findings;

            WallConfigData config;
            try { config = WallDataFiles.Assemble(files); }
            catch (InvalidOperationException e)
            {
                findings.Add(new WallDataFinding(true, WallDataFileMap.WallFile, e.Message));
                return findings;
            }
            CheckLanguages(config, files, findings);
            CheckPlaceNames(config, findings);
            foreach (var issue in WallConfigChecks.All(config))
                findings.Add(new WallDataFinding(false, issue.subject, issue.problem + (string.IsNullOrEmpty(issue.fixHint) ? "" : " " + issue.fixHint)));

            var documents = new WallDocumentSet { Config = config };
            foreach (var file in records) documents.Read(families.FamilyOf(file.Key), file.Value.ToCompact());
            documents.FillMissing(families);
            foreach (var familyRules in rules ?? WallDocumentRules.All) familyRules.Validate(documents, moment, findings);
            return findings;
        }

        // The errors only (what cancels a build)
        public static List<WallDataFinding> Errors(IEnumerable<WallDataFinding> findings) => findings.Where(f => f.IsError).ToList();

        // V1 for one file of any family: its format is the family's id, its version a whole number the family knows
        private static void CheckHeader(string key, JsonObject doc, WallDocumentFamily family, ValidationMoment moment, List<WallDataFinding> findings)
        {
            string format = (doc.Get("format") as JsonString)?.Value;
            if (format != family.Id)
                findings.Add(new WallDataFinding(true, key, "its format is '" + format + "' but a file at this path holds '" + family.Id + "' (V1)"));
            var version = doc.Get("version") as JsonNumber;
            if (version == null || version.Value != Math.Floor(version.Value))
                findings.Add(new WallDataFinding(true, key, "it has no whole-number version (V1)"));
            else if (version.Value > family.Version)
                findings.Add(new WallDataFinding(true, key, "it was made by a newer Editor (version " + version.Text + ") (V1)"));
            else if (moment == ValidationMoment.Build && version.Value < family.Version)
                findings.Add(new WallDataFinding(true, key, "it is version " + version.Text + "; open the POI Editor and Save to migrate it (V1)"));
        }

        // V1 and V2 for a record family's file: its header, and no key outside its record's fields; V3 for an item of a folder of
        // records: its id is its file name and a slug
        private static void CheckRecordFile(string key, JsonObject doc, WallDocumentFamily family, ValidationMoment moment, List<WallDataFinding> findings)
        {
            CheckHeader(key, doc, family, moment, findings);
            if (family.IsRecordItems)
            {
                string fileId = family.ItemIdOf(key);
                if ((doc.Get("id") as JsonString)?.Value != fileId || !WallDataFiles.IsSlug(fileId))
                    findings.Add(new WallDataFinding(true, key, "an item's id must be its file name, in lower-case letters, digits and _ (V3)"));
            }
            var allowed = new HashSet<string>(JsonTree.HeaderKeys);
            foreach (string field in SerializedFieldNames(family.RecordType)) allowed.Add(field);
            foreach (string stray in doc.Keys.Where(k => !allowed.Contains(k)))
                findings.Add(new WallDataFinding(moment == ValidationMoment.Build, key, "the key '" + stray + "' is not part of this file (misspelt or left over) (V2)"));
        }

        // V1, V2, V3 and V5's switch rule for one file of the config's families
        private static void CheckFile(string key, JsonObject doc, WallDocumentFamily family, ValidationMoment moment, List<WallDataFinding> findings)
        {
            CheckHeader(key, doc, family, moment, findings);

            var allowed = new HashSet<string>(JsonTree.HeaderKeys);
            if (family.IsFolder)
            {
                string id = (doc.Get("id") as JsonString)?.Value;
                string fileId = key.Substring(WallDataFileMap.PlacesFolder.Length + 1, key.Length - WallDataFileMap.PlacesFolder.Length - 1 - ".json".Length);
                if (id != fileId || !WallDataFiles.IsSlug(fileId))
                    findings.Add(new WallDataFinding(true, key, "a place's id must be its file name, in lower-case letters, digits and _ (V3)"));
                foreach (string field in SerializedFieldNames(typeof(POIData))) allowed.Add(field);
            }
            else
            {
                var row = WallDataFileMap.NodeFiles.First(f => f.Family == family.Id);
                foreach (var k in row.Keys) allowed.Add(k.FileKey);
                if (key == WallDataFileMap.WallFile) allowed.Add(WallDataFileMap.PlaceOrderKey);
                CheckNoDeveloperSwitch(key, doc, row, findings);
            }
            foreach (string stray in doc.Keys.Where(k => !allowed.Contains(k)))
                findings.Add(new WallDataFinding(moment == ValidationMoment.Build, key, "the key '" + stray + "' is not part of this file (misspelt or left over) (V2)"));
        }

        // V5: no developer switch in a node file (they are Editor state)
        private static void CheckNoDeveloperSwitch(string key, JsonObject doc, WallDataNodeFile row, List<WallDataFinding> findings)
        {
            foreach (string switchPath in WallDataFileMap.DeveloperSwitchPaths)
                foreach (var k in row.Keys)
                {
                    if (!switchPath.StartsWith(k.ModelPath + ".", StringComparison.Ordinal) && switchPath != k.ModelPath) continue;
                    string inner = switchPath == k.ModelPath ? "" : switchPath.Substring(k.ModelPath.Length + 1);
                    var at = doc.Get(k.FileKey);
                    if (at != null && (inner.Length == 0 || (at is JsonObject o && WallDataFiles.GetPath(o, inner) != null)))
                        findings.Add(new WallDataFinding(true, key, "it holds a developer switch (" + k.FileKey + (inner.Length > 0 ? "." + inner : "")
                            + "); developer switches are Editor state, never wall data (V5)"));
                }
        }

        // V4: place_order and the place files agree
        private static void CheckPlaceOrder(SortedDictionary<string, JsonObject> files, List<WallDataFinding> findings)
        {
            if (!files.TryGetValue(WallDataFileMap.WallFile, out var wall))
            {
                findings.Add(new WallDataFinding(true, WallDataFileMap.WallFile, "the wall's identity file is missing"));
                return;
            }
            var order = (wall.Get(WallDataFileMap.PlaceOrderKey) as JsonArray)?.Items.Select(n => (n as JsonString)?.Value ?? "").ToList() ?? new List<string>();
            string prefix = WallDataFileMap.PlacesFolder + "/";
            var placeFiles = files.Keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal))
                .Select(k => k.Substring(prefix.Length, k.Length - prefix.Length - ".json".Length)).ToList();
            foreach (var group in order.GroupBy(id => id).Where(g => g.Count() > 1))
                findings.Add(new WallDataFinding(true, WallDataFileMap.WallFile, "the place order lists '" + group.Key + "' " + group.Count() + " times (V4)"));
            foreach (string id in order.Distinct().Where(id => !placeFiles.Contains(id)))
                findings.Add(new WallDataFinding(true, WallDataFileMap.WallFile, "the place order lists '" + id + "', which has no file in places/ (V4)"));
            foreach (string id in placeFiles.Where(id => !order.Contains(id)))
                findings.Add(new WallDataFinding(true, prefix + id + ".json", "this place is not in the wall's place order; add it to place_order (V4)"));
        }

        // V8: every place has a name in every wall language (a warning: a visitor in that language sees no name, never another's)
        public static void CheckPlaceNames(WallConfigData config, List<WallDataFinding> findings)
        {
            var languages = WallLanguageRule.Codes(config.langs);
            foreach (var poi in config.pois ?? new List<POIData>())
            {
                if (poi == null) continue;
                var missing = NameMissingIn(poi, languages);
                if (missing.Count == 0) continue;
                string named = PlaceText.EditorName(poi);
                findings.Add(new WallDataFinding(false, WallDataFileMap.PlaceFile(poi.id), "the place " + (named.Length > 0 ? "'" + named + "'" : "with no name")
                    + " (" + poi.id + ") has no name in " + string.Join(", ", missing.Select(l => "'" + l + "'")) + ": a visitor reading it sees none (V8)"));
            }
        }

        // The wall's languages a place has no name in (V8; 9.2's names line)
        public static List<string> NameMissingIn(POIData poi, IReadOnlyList<string> languages) =>
            languages.Where(lang => WordAt.OwnCell(poi?.name, lang) == null).ToList();

        // V7: each word cell's language is one of the wall's languages (named by its place, or its file)
        private static void CheckLanguages(WallConfigData config, SortedDictionary<string, JsonObject> files, List<WallDataFinding> findings)
        {
            var languages = new HashSet<string>(WallLanguageRule.Codes(config.langs));
            foreach (var file in files)
            {
                var unknown = new SortedSet<string>(StringComparer.Ordinal);
                CollectLanguages(file.Value, languages, unknown);
                string owner = file.Key.StartsWith(WallDataFileMap.PlacesFolder + "/", StringComparison.Ordinal)
                    ? "the place '" + TaxonomyNames.NameOr(PlaceText.EditorName(config.pois.Find(p => p != null && WallDataFileMap.PlaceFile(p.id) == file.Key)), file.Key) + "'"
                    : file.Key;
                foreach (string lang in unknown)
                    findings.Add(new WallDataFinding(false, file.Key, owner + " has words in '" + lang + "', which is not one of the wall's languages (V7)"));
            }
        }

        // The card's word-cell fields (M2a3: {key, value}, key "<lang>" or "<lang>|<audience>")
        private static readonly HashSet<string> CellFields = new HashSet<string>(StringComparer.Ordinal)
            { "text", "definition", "label", "asset_by_language", "name", "summary" };

        private static void CollectLanguages(JsonNode node, HashSet<string> languages, SortedSet<string> unknown, bool cells = false)
        {
            if (node is JsonArray array) { foreach (var item in array.Items) CollectLanguages(item, languages, unknown, cells); return; }
            if (!(node is JsonObject o)) return;
            if (cells && o.Get("key") is JsonString key && o.Has("value"))
            {
                string lang = key.Value.Split('|')[0];
                if (lang.Length > 0 && !languages.Contains(lang)) unknown.Add(lang);
                return;
            }
            foreach (var m in o.Members) CollectLanguages(m.Value, languages, unknown, m.Value is JsonArray && CellFields.Contains(m.Key));
        }

        private static IEnumerable<string> SerializedFieldNames(Type type) =>
            type.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
                .Where(f => CanonicalJsonWriter.SerializedField(type, f.Name) != null).Select(f => f.Name);
    }
}
