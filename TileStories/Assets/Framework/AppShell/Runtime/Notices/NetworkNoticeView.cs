// The network's notice in the system notices' dock.
// The banner (offline: the offline icon; slow: the cloud), folded to the mark, Back online with the check; OK and the mark call Tap.
// Each form docked or gone is told to the slot host (a mark never holds the slot). Words only through AppWords.
using TileStories.Services;

namespace TileStories.AppShell
{
    public sealed class NetworkNoticeView
    {
        public const string Id = "net.notice";

        private string _drawn = "";

        public TsNotice Notice { get; private set; }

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

        public void Reset() => _drawn = "";

        public static TsNotice Make(NetNotice shown, bool slow, int sent, NetworkService net)
        {
            string title = AppWords.Get(slow ? "net_slow_title" : "state_offline_title");
            if (shown == NetNotice.Banner)
            {
                var banner = new TsNotice(title, "system", "warn") { Icon = slow ? TsIcons.Cloud : TsIcons.Offline, Sub = AppWords.Get(slow ? "net_slow_line" : "net_off_line"), Wide = true };
                banner.AddAction(AppWords.Get("net_ok"), () => net?.Tap()).name = "ok";
                return banner;
            }
            if (shown == NetNotice.Mark)
            {
                var mark = new TsNotice(AppWords.Get(slow ? "net_mark_slow" : "net_mark"), "system", "warn") { Icon = slow ? TsIcons.Cloud : TsIcons.Offline, Compact = true, Tapped = () => net?.Tap() };
                mark.tooltip = title;
                return mark;
            }
            return new TsNotice(AppWords.Get("net_back"), "system", "ok") { Icon = TsIcons.Check, Sub = sent > 0 ? AppWords.Get("net_back_sent") : "" };
        }
    }
}
