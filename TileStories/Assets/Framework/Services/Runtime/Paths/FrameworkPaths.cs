namespace TileStories.Services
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
        public const string Apps = "Assets/Apps";
        public const string StreamingAssets = "Assets/StreamingAssets";

        // - the domains' roots (10-structure 5) and their dev folders
        public const string ServicesRoot = Framework + "/Services";
        public const string WallRoot = Framework + "/Wall";
        public const string WallTimeRoot = Framework + "/WallTime";
        public const string FindRoot = Framework + "/Find";
        public const string CardRoot = Framework + "/Card";
        public const string GuideRoot = Framework + "/Guide";
        public const string AppShellRoot = Framework + "/AppShell";
        public const string DevTools = Framework + "/DevTools";
        public const string WallDev = WallRoot + "/Dev";
        public const string CardDev = CardRoot + "/Dev";

        // - every folder of the runtime's code, one or more per domain: a scan of "the runtime's sources" reads all of them
        public static readonly string[] RuntimeRoots =
        {
            ServicesRoot + "/LookKit", ServicesRoot + "/Runtime", WallRoot + "/Runtime", WallTimeRoot + "/Runtime", FindRoot + "/Runtime", CardRoot + "/Runtime",
            GuideRoot + "/Runtime", AppShellRoot + "/Runtime", DevTools, WallDev, FindRoot + "/Dev", CardDev,
        };

        // - the runtime's folders
        public const string Blocks = CardRoot + "/Runtime/Blocks";
        public const string BlocksAr = CardRoot + "/Runtime/ArPlacement";
        public const string BlocksPreview = CardRoot + "/Runtime/Preview";
        public const string BlocksState = ServicesRoot + "/Runtime/Saves";
        public const string FrameworkResources = ServicesRoot + "/Runtime/Resources/TileStories";
        public const string UiBlocks = CardRoot + "/Runtime/Blocks";
        public const string UiComponents = CardRoot + "/Runtime/Elements";
        public const string UiShared = ServicesRoot + "/Runtime/Ui/Shared";
        public const string UiFrames = ServicesRoot + "/Runtime/Ui/Frames";
        public const string LookKit = ServicesRoot + "/LookKit";
        public const string Theme = ServicesRoot + "/Runtime/Ui/Theme";
        public const string ThemeGenerated = Theme + "/Generated";
        public const string ThemeFonts = Theme + "/Fonts";
        public const string Cards = CardRoot + "/Runtime/Sheet/Screen";
        public const string CardNavigation = CardRoot + "/Runtime/Navigation/Screen";
        public const string Search = FindRoot + "/Runtime/Screen/Search";
        public const string Zoom = WallRoot + "/Runtime/Zoom/Screen";
        public const string Markers = WallRoot + "/Runtime/Markers/World";

        // - the card's view folders (the sheet, its navigation, audio and video screens, AR, preview, the elements); each block family
        //   folder under UiBlocks joins them where a scan reads "the card's views"
        public static readonly string[] CardViewFolders =
        {
            Cards, CardNavigation, CardRoot + "/Runtime/Audio/Screen", CardRoot + "/Runtime/Video/Screen", BlocksAr,
            CardRoot + "/Runtime/Rules/ArPlacement", BlocksPreview, CardRoot + "/Runtime/Rules/Preview", UiComponents,
        };

        // - the runtime's assets
        public const string ThemeDefaultAsset = FrameworkResources + "/Themes/Theme.default.asset";
        public const string ThemeDefaultUss = ThemeGenerated + "/Theme.default.uss";
        public const string ThemeTss = Theme + "/TileStoriesTheme.tss";
        public const string PanelSettings = UiShared + "/PanelSettings.asset";
        public const string ComponentsUss = UiComponents + "/Components.uss";
        public const string CardStrings = ServicesRoot + "/Runtime/Words/CardStrings.asset";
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
        public const string GalleryVideo = CardDev + "/GalleryVideo";

        // - the Phase A galleries (40-testing 4.4)
        public const string CardGalleryScene = CardDev + "/CardGallery/CardGalleryScene.unity";
        public const string CardNavGalleryScene = CardDev + "/CardNavGallery/CardNavGalleryScene.unity";
        public const string GalleryBackdrop = WallDev + "/MarkerGallery/Backdrops/backdrop.png";
    }
}
