using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The slice file store on a temp folder: one file per slice, read back, reset, migrated, undeclared keys refused.
    // Every case builds its own registry and folder; nothing touches the device's own files.
    [Category("Services")]
    public class SliceFileStoreTests
    {
        private string _root;

        [SetUp]
        public void SetUp() => _root = Path.Combine(Path.GetTempPath(), "ts_slices_" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        // Two slices: a.* (version given) and b.one
        private static SaveSliceRegistry Slices(int versionOfA = 1)
        {
            var slices = new SaveSliceRegistry();
            slices.Register(new SaveSliceDecl("a", "Test", new[] { "a." }, version: versionOfA));
            slices.Register(new SaveSliceDecl("b", "Test", new[] { "b.one" }, ForgetKind.Keep));
            return slices;
        }

        private string FileOf(string slice) => Path.Combine(_root, SliceFileStore.FolderName, SaveFileRule.FileName(slice));

        [Test]
        public void AWrite_GoesToItsSlicesFile_AndANewStoreOnTheSameFolderReadsItBack()
        {
            var store = new SliceFileStore(_root, Slices());
            Assert.AreEqual(SaveFileAction.Fresh, store.Loaded["a"], "no file yet");
            Assert.IsFalse(Directory.Exists(Path.Combine(_root, SliceFileStore.FolderName)), "reading writes nothing");
            store.Set("a.answer", "2");
            store.Set("b.one", "kept");
            FileAssert.Exists(FileOf("a"));
            FileAssert.Exists(FileOf("b"));
            StringAssert.Contains("a.answer", File.ReadAllText(FileOf("a")));
            StringAssert.DoesNotContain("b.one", File.ReadAllText(FileOf("a")), "one file per slice");
            Assert.AreEqual(0, Directory.GetFiles(Path.Combine(_root, SliceFileStore.FolderName), "*.tmp").Length, "no temp file left");

            var again = new SliceFileStore(_root, Slices());
            Assert.AreEqual(SaveFileAction.Current, again.Loaded["a"]);
            Assert.IsTrue(again.TryGet("a.answer", out string answer) && answer == "2");
            Assert.IsTrue(again.TryGet("b.one", out string kept) && kept == "kept");
            CollectionAssert.AreEquivalent(new[] { "a.answer", "b.one" }, again.Keys);
        }

        [Test]
        public void AFileFromANewerApp_StartsFresh_Logged_AndIsRewrittenAtTheNextSave()
        {
            new SliceFileStore(_root, Slices(versionOfA: 3)).Set("a.answer", "from the future");
            LogAssert.Expect(LogType.Log, new Regex(@"\[Saves\] a: starts fresh \(written by a newer app \(3 > 1\)\)"));
            var store = new SliceFileStore(_root, Slices());
            Assert.AreEqual(SaveFileAction.Reset, store.Loaded["a"]);
            Assert.IsFalse(store.TryGet("a.answer", out _), "the newer file's value is not read");
            StringAssert.Contains("from the future", File.ReadAllText(FileOf("a")), "the file stays until the next save");
            store.Set("a.other", "now");
            string text = File.ReadAllText(FileOf("a"));
            StringAssert.DoesNotContain("from the future", text, "rewritten at the next save");
            StringAssert.Contains("\"version\": 1", text);
        }

        [Test]
        public void ACorruptFile_AndAnotherFormat_StartFresh()
        {
            Directory.CreateDirectory(Path.Combine(_root, SliceFileStore.FolderName));
            File.WriteAllText(FileOf("a"), "{ this is not json");
            File.WriteAllText(FileOf("b"), "{\"format\":\"wall\",\"version\":1,\"entries\":[{\"key\":\"b.one\",\"value\":\"x\"}]}");
            LogAssert.Expect(LogType.Log, new Regex(@"\[Saves\] a: starts fresh \(unreadable file\)"));
            LogAssert.Expect(LogType.Log, new Regex(@"\[Saves\] b: starts fresh \(not a save slice\)"));
            var store = new SliceFileStore(_root, Slices());
            Assert.AreEqual((SaveFileAction.Reset, SaveFileAction.Reset), (store.Loaded["a"], store.Loaded["b"]));
            Assert.AreEqual(0, store.Keys.Count);
        }

        [Test]
        public void AnOlderFile_MigratesThroughItsSteps_AndWithoutAStepStartsFresh()
        {
            new SliceFileStore(_root, Slices(versionOfA: 1)).Set("a.old_name", "5");
            var steps = new Dictionary<string, SliceFileStore.Step>
            {
                ["a:1"] = values => new Dictionary<string, string> { ["a.new_name"] = values["a.old_name"] },
            };
            LogAssert.Expect(LogType.Log, new Regex(@"\[Saves\] a: migrated from version 1 to 2"));
            var migrated = new SliceFileStore(_root, Slices(versionOfA: 2), steps);
            Assert.AreEqual(SaveFileAction.Migrate, migrated.Loaded["a"]);
            Assert.IsTrue(migrated.TryGet("a.new_name", out string v) && v == "5", "the step's values");
            Assert.IsFalse(migrated.TryGet("a.old_name", out _));

            LogAssert.Expect(LogType.Log, new Regex(@"\[Saves\] a: starts fresh \(no migration from version 1\)"));
            var noStep = new SliceFileStore(_root, Slices(versionOfA: 2));
            Assert.AreEqual(SaveFileAction.Reset, noStep.Loaded["a"]);
        }

        [Test]
        public void AKeyNoSliceDeclares_IsRefused_WithAnError_AndNeverSaved()
        {
            var store = new SliceFileStore(_root, Slices());
            LogAssert.Expect(LogType.Error, new Regex(@"\[Saves\] key 'c\.planted' is declared by no save slice"));
            store.Set("c.planted", "x");
            Assert.IsFalse(store.TryGet("c.planted", out _));
            Assert.AreEqual(0, store.Keys.Count);
            Assert.IsFalse(Directory.Exists(Path.Combine(_root, SliceFileStore.FolderName)), "nothing written");
            store.Remove("c.planted");
        }
    }
}
