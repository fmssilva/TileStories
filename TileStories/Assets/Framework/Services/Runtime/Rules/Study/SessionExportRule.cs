using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    // Which files Export sessions shares: the session files only, newest first.
    // A file is a session file when SessionLineRule.FileName of a valid session id gives its name; a slice file, a crash report or
    // any other file in the folder is never shared. Pure: the listing is handed in.
    public static class SessionExportRule
    {
        private const string Probe = "\u0001";

        // The session files of a folder's listing (name, last write time), newest first, then by name
        public static IReadOnlyList<string> Files(IEnumerable<(string Name, DateTime WrittenUtc)> listing) =>
            (listing ?? Enumerable.Empty<(string, DateTime)>())
                .Where(f => SessionIdRule.IsValid(SessionIdOf(f.Name)))
                .OrderByDescending(f => f.WrittenUtc).ThenBy(f => f.Name, StringComparer.Ordinal)
                .Select(f => f.Name).ToList();

        // The session id a file name holds; "" when the name is not a session file's
        public static string SessionIdOf(string fileName)
        {
            string[] around = SessionLineRule.FileName(Probe).Split(new[] { Probe }, StringSplitOptions.None);
            string name = fileName ?? "";
            if (name.Length <= around[0].Length + around[1].Length) return "";
            if (!name.StartsWith(around[0], StringComparison.Ordinal) || !name.EndsWith(around[1], StringComparison.Ordinal)) return "";
            return name.Substring(around[0].Length, name.Length - around[0].Length - around[1].Length);
        }
    }
}
