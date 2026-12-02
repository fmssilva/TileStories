using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // Every test fixture carries its domain's category: the Feature tier's handle.
    // Every test fixture carries its domain's category ([Category("<Domain>")], the Feature tier's handle: category_names ["Card"]):
    // the domain is the folder its source sits in (Framework/<Domain>/Tests, Apps/<Wall>/Tests, Framework/TestKit), read from disk;
    // the categories are NUnit's, inherited ones included (a fixture's base may carry it).
    [Category("TestKit")]
    public class DomainCategoryGuardTests
    {
        // Every fixture class of every test assembly, with its domain's category
        [Test]
        public void EveryFixture_CarriesItsDomainsCategory()
        {
            var domains = DomainsByClass();
            Assert.Greater(domains.Count, 300, "precondition: the scan read the test folders (" + domains.Count + " classes)");
            var fixtures = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.GetName().Name.StartsWith("TileStories.", StringComparison.Ordinal) && a.GetName().Name.Contains(".Tests"))
                .SelectMany(a => a.GetTypes())
                .Where(t => !t.IsAbstract && t.GetMethods(BindingFlags.Public | BindingFlags.Instance).Any(IsTest) && domains.ContainsKey(t.Name))
                .Select(t => (t.FullName, domains[t.Name], Categories(t)))
                .ToList();
            Assert.Greater(fixtures.Count, 300, "precondition: the reflection found the fixtures (" + fixtures.Count + ")");
            var missing = Missing(fixtures);
            Assert.IsEmpty(missing, "a fixture without its domain's [Category] (add it on the class):\n  " + string.Join("\n  ", missing));
        }

        // The rule on planted fixtures: its own domain's category passes, another domain's or none does not
        [Test]
        public void TheRule_WantsTheFixturesOwnDomain()
        {
            var planted = new List<(string, string, IReadOnlyCollection<string>)>
            {
                ("A.CardThing", "Card", new[] { "Card", "Core" }),
                ("A.WallThing", "Wall", new[] { "Card" }),
                ("A.Bare", "Find", Array.Empty<string>()),
            };
            CollectionAssert.AreEqual(new[] { "A.Bare: Find", "A.WallThing: Wall" }, Missing(planted));
        }

        // The fixtures whose categories lack their domain ("Type: Domain"), sorted
        public static List<string> Missing(IEnumerable<(string Type, string Domain, IReadOnlyCollection<string> Categories)> fixtures) =>
            fixtures.Where(f => !f.Categories.Contains(f.Domain)).Select(f => f.Type + ": " + f.Domain).OrderBy(l => l, StringComparer.Ordinal).ToList();

        // Each class declared under a domain's test folder, by name, with that domain (a name two domains declare is left out)
        private static Dictionary<string, string> DomainsByClass()
        {
            var found = new Dictionary<string, string>(StringComparer.Ordinal);
            var clash = new HashSet<string>();
            var roots = Directory.GetDirectories(FrameworkPaths.Framework).Select(d => (Path.Combine(d, "Tests"), Path.GetFileName(d)))
                .Concat(Directory.GetDirectories(FrameworkPaths.Apps).Select(d => (Path.Combine(d, "Tests"), Path.GetFileName(d))))
                .Append((Path.Combine(FrameworkPaths.Framework, "TestKit"), "TestKit"));
            foreach (var (root, domain) in roots)
            {
                if (!Directory.Exists(root)) continue;
                foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
                    foreach (Match m in Regex.Matches(File.ReadAllText(file), @"\bclass\s+(\w+)"))
                    {
                        string name = m.Groups[1].Value;
                        if (found.TryGetValue(name, out string other) && other != domain) clash.Add(name);
                        found[name] = domain;
                    }
            }
            foreach (string name in clash) found.Remove(name);
            return found;
        }

        private static IReadOnlyCollection<string> Categories(Type type) =>
            type.GetCustomAttributes(typeof(CategoryAttribute), true).Cast<CategoryAttribute>().Select(c => c.Name).ToList();

        private static bool IsTest(MethodInfo m) =>
            m.GetCustomAttributes(true).Any(a => a is TestAttribute || a.GetType().Name == "UnityTestAttribute" || a is TestCaseAttribute
                || a is TestCaseSourceAttribute);
    }
}
