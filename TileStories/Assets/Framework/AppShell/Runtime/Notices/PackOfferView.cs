using System;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The visit pack's offer in the dock, once, through the unprompted slot.
    // The visit pack's offer in the dock: "Take the visit with you?" once, after the consent, on Wi-Fi, through the unprompted slot.
    // The offer before the visit (the Lab's services/packs.js packOfferShow, packOfferOnWall, packOfferPaint and its click handler):
    public sealed class PackOfferView
    {
        public const string Id = "pack.offer";

        private bool _open;
        private string _drawn = "";

        public TsNotice Notice { get; private set; }

        public bool Open => _open;

        public Func<bool> OnWall = () => (AppScreens.Router == null || AppScreens.Router.View == RouterRule.Main) && !AppNetworkHost.CardOpen();

        public void Sync(SystemNoticeDock dock, AppUnpromptedHost slot)
        {
            var pack = AppPacks.Service;
            if (!_open && pack != null && slot != null && pack.OfferDue(slot.Slot.Showing == "consent") && slot.May(Id))
            {
                _open = true;
                pack.MarkOffered();
                slot.Drawing(Id, () => Notice != null && Notice.panel != null);
                slot.Show(Id);
            }
            var net = AppNetwork.Service;
            bool show = _open && pack != null && OnWall() && net != null && NetworkRule.Live(net.State);
            string key = show + "|" + (show ? pack.FullBytes + "|" + AppWords.Language + "|" + KitOptions.Notice.App : "");
            if (key == _drawn) return;
            _drawn = key;
            Notice = show ? Make(pack.FullBytes, () => Answer(dock, slot, true), () => Answer(dock, slot, false)) : null;
            dock.Put(Id, Notice);
        }

        public void Reset() => _drawn = "";

        public void Answer(SystemNoticeDock dock, AppUnpromptedHost slot, bool download)
        {
            if (!_open) return;
            _open = false;
            _drawn = "";
            Notice = null;
            dock?.Put(Id, null);
            slot?.Answer(Id, download ? UnpromptedOutcome.Taken : UnpromptedOutcome.NotNow);
            if (download) AppPacks.Service?.Ask();
        }

        public static TsNotice Make(long fullBytes, Action download, Action notNow)
        {
            var offer = new TsNotice(AppWords.Get("pack_offer_title"), "toast") { Sub = Format(AppWords.Get("pack_offer_line"), DownloadsView.Mb(fullBytes)), Stack = true, Wide = true };
            offer.AddAction(AppWords.Get("pack_offer_yes"), download, TsButton.MainAct).name = "download";
            offer.AddAction(AppWords.Get("pack_offer_no"), notNow).name = "not-now";
            return offer;
        }

        private static string Format(string word, string arg)
        {
            try { return string.Format(System.Globalization.CultureInfo.InvariantCulture, word, arg); }
            catch (FormatException) { return word; }
        }
    }
}
