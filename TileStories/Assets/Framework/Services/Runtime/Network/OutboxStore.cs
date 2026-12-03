using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace TileStories.Services
{
    // One sender of the outbox's entries (its name is an entry's `to`: "Unity Analytics", "Web3Forms", the study sheet). None exists
    // until PUB wires the senders; a send it refuses waits.
    public interface IOutboxSender
    {
        string To { get; }
        bool Send(OutboxEntry entry);
    }

    // What waits to be sent, kept on the phone across a restart (the Lab's feedback/feedback.js outbox; OutboxRule).
    //   - Enqueue: on a live network with a sender for its `to`, sent at once; else it waits.
    //   - Back (the network came back: NetworkService.SendWaiting): every waiting entry goes, oldest first, through its sender;
    //     one with no sender waits on.
    //   - The file: <root>/outbox/outbox.json, the waiting entries only (OutboxRule.Persisted), written at each change and read back
    //     at boot. Not visitor state: New visitor keeps it (a past visitor's consented sends still go). The root is read at each
    //     call (the device's folder; a test run's temp folder), and a new root reads its own file.
    // Plain C#.
    public sealed class OutboxStore
    {
        public const string Folder = "outbox", FileName = "outbox.json";
        private const string Format = "tilestories.outbox";
        private const int Version = 1;

        [Serializable]
        private sealed class OutboxFile
        {
            public string format = Format;
            public int version = Version;
            public List<OutboxEntry> entries = new List<OutboxEntry>();
        }

        private readonly Func<string> _root;
        private readonly Func<NetState> _network;
        private readonly Func<string> _stamp;
        private readonly Dictionary<string, IOutboxSender> _senders = new Dictionary<string, IOutboxSender>();
        private List<OutboxEntry> _queue = new List<OutboxEntry>();
        private string _loaded;

        // root: the device's folder now; network: the app's network now; stamp: the time an entry is queued or sent
        public OutboxStore(Func<string> root, Func<NetState> network, Func<string> stamp = null)
        {
            _root = root;
            _network = network;
            _stamp = stamp ?? (() => DateTime.UtcNow.ToString("o"));
        }

        // The file under a root
        public static string PathOf(string root) => Path.Combine(root, Folder, FileName);

        // The entries waiting, oldest first
        public IReadOnlyList<OutboxEntry> Waiting
        {
            get
            {
                Follow();
                return OutboxRule.Waiting(_queue);
            }
        }

        // A sender joins (PUB; the tests' fake)
        public void Register(IOutboxSender sender)
        {
            if (sender != null) _senders[sender.To ?? ""] = sender;
        }

        // Queue one send: sent at once on a live network through its sender, else waiting (and kept)
        public OutboxEntry Enqueue(string kind, string to, string body)
        {
            Follow();
            int next = _queue.Count == 0 ? 1 : _queue.Max(e => e.n) + 1;
            _senders.TryGetValue(to ?? "", out var sender);
            bool live = sender != null && NetworkRule.Live(_network());
            var entry = OutboxRule.Enqueue(_queue, kind, to, body, _stamp(), live);
            entry.n = next;
            if (live && !sender.Send(entry))
            {
                entry.state = "waiting";
                entry.sent_at = "";
            }
            Save();
            return entry;
        }

        // The network is back: every waiting entry with a sender goes, oldest first; returns the entries sent now
        public List<OutboxEntry> Back()
        {
            Follow();
            var sent = new List<OutboxEntry>();
            string at = _stamp();
            foreach (var entry in OutboxRule.Waiting(_queue))
            {
                if (!_senders.TryGetValue(entry.to ?? "", out var sender) || !sender.Send(entry)) continue;
                entry.state = "sent";
                entry.sent_at = at;
                sent.Add(entry);
            }
            if (sent.Count > 0) Save();
            return sent;
        }

        // Read the root's file when the root is new (the boot, a test run's own folder)
        private void Follow()
        {
            string root = _root();
            if (root == _loaded) return;
            _loaded = root;
            _queue = new List<OutboxEntry>();
            string path = PathOf(root);
            if (!File.Exists(path)) return;
            try
            {
                var file = JsonUtility.FromJson<OutboxFile>(File.ReadAllText(path));
                if (file != null && file.format == Format && file.entries != null) _queue = OutboxRule.Persisted(file.entries);
            }
            catch (Exception e)
            {
                TsLog.Warn("[Outbox] the waiting sends could not be read (" + e.GetType().Name + "): starting empty");
            }
        }

        // Keep the waiting entries (a sent one is the sender's); no file when nothing waits and none was written
        private void Save()
        {
            _queue = OutboxRule.Persisted(_queue);
            string path = PathOf(_loaded);
            if (_queue.Count == 0 && !File.Exists(path)) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string temp = path + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(new OutboxFile { entries = _queue }, true));
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            catch (Exception e)
            {
                TsLog.Warn("[Outbox] the waiting sends were not saved (" + e.GetType().Name + ")");
            }
        }
    }
}
