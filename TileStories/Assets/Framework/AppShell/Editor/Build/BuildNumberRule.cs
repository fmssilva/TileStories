using System.Globalization;

namespace TileStories.Editor
{
    // The build number a device build carries (Android's versionCode): every event of the study names it.
    // The repository's commit count: it rises with every commit and needs no file of its own. Never below the number Player
    // Settings hold, and that number when git gives none. Pure: the count is handed in as git printed it.
    public static class BuildNumberRule
    {
        // gitCount: the output of `git rev-list --count HEAD` (null or not a number: no git); stored: Player Settings' number
        public static int Choose(string gitCount, int stored)
        {
            int floor = stored < 1 ? 1 : stored;
            return int.TryParse((gitCount ?? "").Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int count) && count > floor ? count : floor;
        }
    }
}
