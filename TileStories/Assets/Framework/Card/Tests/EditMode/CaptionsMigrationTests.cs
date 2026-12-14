// MD-674 data guard: captions_on is gone; a block with captions says on/off.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TileStories.Card;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The move kept every card: captioned blocks say off (or on); speeds stay stored.
    [Category("Card")]
    public class CaptionsMigrationTests
    {
        private const string OldKey = "captions_on";

        private static IEnumerable<(string File, BlockInstanceData Block)> TimedBlocks()
        {
            var files = Directory.GetDirectories(FrameworkPaths.Apps)
                .Select(app => Path.Combine(app, "Data", "places"))
                .Where(Directory.Exists)
                .SelectMany(dir => Directory.GetFiles(dir, "*.json"))
                .ToList();
            Assert.Greater(files.Count, 0, "the walls' places were scanned");
            foreach (var file in files)
            {
                var place = JsonUtility.FromJson<POIData>(File.ReadAllText(file));
                foreach (var block in place?.card?.blocks ?? new List<BlockInstanceData>())
                    if (block != null && (block.kind == BuiltInBlocks.VideoKind || block.kind == BuiltInBlocks.AudioGuideKind))
                        yield return (Path.GetFileName(file), block);
            }
        }

        private static BlockFieldValue Field(BlockInstanceData block, string key) => block.fields?.FirstOrDefault(f => f != null && f.key == key);

        [Test]
        public void NoBlock_KeepsTheOldToggle()
        {
            var left = TimedBlocks().Where(b => Field(b.Block, OldKey) != null).Select(b => b.File + " " + b.Block.key).ToList();
            CollectionAssert.IsEmpty(left, "captions_on moved to captions_start (MD-674)");
        }

        [Test]
        public void EveryBlockWithACaptionsFile_SaysOnOrOff_SoTheKitsOnChangesNoCard()
        {
            var withFile = TimedBlocks().Where(b => Field(b.Block, BuiltInBlocks.VideoCaptionsField) != null).ToList();
            Assert.GreaterOrEqual(withFile.Count, 8, "the LivingRoom's video and audio guide blocks with captions");
            foreach (var (file, block) in withFile)
            {
                string value = Field(block, BuiltInBlocks.VideoCaptionsStartField)?.value ?? "";
                Assert.Contains(value, BuiltInBlocks.CaptionsStartOptions, file + " " + block.key + ": its own on/off, never the kit's");
            }
        }

        [Test]
        public void Speeds_StayAsStored()
        {
            var stored = TimedBlocks().Select(b => (b.File, b.Block.key, Value: Field(b.Block, BuiltInBlocks.AudioGuideSpeedsField)?.value))
                .Where(b => b.Value != null).ToList();
            Assert.AreEqual(1, stored.Count, "only lamp_economic's audio guide stores its speeds");
            Assert.AreEqual(("lamp_economic.json", "block_1", AudioSpeedRule.Wide), (stored[0].File, stored[0].key, stored[0].Value));
            Assert.AreEqual(AudioSpeedRule.Narration, MediaKitRule.Speeds("", MediaKitRule.Resolve(null, null)), "empty = the kit's Narration, as before");
        }

        // The Editor's empty choice names what it inherits (editor-rows: inherit shown): «As the media kit (On)»
        [Test]
        public void TheEmptyChoice_NamesTheKitsValue()
        {
            var video = BuiltInBlocks.Video.Field(BuiltInBlocks.VideoCaptionsStartField);
            var guide = BuiltInBlocks.AudioGuide.Field(BuiltInBlocks.AudioGuideCaptionsStartField);
            Assert.AreEqual("As the media kit (On)", TileStories.Editor.POIEditorToolWindow.BlockChoiceKitLabel(video, MediaKitRule.Resolve(null, null)));
            var off = MediaKitRule.Resolve(new AppMediaDocument { item = { captions = "off" } }, null);
            Assert.AreEqual("As the media kit (Off)", TileStories.Editor.POIEditorToolWindow.BlockChoiceKitLabel(guide, off));
            StringAssert.StartsWith("As the media kit (", TileStories.Editor.POIEditorToolWindow.BlockChoiceKitLabel(
                BuiltInBlocks.AudioGuide.Field(BuiltInBlocks.AudioGuideSpeedsField), MediaKitRule.Resolve(null, null)));
        }
    }
}
