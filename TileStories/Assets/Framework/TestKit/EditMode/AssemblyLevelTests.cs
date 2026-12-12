using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The assembly graph of _6.0 section 2, held on the asmdef files themselves (the compiler then holds every arrow they allow): each
    // runtime assembly of the Framework has a level, and references only assemblies of a LOWER level -- an upward need goes through a registry
    // or a typed event owned by the lower domain. Beside the levels: no Framework asmdef names a wall's assembly; no runtime assembly references
    // the dev, Editor or test assemblies; and every .asmref feeds the assembly its folder kind says (a domain's Runtime/Data -> TileStories.Data,
    // Editor/ -> TileStories.Editor, Tests/EditMode -> the Editor tests, Tests/PlayMode -> the PlayMode tests, Dev/ -> TileStories.DevTools).
    // A reference that breaks a level is either fixed or in the allow-list below with why; a line the files no longer need fails, so the list
    // can only shrink. A domain born later adds its line to the table in its first block (WallTime, Geo, Guide ... are listed already).
    [Category("TestKit")]
    public class AssemblyLevelTests
    {
        // The levels (_6.0 section 2; verdict_structure section 6). Two assemblies may share a level only when neither references the other.
        private static readonly Dictionary<string, int> Levels = new()
        {
            ["TileStories.LookKit"] = 0,
            ["TileStories.Services"] = 1,
            ["TileStories.Services.Ui"] = 2,
            ["TileStories.Data"] = 3,
            ["TileStories.Wall"] = 4,
            ["TileStories.WallTime"] = 5,
            ["TileStories.Geo"] = 6,
            ["TileStories.Find"] = 7,
            ["TileStories.Media"] = 7,
            ["TileStories.Card"] = 8,
            ["TileStories.Guide"] = 9,
            ["TileStories.Stories"] = 10,
            ["TileStories.Routes"] = 11,
            ["TileStories.Games"] = 12,
            ["TileStories.Album"] = 13,
            ["TileStories.Feedback"] = 14,
            ["TileStories.SharedPlay"] = 14,
            ["TileStories.AppShell"] = 15,
        };

        // The assemblies above the runtime: they may reference any runtime assembly, and no runtime assembly references them
        private static readonly HashSet<string> AboveTheRuntime = new()
        {
            "TileStories.DevTools", "TileStories.Editor", "TileStories.Editor.Tests", "TileStories.Editor.Tests.Live", "TileStories.Tests.Runtime",
        };

        // - "From -> To": the references that break a level today, each with why (empty: every arrow points down)
        private static readonly Dictionary<string, string> AllowList = new();

        // One asmdef on disk: its name, GUID and references (each by name, or "GUID:<guid>" resolved to a name)
        private sealed class Asmdef
        {
            public string Path, Name, Guid;
            public List<string> References;
        }

        private static string GuidOf(string metaPath) => Regex.Match(File.ReadAllText(metaPath), @"guid:\s*([0-9a-f]{32})").Groups[1].Value;

        private static List<Asmdef> Read(string root)
        {
            var found = Directory.GetFiles(root, "*.asmdef", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')).OrderBy(p => p, System.StringComparer.Ordinal)
                .Select(p => new Asmdef
                {
                    Path = p,
                    Name = JsonUtility.FromJson<AsmdefJson>(File.ReadAllText(p)).name,
                    Guid = File.Exists(p + ".meta") ? GuidOf(p + ".meta") : "",
                    References = JsonUtility.FromJson<AsmdefJson>(File.ReadAllText(p)).references?.ToList() ?? new List<string>(),
                }).ToList();
            return found;
        }

        [System.Serializable]
        private class AsmdefJson
        {
            public string name;
            public string[] references;
        }

        // The first-party asmdefs: the Framework's and every wall's
        private static List<Asmdef> Project() => Read(FrameworkPaths.Framework).Concat(Read(FrameworkPaths.Apps)).ToList();

        // The broken arrows among the asmdefs, as "From -> To | rule"
        private static List<string> Violations(List<Asmdef> asmdefs, IEnumerable<string> wallAssemblies, string frameworkRoot)
        {
            var byGuid = asmdefs.Where(a => a.Guid.Length > 0).ToDictionary(a => a.Guid, a => a.Name);
            var walls = new HashSet<string>(wallAssemblies);
            var found = new List<string>();
            foreach (var a in asmdefs)
            {
                bool inFramework = a.Path.StartsWith(frameworkRoot + "/");
                bool runtime = Levels.ContainsKey(a.Name);
                if (inFramework && !runtime && !AboveTheRuntime.Contains(a.Name)) found.Add(a.Name + " | not in the level table");
                foreach (string raw in a.References)
                {
                    string to = raw.StartsWith("GUID:") ? (byGuid.TryGetValue(raw.Substring(5), out var n) ? n : raw) : raw;
                    if (inFramework && walls.Contains(to)) found.Add(a.Name + " -> " + to + " | a Framework assembly names a wall");
                    if (!runtime) continue;
                    if (AboveTheRuntime.Contains(to)) found.Add(a.Name + " -> " + to + " | a runtime assembly names a dev / Editor / test assembly");
                    else if (Levels.TryGetValue(to, out int level) && level >= Levels[a.Name]) found.Add(a.Name + " -> " + to + " | same or higher level");
                }
            }
            return found.Distinct().OrderBy(s => s, System.StringComparer.Ordinal).ToList();
        }

        // The assembly each kind of domain folder feeds through its .asmref
        private static string FeedOf(string folderRelativeToFramework)
        {
            string[] parts = folderRelativeToFramework.Split('/');
            if (parts.Length >= 3 && parts[1] == "Runtime" && parts[2] == "Data") return "TileStories.Data";
            if (parts.Length >= 2 && parts[1] == "Editor") return "TileStories.Editor";
            if (parts.Length >= 3 && parts[1] == "Tests" && parts[2] == "EditMode") return "TileStories.Editor.Tests";
            if (parts.Length >= 3 && parts[1] == "Tests" && parts[2] == "PlayMode") return "TileStories.Tests.Runtime";
            if (parts.Length >= 2 && parts[1] == "Dev") return "TileStories.DevTools";
            return null;
        }

        private static IEnumerable<string> WallAssemblies() => Read(FrameworkPaths.Apps).Select(a => a.Name);

        // The files are the real ones: not vacuous (every runtime assembly of today is read, and the wall's is known)
        [Test]
        public void TheCheck_ReadsTheRealAsmdefs()
        {
            var names = Project().Select(a => a.Name).ToList();
            foreach (string name in new[] { "TileStories.LookKit", "TileStories.Services", "TileStories.Services.Ui", "TileStories.Data", "TileStories.Wall",
                         "TileStories.Find", "TileStories.Card", "TileStories.AppShell", "TileStories.DevTools", "TileStories.Editor" })
                CollectionAssert.Contains(names, name, "the check reads " + name);
            CollectionAssert.Contains(WallAssemblies().ToList(), "TileStories.LivingRoom", "the LivingRoom's assembly is known as a wall's");
            Assert.AreEqual(names.Count, names.Distinct().Count(), "no two asmdefs share a name");
        }

        // Every runtime assembly references only lower levels, no Framework asmdef names a wall, and the runtime names nothing above it
        [Test]
        public void EveryReference_PointsDown_OrIsAllowListed_AndNoLineIsStale()
        {
            var found = Violations(Project(), WallAssemblies(), FrameworkPaths.Framework);
            var unlisted = found.Where(f => !AllowList.ContainsKey(f)).ToList();
            Assert.IsEmpty(unlisted, "these references break the assembly levels (_6.0 section 2) -- go through a registry or a typed event owned by the "
                + "lower domain, or list them with a reason:\n  " + string.Join("\n  ", unlisted));
            var stale = AllowList.Keys.Where(k => !found.Contains(k)).ToList();
            Assert.IsEmpty(stale, "these allow-list lines are no longer needed -- delete them:\n  " + string.Join("\n  ", stale));
            Assert.IsTrue(AllowList.Values.All(reason => !string.IsNullOrWhiteSpace(reason)), "every allow-list line says why");
        }

        // Every .asmref in a domain's Runtime/Data, Editor/, Tests/EditMode, Tests/PlayMode or Dev/ feeds the assembly that folder kind owns
        [Test]
        public void EveryAsmref_FeedsTheAssemblyOfItsFolderKind()
        {
            var byGuid = Project().Where(a => a.Guid.Length > 0).ToDictionary(a => a.Guid, a => a.Name);
            var asmrefs = Directory.GetFiles(FrameworkPaths.Framework, "*.asmref", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')).ToList();
            Assert.GreaterOrEqual(asmrefs.Count, 15, "the check reads the domains' .asmref files");
            var wrong = new List<string>();
            foreach (string path in asmrefs)
            {
                string folder = Path.GetDirectoryName(path).Replace('\\', '/').Substring(FrameworkPaths.Framework.Length + 1);
                string reference = Regex.Match(File.ReadAllText(path), @"""reference""\s*:\s*""([^""]+)""").Groups[1].Value;
                string feeds = reference.StartsWith("GUID:") && byGuid.TryGetValue(reference.Substring(5), out var n) ? n : reference;
                string expected = FeedOf(folder);
                if (expected == null) wrong.Add(folder + " | an .asmref in a folder kind that owns no assembly (feeds " + feeds + ")");
                else if (feeds != expected) wrong.Add(folder + " | feeds " + feeds + ", its folder kind feeds " + expected);
            }
            Assert.IsEmpty(wrong, "each .asmref feeds the assembly of its folder kind:\n  " + string.Join("\n  ", wrong));
        }

        // The check catches what it is for, on planted asmdefs: an upward reference, a same-level one, a runtime naming the dev tools, a
        // Framework asmdef naming a wall, an unknown Framework assembly -- and a reference down, by name or GUID, is clean
        [Test]
        public void ThePlantedReferences_AreFound_AndDownwardOnesAreNot()
        {
            string root = Path.Combine(Path.GetTempPath(), "asm_levels_" + System.Guid.NewGuid().ToString("N")).Replace('\\', '/');
            try
            {
                void Plant(string rel, string name, string guid, params string[] references)
                {
                    string path = Path.Combine(root, rel, name + ".asmdef");
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    File.WriteAllText(path, "{ \"name\": \"" + name + "\", \"references\": [" + string.Join(", ", references.Select(r => "\"" + r + "\"")) + "] }");
                    File.WriteAllText(path + ".meta", "fileFormatVersion: 2\nguid: " + guid + "\n");
                }
                Plant("Framework/Services/Runtime", "TileStories.Services", new string('1', 32));
                Plant("Framework/Wall/Runtime", "TileStories.Wall", new string('2', 32), "GUID:" + new string('1', 32));
                Plant("Framework/Card/Runtime", "TileStories.Card", new string('3', 32), "TileStories.Wall", "TileStories.Services");
                Plant("Framework/Find/Runtime", "TileStories.Find", new string('4', 32), "TileStories.Card", "TileStories.Find", "TileStories.DevTools", "TileStories.MyWall");
                Plant("Framework/Odd/Runtime", "TileStories.Odd", new string('5', 32));
                Plant("Apps/MyWall/Scripts", "TileStories.MyWall", new string('6', 32), "TileStories.Card");

                var asmdefs = Read(root + "/Framework").Concat(Read(root + "/Apps")).ToList();
                CollectionAssert.AreEqual(new[]
                {
                    "TileStories.Find -> TileStories.Card | same or higher level",
                    "TileStories.Find -> TileStories.DevTools | a runtime assembly names a dev / Editor / test assembly",
                    "TileStories.Find -> TileStories.Find | same or higher level",
                    "TileStories.Find -> TileStories.MyWall | a Framework assembly names a wall",
                    "TileStories.Odd | not in the level table",
                }, Violations(asmdefs, new[] { "TileStories.MyWall" }, root + "/Framework"));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
