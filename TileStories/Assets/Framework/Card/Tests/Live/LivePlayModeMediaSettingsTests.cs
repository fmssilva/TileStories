// Live Play Mode media kit: a push of app/media.json and media-kit.json reaches the running wall's MediaService.Settings
using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using TileStories.AppShell;
using TileStories.Media;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Card")]
    [Category("Media")]
    public class LivePlayModeMediaSettingsTests
    {
        private WallSession _session;

        private IEnumerator StartTheWall()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(TestPaths.WallScene, new LoadSceneParameters(LoadSceneMode.Single));
            var editorRig = GameObject.Find("POIEditorRig");
            if (editorRig != null) Object.Destroy(editorRig);
            for (int i = 0; i < 900 && (_session == null || _session.Config == null); i++)
            {
                _session = Object.FindFirstObjectByType<WallSession>();
                yield return null;
            }
            Assert.IsNotNull(_session, "the wall scene runs a WallSession");
            Assert.IsNotNull(_session.Config, "the wall loaded");
            for (int i = 0; i < 10; i++) yield return null;
        }

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        [UnityTest]
        public IEnumerator AnAppColumnCount_ReachesTheServicesSettings_TheWallsOwnWins_AndClearingItGivesTheAppsBack()
        {
            LogAssert.ignoreFailingMessages = true;
            Assert.IsFalse(UnityEditor.EditorApplication.isPlaying, "precondition: Edit Mode");
            yield return new EnterPlayMode(expectDomainReload: false);
            yield return Run();
            yield return new ExitPlayMode();
        }

        private IEnumerator Run()
        {
            yield return StartTheWall();
            var service = MediaService.Of(_session);
            var config = TestWall.Load();
            var documents = new TileStories.Editor.WallDocumentSet { Config = config };
            documents.FillMissing(AppDocumentFamilies.Build());

            LivePlayModeConfigPush.PushToRunningWall(config, null, documents);
            yield return Frames(3);
            Assert.AreEqual(TileStories.Data.MediaKitDefaults.Columns, service.Settings.gallery.columns, "the framework's columns until someone changes them");

            documents.Record(MediaRegistrations.AppMedia).gallery.columns = 3;
            LivePlayModeConfigPush.PushToRunningWall(config, new[] { MediaRegistrations.AppMedia.Path }, documents);
            yield return Frames(3);
            Assert.AreEqual(3, service.Settings.gallery.columns, "the App tab's change reached the running service");

            documents.Record(MediaRegistrations.Kit).changes.gallery.columns = 4;
            LivePlayModeConfigPush.PushToRunningWall(config, new[] { MediaRegistrations.Kit.Path }, documents);
            yield return Frames(3);
            Assert.AreEqual(4, service.Settings.gallery.columns, "this wall's own wins over the App tab's");

            documents.Record(MediaRegistrations.Kit).changes.gallery.columns = -1;
            LivePlayModeConfigPush.PushToRunningWall(config, new[] { MediaRegistrations.Kit.Path }, documents);
            yield return Frames(3);
            Assert.AreEqual(3, service.Settings.gallery.columns, "clearing the wall's change gives the App tab's back");

            documents.Record(MediaRegistrations.AppMedia).gallery.columns = -1;
            LivePlayModeConfigPush.PushToRunningWall(config, new[] { MediaRegistrations.AppMedia.Path }, documents);
            yield return Frames(3);
            Assert.AreEqual(TileStories.Data.MediaKitDefaults.Columns, service.Settings.gallery.columns, "and clearing the App tab's the framework's");
        }
    }
}
