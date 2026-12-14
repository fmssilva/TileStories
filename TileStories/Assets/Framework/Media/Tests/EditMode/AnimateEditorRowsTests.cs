// U-MD9b on the real window: 5.1's New look... makes a look from the animation's own, picks it, one Undo takes both back (MD-357); a print walk (dark skin, by name only) of it and of 4.3's Animate block rows (MD-575)
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Tests;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Media")]
    public class AnimateEditorRowsTests
    {
        private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const string AnimationId = "m_painting_flags";
        private static readonly string PrintFolder = System.IO.Path.GetFullPath(Application.dataPath + "/../TestEvidence/U-MD9b/editor");
        private static EffectDefinition From => WallLifeLooks.Seed.First(l => l.cue == "step");
        private PoiEditorWindowHost _window;

        [TearDown]
        public void TearDown()
        {
            MediaKitRows.PressForTest = null;
            EditorPartContext.Forget(MediaRecordRows.RecordsPart);
            OutlineFolds.ForgetNode("library.all-media");
            _window?.Close();
            _window = null;
        }

        private IEditorPartHost Host => (IEditorPartHost)typeof(POIEditorToolWindow).GetProperty("HostOfParts", Instance).GetValue(_window.Editor);

        private List<MediaRecord> Media => Host.Documents.Items(WallRegistrations.Media);

        private T Field<T>(string name) => (T)typeof(POIEditorToolWindow).GetField(name, Instance).GetValue(_window.Editor);

        private IEnumerator OpenAnimation()
        {
            _window = new PoiEditorWindowHost(TestWall.Load(), "_showPoiCardContent");
            Media.Add(new MediaRecord
            {
                id = AnimationId, kind = MediaRecordKinds.Animation, name = "The flags in the wind",
                animation = new MediaAnimation { preset = From.id },
            });
            OutlineFolds.SetNodeOpen("library.all-media", true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, null, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, AnimationId, true);
            EditorPartContext.SetOpen(MediaRecordRows.RecordsPart, AnimationId + "/library.all-media.animation", true);
            _window.SetWindowField("_selectedTab", "library");
            yield return _window.WaitForRepaint();
            _window.PaintNow();
        }

        private void Press(string label)
        {
            MediaKitRows.PressForTest = l => l == label;
            _window.Send(new Event { type = EventType.ExecuteCommand, commandName = "TileStoriesTestPick" });
            MediaKitRows.PressForTest = null;
        }

        private int LooksCount => _window.Record(WallRegistrations.Life).looks?.Count ?? 0;

        [UnityTest]
        public IEnumerator NewLook_MakesALookFromItsOwn_PicksIt_OneUndoTakesBothBack()
        {
            yield return OpenAnimation();
            var from = From;
            int looks = LooksCount, undo = _window.UndoStepsLeft;

            Press("New look...");
            var made = _window.Record(WallRegistrations.Life).looks.Last();
            Assert.AreEqual(looks + 1, LooksCount, "one new look in the wall's library");
            StringAssert.StartsWith(NewLookRule.IdPrefix, made.id);
            Assert.AreEqual("Look " + (looks + 1), made.name, "named Look N");
            Assert.AreEqual(from.cue, made.cue, "made from the look the animation had");
            Assert.AreEqual(made.id, Media.Single(r => r.id == AnimationId).animation.preset, "and picked");
            Assert.AreEqual(undo + 1, _window.UndoStepsLeft, "one Undo step");

            yield return _window.PressUndo();
            Assert.AreEqual(looks, LooksCount, "Undo takes the look back");
            Assert.AreEqual(from.id, Media.Single(r => r.id == AnimationId).animation.preset, "and the pick");
        }

        [UnityTest, Explicit("print walk: run by name")]
        public IEnumerator PrintWalk_NewLook_AndTheAnimateBlockRows_DarkSkin()
        {
            Assert.IsTrue(UnityEditor.EditorGUIUtility.isProSkin, "the developer's dark skin");
            yield return OpenAnimation();
            if (_window.ScreenRects.ContainsKey("New look...")) yield return _window.ScrollTo("New look...");
            _window.SavePrint(PrintFolder + "/ed_new_look_before.png");
            Press("New look...");
            yield return _window.WaitForRepaint();
            _window.SavePrint(PrintFolder + "/ed_new_look_after.png");
            _window.Close();

            var config = TestWall.Load();
            var poi = config.pois.Single(p => p.id == "painting");
            var block = new BlockInstanceData { key = "b_animate", kind = BuiltInBlocks.AnimateKind, variant = BuiltInBlocks.AnimateList };
            poi.card.blocks.Add(block);
            foreach (string view in new[] { "", "grid" })
            {
                block.fields = view == "" ? new List<BlockFieldValue>() : new List<BlockFieldValue> { new BlockFieldValue { key = BuiltInBlocks.AnimateViewField, value = view } };
                _window = new PoiEditorWindowHost(config, "_showPoiCardContent");
                _window.SetWindowField("_selectedTab", "places");
                Field<Dictionary<string, bool>>("_poiFoldouts")[poi.id] = true;
                Field<Dictionary<string, bool>>("_cardBlockFoldouts")[poi.id + "/" + block.key] = true;
                yield return _window.WaitForRepaint();
                yield return _window.ScrollTo("Card block open#" + (poi.card.blocks.Count - 1));
                _window.SavePrint(PrintFolder + "/ed_animate_block_rows" + (view == "" ? "" : "_" + view) + ".png");
                _window.Close();
            }
            _window = null;
        }
    }
}
