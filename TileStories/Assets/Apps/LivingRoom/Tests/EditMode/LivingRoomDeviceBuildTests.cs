using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace TileStories.LivingRoom.Tests
{
    // What the LivingRoom ships to a device (M1 part 2): the room scan is an Editor and PlayMode test fixture only. It
    // sits in a Resources folder under an Editor folder, which Unity strips from every player build, while Resources.Load
    // still finds it in the Editor by the same media key (the Lamp's block_59, the card's PlayMode tests). It packed to
    // 305 MB of the first device build's 405 MB; these tests keep it, and anything like it, out of the .apk.
    [Category("LivingRoom")]
    public class LivingRoomDeviceBuildTests
    {
        private const string RoomScanGuid = "38034f43d96bd9c4ab56026a01d4e3fe";
        private const string RoomScanResourcesPath = "LivingRoom/CardMedia/models/146267-LivingRoom2-tex";
        private const string AppFolder = "Assets/Apps/LivingRoom";
        // - the largest shipped file today is the 5.7 MB video; a file past this is a scan or a raw source, not card media
        private const long ShippedFileBudgetBytes = 8L * 1024 * 1024;

        // Check the scan's folder is an Editor folder's Resources, the one Resources Unity never packs into a player
        [Test]
        public void RoomScan_LivesInAnEditorOnlyResourcesFolder()
        {
            string path = AssetDatabase.GUIDToAssetPath(RoomScanGuid);
            Assert.IsNotEmpty(path, "the room scan (its .meta GUID) is missing from the project");
            StringAssert.Contains("/Editor/Resources/", path, "the room scan must stay out of device builds");
        }

        // Check the Editor and PlayMode still load the scan by the media key the Lamp's block_59 stores
        [Test]
        public void RoomScan_StillLoadsInTheEditorByItsMediaKey()
        {
            var scan = Resources.Load<GameObject>(RoomScanResourcesPath);
            Assert.IsNotNull(scan, "Resources.Load must find the scan in the Editor: Resources/" + RoomScanResourcesPath);
        }

        // Check no file in a shipped Resources folder of the app is big enough to be a scan or a raw source
        [Test]
        public void ShippedResources_HoldNoFileOverTheBudget()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", AppFolder));
            int shipped = 0;
            foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
            {
                string unix = file.Replace('\\', '/');
                if (unix.EndsWith(".meta") || !unix.Contains("/Resources/") || unix.Contains("/Editor/")) continue;
                shipped++;
                long bytes = new FileInfo(file).Length;
                Assert.LessOrEqual(bytes, ShippedFileBudgetBytes, unix.Substring(unix.IndexOf("/Assets/") + 1) + " ships in every device build");
            }
            Assert.Greater(shipped, 0, "no shipped Resources file found under " + AppFolder + " (the scan walked the wrong folder)");
        }
    }
}
