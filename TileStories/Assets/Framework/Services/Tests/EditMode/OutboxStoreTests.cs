using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The outbox kept on the phone (OutboxStore) over a temp folder and a fake sender: live sends at once, offline waits, Back sends
    // oldest first and once, a new store on the same folder holds what waits, New visitor leaves the file, the session sink never
    // touches it.
    [Category("Services")]
    public class OutboxStoreTests
    {
        private sealed class FakeSender : IOutboxSender
        {
            public readonly List<string> Sent = new List<string>();
            public string To => "Web3Forms";
            public bool Send(OutboxEntry entry)
            {
                Sent.Add(entry.body);
                return true;
            }
        }

        private string _root;
        private NetState _net;
        private FakeSender _sender;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ts_outbox_" + System.Guid.NewGuid().ToString("N"));
            _net = NetState.Wifi;
            _sender = new FakeSender();
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private OutboxStore Store()
        {
            var store = new OutboxStore(() => _root, () => _net, () => "t");
            store.Register(_sender);
            return store;
        }

        [Test]
        public void Live_SendsAtOnce_Offline_Waits_BackSendsOldestFirst_Once()
        {
            var store = Store();
            store.Enqueue("message", "Web3Forms", "{a}");
            Assert.AreEqual(new[] { "{a}" }, _sender.Sent, "a live network: sent at once");
            Assert.IsFalse(File.Exists(OutboxStore.PathOf(_root)), "nothing waits: no file");
            _net = NetState.Offline;
            store.Enqueue("message", "Web3Forms", "{b}");
            store.Enqueue("message", "Web3Forms", "{c}");
            Assert.AreEqual(2, store.Waiting.Count, "offline: they wait");
            FileAssert.Exists(OutboxStore.PathOf(_root));
            _net = NetState.Wifi;
            var sent = store.Back();
            Assert.AreEqual(new[] { "{b}", "{c}" }, sent.Select(e => e.body).ToArray(), "oldest first");
            Assert.AreEqual(new[] { "{a}", "{b}", "{c}" }, _sender.Sent, "each once");
            Assert.IsEmpty(store.Back(), "nothing waits: a second Back sends nothing");
            Assert.AreEqual(0, store.Waiting.Count);
        }

        [Test]
        public void ANewStoreOnTheSameFolder_HoldsTheWaitingEntries_AndANoSenderEntryWaitsOn()
        {
            _net = NetState.Offline;
            var first = Store();
            first.Enqueue("event", "Unity Analytics", "{x}");
            first.Enqueue("message", "Web3Forms", "{y}");
            var second = Store();
            Assert.AreEqual(new[] { "{x}", "{y}" }, second.Waiting.Select(e => e.body).ToArray(), "read back after a restart, in order");
            _net = NetState.Wifi;
            second.Back();
            Assert.AreEqual(new[] { "{y}" }, _sender.Sent, "the entry with a sender goes");
            Assert.AreEqual(new[] { "{x}" }, Store().Waiting.Select(e => e.body).ToArray(), "no sender for Unity Analytics yet: it waits, kept");
            Assert.AreEqual(2, second.Enqueue("event", "Unity Analytics", "{z}").n, "numbers go on after the kept one (n 1): the waiting ones keep their order");
        }

        [Test]
        public void TheAppsNetworkComingBack_SendsWhatWaited()
        {
            var service = AppNetwork.Service;
            var outbox = AppNetwork.Outbox;
            try
            {
                int reach = 0;
                var network = new NetworkService(() => reach);
                network.Poll();
                var store = new OutboxStore(() => _root, () => network.State, () => "t");
                store.Register(_sender);
                AppNetwork.Use(network, store);
                store.Enqueue("message", "Web3Forms", "{offline}");
                Assert.IsEmpty(_sender.Sent, "offline: it waits");
                reach = 2;
                network.Poll();
                Assert.AreEqual(new[] { "{offline}" }, _sender.Sent, "Back online: what waited is sent");
                AppNetwork.Use(network, store);
                reach = 0;
                network.Poll();
                store.Enqueue("message", "Web3Forms", "{again}");
                reach = 2;
                network.Poll();
                Assert.AreEqual(new[] { "{offline}", "{again}" }, _sender.Sent, "handed in twice, it still sends once");
            }
            finally { AppNetwork.Use(service, outbox); }
        }

        [Test]
        public void NewVisitor_LeavesTheOutbox_AndTheSessionSinkNeverTouchesIt()
        {
            _net = NetState.Offline;
            Store().Enqueue("message", "Web3Forms", "{kept}");
            var store = new MemoryCardStateStore();
            store.Set(ServicesSaveKeys.ConsentPrefix + "metrics", "yes");
            var slices = new SaveSliceRegistry();
            ServicesRegistrations.Register(slices);
            VisitorReset.NewVisitor(slices, store, null);
            Assert.AreEqual(1, Store().Waiting.Count, "New visitor keeps what a past visitor agreed to send");
            var sink = new SessionFileSink(() => _root);
            Assert.AreNotEqual(OutboxStore.Folder, Path.GetFileName(sink.Folder), "the session files live beside the outbox, never in it");
        }
    }
}
