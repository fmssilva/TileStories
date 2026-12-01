using TileStories.Services;

namespace TileStories.Editor
{
    // The Editor's table of asset paths, beside the runtime's FrameworkPaths: the Editor's own folders and icons, and the wall the POI
    // Editor opens by default (the one wall it knows by name today). An Editor tool or an EditMode test names an Editor folder or asset
    // only through here, so moving a folder changes this file and FrameworkPaths, not the call sites (_6.0 M0).
    public static class EditorPaths
    {
        // - the Editor's folders: the Editor assembly's home (the POI Editor) and every domain's Editor folder in that assembly
        public const string Root = FrameworkPaths.Framework + "/PoiEditor/Editor";
        public static readonly string[] EditorRoots =
        {
            Root, FrameworkPaths.ServicesRoot + "/Editor", FrameworkPaths.WallRoot + "/Editor", FrameworkPaths.WallTimeRoot + "/Editor", FrameworkPaths.CardRoot + "/Editor",
            FrameworkPaths.GuideRoot + "/Editor", FrameworkPaths.AppShellRoot + "/Editor",
        };
        public const string PoiEditor = Root;
        // The POI Editor's one tree (tabs, nodes, rows, parts): the outline draws it, render_index.py writes EDITOR_INDEX.md from it
        public const string EditorIndex = FrameworkPaths.Framework + "/PoiEditor/EditorIndex.json";
        public const string PoiEditorGlobalScene = PoiEditor + "/MarkerConfig";
        public const string PoiEditorPopups = PoiEditor + "/Popups";

        // - the POI Editor's icons
        public const string InfoIcon = PoiEditor + "/Kit/Icons/info-icon.png";
        public const string SelectIcon = PoiEditor + "/Kit/Icons/select.png";
        public const string DetailsIcon = PoiEditor + "/Kit/Icons/details.png";
        public const string EditIcon = PoiEditor + "/Places/Icons/edit-icon.png";
        public const string FocusIcon = PoiEditor + "/Places/Icons/focus-icon.png";
        public const string AddIcon = PoiEditor + "/Places/Icons/add-icon.png";

        // - the wall the POI Editor opens when no other is chosen, and the shipped texts the font atlases are built from
        public const string DefaultWall = "LivingRoom";
        public const string DefaultWallFolder = FrameworkPaths.Apps + "/" + DefaultWall;
        public const string DefaultWallData = DefaultWallFolder + "/Data";
        public const string DefaultWallCardStrings = DefaultWallFolder + "/Resources/" + DefaultWall + "/" + DefaultWall + "CardStrings.asset";

        // - the device builds' output, next to Assets/ (git-ignored by the project's /[Bb]uilds/ line)
        public const string AndroidBuilds = "Builds/Android";

        // - the Lab's rendered voice lines (voicesets.js and one folder of clips per set), outside the Unity project: the source the
        //   voice packs are made from (VoicePackImporter)
        public const string VoicebenchOut = "../proj_guides/_4.2_TileStories_Lab/voicebench/out";
    }
}
