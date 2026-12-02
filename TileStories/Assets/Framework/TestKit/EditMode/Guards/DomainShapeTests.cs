using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Every domain has the same shape, read from its folders and asmdefs.
    // (10-structure 1.2, 1.4; proj_guides/DOMAIN_TEMPLATE.md.)
    // A Framework/<Domain> with a runtime asmdef: has Tests/EditMode; each of its Runtime/Data, Editor, Tests/EditMode, Tests/PlayMode
    // and Dev folders that exists joins its assembly by .asmref (Wall's Runtime/Data holds the Data asmdef itself); and each of its
    // runtime asmdefs is referenced by AppShell (but AppShell's own), Editor, Editor.Tests, Tests.Runtime and DevTools. The test
    // asmdefs outside that set (the Live fixtures, the walls' tests) are declared exceptions with their reasons. EditorPaths.EditorRoots
    // (a hand list) must equal the domains' Editor folders.
    public class DomainShapeTests
    {
        private const string Data = "TileStories.Data", Editor = "TileStories.Editor", EditorTests = "TileStories.Editor.Tests",
            TestsRuntime = "TileStories.Tests.Runtime", DevTools = "TileStories.DevTools", AppShell = "TileStories.AppShell";

        // - the folder a domain may hold and the assembly it joins
        private static readonly (string Folder, string Assembly)[] Joins =
        {
            ("Runtime/Data", Data), ("Editor", Editor), ("Tests/EditMode", EditorTests), ("Tests/PlayMode", TestsRuntime), ("Dev", DevTools),
        };

        // - the assemblies that reference every runtime assembly
        private static readonly string[] Consumers = { AppShell, Editor, EditorTests, TestsRuntime, DevTools };

        // - test asmdefs that reference only what they test, each with why (shrink only: one that references every domain fails)
        private static readonly Dictionary<string, string> NarrowByDesign = new()
        {
            ["TileStories.Editor.Tests.Live"] = "the Live push fixtures of the card: they reference what the card's push reaches; a domain's own Live fixtures add it",
            ["TileStories.LivingRoom.Editor.Tests"] = "a wall app's tests reference what the wall app uses (10-structure 1.1: Framework never names a wall)",
            ["TileStories.LivingRoom.Tests.Runtime"] = "a wall app's tests reference what the wall app uses, as its EditMode tests",
        };

        private sealed class Asmdef
        {
            public string Path, Name, Guid;
            public List<string> References;
        }

        private static readonly Regex NameField = new("\"name\"\\s*:\\s*\"([^\"]+)\"");
        private static readonly Regex ReferenceField = new("\"reference\"\\s*:\\s*\"([^\"]+)\"");
        private static readonly Regex ReferencesList = new("\"references\"\\s*:\\s*\\[(?<list>[^\\]]*)\\]");
        private static readonly Regex Quoted = new("\"([^\"]+)\"");
        private static readonly Regex MetaGuid = new(@"guid:\s*([0-9a-f]{32})");

        private static Asmdef ReadAsmdef(string path)
        {
            string text = File.ReadAllText(path), meta = File.Exists(path + ".meta") ? File.ReadAllText(path + ".meta") : "";
            var list = ReferencesList.Match(text);
            return new Asmdef
            {
                Path = path.Replace('\\', '/'),
                Name = NameField.Match(text).Groups[1].Value,
                Guid = MetaGuid.Match(meta).Groups[1].Value,
                References = list.Success ? Quoted.Matches(list.Groups["list"].Value).Select(m => m.Groups[1].Value).ToList() : new List<string>(),
            };
        }

        // An asmdef or asmref reference ("GUID:..." or a name) as the assembly's name
        private static string Resolve(string reference, IReadOnlyDictionary<string, string> nameByGuid) =>
            reference.StartsWith("GUID:", StringComparison.Ordinal)
                ? nameByGuid.TryGetValue(reference.Substring(5), out var name) ? name : reference
                : reference;

        // What breaks the shape under a framework root, given the asmdefs that may reference narrowly (by name)
        public static List<string> Problems(string framework, IReadOnlyDictionary<string, string> narrowByDesign, out int domainsChecked)
        {
            framework = framework.Replace('\\', '/');
            var asmdefs = Directory.GetFiles(framework, "*.asmdef", SearchOption.AllDirectories).Select(ReadAsmdef).ToList();
            var appsRoot = System.IO.Path.GetDirectoryName(framework)?.Replace('\\', '/') + "/Apps";
            if (Directory.Exists(appsRoot)) asmdefs.AddRange(Directory.GetFiles(appsRoot, "*.asmdef", SearchOption.AllDirectories).Select(ReadAsmdef));
            var nameByGuid = asmdefs.Where(a => a.Guid != "").GroupBy(a => a.Guid).ToDictionary(g => g.Key, g => g.First().Name);
            var byName = asmdefs.GroupBy(a => a.Name).ToDictionary(g => g.Key, g => g.First());
            var problems = new List<string>();
            domainsChecked = 0;

            var allRuntime = new List<Asmdef>();
            foreach (string domain in Directory.GetDirectories(framework).Select(d => d.Replace('\\', '/')).OrderBy(d => d, StringComparer.Ordinal))
            {
                string name = System.IO.Path.GetFileName(domain);
                var runtime = asmdefs.Where(a => a.Path.StartsWith(domain + "/Runtime/", StringComparison.Ordinal)
                    || a.Path.StartsWith(domain + "/LookKit/", StringComparison.Ordinal)).ToList();
                if (runtime.Count == 0) continue;
                domainsChecked++;
                allRuntime.AddRange(runtime);
                if (!Directory.Exists(domain + "/Tests/EditMode")) problems.Add(name + ": no Tests/EditMode folder");
                foreach (var (folder, assembly) in Joins)
                {
                    string path = domain + "/" + folder;
                    if (!Directory.Exists(path)) continue;
                    bool holdsIt = asmdefs.Any(a => a.Name == assembly && System.IO.Path.GetDirectoryName(a.Path)?.Replace('\\', '/') == path);
                    bool joinsIt = Directory.GetFiles(path, "*.asmref").Any(r =>
                        Resolve(ReferenceField.Match(File.ReadAllText(r)).Groups[1].Value, nameByGuid) == assembly);
                    if (!holdsIt && !joinsIt) problems.Add(name + ": " + folder + " has no .asmref to " + assembly);
                }
            }

            foreach (var runtime in allRuntime)
                foreach (string consumer in Consumers)
                {
                    if (consumer == runtime.Name) continue;
                    if (!byName.TryGetValue(consumer, out var asm)) { problems.Add("no asmdef named " + consumer); continue; }
                    if (!asm.References.Any(r => Resolve(r, nameByGuid) == runtime.Name))
                        problems.Add(consumer + " does not reference " + runtime.Name);
                }

            // - a narrow test asmdef that references every runtime assembly is no exception any more; one that is gone neither
            foreach (string narrow in narrowByDesign.Keys)
            {
                if (!byName.TryGetValue(narrow, out var asm)) { problems.Add("the exception " + narrow + " names no asmdef: delete its line"); continue; }
                var refs = asm.References.Select(r => Resolve(r, nameByGuid)).ToList();
                if (allRuntime.All(r => refs.Contains(r.Name))) problems.Add("the exception " + narrow + " references every runtime assembly: delete its line");
            }
            return problems.Distinct().ToList();
        }

        [Test]
        public void EveryDomain_HasTheSameShape_AndIsReferencedByEveryConsumer()
        {
            var problems = Problems(FrameworkPaths.Framework, NarrowByDesign, out int domains);
            Assert.GreaterOrEqual(domains, 7, "precondition: AppShell, Card, Find, Guide, Services, Wall, WallTime were checked");
            CollectionAssert.IsEmpty(problems, "a domain is off the template (proj_guides/DOMAIN_TEMPLATE.md)");
            Assert.IsTrue(NarrowByDesign.Values.All(r => !string.IsNullOrWhiteSpace(r)), "every exception says why");
        }

        [Test]
        public void EditorRoots_AreTheDomainsEditorFolders()
        {
            var folders = SourceRoots.EditorFolders();
            Assert.GreaterOrEqual(folders.Count, 7, "precondition: the domains' Editor folders were found");
            CollectionAssert.AreEquivalent(folders, EditorPaths.EditorRoots,
                "EditorPaths.EditorRoots is a hand list: add (or remove) the domain's Editor folder there");
        }

        // The check catches what it is for, on a planted tree: a domain without Tests/EditMode, a folder without its .asmref and a
        // consumer that misses a domain are each named; a shaped domain passes
        [Test]
        public void APlantedDomainOffTheTemplate_IsNamed()
        {
            string root = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "domain_shape_" + Guid.NewGuid().ToString("N")).Replace('\\', '/');
            string framework = root + "/Framework";
            int guid = 0;
            string Asmdef(string folder, string name, params string[] references)
            {
                string g = (++guid).ToString("x32");
                Directory.CreateDirectory(framework + "/" + folder);
                string path = framework + "/" + folder + "/" + name + ".asmdef";
                File.WriteAllText(path, "{\"name\":\"" + name + "\",\"references\":[" + string.Join(",", references.Select(r => "\"" + r + "\"")) + "]}");
                File.WriteAllText(path + ".meta", "guid: " + g);
                return "GUID:" + g;
            }
            void Asmref(string folder, string reference)
            {
                Directory.CreateDirectory(framework + "/" + folder);
                File.WriteAllText(framework + "/" + folder + "/x.asmref", "{\"reference\":\"" + reference + "\"}");
            }
            try
            {
                string geo = Asmdef("Geo/Runtime", "TileStories.Geo");
                string moon = Asmdef("Moon/Runtime", "TileStories.Moon");
                string shell = Asmdef("Shell/Runtime", AppShell, geo);
                string editor = Asmdef("PoiEditor/Editor", Editor, geo, moon, shell);
                string editorTests = Asmdef("TestKit/EditMode", EditorTests, geo, moon, shell);
                string testsRuntime = Asmdef("TestKit/PlayMode", TestsRuntime, geo, moon, shell);
                Asmdef("DevTools", DevTools, geo, moon, shell);
                Directory.CreateDirectory(framework + "/Shell/Tests/EditMode");
                Asmref("Shell/Tests/EditMode", editorTests);
                Asmref("Geo/Tests/EditMode", editorTests);
                Asmref("Geo/Tests/PlayMode", testsRuntime);
                Asmref("Geo/Editor", editor);
                Directory.CreateDirectory(framework + "/Moon/Editor");

                var problems = Problems(framework, new Dictionary<string, string>(), out int domains);
                Assert.AreEqual(3, domains, "Geo, Moon and Shell hold a runtime asmdef");
                CollectionAssert.AreEquivalent(new[]
                {
                    "Moon: no Tests/EditMode folder",
                    "Moon: Editor has no .asmref to " + Editor,
                    AppShell + " does not reference TileStories.Moon",
                }, problems);
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }
    }
}
