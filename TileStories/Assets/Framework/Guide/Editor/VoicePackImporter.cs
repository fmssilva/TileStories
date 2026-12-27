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
using TileStories.Wall;

namespace TileStories.Editor
{
    // A wall's voice packs, made again from the Lab's rendered lines.
    // For each wall in the build, every line the guide can say (AppSpokenLines, per language) is keyed, found in voicebench/out and copied
    // beside its manifest under Apps/<Wall>/Content/Voice (git-ignored) into group voice-<set>-<lang>; an unrendered line is reported, never made.
    public static class VoicePackImporter
    {
        public const string ContentVoiceFolder = "Content/Voice";
        public const string ManifestFile = "manifest.json";
        public const string GroupPrefix = "voice-";

        public sealed class Report
        {
            public readonly List<string> Imported = new List<string>();
            public readonly List<string> Missing = new List<string>();

            public override string ToString() =>
                "[Voice] " + Imported.Count + " line(s) in the packs" + (Missing.Count == 0 ? "" : "; not rendered: " + string.Join(", ",
                    Missing.GroupBy(m => m.Split(':')[0]).Select(g => g.Key + " " + g.Count())));
        }

        [MenuItem("TileStories/Voice/Import voice packs")]
        private static void ImportFromMenu() => Debug.Log(ImportAll().ToString());

        public static Report ImportAll()
        {
            var report = new Report();
            if (!Directory.Exists(FrameworkPaths.Apps)) return report;
            var sets = VoicebenchSets.Parse(File.ReadAllText(Path.Combine(EditorPaths.VoicebenchOut, "voicesets.js"), Encoding.UTF8));
            foreach (string wall in Directory.GetDirectories(FrameworkPaths.Apps).Select(p => p.Replace('\\', '/')))
                if (Directory.Exists(wall + "/Data") && EditorBuildSettings.scenes.Any(s => s.enabled && s.path.StartsWith(wall + "/"))) Import(wall, sets, report);
            return report;
        }

        public static Dictionary<string, List<SpokenLine>> LinesOf(WallConfigData config, WordTable framework)
        {
            var context = new SpokenLineContext
            {
                Config = config,
                Words = (framework ?? AppWordsHost.Framework).WithWall(config.card_settings.strings),
                Langs = WallLanguageRule.Codes(config.langs),
                Audiences = new ProfilesDefinition().audiences.Select(a => a.id).ToList(),
            };
            return AppSpokenLines.Build().Collect(context).GroupBy(l => l.Lang).ToDictionary(g => g.Key, g => g.ToList());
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
                report.Missing.Add("set: " + Path.GetFileName(wallFolder) + " has no voice set " + setId + " in voicebench");
                return;
            }

            var written = new Dictionary<string, List<(string Path, string Address)>>();
            foreach (var lang in lines)
            {
                string folder = wallFolder + "/" + ContentVoiceFolder + "/" + set.Id + "/" + lang.Key;
                Directory.CreateDirectory(folder);
                var entries = new List<VoiceLineEntry>();
                var files = new List<(string, string)>();
                foreach (var line in lang.Value)
                {
                    string key = line.Key;
                    if (!set.Files.TryGetValue(key, out var file) || file.Lang != lang.Key)
                    {
                        report.Missing.Add(line.Source + ": " + Path.GetFileName(wallFolder) + " " + lang.Key + " \"" + line.Text + "\"");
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

        public static string GroupOf(string set, string lang) => GroupPrefix + set + "-" + lang;

        private static void FillGroup(string groupName, List<(string Path, string Address)> files)
        {
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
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
