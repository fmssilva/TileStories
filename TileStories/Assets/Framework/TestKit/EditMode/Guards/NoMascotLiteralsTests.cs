// Only the mascot's reader names a mascot's picture or model: no other source of the framework does.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Guide;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // DC-62, DC-73: buttons, faces, figures and balloons read the mascot from MascotProfile, so changing the mascot changes it everywhere.
    // The names guarded: every picture in the mascot's folder and every stock mascot's model file. Allowed: MascotProfile.cs (the
    // models) and Mascots.uss (the face classes' pictures). Scanned: the framework's C#, USS, TSS and UXML outside Tests/ folders;
    // matched case-insensitively, comments included (a picture named in a comment is a copy waiting to happen). TestKit is scanned
    // (no Tests/ folder): this file's planted names are made up.
    [Category("TestKit")]
    public class NoMascotLiteralsTests
    {
        private const string Folder = "Guide/Runtime/Mascot";
        private static readonly string[] Allowed = { Folder + "/MascotProfile.cs", Folder + "/Screen/Mascots.uss" };
        private static readonly string[] Kinds = { "*.cs", "*.uss", "*.tss", "*.uxml" };

        // The guarded names: the mascot folder's pictures and the stock's models
        private static List<string> GuardedNames()
        {
            string folder = FrameworkPaths.Framework + "/" + Folder;
            return Directory.GetFiles(folder, "*.png", SearchOption.AllDirectories).Select(Path.GetFileName)
                .Concat(MascotProfile.Stock.Select(m => m.Model)).Distinct().ToList();
        }

        // "path | name" for every source naming a guarded name, outside the allowed files
        public static List<string> Hits(IEnumerable<(string Path, string Source)> sources, ICollection<string> names, ICollection<string> allowed)
        {
            var hits = new List<string>();
            foreach (var (path, source) in sources)
                if (!allowed.Contains(path))
                    foreach (string n in names)
                        if (source.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0) hits.Add(path + " | " + n);
            return hits.OrderBy(h => h, StringComparer.Ordinal).ToList();
        }

        // The framework's sources outside Tests/, as (path relative to Framework/, text)
        private static List<(string, string)> Sources()
        {
            string root = FrameworkPaths.Framework + "/";
            return Kinds.SelectMany(k => Directory.GetFiles(FrameworkPaths.Framework, k, SearchOption.AllDirectories)).Select(p => p.Replace('\\', '/'))
                .Where(p => !p.Contains("/Tests/")).Select(p => (p.Substring(root.Length), File.ReadAllText(p))).ToList();
        }

        [Test]
        public void OnlyTheMascotsReader_NamesItsPictureOrModel()
        {
            var names = GuardedNames();
            Assert.GreaterOrEqual(names.Count, 2, "precondition: the mascot's pictures and models were read (" + string.Join(", ", names) + ")");
            var sources = Sources();
            Assert.Greater(sources.Count, 300, "precondition: the framework's sources were read");
            foreach (string a in Allowed) Assert.IsTrue(sources.Any(s => s.Item1 == a), "precondition: the allowed file " + a + " exists");
            CollectionAssert.IsEmpty(Hits(sources, names, Allowed),
                "a mascot's picture or model named outside MascotProfile: read it from MascotProfile (Dress, Current, Stock)");
        }

        // The check catches what it is for: a picture named in a view is red, in the allowed reader it is not
        [Test]
        public void APlantedPicture_IsFound_ButNotInTheAllowedReader()
        {
            var planted = new[]
            {
                ("Guide/Runtime/X/Face.uss", ".face { background-image: url(\"/Assets/x/PLANTEDFACE.png\"); }"),
                ("Guide/Runtime/Mascot/Screen/Mascots.uss", ".ts-mascot--explorer { background-image: url(\"PlantedFace.png\"); }"),
            };
            CollectionAssert.AreEqual(new[] { "Guide/Runtime/X/Face.uss | PlantedFace.png" },
                Hits(planted, new[] { "PlantedFace.png" }, new[] { "Guide/Runtime/Mascot/Screen/Mascots.uss" }));
        }
    }
}
