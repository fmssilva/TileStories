using System;
using TileStories.Services;

namespace TileStories.AppShell
{
    // The visit pack's offer in the dock, once, through the unprompted slot.
    // The visit pack's offer in the dock: "Take the visit with you?" once, after the consent, on Wi-Fi, through the unprompted slot.
    // The offer before the visit (the Lab's services/packs.js packOfferShow, packOfferOnWall, packOfferPaint and its click handler):
    //   - Due: the pack says so (PackService.OfferDue: Offered before the visit not Never, not offered yet, not on the phone, on Wi-Fi,
    //     the consent not holding the slot) and the slot allows it (AppUnpromptedHost.May("pack.offer"): no system notice, no first
    //     page, the pace). Asked each frame, so it follows the consent's answer and Start with the metrics Off by itself.
    //   - Shown once: the pack marks it offered, the slot is told (Show); it holds the slot while drawn.
    //   - The wall's: drawn only on the main screen with no card open and a live network; over Explore, You, a card or offline it steps
    //     away and comes back with the wall (the slot then frees after the rule's own seconds).
    //   - A toast in the dock, stacked and wide: the title, its line with the pack's size, Download (main) and Not now (text). Download:
    //     taken, then the pack asked; Not now: not now. Each answer told to the slot once (the study's "unprompted taken | notnow").
    // Words only through AppWords; every read through the app's statics at the call (a test swaps them).
    public sealed class PackOfferView
    {
        public const string Id = "pack.offer";

        private bool _open;
        private string _drawn = "";

        // The offer drawn now (null: none)
        public TsNotice Notice { get; private set; }

        // The offer was shown and not answered yet (drawn or stepped away)
        public bool Open => _open;

        // Where the wall is the screen now: the main screen, no card open (a test hands its own)
        public Func<bool> OnWall = () => (AppScreens.Router == null || AppScreens.Router.View == RouterRule.Main) && !AppNetworkHost.CardOpen();

        // Show the offer when it is due, draw or hide it as the screen and the network allow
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

        // A new dock: draw again at the next Sync
        public void Reset() => _drawn = "";

        // Download (taken: the pack asked) or Not now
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

        // The offer's toast
        public static TsNotice Make(long fullBytes, Action download, Action notNow)
        {
            var offer = new TsNotice(AppWords.Get("pack_offer_title"), "toast") { Sub = Format(AppWords.Get("pack_offer_line"), DownloadsView.Mb(fullBytes)), Stack = true, Wide = true };
            var yes = offer.AddAction(AppWords.Get("pack_offer_yes"), download);
            yes.Act = TsButton.MainAct;
            yes.name = "download";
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
