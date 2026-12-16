using TileStories.Services;

namespace TileStories.AppShell
{
    // The network's notice in the system notices' dock: the banner, the Offline mark, Back online.
    // The network's notice (the Lab's services/network.js netPaint): AppNetwork.Service.Notice drawn as an app-state notice in the dock
    // (record net.notice): the banner ("You're offline" or the slow title, what still works, OK; warn, the cloud), folded to the mark
    // (one line, a button that opens the banner again; its label for a screen reader the banner's title), Back online (ok, the check;
    // "and what waited was sent" when the outbox sent something). OK and the mark call the service's Tap; its timers fold and clear it.
    // Each form docked or gone is told to the slot host (a mark never holds the slot). Words only through AppWords.
    public sealed class NetworkNoticeView
    {
        public const string Id = "net.notice";

        private string _drawn = "";

        // The notice drawn now (null: none)
        public TsNotice Notice { get; private set; }

        // Draw what the network's notice is now, when it changed (a language or a look change redraws it)
        public void Sync(SystemNoticeDock dock, NetworkService net, AppUnpromptedHost slot)
        {
            var shown = net != null ? net.Notice : NetNotice.None;
            bool slow = net != null && net.State == NetState.Slow;
            int sent = shown == NetNotice.Back ? AppNetwork.LastSent : 0;
            string key = shown + "|" + slow + "|" + sent + "|" + AppWords.Language + "|" + KitOptions.Notice.App;
            if (key == _drawn) return;
            _drawn = key;
            Notice = shown == NetNotice.None ? null : Make(shown, slow, sent, net);
            dock.Put(Id, Notice);
            slot?.SystemNotice(Id, Notice != null, shown == NetNotice.Mark);
        }

        // A new dock: draw again at the next Sync
        public void Reset() => _drawn = "";

        // One form of the notice
        public static TsNotice Make(NetNotice shown, bool slow, int sent, NetworkService net)
        {
            string title = AppWords.Get(slow ? "net_slow_title" : "state_offline_title");
            if (shown == NetNotice.Banner)
            {
                var banner = new TsNotice(title, "system", "warn") { Icon = "cloud", Sub = AppWords.Get(slow ? "net_slow_line" : "net_off_line"), Wide = true };
                banner.AddAction(AppWords.Get("net_ok"), () => net?.Tap()).name = "ok";
                return banner;
            }
            if (shown == NetNotice.Mark)
            {
                var mark = new TsNotice(AppWords.Get(slow ? "net_mark_slow" : "net_mark"), "system", "warn") { Icon = "cloud", Compact = true, Tapped = () => net?.Tap() };
                mark.tooltip = title;
                return mark;
            }
            return new TsNotice(AppWords.Get("net_back"), "system", "ok") { Icon = "check", Sub = sent > 0 ? AppWords.Get("net_back_sent") : "" };
        }
    }
}
