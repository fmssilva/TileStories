using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The preview owner moved from Card into Media (MD-574).
    // Same names and GUIDs, Media's namespace, nothing left in Card.
    [Category("Media")]
    public class MediaPreviewMoveTests
    {
        // The twelve files and the material, with the GUIDs they had in Card (a reference by GUID keeps working)
        private static readonly (string Path, string Guid)[] Moved =
        {
            (FrameworkPaths.BlocksPreview + "/CardPreviewService.cs", "8714498843d667f47b1d56256f48c161"),
            (FrameworkPaths.BlocksPreview + "/CardPreviewStage.cs", "c84332d07a9acd64181a03b9a899c4c9"),
            (FrameworkPaths.BlocksPreview + "/CardPreviewStage.Handles.cs", "731ea8daa95ac384aa2865134fb6e81d"),
            (FrameworkPaths.BlocksPreview + "/DeviceAttitude.cs", "9dcaee99b1a25df4faf67b682d83d7ff"),
            (FrameworkPaths.BlocksPreview + "/ICardPreview.cs", "dfbbb181aa006214e811af637832fd9b"),
            (FrameworkPaths.BlocksPreview + "/IPreviewStage.cs", "f3b0a721c282dbd4889f46f418980e65"),
            (FrameworkPaths.MediaRoot + "/Runtime/Rules/Preview/EquirectRule.cs", "7c0ee21ea6461354f823d594315bc91b"),
            (FrameworkPaths.MediaRoot + "/Runtime/Rules/Preview/ModelFitRule.cs", "9a2c22278ffaae8449dd70c46591df13"),
            (FrameworkPaths.MediaRoot + "/Runtime/Rules/Preview/PanoramaGyroRule.cs", "576fe9c1a20c9104fb8c0c5861fd5bcd"),
            (FrameworkPaths.MediaRoot + "/Runtime/Rules/Preview/PanoramaSphereRule.cs", "3149ba78c999f344aa180fbd30d7e53a"),
            (FrameworkPaths.MediaRoot + "/Runtime/Rules/Preview/PanoramaViewRule.cs", "5ea556b81da15f2488df30650d3ba68b"),
            (FrameworkPaths.MediaRoot + "/Runtime/Rules/Preview/TurntableRule.cs", "72ba2ccb6c663b74388fa306d3c1f9fd"),
            (FrameworkPaths.FrameworkResources + "/PanoramaUnlit.mat", "9a70754d209df694a8f7156046be8577"),
        };

        [Test]
        public void EveryMovedFile_KeepsItsGuid_AtItsMediaPath()
        {
            foreach (var (path, guid) in Moved)
                Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets), path);
        }

        [Test]
        public void ThePreviewTypes_LiveInMedia()
        {
            foreach (var type in new[] { typeof(CardPreviewService), typeof(CardPreviewStage), typeof(DeviceAttitude), typeof(ICardPreview),
                         typeof(ICardPreviewSlot), typeof(IPreviewStage), typeof(IPreviewHandle), typeof(EquirectRule), typeof(ModelFitRule),
                         typeof(PanoramaGyroRule), typeof(PanoramaSphereRule), typeof(PanoramaViewRule), typeof(TurntableRule),
                         typeof(TurntableState), typeof(PanoramaViewState), typeof(ModelFitMode) })
            {
                Assert.AreEqual("TileStories.Media", type.Namespace, type.Name);
                Assert.AreEqual("TileStories.Media", type.Assembly.GetName().Name, type.Name);
            }
        }

        [Test]
        public void NothingStaysInCard_AndTheMaterialLoadsByItsName()
        {
            foreach (string old in new[] { "/Runtime/Preview", "/Runtime/Rules/Preview", "/Runtime/Resources" })
                Assert.IsFalse(Directory.Exists(FrameworkPaths.CardRoot + old), FrameworkPaths.CardRoot + old);
            var material = Resources.Load<Material>("TileStories/PanoramaUnlit");
            Assert.IsNotNull(material);
            Assert.AreEqual(Moved.Last().Path, AssetDatabase.GetAssetPath(material));
        }
    }
}
