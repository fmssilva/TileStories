namespace TileStories
{
    // The one table of the Framework's asset paths (project-relative, as AssetDatabase and File read them from the project root).
    // Every Editor tool, harness and test that names a Framework folder or asset reads it here, so moving a folder is a change to
    // this file and not to a hundred call sites (_6.0 M0). Only the Framework's own folders and the generic roots of the walls live
    // here: a wall's name never does (10-structure 1.1). The Editor's own folders: EditorPaths; the tests' folders and the wall they
    // stand on: TestPaths. Resources.Load paths are not here: they are relative to a Resources folder and survive a move by design.
    public static class FrameworkPaths
    {
        // - the roots
        public const string Framework = "Assets/Framework";
        public const string Runtime = Framework + "/Runtime";
        public const string Dev = "Assets/Dev";
        public const string Apps = "Assets/Apps";
        public const string StreamingAssets = "Assets/StreamingAssets";

        // - the runtime's folders
        public const string Blocks = Runtime + "/Blocks";
        public const string BlocksAr = Blocks + "/Ar";
        public const string BlocksPreview = Blocks + "/Preview";
        public const string BlocksState = Blocks + "/State";
        public const string DevTools = Runtime + "/DevTools";
        public const string FrameworkResources = Runtime + "/Resources/TileStories";
        public const string Ui = Runtime + "/UI";
        public const string UiBlocks = Ui + "/Blocks";
        public const string UiComponents = Ui + "/Components";
        public const string UiShared = Ui + "/Shared";
        public const string LookKit = Ui + "/LookKit";
        public const string Theme = Ui + "/Theme";
        public const string ThemeGenerated = Theme + "/Generated";
        public const string ThemeFonts = Theme + "/Fonts";
        public const string Cards = Ui + "/Screen/Cards";
        public const string Search = Ui + "/Screen/Search";
        public const string Zoom = Ui + "/Screen/Zoom";
        public const string Markers = Ui + "/World/Markers";

        // - the runtime's assets
        public const string ThemeDefaultAsset = FrameworkResources + "/Themes/Theme.default.asset";
        public const string ThemeDefaultUss = ThemeGenerated + "/Theme.default.uss";
        public const string ThemeTss = Theme + "/TileStoriesTheme.tss";
        public const string PanelSettings = UiShared + "/PanelSettings.asset";
        public const string ComponentsUss = UiComponents + "/Components.uss";
        public const string CardStrings = Cards + "/CardStrings.asset";
        public const string CardTokensUss = Cards + "/CardTokens.uss";
        public const string PoiCardUss = Cards + "/PoiCard.uss";
        public const string ZoomControlUxml = Zoom + "/ZoomControlView.uxml";
        public const string ZoomControlUss = Zoom + "/ZoomControlView.uss";
        public const string MarkerPrefab = Markers + "/POI_Marker.prefab";
        public const string ClusterPrefab = Markers + "/POI_Cluster.prefab";
        public const string MarkerIconLibrary = Markers + "/IconLibrary.asset";
        public const string MarkerFontLibrary = Markers + "/FontLibrary.asset";
        public const string MarkerSymbolCircle = Markers + "/SymbolCircle.png";
        public const string MarkerFontOswaldBold = Markers + "/Fonts/Oswald Bold SDF.asset";
        public const string MarkerFontRobotoBold = Markers + "/Fonts/Roboto-Bold SDF.asset";
        public const string GalleryVideo = DevTools + "/GalleryVideo";

        // - the Phase A galleries (40-testing 4.4)
        public const string CardGalleryScene = Dev + "/CardGallery/CardGalleryScene.unity";
        public const string CardNavGalleryScene = Dev + "/CardNavGallery/CardNavGalleryScene.unity";
        public const string GalleryBackdrop = Dev + "/MarkerGallery/Backdrops/backdrop.png";
    }
}
