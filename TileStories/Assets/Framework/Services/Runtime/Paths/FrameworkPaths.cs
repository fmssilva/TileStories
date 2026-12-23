// The one table of the Framework's asset paths
// Project-relative, as AssetDatabase and File read them; every Editor tool, harness and test that names a Framework folder
// or asset reads it here, so moving a folder is a change to this file only (_6.0 M0).
namespace TileStories.Services
{
    public static class FrameworkPaths
    {
        public const string Framework = "Assets/Framework";
        public const string Apps = "Assets/Apps";
        public const string StreamingAssets = "Assets/StreamingAssets";

        public const string ServicesRoot = Framework + "/Services";
        public const string WallRoot = Framework + "/Wall";
        public const string WallTimeRoot = Framework + "/WallTime";
        public const string FindRoot = Framework + "/Find";
        public const string CardRoot = Framework + "/Card";
        public const string GuideRoot = Framework + "/Guide";
        public const string MediaRoot = Framework + "/Media";
        public const string AppShellRoot = Framework + "/AppShell";
        public const string DevTools = Framework + "/DevTools";
        public const string WallDev = WallRoot + "/Dev";
        public const string CardDev = CardRoot + "/Dev";

        public const string Blocks = CardRoot + "/Runtime/Blocks";
        public const string BlocksAr = CardRoot + "/Runtime/ArPlacement";
        public const string BlocksPreview = MediaRoot + "/Runtime/Preview";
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
        public const string Markers = WallRoot + "/Runtime/Markers/World";

        public static readonly string[] CardViewFolders =
        {
            Cards, CardNavigation, CardRoot + "/Runtime/Audio/Screen", CardRoot + "/Runtime/Video/Screen", BlocksAr,
            CardRoot + "/Runtime/Rules/ArPlacement", BlocksPreview, MediaRoot + "/Runtime/Rules/Preview", UiComponents,
        };

        public const string ThemeDefaultAsset = FrameworkResources + "/Themes/Theme.default.asset";
        public const string ThemeDefaultUss = ThemeGenerated + "/Theme.default.uss";
        public const string ThemeTss = Theme + "/TileStoriesTheme.tss";
        public const string PanelSettings = UiShared + "/PanelSettings.asset";
        public const string ComponentsUss = UiComponents + "/Components.uss";
        public const string ElementTokensUss = UiComponents + "/ElementTokens.uss";
        public const string CardTokensUss = Cards + "/CardTokens.uss";
        public const string PoiCardUss = Cards + "/PoiCard.uss";
        public const string MarkerPrefab = Markers + "/POI_Marker.prefab";
        public const string ClusterPrefab = Markers + "/POI_Cluster.prefab";
        public const string MarkerIconLibrary = Markers + "/IconLibrary.asset";
        public const string MarkerFontLibrary = Markers + "/FontLibrary.asset";
        public const string MarkerSymbolCircle = Markers + "/SymbolCircle.png";
        public const string MarkerFontOswaldBold = Markers + "/Fonts/Oswald Bold SDF.asset";
        public const string MarkerFontRobotoBold = Markers + "/Fonts/Roboto-Bold SDF.asset";
        public const string GalleryVideo = CardDev + "/GalleryVideo";

        public const string CardGalleryScene = CardDev + "/CardGallery/CardGalleryScene.unity";
        public const string ComponentGalleryScene = ServicesRoot + "/Dev/ComponentGallery/ComponentGalleryScene.unity";
        public const string CardNavGalleryScene = CardDev + "/CardNavGallery/CardNavGalleryScene.unity";
        public const string GalleryBackdrop = WallDev + "/MarkerGallery/Backdrops/backdrop.png";
    }
}
