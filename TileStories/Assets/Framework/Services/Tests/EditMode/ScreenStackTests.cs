// The screen stack's rows, and every scene document seated by it.
// The rows run World < Ui < Card < Pages < Dev, the world's screen layer under every screen document; each scene's UIDocument saves order 0 and carries a ScreenSeat (its row), so no order lives in an asset (kit_lint §20, U-WORLD-LAYERS-1).
// The scenes: LivingRoom and the Panorama dev wall, read as text (no scene opened).
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    [Category("Services")]
    public class ScreenStackTests
    {
        private static readonly string[] Scenes = { "Assets/Apps/LivingRoom/LivingRoomScene.unity", "Assets/Apps/Panorama/Dev/PanoramaDevScene.unity" };
        private const string UiDocument = "m_Script: {fileID: 19102, guid: 0000000000000000e000000000000000";
        private static readonly Regex Doc = new(@"^--- !u!(\d+) &(-?\d+)[^\n]*\n", RegexOptions.Multiline);

        [Test]
        public void TheRows_RunInOrder_TheWorldUnderEveryScreenDocument()
        {
            Assert.Less(ScreenStack.World, ScreenStack.Ui);
            Assert.Less(ScreenStack.World, 0, "under a document at the default 0 too");
            Assert.Less(ScreenStack.Ui, ScreenStack.Card);
            Assert.Less(ScreenStack.Card, ScreenStack.Pages);
            Assert.Less(ScreenStack.Pages, ScreenStack.Dev);
            Assert.AreEqual(ScreenStack.Pages, ScreenStack.Of(ScreenStackId.Pages));
            Assert.AreEqual(ScreenStack.Card, ScreenStack.Of(ScreenStackId.Card));
            Assert.AreEqual(ScreenStack.World, ScreenStack.Of(ScreenStackId.World), "the world's own screen document, under every other");
        }

        [TestCaseSource(nameof(Scenes))]
        public void EverySceneDocument_SavesZero_AndTakesItsRowFromItsScreenSeat(string scene)
        {
            string seat = AssetDatabase.AssetPathToGUID("Assets/Framework/Services/Runtime/Ui/Screens/ScreenSeat.cs");
            Assert.IsNotEmpty(seat, "precondition: ScreenSeat imported");
            string text = File.ReadAllText(scene);
            var heads = new List<Match>();
            foreach (Match m in Doc.Matches(text)) heads.Add(m);
            var docs = new List<(string go, string body)>();
            for (int i = 0; i < heads.Count; i++)
            {
                int end = i + 1 < heads.Count ? heads[i + 1].Index : text.Length;
                string body = text.Substring(heads[i].Index + heads[i].Length, end - heads[i].Index - heads[i].Length);
                var go = Regex.Match(body, @"^  m_GameObject: \{fileID: (-?\d+)", RegexOptions.Multiline);
                if (heads[i].Groups[1].Value == "114" && go.Success) docs.Add((go.Groups[1].Value, body));
            }
            var seated = new HashSet<string>();
            foreach (var (go, body) in docs) if (body.Contains("guid: " + seat)) seated.Add(go);
            int n = 0;
            foreach (var (go, body) in docs)
            {
                if (!body.Contains(UiDocument)) continue;
                n++;
                var order = Regex.Match(body, @"^  m_SortingOrder: (-?\d+)", RegexOptions.Multiline);
                Assert.AreEqual("0", order.Success ? order.Groups[1].Value : "0", scene + " " + go + ": no order saved");
                Assert.IsTrue(seated.Contains(go), scene + " " + go + ": a ScreenSeat gives its row");
            }
            Assert.GreaterOrEqual(n, 4, "precondition: the scene's screen documents");
        }
    }
}
