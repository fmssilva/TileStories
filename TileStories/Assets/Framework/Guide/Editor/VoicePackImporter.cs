using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using TileStories.Data;
using TileStories.AppShell;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor
{
    // A wall's voice packs, made again from the Lab's rendered lines (Guide kit README section 3 "The voice"; _6.0 section 9: the packs
    // stay out of git, regenerable from the words). For each wall: every line its written tours say (each step's cells, {name} filled)
    // and the app's spoken words (Azu's welcome, AppShell's HelloVoice.Keys, per wall language)
    // is keyed (VoiceLineKey), found in the guide's voice set in voicebench/out, and its clip copied to
    // Apps/<Wall>/Content/Voice/<set>/<lang>/<key>.mp3 beside that language's manifest.json (git-ignored); the Addressables group
    // voice-<set>-<lang> then holds exactly those files, at <set>/<lang>/<key> and <set>/<lang>/manifest. A line the set never rendered
    // is reported, not invented: no paid call is ever made here.
    // Run by TileStories > Voice > Import voice packs and by DeviceBuild before every device build (a fresh clone has no packs).
    public static class VoicePackImporter
    {
        public const string ContentVoiceFolder = "Content/Voice";
        public const string ManifestFile = "manifest.json";
        public const string GroupPrefix = "voice-";

        // What one import did
        public sealed class Report
        {
            public readonly List<string> Imported = new List<string>();
            public readonly List<string> Missing = new List<string>();

            public override string ToString() =>
                "[Voice] " + Imported.Count + " line(s) in the packs" + (Missing.Count > 0 ? "; not rendered: " + string.Join(" | ", Missing) : "");
        }

        [MenuItem("TileStories/Voice/Import voice packs")]
        private static void ImportFromMenu() => Debug.Log(ImportAll().ToString());

        // Every wall that has a data folder
        public static Report ImportAll()
        {
            var report = new Report();
            if (!Directory.Exists(FrameworkPaths.Apps)) return report;
            var sets = VoicebenchSets.Parse(File.ReadAllText(Path.Combine(EditorPaths.VoicebenchOut, "voicesets.js"), Encoding.UTF8));
            foreach (string wall in Directory.GetDirectories(FrameworkPaths.Apps).Select(p => p.Replace('\\', '/')))
                if (Directory.Exists(wall + "/Data")) Import(wall, sets, report);
            return report;
        }

        // The lines one wall says, by language: its written tours' and the app's spoken words, (key, text) with the mascot's name filled in
        public static Dictionary<string, List<(string Key, string Text)>> LinesOf(WallConfigData config, WordTable framework)
        {
            var byLang = new Dictionary<string, List<(string, string)>>();
            var words = (framework ?? AppWordsHost.Framework).WithWall(config.card_settings.strings);
            foreach (var place in config.pois ?? new List<POIData>())
                foreach (var step in place?.tour?.steps ?? new List<GuideStep>())
                    foreach (var cell in step?.text ?? new List<ScopeCell>())
                    {
                        if (cell == null || string.IsNullOrWhiteSpace(cell.value)) continue;
                        string[] scope = cell.key.Split('|');
                        string lang = scope[0];
                        string name = words.Get(CardStrings.Keys.MascotCalled, lang, scope.Length > 1 ? scope[1] : "");
                        string text = cell.value.Replace(TourLineRule.NameSlot, name).Trim();
                        if (!byLang.TryGetValue(lang, out var list)) byLang[lang] = list = new List<(string, string)>();
                        string key = VoiceLineKey.Key(lang, text, step.recipe);
                        if (!list.Any(l => l.Item1 == key)) list.Add((key, text));
                    }
            // - the app's spoken words (Azu's welcome, HelloVoice.Keys) in every wall language: the wall's own line over the framework's
            foreach (var language in config.card_settings.langs?.list ?? new List<WallLanguage>())
                foreach (string wordKey in HelloVoice.Keys)
                {
                    string lang = language.code;
                    string text = words.Get(wordKey, lang, "").Replace(TourLineRule.NameSlot, words.Get(CardStrings.Keys.MascotCalled, lang, "")).Trim();
                    if (text.Length == 0) continue;
                    if (!byLang.TryGetValue(lang, out var list)) byLang[lang] = list = new List<(string, string)>();
                    string key = VoiceLineKey.Key(lang, text);
                    if (!list.Any(l => l.Item1 == key)) list.Add((key, text));
                }
            return byLang;
        }

        private static void Import(string wallFolder, List<VoicebenchSets.Set> sets, Report report)
        {
            var load = WallDataStore.LoadAuthoring(wallFolder + "/Data", null);
            if (load.Config == null) return;
            string setId = load.Config.guide.voice.set;
            var set = sets.FirstOrDefault(s => s.Id == setId);
            var lines = LinesOf(load.Config, AppWordsHost.Framework);
            if (lines.Count == 0) return;
            if (set == null)
            {
                report.Missing.Add(Path.GetFileName(wallFolder) + ": no voice set " + setId + " in voicebench");
                return;
            }

            var written = new Dictionary<string, List<(string Path, string Address)>>();
            foreach (var lang in lines)
            {
                string folder = wallFolder + "/" + ContentVoiceFolder + "/" + set.Id + "/" + lang.Key;
                Directory.CreateDirectory(folder);
                var entries = new List<VoiceLineEntry>();
                var files = new List<(string, string)>();
                foreach (var (key, text) in lang.Value)
                {
                    if (!set.Files.TryGetValue(key, out var file) || file.Lang != lang.Key)
                    {
                        report.Missing.Add(Path.GetFileName(wallFolder) + " " + lang.Key + " \"" + text + "\"");
                        continue;
                    }
                    string clip = folder + "/" + key + Path.GetExtension(file.Src);
                    CopyIfChanged(Path.Combine(EditorPaths.VoicebenchOut, set.Id, file.Src), clip);
                    PinGuid(clip);
                    entries.Add(file.Entry);
                    files.Add((clip, VoiceLineKey.AddressOf(set.Id, lang.Key, key)));
                    report.Imported.Add(set.Id + "/" + lang.Key + "/" + key);
                }
                string manifestPath = folder + "/" + ManifestFile;
                WriteIfChanged(manifestPath, JsonUtility.ToJson(VoicebenchSets.ManifestOf(set, lang.Key, entries), true));
                PinGuid(manifestPath);
                files.Add((manifestPath, VoiceLineKey.ManifestAddressOf(set.Id, lang.Key)));
                written[GroupOf(set.Id, lang.Key)] = files;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (var group in written) FillGroup(group.Key, group.Value);
        }

        // The Addressables group of a set's language (a group name cannot hold "/")
        public static string GroupOf(string set, string lang) => GroupPrefix + set + "-" + lang;

        // The group holds exactly these files at these addresses
        private static void FillGroup(string groupName, List<(string Path, string Address)> files)
        {
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            // - this Addressables version defaults to "do not build with the player": a device build would then ship no pack
            settings.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer;
            var group = settings.FindGroup(groupName)
                ?? settings.CreateGroup(groupName, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            var keep = new HashSet<string>();
            foreach (var (path, address) in files)
            {
                string guid = AssetDatabase.AssetPathToGUID(path);
                if (string.IsNullOrEmpty(guid)) throw new InvalidOperationException("[Voice] " + path + " was not imported");
                var entry = settings.CreateOrMoveEntry(guid, group, false, false);
                entry.address = address;
                keep.Add(guid);
            }
            foreach (var stale in group.entries.Where(e => !keep.Contains(e.guid)).ToList())
                group.RemoveAssetEntry(stale, false);
            settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            AssetDatabase.SaveAssets();
        }

        // A pack file's .meta with a GUID made from its path, written before Unity imports it: the files and their .meta are
        // git-ignored, so a random GUID would differ on every machine and every import would rewrite the committed group assets
        private static void PinGuid(string assetPath)
        {
            string meta = assetPath + ".meta";
            if (File.Exists(meta)) return;
            using var md5 = System.Security.Cryptography.MD5.Create();
            string guid = string.Concat(md5.ComputeHash(Encoding.UTF8.GetBytes("tilestories-voice-pack/" + assetPath)).Select(b => b.ToString("x2")));
            File.WriteAllText(meta, "fileFormatVersion: 2\nguid: " + guid + "\n", new UTF8Encoding(false));
        }

        private static void CopyIfChanged(string source, string target)
        {
            if (!File.Exists(source)) throw new FileNotFoundException("[Voice] the rendered clip is missing", source);
            if (File.Exists(target) && new FileInfo(target).Length == new FileInfo(source).Length
                && File.ReadAllBytes(target).SequenceEqual(File.ReadAllBytes(source))) return;
            File.Copy(source, target, true);
        }

        private static void WriteIfChanged(string path, string text)
        {
            if (File.Exists(path) && File.ReadAllText(path, Encoding.UTF8) == text) return;
            File.WriteAllText(path, text, new UTF8Encoding(false));
        }
    }
}
