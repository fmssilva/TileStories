namespace TileStories.Tests
{
    // PUBLIC: the tests' table of asset paths, beside FrameworkPaths (the Framework's assets) and EditorPaths (the Editor's): the
    // tests' own folders and the wall every framework test stands on, the LivingRoom (00-process "Real fixtures, one home"). A test
    // names a test folder or the wall's files only through here, so a moved folder is one change, not one per fixture (_6.0 M0).
    public static class TestPaths
    {
        // - the tests' own folders
        public const string Tests = FrameworkPaths.Framework + "/Tests";
        public const string TestsEditor = Tests + "/Editor";
        public const string TestsRuntime = Tests + "/Runtime";
        public const string TestsLive = TestsEditor + "/Live";

        // - the wall the framework's tests stand on
        public const string Wall = "LivingRoom";
        public const string WallFolder = FrameworkPaths.Apps + "/" + Wall;
        public const string WallConfig = WallFolder + "/config.json";
        public const string WallStreamingConfig = FrameworkPaths.StreamingAssets + "/" + Wall + "/config.json";
        public const string WallScene = WallFolder + "/" + Wall + "Scene.unity";
        public const string WallCardMedia = WallFolder + "/Resources/" + Wall + "/CardMedia";
    }
}
