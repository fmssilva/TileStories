using TileStories.Services;

namespace TileStories.Tests
{
    // PUBLIC: the tests' table of asset paths, beside FrameworkPaths (the Framework's assets) and EditorPaths (the Editor's): the
    // tests' own folders and the wall every framework test stands on, the LivingRoom (00-process "Real fixtures, one home"). A test
    // names a test folder or the wall's files only through here, so a moved folder is one change, not one per fixture (_6.0 M0).
    public static class TestPaths
    {
        // - the tests' own folders: the shared kit, the domains' EditMode folders that tests name, and the Live fixtures
        public const string TestKitEditMode = FrameworkPaths.Framework + "/TestKit/EditMode";
        public const string TestKitPlayMode = FrameworkPaths.Framework + "/TestKit/PlayMode";
        public const string ServicesTestsEditMode = FrameworkPaths.ServicesRoot + "/Tests/EditMode";
        public const string CardTestsEditMode = FrameworkPaths.CardRoot + "/Tests/EditMode";
        public const string PoiEditorTestsEditMode = FrameworkPaths.Framework + "/PoiEditor/Tests/EditMode";
        public const string TestsLive = FrameworkPaths.CardRoot + "/Tests/Live";

        // - the wall the framework's tests stand on
        public const string Wall = "LivingRoom";
        public const string WallFolder = FrameworkPaths.Apps + "/" + Wall;
        public const string WallData = WallFolder + "/Data";
        public const string WallScene = WallFolder + "/" + Wall + "Scene.unity";
        public const string WallCardMedia = WallFolder + "/Resources/" + Wall + "/CardMedia";
        // - the wall's voice packs (git-ignored, made by VoicePackImporter): <set>/<lang>/<key>.mp3 + manifest.json
        public const string WallVoice = WallFolder + "/Content/Voice";
    }
}
