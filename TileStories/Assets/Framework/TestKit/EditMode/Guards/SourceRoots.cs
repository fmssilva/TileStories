using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The runtime's source folders and assemblies, computed from disk, never hand-listed.
    // No list a new domain must remember.
    // Runtime(): every Framework/<Domain>/Runtime and /Dev that exists, Services/LookKit and the whole DevTools folder (what a scan of
    // "the runtime's sources" reads). RuntimeAssemblies(): the loaded assemblies of the asmdefs under Framework/<Domain>/Runtime and
    // LookKit (shipping code only: no DevTools, no wall app, no Editor or test assembly). Shared by the source guards.
    public static class SourceRoots
    {
        // Every folder of the runtime's code, project-relative, in ordinal order
        public static List<string> Runtime() => RuntimeUnder(FrameworkPaths.Framework);

        // The same rule over any framework root (a test hands in a planted tree)
        public static List<string> RuntimeUnder(string framework)
        {
            var roots = new List<string>();
            foreach (string domain in Directory.GetDirectories(framework).Select(d => d.Replace('\\', '/')))
                foreach (string folder in new[] { "Runtime", "Dev" })
                    if (Directory.Exists(domain + "/" + folder)) roots.Add(domain + "/" + folder);
            foreach (string extra in new[] { framework + "/Services/LookKit", framework + "/DevTools" })
                if (Directory.Exists(extra)) roots.Add(extra);
            return roots.Distinct().OrderBy(r => r, StringComparer.Ordinal).ToList();
        }

        // Each Framework/<Domain>/Editor folder that exists, project-relative, in ordinal order
        public static List<string> EditorFolders() =>
            Directory.GetDirectories(FrameworkPaths.Framework).Select(d => d.Replace('\\', '/') + "/Editor")
                .Where(Directory.Exists).OrderBy(r => r, StringComparer.Ordinal).ToList();

        // The asmdef files of the shipping runtime (Framework/<Domain>/Runtime/** and LookKit)
        public static List<string> RuntimeAsmdefs() =>
            Directory.GetDirectories(FrameworkPaths.Framework).Select(d => d.Replace('\\', '/') + "/Runtime")
                .Append(FrameworkPaths.LookKit).Where(Directory.Exists)
                .SelectMany(r => Directory.GetFiles(r, "*.asmdef", SearchOption.AllDirectories)).Select(p => p.Replace('\\', '/'))
                .Distinct().OrderBy(p => p, StringComparer.Ordinal).ToList();

        // The loaded assemblies of those asmdefs (by the asmdef's name)
        public static List<Assembly> RuntimeAssemblies()
        {
            var names = new HashSet<string>(RuntimeAsmdefs().Select(AsmdefName));
            return AppDomain.CurrentDomain.GetAssemblies().Where(a => names.Contains(a.GetName().Name))
                .OrderBy(a => a.GetName().Name, StringComparer.Ordinal).ToList();
        }

        // The "name" of an asmdef file
        public static string AsmdefName(string asmdefPath)
        {
            var match = System.Text.RegularExpressions.Regex.Match(File.ReadAllText(asmdefPath), "\"name\"\\s*:\\s*\"([^\"]+)\"");
            return match.Success ? match.Groups[1].Value : "";
        }
    }
}
