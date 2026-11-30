namespace TileStories.Editor
{
    // The Editor's table of asset paths, beside the runtime's FrameworkPaths: the Editor's own folders and icons, and the wall the POI
    // Editor opens by default (the one wall it knows by name today). An Editor tool or an EditMode test names an Editor folder or asset
    // only through here, so moving a folder changes this file and FrameworkPaths, not the call sites (_6.0 M0).
    public static class EditorPaths
    {
        // - the Editor's folders
        public const string Root = FrameworkPaths.Framework + "/Editor";
        public const string PoiEditor = Root + "/POIEditor";
        public const string PoiEditorGlobalScene = PoiEditor + "/GlobalScene";
        public const string PoiEditorPopups = PoiEditor + "/Shared/Popups";

        // - the POI Editor's icons
        public const string InfoIcon = PoiEditor + "/Shared/Icons/info-icon.png";
        public const string SelectIcon = PoiEditor + "/Shared/Icons/select.png";
        public const string DetailsIcon = PoiEditor + "/Shared/Icons/details.png";
        public const string EditIcon = PoiEditor + "/SpecificMarker/Icons/edit-icon.png";
        public const string FocusIcon = PoiEditor + "/SpecificMarker/Icons/focus-icon.png";
        public const string AddIcon = PoiEditor + "/SpecificMarker/Icons/add-icon.png";

        // - the wall the POI Editor opens when no other is chosen, and the shipped texts the font atlases are built from
        public const string DefaultWall = "LivingRoom";
        public const string DefaultWallFolder = FrameworkPaths.Apps + "/" + DefaultWall;
        public const string DefaultWallConfig = DefaultWallFolder + "/config.json";
        public const string DefaultWallStreamingConfig = FrameworkPaths.StreamingAssets + "/" + DefaultWall + "/config.json";
        public const string DefaultWallCardStrings = DefaultWallFolder + "/Resources/" + DefaultWall + "/" + DefaultWall + "CardStrings.asset";
    }
}
