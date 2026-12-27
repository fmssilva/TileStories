// The real wall scene contains the LOD pipeline, wired to the wall
// Every LOD test builds its own objects in code, so this contract keeps the shipped scene's LODController
// wired to its WallSession, and proves the camera zoom rig is gone.
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Find;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class LivingRoomSceneWiringTests
    {
        private const string ScenePath = TestPaths.WallScene;
        private const string ClusterPrefabPath = FrameworkPaths.ClusterPrefab;

        private static T Only<T>(Scene scene) where T : Component
        {
            var found = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).ToArray();
            Assert.AreEqual(1, found.Length, "the wall scene must hold exactly one " + typeof(T).Name);
            return found[0];
        }

        private static Object Ref(Object component, string field) =>
            new SerializedObject(component).FindProperty(field).objectReferenceValue;

        [Test]
        public void LivingRoomScene_HasTheLodPipeline_WiredToTheWall_AndNoZoomRig()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = !scene.isLoaded;
            if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                var wall = Only<WallSession>(scene);

                var lod = Only<LODController>(scene);
                Assert.AreSame(wall.gameObject, lod.gameObject, "LODController sits on the WallSession object");
                Assert.AreSame(wall, Ref(lod, "_wallSession"), "LODController reads this wall's markers and settings");
                Assert.AreEqual(AssetDatabase.LoadAssetAtPath<GameObject>(ClusterPrefabPath), Ref(lod, "_clusterPrefab"),
                    "LODController can build clusters (POI_Cluster prefab assigned)");

                Assert.IsFalse(scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Any(t => t.name == "ZoomRig"),
                    "no camera zoom rig: the camera's field of view is always the lens's");
            }
            finally
            {
                if (openedHere) EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void LivingRoomScene_HasThePoiCard_AboveTheSearchUi_WiredToTheWall()
        {
            var scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = !scene.isLoaded;
            if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                var wall = Only<WallSession>(scene);
                var card = Only<PoiCardHost>(scene);
                Assert.AreEqual("PoiCard", card.gameObject.name);
                Assert.AreSame(wall, Ref(card, "wallSession"), "the card shows this wall's POIs");
                Assert.AreEqual(FrameworkPaths.CardTokensUss, AssetDatabase.GetAssetPath(Ref(card, "tokens")));
                Assert.AreEqual(FrameworkPaths.PoiCardUss, AssetDatabase.GetAssetPath(Ref(card, "cardStyle")));
                Assert.IsNotNull(WordFileSet.Load(), "the card's UI texts come from the framework's word files, loaded by name (+ the wall's own wording)");

                var cardDocument = card.GetComponent<UIDocument>();
                var searchDocument = Only<SearchUIHost>(scene).GetComponent<UIDocument>();
                Assert.AreSame(Only<SearchUIHost>(scene), Ref(card, "searchUI"), "the card tells this scene's search UI when it covers the top (6C)");
                Assert.AreSame(searchDocument.panelSettings, cardDocument.panelSettings, "one shared runtime panel");
                Assert.AreEqual(ScreenStackId.Card, card.GetComponent<ScreenSeat>().Layer, "the card sits on the screen stack's card row");
                Assert.AreEqual(ScreenStackId.Ui, searchDocument.GetComponent<ScreenSeat>().Layer, "the search UI sits on the screen stack's UI row");
                Assert.Greater(ScreenStack.Of(ScreenStackId.Card), ScreenStack.Of(ScreenStackId.Ui), "the card draws above the search UI");
            }
            finally
            {
                if (openedHere) EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void BothCardHosts_AddEveryBlockStylesheet_InTheSameOrder()
        {
            const string cards = FrameworkPaths.Cards;
            const string blocks = FrameworkPaths.UiBlocks;
            const string components = FrameworkPaths.UiComponents;
            var onDisk = new[] { cards, FrameworkPaths.CardNavigation, blocks, components }.SelectMany(folder => System.IO.Directory.GetFiles(folder, "*.uss", System.IO.SearchOption.AllDirectories))
                .Select(p => p.Replace('\\', '/'))
                .Where(p => p != cards + "/CardTokens.uss" && p != cards + "/PoiCard.uss")
                .Where(p => p != FrameworkPaths.ElementTokensUss)
                .OrderBy(p => p).ToList();
            StringAssert.Contains("@import url(\"ElementTokens.uss\")", System.IO.File.ReadAllText(FrameworkPaths.ComponentsUss),
                "the element tokens come with the components' sheet (AT-49), so no host lists them");
            Assert.GreaterOrEqual(onDisk.Count, 5, "not vacuous: CardParts + the About, Stories, Visit and Meta families");

            foreach (var (path, type) in new[]
            {
                (ScenePath, typeof(PoiCardHost)), (FrameworkPaths.CardGalleryScene, typeof(CardGalleryHarness)),
                (FrameworkPaths.CardNavGalleryScene, typeof(CardGalleryHarness)),
            })
            {
                var scene = SceneManager.GetSceneByPath(path);
                bool openedHere = !scene.isLoaded;
                if (openedHere) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                try
                {
                    var host = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren(type, true)).Single();
                    var list = new SerializedObject(host).FindProperty("blockStyles");
                    var wired = Enumerable.Range(0, list.arraySize).Select(i => AssetDatabase.GetAssetPath(list.GetArrayElementAtIndex(i).objectReferenceValue)).ToList();
                    var appSheets = wired.Where(w => w.StartsWith(FrameworkPaths.Apps + "/")).ToList();
                    var frameworkSheets = wired.Where(w => !w.StartsWith(FrameworkPaths.Apps + "/")).ToList();
                    CollectionAssert.AreEquivalent(onDisk, frameworkSheets, path + ": every block stylesheet, nothing missing or extra");
                    Assert.AreEqual(cards + "/CardParts.uss", wired[0], path + ": the shared parts first, the families after");
                    CollectionAssert.AreEqual(frameworkSheets.Concat(appSheets).ToList(), wired, path + ": the app's own sheets come after the framework's");
                    if (type == typeof(CardGalleryHarness)) CollectionAssert.IsEmpty(appSheets, "the framework's gallery names no app");
                }
                finally
                {
                    if (openedHere) EditorSceneManager.CloseScene(scene, true);
                }
            }
        }
    }
}
