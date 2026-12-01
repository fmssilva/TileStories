using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace TileStories.Editor
{
    // One packed asset of a build: where it came from and the bytes it takes in the build
    public readonly struct PackedEntry
    {
        public readonly string SourcePath;
        public readonly ulong Bytes;

        public PackedEntry(string sourcePath, ulong bytes)
        {
            SourcePath = sourcePath;
            Bytes = bytes;
        }
    }

    // The device build's size report as text: the package's size against the store's base limit, the packed bytes by top folder
    // (Framework domains and walls by name) and the biggest assets. Pure: the build script hands it the numbers.
    public static class BuildSizeReport
    {
        // Google Play's base download limit for an .apk / base module (the plan's migration checklist)
        public const ulong StoreBaseLimitBytes = 150UL * 1024 * 1024;
        public const int BiggestShown = 40;

        // The report's text
        public static string Text(string packagePath, ulong packageBytes, IReadOnlyList<PackedEntry> packed)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Build size report");
            sb.AppendLine("Package: " + packagePath);
            sb.AppendLine("Package size: " + Mb(packageBytes) + " (" + Percent(packageBytes, StoreBaseLimitBytes) + " of the store's 150 MB base limit)");
            ulong total = (ulong)packed.Sum(p => (decimal)p.Bytes);
            sb.AppendLine("Packed assets: " + packed.Count + ", " + Mb(total) + " before compression");
            sb.AppendLine();
            sb.AppendLine("By folder:");
            foreach (var group in ByFolder(packed))
                sb.AppendLine("  " + Mb(group.Value).PadLeft(10) + "  " + group.Key);
            sb.AppendLine();
            sb.AppendLine("Biggest " + BiggestShown + " (a source's packed parts added up):");
            foreach (var p in BySource(packed).Take(BiggestShown))
                sb.AppendLine("  " + Mb(p.Value).PadLeft(10) + "  " + p.Key);
            return sb.ToString().Replace("\r\n", "\n");   // LF on every machine (AppendLine writes the OS's)
        }

        // Packed bytes per source asset (a model's meshes and textures are one source), biggest first
        public static IReadOnlyList<KeyValuePair<string, ulong>> BySource(IEnumerable<PackedEntry> packed) =>
            packed.GroupBy(p => string.IsNullOrEmpty(p.SourcePath) ? "(built-in)" : p.SourcePath)
                .Select(g => new KeyValuePair<string, ulong>(g.Key, (ulong)g.Sum(p => (decimal)p.Bytes)))
                .OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key, System.StringComparer.Ordinal)
                .ToList();

        // Packed bytes per folder group, biggest first: Assets/Framework/<Domain>, Assets/Apps/<Wall>, another Assets/<Folder>,
        // Packages/<name>, or "(built-in)" for what has no source path
        public static IReadOnlyList<KeyValuePair<string, ulong>> ByFolder(IEnumerable<PackedEntry> packed) =>
            packed.GroupBy(p => FolderOf(p.SourcePath))
                .Select(g => new KeyValuePair<string, ulong>(g.Key, (ulong)g.Sum(p => (decimal)p.Bytes)))
                .OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key)
                .ToList();

        // The folder group of one source path
        public static string FolderOf(string sourcePath)
        {
            if (string.IsNullOrEmpty(sourcePath)) return "(built-in)";
            string[] parts = sourcePath.Replace('\\', '/').Split('/');
            if (parts.Length >= 3 && parts[0] == "Assets" && (parts[1] == "Framework" || parts[1] == "Apps"))
                return parts[0] + "/" + parts[1] + "/" + parts[2];
            if (parts.Length >= 2 && (parts[0] == "Assets" || parts[0] == "Packages")) return parts[0] + "/" + parts[1];
            return parts[0];
        }

        // Bytes as "12.34 MB"
        public static string Mb(ulong bytes) => (bytes / (1024.0 * 1024.0)).ToString("0.00", CultureInfo.InvariantCulture) + " MB";

        private static string Percent(ulong part, ulong whole) =>
            (whole == 0 ? 0 : part * 100.0 / whole).ToString("0", CultureInfo.InvariantCulture) + " %";
    }
}
