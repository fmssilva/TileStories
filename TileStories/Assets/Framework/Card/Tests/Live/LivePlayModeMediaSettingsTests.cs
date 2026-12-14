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
    // The real wall scene in Play Mode, the window's own push (LivePlayModeConfigPush over the Media applier) with the wall's documents held in
    // memory (nothing is written to the LivingRoom's Data): the App tab's column count (app/media.json, 1.2.12) reaches the session's
    // MediaService.Settings, this wall's own (media-kit.json, 3.1.8) wins over it, and clearing the wall's gives the App tab's back
    // (the U-MD1b carry-over: the push into Settings, proved in Play Mode)
    [Category("Card")]
    [Category("Media")]
    public class LivePlayModeMediaSettingsTests
    {
        private WallSession _session;

        private IEnumerator StartTheWall()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(TestPaths.WallScene, new LoadSceneParameters(LoadSceneMode.Single));
            // - a scene saved while the POI Editor's rig was populated holds its stand-in markers; the visitor's app never does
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

            // - the first push of a Play session applies every domain once: the wall as it ships, no media kit values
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
