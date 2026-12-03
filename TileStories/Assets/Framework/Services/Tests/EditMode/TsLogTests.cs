using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;

namespace TileStories.Tests
{
    // TsLog: every TileStories line reaches Unity's log under the tag "TileStories", at its own level; a detail line only while its
    // domain is on, with no stack trace
    [Category("Services")]
    public class TsLogTests
    {
        private LogDomain _saved;
        private readonly List<(string Message, string Stack, LogType Type)> _seen = new();

        [SetUp]
        public void SetUp()
        {
            _saved = DevLog.Enabled;
            _seen.Clear();
            Application.logMessageReceived += Collect;
        }

        [TearDown]
        public void TearDown()
        {
            Application.logMessageReceived -= Collect;
            DevLog.Enabled = _saved;
        }

        private void Collect(string message, string stack, LogType type)
        {
            if (message.Contains("[TsLogTest]")) _seen.Add((message, stack, type));
        }

        [Test]
        public void InfoWarnError_CarryTheTag_AtTheirLevel()
        {
            LogAssert.Expect(LogType.Warning, "TileStories: [TsLogTest] warn");
            LogAssert.Expect(LogType.Error, "TileStories: [TsLogTest] error");
            TsLog.Info("[TsLogTest] info");
            TsLog.Warn("[TsLogTest] warn");
            TsLog.Error("[TsLogTest] error");
            Assert.AreEqual(3, _seen.Count);
            Assert.AreEqual(("TileStories: [TsLogTest] info", LogType.Log), (_seen[0].Message, _seen[0].Type), "the tag, then the line");
            Assert.AreEqual(LogType.Warning, _seen[1].Type);
            Assert.AreEqual(LogType.Error, _seen[2].Type);
        }

        [Test]
        public void Detail_OnlyWhileItsDomainIsOn_TaggedWithoutAStack()
        {
            DevLog.Enabled = LogDomain.None;
            TsLog.Detail(LogDomain.Search, "[TsLogTest] off");
            Assert.IsEmpty(_seen, "off by default: nothing");
            DevLog.Enabled = LogDomain.Search;
            TsLog.Detail(LogDomain.Search, "[TsLogTest] on");
            Assert.AreEqual(1, _seen.Count);
            Assert.AreEqual("TileStories: [TsLogTest] on", _seen[0].Message);
            Assert.IsTrue(string.IsNullOrEmpty(_seen[0].Stack), "one line: no stack trace");
        }
    }
}
