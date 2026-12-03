using System.Collections.Generic;
using System.Linq;

namespace TileStories.Services
{
    public enum OutboxState
    {
        Waiting,
        Sent,
    }

    // The outbox queue (the Lab's feedback/feedback.js fbSend and its net.back joiner; services/offline.js's "send" form): a send on a
    // live network goes at once; with no network it waits on the phone, and every waiting entry goes, oldest first, when the network is
    // back. Unity: Services' queue under FeedbackOutbox's senders (M13, wired with PUB), kept on the phone across a restart (Persisted).
    // Pure: the host owns the list and the clock; the senders are the host's.
    public static class OutboxRule
    {
        // Queue one send: sent at once on a live network (NetworkRule.Live), else waiting
        public static OutboxEntry Enqueue(List<OutboxEntry> queue, string kind, string to, string body, string at, bool live)
        {
            var e = new OutboxEntry { n = queue.Count + 1, kind = kind ?? "", to = to ?? "", body = body ?? "", at = at ?? "", state = live ? "sent" : "waiting" };
            if (live) e.sent_at = e.at;
            queue.Add(e);
            return e;
        }

        // The network is back: every waiting entry goes, oldest first; the entries sent now, in that order ("Back online" says what
        // waited was sent when there was any)
        public static List<OutboxEntry> Back(List<OutboxEntry> queue, string at)
        {
            var w = Waiting(queue);
            foreach (var e in w)
            {
                e.state = "sent";
                e.sent_at = at ?? "";
            }
            return w;
        }

        public static List<OutboxEntry> Waiting(IEnumerable<OutboxEntry> queue) =>
            (queue ?? Enumerable.Empty<OutboxEntry>()).Where(e => e != null && e.State == OutboxState.Waiting).OrderBy(e => e.n).ToList();

        // What the phone keeps across a restart: the waiting entries, in their order (a sent entry is the sender's, not the phone's)
        public static List<OutboxEntry> Persisted(IEnumerable<OutboxEntry> queue) => Waiting(queue);
    }
}
