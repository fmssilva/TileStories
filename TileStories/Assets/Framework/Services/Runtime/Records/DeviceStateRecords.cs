namespace TileStories.Services
{
    // The visitor's packs slice (the Lab's P.packs; _6.0 §3: kept by New visitor / Forget, a download is never deleted)
    [System.Serializable]
    public class PacksSlice
    {
        public string full = "none";
        // The share downloaded, 0..1 (round L2e: a download the network cut goes on from here; Remove sets it back to 0)
        public double got;
        public bool offered;
    }

    // One thing to send (the Lab's LAB.outbox record): its number in the queue, its kind ("event", "message", "opinion"), its sender
    // ("Unity Analytics", "Web3Forms", the study sheet), when it was queued, its body (the sender's payload), its state
    [System.Serializable]
    public class OutboxEntry
    {
        public int n;
        public string kind = "";
        public string to = "";
        public string at = "";
        public string body = "";
        public string state = "waiting";
        public string sent_at = "";

        public OutboxState State => state == "sent" ? OutboxState.Sent : OutboxState.Waiting;
    }
}
