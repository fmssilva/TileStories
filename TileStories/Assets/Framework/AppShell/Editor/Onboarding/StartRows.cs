using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;

namespace TileStories.Editor
{
    // App > 1.3.2 Start's Editor lists: the pictures Start can stand on.
    // The part ap:start is drawn from the index (its rows are bound by `field` to app/screens.json); this is the one list the
    // index cannot hold: the wall's own pictures (the images of its media folder, a path under it without the extension), after
    // the framework's stock tile picture (the empty value).
    public static class StartRows
    {
        public const string Pictures = "Screens.Pictures";
        public const string StockName = "The framework's tile picture";
        public const string MediaRootField = "wall:media_resources_path";
        private const string ImagesFolder = "images";

        [EditorRowOptions(Pictures)]
        private static IReadOnlyList<EditorIndex.Option> PictureOptions(EditorPartContext ctx, EditorIndex.Row row) =>
            PicturesOf(ctx.Field(MediaRootField)?.Get() as string, Path.GetDirectoryName(ctx.DataFolder ?? "")?.Replace('\\', '/'));

        // The stock picture, then every image under a Resources/<mediaRoot>/images folder of the app's folder, by name
        public static IReadOnlyList<EditorIndex.Option> PicturesOf(string mediaRoot, string appFolder)
        {
            var options = new List<EditorIndex.Option> { new EditorIndex.Option("", StockName) };
            mediaRoot = (mediaRoot ?? "").Trim().Trim('/');
            if (mediaRoot == "" || string.IsNullOrEmpty(appFolder) || !AssetDatabase.IsValidFolder(appFolder)) return options;
            string marker = "/Resources/" + mediaRoot + "/";
            var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { appFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.Contains(marker + ImagesFolder + "/"))
                .Select(p => p.Substring(p.IndexOf(marker, System.StringComparison.Ordinal) + marker.Length))
                .Select(p => Path.ChangeExtension(p, null).Replace('\\', '/'))
                .Distinct().OrderBy(p => p, System.StringComparer.Ordinal);
            foreach (string path in paths) options.Add(new EditorIndex.Option(path, Path.GetFileName(path)));
            return options;
        }
    }
}
